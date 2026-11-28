using Ravenscape.Shared.World;

namespace Ravenscape.Server.World;

/// <summary>A lit campfire. Blocks its tile until it burns out.</summary>
public sealed record FireInstance(TilePosition Position, string LogItemId, long BurnsOutAtTick);
