using Ravenscape.Server.Core;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Skills;

/// <summary>Validates a click on a tree or rock and sends the player walking to it.</summary>
public static class GatheringCommands
{
    public static void Start(TickContext context, TilePosition target)
    {
        var world = context.World;
        var player = world.Player;
        var character = world.Character;

        var node = world.Objects.NodeAt(target);
        if (node is null || node.IsDepleted)
        {
            context.Emit(new ActionRejectedMessage(ActionRejection.NothingToGather));
            return;
        }

        var definition = node.Definition;
        var product = world.Content.Items.Get(definition.ProductItemId);
        if (!SkillChecks.HasLevel(context, character, definition.SkillId, definition.Level)
            || SkillChecks.UsableTool(context, character, definition.Tool, definition.SkillId) is null
            || !SkillChecks.HasInventorySpace(context, character, product))
            return;

        if (player.Position.ChebyshevDistanceTo(target) > MovementRules.MaxDestinationDistance)
        {
            context.Emit(new ActionRejectedMessage(ActionRejection.TooFar));
            return;
        }

        var path = Pathfinder.FindPathToCardinalNeighbour(world.Collision, player.Position, target, MovementRules.MaxSearchNodes);
        if (!path.ReachedGoal)
        {
            context.Emit(new ActionRejectedMessage(ActionRejection.Unreachable));
            return;
        }

        player.SetPath(path.Steps);
        character.Action = new GatherAction(node);
    }
}
