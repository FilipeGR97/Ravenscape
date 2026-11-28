using Godot;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Client.UI;

/// <summary>
/// The player-facing interface: side panel (inventory, skills), chat box, XP/level feedback and
/// the action text under the mouse. Built in code so the layout lives in one readable place.
/// Shows only what the simulation reports; it never changes game state itself.
/// </summary>
public partial class GameUi : Control
{
    private const float SidePanelWidth = 300f;

    private InventoryPanel _inventory = null!;
    private SkillsPanel _skills = null!;
    private ChatBox _chat = null!;
    private FeedbackLayer _feedback = null!;
    private Label _hover = null!;

    /// <summary>Slot, Shift held (examine), Ctrl held (drop).</summary>
    public event Action<int, bool, bool>? InventorySlotClicked;

    public override void _Ready()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;

        _feedback = new FeedbackLayer();
        AddChild(_feedback);

        _chat = new ChatBox();
        AddChild(_chat);

        var side = new PanelContainer
        {
            AnchorLeft = 1f,
            AnchorRight = 1f,
            OffsetLeft = -SidePanelWidth - 16f,
            OffsetRight = -16f,
            OffsetTop = 16f,
            OffsetBottom = 470f,
        };
        side.AddThemeStyleboxOverride("panel", UiStyle.Panel());
        AddChild(side);

        var tabs = new TabContainer();
        side.AddChild(tabs);
        _inventory = new InventoryPanel();
        _skills = new SkillsPanel();
        tabs.AddChild(_inventory);
        tabs.AddChild(_skills);
        _inventory.SlotClicked += (slot, shift, ctrl) => InventorySlotClicked?.Invoke(slot, shift, ctrl);

        _hover = new Label { MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        _hover.AddThemeColorOverride("font_color", UiStyle.Highlight);
        _hover.AddThemeColorOverride("font_outline_color", Colors.Black);
        _hover.AddThemeConstantOverride("outline_size", 6);
        AddChild(_hover);
    }

    public void Configure(GameContent content)
    {
        _inventory.Configure(content.Items);
        _skills.Configure(content.Skills, content.Combat.CombatLevel);
    }

    public void ShowPlayerState(PlayerStateMessage state)
    {
        _inventory.Show(state.Inventory, state.Tools);
        _skills.Show(state.SkillXp);
    }

    public void AddChatLine(string text, Color? color = null) => _chat.Add(text, color);

    public void ShowXpGain(string skillName, int amount, int? newLevel)
    {
        _feedback.ShowXpDrop(skillName, amount);
        if (newLevel is int level)
            _feedback.ShowLevelUp(skillName, level);
    }

    /// <summary>Action text that follows the mouse, e.g. "Cortar Pinheiro". Null hides it.</summary>
    public void SetHoverText(string? text)
    {
        _hover.Visible = text is not null;
        _hover.Text = text ?? string.Empty;
    }

    public override void _Process(double delta)
    {
        if (_hover.Visible)
            _hover.Position = GetViewport().GetMousePosition() + new Vector2(18f, 14f);
    }
}
