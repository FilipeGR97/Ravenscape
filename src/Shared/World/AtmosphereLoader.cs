using System.Text.RegularExpressions;
using Ravenscape.Shared.Data;

namespace Ravenscape.Shared.World;

/// <summary>Reads data/world/atmosphere.json: one profile per kind of place.</summary>
public static partial class AtmosphereLoader
{
    public static string FilePath(string dataDirectory) => Path.Combine(dataDirectory, "world", "atmosphere.json");

    public static Catalog<AtmosphereProfile> Load(string dataDirectory)
    {
        string path = FilePath(dataDirectory);
        var file = DataJson.Deserialize<AtmosphereFile>(DataJson.ReadFile(path), path);
        var profiles = (file.Profiles ?? new List<ProfileEntry>())
            .Select((entry, i) => Build(entry, $"{path}: profiles[{i}]"))
            .ToList();
        try
        {
            return new Catalog<AtmosphereProfile>(profiles, p => p.Id, "atmosphere profile");
        }
        catch (GameDataException ex)
        {
            throw new GameDataException($"{path}: {ex.Message}", ex);
        }
    }

    private static AtmosphereProfile Build(ProfileEntry e, string where) => new(
        DataIds.Require(e.Id, where),
        Color(e.SunColor, where, "sunColor"),
        Range(e.SunEnergy, 0f, 4f, where, "sunEnergy"),
        Color(e.AmbientColor, where, "ambientColor"),
        Range(e.AmbientEnergy, 0f, 4f, where, "ambientEnergy"),
        Color(e.FogColor, where, "fogColor"),
        Range(e.FogDensity, 0f, 0.2f, where, "fogDensity"),
        Color(e.SkyTopColor, where, "skyTopColor"),
        Color(e.SkyHorizonColor, where, "skyHorizonColor"),
        Range(e.MinBrightness, 0.05f, 1f, where, "minBrightness"));

    private static string Color(string? value, string where, string field)
    {
        if (value is null || !HexColor().IsMatch(value))
            throw new GameDataException($"{where}: '{field}' must be a colour like \"#A1B2C3\".");
        return value;
    }

    private static float Range(float? value, float min, float max, string where, string field)
    {
        if (value is not float number || number < min || number > max)
            throw new GameDataException($"{where}: '{field}' must be a number from {min} to {max}.");
        return number;
    }

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex HexColor();

    private sealed class AtmosphereFile
    {
        public List<ProfileEntry>? Profiles { get; set; }
    }

    private sealed class ProfileEntry
    {
        public string? Id { get; set; }

        public string? SunColor { get; set; }

        public float? SunEnergy { get; set; }

        public string? AmbientColor { get; set; }

        public float? AmbientEnergy { get; set; }

        public string? FogColor { get; set; }

        public float? FogDensity { get; set; }

        public string? SkyTopColor { get; set; }

        public string? SkyHorizonColor { get; set; }

        public float? MinBrightness { get; set; }
    }
}
