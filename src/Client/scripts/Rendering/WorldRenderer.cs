using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Draws a map straight from its collision grid, so what the player sees can never disagree
/// with what the simulation allows. Loose walls are dry-stone walls (<see cref="StoneWallBuilder"/>);
/// walls that belong to a building are drawn by its <see cref="BuildingView"/>, with its style and roof.
/// </summary>
public partial class WorldRenderer : Node3D
{
    // Real-scale greybox (1 tile = 1 m) next to a 1.8 m character, per the art bible.
    public const float WallHeight = 2.5f;
    public const float DoorHeight = 2.1f;

    private const float DoorThickness = 0.15f;
    private const float DoorOpenDegrees = 95f;

    private static readonly Color DoorColor = new(0.45f, 0.28f, 0.14f);

    private readonly Dictionary<TilePosition, Node3D> _doorHinges = new();
    private readonly HashSet<TilePosition> _openDoors = new();
    private readonly List<BuildingView> _buildings = new();
    private WorldMap? _map;
    private GrassField? _grass;

    /// <summary>Decides which fires cast real light; the graphics preset sets its limit.</summary>
    private LightBudget? _lights;
    private GraphicsSettings? _graphics;

    public CollisionMap? Collision { get; private set; }

    public void Build(WorldMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        foreach (var child in GetChildren())
            child.QueueFree();
        _doorHinges.Clear();
        _openDoors.Clear();
        _buildings.Clear();
        Collision = map.Collision;
        _map = map;

        foreach (var chunk in TerrainBuilder.BuildChunks(map))
            AddChild(chunk);
        AddChild(WaterBuilder.Build(map.Collision));
        if (BridgeBuilder.Build(map.Collision, map.Ground) is { } bridges)
            AddChild(bridges);
        foreach (var footprint in map.Buildings)
        {
            var building = BuildingView.Create(footprint, map.Collision);
            AddChild(building);
            _buildings.Add(building);
        }

        var lampTiles = map.Decorations.Where(DecorationBuilder.ReplacesWall).Select(d => d.Position).ToHashSet();
        var looseWalls = map.Collision.FindTiles(TileKind.Wall)
            .Where(tile => !lampTiles.Contains(tile) && !_buildings.Any(b => b.Covers(tile)))
            .ToList();
        AddChild(StoneWallBuilder.Build(map.Collision, looseWalls, map.Decorations.Select(d => d.Position).ToHashSet()));
        AddChild(DecorationBuilder.Build(map.Decorations));
        _lights = new LightBudget { Name = "LightBudget" };
        AddChild(_lights);
        _grass = new GrassField { Name = "Grass" };
        AddChild(_grass);
        if (_graphics is not null)
            ApplyGraphics(_graphics); // A rebuilt world keeps the chosen preset.
        foreach (var door in map.Collision.FindTiles(TileKind.Door))
            AddDoor(map.Collision, door);
    }

    /// <summary>Replants the grass and sets the light budget for a graphics preset.</summary>
    public void ApplyGraphics(GraphicsSettings settings)
    {
        _graphics = settings;
        if (_map is null || _grass is null || _lights is null)
            return;
        _grass.Plant(_map, settings.GrassPerTile, settings.GrassDistance);
        _lights.MaxLights = settings.MaxFireLights;
    }

    public void SetOpenDoors(IReadOnlyList<TilePosition> openDoors)
    {
        _openDoors.Clear();
        _openDoors.UnionWith(openDoors);
        foreach (var (tile, hinge) in _doorHinges)
        {
            float angle = _openDoors.Contains(tile) ? DoorOpenDegrees : 0f;
            hinge.RotationDegrees = new Vector3(0f, (float)hinge.GetMeta("closed_yaw") + angle, 0f);
        }
    }

    /// <summary>Roofs hide while the player is inside their building (classic), so the interior shows.</summary>
    public void UpdateRoofs(TilePosition playerTile)
    {
        foreach (var building in _buildings)
            building.ShowRoof(!building.Covers(playerTile));
    }

    /// <summary>
    /// Visual height of whatever stands on a tile, used to pick what the mouse is over.
    /// An open doorway is flat: clicking just past it must walk through, not close the door.
    /// A shown roof counts too (clicking it picks the tile under it), except over doors, which keep
    /// their own height so the door stays clickable.
    /// </summary>
    public float TileHeight(TilePosition tile)
    {
        var kind = Collision?.GetTile(tile);
        float own = kind switch
        {
            TileKind.Wall => WallHeight,
            TileKind.Door when !_openDoors.Contains(tile) => DoorHeight,
            _ => 0f,
        };
        if (kind == TileKind.Door)
            return own;

        foreach (var building in _buildings)
        {
            if (building.RoofShown && building.Covers(tile))
                return Mathf.Max(own, building.RoofHeightAt(tile));
        }

        return own;
    }

    private void AddDoor(CollisionMap collision, TilePosition door)
    {
        // A door in an east-west wall spans X and hinges on its west edge; otherwise it spans Z.
        bool spansX = collision.GetTile(door.Step(Direction.West)) == TileKind.Wall
            || collision.GetTile(door.Step(Direction.East)) == TileKind.Wall;
        var center = TileSpace.Center(door);

        var hinge = new Node3D
        {
            Position = spansX ? center + new Vector3(-0.5f, 0f, 0f) : center + new Vector3(0f, 0f, -0.5f),
        };
        float closedYaw = spansX ? 0f : -90f;
        hinge.SetMeta("closed_yaw", closedYaw);
        hinge.RotationDegrees = new Vector3(0f, closedYaw, 0f);

        hinge.AddChild(new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = new Vector3(1f, DoorHeight, DoorThickness) },
            Position = new Vector3(0.5f, DoorHeight / 2f, 0f),
            MaterialOverride = new StandardMaterial3D { AlbedoColor = DoorColor, Roughness = 0.8f },
        });

        AddChild(hinge);
        _doorHinges[door] = hinge;
    }
}
