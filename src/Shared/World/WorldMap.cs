namespace Ravenscape.Shared.World;

/// <summary>The one world map: collision, ground, regions, spawn points, buildings and placed objects.</summary>
public sealed class WorldMap
{
    public WorldMap(
        string id,
        string name,
        CollisionMap collision,
        TilePosition playerSpawn,
        IReadOnlyList<BotSpawn> bots,
        IReadOnlyList<MapObjectPlacement>? objects = null,
        GroundMap? ground = null,
        IReadOnlyList<MapRegion>? regions = null,
        IReadOnlyList<BuildingFootprint>? buildings = null,
        string defaultAtmosphere = "fields",
        IReadOnlyList<MapDecoration>? decorations = null)
    {
        Id = id;
        Name = name;
        Collision = collision;
        PlayerSpawn = playerSpawn;
        Bots = bots;
        Objects = objects ?? Array.Empty<MapObjectPlacement>();
        Ground = ground ?? GroundMap.Uniform(collision.Width, collision.Height, GroundKind.Grass);
        Regions = regions ?? Array.Empty<MapRegion>();
        Buildings = buildings ?? Array.Empty<BuildingFootprint>();
        DefaultAtmosphere = defaultAtmosphere;
        Decorations = decorations ?? Array.Empty<MapDecoration>();
    }

    public string Id { get; }

    public string Name { get; }

    public CollisionMap Collision { get; }

    public GroundMap Ground { get; }

    public TilePosition PlayerSpawn { get; }

    public IReadOnlyList<BotSpawn> Bots { get; }

    /// <summary>Trees, rocks and other objects. They block the tile they stand on.</summary>
    public IReadOnlyList<MapObjectPlacement> Objects { get; }

    public IReadOnlyList<MapRegion> Regions { get; }

    public IReadOnlyList<BuildingFootprint> Buildings { get; }

    /// <summary>Lamp posts and wall torches: looks only, on wall tiles.</summary>
    public IReadOnlyList<MapDecoration> Decorations { get; }

    /// <summary>Atmosphere used where no region applies (open fields).</summary>
    public string DefaultAtmosphere { get; }

    /// <summary>The region at a tile; later regions in the file win. Null for open fields.</summary>
    public MapRegion? RegionAt(TilePosition tile)
    {
        for (int i = Regions.Count - 1; i >= 0; i--)
        {
            if (Regions[i].Contains(tile))
                return Regions[i];
        }

        return null;
    }

    public string AtmosphereAt(TilePosition tile) => RegionAt(tile)?.Atmosphere ?? DefaultAtmosphere;
}
