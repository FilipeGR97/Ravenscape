using Ravenscape.Server.Skills;
using Ravenscape.Server.Tests.TestDoubles;

namespace Ravenscape.Server.Tests.Skills;

public sealed class PlayerSkillsTests
{
    private static readonly Shared.Skills.SkillCatalog Catalog = TestWorlds.RealContent.Skills;

    [Fact]
    public void NewCharacter_StartsAtLevelOne_LifeAtTen()
    {
        var skills = new PlayerSkills(Catalog);

        Assert.Equal(1, skills.LevelOf("woodcutting"));
        Assert.Equal(10, skills.LevelOf("life"));
        Assert.Equal(11, skills.Xp.Count);
    }

    [Fact]
    public void AddXp_ReturnsNewLevelOnlyWhenCrossingIt()
    {
        var skills = new PlayerSkills(Catalog);

        Assert.Null(skills.AddXp("mining", 39));
        Assert.Equal(2, skills.AddXp("mining", 1));
        Assert.Null(skills.AddXp("mining", 1));
    }

    [Fact]
    public void AddXp_CanJumpSeveralLevels()
    {
        var skills = new PlayerSkills(Catalog);

        int? level = skills.AddXp("survival", 10_000);

        Assert.Equal(Catalog.XpTable.LevelForXp(10_000), level);
    }

    [Fact]
    public void AddXp_StopsAtTheCap()
    {
        var skills = new PlayerSkills(Catalog);
        skills.AddXp("mining", int.MaxValue);
        skills.AddXp("mining", int.MaxValue);

        Assert.Equal(Catalog.XpTable.MaxXp, skills.XpOf("mining"));
        Assert.Equal(99, skills.LevelOf("mining"));
    }

    [Fact]
    public void AddXp_NegativeOrUnknown_Throws()
    {
        var skills = new PlayerSkills(Catalog);

        Assert.Throws<ArgumentOutOfRangeException>(() => skills.AddXp("mining", -1));
        Assert.Throws<KeyNotFoundException>(() => skills.AddXp("dancing", 5));
    }

    [Fact]
    public void Restore_NeverGoesBelowStartLevel()
    {
        var skills = new PlayerSkills(Catalog);

        skills.Restore("life", 0);

        Assert.Equal(10, skills.LevelOf("life"));
    }
}
