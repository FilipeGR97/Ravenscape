using Ravenscape.Shared.Animation;

namespace Ravenscape.Shared.Tests.Animation;

public sealed class CharacterAnimatorTests
{
    private const float Frame = 1f / 60f;
    private static readonly float Walk = MovementAnimationSelector.WalkSpeed;

    [Fact]
    public void ANewCharacter_StandsIdle_OnTheGround_NotInARestPose()
    {
        var animator = new CharacterAnimator();

        Assert.Equal(MovementAnimation.Idle, animator.Movement);
        Assert.True(animator.Pose.LeftArm.Elbow > 0f);
        Assert.Equal(HeldItem.None, animator.HeldItem);
        Assert.InRange(animator.HipsOffset, -0.02f, 0.02f);
    }

    [Fact]
    public void Walking_SwitchesToTheWalk_AndRunningToTheRun()
    {
        var animator = new CharacterAnimator();
        Run(animator, 0.2f, speed: Walk, heading: 0f);
        Assert.Equal(MovementAnimation.Walk, animator.Movement);

        Run(animator, 0.2f, speed: Walk * 2f, heading: 0f);
        Assert.Equal(MovementAnimation.Run, animator.Movement);
    }

    [Fact]
    public void ChangingAnimation_BlendsInsteadOfPopping()
    {
        var animator = new CharacterAnimator();
        Run(animator, 0.5f, speed: 0f, heading: null);
        var before = animator.Pose;
        animator.Update(Frame, Walk * 2f, 0f, 0f, 0f);

        Assert.True(MathF.Abs(animator.Pose.LeftArm.Elbow - before.LeftArm.Elbow) < 0.1f, "The run's bent arms fade in.");
    }

    [Fact]
    public void AnAction_FadesIn_AndHoldsItsTool()
    {
        var animator = new CharacterAnimator();
        animator.SetAction(ActionClips.Chop);
        animator.Update(Frame, 0f, null, 0f, 0f);
        Assert.Equal(HeldItem.None, animator.HeldItem);

        Run(animator, CharacterAnimator.ActionFadeInSeconds, 0f, null);
        Assert.Equal(HeldItem.Hatchet, animator.HeldItem);
    }

    [Fact]
    public void AnAction_StrikesOncePerLoop()
    {
        var animator = new CharacterAnimator();
        animator.SetAction(ActionClips.Mine);
        int impacts = Run(animator, ActionClips.Mine.Duration * 3f, 0f, null);

        Assert.Equal(3, impacts);
    }

    [Fact]
    public void AskingForTheSameAction_DoesNotRestartIt()
    {
        var animator = new CharacterAnimator();
        animator.SetAction(ActionClips.Chop);
        int impacts = 0;
        for (float t = 0f; t < ActionClips.Chop.Duration * 2f; t += Frame)
        {
            animator.SetAction(ActionClips.Chop); // The server repeats the activity every tick.
            impacts += animator.Update(Frame, 0f, null, 0f, 0f);
        }

        Assert.Equal(2, impacts);
    }

    [Fact]
    public void Moving_InterruptsTheAction_AndPutsTheToolAway()
    {
        var animator = new CharacterAnimator();
        animator.SetAction(ActionClips.Chop);
        Run(animator, 0.5f, 0f, null);

        int impacts = Run(animator, ActionClips.Chop.Duration * 2f, Walk, 0f);

        Assert.Equal(HeldItem.None, animator.HeldItem);
        Assert.Equal(0, impacts);
    }

    [Fact]
    public void StoppingTheAction_FadesBackToStanding()
    {
        var animator = new CharacterAnimator();
        animator.SetAction(ActionClips.LightFire);
        Run(animator, 1f, 0f, null);
        Assert.True(animator.HipsOffset < -0.3f, "Kneeling.");

        animator.SetAction(null);
        Run(animator, CharacterAnimator.ActionFadeOutSeconds + 0.1f, 0f, null);

        Assert.InRange(animator.HipsOffset, -0.03f, 0.03f);
        Assert.Equal(HeldItem.None, animator.HeldItem);
    }

    [Fact]
    public void AShortGapBetweenSteps_DoesNotDropToStanding()
    {
        var animator = new CharacterAnimator();
        Run(animator, 0.5f, Walk, 0f);
        Run(animator, CharacterAnimator.StopGraceSeconds / 2f, 0f, null);
        Assert.Equal(MovementAnimation.Walk, animator.Movement);

        Run(animator, CharacterAnimator.StopGraceSeconds, 0f, null);
        Assert.Equal(MovementAnimation.Idle, animator.Movement);
    }

    private static int Run(CharacterAnimator animator, float seconds, float speed, float? heading)
    {
        int impacts = 0;
        for (float t = 0f; t < seconds; t += Frame)
            impacts += animator.Update(Frame, speed, heading, 0f, 0f);
        return impacts;
    }
}
