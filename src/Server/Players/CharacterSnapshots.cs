using Ravenscape.Server.Core;
using Ravenscape.Server.Persistence;
using Ravenscape.Shared.Data;

namespace Ravenscape.Server.Players;

/// <summary>Converts a <see cref="PlayerCharacter"/> to and from its save form.</summary>
public static class CharacterSnapshots
{
    public static CharacterSaveData ToSave(PlayerCharacter character)
    {
        ArgumentNullException.ThrowIfNull(character);
        var inventory = character.Inventory.Slots
            .Select((stack, slot) => stack is null ? null : new SavedInventorySlot(slot, stack.ItemId, stack.Quantity))
            .OfType<SavedInventorySlot>()
            .ToList();
        return new CharacterSaveData(
            new Dictionary<string, long>(character.Skills.Xp, StringComparer.Ordinal),
            inventory,
            character.Tools.Tools.ToList());
    }

    /// <summary>
    /// Builds the character from a save, or a new one with the starting kit. Entries pointing to
    /// ids that no longer exist in data/ are skipped and logged as errors: ids must never be
    /// renamed without a migration, so this means the data was changed by mistake.
    /// </summary>
    public static PlayerCharacter FromSave(CharacterSaveData? saved, GameContent content, IGameLogger logger)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(logger);
        var character = new PlayerCharacter(content.Skills);
        if (saved is null)
        {
            foreach (string tool in content.StartingTools)
                character.Tools.Add(tool);
            return character;
        }

        foreach (var (skillId, xp) in saved.SkillXp)
        {
            if (content.Skills.TryGet(skillId, out _))
                character.Skills.Restore(skillId, xp);
            else
                logger.Error($"Save has XP for unknown skill '{skillId}' ({xp} XP). Skipped; check data/skills for a renamed id.");
        }

        foreach (var slot in saved.Inventory)
        {
            if (content.Items.Contains(slot.ItemId))
                character.Inventory.Restore(slot.Slot, new Shared.Items.ItemStack(slot.ItemId, slot.Quantity));
            else
                logger.Error($"Save has unknown item '{slot.ItemId}' x{slot.Quantity} in slot {slot.Slot}. Skipped; check data/items for a renamed id.");
        }

        foreach (string tool in saved.Tools)
        {
            if (content.Items.Contains(tool))
                character.Tools.Add(tool);
            else
                logger.Error($"Save has unknown tool '{tool}'. Skipped; check data/items for a renamed id.");
        }

        return character;
    }
}
