namespace Ravenscape.Shared.World;

/// <summary>Building looks the client knows how to draw. All medieval (owner's decision).</summary>
public static class BuildingStyles
{
    /// <summary>Stone base, timber-framed plaster walls, terracotta roof.</summary>
    public const string TimberHouse = "timber_house";

    /// <summary>Stone walls, dark slate roof.</summary>
    public const string StoneHouse = "stone_house";

    /// <summary>Low cottage with a thick straw roof.</summary>
    public const string ThatchedCottage = "thatched_cottage";

    public static IReadOnlyList<string> All { get; } = new[] { TimberHouse, StoneHouse, ThatchedCottage };
}
