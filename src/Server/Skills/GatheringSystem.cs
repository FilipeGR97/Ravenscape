using Ravenscape.Server.Core;
using Ravenscape.Server.World;
using Ravenscape.Shared.Gathering;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Skills;

/// <summary>
/// Skills phase: cutting and mining. One click is enough: the player keeps working, and when
/// the node runs out, walks to the nearest node of the same kind (owner's decision) or waits
/// for one to come back. Stops only when the inventory fills or the player does something else.
/// </summary>
public sealed class GatheringSystem : ITickSystem
{
    private readonly Random _random;

    public GatheringSystem(Random random) => _random = random ?? throw new ArgumentNullException(nameof(random));

    public TickPhase Phase => TickPhase.Skills;

    public void Process(TickContext context)
    {
        var world = context.World;
        if (world.Character.Action is not GatherAction action || world.Player.HasPath)
            return;

        if (!world.Player.Position.IsCardinallyAdjacentTo(action.Target.Position))
        {
            world.Character.Action = null; // The walk was cut short (a door closed, for example).
            return;
        }

        if (action.Target.IsDepleted)
        {
            action.NextAttemptTick = null;
            TryMoveToNextNode(world, action);
            return;
        }

        Work(context, action);
    }

    private void Work(TickContext context, GatherAction action)
    {
        var world = context.World;
        var character = world.Character;
        var definition = action.Target.Definition;
        var tool = character.Tools.BestUsable(world.Content.Items, definition.Tool, character.Skills.LevelOf(definition.SkillId));
        if (tool?.Tool is null)
        {
            character.Action = null;
            return;
        }

        if (action.NextAttemptTick is null)
        {
            context.Emit(GameTextMessage.Of(GameTextKeys.GatherStart(definition.SkillId)));
            action.NextAttemptTick = context.Tick + tool.Tool.AttemptTicks;
            return;
        }

        if (context.Tick < action.NextAttemptTick)
            return;
        action.NextAttemptTick = context.Tick + tool.Tool.AttemptTicks;

        int level = character.Skills.LevelOf(definition.SkillId);
        if (!Roll(definition.Success.Evaluate(level, definition.Level)))
            return;

        var product = world.Content.Items.Get(definition.ProductItemId);
        if (!character.Inventory.TryAdd(product))
        {
            context.Emit(GameTextMessage.Of(GameTextKeys.InventoryFull));
            character.Action = null;
            return;
        }

        character.MarkChanged();
        context.Emit(GameTextMessage.Of(GameTextKeys.GatherSuccess(definition.SkillId)));
        SkillRewards.Grant(context, character, definition.SkillId, definition.Xp);

        if (Roll(definition.DepleteChance))
        {
            action.Target.Deplete(context.Tick);
            action.NextAttemptTick = null;
            string depletedKey = GameTextKeys.GatherDepleted(definition.SkillId);
            if (world.Content.Texts.Contains(depletedKey))
                context.Emit(GameTextMessage.Of(depletedKey));
        }

        if (character.Inventory.IsFull)
        {
            context.Emit(GameTextMessage.Of(GameTextKeys.InventoryFull));
            character.Action = null;
        }
    }

    /// <summary>Nearest available node of the same kind within reach; stays put (waiting) if there is none.</summary>
    private static void TryMoveToNextNode(WorldState world, GatherAction action)
    {
        var player = world.Player;
        var candidates = world.Objects.Nodes
            .Where(n => n.Definition.Id == action.Target.Definition.Id && !n.IsDepleted)
            .Where(n => player.Position.ChebyshevDistanceTo(n.Position) <= GatheringRules.AutoContinueRadius)
            .OrderBy(n => player.Position.ChebyshevDistanceTo(n.Position))
            .ThenBy(n => n.Position.Z)
            .ThenBy(n => n.Position.X);

        foreach (var node in candidates)
        {
            var path = Pathfinder.FindPathToCardinalNeighbour(world.Collision, player.Position, node.Position, MovementRules.MaxSearchNodes);
            if (!path.ReachedGoal)
                continue;
            action.Target = node;
            player.SetPath(path.Steps);
            return;
        }
    }

    // NextDouble is in [0, 1): a chance of 1 always succeeds, a chance of 0 never does.
    private bool Roll(decimal chance) => (decimal)_random.NextDouble() < chance;
}
