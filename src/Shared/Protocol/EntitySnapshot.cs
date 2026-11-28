using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Protocol;

/// <summary>What the client needs to draw one entity this tick.</summary>
public sealed record EntitySnapshot(int EntityId, EntityKind Kind, string Name, TilePosition Position);
