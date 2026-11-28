using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Protocol;

/// <summary>A world object as the client should draw it this tick.</summary>
/// <param name="TypeId">Resource node id (e.g. "tree_pine"), or the burning log id for a fire.</param>
public sealed record ObjectSnapshot(TilePosition Position, WorldObjectKind Kind, string TypeId, bool Depleted);
