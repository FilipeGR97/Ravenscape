using Ravenscape.Shared.Combat;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Gathering;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.Skills;
using Ravenscape.Shared.Text;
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

        // There is a single world map that grows over time (owner's decision).
        Collect(errors, () => WorldMapLoader.Load(WorldPaths.MapFile(dataDirectory, WorldRules.StartingMapId)));
        Collect(errors, () => CombatRulesLoader.Load(CombatRulesLoader.FilePath(dataDirectory)));
        Collect(errors, () => SkillCatalogLoader.Load(dataDirectory));
        Collect(errors, () => ItemCatalogLoader.Load(dataDirectory));
        Collect(errors, () => GatheringDataLoader.LoadResourceNodes(dataDirectory));
        Collect(errors, () => GatheringDataLoader.LoadFires(dataDirectory));
        Collect(errors, () => GameTextCatalog.Load(dataDirectory));
        Collect(errors, () => StartingKitLoader.LoadTools(dataDirectory));
        Collect(errors, () => AtmosphereLoader.Load(dataDirectory));
        Collect(errors, () => RunEnergyLoader.Load(dataDirectory));

        // Cross-references only make sense once every file loads on its own.
        if (errors.Count == 0)
            Collect(errors, () => GameContent.Load(dataDirectory, WorldRules.StartingMapId));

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
}
