namespace Ravenscape.Shared.World;

/// <summary>Static tile grid of a map. Doors count as blocked here; see the simulation for door state.</summary>
public sealed class CollisionMap : ITileWalkability
{
    private readonly TileKind[] _tiles;

    public CollisionMap(int width, int height, TileKind[] tiles)
    {
        if (width < 1 || height < 1)
            throw new ArgumentOutOfRangeException(nameof(width), "Map must be at least 1x1.");
        ArgumentNullException.ThrowIfNull(tiles);
        if (tiles.Length != width * height)
            throw new ArgumentException($"Expected {width * height} tiles, got {tiles.Length}.", nameof(tiles));

        Width = width;
        Height = height;
        _tiles = (TileKind[])tiles.Clone();
    }

    public int Width { get; }

    public int Height { get; }

    public bool Contains(TilePosition tile) =>
        tile.X >= 0 && tile.Z >= 0 && tile.X < Width && tile.Z < Height;

    /// <summary>Outside the map behaves as wall, so nothing can ever leave it.</summary>
    public TileKind GetTile(TilePosition tile) =>
        Contains(tile) ? _tiles[(tile.Z * Width) + tile.X] : TileKind.Wall;

    public bool IsWalkable(TilePosition tile) => GetTile(tile) == TileKind.Floor;

    public IEnumerable<TilePosition> FindTiles(TileKind kind)
    {
        for (int z = 0; z < Height; z++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (_tiles[(z * Width) + x] == kind)
                    yield return new TilePosition(x, z);
            }
        }
    }
}
