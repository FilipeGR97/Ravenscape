namespace Ravenscape.Shared.World;

/// <summary>A loaded, validated map: static collision, spawn points and placed objects.</summary>
public sealed class WorldMap
{
    public WorldMap(
        string id,
        string name,
        CollisionMap collision,
        TilePosition playerSpawn,
        IReadOnlyList<BotSpawn> bots,
        IReadOnlyList<MapObjectPlacement>? objects = null)
    {
        Id = id;
        Name = name;
        Collision = collision;
        PlayerSpawn = playerSpawn;
        Bots = bots;
        Objects = objects ?? Array.Empty<MapObjectPlacement>();
    }

    public string Id { get; }

    public string Name { get; }

    public CollisionMap Collision { get; }

    public TilePosition PlayerSpawn { get; }

    public IReadOnlyList<BotSpawn> Bots { get; }

    /// <summary>Trees, rocks and other objects. They block the tile they stand on.</summary>
    public IReadOnlyList<MapObjectPlacement> Objects { get; }
}
