using Godot;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Text;

namespace Ravenscape.Client.UI;

/// <summary>28-slot grid (4 × 7) plus the tool bag. Click uses the item, Shift+click examines it, Ctrl+click drops it.</summary>
public partial class InventoryPanel : VBoxContainer
{
    private const int Columns = 4;
    private static readonly Vector2 SlotSize = new(64, 40);
    private static readonly Color EmptySlot = new(1f, 1f, 1f, 0.06f);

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
            var button = new Button
            {
                CustomMinimumSize = SlotSize,
                FocusMode = FocusModeEnum.None,
                ClipText = true,
                AutowrapMode = TextServer.AutowrapMode.WordSmart,
            };
            button.AddThemeFontSizeOverride("font_size", 11);
            button.Pressed += () => SlotClicked?.Invoke(slot, Input.IsKeyPressed(Key.Shift), Input.IsKeyPressed(Key.Ctrl));
            grid.AddChild(button);
            _slots.Add(button);
            ShowEmpty(button);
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
            if (stack is null || _items is null || !_items.TryGet(stack.ItemId, out var item))
            {
                ShowEmpty(_slots[i]);
                continue;
            }

            var button = _slots[i];
            button.Text = stack.Quantity > 1 ? $"{item.Name}\n×{stack.Quantity}" : item.Name;
            button.TooltipText = $"{item.Name}\n{item.Examine}";
            var style = UiStyle.Slot(ItemIcons.ColorOf(item.Id));
            button.AddThemeStyleboxOverride("normal", style);
            button.AddThemeStyleboxOverride("hover", UiStyle.Slot(ItemIcons.ColorOf(item.Id).Lightened(0.2f)));
            button.AddThemeStyleboxOverride("pressed", style);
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
            var slot = new Button
            {
                Text = tool.Name,
                TooltipText = $"{tool.Name}\n{tool.Examine}",
                CustomMinimumSize = new Vector2(88, 40),
                FocusMode = FocusModeEnum.None,
                AutowrapMode = TextServer.AutowrapMode.WordSmart,
                ClipText = true,
            };
            slot.AddThemeFontSizeOverride("font_size", 10);
            var style = UiStyle.Slot(ItemIcons.ColorOf(tool.Id));
            slot.AddThemeStyleboxOverride("normal", style);
            slot.AddThemeStyleboxOverride("hover", UiStyle.Slot(ItemIcons.ColorOf(tool.Id).Lightened(0.2f)));
            slot.AddThemeStyleboxOverride("pressed", style);
            _toolRow.AddChild(slot);
        }
    }

    private static void ShowEmpty(Button button)
    {
        button.Text = string.Empty;
        button.TooltipText = string.Empty;
        var style = UiStyle.Slot(EmptySlot);
        button.AddThemeStyleboxOverride("normal", style);
        button.AddThemeStyleboxOverride("hover", style);
        button.AddThemeStyleboxOverride("pressed", style);
    }
}
