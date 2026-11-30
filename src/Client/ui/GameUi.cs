using Godot;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Text;

namespace Ravenscape.Client.UI;

/// <summary>
/// The player-facing interface: minimap with compass and run orb, side panel (inventory, skills),
/// chat box, XP/level feedback and the action text under the mouse. Built in code so the layout lives in one readable place.
/// Shows only what the simulation reports; it never changes game state itself.
/// </summary>
public partial class GameUi : Control
{
    private const float SidePanelWidth = 300f;
    private const float SidePanelHeight = 420f;
    private const float ScreenMargin = 16f;

    private InventoryPanel _inventory = null!;
    private SkillsPanel _skills = null!;
    private ChatBox _chat = null!;
    private FeedbackLayer _feedback = null!;
    private HitSplatLayer _splats = null!;
    private Label _hover = null!;
    private GameTextCatalog? _texts;

    /// <summary>Minimap, compass and orbs in the top-right corner.</summary>
    public MapCluster Map { get; private set; } = null!;

    /// <summary>Slot, Shift held (examine), Ctrl held (drop).</summary>
    public event Action<int, bool, bool>? InventorySlotClicked;

    public override void _Ready()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Theme = UiTheme.Build();

        _feedback = new FeedbackLayer();
        AddChild(_feedback);
        _splats = new HitSplatLayer();
        AddChild(_splats);

        _chat = new ChatBox();
        AddChild(_chat);

        Map = new MapCluster
        {
            AnchorLeft = 1f,
            AnchorRight = 1f,
            OffsetLeft = -MapCluster.Width - ScreenMargin,
            OffsetRight = -ScreenMargin,
            OffsetTop = ScreenMargin,
            OffsetBottom = ScreenMargin + MapCluster.Height,
        };
        AddChild(Map);

        // Classic layout: minimap at the top right, side panel at the bottom right.
        var side = new PanelContainer
        {
            AnchorLeft = 1f,
            AnchorRight = 1f,
            AnchorTop = 1f,
            AnchorBottom = 1f,
            OffsetLeft = -SidePanelWidth - ScreenMargin,
            OffsetRight = -ScreenMargin,
            OffsetTop = -SidePanelHeight - ScreenMargin,
            OffsetBottom = -ScreenMargin,
        };
        side.AddThemeStyleboxOverride("panel", UiStyle.Panel());
        // The world does not get mouse motion while the pointer is over the panel, so clear its action text here.
        side.MouseEntered += () => SetHoverText(null);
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
        _texts = content.Texts;
        Map.Configure(content);
        _inventory.Configure(content.Items, content.Texts);
        _skills.Configure(content.Skills, content.Combat.CombatLevel, content.Texts);
        if (UiSheet.Requested)
        {
            var sheet = new UiSheet();
            AddChild(sheet);
            sheet.Fill(content.Items.Entries, _splats);
            MoveChild(_splats, -1); // On the sheet the splats sit over the panel.
        }
    }

    public void ShowPlayerState(PlayerStateMessage state)
    {
        _inventory.Show(state.Inventory, state.Tools);
        _skills.Show(state.SkillXp);
    }

    public void ShowRegionName(string name) => _feedback.ShowRegionName(name);

    public void AddChatLine(string text, Color? color = null) => _chat.Add(text, color);

    public void ShowXpGain(string skillName, int amount, int? newLevel)
    {
        _feedback.ShowXpDrop(skillName, amount);
        if (newLevel is int level && _texts is not null)
        {
            _feedback.ShowLevelUp(_texts.Format(GameTextKeys.LevelBanner, new Dictionary<string, string>
            {
                ["level"] = level.ToString(),
                ["skill"] = skillName,
            }));
        }
    }

    /// <summary>Action text that follows the mouse, e.g. "Cortar Pinheiro". Null hides it.</summary>
    public void SetHoverText(string? text)
    {
        _hover.Visible = text is not null;
        _hover.Text = text ?? string.Empty;
    }

    /// <summary>Asks before closing with an unsaved game. <paramref name="onConfirm"/> runs if the player closes anyway.</summary>
    public void AskToQuitWithoutSaving(string error, Action onConfirm)
    {
        if (_texts is null)
        {
            onConfirm();
            return;
        }

        var dialog = new ConfirmationDialog
        {
            Title = _texts.Format(GameTextKeys.SaveFailedTitle),
            DialogText = _texts.Format(GameTextKeys.SaveFailedOnExit, new Dictionary<string, string> { ["error"] = error }),
            DialogAutowrap = true,
            MinSize = new Vector2I(460, 160),
        };
        dialog.Confirmed += onConfirm;
        dialog.Canceled += dialog.QueueFree;
        AddChild(dialog);
        dialog.PopupCentered();
    }

    /// <summary>Updates the text in place (e.g. a tree turned into a stump) without showing it if it was hidden.</summary>
    public void RefreshHoverText(string? text)
    {
        if (_hover.Visible)
            SetHoverText(text);
    }

    public override void _Process(double delta)
    {
        if (_hover.Visible)
            _hover.Position = GetViewport().GetMousePosition() + new Vector2(18f, 14f);
    }
}
