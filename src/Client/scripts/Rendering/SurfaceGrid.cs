using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// The <see cref="GroundLayout"/> of every tile, worked out once so building the terrain mesh can
/// look tiles up many times cheaply. Tiles past the map edge read as plain grass.
/// </summary>
public sealed class SurfaceGrid
{
    private static readonly TileSurface Outside = new(GroundKind.Grass, null, OverlayShape.None, TileCorner.NorthWest);

    private readonly TileSurface[] _surfaces;
    private readonly WorldMap _map;

    public SurfaceGrid(WorldMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        _map = map;
        Width = map.Collision.Width;
        Height = map.Collision.Height;
        var layout = new GroundLayout(map);
        _surfaces = new TileSurface[Width * Height];
        for (int z = 0; z < Height; z++)
        {
            for (int x = 0; x < Width; x++)
                _surfaces[(z * Width) + x] = layout.At(new TilePosition(x, z));
        }
    }

    public int Width { get; }

    public int Height { get; }

    public TileSurface At(TilePosition tile) =>
        _map.Collision.Contains(tile) ? _surfaces[(tile.Z * Width) + tile.X] : Outside;

    /// <summary>Only corners fully surrounded by water sink, so banks slope gently into the river.</summary>
    public float CornerHeight(int x, int z)
    {
        for (int dz = -1; dz <= 0; dz++)
        {
            for (int dx = -1; dx <= 0; dx++)
            {
                var tile = new TilePosition(x + dx, z + dz);
                if (!_map.Collision.Contains(tile) || _map.Collision.GetTile(tile) != TileKind.Water)
                    return 0f;
            }
        }

        return TerrainBuilder.RiverbedDepth;
    }

    /// <summary>A paved corner is on the border when a tile touching it carries other ground.</summary>
    public bool IsPavingBorder(GroundKind overlay, int x, int z)
    {
        for (int dz = -1; dz <= 0; dz++)
        {
            for (int dx = -1; dx <= 0; dx++)
            {
                var tile = new TilePosition(x + dx, z + dz);
                if (_map.Collision.Contains(tile) && _map.Collision.GetTile(tile) != TileKind.Wall && _map.Ground.At(tile) != overlay)
                    return true;
            }
        }

        return false;
    }
}
