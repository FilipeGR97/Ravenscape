namespace Ravenscape.Shared.Animation;

/// <summary>
/// Parts of the body an action takes over from the movement layer (docs/REFERENCIA_ANIMACAO.md,
/// A1): swinging an axe owns the arms and chest while the legs keep doing their own thing.
/// </summary>
[Flags]
public enum BodyMask
{
    None = 0,
    Hips = 1,
    Spine = 2,
    Head = 4,
    LeftArm = 8,
    RightArm = 16,
    Legs = 32,
    Arms = LeftArm | RightArm,
    UpperBody = Spine | Head | Arms,
    All = Hips | UpperBody | Legs,
}
