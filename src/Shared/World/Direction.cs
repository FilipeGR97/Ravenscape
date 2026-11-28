namespace Ravenscape.Shared.World;

/// <summary>One of the eight steps an entity can take in a tick.</summary>
public readonly record struct Direction(int DX, int DZ)
{
    public static Direction North { get; } = new(0, -1);
    public static Direction South { get; } = new(0, 1);
    public static Direction East { get; } = new(1, 0);
    public static Direction West { get; } = new(-1, 0);
    public static Direction NorthEast { get; } = new(1, -1);
    public static Direction NorthWest { get; } = new(-1, -1);
    public static Direction SouthEast { get; } = new(1, 1);
    public static Direction SouthWest { get; } = new(-1, 1);

    /// <summary>Cardinal directions first, so searches prefer straight steps on ties.</summary>
    public static IReadOnlyList<Direction> All { get; } =
        new[] { North, South, East, West, NorthEast, NorthWest, SouthEast, SouthWest };

    public bool IsDiagonal => DX != 0 && DZ != 0;
}
