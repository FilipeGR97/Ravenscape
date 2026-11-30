namespace Ravenscape.Shared.World;

/// <summary>A corner of a tile. North is −Z, so the north-west corner sits at the tile's own (X, Z).</summary>
public enum TileCorner
{
    NorthWest = 0,
    NorthEast = 1,
    SouthEast = 2,
    SouthWest = 3,
}
