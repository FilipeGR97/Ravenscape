namespace Ravenscape.Shared.World;

/// <summary>
/// What the ground of one tile is made of, in two layers: <paramref name="Underlay"/> is the natural
/// ground that blends softly into its neighbours; <paramref name="Overlay"/> is the man-made layer
/// drawn on top with crisp edges, shaped by <paramref name="Shape"/> and <paramref name="Corner"/>.
/// </summary>
public readonly record struct TileSurface(GroundKind Underlay, GroundKind? Overlay, OverlayShape Shape, TileCorner Corner);
