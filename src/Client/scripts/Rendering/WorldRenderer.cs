using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Draws a map straight from its collision grid, so what the player sees can never disagree
/// with what the simulation allows. Floor and walls are instanced (one draw call each).
/// </summary>
public partial class WorldRenderer : Node3D
{
    // Real-scale greybox (1 tile = 1 m) next to a 1.8 m character, per the art bible.
    public const float WallHeight = 2.5f;
    public const float DoorHeight = 2.1f;

    private const float WaterLevel = -0.15f;
    private const float DoorThickness = 0.15f;
    private const float DoorOpenDegrees = 95f;

    private static readonly Color WaterColor = new(0.22f, 0.62f, 0.66f, 0.72f);
    private static readonly Color WallColor = new(0.55f, 0.53f, 0.50f);
    private static readonly Color DoorColor = new(0.45f, 0.28f, 0.14f);

    private readonly Dictionary<TilePosition, Node3D> _doorHinges = new();
    private readonly HashSet<TilePosition> _openDoors = new();

    public CollisionMap? Collision { get; private set; }

    public void Build(WorldMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        foreach (var child in GetChildren())
            child.QueueFree();
        _doorHinges.Clear();
        _openDoors.Clear();
        Collision = map.Collision;

        foreach (var chunk in TerrainBuilder.BuildChunks(map))
            AddChild(chunk);
        AddChild(BuildWater(map.Collision));
        AddChild(BuildWalls(map.Collision));
        foreach (var door in map.Collision.FindTiles(TileKind.Door))
            AddDoor(map.Collision, door);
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

    /// <summary>
    /// Visual height of whatever stands on a tile, used to pick what the mouse is over.
    /// An open doorway is flat: clicking just past it must walk through, not close the door.
    /// </summary>
    public float TileHeight(TilePosition tile) => Collision?.GetTile(tile) switch
    {
        TileKind.Wall => WallHeight,
        TileKind.Door when !_openDoors.Contains(tile) => DoorHeight,
        _ => 0f,
    };

    /// <summary>Flat translucent surface over every water tile; the sunken riverbed shows through it.</summary>
    private static MultiMeshInstance3D BuildWater(CollisionMap collision)
    {
        var tiles = collision.FindTiles(TileKind.Water).ToList();
        var multiMesh = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            Mesh = new PlaneMesh { Size = Vector2.One },
        };
        multiMesh.InstanceCount = tiles.Count;
        for (int i = 0; i < tiles.Count; i++)
            multiMesh.SetInstanceTransform(i, new Transform3D(Basis.Identity, TileSpace.Center(tiles[i]) + new Vector3(0f, WaterLevel, 0f)));

        return new MultiMeshInstance3D
        {
            Multimesh = multiMesh,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = WaterColor,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                Roughness = 0.15f,
                Metallic = 0f,
            },
        };
    }

    private static MultiMeshInstance3D BuildWalls(CollisionMap collision)
    {
        var walls = collision.FindTiles(TileKind.Wall).ToList();
        var mesh = new BoxMesh { Size = new Vector3(1f, WallHeight, 1f) };
        return Instanced(mesh, walls, WallHeight / 2f, _ => WallColor);
    }

    private static MultiMeshInstance3D Instanced(Mesh mesh, List<TilePosition> tiles, float y, Func<TilePosition, Color> color)
    {
        // UseColors must be set before InstanceCount, or Godot allocates no colour buffer.
        var multiMesh = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseColors = true,
            Mesh = mesh,
        };
        multiMesh.InstanceCount = tiles.Count;
        for (int i = 0; i < tiles.Count; i++)
        {
            multiMesh.SetInstanceTransform(i, new Transform3D(Basis.Identity, TileSpace.Center(tiles[i]) + new Vector3(0f, y, 0f)));
            multiMesh.SetInstanceColor(i, color(tiles[i]));
        }

        return new MultiMeshInstance3D
        {
            Multimesh = multiMesh,
            // Instance colours are authored in sRGB like every other colour here; without this flag
            // Godot treats them as linear and the whole map looks washed out.
            MaterialOverride = new StandardMaterial3D
            {
                VertexColorUseAsAlbedo = true,
                VertexColorIsSrgb = true,
                Roughness = 0.9f,
            },
        };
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
