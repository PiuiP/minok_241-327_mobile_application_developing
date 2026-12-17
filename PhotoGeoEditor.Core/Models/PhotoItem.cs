namespace PhotoGeoEditor.Core;

/// <summary>
/// Одна фотография в программе: путь к файлу + изменяемые геоданные.
/// Original хранит значения, которые сейчас записаны в файле: по ним видно, что изменено, и можно откатить правки.
/// </summary>
public sealed class PhotoItem : ObservableObject
{
    private double? _latitude;
    private double? _longitude;
    private double? _altitude;
    private double? _direction;
    private DateTime? _gpsTimeUtc;
    private string? _processingMethod;

    public PhotoItem(string filePath, GeoData original)
    {
        FilePath = Path.GetFullPath(filePath);
        Original = original;
        ApplyGeo(original);
    }

    public Guid Id { get; } = Guid.NewGuid();

    public string FilePath { get; }

    public string FileName => Path.GetFileName(FilePath);

    /// <summary>Значения, которые сейчас записаны в файле.</summary>
    public GeoData Original { get; private set; }

    public double? Latitude
    {
        get => _latitude;
        set { if (SetField(ref _latitude, value)) NotifyDerived(); }
    }

    public double? Longitude
    {
        get => _longitude;
        set { if (SetField(ref _longitude, value)) NotifyDerived(); }
    }

    public double? Altitude
    {
        get => _altitude;
        set { if (SetField(ref _altitude, value)) NotifyDerived(); }
    }

    public double? Direction
    {
        get => _direction;
        set { if (SetField(ref _direction, value)) NotifyDerived(); }
    }

    public DateTime? GpsTimeUtc
    {
        get => _gpsTimeUtc;
        set { if (SetField(ref _gpsTimeUtc, value)) NotifyDerived(); }
    }

    public string? ProcessingMethod
    {
        get => _processingMethod;
        set { if (SetField(ref _processingMethod, value)) NotifyDerived(); }
    }

    public bool HasPosition => _latitude.HasValue && _longitude.HasValue;

    /// <summary>Текущие значения отличаются от тех, что записаны в файле.</summary>
    public bool IsModified => !ToGeoData().Equals(Original);

    /// <summary>Переместить фото в новую точку (вызывается, когда маркер перетащили мышкой).</summary>
    public void MoveTo(double latitude, double longitude)
    {
        Latitude = Math.Round(Math.Clamp(latitude, -90, 90), 6);
        Longitude = Math.Round(GeoMath.NormalizeLongitude(longitude), 6);
    }

    /// <summary>Откатить правки к значениям из файла.</summary>
    public void Revert() => ApplyGeo(Original);

    /// <summary>Выставить текущие значения (Original не меняется) — нужно при загрузке состояния.</summary>
    public void ApplyGeo(GeoData data)
    {
        Latitude = data.Latitude;
        Longitude = data.Longitude;
        Altitude = data.Altitude;
        Direction = data.Direction;
        GpsTimeUtc = data.GpsTimeUtc;
        ProcessingMethod = data.ProcessingMethod;
    }

    /// <summary>Вызывается после записи в файл: текущие значения становятся «исходными».</summary>
    public void AcceptSaved()
    {
        Original = ToGeoData();
        NotifyDerived();
    }

    public GeoData ToGeoData() => new()
    {
        Latitude = _latitude,
        Longitude = _longitude,
        Altitude = _altitude,
        Direction = _direction,
        GpsTimeUtc = _gpsTimeUtc,
        ProcessingMethod = _processingMethod
    };

    private void NotifyDerived()
    {
        OnPropertyChanged(nameof(IsModified));
        OnPropertyChanged(nameof(HasPosition));
    }
}
