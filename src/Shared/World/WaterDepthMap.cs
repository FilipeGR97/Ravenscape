namespace Ravenscape.Shared.World;

/// <summary>
/// How far every water tile is from the nearest land, in tiles (diagonals count as one step), so
/// water can foam at the banks and darken towards the middle. Land is 0; water touching land is 1.
/// Distances stop at <see cref="MaxDistance"/>: past it the water is simply "deep". Visual only.
/// </summary>
public sealed class WaterDepthMap
{
    private readonly CollisionMap _collision;
    private readonly int[] _distance;

    public WaterDepthMap(CollisionMap collision, int maxDistance)
    {
        ArgumentNullException.ThrowIfNull(collision);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxDistance, 1);
        _collision = collision;
        MaxDistance = maxDistance;
        _distance = Measure(collision, maxDistance);
    }

    public int MaxDistance { get; }

    /// <summary>0 on land, 1..MaxDistance on water. Outside the map counts as open water.</summary>
    public int DistanceAt(TilePosition tile) =>
        _collision.Contains(tile) ? _distance[(tile.Z * _collision.Width) + tile.X] : MaxDistance;

    /// <summary>
    /// Distance at a tile corner: the smallest of the four tiles touching it. Corners on the bank are
    /// 0, and across a six-tile river the corners read 0, 1, 2, 3, 2, 1, 0.
    /// </summary>
    public int CornerDistance(int x, int z)
    {
        int nearest = MaxDistance;
        for (int dz = -1; dz <= 0; dz++)
        {
            for (int dx = -1; dx <= 0; dx++)
                nearest = Math.Min(nearest, DistanceAt(new TilePosition(x + dx, z + dz)));
        }

        return nearest;
    }

    // Breadth-first flood from every land tile at once; each ring outwards is one tile further.
    private static int[] Measure(CollisionMap collision, int maxDistance)
    {
        var distance = new int[collision.Width * collision.Height];
        var frontier = new Queue<TilePosition>();
        for (int z = 0; z < collision.Height; z++)
        {
            for (int x = 0; x < collision.Width; x++)
            {
                var tile = new TilePosition(x, z);
                if (collision.GetTile(tile) == TileKind.Water)
                {
                    distance[(z * collision.Width) + x] = maxDistance;
                }
                else
                {
                    frontier.Enqueue(tile);
                }
            }
        }

        while (frontier.Count > 0)
        {
            var tile = frontier.Dequeue();
            int next = distance[(tile.Z * collision.Width) + tile.X] + 1;
            if (next >= maxDistance)
                continue;
            foreach (var direction in Direction.All)
            {
                var neighbour = tile.Step(direction);
                if (!collision.Contains(neighbour))
                    continue;
                int index = (neighbour.Z * collision.Width) + neighbour.X;
                if (distance[index] > next)
                {
                    distance[index] = next;
                    frontier.Enqueue(neighbour);
                }
            }
        }

        return distance;
    }
}
