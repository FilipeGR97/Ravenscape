using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Keeps the number of real point lights inside the art bible's budget (4–6 visible, no shadows):
/// a few times a second, only the fires nearest to the camera get a light. The rest keep their
/// flame and halo, so they still read as lit ("fake" lights, art bible section 9).
/// </summary>
public partial class LightBudget : Node
{
    private const float CheckSeconds = 0.25f;

    private float _untilCheck;

    /// <summary>How many fires may cast real light at once (set by the graphics preset).</summary>
    public int MaxLights { get; set; } = 4;

    /// <summary>Fires farther than this from the camera never get a real light.</summary>
    public float MaxDistance { get; set; } = 45f;

    public override void _Process(double delta)
    {
        _untilCheck -= (float)delta;
        if (_untilCheck > 0f)
            return;
        _untilCheck = CheckSeconds;

        var camera = GetViewport().GetCamera3D();
        if (camera is null)
            return;

        var eye = camera.GlobalPosition;
        var fires = GetTree().GetNodesInGroup(FireLight.Group)
            .OfType<FireLight>()
            .Select(fire => (Fire: fire, Distance: fire.GlobalPosition.DistanceTo(eye)))
            .OrderBy(entry => entry.Distance)
            .ToList();
        for (int i = 0; i < fires.Count; i++)
            fires[i].Fire.SetLit(i < MaxLights && fires[i].Distance <= MaxDistance);
    }
}
