using Ravenscape.Server.Core;
using Ravenscape.Server.World;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Players;

/// <summary>Validates "walk here" and "use this door" and turns them into a path computed by the simulation.</summary>
public static class MovementCommands
{
    public static void MoveTo(TickContext context, TilePosition target)
    {
        var player = context.World.Player;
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

    public static void InteractDoor(TickContext context, TilePosition door)
    {
        var player = context.World.Player;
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
