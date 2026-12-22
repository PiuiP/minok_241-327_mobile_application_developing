using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using PhotoGeoEditor.Core;

namespace PhotoGeoEditor.WinForms;

/// <summary>
/// Главное окно (логика). Разметка элементов создана в конструкторе форм Visual Studio — см. MainForm.Designer.cs.
/// Слева — список фото, по центру — карта (Leaflet внутри WebView2), справа — редактор EXIF.
/// Вся логика (чтение/запись EXIF, состояние, настройки) — в PhotoGeoEditor.Core, здесь только интерфейс.
/// </summary>
public partial class MainForm : Form
{
    private const string MapHost = "photogeo.local";
    private const string ProjectFilter = "Проект PhotoGeoEditor (*.pgeo.json)|*.pgeo.json|Все JSON (*.json)|*.json";
    private const string ImageFilter = "Фотографии|*.jpg;*.jpeg;*.png;*.webp;*.tif;*.tiff|Все файлы|*.*";

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    // ---- логика (библиотека) ----
    private readonly SettingsService _settingsService = new();
    private readonly AppSettings _settings;
    private readonly IGeoMetadataService _metadata = new ExifGeoMetadataService();
    private readonly PhotoLibrary _library;
    private readonly ProjectStateService _stateService = new();

    // ---- состояние окна ----
    private readonly Dictionary<Guid, ListViewItem> _rows = new();
    private readonly Dictionary<Guid, string?> _thumbs = new();
    private PhotoItem? _current;
    private bool _mapReady;
    private MapView? _lastView;
    private MapView? _pendingView;
    private string? _projectPath;

    private readonly string[] _args;
    private bool _initializing = true;

    public MainForm() : this(Array.Empty<string>())
    {
    }

    public MainForm(string[] args)
    {
        _args = args;
        InitializeComponent();

        _settings = _settingsService.Load();
        _library = new PhotoLibrary(_metadata);

        // Начальные значения переключателей берём из сохранённых настроек
        miDark.Checked = _settings.Theme == AppTheme.Dark;
        miDirection.Checked = _settings.ShowDirectionArrows;
        _initializing = false;

        lblFile.Font = new Font(Font, FontStyle.Bold);
        _library.Photos.CollectionChanged += OnPhotosChanged;
        FormClosing += OnFormClosing;

        FillEditor(null);
        UpdateStatus();
    }

    // =================================================================== обработчики элементов (создаются в конструкторе форм)

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        try
        {
            ApplyTheme();
            await InitMapAsync();
            await HandleArgsAsync(_args);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void miOpenFolder_Click(object? sender, EventArgs e) => _ = OpenFolderAsync();
    private void miAddFiles_Click(object? sender, EventArgs e) => _ = AddFilesAsync();
    private void miSaveProject_Click(object? sender, EventArgs e) => SaveProject();
    private void miLoadProject_Click(object? sender, EventArgs e) => LoadProject(null);
    private void miWriteExif_Click(object? sender, EventArgs e) => WriteExif();
    private void miExit_Click(object? sender, EventArgs e) => Close();

    private void miRevert_Click(object? sender, EventArgs e) => RevertCurrent();
    private void miShowAll_Click(object? sender, EventArgs e) => PostToMap(new { type = "fit" });

    private void miDark_CheckedChanged(object? sender, EventArgs e)
    {
        if (_initializing) return;
        _settings.Theme = miDark.Checked ? AppTheme.Dark : AppTheme.Light;
        ApplyTheme();
        SaveSettings();
    }

    private void miDirection_CheckedChanged(object? sender, EventArgs e)
    {
        if (_initializing) return;
        _settings.ShowDirectionArrows = miDirection.Checked;
        PostToMap(new { type = "showDirection", value = miDirection.Checked });
        SaveSettings();
    }

    private void miHelpTopic_Click(object? sender, EventArgs e) => ShowHelp();
    private void miAbout_Click(object? sender, EventArgs e) => ShowAbout();

    private void btnApply_Click(object? sender, EventArgs e) => ApplyEditor();
    private void btnRevert_Click(object? sender, EventArgs e) => RevertCurrent();
    private void btnCenter_Click(object? sender, EventArgs e) => PlaceAtMapCenter();

    private void lvPhotos_SelectedIndexChanged(object? sender, EventArgs e) => OnSelectionChanged();

    private void lvPhotos_DoubleClick(object? sender, EventArgs e)
    {
        if (_current is { HasPosition: true } p) PostToMap(new { type = "focus", id = p.Id });
    }

    // =================================================================== карта (WebView2)

    private async Task InitMapAsync()
    {
        try
        {
            // Папку данных браузера кладём во временную: рядом с exe писать не всегда можно.
            var env = await CoreWebView2Environment.CreateAsync(null,
                Path.Combine(Path.GetTempPath(), "PhotoGeoEditor_WebView2"));
            await webView.EnsureCoreWebView2Async(env);

            var core = webView.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = false;      // правая кнопка нужна нам
            core.Settings.AreBrowserAcceleratorKeysEnabled = false;
            core.Settings.IsStatusBarEnabled = false;

            // Виртуальный https-адрес: у запросов тайлов будет нормальный Referer (OpenStreetMap без него блокирует).
            core.SetVirtualHostNameToFolderMapping(MapHost,
                Path.Combine(AppContext.BaseDirectory, "Assets"),
                CoreWebView2HostResourceAccessKind.Allow);

            core.WebMessageReceived += OnWebMessage;

            // Карта не должна открывать посторонние сайты внутри окна: любые ссылки блокируем
            core.NavigationStarting += (_, args) =>
            {
                if (!args.Uri.StartsWith($"https://{MapHost}/", StringComparison.OrdinalIgnoreCase)) args.Cancel = true;
            };
            core.NewWindowRequested += (_, args) => args.Handled = true;
            core.Navigate($"https://{MapHost}/map.html");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                "Не удалось запустить встроенный браузер для карты (WebView2).\n" +
                "Установите «Microsoft Edge WebView2 Runtime» с сайта Microsoft и перезапустите программу.\n\n" + ex.Message,
                "Карта недоступна", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void PostToMap(object message)
    {
        if (!_mapReady || webView.CoreWebView2 is null) return;
        webView.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(message));
    }

    private void OnWebMessage(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        using var doc = JsonDocument.Parse(e.WebMessageAsJson);
        var root = doc.RootElement;

        switch (root.GetProperty("type").GetString())
        {
            case "ready":
                _ = OnMapReadyAsync();
                break;

            case "select":
                if (Guid.TryParse(root.GetProperty("id").GetString(), out var selId)) SelectById(selId);
                break;

            case "moved": // маркер перетащили мышкой
                if (Guid.TryParse(root.GetProperty("id").GetString(), out var movedId))
                {
                    var photo = _library.Photos.FirstOrDefault(p => p.Id == movedId);
                    photo?.MoveTo(root.GetProperty("lat").GetDouble(), root.GetProperty("lng").GetDouble());
                    SetStatus(photo is null ? "" : $"{photo.FileName}: новая позиция {Fmt(photo.Latitude, "F6")}, {Fmt(photo.Longitude, "F6")}");
                }
                break;

            case "place": // правая кнопка мыши по карте
                if (_current is null)
                    SetStatus("Сначала выберите фото в списке слева.");
                else
                    _current.MoveTo(root.GetProperty("lat").GetDouble(), root.GetProperty("lng").GetDouble());
                break;

            case "view":
                _lastView = new MapView
                {
                    Latitude = root.GetProperty("lat").GetDouble(),
                    Longitude = root.GetProperty("lng").GetDouble(),
                    Zoom = (int)Math.Round(root.GetProperty("zoom").GetDouble())
                };
                break;

            case "key":
                HandleForwardedKey(
                    root.GetProperty("key").GetString() ?? "",
                    root.GetProperty("ctrl").GetBoolean(),
                    root.GetProperty("shift").GetBoolean());
                break;
        }
    }

    private async Task OnMapReadyAsync()
    {
        _mapReady = true;
        PostToMap(new
        {
            type = "init",
            dark = _settings.Theme == AppTheme.Dark,
            showDirection = _settings.ShowDirectionArrows
        });

        foreach (var p in _library.Photos.ToList()) await SendPhotoAsync(p);

        if (_pendingView is { } v)
        {
            PostToMap(new { type = "setView", lat = v.Latitude, lng = v.Longitude, zoom = v.Zoom });
            _pendingView = null;
        }
        else if (_library.Photos.Any(p => p.HasPosition))
        {
            PostToMap(new { type = "fit" });
        }

        if (_current is not null) PostToMap(new { type = "select", id = _current.Id });
    }

    private async Task<string?> GetThumbAsync(PhotoItem p)
    {
        if (_thumbs.TryGetValue(p.Id, out var cached)) return cached;

        var path = p.FilePath;
        var uri = await Task.Run(() => ThumbnailService.GetDataUri(path)); // в фоне, чтобы окно не зависало
        _thumbs[p.Id] = uri;
        return uri;
    }

    private async Task SendPhotoAsync(PhotoItem p)
    {
        if (!_mapReady) return;

        var thumb = await GetThumbAsync(p);
        if (!_rows.ContainsKey(p.Id)) return; // фото успели убрать из списка

        PostToMap(new
        {
            type = "upsert",
            photo = new
            {
                id = p.Id,
                name = p.FileName,
                lat = p.Latitude,
                lng = p.Longitude,
                dir = p.Direction,
                modified = p.IsModified,
                thumb
            }
        });
    }

    private void HandleForwardedKey(string key, bool ctrl, bool shift)
    {
        Keys keys;
        if (key.Equals("F1", StringComparison.OrdinalIgnoreCase)) keys = Keys.F1;
        else if (key.Length == 1 && ctrl) keys = (Keys)char.ToUpperInvariant(key[0]) | Keys.Control | (shift ? Keys.Shift : Keys.None);
        else return;

        FindShortcut(menuStrip.Items, keys)?.PerformClick();
    }

    private static ToolStripMenuItem? FindShortcut(ToolStripItemCollection items, Keys keys)
    {
        foreach (ToolStripItem item in items)
        {
            if (item is not ToolStripMenuItem menuItem) continue;
            if (menuItem.ShortcutKeys == keys) return menuItem;
            var inner = FindShortcut(menuItem.DropDownItems, keys);
            if (inner is not null) return inner;
        }
        return null;
    }

    // =================================================================== список фото

    private void OnPhotosChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                foreach (PhotoItem p in e.NewItems!)
                {
                    AddRow(p);
                    _ = SendPhotoAsync(p);
                }
                break;

            case NotifyCollectionChangedAction.Reset:
                foreach (var row in _rows.Values) (row.Tag as PhotoItem)!.PropertyChanged -= OnPhotoChanged;
                _rows.Clear();
                _thumbs.Clear();
                lvPhotos.Items.Clear();
                PostToMap(new { type = "clear" });
                break;
        }
        UpdateStatus();
    }

    private void AddRow(PhotoItem p)
    {
        var row = new ListViewItem(p.FileName) { Tag = p };
        for (var i = 0; i < 4; i++) row.SubItems.Add("");
        _rows[p.Id] = row;
        UpdateRow(p);
        lvPhotos.Items.Add(row);
        p.PropertyChanged += OnPhotoChanged;
    }

    private void UpdateRow(PhotoItem p)
    {
        if (!_rows.TryGetValue(p.Id, out var row)) return;
        row.SubItems[1].Text = Fmt(p.Latitude, "F5");
        row.SubItems[2].Text = Fmt(p.Longitude, "F5");
        row.SubItems[3].Text = Fmt(p.Direction, "F0");
        row.SubItems[4].Text = p.IsModified ? "*" : "";
    }

    private void OnPhotoChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not PhotoItem p) return;
        UpdateRow(p);
        if (ReferenceEquals(p, _current)) FillEditor(p);
        _ = SendPhotoAsync(p);
        UpdateStatus();
    }

    private void OnSelectionChanged()
    {
        _current = lvPhotos.SelectedItems.Count > 0 ? lvPhotos.SelectedItems[0].Tag as PhotoItem : null;
        FillEditor(_current);
        PostToMap(new { type = "select", id = _current?.Id });
    }

    private void SelectById(Guid id)
    {
        if (!_rows.TryGetValue(id, out var row)) return;
        row.Selected = true;
        row.EnsureVisible();
    }

    // =================================================================== редактор справа

    private static string Fmt(double? value, string format)
        => value.HasValue ? value.Value.ToString(format, Inv) : "";

    private static string FmtTime(DateTime? t)
        => t.HasValue ? t.Value.ToString("yyyy-MM-dd HH:mm:ss", Inv) : "";

    private void FillEditor(PhotoItem? p)
    {
        lblFile.Text = p?.FileName ?? "Фото не выбрано";
        tbLatitude.Text = Fmt(p?.Latitude, "F6");
        tbLongitude.Text = Fmt(p?.Longitude, "F6");
        tbAltitude.Text = Fmt(p?.Altitude, "F1");
        tbDirection.Text = Fmt(p?.Direction, "F1");
        tbGpsTime.Text = FmtTime(p?.GpsTimeUtc);
        tbMethod.Text = p?.ProcessingMethod ?? "";

        var enabled = p is not null;
        foreach (var c in new Control[] { tbLatitude, tbLongitude, tbAltitude, tbDirection, tbGpsTime, tbMethod, btnApply, btnRevert, btnCenter })
            c.Enabled = enabled;
    }

    private bool TryField(string text, string name, out double? value)
    {
        value = null;
        text = text.Trim();
        if (text.Length == 0) return true;
        if (double.TryParse(text.Replace(',', '.'), NumberStyles.Float, Inv, out var d))
        {
            value = d;
            return true;
        }
        Warn($"Поле «{name}»: не удалось разобрать число «{text}».");
        return false;
    }

    // Сравниваем с тем, что сейчас показано в поле, чтобы нажатие «Применить» без правок не помечало фото изменённым
    private static bool SameText(double? current, string format, string text)
        => Fmt(current, format) == text.Trim();

    private static string? NullIfBlank(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private void ApplyEditor()
    {
        var p = _current;
        if (p is null) return;

        if (!TryField(tbLatitude.Text, "Широта", out var lat) || !TryField(tbLongitude.Text, "Долгота", out var lon) ||
            !TryField(tbAltitude.Text, "Высота", out var alt) || !TryField(tbDirection.Text, "Направление", out var dir))
            return;

        if (lat.HasValue != lon.HasValue)
        {
            Warn("Укажите и широту, и долготу (или очистите оба поля).");
            return;
        }
        if (lat is { } la && !GeoMath.IsValidLatitude(la))
        {
            Warn("Широта должна быть в диапазоне от -90 до 90.");
            return;
        }
        if (lon is { } lo && !GeoMath.IsValidLongitude(lo))
        {
            Warn("Долгота должна быть в диапазоне от -180 до 180.");
            return;
        }

        DateTime? time = null;
        var timeText = tbGpsTime.Text.Trim();
        if (timeText.Length > 0)
        {
            if (!DateTime.TryParse(timeText, Inv, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var t))
            {
                Warn("Время GPS: используйте формат 2026-11-18 09:30:00 (UTC).");
                return;
            }
            time = t;
        }

        if (!SameText(p.Latitude, "F6", tbLatitude.Text) || !SameText(p.Longitude, "F6", tbLongitude.Text))
        {
            p.Latitude = lat;
            p.Longitude = lon;
        }
        if (!SameText(p.Altitude, "F1", tbAltitude.Text)) p.Altitude = alt;
        if (!SameText(p.Direction, "F1", tbDirection.Text)) p.Direction = dir.HasValue ? GeoMath.NormalizeDirection(dir.Value) : null;
        if (FmtTime(p.GpsTimeUtc) != timeText) p.GpsTimeUtc = time;

        var method = NullIfBlank(tbMethod.Text);
        if (method != p.ProcessingMethod) p.ProcessingMethod = method;

        FillEditor(p);
        PostToMap(new { type = "select", id = p.Id });
    }

    private void RevertCurrent() => _current?.Revert();

    private void PlaceAtMapCenter()
    {
        if (_current is null || _lastView is null) return;
        _current.MoveTo(_lastView.Latitude, _lastView.Longitude);
        PostToMap(new { type = "select", id = _current.Id });
    }

    // =================================================================== файлы, проект

    private async Task HandleArgsAsync(string[] args)
    {
        foreach (var arg in args)
        {
            if (arg.Equals("--dark", StringComparison.OrdinalIgnoreCase)) miDark.Checked = true;
            else if (arg is "--help" or "-h" or "/?") ShowHelp();
            else if (Directory.Exists(arg))
                await LoadPathsAsync(PhotoLibrary.EnumerateImages(arg));
            else if (File.Exists(arg) && arg.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                LoadProject(arg);
            else if (File.Exists(arg))
                await LoadPathsAsync(new[] { arg });
        }
    }

    private async Task OpenFolderAsync()
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Папка с фотографиями",
            SelectedPath = _settings.LastFolder ?? ""
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        _settings.LastFolder = dialog.SelectedPath;
        SaveSettings();
        await LoadPathsAsync(PhotoLibrary.EnumerateImages(dialog.SelectedPath));
    }

    private async Task AddFilesAsync()
    {
        using var dialog = new OpenFileDialog { Filter = ImageFilter, Multiselect = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        await LoadPathsAsync(dialog.FileNames);
    }

    private async Task LoadPathsAsync(IEnumerable<string> files)
    {
        var list = files.ToList();
        if (list.Count == 0)
        {
            SetStatus("Подходящих файлов не найдено.");
            return;
        }

        UseWaitCursor = true;
        SetStatus($"Читаю EXIF: {list.Count} файл(ов)…");
        try
        {
            // EXIF читаем в фоновом потоке
            var (items, errors) = await Task.Run(() =>
            {
                var ok = new List<PhotoItem>();
                var bad = new List<string>();
                foreach (var f in list)
                {
                    try { ok.Add(_library.ReadItem(f)); }
                    catch (Exception ex) { bad.Add($"{Path.GetFileName(f)}: {ex.Message}"); }
                }
                return (ok, bad);
            });

            await Task.WhenAll(items.Select(GetThumbAsync)); // заранее готовим миниатюры

            var added = 0;
            foreach (var item in items)
                if (_library.Add(item)) added++;

            PostToMap(new { type = "fit" });
            SetStatus($"Добавлено фото: {added}, без координат: {items.Count(i => !i.HasPosition)}.");

            if (errors.Count > 0)
                MessageBox.Show(this, "Не удалось прочитать:\n" + string.Join("\n", errors.Take(15)),
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private bool SaveProject()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = ProjectFilter,
            FileName = _projectPath is null ? "project.pgeo.json" : Path.GetFileName(_projectPath),
            InitialDirectory = _projectPath is null ? "" : Path.GetDirectoryName(_projectPath) ?? ""
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return false;

        try
        {
            var state = _stateService.Capture(_library, _lastView);
            _stateService.Save(dialog.FileName, state);
            _projectPath = dialog.FileName;
            Text = $"PhotoGeoEditor — {Path.GetFileName(_projectPath)}";
            SetStatus($"Состояние сохранено: {dialog.FileName}");
            return true;
        }
        catch (Exception ex)
        {
            Warn("Не удалось сохранить состояние: " + ex.Message);
            return false;
        }
    }

    private void LoadProject(string? path)
    {
        if (path is null)
        {
            using var dialog = new OpenFileDialog { Filter = ProjectFilter };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            path = dialog.FileName;
        }

        try
        {
            var state = _stateService.Load(path);
            Cursor = Cursors.WaitCursor;

            var problems = _stateService.Restore(_library, state);
            _projectPath = path;
            Text = $"PhotoGeoEditor — {Path.GetFileName(path)}";

            if (state.Map is { } view)
            {
                _lastView = view;
                _pendingView = view;
                if (_mapReady)
                {
                    PostToMap(new { type = "setView", lat = view.Latitude, lng = view.Longitude, zoom = view.Zoom });
                    _pendingView = null;
                }
            }

            SetStatus($"Состояние загружено: {_library.Photos.Count} фото.");
            if (problems.Count > 0)
                Warn("Часть файлов не удалось открыть:\n" + string.Join("\n", problems.Take(15)));
        }
        catch (Exception ex)
        {
            Warn("Не удалось загрузить состояние: " + ex.Message);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void WriteExif()
    {
        var changed = _library.Photos.Count(p => p.IsModified);
        if (changed == 0)
        {
            MessageBox.Show(this, "Нет изменённых фотографий.", "Запись EXIF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(this,
                $"Изменения будут записаны прямо в файлы ({changed} шт.). JPEG при этом пересохраняется. Продолжить?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        Cursor = Cursors.WaitCursor;
        (int Saved, List<string> Errors) result;
        try { result = _library.SaveChanges(); }
        finally { Cursor = Cursors.Default; }

        var message = $"Записано файлов: {result.Saved}.";
        if (result.Errors.Count > 0)
            message += "\n\nОшибки:\n" + string.Join("\n", result.Errors.Take(15));

        MessageBox.Show(this, message, "Запись EXIF", MessageBoxButtons.OK,
            result.Errors.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        UpdateStatus();
    }

    // =================================================================== настройки, тема, справка

    private void SaveSettings()
    {
        try { _settingsService.Save(_settings); }
        catch { /* настройки — не критично */ }
    }

    private void ApplyTheme()
    {
        var dark = _settings.Theme == AppTheme.Dark;
        var back = dark ? Color.FromArgb(32, 34, 38) : SystemColors.Control;
        var fore = dark ? Color.Gainsboro : SystemColors.ControlText;
        var field = dark ? Color.FromArgb(45, 48, 54) : SystemColors.Window;

        Recolor(this, dark, back, fore, field);
        PostToMap(new { type = "theme", dark });
    }

    private static void Recolor(Control c, bool dark, Color back, Color fore, Color field)
    {
        if (c is WebView2) return;

        c.BackColor = c is TextBox or ListView ? field : back;
        c.ForeColor = fore;

        if (c is Button button)
        {
            button.FlatStyle = dark ? FlatStyle.Flat : FlatStyle.Standard;
            button.UseVisualStyleBackColor = !dark;
        }
        if (c is ToolStrip strip)
            foreach (ToolStripItem item in strip.Items) RecolorItem(item, back, fore);

        foreach (Control child in c.Controls) Recolor(child, dark, back, fore, field);
    }

    private static void RecolorItem(ToolStripItem item, Color back, Color fore)
    {
        item.BackColor = back;
        item.ForeColor = fore;
        if (item is ToolStripDropDownItem dropDown)
            foreach (ToolStripItem sub in dropDown.DropDownItems) RecolorItem(sub, back, fore);
    }

    private void ShowHelp()
    {
        using var form = new HelpForm();
        form.ShowDialog(this);
    }

    private void ShowAbout()
        => MessageBox.Show(this,
            "PhotoGeoEditor\nПросмотр и редактор положения фотографий на карте по EXIF.\n\n" +
            "C# / .NET 10, WinForms + WebView2 (Leaflet, OpenStreetMap).\n" +
            "Карта © участники OpenStreetMap.",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);

    // =================================================================== служебное

    private void SetStatus(string message) => lblMessage.Text = message;

    private void UpdateStatus()
    {
        var all = _library.Photos.Count;
        var withGps = _library.Photos.Count(p => p.HasPosition);
        var modified = _library.Photos.Count(p => p.IsModified);
        lblCounts.Text = $"Фото: {all} | с координатами: {withGps} | изменено: {modified}";
    }

    private void Warn(string message)
        => MessageBox.Show(this, message, "PhotoGeoEditor", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_library.Photos.Any(p => p.IsModified) &&
            MessageBox.Show(this, "Есть незаписанные изменения. Закрыть без записи?",
                "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            e.Cancel = true;
            return;
        }
        SaveSettings();
    }
}