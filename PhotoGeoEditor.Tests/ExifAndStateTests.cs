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
            ProcessingMethod = "MANUAL",
            MapDatum = "WGS-84"
        };

        _service.Write(path, path, data);
        var back = _service.Read(path);

        Assert.Equal(data.Latitude!.Value, back.Latitude!.Value, 5);
        Assert.Equal(data.Longitude!.Value, back.Longitude!.Value, 5);
        Assert.Equal(-12.5, back.Altitude!.Value, 1);
        Assert.Equal(271.5, back.Direction!.Value, 1);
        Assert.Equal(time, back.GpsTimeUtc);
        Assert.Equal("MANUAL", back.ProcessingMethod);
        Assert.Equal("WGS-84", back.MapDatum);
    }

    [Fact]
    public void Writing_empty_geodata_removes_position()
    {
        var path = SampleGenerator.Generate(_dir, 3, _service)[0];
        Assert.True(_service.Read(path).HasPosition);

        _service.Write(path, path, new GeoData());

        Assert.False(_service.Read(path).HasPosition);
    }

    [Fact]
    public void Save_copies_mode_leaves_original_untouched()
    {
        SampleGenerator.Generate(_dir, 3, _service);
        var library = new PhotoLibrary(_service);
        foreach (var f in PhotoLibrary.EnumerateImages(_dir, recursive: false)) library.Add(library.ReadItem(f));

        var photo = library.Photos[0];
        var originalLat = photo.Original.Latitude!.Value;
        photo.MoveTo(10.5, 20.25);
        Assert.True(photo.IsModified);

        var result = library.WriteChanges(WriteMode.SaveCopies);

        Assert.Equal(1, result.Saved);
        Assert.Empty(result.Errors);
        Assert.Equal(originalLat, _service.Read(photo.FilePath).Latitude!.Value, 6);

        var copy = Path.Combine(_dir, PhotoLibrary.OutputFolderName, photo.FileName);
        Assert.True(File.Exists(copy));
        Assert.Equal(10.5, _service.Read(copy).Latitude!.Value, 5);
    }

    [Fact]
    public void Overwrite_mode_updates_file_and_clears_modified_flag()
    {
        SampleGenerator.Generate(_dir, 3, _service);
        var library = new PhotoLibrary(_service);
        var photo = library.ReadItem(Path.Combine(_dir, "photo_01.jpg"));
        library.Add(photo);

        photo.MoveTo(1.25, 2.5);
        library.WriteChanges(WriteMode.Overwrite);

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
        foreach (var f in PhotoLibrary.EnumerateImages(_dir, recursive: false)) library.Add(library.ReadItem(f));
        library.Photos[1].MoveTo(48.8566, 2.3522);

        var stateService = new ProjectStateService();
        var statePath = Path.Combine(_dir, "test.pgeo.json");
        var view = new MapView { Latitude = 48.85, Longitude = 2.35, Zoom = 12 };
        stateService.Save(statePath, stateService.Capture(library, view, library.Photos[1].FilePath));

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

    [Fact]
    public void Exporters_write_files()
    {
        var paths = SampleGenerator.Generate(_dir, 3, _service);
        var items = paths.Select(p => new PhotoItem(p, _service.Read(p))).ToList();

        var geo = Path.Combine(_dir, "out.geojson");
        var csv = Path.Combine(_dir, "out.csv");
        Exporters.ByName("geojson")!.Export(items, geo);
        Exporters.ByName("csv")!.Export(items, csv);

        Assert.Contains("FeatureCollection", File.ReadAllText(geo));
        Assert.Equal(1 + items.Count, File.ReadAllLines(csv).Length); // заголовок + строки
    }
}
