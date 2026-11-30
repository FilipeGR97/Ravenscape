namespace Ravenscape.Shared.Protocol;

/// <summary>
/// How a person looks, in the classic shape: a style for the hair and the jaw, and five
/// recolourable areas (hair, torso, legs, feet, skin) picked by index from fixed palettes. Indices,
/// not raw colours, so a save stays small and every combination stays inside the art direction.
/// The body itself is always the same seven parts: head and hair, jaw, torso, arms, hands, legs,
/// feet. Until characters are created and saved (Patch 4), the client derives one per entity.
/// </summary>
public sealed record CharacterAppearance(
    HairStyle Hair,
    BeardStyle Beard,
    int HairColor,
    int TorsoColor,
    int LegsColor,
    int FeetColor,
    int SkinColor)
{
    public const int HairColorCount = 6;
    public const int TorsoColorCount = 6;
    public const int LegsColorCount = 5;
    public const int FeetColorCount = 3;
    public const int SkinColorCount = 6;

    /// <summary>The player's look until character creation exists: brown hair, blue tunic.</summary>
    public static CharacterAppearance Default { get; } =
        new(HairStyle.Short, BeardStyle.None, HairColor: 1, TorsoColor: 0, LegsColor: 0, FeetColor: 0, SkinColor: 1);

    /// <summary>A stable, varied look for a seed (an entity id): the same bot always looks the same.</summary>
    public static CharacterAppearance Varied(int seed)
    {
        uint h = Mix((uint)seed);
        int Pick(int count)
        {
            int value = (int)(h % (uint)count);
            h = Mix(h + 0x9E3779B9u);
            return value;
        }

        var hair = (HairStyle)Pick(3);
        var beard = (BeardStyle)Pick(3);
        return new CharacterAppearance(
            hair,
            beard,
            Pick(HairColorCount),
            Pick(TorsoColorCount),
            Pick(LegsColorCount),
            Pick(FeetColorCount),
            Pick(SkinColorCount));
    }

    public bool IsValid =>
        Enum.IsDefined(Hair) && Enum.IsDefined(Beard)
        && InRange(HairColor, HairColorCount) && InRange(TorsoColor, TorsoColorCount)
        && InRange(LegsColor, LegsColorCount) && InRange(FeetColor, FeetColorCount)
        && InRange(SkinColor, SkinColorCount);

    private static bool InRange(int index, int count) => index >= 0 && index < count;

    private static uint Mix(uint h)
    {
        h ^= h >> 16;
        h *= 0x7FEB352Du;
        h ^= h >> 15;
        h *= 0x846CA68Bu;
        return h ^ (h >> 16);
    }
}
