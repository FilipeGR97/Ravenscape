namespace Ravenscape.Shared.Rules;

public static class MovementRules
{
    /// <summary>Walking speed. Running (2 tiles per tick, with energy) comes in a later patch.</summary>
    public const int WalkTilesPerTick = 1;

    /// <summary>Clicks farther than this (in tiles, diagonals count as one) are rejected.</summary>
    public const int MaxDestinationDistance = 48;

    /// <summary>
    /// Upper bound on A* work per request: the whole square a click can reach
    /// (MaxDestinationDistance in every direction), so long detours in Region 1 still resolve.
    /// </summary>
    public const int MaxSearchNodes = ((2 * MaxDestinationDistance) + 1) * ((2 * MaxDestinationDistance) + 1);
}
