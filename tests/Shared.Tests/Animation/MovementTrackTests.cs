using Ravenscape.Shared.Animation;

namespace Ravenscape.Shared.Tests.Animation;

public sealed class MovementTrackTests
{
    private const float Tick = 0.6f;

    [Fact]
    public void Follow_BeforeAnyPosition_SnapsToTheEnd()
    {
        var track = new MovementTrack();
        track.Follow(new[] { new PlanarPoint(3f, 4f) }, Tick);

        Assert.Equal(new PlanarPoint(3f, 4f), track.Position);
        Assert.False(track.IsMoving);
    }

    [Fact]
    public void AWalkStep_ArrivesExactlyWhenTheNextTickIsDue()
    {
        var track = Standing(0f, 0f);
        track.Follow(new[] { new PlanarPoint(0f, 1f) }, Tick);

        track.Advance(Tick / 2f);
        Assert.Equal(0.5f, track.Position.Z, 4);
        track.Advance(Tick / 2f);
        Assert.Equal(new PlanarPoint(0f, 1f), track.Position);
        Assert.False(track.IsMoving);
        Assert.Equal(0f, track.Speed);
    }

    [Fact]
    public void ARun_PassesThroughTheMiddleTile_NeverCuttingTheCorner()
    {
        // Running round a corner: east, then north. The middle tile must be visited.
        var track = Standing(0f, 0f);
        track.Follow(new[] { new PlanarPoint(1f, 0f), new PlanarPoint(1f, 1f) }, Tick);

        track.Advance(Tick / 2f);
        Assert.Equal(1f, track.Position.X, 4);
        Assert.Equal(0f, track.Position.Z, 4);
    }

    [Fact]
    public void ALateSnapshot_KeepsTheOldTiles_AndSpeedsUpToCatchTheServer()
    {
        var track = Standing(0f, 0f);
        track.Follow(new[] { new PlanarPoint(1f, 0f) }, Tick);
        track.Advance(Tick / 4f);                                 // Next snapshot arrives early...
        track.Follow(new[] { new PlanarPoint(1f, 1f) }, Tick);    // ...turning the corner.

        Assert.True(track.Speed > MovementAnimationSelector.WalkSpeed);
        track.Advance(Tick * 0.45f);
        Assert.Equal(1f, track.Position.X, 3);   // Went to the corner first,
        Assert.True(track.Position.Z > 0f);     // then turned: no diagonal through the wall corner.
    }

    [Fact]
    public void Heading_PointsAlongTheStep_AndIsNullWhenStanding()
    {
        var track = Standing(0f, 0f);
        Assert.Null(track.Heading);

        track.Follow(new[] { new PlanarPoint(1f, 0f) }, Tick);
        Assert.Equal(MathF.PI / 2f, track.Heading!.Value, 4);
    }

    [Fact]
    public void AHugeBacklog_JumpsToTheEnd()
    {
        var track = Standing(0f, 0f);
        track.Follow(new[] { new PlanarPoint(MovementTrack.MaxBacklogMetres + 1f, 0f) }, Tick);

        Assert.Equal(new PlanarPoint(MovementTrack.MaxBacklogMetres + 1f, 0f), track.Position);
        Assert.False(track.IsMoving);
    }

    [Fact]
    public void Snap_ClearsTheQueue()
    {
        var track = Standing(0f, 0f);
        track.Follow(new[] { new PlanarPoint(1f, 0f) }, Tick);
        track.Snap(new PlanarPoint(5f, 5f));

        Assert.False(track.IsMoving);
        Assert.Equal(new PlanarPoint(5f, 5f), track.Position);
    }

    [Fact]
    public void SteadySteps_WithSmoothing_NeverStopBetweenTiles()
    {
        var track = Standing(0f, 0f);
        const float frame = 1f / 60f;
        for (int step = 1; step <= 10; step++)
        {
            track.Follow(new[] { new PlanarPoint(0f, step) }, Tick * MovementTrack.SmoothingTicks);
            for (float t = 0f; t < Tick - (frame / 2f); t += frame)
            {
                track.Advance(frame);
                if (step > 1)
                    Assert.True(track.IsMoving, $"Stopped mid-walk at step {step}.");
            }
        }

        Assert.InRange(track.RemainingDistance, 0f, 0.15f); // A small, steady lag behind the server.
    }

    private static MovementTrack Standing(float x, float z)
    {
        var track = new MovementTrack();
        track.Snap(new PlanarPoint(x, z));
        return track;
    }
}
