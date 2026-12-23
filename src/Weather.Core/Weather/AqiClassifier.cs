using Weather.Core.Models;

namespace Weather.Core.Weather;

public static class AqiClassifier
{
    public static AqiBand Classify(int usAqi)
    {
        var aqi = Math.Max(0, usAqi);
        return aqi switch
        {
            <= 50 => new AqiBand(AqiCategory.Good, "Good", "Good", 0, 50),
            <= 100 => new AqiBand(AqiCategory.Moderate, "Moderate", "Moderate", 51, 100),
            <= 150 => new AqiBand(AqiCategory.UnhealthyForSensitiveGroups, "Unhealthy for Sensitive Groups", "Sensitive", 101, 150),
            <= 200 => new AqiBand(AqiCategory.Unhealthy, "Unhealthy", "Unhealthy", 151, 200),
            <= 300 => new AqiBand(AqiCategory.VeryUnhealthy, "Very Unhealthy", "Very unhealthy", 201, 300),
            _ => new AqiBand(AqiCategory.Hazardous, "Hazardous", "Hazardous", 301, 500)
        };
    }

    public static string CssClass(AqiCategory category) => category switch
    {
        AqiCategory.Good => "aqi-good",
        AqiCategory.Moderate => "aqi-moderate",
        AqiCategory.UnhealthyForSensitiveGroups => "aqi-sensitive",
        AqiCategory.Unhealthy => "aqi-unhealthy",
        AqiCategory.VeryUnhealthy => "aqi-very-unhealthy",
        _ => "aqi-hazardous"
    };
}
