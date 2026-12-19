namespace PhotoGeoEditor.Core;

/// <summary>Чтение и запись геоданных фотографии. Интерфейс позволяет подменить реализацию (например, в тестах).</summary>
public interface IGeoMetadataService
{
    GeoData Read(string path);

    /// <summary>Записывает геоданные в EXIF самого файла.</summary>
    void Write(string path, GeoData data);
}
