using Ravenscape.Server.Core;
using Ravenscape.Server.Persistence;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Items;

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
            character.Tools.Tools.ToList(),
            new SavedRunState(character.Run.Energy, character.Run.IsRunning));
    }

    /// <summary>
    /// Builds the character from a save, or a new one with the starting kit.
    /// </summary>
    /// <exception cref="PersistenceException">
    /// The save holds something the current data does not recognise (a renamed or removed id) or
    /// an impossible row (a tool in the inventory, a bad quantity). Loading is refused on purpose:
    /// skipping the entry would let the next autosave erase it for good. Fix data/ (or migrate the
    /// save) and the untouched file loads again.
    /// </exception>
    public static PlayerCharacter FromSave(CharacterSaveData? saved, GameContent content, IGameLogger logger)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(logger);
        var character = new PlayerCharacter(content.Skills, content.RunEnergy);
        if (saved is null)
        {
            foreach (string tool in content.StartingTools)
                character.Tools.Add(tool);
            return character;
        }

        var problems = FindProblems(saved, content).ToList();
        if (problems.Count > 0)
        {
            string details = string.Join("; ", problems);
            logger.Error($"Save refused, left untouched: {details}");
            throw new PersistenceException(
                $"The save has entries the current game data does not accept ({details}). " +
                "Nothing was changed. Restore the missing ids in data/ or migrate the save.");
        }

        foreach (var (skillId, xp) in saved.SkillXp)
            character.Skills.Restore(skillId, xp);
        foreach (var slot in saved.Inventory)
            character.Inventory.Restore(slot.Slot, new ItemStack(slot.ItemId, slot.Quantity));
        foreach (string tool in saved.Tools)
            character.Tools.Add(tool);
        if (saved.Run is { } run)
        {
            if (run.Energy > content.RunEnergy.MaxEnergy)
                logger.Warning($"Saved run energy {run.Energy} is above the maximum {content.RunEnergy.MaxEnergy}; capped.");
            character.Run.Restore(run.Energy, run.Running);
        }

        return character;
    }

    private static IEnumerable<string> FindProblems(CharacterSaveData saved, GameContent content)
    {
        foreach (string skillId in saved.SkillXp.Keys.Where(id => !content.Skills.TryGet(id, out _)))
            yield return $"unknown skill '{skillId}'";

        var usedSlots = new HashSet<int>();
        foreach (var slot in saved.Inventory)
        {
            if (!content.Items.TryGet(slot.ItemId, out var item))
                yield return $"unknown item '{slot.ItemId}' in slot {slot.Slot}";
            else if (item.Category == ItemCategory.Tool)
                yield return $"tool '{slot.ItemId}' stored in inventory slot {slot.Slot}";
            else if (slot.Quantity < 1 || (!item.Stackable && slot.Quantity != 1) || slot.Quantity > InventoryRules.MaxStack)
                yield return $"invalid quantity {slot.Quantity} of '{slot.ItemId}' in slot {slot.Slot}";

            if (slot.Slot is < 0 or >= InventoryRules.SlotCount || !usedSlots.Add(slot.Slot))
                yield return $"invalid or repeated inventory slot {slot.Slot}";
        }

        if (saved.Run is { Energy: < 0 } badRun)
            yield return $"negative run energy {badRun.Energy}";

        foreach (string tool in saved.Tools)
        {
            if (!content.Items.TryGet(tool, out var item) || item.Category != ItemCategory.Tool)
                yield return $"'{tool}' in the tool bag is not a known tool";
        }
    }
}
