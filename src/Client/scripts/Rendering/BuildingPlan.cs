using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// A building as the art code sees it: its size in tiles, its look, which perimeter tiles are doors,
/// and its four outer wall faces. Coordinates are local: (0, 0) is the footprint's north-west
/// corner, x grows east and z grows south, one unit per tile.
/// </summary>
public sealed class BuildingPlan
{
    private readonly BuildingFootprint _footprint;
    private readonly CollisionMap _collision;

    public BuildingPlan(BuildingFootprint footprint, CollisionMap collision)
    {
        _footprint = footprint ?? throw new ArgumentNullException(nameof(footprint));
        _collision = collision ?? throw new ArgumentNullException(nameof(collision));
        Look = BuildingLook.For(footprint.Style);
        Sides = new[]
        {
            new WallSide(new Vector3(0f, 0f, -1f), Vector3.Zero, Vector3.Right, Width, i => (i, 0)),
            new WallSide(new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, Depth), Vector3.Right, Width, i => (i, Depth - 1)),
            new WallSide(new Vector3(-1f, 0f, 0f), Vector3.Zero, Vector3.Back, Depth, i => (0, i)),
            new WallSide(new Vector3(1f, 0f, 0f), new Vector3(Width, 0f, 0f), Vector3.Back, Depth, i => (Width - 1, i)),
        };
    }

    public int Width => _footprint.Width;

    /// <summary>Size along z (the footprint's "height" on the map).</summary>
    public int Depth => _footprint.Height;

    public BuildingLook Look { get; }

    public IReadOnlyList<WallSide> Sides { get; }

    public bool IsDoor(int x, int z) => TileAt(x, z) == TileKind.Door;

    public bool IsWall(int x, int z) => TileAt(x, z) == TileKind.Wall;

    /// <summary>Deterministic noise in [0, 1) per building and spot, so every house differs a little.</summary>
    public float Noise(int x, int z, int salt)
    {
        uint h = (uint)((_footprint.X + x) * 374761393) ^ (uint)((_footprint.Z + z) * 668265263) ^ (uint)(salt * 2246822519);
        h = (h ^ (h >> 13)) * 1274126177u;
        return (h ^ (h >> 16)) / ((float)uint.MaxValue + 1f);
    }

    private TileKind TileAt(int x, int z) => _collision.GetTile(new TilePosition(_footprint.X + x, _footprint.Z + z));

    /// <summary>One outer wall face: its outward normal, its first corner, the direction along it and its tiles.</summary>
    public sealed record WallSide(Vector3 Normal, Vector3 Start, Vector3 Along, int Length, Func<int, (int X, int Z)> TileAt)
    {
        /// <summary>Point on the outer face at the middle of tile <paramref name="index"/>, at ground level.</summary>
        public Vector3 FaceAt(float index) => Start + (Along * index);
    }
}
