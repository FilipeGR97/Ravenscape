using Ravenscape.Server.Core;
using Ravenscape.Server.World;
using Ravenscape.Shared.Gathering;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Skills;

/// <summary>
/// Skills phase: lighting a campfire. One click lights one fire (owner's decision: an action ends
/// when its resource is used up); the player then steps off the fire and waits for the next click.
/// </summary>
public sealed class FiremakingSystem : ITickSystem
{
    /// <summary>Where to step after lighting a fire, in order of preference.</summary>
    private static readonly Direction[] StepAside = { Direction.West, Direction.East, Direction.South, Direction.North };

    private readonly Random _random;

    public FiremakingSystem(Random random) => _random = random ?? throw new ArgumentNullException(nameof(random));

    public TickPhase Phase => TickPhase.Skills;

    public void Process(TickContext context)
    {
        var world = context.World;
        var character = world.Character;
        if (character.Action is not FiremakingAction action || world.Player.HasPath)
            return;

        var fire = world.Content.Fires.Get(action.LogItemId);
        if (character.Inventory.FindSlot(action.LogItemId) < 0)
        {
            character.Action = null;
            return;
        }

        if (!FiremakingCommands.CanLightAt(world, world.Player.Position))
        {
            context.Emit(GameTextMessage.Of(GameTextKeys.CannotLightHere));
            character.Action = null;
            return;
        }

        // Re-checked every attempt: the speed comes from the firestarter, like every other tool.
        var firestarter = character.Tools.BestUsable(
            world.Content.Items, ToolKind.Firestarter, character.Skills.LevelOf(GatheringRules.FiremakingSkillId));
        if (firestarter?.Tool is not { } tool)
        {
            character.Action = null;
            return;
        }

        if (action.NextAttemptTick is null)
        {
            context.Emit(GameTextMessage.Of(GameTextKeys.FireStart));
            action.NextAttemptTick = context.Tick + tool.AttemptTicks;
            return;
        }

        if (context.Tick < action.NextAttemptTick)
            return;
        action.NextAttemptTick = context.Tick + tool.AttemptTicks;

        int level = character.Skills.LevelOf(GatheringRules.FiremakingSkillId);
        if ((decimal)_random.NextDouble() >= fire.Success.Evaluate(level, fire.Level))
            return;

        LightFire(context, action, fire);
    }

    private static void LightFire(TickContext context, FiremakingAction action, FireDefinition fire)
    {
        var world = context.World;
        var character = world.Character;
        var player = world.Player;
        int slot = character.Inventory.FindSlot(action.LogItemId);
        if (!character.Inventory.TryRemoveFromSlot(slot, action.LogItemId))
        {
            character.Action = null;
            return;
        }

        character.MarkChanged();
        world.Objects.AddFire(new FireInstance(player.Position, action.LogItemId, context.Tick + fire.BurnTicks));
        context.Emit(GameTextMessage.Of(GameTextKeys.FireLit));
        SkillRewards.Grant(context, character, GatheringRules.FiremakingSkillId, fire.Xp);

        // The fire now blocks this tile, so the player steps off it. Prefer a tile where another
        // fire can be lit (never an open doorway), so the next click works right away.
        var walkable = StepAside.Select(player.Position.Step).Where(world.Collision.IsWalkable).ToList();
        var free = walkable.Where(tile => FiremakingCommands.CanLightAt(world, tile)).Concat(walkable)
            .Cast<TilePosition?>().FirstOrDefault();
        if (free is { } step)
            player.SetPath(new[] { step });

        character.Action = null;
    }
}
