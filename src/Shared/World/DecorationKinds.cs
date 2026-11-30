namespace Ravenscape.Shared.World;

/// <summary>
/// Things placed on wall tiles that change how the tile looks but never how it behaves: the
/// collision always comes from the map rows, so a lamp post blocks exactly like the wall it stands on.
/// </summary>
public static class DecorationKinds
{
    /// <summary>A free-standing post with a lantern; replaces the look of a loose wall tile.</summary>
    public const string LampPost = "lamp_post";

    /// <summary>A torch in an iron bracket, hung on one face of a wall.</summary>
    public const string WallTorch = "wall_torch";

    public static IReadOnlyList<string> All { get; } = new[] { LampPost, WallTorch };

    /// <summary>Kinds that hang on one side of the wall, so they need a <c>facing</c>.</summary>
    public static bool NeedsFacing(string kind) => kind == WallTorch;
}
