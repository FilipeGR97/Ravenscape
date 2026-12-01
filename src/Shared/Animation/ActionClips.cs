using Ravenscape.Shared.Protocol;

namespace Ravenscape.Shared.Animation;

/// <summary>
/// The Ravenscape action animations (our own gestures; docs/REFERENCIA_ANIMACAO.md, part B). Each
/// loop lasts a whole number of ticks so the strike keeps time with the server's attempts.
/// </summary>
public static class ActionClips
{
    private static readonly LegPose StandingLeg = LegPose.Degrees(0f, 3f, 4f).WithLevelFoot();

    /// <summary>
    /// A level swing at the trunk. The axe goes back over the right shoulder with the chest turned
    /// away, waits a moment, then the chest unwinds and the arms drive it in.
    /// </summary>
    public static ActionClip Chop { get; } = new(
        "chop",
        new[]
        {
            Key(0.30f, spineLean: 6f, spineTwist: 0f, headNod: 6f,
                left: ArmPose.Degrees(38f, -6f, 58f), right: ArmPose.Degrees(42f, 8f, 60f)),
            Key(0.20f, spineLean: 0f, spineTwist: -26f, headNod: 4f,
                left: ArmPose.Degrees(95f, 12f, 62f), right: ArmPose.Degrees(118f, 36f, 72f)),
            Key(0.12f, spineLean: -1f, spineTwist: -30f, headNod: 4f,
                left: ArmPose.Degrees(100f, 14f, 66f), right: ArmPose.Degrees(124f, 40f, 76f)),
            Key(0.28f, spineLean: 12f, spineTwist: 16f, headNod: 8f,
                left: ArmPose.Degrees(52f, -14f, 16f), right: ArmPose.Degrees(56f, -4f, 10f)),
            Key(0.30f, spineLean: 8f, spineTwist: 8f, headNod: 7f,
                left: ArmPose.Degrees(44f, -8f, 30f), right: ArmPose.Degrees(46f, 2f, 30f)),
        },
        BodyMask.UpperBody,
        impactKey: 3,
        HeldItem.Hatchet);

    /// <summary>An overhead blow at the rock: lean back with the pick high, then the whole body comes down on it.</summary>
    public static ActionClip Mine { get; } = new(
        "mine",
        new[]
        {
            Key(0.30f, spineLean: 8f, spineTwist: 0f, headNod: 10f,
                left: ArmPose.Degrees(45f, -4f, 45f), right: ArmPose.Degrees(48f, 4f, 45f)),
            Key(0.25f, spineLean: -8f, spineTwist: -4f, headNod: -6f,
                left: ArmPose.Degrees(150f, 8f, 30f), right: ArmPose.Degrees(165f, 10f, 25f)),
            Key(0.13f, spineLean: -9f, spineTwist: -5f, headNod: -6f,
                left: ArmPose.Degrees(156f, 8f, 28f), right: ArmPose.Degrees(170f, 10f, 22f)),
            Key(0.22f, spineLean: 24f, spineTwist: 2f, headNod: 16f,
                left: ArmPose.Degrees(66f, -6f, 8f), right: ArmPose.Degrees(70f, 2f, 5f)),
            Key(0.30f, spineLean: 16f, spineTwist: 0f, headNod: 12f,
                left: ArmPose.Degrees(55f, -4f, 25f), right: ArmPose.Degrees(58f, 4f, 25f)),
        },
        BodyMask.UpperBody,
        impactKey: 3,
        HeldItem.Pickaxe);

    /// <summary>Kneels on the right knee and strikes the flint down at the tinder, twice a second.</summary>
    public static ActionClip LightFire { get; } = new(
        "light_fire",
        new[]
        {
            Kneel(0.35f, left: ArmPose.Degrees(48f, -10f, 55f), right: ArmPose.Degrees(62f, 6f, 70f)),
            Kneel(0.25f, left: ArmPose.Degrees(46f, -10f, 50f), right: ArmPose.Degrees(50f, -2f, 35f)),
        },
        BodyMask.All,
        impactKey: 1,
        HeldItem.Flint);

    /// <summary>The action an activity plays, or null when the entity is not doing anything.</summary>
    public static ActionClip? For(EntityActivity activity) => activity switch
    {
        EntityActivity.Woodcutting => Chop,
        EntityActivity.Mining => Mine,
        EntityActivity.Firemaking => LightFire,
        _ => null,
    };

    private static PoseKey Key(float seconds, float spineLean, float spineTwist, float headNod, ArmPose left, ArmPose right) =>
        new(BodyPose.Degrees(spineLean, spineTwist, headNod, left, right, StandingLeg, StandingLeg), seconds);

    private static PoseKey Kneel(float seconds, ArmPose left, ArmPose right) =>
        new(BodyPose.Degrees(
            spineLean: 24f, spineTwist: 0f, headNod: 22f, leftArm: left, rightArm: right,
            leftLeg: LegPose.Degrees(85f, 4f, 115f).WithLevelFoot(),
            rightLeg: LegPose.Degrees(0f, 3f, 95f, foot: -70f)), seconds); // Shin and instep lie flat behind.
}
