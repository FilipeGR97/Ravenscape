using Ravenscape.Server.Core;
using Ravenscape.Server.World;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Players;

/// <summary>
/// Inputs phase: validates the player's movement requests and turns them into a path.
/// The client only names a tile; the route is always computed here.
/// When several clicks arrive in one tick, the last one wins, as a player would expect.
/// </summary>
public sealed class PlayerCommandSystem : ITickSystem
{
    public TickPhase Phase => TickPhase.Inputs;

    public void Process(TickContext context)
    {
        // Only the last movement request matters; earlier ones in the same tick would be
        // overwritten anyway, so they are not even pathfound (cheap under a click flood).
        switch (context.Commands.LastOrDefault(c => c is MoveToCommand or InteractDoorCommand))
        {
            case MoveToCommand move:
                HandleMove(context, move.Target);
                break;
            case InteractDoorCommand interact:
                HandleDoor(context, interact.Door);
                break;
        }
    }

    private static void HandleMove(TickContext context, TilePosition target)
    {
        var player = context.World.Player;
        player.PendingDoor = null;
        if (!IsWithinReach(context.World, player, target))
        {
            Reject(context, player, ActionRejection.TooFar);
            return;
        }

        var path = Pathfinder.FindPath(context.World.Collision, player.Position, target, MovementRules.MaxSearchNodes);
        if (!path.HasSteps && !path.ReachedGoal)
        {
            Reject(context, player, ActionRejection.Unreachable);
            return;
        }

        player.SetPath(path.Steps);
    }

    private static void HandleDoor(TickContext context, TilePosition door)
    {
        var player = context.World.Player;
        player.PendingDoor = null;
        if (!context.World.Doors.IsDoor(door))
        {
            Reject(context, player, ActionRejection.NotADoor);
            return;
        }

        if (!IsWithinReach(context.World, player, door))
        {
            Reject(context, player, ActionRejection.TooFar);
            return;
        }

        var path = Pathfinder.FindPathToCardinalNeighbour(
            context.World.Collision, player.Position, door, MovementRules.MaxSearchNodes);
        if (!path.ReachedGoal)
        {
            Reject(context, player, ActionRejection.Unreachable);
            return;
        }

        player.SetPath(path.Steps);
        player.PendingDoor = door;
    }

    private static bool IsWithinReach(WorldState world, WorldEntity player, TilePosition target) =>
        world.Map.Collision.Contains(target)
        && player.Position.ChebyshevDistanceTo(target) <= MovementRules.MaxDestinationDistance;

    private static void Reject(TickContext context, WorldEntity player, ActionRejection reason)
    {
        // A refused click stops the player, matching what they see: nothing happens.
        player.ClearPath();
        context.Emit(new ActionRejectedMessage(reason));
    }
}
