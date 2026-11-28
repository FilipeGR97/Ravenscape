namespace Ravenscape.Shared.World;

/// <summary>Where map files live under the data folder. Client and simulation resolve them the same way.</summary>
public static class WorldPaths
{
    public static string MapFile(string dataDirectory, string mapId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        ArgumentException.ThrowIfNullOrWhiteSpace(mapId);
        return Path.Combine(dataDirectory, "world", mapId + ".json");
    }
}
