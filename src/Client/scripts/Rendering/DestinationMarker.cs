using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>Flat ring on the clicked tile, so the player sees where the click landed.</summary>
public partial class DestinationMarker : MeshInstance3D
{
    private const float PulseSpeed = 6f;
    private const float PulseAmount = 0.12f;
    private static readonly Color MarkerColor = new(1f, 0.85f, 0.25f);

    private float _time;

    public TilePosition? Tile { get; private set; }

    public override void _Ready()
    {
        Mesh = new TorusMesh { InnerRadius = 0.28f, OuterRadius = 0.4f, Rings = 24, RingSegments = 8 };
        MaterialOverride = new StandardMaterial3D
        {
            AlbedoColor = MarkerColor,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
        };
        CastShadow = ShadowCastingSetting.Off;
        Visible = false;
    }

    public override void _Process(double delta)
    {
        if (!Visible)
            return;
        _time += (float)delta;
        float scale = 1f + (Mathf.Sin(_time * PulseSpeed) * PulseAmount);
        Scale = new Vector3(scale, 1f, scale);
    }

    public void ShowAt(TilePosition tile)
    {
        Tile = tile;
        Position = TileSpace.Center(tile) + new Vector3(0f, 0.03f, 0f);
        _time = 0f;
        Visible = true;
    }

    public void HideMarker()
    {
        Tile = null;
        Visible = false;
    }
}
