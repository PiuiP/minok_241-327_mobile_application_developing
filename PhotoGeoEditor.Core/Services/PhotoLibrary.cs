using System.Collections.ObjectModel;

namespace PhotoGeoEditor.Core;

/// <summary>Коллекция открытых фотографий и операции над ней. Не зависит от типа интерфейса.</summary>
public sealed class PhotoLibrary
{
    public static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".tif", ".tiff" };

    private readonly IGeoMetadataService _metadata;

    public PhotoLibrary(IGeoMetadataService metadata) => _metadata = metadata;

    /// <summary>Коллекция с событием CollectionChanged — интерфейс подписывается и сам обновляется.</summary>
    public ObservableCollection<PhotoItem> Photos { get; } = new();

    public static bool IsSupported(string path)
        => SupportedExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);

    /// <summary>Все поддерживаемые изображения в папке (без вложенных папок).</summary>
    public static IEnumerable<string> EnumerateImages(string folder)
        => Directory.EnumerateFiles(folder)
            .Where(IsSupported)
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase);

    /// <summary>Читает EXIF и создаёт PhotoItem, но в коллекцию не добавляет (можно вызывать из фонового потока).</summary>
    public PhotoItem ReadItem(string path) => new(path, _metadata.Read(path));

    public bool Add(PhotoItem item)
    {
        if (Photos.Any(p => string.Equals(p.FilePath, item.FilePath, StringComparison.OrdinalIgnoreCase)))
            return false;
        Photos.Add(item);
        return true;
    }

    public void Clear() => Photos.Clear();

    /// <summary>Записывает изменённые фотографии прямо в файлы. Ошибка в одном файле не останавливает остальные.</summary>
    public (int Saved, List<string> Errors) SaveChanges()
    {
        var saved = 0;
        var errors = new List<string>();

        foreach (var item in Photos.Where(p => p.IsModified).ToList())
        {
            try
            {
                _metadata.Write(item.FilePath, item.ToGeoData());
                item.AcceptSaved();
                saved++;
            }
            catch (Exception ex)
            {
                errors.Add($"{item.FileName}: {ex.Message}");
            }
        }

        return (saved, errors);
    }
}
