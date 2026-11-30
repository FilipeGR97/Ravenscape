using System.Globalization;
using Godot;
using Ravenscape.Client.CameraControl;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Diagnostics;

/// <summary>
/// Dev photo mode for look-dev and the Patch 2.5 hero captures:
/// <c>-- --photo=X,Z,YAW,PITCH,DISTANCE</c> parks the camera on tile (X, Z) instead of following the
/// player; add <c>--photo-hide-ui</c> for a clean shot. Client view only: the game runs as usual.
/// </summary>
public static class PhotoMode
{
    private const string PhotoArgument = "--photo=";
    private const string HideUiArgument = "--photo-hide-ui";

    /// <summary>Applies the photo arguments, if any. Returns the photographed tile, or null when not in photo mode.</summary>
    public static TilePosition? Apply(OrbitCamera camera, IEnumerable<CanvasLayer> interfaceLayers)
    {
        ArgumentNullException.ThrowIfNull(camera);
        string[] arguments = OS.GetCmdlineUserArgs();
        string? photo = arguments.FirstOrDefault(a => a.StartsWith(PhotoArgument, StringComparison.Ordinal));
        if (photo is null)
            return null;

        var values = photo[PhotoArgument.Length..].Split(',');
        var numbers = new float[values.Length];
        bool valid = values.Length == 5 && values.Select((text, i) =>
            float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out numbers[i])).All(ok => ok);
        if (!valid)
        {
            GD.PushWarning($"Ignoring invalid {photo}; expected --photo=X,Z,YAW,PITCH,DISTANCE.");
            return null;
        }

        camera.Park(new Vector3(numbers[0] + 0.5f, 0f, numbers[1] + 0.5f), numbers[2], numbers[3], numbers[4]);
        if (arguments.Contains(HideUiArgument))
        {
            foreach (var layer in interfaceLayers)
                layer.Visible = false;
        }

        return new TilePosition((int)numbers[0], (int)numbers[1]);
    }
}
