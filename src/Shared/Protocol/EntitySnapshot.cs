using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Protocol;

/// <summary>What the client needs to draw one entity this tick.</summary>
/// <param name="FacingTile">Tile the entity is working on (tree, rock), so the client can turn it that way.</param>
/// <param name="RunVia">When the entity ran two tiles this tick, the tile in between, so the client draws the real path.</param>
public sealed record EntitySnapshot(
    int EntityId,
    EntityKind Kind,
    string Name,
    TilePosition Position,
    EntityActivity Activity = EntityActivity.Idle,
    TilePosition? FacingTile = null,
    TilePosition? RunVia = null);
