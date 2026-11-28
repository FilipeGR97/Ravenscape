using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Server.Core;

/// <summary>Last phase of the tick: tells the client the resulting world state.</summary>
public sealed class StateBroadcastSystem : ITickSystem
{
    public TickPhase Phase => TickPhase.StateOutput;

    public void Process(TickContext context)
    {
        var world = context.World;
        var entities = world.Entities
            .Select(e => new EntitySnapshot(e.Id, e.Kind, e.Name, e.Position))
            .ToArray();
        context.Emit(new WorldStateMessage(context.Tick, entities, world.Doors.OpenDoors));
    }
}
