using Godot;

namespace Ravenscape.Client.UI;

/// <summary>
/// Shows hit splats at screen points and recycles them (art bible: pool effects and hit splats),
/// so a long fight never allocates. Each splat pops in, holds and fades in about a second.
/// Combat (Patch 4) will call <see cref="Show"/> at the target's head.
/// </summary>
public partial class HitSplatLayer : Control
{
    private const float HoldSeconds = 0.9f;
    private const float FadeSeconds = 0.3f;

    private readonly Stack<HitSplat> _free = new();

    public HitSplatLayer()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
    }

    public void Show(HitSplatKind kind, int amount, Vector2 screenPoint)
    {
        var splat = _free.Count > 0 ? _free.Pop() : NewSplat();
        splat.Show(kind, amount);
        splat.Position = screenPoint - (splat.Size / 2f);
        splat.Scale = new Vector2(0.6f, 0.6f);
        splat.Modulate = Colors.White;
        splat.Visible = true;

        var tween = splat.CreateTween();
        tween.TweenProperty(splat, "scale", Vector2.One, 0.12f).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
        tween.TweenInterval(HoldSeconds);
        tween.TweenProperty(splat, "modulate:a", 0f, FadeSeconds);
        tween.TweenCallback(Callable.From(() => Release(splat)));
    }

    /// <summary>Puts a splat on screen and leaves it there (look-dev sheet and captures).</summary>
    public void Pin(HitSplatKind kind, int amount, Vector2 screenPoint)
    {
        var splat = NewSplat();
        splat.Show(kind, amount);
        splat.Position = screenPoint - (splat.Size / 2f);
    }

    private HitSplat NewSplat()
    {
        var splat = new HitSplat();
        AddChild(splat);
        return splat;
    }

    private void Release(HitSplat splat)
    {
        splat.Visible = false;
        _free.Push(splat);
    }
}
