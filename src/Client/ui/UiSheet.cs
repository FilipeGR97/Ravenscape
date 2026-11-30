using Godot;
using Ravenscape.Shared.Items;

namespace Ravenscape.Client.UI;

/// <summary>
/// Look-dev page for the Style Lock Sheet (<c>-- --ui-sheet</c>): every base icon in its slot, the
/// three hit splats and a sample tooltip, in one framed panel at the centre of the screen. Dev only;
/// it shows data and the skin, nothing a player can act on.
/// </summary>
public partial class UiSheet : PanelContainer
{
    public const string Argument = "--ui-sheet";

    public static bool Requested => OS.GetCmdlineUserArgs().Contains(Argument);

    public void Fill(IEnumerable<ItemDefinition> items, HitSplatLayer splats)
    {
        var column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 10);
        AddChild(column);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 6);
        column.AddChild(row);
        var list = items.ToList();
        foreach (var item in list)
        {
            var slot = InventoryPanel.SlotButton(new Vector2(64, 52));
            InventoryPanel.Fill(slot, item, item.Category == ItemCategory.Ore ? 12 : 1);
            row.AddChild(slot);
        }

        if (list.FirstOrDefault() is { } sample)
        {
            var tooltip = new PanelContainer();
            tooltip.AddThemeStyleboxOverride("panel", new UiFrameBox(0.96f) { Wings = false });
            var text = new Label { Text = $"{sample.Name}\n{sample.Examine}" };
            text.AddThemeColorOverride("font_color", UiStyle.Parchment);
            text.AddThemeFontSizeOverride("font_size", 14);
            tooltip.AddChild(text);
            column.AddChild(tooltip);
        }

        var buttons = new HBoxContainer();
        buttons.AddThemeConstantOverride("separation", 8);
        foreach (string name in list.Take(2).Select(i => i.Name))
            buttons.AddChild(new Button { Text = name, FocusMode = FocusModeEnum.None });
        column.AddChild(buttons);
        column.AddChild(new Control { CustomMinimumSize = new Vector2(0f, HitSplat.Diameter + 8f) });

        // Centred and with splats pinned under it once the panel has its size.
        Callable.From(() =>
        {
            Size = GetCombinedMinimumSize();
            Position = (GetParentAreaSize() - Size) / 2f;
            float y = GetGlobalRect().End.Y - HitSplat.Diameter;
            float x = GetGlobalRect().GetCenter().X;
            splats.Pin(HitSplatKind.Damage, 14, new Vector2(x - 60f, y));
            splats.Pin(HitSplatKind.Block, 0, new Vector2(x, y));
            splats.Pin(HitSplatKind.Heal, 6, new Vector2(x + 60f, y));
        }).CallDeferred();
    }
}
