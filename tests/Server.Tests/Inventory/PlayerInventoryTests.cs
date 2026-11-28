using Ravenscape.Server.Inventory;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Items;

namespace Ravenscape.Server.Tests.Inventory;

public sealed class PlayerInventoryTests
{
    private static readonly ItemDefinition Log = TestWorlds.RealContent.Items.Get("log_pine");
    private static readonly ItemDefinition Ore = TestWorlds.RealContent.Items.Get("ore_copper");
    private static readonly ItemDefinition Tool = TestWorlds.RealContent.Items.Get("tool_hatchet_field");
    private static readonly ItemDefinition Coins = new("coins", "Moedas", "Brilham.", ItemCategory.Ore, Stackable: true, Tool: null);

    [Fact]
    public void NewInventory_Has28EmptySlots()
    {
        var inventory = new PlayerInventory();

        Assert.Equal(28, inventory.Slots.Count);
        Assert.Equal(28, inventory.FreeSlots);
        Assert.False(inventory.IsFull);
    }

    [Fact]
    public void NonStackable_TakesOneSlotEach()
    {
        var inventory = new PlayerInventory();

        Assert.True(inventory.TryAdd(Log, 3));

        Assert.Equal(25, inventory.FreeSlots);
        Assert.Equal(3, inventory.Count("log_pine"));
    }

    [Fact]
    public void AddThatDoesNotFit_ChangesNothing()
    {
        var inventory = new PlayerInventory();
        inventory.TryAdd(Log, 26);

        Assert.False(inventory.TryAdd(Ore, 3));

        Assert.Equal(2, inventory.FreeSlots);
        Assert.Equal(0, inventory.Count("ore_copper"));
    }

    [Fact]
    public void FullInventory_RejectsMore()
    {
        var inventory = new PlayerInventory();
        inventory.TryAdd(Log, 28);

        Assert.True(inventory.IsFull);
        Assert.False(inventory.TryAdd(Log));
        Assert.Equal(28, inventory.Count("log_pine"));
    }

    [Fact]
    public void Stackable_MergesIntoOneSlot_AndNeverOverflows()
    {
        var inventory = new PlayerInventory();

        inventory.TryAdd(Coins, 10);
        inventory.TryAdd(Coins, 5);

        Assert.Equal(27, inventory.FreeSlots);
        Assert.Equal(15, inventory.Count("coins"));
        Assert.False(inventory.TryAdd(Coins, InventoryRules.MaxStack));
        Assert.Equal(15, inventory.Count("coins"));
    }

    [Fact]
    public void Tools_NeverGoIntoTheInventory()
    {
        var inventory = new PlayerInventory();

        Assert.False(inventory.TryAdd(Tool));
        Assert.Equal(28, inventory.FreeSlots);
    }

    [Theory]
    [InlineData(-1, "log_pine", 1)]
    [InlineData(28, "log_pine", 1)]
    [InlineData(0, "ore_copper", 1)]
    [InlineData(0, "log_pine", 2)]
    [InlineData(0, "log_pine", 0)]
    public void Remove_WithWrongSlotItemOrAmount_ChangesNothing(int slot, string itemId, int quantity)
    {
        var inventory = new PlayerInventory();
        inventory.TryAdd(Log);

        Assert.False(inventory.TryRemoveFromSlot(slot, itemId, quantity));
        Assert.Equal(1, inventory.Count("log_pine"));
    }

    [Fact]
    public void Remove_EmptiesTheSlot()
    {
        var inventory = new PlayerInventory();
        inventory.TryAdd(Log);

        Assert.True(inventory.TryRemoveFromSlot(0, "log_pine"));
        Assert.Null(inventory.At(0));
        Assert.False(inventory.TryRemoveFromSlot(0, "log_pine"));
    }

    [Fact]
    public void Restore_SameSlotTwice_Throws()
    {
        var inventory = new PlayerInventory();
        inventory.Restore(4, new ItemStack("log_pine", 1));

        Assert.Throws<InvalidOperationException>(() => inventory.Restore(4, new ItemStack("ore_tin", 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => inventory.Restore(40, new ItemStack("ore_tin", 1)));
    }
}
