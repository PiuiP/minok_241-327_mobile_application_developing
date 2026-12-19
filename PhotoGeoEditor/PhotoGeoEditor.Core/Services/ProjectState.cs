using System.Text.Json;

namespace PhotoGeoEditor.Core;

/// <summary>Положение карты (центр и масштаб).</summary>
public sealed class MapView
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int Zoom { get; set; }
}

/// <summary>Состояние одной фотографии в сохранённом проекте: путь к файлу и текущие (возможно, изменённые) геоданные.</summary>
public sealed class PhotoState
{
    public string Path { get; set; } = "";
    public GeoData Geo { get; set; } = new();
}

/// <summary>Состояние работающего приложения: что открыто, какие правки сделаны, где стоит карта.</summary>
public sealed class ProjectState
{
    public MapView? Map { get; set; }
    public List<PhotoState> Photos { get; set; } = new();
}

/// <summary>Сохранение и загрузка состояния в JSON-файл (*.pgeo.json).</summary>
public sealed class ProjectStateService
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public ProjectState Capture(PhotoLibrary library, MapView? view)
    {
        var state = new ProjectState { Map = view };
        foreach (var p in library.Photos)
            state.Photos.Add(new PhotoState { Path = p.FilePath, Geo = p.ToGeoData() });
        return state;
    }

    public void Save(string path, ProjectState state)
        => File.WriteAllText(path, JsonSerializer.Serialize(state, Options));

    public ProjectState Load(string path)
        => JsonSerializer.Deserialize<ProjectState>(File.ReadAllText(path), Options)
           ?? throw new InvalidDataException("Project file is empty.");

    /// <summary>
    /// Заменяет содержимое библиотеки фотографиями из состояния. Исходные значения берутся из файлов,
    /// а правки из проекта накладываются сверху (поэтому изменённые фото снова помечены как изменённые).
    /// Возвращает список файлов, которые не удалось открыть.
    /// </summary>
    public List<string> Restore(PhotoLibrary library, ProjectState state)
    {
        var problems = new List<string>();
        library.Clear();

        foreach (var ps in state.Photos)
        {
            try
            {
                var item = library.ReadItem(ps.Path);
                item.ApplyGeo(ps.Geo);
                library.Add(item);
            }
            catch (Exception ex)
            {
                problems.Add($"{ps.Path}: {ex.Message}");
            }
        }

        return problems;
    }
}
