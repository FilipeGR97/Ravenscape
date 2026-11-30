using Godot;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Text;

namespace Ravenscape.Client.UI;

/// <summary>28-slot grid (4 × 7) plus the tool bag. Click uses the item, Shift+click examines it, Ctrl+click drops it.</summary>
public partial class InventoryPanel : VBoxContainer
{
    private const int Columns = 4;
    private static readonly Vector2 SlotSize = new(64, 44);
    private static readonly Color SlotFill = new(0.10f, 0.09f, 0.09f, 0.85f);
    private static readonly Color SlotHover = new(0.18f, 0.15f, 0.12f, 0.9f);

    private readonly List<Button> _slots = new();
    private Catalog<ItemDefinition>? _items;
    private GameTextCatalog? _texts;
    private Label _toolsLabel = null!;
    private HBoxContainer _toolRow = null!;

    /// <summary>Slot index plus whether Shift (examine) and Ctrl (drop) were held.</summary>
    public event Action<int, bool, bool>? SlotClicked;

    public override void _Ready()
    {
        var grid = new GridContainer { Columns = Columns };
        grid.AddThemeConstantOverride("h_separation", 4);
        grid.AddThemeConstantOverride("v_separation", 4);
        AddChild(grid);

        for (int i = 0; i < InventoryRules.SlotCount; i++)
        {
            int slot = i;
            var button = SlotButton(SlotSize);
            button.Pressed += () => SlotClicked?.Invoke(slot, Input.IsKeyPressed(Key.Shift), Input.IsKeyPressed(Key.Ctrl));
            grid.AddChild(button);
            _slots.Add(button);
        }

        // Tool bag: separate row, outside the 28 slots, so tools never take inventory space.
        _toolsLabel = new Label();
        _toolsLabel.AddThemeFontSizeOverride("font_size", 12);
        _toolsLabel.AddThemeColorOverride("font_color", UiStyle.Parchment);
        AddChild(_toolsLabel);
        _toolRow = new HBoxContainer();
        _toolRow.AddThemeConstantOverride("separation", 4);
        AddChild(_toolRow);
    }

    public void Configure(Catalog<ItemDefinition> items, GameTextCatalog texts)
    {
        _items = items;
        _texts = texts;
        Name = texts.Format(GameTextKeys.TabInventory);
    }

    public void Show(IReadOnlyList<ItemStack?> inventory, IReadOnlyList<string> tools)
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            var stack = i < inventory.Count ? inventory[i] : null;
            ItemDefinition? item = null;
            if (stack is not null && _items is not null && !_items.TryGet(stack.ItemId, out item))
                item = null;
            Fill(_slots[i], item, stack?.Quantity ?? 0);
        }

        _toolsLabel.Text = _texts?.Format(GameTextKeys.ToolBag) ?? string.Empty;
        ShowTools(tools);
    }

    private void ShowTools(IReadOnlyList<string> tools)
    {
        foreach (var child in _toolRow.GetChildren())
            child.QueueFree();

        foreach (string id in tools)
        {
            if (_items is null || !_items.TryGet(id, out var tool))
                continue;
            var slot = SlotButton(SlotSize);
            Fill(slot, tool, 1);
            _toolRow.AddChild(slot);
        }
    }

    /// <summary>A recessed slot holding a drawn icon; the name and description show on hover.</summary>
    public static Button SlotButton(Vector2 size)
    {
        var button = new Button { CustomMinimumSize = size, FocusMode = FocusModeEnum.None };
        button.AddThemeStyleboxOverride("normal", UiStyle.Slot(SlotFill));
        button.AddThemeStyleboxOverride("hover", UiStyle.Slot(SlotHover));
        button.AddThemeStyleboxOverride("pressed", UiStyle.Slot(SlotFill.Darkened(0.3f)));
        button.AddChild(new ItemIcon { Name = "Icon" });
        return button;
    }

    public static void Fill(Button slot, ItemDefinition? item, int quantity)
    {
        slot.GetNode<ItemIcon>("Icon").Show(item, quantity);
        slot.TooltipText = item is null ? string.Empty : $"{item.Name}\n{item.Examine}";
    }
}
