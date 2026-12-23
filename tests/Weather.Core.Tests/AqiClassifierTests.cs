using Weather.Core.Models;
using Weather.Core.Weather;

namespace Weather.Core.Tests;

public class AqiClassifierTests
{
    [Theory]
    [InlineData(0, AqiCategory.Good, "Good")]
    [InlineData(50, AqiCategory.Good, "Good")]
    [InlineData(51, AqiCategory.Moderate, "Moderate")]
    [InlineData(100, AqiCategory.Moderate, "Moderate")]
    [InlineData(101, AqiCategory.UnhealthyForSensitiveGroups, "Unhealthy for Sensitive Groups")]
    [InlineData(150, AqiCategory.UnhealthyForSensitiveGroups, "Unhealthy for Sensitive Groups")]
    [InlineData(151, AqiCategory.Unhealthy, "Unhealthy")]
    [InlineData(200, AqiCategory.Unhealthy, "Unhealthy")]
    [InlineData(201, AqiCategory.VeryUnhealthy, "Very Unhealthy")]
    [InlineData(300, AqiCategory.VeryUnhealthy, "Very Unhealthy")]
    [InlineData(301, AqiCategory.Hazardous, "Hazardous")]
    [InlineData(450, AqiCategory.Hazardous, "Hazardous")]
    public void Classify_UsesEpaBreakpoints(int aqi, AqiCategory category, string label)
    {
        var band = AqiClassifier.Classify(aqi);
        Assert.Equal(category, band.Category);
        Assert.Equal(label, band.Label);
    }

    [Fact]
    public void Classify_NegativeValues_AreTreatedAsGood()
    {
        Assert.Equal(AqiCategory.Good, AqiClassifier.Classify(-5).Category);
    }
}
