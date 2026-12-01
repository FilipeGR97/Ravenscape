using Ravenscape.Shared.Animation;

namespace Ravenscape.Shared.Tests.Animation;

public sealed class MovementAnimationSelectorTests
{
    private static readonly float Walk = MovementAnimationSelector.WalkSpeed;
    private static readonly float Run = MovementAnimationSelector.WalkSpeed * 2f;

    [Fact]
    public void Standing_StillIsIdle()
    {
        Assert.Equal(MovementAnimation.Idle, MovementAnimationSelector.Select(0f, null, 0f, 0f, running: false));
    }

    [Theory]
    [InlineData(2f, MovementAnimation.TurnLeft)]
    [InlineData(-2f, MovementAnimation.TurnRight)]
    [InlineData(0.1f, MovementAnimation.Idle)]
    public void Standing_WhileTurning_PlaysTheTurn(float yawRate, MovementAnimation expected)
    {
        Assert.Equal(expected, MovementAnimationSelector.Select(0f, null, 0f, yawRate, running: false));
    }

    [Theory]
    [InlineData(0f, MovementAnimation.Walk)]
    [InlineData(40f, MovementAnimation.Walk)]
    [InlineData(90f, MovementAnimation.WalkLeft)]
    [InlineData(-90f, MovementAnimation.WalkRight)]
    [InlineData(180f, MovementAnimation.WalkBack)]
    [InlineData(-150f, MovementAnimation.WalkBack)]
    public void Walking_PicksTheDirectionRelativeToTheBody(float stepDegrees, MovementAnimation expected)
    {
        float bodyYaw = 1f; // Any facing: only the difference matters.
        float heading = bodyYaw + Angles.FromDegrees(stepDegrees);
        Assert.Equal(expected, MovementAnimationSelector.Select(bodyYaw, heading, Walk, 0f, running: false));
    }

    [Theory]
    [InlineData(0f, MovementAnimation.Run)]
    [InlineData(90f, MovementAnimation.RunLeft)]
    [InlineData(-90f, MovementAnimation.RunRight)]
    [InlineData(180f, MovementAnimation.RunBack)]
    public void Running_UsesTheRunVariant(float stepDegrees, MovementAnimation expected)
    {
        Assert.Equal(expected, MovementAnimationSelector.Select(0f, Angles.FromDegrees(stepDegrees), Run, 0f, running: true));
    }

    [Fact]
    public void AWalkerCatchingUp_DoesNotBreakIntoARun()
    {
        // After a stutter the walker briefly moves at a runner's speed; only the server's run counts.
        Assert.Equal(MovementAnimation.Walk, MovementAnimationSelector.Select(0f, 0f, Walk * 2f, 0f, running: false));
    }

    [Theory]
    [InlineData(false, MovementAnimation.Walk)]
    [InlineData(true, MovementAnimation.Run)]
    public void WhileTheBodyIsStillTurning_TheGaitStaysForward(bool running, MovementAnimation expected)
    {
        // Rounding a 90° corner: the step already points left, the body is still turning to it.
        float turning = MovementAnimationSelector.TurnInPlaceRate * 4f;
        Assert.Equal(expected, MovementAnimationSelector.Select(0f, MathF.PI / 2f, Walk, turning, running));
    }

    [Fact]
    public void FacingLeft_IsPositiveYaw_SoAStepToPlusXIsToTheLeftOfABodyFacingPlusZ()
    {
        // A body facing +Z has its left on +X (art bible: the figure is modelled facing +Z).
        float stepTowardsPlusX = new PlanarPoint(0f, 0f).YawTowards(new PlanarPoint(1f, 0f));
        Assert.Equal(MovementAnimation.WalkLeft, MovementAnimationSelector.Select(0f, stepTowardsPlusX, Walk, 0f, running: false));
    }
}
