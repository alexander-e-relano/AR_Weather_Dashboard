namespace Weather.Core.Models;

public sealed record MoonInfo(
    double Phase,
    double Illumination,
    string Name,
    double AgeDays);
