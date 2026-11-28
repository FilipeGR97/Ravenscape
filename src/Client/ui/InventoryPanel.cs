using Godot;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Text;

namespace Ravenscape.Client.UI;

/// <summary>28-slot grid (4 × 7) plus the tool bag. Click uses the item, Shift+click examines it, Ctrl+click drops it.</summary>
public partial class InventoryPanel : VBoxContainer
{
    private const int Columns = 4;
    private static readonly Vector2 SlotSize = new(64, 48);
    private static readonly Color EmptySlot = new(1f, 1f, 1f, 0.06f);

    private readonly List<Button> _slots = new();
    private Catalog<ItemDefinition>? _items;
    private GameTextCatalog? _texts;
    private Label _toolsLabel = null!;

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

        _toolsLabel = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        _toolsLabel.AddThemeFontSizeOverride("font_size", 12);
        _toolsLabel.AddThemeColorOverride("font_color", UiStyle.Parchment);
        AddChild(_toolsLabel);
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

        var names = tools.Select(id => _items is not null && _items.TryGet(id, out var tool) ? tool.Name : id);
        _toolsLabel.Text = _texts?.Format(GameTextKeys.ToolBag, new Dictionary<string, string> { ["tools"] = string.Join(", ", names) }) ?? string.Empty;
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
