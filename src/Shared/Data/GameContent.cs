using Ravenscape.Shared.Combat;
using Ravenscape.Shared.Gathering;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Skills;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Data;

/// <summary>
/// Everything the game reads from data/, loaded once and cross-checked: every reference
/// (object type, product item, skill, tool, message) must point to something that exists.
/// Client and simulation each load their own copy.
/// </summary>
public sealed class GameContent
{
    private GameContent()
    {
    }

    public required WorldMap Map { get; init; }

    public required SkillCatalog Skills { get; init; }

    public required Catalog<ItemDefinition> Items { get; init; }

    public required Catalog<ResourceNodeDefinition> ResourceNodes { get; init; }

    public required Catalog<FireDefinition> Fires { get; init; }

    public required GameTextCatalog Texts { get; init; }

    public required CombatRules Combat { get; init; }

    public required Catalog<AtmosphereProfile> Atmospheres { get; init; }

    public required RunEnergySettings RunEnergy { get; init; }

    /// <summary>Tools every new character starts with in the tool bag.</summary>
    public required IReadOnlyList<string> StartingTools { get; init; }

    public static GameContent Load(string dataDirectory, string mapId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        var content = new GameContent
        {
            Map = WorldMapLoader.Load(WorldPaths.MapFile(dataDirectory, mapId)),
            Skills = SkillCatalogLoader.Load(dataDirectory),
            Items = ItemCatalogLoader.Load(dataDirectory),
            ResourceNodes = GatheringDataLoader.LoadResourceNodes(dataDirectory),
            Fires = GatheringDataLoader.LoadFires(dataDirectory),
            Texts = GameTextCatalog.Load(dataDirectory),
            Combat = CombatRulesLoader.Load(CombatRulesLoader.FilePath(dataDirectory)),
            Atmospheres = AtmosphereLoader.Load(dataDirectory),
            RunEnergy = RunEnergyLoader.Load(dataDirectory),
            StartingTools = StartingKitLoader.LoadTools(dataDirectory),
        };

        var problems = content.FindBrokenReferences().ToList();
        if (problems.Count > 0)
            throw new GameDataException("Broken data references:\n  " + string.Join("\n  ", problems));
        return content;
    }

    /// <summary>Same content on a different map (tests and tools). The new map's objects are checked too.</summary>
    public GameContent WithMap(WorldMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        var copy = new GameContent
        {
            Map = map,
            Skills = Skills,
            Items = Items,
            ResourceNodes = ResourceNodes,
            Fires = Fires,
            Texts = Texts,
            Combat = Combat,
            Atmospheres = Atmospheres,
            RunEnergy = RunEnergy,
            StartingTools = StartingTools,
        };
        var problems = copy.FindBrokenReferences().ToList();
        if (problems.Count > 0)
            throw new GameDataException("Broken data references:\n  " + string.Join("\n  ", problems));
        return copy;
    }

    public IEnumerable<string> FindBrokenReferences()
    {
        foreach (var placed in Map.Objects)
        {
            if (!ResourceNodes.Contains(placed.TypeId))
                yield return $"map '{Map.Id}': object at {placed.Position} uses unknown type '{placed.TypeId}'.";
        }

        foreach (string atmosphere in Map.Regions.Select(r => r.Atmosphere).Append(Map.DefaultAtmosphere))
        {
            if (!Atmospheres.Contains(atmosphere))
                yield return $"map '{Map.Id}': unknown atmosphere '{atmosphere}'.";
        }

        foreach (var building in Map.Buildings)
        {
            if (!BuildingStyles.All.Contains(building.Style))
                yield return $"map '{Map.Id}': building at ({building.X}, {building.Z}) has unknown style '{building.Style}'. Known: {string.Join(", ", BuildingStyles.All)}.";
        }

        foreach (var decoration in Map.Decorations)
        {
            if (!DecorationKinds.All.Contains(decoration.Kind))
                yield return $"map '{Map.Id}': decoration at {decoration.Position} has unknown type '{decoration.Kind}'. Known: {string.Join(", ", DecorationKinds.All)}.";
        }

        foreach (var node in ResourceNodes.Entries)
        {
            if (!Skills.TryGet(node.SkillId, out _))
                yield return $"resource node '{node.Id}': unknown skill '{node.SkillId}'.";
            if (!Items.TryGet(node.ProductItemId, out var product))
                yield return $"resource node '{node.Id}': unknown product '{node.ProductItemId}'.";
            else if (product.Category == ItemCategory.Tool)
                yield return $"resource node '{node.Id}': product '{product.Id}' is a tool.";
            if (!Items.Entries.Any(i => i.Tool?.Kind == node.Tool))
                yield return $"resource node '{node.Id}': no item is a {node.Tool} tool.";
            foreach (string key in new[] { GameTextKeys.GatherStart(node.SkillId), GameTextKeys.GatherSuccess(node.SkillId) })
            {
                if (!Texts.Contains(key))
                    yield return $"resource node '{node.Id}': missing message '{key}'.";
            }
        }

        foreach (var fire in Fires.Entries)
        {
            if (!Items.TryGet(fire.LogItemId, out var log) || log.Category != ItemCategory.Log)
                yield return $"fire: '{fire.LogItemId}' is not a log item.";
        }

        if (!Skills.TryGet(GatheringRules.FiremakingSkillId, out _))
            yield return $"skill '{GatheringRules.FiremakingSkillId}' (campfires) is missing.";

        foreach (string tool in StartingTools)
        {
            if (!Items.TryGet(tool, out var item) || item.Category != ItemCategory.Tool)
                yield return $"starting kit: '{tool}' is not a tool item.";
        }

        foreach (string key in GameTextKeys.Fixed)
        {
            if (!Texts.Contains(key))
                yield return $"missing message '{key}'.";
        }
    }
}
