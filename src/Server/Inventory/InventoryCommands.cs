using Ravenscape.Server.Core;
using Ravenscape.Server.Skills;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Text;

namespace Ravenscape.Server.Inventory;

/// <summary>Inventory requests that do not involve a skill.</summary>
public static class InventoryCommands
{
    public static void Drop(TickContext context, int slot)
    {
        var character = context.World.Character;
        var stack = character.Inventory.At(slot);
        if (stack is null || !character.Inventory.TryRemoveFromSlot(slot, stack.ItemId, stack.Quantity))
        {
            context.Emit(new ActionRejectedMessage(ActionRejection.InvalidItem));
            return;
        }

        character.MarkChanged();
        string name = context.World.Content.Items.Get(stack.ItemId).Name;
        context.Emit(Texts.Make(GameTextKeys.ItemDropped, ("item", name)));
    }
}
