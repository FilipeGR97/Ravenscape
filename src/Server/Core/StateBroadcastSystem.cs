using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Server.Core;

/// <summary>Last phase of the tick: tells the client the resulting world state.</summary>
public sealed class StateBroadcastSystem : ITickSystem
{
    public TickPhase Phase => TickPhase.StateOutput;

    public void Process(TickContext context) => context.Emit(new WorldStateMessage(context.Tick));
}
