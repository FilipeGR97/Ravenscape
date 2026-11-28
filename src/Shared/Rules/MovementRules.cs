namespace Ravenscape.Shared.Rules;

public static class MovementRules
{
    /// <summary>Walking speed. Running (2 tiles per tick, with energy) comes in a later patch.</summary>
    public const int WalkTilesPerTick = 1;

    /// <summary>Clicks farther than this (in tiles, diagonals count as one) are rejected.</summary>
    public const int MaxDestinationDistance = 48;

    /// <summary>Upper bound on A* work per request: one full 64x64 chunk.</summary>
    public const int MaxSearchNodes = 64 * 64;
}
