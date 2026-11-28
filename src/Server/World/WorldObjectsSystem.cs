using Ravenscape.Server.Core;

namespace Ravenscape.Server.World;

/// <summary>NPC phase: trees and rocks respawn, fires burn out. Runs before skills, so a node that comes back is usable the same tick.</summary>
public sealed class WorldObjectsSystem : ITickSystem
{
    public TickPhase Phase => TickPhase.Npcs;

    public void Process(TickContext context) => context.World.Objects.Update(context.Tick);
}
