using PhotoGeoEditor.Core;
using Xunit;

namespace PhotoGeoEditor.Tests;

public class GeoMathTests
{
    [Theory]
    [InlineData(55.753900)]
    [InlineData(37.620800)]
    [InlineData(0.0)]
    [InlineData(89.999999)]
    [InlineData(12.9999999)] // секунды почти 60 — проверка «переноса» разряда
    public void Dms_roundtrip_keeps_value(double value)
    {
        var (d, m, s) = GeoMath.ToDms(value);
        Assert.InRange(m, 0, 59);
        Assert.InRange(s, 0.0, 59.9999);
        Assert.Equal(value, GeoMath.FromDms(d, m, s), 5);
    }

    [Theory]
    [InlineData(-90, 270)]
    [InlineData(370, 10)]
    [InlineData(360, 0)]
    [InlineData(45.5, 45.5)]
    public void Direction_is_normalized(double input, double expected)
        => Assert.Equal(expected, GeoMath.NormalizeDirection(input), 6);

    [Theory]
    [InlineData(190, -170)]
    [InlineData(-190, 170)]
    [InlineData(37.62, 37.62)]
    public void Longitude_is_wrapped(double input, double expected)
        => Assert.Equal(expected, GeoMath.NormalizeLongitude(input), 6);

    [Fact]
    public void Validation_of_ranges()
    {
        Assert.True(GeoMath.IsValidLatitude(90));
        Assert.False(GeoMath.IsValidLatitude(90.1));
        Assert.True(GeoMath.IsValidLongitude(-180));
        Assert.False(GeoMath.IsValidLongitude(180.5));
    }

    [Fact]
    public void Dms_is_formatted_with_hemisphere()
    {
        Assert.EndsWith("S", GeoMath.FormatDms(-33.865143, isLatitude: true));
        Assert.EndsWith("W", GeoMath.FormatDms(-70.5, isLatitude: false));
        Assert.EndsWith("E", GeoMath.FormatDms(37.62, isLatitude: false));
    }
}
