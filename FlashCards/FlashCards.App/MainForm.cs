using FlashCards.Core;

namespace FlashCards.App;

/// <summary>
/// Главное окно (логика). Разметка элементов создана в конструкторе форм Visual Studio — см. MainForm.Designer.cs.
/// Слева — список колод, справа — карточки выбранной колоды. Вся логика данных — в библиотеке FlashCards.Core.
/// </summary>
public partial class MainForm : Form
{
    private const string DataFilter = "Данные FlashCards (*.json)|*.json|Все файлы|*.*";

    private readonly IDeckManager _manager = new DeckManager();
    private readonly SettingsService _settingsService = new();
    private readonly AppSettings _settings;
    private readonly string? _fileFromArgs;

    private string _currentFile;
    private bool _initializing = true;

    public MainForm() : this(null)
    {
    }

    public MainForm(string? fileFromArgs)
    {
        InitializeComponent();

        _fileFromArgs = fileFromArgs;
        _settings = _settingsService.Load();
        _currentFile = fileFromArgs ?? _settings.LastFile ?? SettingsService.DefaultDataFile;

        // Начальное значение переключателя темы берём из сохранённых настроек
        miDark.Checked = _settings.Theme == AppTheme.Dark;
        _initializing = false;
        ThemeHelper.Dark = miDark.Checked;

        _manager.Changed += (_, _) => UpdateStatus();
        FormClosing += OnFormClosing;
    }

    // =================================================================== обработчики элементов (создаются в конструкторе форм)

    private void MainForm_Load(object? sender, EventArgs e)
    {
        ThemeHelper.Apply(this);

        // Загрузка состояния при запуске
        if (File.Exists(_currentFile))
            LoadFile(_currentFile);
        else if (_fileFromArgs is not null)
            lblStatus.Text = "Файл не найден — он будет создан при сохранении.";

        RefreshDecks();
        UpdateStatus();
    }

    private void miOpen_Click(object? sender, EventArgs e) => OpenFile();
    private void miSave_Click(object? sender, EventArgs e) => Save();
    private void miSaveAs_Click(object? sender, EventArgs e) => SaveAs();
    private void miExit_Click(object? sender, EventArgs e) => Close();

    private void miNewDeck_Click(object? sender, EventArgs e) => tbDeckName.Focus();
    private void miDeleteDeck_Click(object? sender, EventArgs e) => DeleteDeck();
    private void miView_Click(object? sender, EventArgs e) => Study(StudyMode.View);
    private void miTrain_Click(object? sender, EventArgs e) => Study(StudyMode.Training);

    private void miAddCard_Click(object? sender, EventArgs e) => AddCard();
    private void miEditCard_Click(object? sender, EventArgs e) => EditCard();
    private void miDeleteCard_Click(object? sender, EventArgs e) => DeleteCard();

    private void miDark_CheckedChanged(object? sender, EventArgs e)
    {
        if (_initializing) return;
        _settings.Theme = miDark.Checked ? AppTheme.Dark : AppTheme.Light;
        ThemeHelper.Dark = miDark.Checked;
        ThemeHelper.Apply(this);
        SaveSettings();
    }

    private void miHelpTopic_Click(object? sender, EventArgs e)
    {
        using var form = new HelpForm();
        form.ShowDialog(this);
    }

    private void miAbout_Click(object? sender, EventArgs e)
        => MessageBox.Show(this,
            "FlashCards\nКарточки для запоминания (вопрос — ответ, с картинками).\n\nC# / .NET 10, Windows Forms.",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void lbDecks_SelectedIndexChanged(object? sender, EventArgs e) => RefreshCards();

    private void lvCards_DoubleClick(object? sender, EventArgs e) => EditCard();

    private void lvCards_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete) DeleteCard();   // Delete работает, когда выбран список карточек
    }

    private void tbDeckName_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;   // без звукового сигнала
        AddDeck();
    }

    private void btnAddDeck_Click(object? sender, EventArgs e) => AddDeck();
    private void btnDeleteDeck_Click(object? sender, EventArgs e) => DeleteDeck();
    private void btnAddCard_Click(object? sender, EventArgs e) => AddCard();
    private void btnEditCard_Click(object? sender, EventArgs e) => EditCard();
    private void btnDeleteCard_Click(object? sender, EventArgs e) => DeleteCard();
    private void btnView_Click(object? sender, EventArgs e) => Study(StudyMode.View);
    private void btnTrain_Click(object? sender, EventArgs e) => Study(StudyMode.Training);

    // =================================================================== списки

    private Deck? SelectedDeck => lbDecks.SelectedItem as Deck;

    private Card? SelectedCard => lvCards.SelectedItems.Count > 0 ? lvCards.SelectedItems[0].Tag as Card : null;

    /// <summary>Заново заполнить список колод (после изменений), сохранив выбор.</summary>
    private void RefreshDecks(Deck? select = null)
    {
        var keep = select ?? SelectedDeck;

        lbDecks.BeginUpdate();
        lbDecks.Items.Clear();
        foreach (var deck in _manager.Decks) lbDecks.Items.Add(deck);
        lbDecks.EndUpdate();

        if (keep is not null && lbDecks.Items.Contains(keep)) lbDecks.SelectedItem = keep;
        else if (lbDecks.Items.Count > 0) lbDecks.SelectedIndex = 0;

        RefreshCards();
    }

    private void RefreshCards()
    {
        var selected = SelectedCard;

        lvCards.Items.Clear();
        var deck = SelectedDeck;
        if (deck is null)
        {
            lblCards.Text = "Карточки";
            return;
        }

        foreach (var card in deck.Cards)
        {
            var item = new ListViewItem(card.Question) { Tag = card };
            item.SubItems.Add(card.Answer);
            item.SubItems.Add(card.HasImage ? "есть" : "");
            lvCards.Items.Add(item);
            if (ReferenceEquals(card, selected)) item.Selected = true;
        }

        var s = deck.Statistics;
        lblCards.Text = $"Колода «{deck.Name}»: карточек {deck.Cards.Count}; верно {s.Correct}, неверно {s.Wrong} ({s.Percent}%)";
    }

    // =================================================================== колоды и карточки

    private void AddDeck()
    {
        try
        {
            var deck = _manager.AddDeck(tbDeckName.Text);
            tbDeckName.Clear();
            RefreshDecks(deck);
        }
        catch (ArgumentException ex)
        {
            Warn(ex.Message);
        }
    }

    private void DeleteDeck()
    {
        if (SelectedDeck is not { } deck) return;
        if (MessageBox.Show(this, $"Удалить колоду «{deck.Name}» вместе с карточками?", "Удаление",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        _manager.RemoveDeck(deck);
        RefreshDecks();
    }

    private void AddCard()
    {
        if (SelectedDeck is not { } deck)
        {
            Warn("Сначала создайте или выберите колоду.");
            return;
        }

        using var form = new CardEditorForm();
        if (form.ShowDialog(this) != DialogResult.OK) return;

        _manager.AddCard(deck, form.QuestionText, form.AnswerText, form.ImagePath);
        RefreshDecks(deck);
    }

    private void EditCard()
    {
        if (SelectedCard is not { } card) return;

        using var form = new CardEditorForm(card);
        if (form.ShowDialog(this) != DialogResult.OK) return;

        _manager.UpdateCard(card, form.QuestionText, form.AnswerText, form.ImagePath);
        RefreshCards();
    }

    private void DeleteCard()
    {
        if (SelectedDeck is not { } deck || SelectedCard is not { } card) return;
        if (MessageBox.Show(this, "Удалить выбранную карточку?", "Удаление",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        _manager.RemoveCard(deck, card);
        RefreshDecks(deck);
    }

    private void Study(StudyMode mode)
    {
        if (SelectedDeck is not { } deck)
        {
            Warn("Сначала выберите колоду.");
            return;
        }
        if (deck.Cards.Count == 0)
        {
            Warn("В колоде нет карточек.");
            return;
        }

        using var form = new TrainingForm(deck, mode);
        form.ShowDialog(this);

        if (mode == StudyMode.Training)
        {
            _manager.MarkChanged();   // статистика колоды изменилась
            RefreshCards();
        }
    }

    // =================================================================== файл: сохранение и загрузка состояния

    private void LoadFile(string path)
    {
        try
        {
            _manager.Load(path);
            _currentFile = path;
            _settings.LastFile = path;
            SaveSettings();
            RefreshDecks();
            lblStatus.Text = "Загружено: " + path;
        }
        catch (Exception ex)
        {
            Warn("Не удалось загрузить файл:\n" + ex.Message);
        }
    }

    private void OpenFile()
    {
        if (!ConfirmDiscard()) return;

        using var dialog = new OpenFileDialog { Filter = DataFilter };
        if (dialog.ShowDialog(this) == DialogResult.OK) LoadFile(dialog.FileName);
    }

    private bool Save()
    {
        try
        {
            _manager.Save(_currentFile);
            _settings.LastFile = _currentFile;
            SaveSettings();
            lblStatus.Text = "Сохранено: " + _currentFile;
            return true;
        }
        catch (Exception ex)
        {
            Warn("Не удалось сохранить файл:\n" + ex.Message);
            return false;
        }
    }

    private bool SaveAs()
    {
        using var dialog = new SaveFileDialog { Filter = DataFilter, FileName = Path.GetFileName(_currentFile) };
        if (dialog.ShowDialog(this) != DialogResult.OK) return false;

        _currentFile = dialog.FileName;
        return Save();
    }

    /// <summary>Если есть несохранённые изменения — спросить, что делать. false — пользователь отменил действие.</summary>
    private bool ConfirmDiscard()
    {
        if (!_manager.IsDirty) return true;

        var answer = MessageBox.Show(this, "Есть несохранённые изменения. Сохранить их?", "FlashCards",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        return answer switch
        {
            DialogResult.Yes => Save(),
            DialogResult.No => true,
            _ => false
        };
    }

    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!ConfirmDiscard())
        {
            e.Cancel = true;
            return;
        }
        SaveSettings();
    }

    // =================================================================== служебное

    private void SaveSettings()
    {
        try { _settingsService.Save(_settings); }
        catch { /* настройки — не критично */ }
    }

    private void UpdateStatus()
    {
        Text = "FlashCards — " + Path.GetFileName(_currentFile) + (_manager.IsDirty ? " *" : "");
        lblStatus.Text = $"Файл: {_currentFile}   |   колод: {_manager.Decks.Count}" + (_manager.IsDirty ? "   |   есть несохранённые изменения" : "");
    }

    private void Warn(string message)
        => MessageBox.Show(this, message, "FlashCards", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
