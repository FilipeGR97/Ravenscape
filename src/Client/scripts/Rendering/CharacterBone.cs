namespace Ravenscape.Client.Rendering;

/// <summary>
/// The bones of the character skeleton, in creation order (a parent always comes before its
/// children). Each body part is rigidly bound to one bone, the classic way.
/// </summary>
public enum CharacterBone
{
    Hips = 0,
    Spine = 1,
    Head = 2,
    UpperArmLeft = 3,
    ForearmLeft = 4,
    UpperArmRight = 5,
    ForearmRight = 6,
    ThighLeft = 7,
    ShinLeft = 8,
    FootLeft = 9,
    ThighRight = 10,
    ShinRight = 11,
    FootRight = 12,
}
