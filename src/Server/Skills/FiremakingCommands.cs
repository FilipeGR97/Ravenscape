using Ravenscape.Server.Core;
using Ravenscape.Server.World;
using Ravenscape.Shared.Gathering;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Skills;

/// <summary>Validates "use this log" and starts lighting a campfire where the player stands.</summary>
public static class FiremakingCommands
{
    public static void Start(TickContext context, int inventorySlot)
    {
        var world = context.World;
        var character = world.Character;
        var stack = character.Inventory.At(inventorySlot);
        if (stack is null || !world.Content.Fires.TryGet(stack.ItemId, out var fire))
        {
            context.Emit(new ActionRejectedMessage(ActionRejection.InvalidItem));
            return;
        }

        if (!SkillChecks.HasLevel(context, character, GatheringRules.FiremakingSkillId, fire.Level)
            || SkillChecks.UsableTool(context, character, ToolKind.Firestarter, GatheringRules.FiremakingSkillId) is null)
            return;

        if (!CanLightAt(world, world.Player.Position))
        {
            context.Emit(GameTextMessage.Of(GameTextKeys.CannotLightHere));
            return;
        }

        world.Player.ClearPath();
        world.Player.PendingDoor = null;
        character.Action = new FiremakingAction(fire.LogItemId);
    }

    /// <summary>Fires go on plain floor only: never in a doorway, never on top of another object.</summary>
    public static bool CanLightAt(WorldState world, TilePosition tile) =>
        world.Map.Collision.GetTile(tile) == TileKind.Floor && !world.Objects.IsOccupied(tile);
}
