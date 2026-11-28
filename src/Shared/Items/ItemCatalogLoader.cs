using Ravenscape.Shared.Data;

namespace Ravenscape.Shared.Items;

/// <summary>Reads and validates data/items/items.json.</summary>
public static class ItemCatalogLoader
{
    public static string FilePath(string dataDirectory) => Path.Combine(dataDirectory, "items", "items.json");

    public static Catalog<ItemDefinition> Load(string dataDirectory)
    {
        string path = FilePath(dataDirectory);
        return Parse(DataJson.ReadFile(path), path);
    }

    public static Catalog<ItemDefinition> Parse(string json, string source)
    {
        var file = DataJson.Deserialize<ItemsFile>(json, source);
        var items = (file.Items ?? new List<ItemEntry>())
            .Select((entry, i) => Build(entry, $"{source}: items[{i}]"))
            .ToList();
        try
        {
            return new Catalog<ItemDefinition>(items, item => item.Id, "item");
        }
        catch (GameDataException ex)
        {
            throw new GameDataException($"{source}: {ex.Message}", ex);
        }
    }

    private static ItemDefinition Build(ItemEntry entry, string where)
    {
        string id = DataIds.Require(entry.Id, where);
        string name = DataIds.RequireText(entry.Name, $"{where}.name");
        string examine = DataIds.RequireText(entry.Examine, $"{where}.examine");
        if (!Enum.TryParse<ItemCategory>(entry.Category, ignoreCase: true, out var category) || !Enum.IsDefined(category))
            throw new GameDataException($"{where}: 'category' must be one of {string.Join(", ", Enum.GetNames<ItemCategory>()).ToLowerInvariant()}.");

        ToolInfo? tool = null;
        if (category == ItemCategory.Tool)
        {
            if (entry.Tool is null)
                throw new GameDataException($"{where}: tools need a 'tool' block.");
            tool = BuildTool(entry.Tool, $"{where}.tool");
        }
        else if (entry.Tool is not null)
        {
            throw new GameDataException($"{where}: only tools can have a 'tool' block.");
        }

        return new ItemDefinition(id, name, examine, category, entry.Stackable ?? false, tool);
    }

    private static ToolInfo BuildTool(ToolEntry tool, string where)
    {
        if (!Enum.TryParse<ToolKind>(tool.Kind, ignoreCase: true, out var kind) || !Enum.IsDefined(kind))
            throw new GameDataException($"{where}: 'kind' must be one of {string.Join(", ", Enum.GetNames<ToolKind>()).ToLowerInvariant()}.");
        if (tool.Level is not int level || level < 1 || level > 99)
            throw new GameDataException($"{where}: 'level' must be from 1 to 99.");
        if (tool.AttemptTicks is not int ticks || ticks < 1 || ticks > 20)
            throw new GameDataException($"{where}: 'attemptTicks' must be from 1 to 20.");
        return new ToolInfo(kind, level, ticks);
    }

    private sealed class ItemsFile
    {
        public List<ItemEntry>? Items { get; set; }
    }

    private sealed class ItemEntry
    {
        public string? Id { get; set; }

        public string? Name { get; set; }

        public string? Examine { get; set; }

        public string? Category { get; set; }

        public bool? Stackable { get; set; }

        public ToolEntry? Tool { get; set; }
    }

    private sealed class ToolEntry
    {
        public string? Kind { get; set; }

        public int? Level { get; set; }

        public int? AttemptTicks { get; set; }
    }
}
