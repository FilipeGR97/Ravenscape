namespace Ravenscape.Shared.World;

/// <summary>
/// How much of a tile the man-made layer (path, paving, planks) covers. A tile splits into two
/// triangles along the diagonal that does not touch <see cref="TileSurface.Corner"/>.
/// </summary>
public enum OverlayShape
{
    /// <summary>Only natural ground.</summary>
    None = 0,

    /// <summary>The whole tile is paved.</summary>
    Full = 1,

    /// <summary>Paved except the triangle at the corner, which shows the ground: a rounded outer edge.</summary>
    CutCorner = 2,

    /// <summary>Natural ground with only the triangle at the corner paved: a filled inner bend.</summary>
    CornerOnly = 3,
}
