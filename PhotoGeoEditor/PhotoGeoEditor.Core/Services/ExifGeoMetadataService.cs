using System.Globalization;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Metadata.Profiles.Exif;

namespace PhotoGeoEditor.Core;

/// <summary>Реализация IGeoMetadataService на SixLabors.ImageSharp (JPEG, PNG, WebP, TIFF).</summary>
public sealed class ExifGeoMetadataService : IGeoMetadataService
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    // Все GPS-теги, которыми мы управляем. Перед записью сначала удаляем их, потом пишем нужные.
    private static readonly ExifTag[] GpsTags =
    {
        ExifTag.GPSVersionID,
        ExifTag.GPSLatitude, ExifTag.GPSLatitudeRef,
        ExifTag.GPSLongitude, ExifTag.GPSLongitudeRef,
        ExifTag.GPSAltitude, ExifTag.GPSAltitudeRef,
        ExifTag.GPSImgDirection, ExifTag.GPSImgDirectionRef,
        ExifTag.GPSTimestamp, ExifTag.GPSDateStamp,
        ExifTag.GPSProcessingMethod, ExifTag.GPSMapDatum
    };

    // ---------------------------------------------------------------- чтение

    public GeoData Read(string path)
    {
        // Identify читает только заголовок и метаданные, пиксели не декодирует — это быстро.
        var exif = Image.Identify(path).Metadata.ExifProfile;
        if (exif is null) return new GeoData();

        double? altitude = ReadRational(exif, ExifTag.GPSAltitude);
        if (altitude.HasValue && exif.TryGetValue(ExifTag.GPSAltitudeRef, out var altRef) && altRef.Value == 1)
            altitude = -altitude.Value; // 1 = ниже уровня моря

        string? method = null;
        if (exif.TryGetValue(ExifTag.GPSProcessingMethod, out var pm))
        {
            var text = pm.Value.Text.Trim('\0', ' ');
            if (text.Length > 0) method = text;
        }

        return new GeoData
        {
            Latitude = ReadCoordinate(exif, ExifTag.GPSLatitude, ExifTag.GPSLatitudeRef, "S"),
            Longitude = ReadCoordinate(exif, ExifTag.GPSLongitude, ExifTag.GPSLongitudeRef, "W"),
            Altitude = altitude,
            Direction = ReadRational(exif, ExifTag.GPSImgDirection),
            GpsTimeUtc = ReadGpsTime(exif),
            ProcessingMethod = method
        };
    }

    /// <summary>Координата в EXIF = три рациональных числа (градусы, минуты, секунды) + буква полушария.</summary>
    private static double? ReadCoordinate(ExifProfile exif, ExifTag<Rational[]> valueTag, ExifTag<string> refTag, string negativeRef)
    {
        if (!exif.TryGetValue(valueTag, out var value) || value.Value is not { Length: 3 } r) return null;

        var result = GeoMath.FromDms(r[0].ToDouble(), r[1].ToDouble(), r[2].ToDouble());
        if (!double.IsFinite(result)) return null;

        if (exif.TryGetValue(refTag, out var hemisphere) &&
            string.Equals(hemisphere.Value?.Trim(), negativeRef, StringComparison.OrdinalIgnoreCase))
            result = -result;

        return result;
    }

    private static double? ReadRational(ExifProfile exif, ExifTag<Rational> tag)
    {
        if (!exif.TryGetValue(tag, out var value)) return null;
        var d = value.Value.ToDouble();
        return double.IsFinite(d) ? d : null;
    }

    private static DateTime? ReadGpsTime(ExifProfile exif)
    {
        if (!exif.TryGetValue(ExifTag.GPSDateStamp, out var dateStamp) ||
            !exif.TryGetValue(ExifTag.GPSTimestamp, out var timeStamp)) return null;

        if (timeStamp.Value is not { Length: 3 } t) return null;
        if (!DateTime.TryParseExact(dateStamp.Value, "yyyy:MM:dd", Invariant, DateTimeStyles.None, out var date)) return null;

        var time = date.AddHours(t[0].ToDouble()).AddMinutes(t[1].ToDouble()).AddSeconds(t[2].ToDouble());
        return DateTime.SpecifyKind(time, DateTimeKind.Utc);
    }

    // ---------------------------------------------------------------- запись

    public void Write(string path, GeoData data)
    {
        // Пишем во временный файл рядом (с тем же расширением — по нему ImageSharp выбирает кодер)
        // и только потом заменяем оригинал: если что-то упадёт, файл останется целым.
        var fullPath = Path.GetFullPath(path);
        var temp = Path.Combine(Path.GetDirectoryName(fullPath)!,
            Path.GetFileNameWithoutExtension(fullPath) + ".pgeo-tmp" + Path.GetExtension(fullPath));

        try
        {
            using (var image = Image.Load(fullPath))
            {
                // Если EXIF в файле уже есть — правим его на месте. Если нет — создаём новый профиль:
                // присвоить ImageSharp пустой профиль нельзя (ArgumentException), поэтому его
                // подключаем к изображению только после того, как в нём появились значения.
                var existing = image.Metadata.ExifProfile;
                var exif = existing ?? new ExifProfile();

                foreach (var tag in GpsTags) exif.RemoveValue(tag);

                if (data.HasPosition)
                {
                    exif.SetValue(ExifTag.GPSVersionID, new byte[] { 2, 3, 0, 0 });
                    WriteCoordinate(exif, ExifTag.GPSLatitude, ExifTag.GPSLatitudeRef, data.Latitude!.Value, "N", "S");
                    WriteCoordinate(exif, ExifTag.GPSLongitude, ExifTag.GPSLongitudeRef, data.Longitude!.Value, "E", "W");
                    exif.SetValue(ExifTag.GPSMapDatum, "WGS-84");

                    if (data.Altitude is { } alt)
                    {
                        exif.SetValue(ExifTag.GPSAltitude, ToRational(Math.Abs(alt), 100));
                        exif.SetValue(ExifTag.GPSAltitudeRef, (byte)(alt < 0 ? 1 : 0));
                    }

                    if (data.Direction is { } dir)
                    {
                        exif.SetValue(ExifTag.GPSImgDirection, ToRational(GeoMath.NormalizeDirection(dir), 100));
                        exif.SetValue(ExifTag.GPSImgDirectionRef, "T"); // T = относительно истинного севера
                    }

                    if (data.GpsTimeUtc is { } t)
                    {
                        exif.SetValue(ExifTag.GPSDateStamp, t.ToString("yyyy:MM:dd", Invariant));
                        exif.SetValue(ExifTag.GPSTimestamp, new[]
                        {
                            new Rational((uint)t.Hour, 1),
                            new Rational((uint)t.Minute, 1),
                            ToRational(t.Second, 1)
                        });
                    }

                    if (!string.IsNullOrWhiteSpace(data.ProcessingMethod))
                        exif.SetValue(ExifTag.GPSProcessingMethod, new EncodedString(data.ProcessingMethod));
                }

                if (existing is null && exif.Values.Count > 0)
                    image.Metadata.ExifProfile = exif;

                image.Save(temp);
            }

            File.Move(temp, fullPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    private static void WriteCoordinate(ExifProfile exif, ExifTag<Rational[]> valueTag, ExifTag<string> refTag,
        double value, string positiveRef, string negativeRef)
    {
        var (d, m, s) = GeoMath.ToDms(value);
        exif.SetValue(valueTag, new[]
        {
            new Rational((uint)d, 1),
            new Rational((uint)m, 1),
            ToRational(s, 10000)
        });
        exif.SetValue(refTag, value >= 0 ? positiveRef : negativeRef);
    }

    private static Rational ToRational(double value, uint denominator)
        => new((uint)Math.Round(value * denominator), denominator);
}