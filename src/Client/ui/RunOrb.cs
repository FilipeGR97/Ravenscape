using Godot;
using Ravenscape.Shared.Text;

namespace Ravenscape.Client.UI;

/// <summary>
/// Run orb beside the minimap: the orb fills with run energy, the number shows the percent, and
/// clicking asks the simulation to turn running on or off. Lit (gold) while running.
/// </summary>
public partial class RunOrb : Control
{
    private const float OrbRadius = 17f;
    private const float NumberWidth = 30f;

    private static readonly Color Socket = new(0.08f, 0.08f, 0.10f, 0.95f);
    private static readonly Color Rim = new(0.62f, 0.50f, 0.30f);
    private static readonly Color RunningFill = new(0.95f, 0.76f, 0.22f);
    private static readonly Color RestingFill = new(0.50f, 0.45f, 0.36f);
    private static readonly Color BootColor = new(0.16f, 0.12f, 0.09f);
    private static readonly Color Low = new(0.90f, 0.20f, 0.15f);
    private static readonly Color Mid = new(0.95f, 0.85f, 0.25f);
    private static readonly Color High = new(0.35f, 0.90f, 0.35f);

    private GameTextCatalog? _texts;
    private Font? _font;
    private int _percent = 100;
    private bool _running;

    /// <summary>The state the player wants (the opposite of the current one).</summary>
    public event Action<bool>? RunToggleRequested;

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(NumberWidth + (OrbRadius * 2f) + 4f, (OrbRadius * 2f) + 4f);
        Size = CustomMinimumSize;
        MouseFilter = MouseFilterEnum.Stop;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        _font = ThemeDB.FallbackFont;
    }

    public void Configure(GameTextCatalog texts)
    {
        _texts = texts;
        UpdateTooltip();
    }

    public void ShowEnergy(int percent, bool running)
    {
        _percent = Math.Clamp(percent, 0, 100);
        _running = running;
        UpdateTooltip();
        QueueRedraw();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } button
            && button.Position.X >= NumberWidth)
        {
            RunToggleRequested?.Invoke(!_running);
            AcceptEvent();
        }
    }

    public override void _Draw()
    {
        var center = new Vector2(NumberWidth + OrbRadius + 2f, OrbRadius + 2f);
        DrawCircle(center, OrbRadius, Socket);
        DrawFill(center, OrbRadius - 2f, _percent / 100f, _running ? RunningFill : RestingFill);
        DrawBoot(center);
        DrawArc(center, OrbRadius, 0f, Mathf.Tau, 48, Rim, 2f, antialiased: true);

        if (_font is null)
            return;
        float fraction = _percent / 100f;
        var color = fraction < 0.5f ? Low.Lerp(Mid, fraction * 2f) : Mid.Lerp(High, (fraction - 0.5f) * 2f);
        var at = new Vector2(0f, center.Y + 5f);
        DrawString(_font, at + Vector2.One, _percent.ToString(), HorizontalAlignment.Right, NumberWidth - 2f, 14, Colors.Black);
        DrawString(_font, at, _percent.ToString(), HorizontalAlignment.Right, NumberWidth - 2f, 14, color);
    }

    /// <summary>Fills the orb from the bottom up, like liquid at the given level.</summary>
    private void DrawFill(Vector2 center, float radius, float fraction, Color color)
    {
        if (fraction <= 0f)
            return;
        // Screen y grows downwards: angle π/2 is the bottom of the circle.
        float level = center.Y + radius - (2f * radius * Mathf.Min(fraction, 1f));
        float start = Mathf.Asin(Mathf.Clamp((level - center.Y) / radius, -1f, 1f));
        float end = Mathf.Pi - start;
        const int Segments = 32;
        var points = new Vector2[Segments + 1];
        for (int i = 0; i <= Segments; i++)
        {
            float angle = Mathf.Lerp(start, end, i / (float)Segments);
            points[i] = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }

        if (fraction >= 1f)
            DrawCircle(center, radius, color);
        else
            DrawColoredPolygon(points, color);
    }

    /// <summary>Boot silhouette (cuff, shaft, heel, rounded toe), so it never reads as a letter.</summary>
    private void DrawBoot(Vector2 center)
    {
        Vector2[] outline =
        {
            new(-6f, -10f), new(2f, -10f), new(2f, -8f), new(1f, -7f), new(1f, 0f), new(5f, 1f),
            new(8f, 2.5f), new(9f, 4.5f), new(9f, 7f), new(-6f, 7f), new(-6.5f, 3f), new(-5f, -7f),
        };
        DrawColoredPolygon(outline.Select(p => center + p).ToArray(), BootColor);
        DrawLine(center + new Vector2(-6f, 5f), center + new Vector2(9f, 5f), RestingFill.Darkened(0.4f), 1f);
    }

    private void UpdateTooltip()
    {
        if (_texts is null)
            return;
        TooltipText = _texts.Format(GameTextKeys.RunOrbTooltip, new Dictionary<string, string>
        {
            ["state"] = _texts.Format(_running ? GameTextKeys.RunOn : GameTextKeys.RunOff),
            ["percent"] = _percent.ToString(),
        });
    }
}
