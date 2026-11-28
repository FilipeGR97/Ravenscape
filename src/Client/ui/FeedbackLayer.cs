using Godot;

namespace Ravenscape.Client.UI;

/// <summary>
/// Short-lived feedback: XP drops that float up ("+20 Lenharia") and a level-up banner.
/// Never blocks clicks. Uses only colour and motion (Rule of Glow: no glowing items).
/// </summary>
public partial class FeedbackLayer : Control
{
    private const float DropRise = 70f;
    private const float DropSeconds = 1.6f;
    private const float BannerSeconds = 3f;
    private static readonly Color XpColor = new(0.75f, 0.95f, 0.75f);

    private int _activeDrops;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
    }

    public void ShowXpDrop(string skillName, int amount)
    {
        var label = MakeLabel($"+{amount} {skillName}", 20, XpColor);
        float stagger = (_activeDrops % 3) * 26f;
        label.Position = new Vector2((Size.X / 2f) - 60f, (Size.Y * 0.32f) + stagger);
        AddChild(label);
        _activeDrops++;

        var tween = CreateTween().SetParallel();
        tween.TweenProperty(label, "position:y", label.Position.Y - DropRise, DropSeconds);
        tween.TweenProperty(label, "modulate:a", 0f, DropSeconds).SetDelay(DropSeconds * 0.4f);
        tween.Chain().TweenCallback(Callable.From(() =>
        {
            _activeDrops--;
            label.QueueFree();
        }));
    }

    /// <param name="text">Already formatted from data/ (e.g. "Nível 5 em Lenharia!").</param>
    public void ShowLevelUp(string text)
    {
        var label = MakeLabel(text, 34, UiStyle.Highlight);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.Size = new Vector2(Size.X, 50f);
        label.Position = new Vector2(0f, Size.Y * 0.2f);
        label.Scale = new Vector2(0.8f, 0.8f);
        label.PivotOffset = new Vector2(Size.X / 2f, 25f);
        AddChild(label);

        var tween = CreateTween();
        tween.TweenProperty(label, "scale", Vector2.One, 0.25f).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
        tween.TweenInterval(BannerSeconds);
        tween.TweenProperty(label, "modulate:a", 0f, 0.6f);
        tween.TweenCallback(Callable.From(label.QueueFree));
    }

    /// <summary>Region name shown briefly when the player walks into a new region.</summary>
    public void ShowRegionName(string name)
    {
        var label = MakeLabel(name, 26, UiStyle.Parchment);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.Size = new Vector2(Size.X, 40f);
        label.Position = new Vector2(0f, Size.Y * 0.08f);
        label.Modulate = new Color(1f, 1f, 1f, 0f);
        AddChild(label);

        var tween = CreateTween();
        tween.TweenProperty(label, "modulate:a", 1f, 0.6f);
        tween.TweenInterval(2.2f);
        tween.TweenProperty(label, "modulate:a", 0f, 1f);
        tween.TweenCallback(Callable.From(label.QueueFree));
    }

    private static Label MakeLabel(string text, int size, Color color)
    {
        var label = new Label { Text = text, MouseFilter = MouseFilterEnum.Ignore };
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_color", color);
        label.AddThemeColorOverride("font_outline_color", Colors.Black);
        label.AddThemeConstantOverride("outline_size", 8);
        return label;
    }
}
