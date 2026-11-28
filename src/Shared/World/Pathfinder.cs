namespace Ravenscape.Shared.World;

/// <summary>
/// A* on the tile grid, 8 directions, no corner cutting. Shared so the client and the
/// simulation always agree on which paths exist; only the simulation's result counts.
/// </summary>
public static class Pathfinder
{
    // Integer costs keep the search deterministic; 14/10 approximates the diagonal length.
    private const int StraightCost = 10;
    private const int DiagonalCost = 14;

    /// <summary>Path to <paramref name="target"/>, or to the closest reachable tile when it cannot be reached.</summary>
    public static PathResult FindPath(ITileWalkability walkability, TilePosition start, TilePosition target, int maxSearchNodes) =>
        Search(walkability, start, tile => tile == target, target, maxSearchNodes, allowClosest: true);

    /// <summary>Path to any tile beside <paramref name="target"/> (not diagonal). Used to interact with objects.</summary>
    public static PathResult FindPathToCardinalNeighbour(
        ITileWalkability walkability, TilePosition start, TilePosition target, int maxSearchNodes) =>
        Search(walkability, start, tile => tile.IsCardinallyAdjacentTo(target), target, maxSearchNodes, allowClosest: false);

    /// <summary>
    /// A diagonal step needs both side tiles free, so nothing squeezes between two
    /// walls that only touch at a corner.
    /// </summary>
    public static bool CanStep(ITileWalkability walkability, TilePosition from, Direction direction)
    {
        ArgumentNullException.ThrowIfNull(walkability);
        if (!walkability.IsWalkable(from.Step(direction)))
            return false;
        if (!direction.IsDiagonal)
            return true;

        return walkability.IsWalkable(new TilePosition(from.X + direction.DX, from.Z))
            && walkability.IsWalkable(new TilePosition(from.X, from.Z + direction.DZ));
    }

    private static PathResult Search(
        ITileWalkability walkability,
        TilePosition start,
        Func<TilePosition, bool> isGoal,
        TilePosition target,
        int maxSearchNodes,
        bool allowClosest)
    {
        ArgumentNullException.ThrowIfNull(walkability);
        if (maxSearchNodes < 1)
            throw new ArgumentOutOfRangeException(nameof(maxSearchNodes), maxSearchNodes, "Must be at least 1.");
        if (isGoal(start))
            return PathResult.AlreadyThere;

        var open = new PriorityQueue<TilePosition, long>();
        var costSoFar = new Dictionary<TilePosition, int> { [start] = 0 };
        var cameFrom = new Dictionary<TilePosition, TilePosition>();
        var closed = new HashSet<TilePosition>();
        open.Enqueue(start, Heuristic(start, target));

        var closest = start;
        long closestDistance = Heuristic(start, target);

        while (closed.Count < maxSearchNodes && open.TryDequeue(out var current, out _))
        {
            if (!closed.Add(current))
                continue;
            if (isGoal(current))
                return new PathResult(Reconstruct(cameFrom, current), ReachedGoal: true);

            long distance = Heuristic(current, target);
            if (distance < closestDistance)
            {
                closest = current;
                closestDistance = distance;
            }

            foreach (var direction in Direction.All)
            {
                if (!CanStep(walkability, current, direction))
                    continue;

                var next = current.Step(direction);
                int cost = costSoFar[current] + (direction.IsDiagonal ? DiagonalCost : StraightCost);
                if (costSoFar.TryGetValue(next, out int known) && known <= cost)
                    continue;

                costSoFar[next] = cost;
                cameFrom[next] = current;
                open.Enqueue(next, cost + Heuristic(next, target));
            }
        }

        if (allowClosest && closest != start)
            return new PathResult(Reconstruct(cameFrom, closest), ReachedGoal: false);
        return PathResult.NoPath;
    }

    // Octile distance: exact cost on an empty grid with these step costs.
    // 64-bit so any pair of int coordinates is safe, even from a malformed request.
    private static long Heuristic(TilePosition from, TilePosition to)
    {
        long dx = Math.Abs((long)from.X - to.X);
        long dz = Math.Abs((long)from.Z - to.Z);
        return (StraightCost * (dx + dz)) + ((DiagonalCost - (2 * StraightCost)) * Math.Min(dx, dz));
    }

    private static TilePosition[] Reconstruct(Dictionary<TilePosition, TilePosition> cameFrom, TilePosition end)
    {
        var steps = new List<TilePosition>();
        for (var tile = end; cameFrom.TryGetValue(tile, out var previous); tile = previous)
            steps.Add(tile);
        steps.Reverse();
        return steps.ToArray();
    }
}
