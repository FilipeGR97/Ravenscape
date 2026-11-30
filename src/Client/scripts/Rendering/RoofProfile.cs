using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// The outer surface of a roof as a height field, so mouse picking can hit a roof like the walls:
/// clicking a roof picks the tile under it (walking into the house), as in the classic games.
/// </summary>
/// <param name="Center">Middle of the roof in building-local x, z.</param>
/// <param name="HalfRidge">Half the ridge length; past it a hipped roof slopes down at the ends too.</param>
public sealed record RoofProfile(Vector2 Center, bool RidgeAlongX, float RidgeY, float TanPitch, float HalfRidge)
{
    public float HeightAt(Vector2 local)
    {
        var offset = local - Center;
        float along = Mathf.Abs(RidgeAlongX ? offset.X : offset.Y);
        float across = Mathf.Abs(RidgeAlongX ? offset.Y : offset.X);
        float fromRidge = Mathf.Max(across, along - HalfRidge);
        return Mathf.Max(RidgeY - (fromRidge * TanPitch), 0f);
    }
}
