namespace Ravenscape.Shared.World;

/// <summary>
/// Steps to walk, excluding the start tile. <see cref="ReachedGoal"/> is false when the
/// goal was unreachable and the path leads to the closest reachable tile instead.
/// </summary>
public sealed record PathResult(IReadOnlyList<TilePosition> Steps, bool ReachedGoal)
{
    public static PathResult NoPath { get; } = new(Array.Empty<TilePosition>(), false);

    public static PathResult AlreadyThere { get; } = new(Array.Empty<TilePosition>(), true);

    public bool HasSteps => Steps.Count > 0;
}
