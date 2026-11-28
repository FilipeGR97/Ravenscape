namespace Ravenscape.Shared.World;

/// <summary>A simulated player placed by the map file.</summary>
public sealed record BotSpawn(
    string Id,
    string Name,
    TilePosition Position,
    int WanderRadius,
    int MinIdleTicks,
    int MaxIdleTicks);
