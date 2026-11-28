using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Protocol.Messages;

/// <summary>
/// Full world snapshot sent every tick. Simple and impossible to get out of sync;
/// deltas can replace it in the online phase if bandwidth ever matters.
/// </summary>
public sealed record WorldStateMessage(
    long WorldTick,
    IReadOnlyList<EntitySnapshot> Entities,
    IReadOnlyList<TilePosition> OpenDoors,
    IReadOnlyList<ObjectSnapshot> Objects) : ServerMessage;
