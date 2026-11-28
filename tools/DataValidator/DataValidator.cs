using Ravenscape.Shared.Combat;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Skills;
using Ravenscape.Shared.World;

namespace Ravenscape.DataValidator;

/// <summary>
/// Checks every data file the game reads. Uses the same loaders as the game, so anything
/// that passes here also loads in the game. Run before committing changes to data/.
/// </summary>
public static class DataValidator
{
    public static IReadOnlyList<string> Validate(string dataDirectory)
    {
        var errors = new List<string>();
        if (!Directory.Exists(dataDirectory))
        {
            errors.Add($"Data folder not found: {dataDirectory}");
            return errors;
        }

        ValidateMaps(Path.Combine(dataDirectory, "world"), errors);
        Collect(errors, () => CombatRulesLoader.Load(CombatRulesLoader.FilePath(dataDirectory)));
        Collect(errors, () => SkillCatalogLoader.Load(dataDirectory));
        return errors;
    }

    private static void Collect(List<string> errors, Action load)
    {
        try
        {
            load();
        }
        catch (GameDataException ex)
        {
            errors.Add(ex.Message);
        }
    }

    private static void ValidateMaps(string worldDirectory, List<string> errors)
    {
        if (!Directory.Exists(worldDirectory))
            return;

        var ids = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (string file in Directory.EnumerateFiles(worldDirectory, "*.json").Order(StringComparer.Ordinal))
        {
            WorldMap map;
            try
            {
                map = WorldMapLoader.Load(file);
            }
            catch (GameDataException ex)
            {
                errors.Add(ex.Message);
                continue;
            }

            // The game finds a map by id (WorldPaths.MapFile), so the file name must match it.
            string expectedName = map.Id + ".json";
            if (!string.Equals(Path.GetFileName(file), expectedName, StringComparison.Ordinal))
                errors.Add($"{file}: map id '{map.Id}' requires the file to be named '{expectedName}'.");

            if (ids.TryGetValue(map.Id, out string? other))
                errors.Add($"{file}: map id '{map.Id}' is already used by {other}.");
            else
                ids[map.Id] = file;
        }
    }
}
