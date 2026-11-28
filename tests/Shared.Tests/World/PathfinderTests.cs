using Ravenscape.Shared.Tests.TestSupport;
using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Tests.World;

public sealed class PathfinderTests
{
    private const int Budget = 10_000;

    [Fact]
    public void OpenField_StraightLine_TakesOneStepPerTile()
    {
        var map = TestGrid.Parse(".....");

        var path = Pathfinder.FindPath(map, new(0, 0), new(4, 0), Budget);

        Assert.True(path.ReachedGoal);
        Assert.Equal(new TilePosition[] { new(1, 0), new(2, 0), new(3, 0), new(4, 0) }, path.Steps);
    }

    [Fact]
    public void OpenField_Diagonal_UsesDiagonalSteps()
    {
        var map = TestGrid.Parse("....", "....", "....", "....");

        var path = Pathfinder.FindPath(map, new(0, 0), new(3, 3), Budget);

        Assert.Equal(3, path.Steps.Count);
        Assert.Equal(new TilePosition(3, 3), path.Steps[^1]);
    }

    [Fact]
    public void Path_GoesAroundWall()
    {
        var map = TestGrid.Parse(
            ".....",
            ".###.",
            ".....");

        var path = Pathfinder.FindPath(map, new(2, 0), new(2, 2), Budget);

        Assert.True(path.ReachedGoal);
        Assert.All(path.Steps, step => Assert.True(map.IsWalkable(step), $"{step} is a wall"));
        AssertEveryStepIsLegal(map, new(2, 0), path);
    }

    [Fact]
    public void Diagonal_BetweenTwoCornerTouchingWalls_IsNotAllowed()
    {
        var map = TestGrid.Parse(
            ".#",
            "#.");

        Assert.False(Pathfinder.CanStep(map, new(0, 0), Direction.SouthEast));
        var path = Pathfinder.FindPath(map, new(0, 0), new(1, 1), Budget);
        Assert.False(path.ReachedGoal);
    }

    [Fact]
    public void Diagonal_PastSingleCorner_IsNotAllowed()
    {
        var map = TestGrid.Parse(
            ".#",
            "..");

        Assert.False(Pathfinder.CanStep(map, new(0, 0), Direction.SouthEast));
        var path = Pathfinder.FindPath(map, new(0, 0), new(1, 1), Budget);
        Assert.Equal(new TilePosition[] { new(0, 1), new(1, 1) }, path.Steps);
    }

    [Fact]
    public void WallTarget_WalksToClosestReachableTile()
    {
        var map = TestGrid.Parse(
            ".....",
            "....#");

        var path = Pathfinder.FindPath(map, new(0, 0), new(4, 1), Budget);

        Assert.False(path.ReachedGoal);
        var end = path.Steps[^1];
        Assert.Equal(1, end.ChebyshevDistanceTo(new(4, 1)));
    }

    [Fact]
    public void EnclosedTarget_WalksToClosestReachableTile()
    {
        var map = TestGrid.Parse(
            ".....",
            "..###",
            "..#.#",
            "..###");

        var path = Pathfinder.FindPath(map, new(0, 0), new(3, 2), Budget);

        Assert.False(path.ReachedGoal);
        Assert.True(path.HasSteps);
        Assert.DoesNotContain(new TilePosition(3, 2), path.Steps);
    }

    [Fact]
    public void ClosedDoor_Blocks_AndCardinalNeighbourGoalReachesIt()
    {
        var map = TestGrid.Parse(
            "###",
            ".D.",
            "###");

        var through = Pathfinder.FindPath(map, new(0, 1), new(2, 1), Budget);
        var toDoor = Pathfinder.FindPathToCardinalNeighbour(map, new(0, 1), new(1, 1), Budget);

        Assert.False(through.ReachedGoal);
        Assert.Equal(PathResult.AlreadyThere, toDoor);
    }

    [Fact]
    public void CardinalNeighbour_Unreachable_ReturnsNoPath()
    {
        var map = TestGrid.Parse(
            ".#.",
            "##D",
            "..#");

        var path = Pathfinder.FindPathToCardinalNeighbour(map, new(0, 0), new(2, 1), Budget);

        Assert.Equal(PathResult.NoPath, path);
    }

    [Fact]
    public void StartIsTarget_ReturnsAlreadyThere()
    {
        var map = TestGrid.Parse("...");

        Assert.Equal(PathResult.AlreadyThere, Pathfinder.FindPath(map, new(1, 0), new(1, 0), Budget));
    }

    [Fact]
    public void SearchBudget_LimitsWork()
    {
        var map = TestGrid.Parse(new string('.', 200));

        var path = Pathfinder.FindPath(map, new(0, 0), new(199, 0), maxSearchNodes: 10);

        Assert.False(path.ReachedGoal);
        Assert.True(path.Steps.Count < 15);
    }

    [Fact]
    public void Path_IsDeterministic()
    {
        var map = TestGrid.Parse("......", "..#...", "......", "...#..", "......");

        var first = Pathfinder.FindPath(map, new(0, 0), new(5, 4), Budget);
        var second = Pathfinder.FindPath(map, new(0, 0), new(5, 4), Budget);

        Assert.Equal(first.Steps, second.Steps);
    }

    [Theory]
    [InlineData(int.MinValue, 0)]
    [InlineData(int.MaxValue, int.MaxValue)]
    [InlineData(int.MinValue, int.MinValue)]
    public void ExtremeTarget_DoesNotOverflow(int x, int z)
    {
        var map = TestGrid.Parse("...", "...");

        var path = Pathfinder.FindPath(map, new(1, 1), new(x, z), Budget);

        Assert.False(path.ReachedGoal);
    }

    [Fact]
    public void ChebyshevDistance_ExtremeCoordinates_CapsInsteadOfOverflowing()
    {
        Assert.Equal(int.MaxValue, new TilePosition(int.MaxValue, 0).ChebyshevDistanceTo(new(int.MinValue, 0)));
        Assert.False(new TilePosition(int.MaxValue, 0).IsCardinallyAdjacentTo(new(int.MinValue, 0)));
    }

    [Fact]
    public void OutsideMap_IsNeverWalkable()
    {
        var map = TestGrid.Parse("..");

        Assert.False(map.IsWalkable(new(-1, 0)));
        Assert.False(map.IsWalkable(new(2, 0)));
        Assert.Equal(TileKind.Wall, map.GetTile(new(0, 5)));
    }

    private static void AssertEveryStepIsLegal(ITileWalkability map, TilePosition start, PathResult path)
    {
        var current = start;
        foreach (var step in path.Steps)
        {
            var direction = new Direction(step.X - current.X, step.Z - current.Z);
            Assert.Equal(1, current.ChebyshevDistanceTo(step));
            Assert.True(Pathfinder.CanStep(map, current, direction), $"Illegal step {current} -> {step}");
            current = step;
        }
    }
}
