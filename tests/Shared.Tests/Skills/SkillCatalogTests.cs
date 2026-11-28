using Ravenscape.Shared.Data;
using Ravenscape.Shared.Skills;
using Ravenscape.Shared.Tests.TestSupport;

namespace Ravenscape.Shared.Tests.Skills;

public sealed class SkillCatalogTests
{
    private const string Curve = """{ "firstLevelXp": 40, "growthPerLevel": 1.11, "maxLevel": 99, "maxXp": 50000000 }""";

    [Fact]
    public void RealCatalog_HasTheElevenPhaseASkills()
    {
        var catalog = SkillCatalogLoader.Load(RepositoryPaths.Data);

        Assert.Equal(
            new[] { "strength", "defence", "life", "ranged", "magic", "woodcutting", "mining", "fishing", "cooking", "smithing", "survival" },
            catalog.Skills.Select(s => s.Id));
    }

    [Fact]
    public void RealCatalog_OnlyCombatSkillsAffectCombatLevel()
    {
        var catalog = SkillCatalogLoader.Load(RepositoryPaths.Data);

        Assert.Equal(
            new[] { "strength", "defence", "life", "ranged", "magic" },
            catalog.Skills.Where(s => s.AffectsCombatLevel).Select(s => s.Id));
    }

    [Fact]
    public void RealCatalog_LifeStartsAtTen_OthersAtOne()
    {
        var catalog = SkillCatalogLoader.Load(RepositoryPaths.Data);

        Assert.Equal(10, catalog.Get("life").StartLevel);
        Assert.All(catalog.Skills.Where(s => s.Id != "life"), s => Assert.Equal(1, s.StartLevel));
    }

    [Theory]
    [InlineData("""{ "skills": [ { "id": "a", "name": "A", "group": "combat" }, { "id": "a", "name": "B", "group": "combat" } ] }""", "duplicate skill id 'a'")]
    [InlineData("""{ "skills": [ { "id": "Mining", "name": "A", "group": "gathering" } ] }""", "'id' must be lowercase")]
    [InlineData("""{ "skills": [ { "id": "a", "name": "A", "group": "magia" } ] }""", "'group' must be one of")]
    [InlineData("""{ "skills": [ { "id": "a", "name": "A", "group": "gathering", "affectsCombatLevel": true } ] }""", "only combat skills")]
    [InlineData("""{ "skills": [ { "id": "a", "name": "A", "group": "combat", "startLevel": 120 } ] }""", "'startLevel' must be from 1 to 99")]
    [InlineData("""{ "skills": [] }""", "at least one skill")]
    public void InvalidSkills_ExplainTheProblem(string skillsJson, string expected)
    {
        var error = Assert.Throws<GameDataException>(() => SkillCatalogLoader.Parse(skillsJson, "skills.json", Curve, "curve.json"));

        Assert.Contains(expected, error.Message);
    }

    [Theory]
    [InlineData("""{ "firstLevelXp": 40, "growthPerLevel": 1.11, "maxLevel": 99 }""", "are required")]
    [InlineData("""{ "firstLevelXp": 40, "growthPerLevel": 0.5, "maxLevel": 99, "maxXp": 50000000 }""", "curve.json")]
    public void InvalidCurve_ExplainsTheProblem(string curveJson, string expected)
    {
        const string skills = """{ "skills": [ { "id": "a", "name": "A", "group": "combat" } ] }""";

        var error = Assert.Throws<GameDataException>(() => SkillCatalogLoader.Parse(skills, "skills.json", curveJson, "curve.json"));

        Assert.Contains(expected, error.Message);
    }
}
