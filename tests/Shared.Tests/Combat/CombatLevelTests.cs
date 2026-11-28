using Ravenscape.Shared.Combat;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Tests.TestSupport;

namespace Ravenscape.Shared.Tests.Combat;

public sealed class CombatLevelTests
{
    // Loaded from the real data file, so these cases also prove the shipped coefficients match the catalog.
    private static readonly CombatLevelFormula Formula =
        CombatRulesLoader.Load(CombatRulesLoader.FilePath(RepositoryPaths.Data)).CombatLevel;

    /// <summary>Cases from docs/HABILIDADES.md, section 4.2.</summary>
    [Theory]
    [InlineData(1, 1, 1, 1, 10, 3)]
    [InlineData(60, 1, 1, 60, 60, 60)]
    [InlineData(99, 1, 1, 1, 10, 53)]
    [InlineData(1, 80, 1, 40, 50, 63)]
    [InlineData(70, 80, 50, 40, 50, 63)]
    [InlineData(99, 99, 99, 99, 99, 99)]
    public void CatalogExamples(int strength, int ranged, int magic, int defence, int life, int expected)
    {
        var levels = new CombatSkillLevels(strength, ranged, magic, defence, life);

        Assert.Equal(expected, Formula.Calculate(levels));
    }

    [Fact]
    public void NewCharacter_IsLevelThree()
    {
        Assert.Equal(3, Formula.Calculate(CombatSkillLevels.NewCharacter));
    }

    [Fact]
    public void TrainingASecondOffensiveSkill_DoesNotRaiseTheLevel()
    {
        int strengthOnly = Formula.Calculate(new CombatSkillLevels(80, 1, 1, 40, 50));
        int both = Formula.Calculate(new CombatSkillLevels(80, 79, 1, 40, 50));

        Assert.Equal(strengthOnly, both);
    }

    [Fact]
    public void Level_NeverGoesDownWhenAnySkillGoesUp()
    {
        for (int level = 1; level < CombatSkillLevels.MaxLevel; level++)
        {
            var lower = new CombatSkillLevels(level, 1, 1, level, Math.Max(10, level));
            var higher = new CombatSkillLevels(level + 1, 1, 1, level + 1, Math.Max(10, level + 1));
            Assert.True(Formula.Calculate(higher) >= Formula.Calculate(lower), $"Dropped at level {level}");
        }
    }

    [Theory]
    [InlineData(0, 1, 1, 1, 10)]
    [InlineData(1, 1, 1, 1, 100)]
    [InlineData(1, -5, 1, 1, 10)]
    public void InvalidLevels_Throw(int strength, int ranged, int magic, int defence, int life)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Formula.Calculate(new CombatSkillLevels(strength, ranged, magic, defence, life)));
    }

    [Theory]
    [InlineData("{ }", "'combatLevel' is required")]
    [InlineData("""{ "combatLevel": { "defensiveWeight": 0.25, "offensiveWeight": 0, "offensiveLevelMultiplier": 1.5 } }""", "offensiveWeight")]
    [InlineData("""{ "combatLevel": { "defensiveWeight": 0.25, "offensiveWeight": 0.34 } }""", "offensiveLevelMultiplier")]
    [InlineData("{ nope", "invalid JSON")]
    public void InvalidRulesFile_ExplainsTheProblem(string json, string expected)
    {
        var error = Assert.Throws<GameDataException>(() => CombatRulesLoader.Parse(json, "regras.json"));

        Assert.Contains(expected, error.Message);
    }
}
