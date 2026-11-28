using Godot;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.UI;

/// <summary>
/// Round minimap centred on the player that turns with the camera, so "up" is always where the
/// view looks. Shows people as dots and the walk destination as a flag. Left click walks to the
/// clicked spot; the mouse wheel zooms it. Display and requests only: the simulation decides.
/// </summary>
public partial class Minimap : Control
{
    public const float Diameter = 172f;

    private const float MinRadiusTiles = 12f;
    private const float MaxRadiusTiles = 40f;
    private const float ZoomStepTiles = 4f;
    private const float FrameWidth = 7f;
    private const float DotRadius = 2.6f;

    private static readonly Color FrameColor = new(0.23f, 0.19f, 0.15f);
    private static readonly Color FrameTrim = new(0.62f, 0.50f, 0.30f);
    private static readonly Color OtherPlayerDot = new(1f, 1f, 1f);
    private static readonly Color DotOutline = new(0f, 0f, 0f, 0.8f);
    private static readonly Color FlagColor = new(0.85f, 0.12f, 0.10f);
    private static readonly Color FlagPole = new(0.95f, 0.92f, 0.85f);

    // The map is drawn by a shader: the whole picture uploads once and the GPU turns it.
    private const string ShaderCode = """
        shader_type canvas_item;
        uniform sampler2D map_tex : filter_linear;
        uniform vec2 center_uv;
        uniform vec2 forward = vec2(0.0, -1.0);
        uniform vec2 right_dir = vec2(1.0, 0.0);
        uniform vec2 span_uv = vec2(0.1, 0.1);
        uniform vec4 outside_color : source_color = vec4(0.05, 0.06, 0.08, 1.0);
        void fragment() {
            vec2 p = UV * 2.0 - 1.0;
            float r = length(p);
            if (r > 1.0) { discard; }
            vec2 world = right_dir * p.x - forward * p.y;
            vec2 uv = center_uv + world * span_uv;
            bool outside = uv.x < 0.0 || uv.y < 0.0 || uv.x > 1.0 || uv.y > 1.0;
            vec4 c = outside ? outside_color : texture(map_tex, uv);
            COLOR = vec4(c.rgb, smoothstep(1.0, 0.98, r));
        }
        """;

    private readonly List<Vector2> _otherDots = new();
    private ColorRect _mapRect = null!;
    private Control _overlay = null!;
    private ShaderMaterial _material = null!;
    private Vector2 _mapSize = Vector2.One;
    private float _radiusTiles = 24f;
    private Vector2 _player;
    private Vector2 _forward = new(0f, -1f);
    private Vector2? _flag;

    /// <summary>The player clicked this tile on the minimap: a walk request.</summary>
    public event Action<TilePosition>? WalkRequested;

    private Vector2 Right => new(-_forward.Y, _forward.X);

    private float Radius => Diameter / 2f;

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(Diameter, Diameter);
        Size = CustomMinimumSize;
        MouseFilter = MouseFilterEnum.Stop;

        _material = new ShaderMaterial { Shader = new Shader { Code = ShaderCode } };
        _mapRect = new ColorRect { Material = _material, MouseFilter = MouseFilterEnum.Ignore, Size = Size };
        AddChild(_mapRect);

        _overlay = new Control { MouseFilter = MouseFilterEnum.Ignore, Size = Size };
        _overlay.Draw += DrawOverlay;
        AddChild(_overlay);
    }

    public void Configure(GameContent content)
    {
        ArgumentNullException.ThrowIfNull(content);
        _mapSize = new Vector2(content.Map.Collision.Width, content.Map.Collision.Height);
        _material.SetShaderParameter("map_tex", MinimapImage.Build(content));
    }

    /// <summary>Called every frame. Positions are in world units (one tile = one metre, x and z).</summary>
    public void UpdateView(Vector2 player, Vector2 forward, IEnumerable<Vector2> others, Vector2? flag)
    {
        _player = player;
        _forward = forward.LengthSquared() > 0.0001f ? forward.Normalized() : new Vector2(0f, -1f);
        _flag = flag;
        _otherDots.Clear();
        _otherDots.AddRange(others);

        _material.SetShaderParameter("center_uv", _player / _mapSize);
        _material.SetShaderParameter("forward", _forward);
        _material.SetShaderParameter("right_dir", Right);
        _material.SetShaderParameter("span_uv", new Vector2(_radiusTiles, _radiusTiles) / _mapSize);
        _overlay.QueueRedraw();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true } button)
            return;

        var offset = (button.Position - new Vector2(Radius, Radius)) / Radius;
        if (offset.Length() > 1f)
            return; // The square corners outside the circle are not part of the map.

        switch (button.ButtonIndex)
        {
            case MouseButton.Left:
                var world = _player + (ToWorld(offset) * _radiusTiles);
                WalkRequested?.Invoke(new TilePosition(Mathf.FloorToInt(world.X), Mathf.FloorToInt(world.Y)));
                break;
            case MouseButton.WheelUp:
                _radiusTiles = Mathf.Max(MinRadiusTiles, _radiusTiles - ZoomStepTiles);
                break;
            case MouseButton.WheelDown:
                _radiusTiles = Mathf.Min(MaxRadiusTiles, _radiusTiles + ZoomStepTiles);
                break;
            default:
                return;
        }

        AcceptEvent();
    }

    /// <summary>Minimap offset (-1..1, y down) to a world direction scaled by the visible radius.</summary>
    private Vector2 ToWorld(Vector2 offset) => (Right * offset.X) - (_forward * offset.Y);

    /// <summary>World position to a point inside the control, or null when outside the circle.</summary>
    private Vector2? ToScreen(Vector2 world, float margin = 0.94f)
    {
        var delta = (world - _player) / _radiusTiles;
        var offset = new Vector2(delta.Dot(Right), -delta.Dot(_forward));
        if (offset.Length() > margin)
            return null;
        return new Vector2(Radius, Radius) + (offset * Radius);
    }

    private void DrawOverlay()
    {
        foreach (var other in _otherDots)
        {
            if (ToScreen(other) is { } dot)
                DrawDot(dot, OtherPlayerDot);
        }

        if (_flag is { } flag && ToScreen(flag) is { } flagPoint)
            DrawFlag(flagPoint);

        // The player is always the centre, drawn last so nothing hides it.
        var center = new Vector2(Radius, Radius);
        _overlay.DrawRect(new Rect2(center - new Vector2(2.5f, 2.5f), new Vector2(5f, 5f)), OtherPlayerDot);
        _overlay.DrawRect(new Rect2(center - new Vector2(2.5f, 2.5f), new Vector2(5f, 5f)), DotOutline, filled: false, width: 1f);

        _overlay.DrawArc(center, Radius - (FrameWidth / 2f), 0f, Mathf.Tau, 96, FrameColor, FrameWidth, antialiased: true);
        _overlay.DrawArc(center, Radius - FrameWidth, 0f, Mathf.Tau, 96, FrameTrim, 1.5f, antialiased: true);
    }

    private void DrawDot(Vector2 point, Color color)
    {
        _overlay.DrawCircle(point, DotRadius + 1f, DotOutline);
        _overlay.DrawCircle(point, DotRadius, color);
    }

    private void DrawFlag(Vector2 foot)
    {
        var top = foot - new Vector2(0f, 12f);
        _overlay.DrawLine(foot, top, FlagPole, 1.5f);
        _overlay.DrawColoredPolygon(new[] { top, top + new Vector2(8f, 3f), top + new Vector2(0f, 6f) }, FlagColor);
    }
}
