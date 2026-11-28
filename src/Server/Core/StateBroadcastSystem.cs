using Ravenscape.Server.Skills;
using Ravenscape.Server.World;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Server.Core;

/// <summary>Last phase of the tick: tells the client the resulting world state and, when it changed, the player's.</summary>
public sealed class StateBroadcastSystem : ITickSystem
{
    public TickPhase Phase => TickPhase.StateOutput;

    public void Process(TickContext context)
    {
        var world = context.World;
        var entities = world.Entities.Select(e => Snapshot(world, e)).ToArray();
        var objects = world.Objects.Nodes
            .Select(n => new ObjectSnapshot(n.Position, WorldObjectKind.ResourceNode, n.Definition.Id, n.IsDepleted))
            .Concat(world.Objects.Fires.Select(f => new ObjectSnapshot(f.Position, WorldObjectKind.Fire, f.LogItemId, false)))
            .ToArray();
        context.Emit(new WorldStateMessage(context.Tick, entities, world.Doors.OpenDoors, objects));

        var character = world.Character;
        if (character.Run.HasUnsentChanges)
        {
            context.Emit(new RunEnergyMessage(character.Run.Percent, character.Run.IsRunning));
            character.Run.MarkSent();
        }

        if (!character.HasUnsentChanges)
            return;
        context.Emit(new PlayerStateMessage(
            new Dictionary<string, long>(character.Skills.Xp, StringComparer.Ordinal),
            character.Inventory.Slots.ToArray(),
            character.Tools.Tools.ToArray()));
        character.MarkSent();
    }

    private static EntitySnapshot Snapshot(WorldState world, WorldEntity entity)
    {
        var activity = EntityActivity.Idle;
        Shared.World.TilePosition? facing = null;
        if (entity == world.Player && !entity.HasPath)
        {
            switch (world.Character.Action)
            {
                case GatherAction gather when !gather.Target.IsDepleted && entity.Position.IsCardinallyAdjacentTo(gather.Target.Position):
                    activity = gather.Target.Definition.Tool == ToolKind.Hatchet ? EntityActivity.Woodcutting : EntityActivity.Mining;
                    facing = gather.Target.Position;
                    break;
                case FiremakingAction:
                    activity = EntityActivity.Firemaking;
                    break;
            }
        }

        return new EntitySnapshot(entity.Id, entity.Kind, entity.Name, entity.Position, activity, facing, entity.RunVia);
    }
}
