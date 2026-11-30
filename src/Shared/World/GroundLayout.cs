namespace Ravenscape.Shared.World;

/// <summary>
/// Splits the ground into two layers, the way classic terrain reads: natural ground (grass, sand,
/// dirt) blends softly between tiles, while man-made ground (paths, paving, planks) keeps crisp
/// edges. Where a paved edge turns, the tile is cut on the diagonal, so a staircase of tiles reads
/// as a smooth bend or diagonal road. The shapes come from the neighbours, so map authors never
/// place them by hand. Visual only: walkability still comes from <see cref="CollisionMap"/>.
/// </summary>
public sealed class GroundLayout
{
    /// <summary>The ground under paving: grass beside a road blends into worn earth.</summary>
    public const GroundKind WornGround = GroundKind.Dirt;

    private static readonly TileCorner[] Corners =
        { TileCorner.NorthWest, TileCorner.NorthEast, TileCorner.SouthEast, TileCorner.SouthWest };

    private readonly CollisionMap _collision;
    private readonly GroundMap _ground;

    public GroundLayout(CollisionMap collision, GroundMap ground)
    {
        ArgumentNullException.ThrowIfNull(collision);
        ArgumentNullException.ThrowIfNull(ground);
        _collision = collision;
        _ground = ground;
    }

    public GroundLayout(WorldMap map)
        : this((map ?? throw new ArgumentNullException(nameof(map))).Collision, map.Ground)
    {
    }

    public static bool IsOverlay(GroundKind kind) =>
        kind is GroundKind.Path or GroundKind.Stone or GroundKind.Wood;

    /// <summary>Offset of a corner's diagonal neighbour; its two orthogonal neighbours share one axis each.</summary>
    public static Direction Toward(TileCorner corner) => corner switch
    {
        TileCorner.NorthWest => Direction.NorthWest,
        TileCorner.NorthEast => Direction.NorthEast,
        TileCorner.SouthEast => Direction.SouthEast,
        _ => Direction.SouthWest,
    };

    public TileSurface At(TilePosition tile)
    {
        var own = _ground.At(tile);
        if (IsOverlay(own))
        {
            var cut = SingleCorner(corner => Differs(tile, corner));
            return cut is { } corner
                ? new TileSurface(WornGround, own, OverlayShape.CutCorner, corner)
                : new TileSurface(WornGround, own, OverlayShape.Full, TileCorner.NorthWest);
        }

        // Riverbeds stay bare: paving under the water would show through it.
        if (_collision.GetTile(tile) != TileKind.Water)
        {
            var fill = SingleCorner(corner => FillKind(tile, corner) is not null);
            if (fill is { } corner)
                return new TileSurface(own, FillKind(tile, corner), OverlayShape.CornerOnly, corner);
        }

        return new TileSurface(own, null, OverlayShape.None, TileCorner.NorthWest);
    }

    /// <summary>
    /// Only one qualifying corner changes the shape. Two or more mean a stub or an isolated tile,
    /// which stays square: cutting both ends of a one-tile path would make it a spike.
    /// </summary>
    private static TileCorner? SingleCorner(Func<TileCorner, bool> qualifies)
    {
        TileCorner? found = null;
        foreach (var corner in Corners)
        {
            if (!qualifies(corner))
                continue;
            if (found is not null)
                return null;
            found = corner;
        }

        return found;
    }

    /// <summary>
    /// A paved corner is cut when all three tiles around it are natural ground. Where two pavings
    /// meet (a path onto a bridge, a road into a square) the joint stays square.
    /// </summary>
    private bool Differs(TilePosition tile, TileCorner corner)
    {
        var (side, front, diagonal) = Around(tile, corner);
        return IsNatural(side) && IsNatural(front) && IsNatural(diagonal);
    }

    /// <summary>A natural corner is filled when both tiles beside it carry the same paving.</summary>
    private GroundKind? FillKind(TilePosition tile, TileCorner corner)
    {
        var (side, front, _) = Around(tile, corner);
        if (IsNeutral(side) || IsNeutral(front))
            return null;
        var kind = _ground.At(side);
        return IsOverlay(kind) && _ground.At(front) == kind ? kind : null;
    }

    private static (TilePosition Side, TilePosition Front, TilePosition Diagonal) Around(TilePosition tile, TileCorner corner)
    {
        var toward = Toward(corner);
        return (new TilePosition(tile.X + toward.DX, tile.Z), new TilePosition(tile.X, tile.Z + toward.DZ), tile.Step(toward));
    }

    private bool IsNatural(TilePosition neighbour) =>
        !IsNeutral(neighbour) && !IsOverlay(_ground.At(neighbour));

    /// <summary>
    /// Walls and the map edge neither cut nor fill: buildings hide the ground under their walls, and
    /// a road running off the map must not round off at the border.
    /// </summary>
    private bool IsNeutral(TilePosition neighbour) =>
        !_collision.Contains(neighbour) || _collision.GetTile(neighbour) == TileKind.Wall;
}
