namespace Ravenscape.Shared.World;

/// <summary>
/// Look of a region at midday (art bible, section 10): sun, ambient light, fog and sky.
/// Colours are "#RRGGBB" strings so the data stays engine-free; the client converts them.
/// <see cref="MinBrightness"/> keeps dark places readable: the player must always see enough to play.
/// </summary>
public sealed record AtmosphereProfile(
    string Id,
    string SunColor,
    float SunEnergy,
    string AmbientColor,
    float AmbientEnergy,
    string FogColor,
    float FogDensity,
    string SkyTopColor,
    string SkyHorizonColor,
    float MinBrightness);
