using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace PhotoGeoEditor.Core;

/// <summary>
/// Создаёт тестовые «фотографии» (цветные картинки) с GPS в EXIF вокруг центра Москвы.
/// Последняя картинка намеренно без координат — на ней можно проверить «поставить фото на карту».
/// </summary>
public static class SampleGenerator
{
    public static List<string> Generate(string folder, int count, IGeoMetadataService metadata, int seed = 42)
    {
        Directory.CreateDirectory(folder);
        var random = new Random(seed);
        var paths = new List<string>();

        for (var i = 1; i <= count; i++)
        {
            var path = Path.Combine(folder, $"photo_{i:00}.jpg");

            var color = Rgba32.ParseHex(Palette[(i - 1) % Palette.Length]);
            using (var image = new Image<Rgba32>(320, 240, color))
                image.SaveAsJpeg(path);

            var withoutGps = count >= 3 && i == count;
            var geo = withoutGps
                ? new GeoData()
                : new GeoData
                {
                    Latitude = Math.Round(55.7539 + (random.NextDouble() - 0.5) * 0.06, 6),
                    Longitude = Math.Round(37.6208 + (random.NextDouble() - 0.5) * 0.10, 6),
                    Altitude = Math.Round(130 + random.NextDouble() * 40, 1),
                    Direction = Math.Round(random.NextDouble() * 360, 1),
                    GpsTimeUtc = DateTime.SpecifyKind(DateTime.Today.AddHours(7).AddMinutes(i * 7), DateTimeKind.Utc),
                    ProcessingMethod = "GPS"
                };

            metadata.Write(path, geo);
            paths.Add(path);
        }

        return paths;
    }

    private static readonly string[] Palette =
    {
        "E57373", "64B5F6", "81C784", "FFD54F", "BA68C8", "4DB6AC", "FF8A65", "A1887F"
    };
}
