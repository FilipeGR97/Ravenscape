using Ravenscape.Server.Core;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.World;

/// <summary>
/// Movement phase: every entity walks one tile per tick; the player runs two when running is on,
/// paying run energy per tile run (decision 0006). Each step is re-checked, because the world may have changed since the path was planned
/// (a door closed, for example). A blocked step ends the walk instead of passing through.
/// </summary>
public sealed class MovementSystem : ITickSystem
{
    public TickPhase Phase => TickPhase.Movement;

    public void Process(TickContext context)
    {
        var world = context.World;
        foreach (var entity in world.Entities)
        {
            bool isPlayer = entity == world.Player;
            int maxSteps = isPlayer ? world.Character.Run.TilesPerTick : MovementRules.WalkTilesPerTick;
            int steps = 0;
            TilePosition? firstStep = null;
            while (steps < maxSteps && TryStep(world.Collision, entity))
            {
                steps++;
                firstStep ??= entity.Position;
            }

            entity.RunVia = steps > 1 ? firstStep : null;

            if (isPlayer && world.Character.Run.ApplyTick(steps))
                context.Emit(GameTextMessage.Of(GameTextKeys.RunEnergyDepleted));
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
