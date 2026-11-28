namespace Ravenscape.Shared.World;

/// <summary>Global tile coordinate. X grows east, Z grows south (row order in the map files).</summary>
public readonly record struct TilePosition(int X, int Z)
{
    public TilePosition Step(Direction direction) => new(X + direction.DX, Z + direction.DZ);

    /// <summary>Tiles needed to walk there on an open field (diagonals count as one).</summary>
    public int ChebyshevDistanceTo(TilePosition other) =>
        Math.Max(Math.Abs(X - other.X), Math.Abs(Z - other.Z));

    /// <summary>True for the four side neighbours; diagonals do not count.</summary>
    public bool IsCardinallyAdjacentTo(TilePosition other) =>
        Math.Abs(X - other.X) + Math.Abs(Z - other.Z) == 1;

    public override string ToString() => $"({X}, {Z})";
}
