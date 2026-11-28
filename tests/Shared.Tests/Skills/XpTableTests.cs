using Ravenscape.Shared.Skills;
using Ravenscape.Shared.Tests.TestSupport;

namespace Ravenscape.Shared.Tests.Skills;

public sealed class XpTableTests
{
    private static readonly XpTable Real = SkillCatalogLoader.Load(RepositoryPaths.Data).XpTable;

    [Fact]
    public void LevelOne_StartsAtZeroXp()
    {
        Assert.Equal(0, Real.TotalXpForLevel(1));
        Assert.Equal(1, Real.LevelForXp(0));
    }

    [Fact]
    public void EachLevel_CostsMoreThanThePrevious()
    {
        long previousCost = 0;
        for (int level = 2; level <= Real.MaxLevel; level++)
        {
            long cost = Real.TotalXpForLevel(level) - Real.TotalXpForLevel(level - 1);
            Assert.True(cost >= previousCost, $"Level {level} is cheaper than level {level - 1}");
            previousCost = cost;
        }
    }

    [Fact]
    public void Curve_MatchesApprovedPacing()
    {
        // Approved pacing: level 99 around 10M XP, level 50 a small fraction of it,
        // so early levels come fast and high levels carry real weight.
        long total99 = Real.TotalXpForLevel(99);
        Assert.InRange(total99, 9_000_000, 11_000_000);
        Assert.InRange(Real.TotalXpForLevel(50) / (double)total99, 0.003, 0.01);
        Assert.Equal(40, Real.TotalXpForLevel(2));
    }

    [Theory]
    [InlineData(39, 1)]
    [InlineData(40, 2)]
    [InlineData(41, 2)]
    public void LevelForXp_ChangesExactlyAtTheThreshold(long xp, int expected)
    {
        Assert.Equal(expected, Real.LevelForXp(xp));
    }

    [Fact]
    public void LevelForXp_RoundTripsEveryThreshold()
    {
        for (int level = 1; level <= Real.MaxLevel; level++)
        {
            long xp = Real.TotalXpForLevel(level);
            Assert.Equal(level, Real.LevelForXp(xp));
            if (level > 1)
                Assert.Equal(level - 1, Real.LevelForXp(xp - 1));
        }
    }

    [Fact]
    public void PastMaxLevel_StaysAtMax()
    {
        Assert.Equal(99, Real.LevelForXp(Real.MaxXp));
        Assert.Equal(0, Real.XpToNextLevel(Real.MaxXp));
    }

    [Fact]
    public void XpToNextLevel_CountsWhatIsMissing()
    {
        Assert.Equal(40, Real.XpToNextLevel(0));
        Assert.Equal(1, Real.XpToNextLevel(39));
    }

    [Fact]
    public void SameInputs_GiveIdenticalTables()
    {
        var a = new XpTable(40, 1.11m, 99, 50_000_000);
        var b = new XpTable(40, 1.11m, 99, 50_000_000);

        for (int level = 1; level <= 99; level++)
            Assert.Equal(a.TotalXpForLevel(level), b.TotalXpForLevel(level));
    }

    [Fact]
    public void InvalidInputs_Throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Real.LevelForXp(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Real.TotalXpForLevel(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Real.TotalXpForLevel(100));
        Assert.Throws<ArgumentOutOfRangeException>(() => new XpTable(40, 0.9m, 99, 50_000_000));
        Assert.Throws<ArgumentOutOfRangeException>(() => new XpTable(40, 1.11m, 99, 1000));
    }
}
