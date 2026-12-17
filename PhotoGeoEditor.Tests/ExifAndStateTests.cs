using PhotoGeoEditor.Core;
using Xunit;

namespace PhotoGeoEditor.Tests;

/// <summary>Проверяют реальную запись/чтение EXIF в JPEG и сохранение состояния. Файлы создаются во временной папке.</summary>
public sealed class ExifAndStateTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "pgeo_tests_" + Guid.NewGuid().ToString("N"));
    private readonly ExifGeoMetadataService _service = new();

    public ExifAndStateTests() => Directory.CreateDirectory(_dir);

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { /* не критично */ }
    }

    [Fact]
    public void Sample_generator_creates_photos_and_last_has_no_gps()
    {
        var paths = SampleGenerator.Generate(_dir, 4, _service);

        Assert.Equal(4, paths.Count);
        Assert.All(paths.Take(3), p => Assert.True(_service.Read(p).HasPosition));
        Assert.False(_service.Read(paths[3]).HasPosition);
    }

    [Fact]
    public void Written_gps_can_be_read_back()
    {
        var path = SampleGenerator.Generate(_dir, 3, _service)[0];
        var time = new DateTime(2026, 11, 18, 9, 30, 15, DateTimeKind.Utc);
        var data = new GeoData
        {
            Latitude = -33.865143,
            Longitude = 151.2099,
            Altitude = -12.5,
            Direction = 271.5,
            GpsTimeUtc = time,
            ProcessingMethod = "MANUAL"
        };

        _service.Write(path, data);
        var back = _service.Read(path);

        Assert.Equal(data.Latitude!.Value, back.Latitude!.Value, 5);
        Assert.Equal(data.Longitude!.Value, back.Longitude!.Value, 5);
        Assert.Equal(-12.5, back.Altitude!.Value, 1);
        Assert.Equal(271.5, back.Direction!.Value, 1);
        Assert.Equal(time, back.GpsTimeUtc);
        Assert.Equal("MANUAL", back.ProcessingMethod);
    }

    [Fact]
    public void Writing_empty_geodata_removes_position()
    {
        var path = SampleGenerator.Generate(_dir, 3, _service)[0];
        Assert.True(_service.Read(path).HasPosition);

        _service.Write(path, new GeoData());

        Assert.False(_service.Read(path).HasPosition);
    }

    [Fact]
    public void Save_changes_writes_file_and_clears_modified_flag()
    {
        SampleGenerator.Generate(_dir, 3, _service);
        var library = new PhotoLibrary(_service);
        var photo = library.ReadItem(Path.Combine(_dir, "photo_01.jpg"));
        library.Add(photo);

        photo.MoveTo(1.25, 2.5);
        Assert.True(photo.IsModified);

        var result = library.SaveChanges();

        Assert.Equal(1, result.Saved);
        Assert.Empty(result.Errors);
        Assert.False(photo.IsModified);
        Assert.Equal(1.25, _service.Read(photo.FilePath).Latitude!.Value, 5);
    }

    [Fact]
    public void Revert_restores_original_position()
    {
        var path = SampleGenerator.Generate(_dir, 3, _service)[0];
        var item = new PhotoItem(path, _service.Read(path));
        var lat = item.Latitude;

        item.MoveTo(0, 0);
        Assert.True(item.IsModified);

        item.Revert();
        Assert.False(item.IsModified);
        Assert.Equal(lat, item.Latitude);
    }

    [Fact]
    public void Project_state_roundtrip_keeps_edits()
    {
        SampleGenerator.Generate(_dir, 3, _service);
        var library = new PhotoLibrary(_service);
        foreach (var f in PhotoLibrary.EnumerateImages(_dir)) library.Add(library.ReadItem(f));
        library.Photos[1].MoveTo(48.8566, 2.3522);

        var stateService = new ProjectStateService();
        var statePath = Path.Combine(_dir, "test.pgeo.json");
        var view = new MapView { Latitude = 48.85, Longitude = 2.35, Zoom = 12 };
        stateService.Save(statePath, stateService.Capture(library, view));

        var restored = new PhotoLibrary(_service);
        var loaded = stateService.Load(statePath);
        var problems = stateService.Restore(restored, loaded);

        Assert.Empty(problems);
        Assert.Equal(3, restored.Photos.Count);
        Assert.Equal(12, loaded.Map!.Zoom);
        Assert.Equal(48.8566, restored.Photos[1].Latitude!.Value, 6);
        Assert.True(restored.Photos[1].IsModified);   // правка есть в проекте, но не в файле
        Assert.False(restored.Photos[0].IsModified);
    }
}
