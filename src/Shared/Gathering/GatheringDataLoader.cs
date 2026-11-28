using Ravenscape.Shared.Data;
using Ravenscape.Shared.Items;

namespace Ravenscape.Shared.Gathering;

/// <summary>Reads data/world/resource_nodes.json and data/skills/fires.json.</summary>
public static class GatheringDataLoader
{
    public static string ResourceNodesPath(string dataDirectory) => Path.Combine(dataDirectory, "world", "resource_nodes.json");

    public static string FiresPath(string dataDirectory) => Path.Combine(dataDirectory, "skills", "fires.json");

    public static Catalog<ResourceNodeDefinition> LoadResourceNodes(string dataDirectory)
    {
        string path = ResourceNodesPath(dataDirectory);
        return ParseResourceNodes(DataJson.ReadFile(path), path);
    }

    public static Catalog<FireDefinition> LoadFires(string dataDirectory)
    {
        string path = FiresPath(dataDirectory);
        return ParseFires(DataJson.ReadFile(path), path);
    }

    public static Catalog<ResourceNodeDefinition> ParseResourceNodes(string json, string source)
    {
        var file = DataJson.Deserialize<NodesFile>(json, source);
        var nodes = (file.ResourceNodes ?? new List<NodeEntry>())
            .Select((entry, i) => BuildNode(entry, $"{source}: resourceNodes[{i}]"))
            .ToList();
        return Wrap(source, () => new Catalog<ResourceNodeDefinition>(nodes, n => n.Id, "resource node"));
    }

    public static Catalog<FireDefinition> ParseFires(string json, string source)
    {
        var file = DataJson.Deserialize<FiresFile>(json, source);
        var fires = (file.Fires ?? new List<FireEntry>())
            .Select((entry, i) => BuildFire(entry, $"{source}: fires[{i}]"))
            .ToList();
        return Wrap(source, () => new Catalog<FireDefinition>(fires, f => f.LogItemId, "fire log"));
    }

    private static ResourceNodeDefinition BuildNode(NodeEntry e, string where)
    {
        if (!Enum.TryParse<ToolKind>(e.Tool, ignoreCase: true, out var tool) || !Enum.IsDefined(tool))
            throw new GameDataException($"{where}: 'tool' must be one of {string.Join(", ", Enum.GetNames<ToolKind>()).ToLowerInvariant()}.");

        return new ResourceNodeDefinition(
            DataIds.Require(e.Id, where),
            DataIds.RequireText(e.Name, $"{where}.name"),
            DataIds.RequireText(e.Examine, $"{where}.examine"),
            DataIds.RequireText(e.DepletedName, $"{where}.depletedName"),
            DataIds.RequireText(e.DepletedExamine, $"{where}.depletedExamine"),
            DataIds.Require(e.Skill, $"{where}.skill"),
            Range(e.Level, 1, 99, where, "level"),
            Range(e.Xp, 1, 100_000, where, "xp"),
            DataIds.Require(e.Product, $"{where}.product"),
            tool,
            BuildChance(e.Success, $"{where}.success"),
            Probability(e.DepleteChance, where, "depleteChance"),
            Range(e.RespawnTicks, 1, 10_000, where, "respawnTicks"));
    }

    private static FireDefinition BuildFire(FireEntry e, string where) => new(
        DataIds.Require(e.Log, $"{where}.log"),
        Range(e.Level, 1, 99, where, "level"),
        Range(e.Xp, 1, 100_000, where, "xp"),
        Range(e.BurnTicks, 1, 10_000, where, "burnTicks"),
        Range(e.AttemptTicks, 1, 20, where, "attemptTicks"),
        BuildChance(e.Success, $"{where}.success"));

    private static SuccessChance BuildChance(ChanceEntry? e, string where)
    {
        if (e is null)
            throw new GameDataException($"{where}: block is required.");
        decimal start = Probability(e.AtRequiredLevel, where, "atRequiredLevel");
        decimal perLevel = Probability(e.PerLevel, where, "perLevel");
        decimal max = Probability(e.Max, where, "max");
        if (max < start)
            throw new GameDataException($"{where}: 'max' cannot be lower than 'atRequiredLevel'.");
        if (start <= 0)
            throw new GameDataException($"{where}: 'atRequiredLevel' must be greater than 0, or the resource can never be gathered.");
        return new SuccessChance(start, perLevel, max);
    }

    private static int Range(int? value, int min, int max, string where, string field)
    {
        if (value is not int number || number < min || number > max)
            throw new GameDataException($"{where}: '{field}' must be an integer from {min} to {max}.");
        return number;
    }

    private static decimal Probability(decimal? value, string where, string field)
    {
        if (value is not decimal number || number < 0 || number > 1)
            throw new GameDataException($"{where}: '{field}' must be a number from 0 to 1.");
        return number;
    }

    private static Catalog<T> Wrap<T>(string source, Func<Catalog<T>> build)
        where T : class
    {
        try
        {
            return build();
        }
        catch (GameDataException ex)
        {
            throw new GameDataException($"{source}: {ex.Message}", ex);
        }
    }

    private sealed class NodesFile
    {
        public List<NodeEntry>? ResourceNodes { get; set; }
    }

    private sealed class NodeEntry
    {
        public string? Id { get; set; }

        public string? Name { get; set; }

        public string? Examine { get; set; }

        public string? DepletedName { get; set; }

        public string? DepletedExamine { get; set; }

        public string? Skill { get; set; }

        public int? Level { get; set; }

        public int? Xp { get; set; }

        public string? Product { get; set; }

        public string? Tool { get; set; }

        public ChanceEntry? Success { get; set; }

        public decimal? DepleteChance { get; set; }

        public int? RespawnTicks { get; set; }
    }

    private sealed class FiresFile
    {
        public List<FireEntry>? Fires { get; set; }
    }

    private sealed class FireEntry
    {
        public string? Log { get; set; }

        public int? Level { get; set; }

        public int? Xp { get; set; }

        public int? BurnTicks { get; set; }

        public int? AttemptTicks { get; set; }

        public ChanceEntry? Success { get; set; }
    }

    private sealed class ChanceEntry
    {
        public decimal? AtRequiredLevel { get; set; }

        public decimal? PerLevel { get; set; }

        public decimal? Max { get; set; }
    }
}
