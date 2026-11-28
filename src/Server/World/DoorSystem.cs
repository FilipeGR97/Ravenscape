using Ravenscape.Server.Core;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Server.World;

/// <summary>
/// Movement phase, after <see cref="MovementSystem"/>: toggles a door once the player
/// has finished walking and stands beside it.
/// </summary>
public sealed class DoorSystem : ITickSystem
{
    public TickPhase Phase => TickPhase.Movement;

    public void Process(TickContext context)
    {
        var player = context.World.Player;
        if (player.PendingDoor is not { } door || player.HasPath)
            return;

        player.PendingDoor = null;
        if (!player.Position.IsCardinallyAdjacentTo(door))
            return; // The walk was interrupted; the player clicks again if they still want it.

        var doors = context.World.Doors;
        bool closing = doors.IsOpen(door);
        if (closing && context.World.IsOccupied(door))
        {
            context.Emit(new ActionRejectedMessage(ActionRejection.DoorwayOccupied));
            return;
        }

        doors.SetOpen(door, !closing);
    }
}
