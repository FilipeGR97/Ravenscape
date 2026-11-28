namespace Ravenscape.Shared.World;

/// <summary>Global tile coordinate. X grows east, Z grows south (row order in the map files).</summary>
public readonly record struct TilePosition(int X, int Z)
{
    public TilePosition Step(Direction direction) => new(X + direction.DX, Z + direction.DZ);

    /// <summary>Tiles needed to walk there on an open field (diagonals count as one).</summary>
    /// <remarks>Computed in 64 bits and capped, so extreme coordinates from a bad request cannot overflow.</remarks>
    public int ChebyshevDistanceTo(TilePosition other)
    {
        long distance = Math.Max(Math.Abs((long)X - other.X), Math.Abs((long)Z - other.Z));
        return (int)Math.Min(distance, int.MaxValue);
    }

    /// <summary>True for the four side neighbours; diagonals do not count.</summary>
    public bool IsCardinallyAdjacentTo(TilePosition other) =>
        Math.Abs((long)X - other.X) + Math.Abs((long)Z - other.Z) == 1;

    public override string ToString() => $"({X}, {Z})";
}
