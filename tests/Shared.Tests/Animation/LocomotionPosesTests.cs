using Ravenscape.Shared.Animation;

namespace Ravenscape.Shared.Tests.Animation;

public sealed class LocomotionPosesTests
{
    private const float FootTolerance = 0.001f;

    public static TheoryData<MovementAnimation> AllMovements()
    {
        var data = new TheoryData<MovementAnimation>();
        foreach (var animation in Enum.GetValues<MovementAnimation>())
            data.Add(animation);
        return data;
    }

    [Theory]
    [MemberData(nameof(AllMovements))]
    public void KneesAndElbows_NeverBendTheWrongWay(MovementAnimation animation)
    {
        foreach (var pose in Cycle(animation))
        {
            Assert.True(pose.LeftLeg.Knee >= 0f && pose.RightLeg.Knee >= 0f, $"{animation}: knee bent backwards");
            Assert.True(pose.LeftArm.Elbow >= 0f && pose.RightArm.Elbow >= 0f, $"{animation}: elbow bent backwards");
        }
    }

    [Theory]
    [MemberData(nameof(AllMovements))]
    public void TheLowestSole_TouchesTheGround_UnlessLeaping(MovementAnimation animation)
    {
        foreach (var pose in Cycle(animation))
        {
            float hips = Grounding.HipsOffset(pose);
            float lowest = MathF.Min(Grounding.SoleHeight(pose.LeftLeg, hips), Grounding.SoleHeight(pose.RightLeg, hips));
            Assert.InRange(lowest, pose.HipsLift - FootTolerance, pose.HipsLift + FootTolerance);
            if (animation != MovementAnimation.Run)
                Assert.InRange(pose.HipsLift, -0.005f, 0.005f); // Only the run leaves the ground (standing breathes a little).
        }
    }

    [Theory]
    [InlineData(MovementAnimation.Walk, 0f)]
    [InlineData(MovementAnimation.Walk, 30f)]
    [InlineData(MovementAnimation.Walk, -44f)]
    [InlineData(MovementAnimation.Walk, 180f)]
    [InlineData(MovementAnimation.Run, 0f)]
    [InlineData(MovementAnimation.Run, 40f)]
    [InlineData(MovementAnimation.WalkBack, 180f)]
    [InlineData(MovementAnimation.WalkBack, 150f)]
    [InlineData(MovementAnimation.RunBack, 180f)]
    [InlineData(MovementAnimation.WalkLeft, 90f)]
    [InlineData(MovementAnimation.WalkRight, -100f)]
    [InlineData(MovementAnimation.RunLeft, 90f)]
    public void APlantedFoot_StaysStillOnTheGround_AsTheBodyPassesOverIt(MovementAnimation animation, float degrees)
    {
        // Steps through the left foot's flat-footed stance (after the heel lands, before the heel
        // lifts) and follows it in the world: the body travels, the foot must not move, and its
        // sole must be on the ground.
        float direction = Angles.FromDegrees(degrees);
        float stride = LocomotionPoses.StrideOf(animation);
        float stance = StanceOf(animation);
        var start = AnkleInWorld(animation, stride, direction, 0.25f * stance);
        for (float cycle = 0.25f * stance; cycle <= 0.65f * stance; cycle += 0.01f)
        {
            var now = AnkleInWorld(animation, stride, direction, cycle);
            Assert.True(MathF.Abs(now.X - start.X) < 0.006f && MathF.Abs(now.Z - start.Z) < 0.006f,
                $"{animation} at {degrees}°: the planted foot slid at cycle {cycle:0.00} ({now.X - start.X:0.000}, {now.Z - start.Z:0.000})");

            var pose = LocomotionPoses.Sample(animation, cycle * MathF.Tau, 0f, direction);
            Assert.InRange(Grounding.SoleHeight(pose.LeftLeg, Grounding.HipsOffset(pose)), -FootTolerance, FootTolerance);
        }
    }

    [Theory]
    [InlineData(MovementAnimation.Walk, -180f, 180f)]
    [InlineData(MovementAnimation.Run, -180f, 180f)]
    [InlineData(MovementAnimation.WalkLeft, 50f, 130f)]
    [InlineData(MovementAnimation.WalkRight, -130f, -50f)]
    [InlineData(MovementAnimation.RunLeft, 50f, 130f)]
    [InlineData(MovementAnimation.RunRight, -130f, -50f)]
    [InlineData(MovementAnimation.WalkBack, 140f, 220f)]
    [InlineData(MovementAnimation.RunBack, 140f, 220f)]
    public void TheFeet_NeverRunIntoEachOther(MovementAnimation animation, float fromDegrees, float toDegrees)
    {
        const float footLength = 0.28f, footWidth = 0.12f;
        for (float degrees = fromDegrees; degrees <= toDegrees; degrees += 10f)
        {
            for (int i = 0; i < 64; i++)
            {
                var pose = LocomotionPoses.Sample(animation, i * MathF.Tau / 64f, 0f, Angles.FromDegrees(degrees));
                // The feet hang from the hips and point where the hips point: compare them side by
                // side in the hips' own frame.
                var left = AnkleInHips(pose.LeftLeg, 1f);
                var right = AnkleInHips(pose.RightLeg, -1f);
                if (MathF.Abs(left.Z - right.Z) < footLength)
                {
                    Assert.True(left.X - right.X >= footWidth,
                        $"{animation} at {degrees}°: feet overlap ({left.X - right.X:0.000} m apart) at phase {i}/64");
                }
            }
        }
    }

    [Fact]
    public void TheWalk_BobsGently()
    {
        float lowest = float.MaxValue, highest = float.MinValue;
        foreach (var pose in Cycle(MovementAnimation.Walk))
        {
            float hips = Grounding.HipsOffset(pose);
            lowest = MathF.Min(lowest, hips);
            highest = MathF.Max(highest, hips);
        }

        Assert.InRange(highest - lowest, 0.02f, 0.08f);
    }

    private static float StanceOf(MovementAnimation animation) => animation switch
    {
        MovementAnimation.Run => Gait.Run.Stance,
        MovementAnimation.WalkBack => Gait.Backwards.Stance,
        MovementAnimation.RunBack => Gait.RunningBackwards.Stance,
        MovementAnimation.WalkLeft or MovementAnimation.WalkRight => Gait.Sidestep.Stance,
        MovementAnimation.RunLeft or MovementAnimation.RunRight => Gait.RunningSidestep.Stance,
        _ => Gait.Walk.Stance,
    };

    /// <summary>An ankle on the ground plane in the hips' frame (X left, Z forward).</summary>
    private static (float X, float Z) AnkleInHips(LegPose leg, float side)
    {
        var (ax, _, az) = LegIk.AnkleFromHip(leg, side);
        return ((side * BodyProportions.HipOffset) + ax, az);
    }

    /// <summary>The left ankle on the ground plane, body travel included (X left, Z forward).</summary>
    private static (float X, float Z) AnkleInWorld(MovementAnimation animation, float stride, float direction, float cycle)
    {
        var pose = LocomotionPoses.Sample(animation, cycle * MathF.Tau, 0f, direction);
        var (ax, _, az) = LegIk.AnkleFromHip(pose.LeftLeg, 1f);
        float x = BodyProportions.HipOffset + ax, z = az;
        float c = MathF.Cos(pose.HipsTwist), s = MathF.Sin(pose.HipsTwist);
        float bodyX = (x * c) + (z * s), bodyZ = (-x * s) + (z * c);
        float travel = cycle * stride;
        return (bodyX + (travel * MathF.Sin(direction)), bodyZ + (travel * MathF.Cos(direction)));
    }

    [Fact]
    public void TheWalk_IsTheSameForBothSides_HalfACycleApart()
    {
        for (int i = 0; i < 16; i++)
        {
            float phase = i * MathF.Tau / 16f;
            var now = LocomotionPoses.Sample(MovementAnimation.Walk, phase, 0f);
            var later = LocomotionPoses.Sample(MovementAnimation.Walk, phase + MathF.PI, 0f);
            Assert.Equal(now.LeftLeg.Forward, later.RightLeg.Forward, 0.0001f);
            Assert.Equal(now.LeftLeg.Knee, later.RightLeg.Knee, 0.0001f);
            Assert.Equal(now.LeftArm.Forward, later.RightArm.Forward, 0.0001f);
        }
    }

    [Fact]
    public void TheWalk_SwingsTheArmAgainstItsLeg()
    {
        var leftLegForward = LocomotionPoses.Sample(MovementAnimation.Walk, 0f, 0f); // Left heel landing.
        Assert.True(leftLegForward.LeftLeg.Forward > 0f);
        Assert.True(leftLegForward.LeftArm.Forward < 0f);
        Assert.True(leftLegForward.RightArm.Forward > 0f);
    }

    [Fact]
    public void TheRun_LeansMoreAndBendsTheArmsMoreThanTheWalk()
    {
        var walk = LocomotionPoses.Sample(MovementAnimation.Walk, 1f, 0f);
        var run = LocomotionPoses.Sample(MovementAnimation.Run, 1f, 0f);
        Assert.True(run.SpineLean > walk.SpineLean);
        Assert.True(run.LeftArm.Elbow > walk.LeftArm.Elbow);
    }

    [Fact]
    public void Idle_IsAlive_NotAFrozenRestPose()
    {
        var first = LocomotionPoses.Idle(0.5f);
        var later = LocomotionPoses.Idle(2.5f);
        Assert.NotEqual(first, later);
        Assert.True(first.LeftArm.Elbow > 0f, "Arms hang relaxed, slightly bent.");
    }

    private static IEnumerable<BodyPose> Cycle(MovementAnimation animation)
    {
        for (int i = 0; i < 64; i++)
            yield return LocomotionPoses.Sample(animation, i * MathF.Tau / 64f, i * 0.37f);
    }
}
