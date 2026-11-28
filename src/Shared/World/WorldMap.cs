namespace Ravenscape.Shared.World;

/// <summary>A loaded, validated map: static collision plus spawn points.</summary>
public sealed class WorldMap
{
    public WorldMap(string id, string name, CollisionMap collision, TilePosition playerSpawn, IReadOnlyList<BotSpawn> bots)
    {
        Id = id;
        Name = name;
        Collision = collision;
        PlayerSpawn = playerSpawn;
        Bots = bots;
    }

    public string Id { get; }

    public string Name { get; }

    public CollisionMap Collision { get; }

    public TilePosition PlayerSpawn { get; }

    public IReadOnlyList<BotSpawn> Bots { get; }
}
