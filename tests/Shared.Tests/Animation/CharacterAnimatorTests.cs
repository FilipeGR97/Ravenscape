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

        Run(animator, 0.2f, speed: Walk * 2f, heading: 0f, running: true);
        Assert.Equal(MovementAnimation.Run, animator.Movement);
    }

    [Fact]
    public void ChangingAnimation_BlendsInsteadOfPopping()
    {
        var animator = new CharacterAnimator();
        Run(animator, 0.5f, speed: 0f, heading: null);
        var before = animator.Pose;
        animator.Update(Frame, Walk * 2f, 0f, 0f, 0f, running: true);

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

    [Fact]
    public void TurningToFaceTheTree_DoesNotFreezeTheSwing()
    {
        // The movement layer blends on its own: changing it must not hold the chopping arms still.
        var animator = new CharacterAnimator();
        animator.SetAction(ActionClips.Chop);
        Run(animator, 1f, 0f, null);
        var before = animator.Pose.RightArm.Forward;
        animator.Update(Frame, 0f, null, 0f, yawRate: 3f); // Starts turning: Idle to TurnLeft.
        animator.Update(Frame * 6f, 0f, null, 0f, yawRate: 3f);

        float expected = ActionClips.Chop.Sample(1f + (Frame * 7f)).RightArm.Forward;
        Assert.Equal(MovementAnimation.TurnLeft, animator.Movement);
        Assert.Equal(expected, animator.Pose.RightArm.Forward, 0.02f);
        Assert.NotEqual(before, animator.Pose.RightArm.Forward);
    }

    [Fact]
    public void SwitchingFromOneActionToAnother_BlendsWithoutAJump()
    {
        // A pop would show right at the switch: the first frames must move like any other frame.
        var animator = new CharacterAnimator();
        animator.SetAction(ActionClips.Chop);
        Run(animator, 1f, 0f, null);
        var previous = animator.Pose;
        animator.SetAction(ActionClips.Mine);
        for (int i = 0; i < 4; i++)
        {
            animator.Update(Frame, 0f, null, 0f, 0f);
            Assert.True(MathF.Abs(animator.Pose.RightArm.Forward - previous.RightArm.Forward) < 0.1f, $"Jump at frame {i}.");
            Assert.True(MathF.Abs(animator.Pose.SpineTwist - previous.SpineTwist) < 0.1f, $"Chest jump at frame {i}.");
            previous = animator.Pose;
        }
    }

    [Fact]
    public void TheSameActionComingBackAfterAGap_CarriesOn_WithoutRestartingTheSwing()
    {
        var animator = new CharacterAnimator();
        animator.SetAction(ActionClips.Chop);
        int impacts = Run(animator, 0.5f, 0f, null);   // Mid-swing, before the first strike.
        animator.SetAction(null);                      // One tick of "idle" from the server...
        impacts += Run(animator, 0.05f, 0f, null);
        animator.SetAction(ActionClips.Chop);          // ...then chopping again.
        impacts += Run(animator, 0.2f, 0f, null);

        Assert.Equal(1, impacts); // The strike at 0.62 s still lands on time.
    }

    private static int Run(CharacterAnimator animator, float seconds, float speed, float? heading, bool running = false)
    {
        int impacts = 0;
        for (float t = 0f; t < seconds; t += Frame)
            impacts += animator.Update(Frame, speed, heading, 0f, 0f, running);
        return impacts;
    }
}
