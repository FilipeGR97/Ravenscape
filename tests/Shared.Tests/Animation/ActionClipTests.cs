using Ravenscape.Shared.Animation;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Rules;

namespace Ravenscape.Shared.Tests.Animation;

public sealed class ActionClipTests
{
    public static TheoryData<string> ClipNames() => new() { "chop", "mine", "light_fire" };

    [Theory]
    [MemberData(nameof(ClipNames))]
    public void EveryClip_LoopsInAWholeNumberOfTicks(string name)
    {
        var clip = ByName(name);
        float ticks = clip.Duration / (float)TickRules.TickDuration.TotalSeconds;
        Assert.Equal(MathF.Round(ticks), ticks, 3);
    }

    [Theory]
    [MemberData(nameof(ClipNames))]
    public void EveryClip_StrikesExactlyOncePerLoop(string name)
    {
        var clip = ByName(name);
        int impacts = 0;
        const float frame = 1f / 60f;
        for (float t = 0f; t < clip.Duration * 5f; t += frame)
            impacts += clip.ImpactsBetween(t, t + frame);
        Assert.InRange(impacts, 4, 5);
        Assert.Equal(5, clip.ImpactsBetween(0f, clip.Duration * 5f));
    }

    [Theory]
    [MemberData(nameof(ClipNames))]
    public void EveryClip_KeepsJointsBendingTheRightWay(string name)
    {
        var clip = ByName(name);
        for (float t = 0f; t < clip.Duration; t += 0.02f)
        {
            var pose = clip.Sample(t);
            Assert.True(pose.LeftLeg.Knee >= 0f && pose.RightLeg.Knee >= 0f);
            Assert.True(pose.LeftArm.Elbow >= 0f && pose.RightArm.Elbow >= 0f);
        }
    }

    [Fact]
    public void Sample_IsSmooth_NoJumpsBetweenFrames()
    {
        var clip = ActionClips.Chop;
        var previous = clip.Sample(0f);
        for (float t = 0.01f; t < clip.Duration * 2f; t += 0.01f)
        {
            var pose = clip.Sample(t);
            Assert.True(MathF.Abs(pose.RightArm.Forward - previous.RightArm.Forward) < 0.2f, $"jump at {t}");
            previous = pose;
        }
    }

    [Fact]
    public void Sample_AtTheStart_IsTheFirstKey_AndLoops()
    {
        var clip = ActionClips.Mine;
        Assert.Equal(clip.Sample(0f), clip.Sample(clip.Duration), new PoseComparer());
    }

    [Fact]
    public void Activities_MapToTheirClips()
    {
        Assert.Same(ActionClips.Chop, ActionClips.For(EntityActivity.Woodcutting));
        Assert.Same(ActionClips.Mine, ActionClips.For(EntityActivity.Mining));
        Assert.Same(ActionClips.LightFire, ActionClips.For(EntityActivity.Firemaking));
        Assert.Null(ActionClips.For(EntityActivity.Idle));
    }

    [Fact]
    public void Tools_ShowOnlyForTheirAction()
    {
        Assert.Equal(HeldItem.Hatchet, ActionClips.Chop.HeldItem);
        Assert.Equal(HeldItem.Pickaxe, ActionClips.Mine.HeldItem);
        Assert.Equal(HeldItem.Flint, ActionClips.LightFire.HeldItem);
    }

    [Fact]
    public void LightingAFire_KneelsOnAKnee()
    {
        var pose = ActionClips.LightFire.Sample(0f);
        float hips = Grounding.HipsOffset(pose);
        float knee = MathF.Min(Grounding.KneeHeight(pose.LeftLeg, hips), Grounding.KneeHeight(pose.RightLeg, hips));
        Assert.Equal(BodyProportions.KneeRadius, knee, 3);
        Assert.True(hips < -0.3f, "The hips drop into the kneel.");
    }

    [Fact]
    public void AClipWithoutDuration_IsRejected()
    {
        var pose = LocomotionPoses.Idle(0f);
        Assert.Throws<ArgumentException>(() =>
            new ActionClip("broken", new[] { new PoseKey(pose, 0.3f), new PoseKey(pose, 0f) }, BodyMask.All, 0, HeldItem.None));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ActionClip("broken", new[] { new PoseKey(pose, 0.3f), new PoseKey(pose, 0.3f) }, BodyMask.All, 2, HeldItem.None));
    }

    private static ActionClip ByName(string name) =>
        new[] { ActionClips.Chop, ActionClips.Mine, ActionClips.LightFire }.Single(c => c.Name == name);

    private sealed class PoseComparer : IEqualityComparer<BodyPose>
    {
        public bool Equals(BodyPose a, BodyPose b) =>
            MathF.Abs(a.SpineLean - b.SpineLean) < 1e-4f &&
            MathF.Abs(a.RightArm.Forward - b.RightArm.Forward) < 1e-4f &&
            MathF.Abs(a.LeftArm.Elbow - b.LeftArm.Elbow) < 1e-4f;

        public int GetHashCode(BodyPose pose) => 0;
    }
}
