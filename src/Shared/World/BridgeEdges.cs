namespace Ravenscape.Shared.World;

/// <summary>
/// Where a bridge needs a railing: every edge between a wooden floor tile and open water. Bridges
/// are not a map feature of their own; they are wooden floor over a river, so the railings follow
/// the map rows and always match where the player can and cannot walk.
/// </summary>
public static class BridgeEdges
{
    private static readonly Direction[] Sides = { Direction.North, Direction.South, Direction.East, Direction.West };

    public static IReadOnlyList<(TilePosition Tile, Direction Side)> Find(CollisionMap collision, GroundMap ground)
    {
        ArgumentNullException.ThrowIfNull(collision);
        ArgumentNullException.ThrowIfNull(ground);
        var edges = new List<(TilePosition, Direction)>();
        for (int z = 0; z < collision.Height; z++)
        {
            for (int x = 0; x < collision.Width; x++)
            {
                var tile = new TilePosition(x, z);
                if (!collision.IsWalkable(tile) || ground.At(tile) != GroundKind.Wood)
                    continue;
                foreach (var side in Sides)
                {
                    var next = tile.Step(side);
                    if (collision.Contains(next) && collision.GetTile(next) == TileKind.Water)
                        edges.Add((tile, side));
                }
            }
        }

        return edges;
    }
}
