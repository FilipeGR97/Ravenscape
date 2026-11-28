using Ravenscape.Server.Core;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.World;

/// <summary>
/// Movement phase: every entity takes up to <see cref="MovementRules.WalkTilesPerTick"/> steps.
/// Each step is re-checked, because the world may have changed since the path was planned
/// (a door closed, for example). A blocked step ends the walk instead of passing through.
/// </summary>
public sealed class MovementSystem : ITickSystem
{
    public TickPhase Phase => TickPhase.Movement;

    public void Process(TickContext context)
    {
        foreach (var entity in context.World.Entities)
        {
            for (int step = 0; step < MovementRules.WalkTilesPerTick; step++)
            {
                if (!TryStep(context.World.Collision, entity))
                    break;
            }
        }
    }

    private static bool TryStep(ITileWalkability collision, WorldEntity entity)
    {
        if (!entity.TryPeekNextStep(out var next))
            return false;

        var direction = new Direction(next.X - entity.Position.X, next.Z - entity.Position.Z);
        bool adjacent = entity.Position.ChebyshevDistanceTo(next) == 1;
        if (!adjacent || !Pathfinder.CanStep(collision, entity.Position, direction))
        {
            entity.ClearPath();
            return false;
        }

        entity.AdvanceAlongPath();
        return true;
    }
}
