using Ravenscape.Server.Core;
using Ravenscape.Server.Inventory;
using Ravenscape.Server.Skills;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Server.Players;

/// <summary>
/// Inputs phase: validates the player's requests. The client only names a tile or slot;
/// routes, requirements and outcomes are always decided here.
/// When several clicks arrive in one tick, only the last one counts, as a player would expect,
/// and earlier ones are not even pathfound (cheap under a click flood).
/// </summary>
public sealed class PlayerCommandSystem : ITickSystem
{
    public TickPhase Phase => TickPhase.Inputs;

    public void Process(TickContext context)
    {
        // Dropping does not interrupt what the player is doing, so every drop counts.
        foreach (var drop in context.Commands.OfType<DropItemCommand>())
            InventoryCommands.Drop(context, drop.InventorySlot);

        // The run toggle does not interrupt anything either; the latest wish wins.
        if (context.Commands.OfType<SetRunCommand>().LastOrDefault() is { } setRun
            && !context.World.Character.Run.TrySetRunning(setRun.Running))
            context.Emit(new ActionRejectedMessage(ActionRejection.NotEnoughRunEnergy));

        var last = context.Commands.LastOrDefault(c => c is MoveToCommand or InteractDoorCommand or GatherCommand or LightFireCommand);
        if (last is null)
            return;

        // Any new click ends whatever the player was doing before.
        var player = context.World.Player;
        context.World.Character.Action = null;
        player.PendingDoor = null;
        player.ClearPath();

        switch (last)
        {
            case MoveToCommand move:
                MovementCommands.MoveTo(context, move.Target);
                break;
            case InteractDoorCommand interact:
                MovementCommands.InteractDoor(context, interact.Door);
                break;
            case GatherCommand gather:
                GatheringCommands.Start(context, gather.Target);
                break;
            case LightFireCommand light:
                FiremakingCommands.Start(context, light.InventorySlot);
                break;
        }
    }
}
