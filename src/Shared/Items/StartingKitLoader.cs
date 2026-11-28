using Ravenscape.Shared.Data;

namespace Ravenscape.Shared.Items;

/// <summary>Reads data/items/starting_kit.json: what a brand-new character receives.</summary>
public static class StartingKitLoader
{
    public static string FilePath(string dataDirectory) => Path.Combine(dataDirectory, "items", "starting_kit.json");

    public static IReadOnlyList<string> LoadTools(string dataDirectory)
    {
        string path = FilePath(dataDirectory);
        var file = DataJson.Deserialize<KitFile>(DataJson.ReadFile(path), path);
        var tools = file.Tools ?? new List<string>();
        foreach (string tool in tools)
            DataIds.Require(tool, $"{path}: tools");
        if (tools.Distinct(StringComparer.Ordinal).Count() != tools.Count)
            throw new GameDataException($"{path}: a tool is listed twice.");
        return tools;
    }

    private sealed class KitFile
    {
        public List<string>? Tools { get; set; }
    }
}
