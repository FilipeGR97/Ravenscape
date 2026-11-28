namespace Ravenscape.Shared.Rules;

public static class MovementRules
{
    /// <summary>Walking speed. Walking is always free.</summary>
    public const int WalkTilesPerTick = 1;

    /// <summary>Running speed. Running spends run energy (data/world/run_energy.json).</summary>
    public const int RunTilesPerTick = 2;

    /// <summary>Clicks farther than this (in tiles, diagonals count as one) are rejected.</summary>
    public const int MaxDestinationDistance = 48;

    /// <summary>
    /// Upper bound on A* work per request: the whole square a click can reach
    /// (MaxDestinationDistance in every direction), so long detours in Region 1 still resolve.
    /// </summary>
    public const int MaxSearchNodes = ((2 * MaxDestinationDistance) + 1) * ((2 * MaxDestinationDistance) + 1);
}
