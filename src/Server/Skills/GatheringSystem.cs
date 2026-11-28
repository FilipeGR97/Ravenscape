using Ravenscape.Server.Core;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Text;

namespace Ravenscape.Server.Skills;

/// <summary>
/// Skills phase: cutting and mining. One click works that one tree or rock until it runs out
/// (owner's decision): then the player stops and waits for the next click. Also stops when the
/// inventory fills or the player does something else.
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

        // The walk was cut short (a door closed), or the node ran out while walking to it.
        if (!world.Player.Position.IsCardinallyAdjacentTo(action.Target.Position) || action.Target.IsDepleted)
        {
            world.Character.Action = null;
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
            character.Action = null; // Done with this one; the next click picks the next node.
            string depletedKey = GameTextKeys.GatherDepleted(definition.SkillId);
            if (world.Content.Texts.Contains(depletedKey))
                context.Emit(GameTextMessage.Of(depletedKey));
            return;
        }

        if (character.Inventory.IsFull)
        {
            context.Emit(GameTextMessage.Of(GameTextKeys.InventoryFull));
            character.Action = null;
        }
    }

    // NextDouble is in [0, 1): a chance of 1 always succeeds, a chance of 0 never does.
    private bool Roll(decimal chance) => (decimal)_random.NextDouble() < chance;
}
