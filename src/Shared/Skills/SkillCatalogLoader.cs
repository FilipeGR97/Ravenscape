using System.Text.RegularExpressions;
using Ravenscape.Shared.Data;

namespace Ravenscape.Shared.Skills;

/// <summary>Reads data/skills/skills.json and data/skills/xp_curve.json and checks them.</summary>
public static partial class SkillCatalogLoader
{
    public static SkillCatalog Load(string dataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        string skillsPath = Path.Combine(dataDirectory, "skills", "skills.json");
        string curvePath = Path.Combine(dataDirectory, "skills", "xp_curve.json");
        return Parse(DataJson.ReadFile(skillsPath), skillsPath, DataJson.ReadFile(curvePath), curvePath);
    }

    public static SkillCatalog Parse(string skillsJson, string skillsSource, string curveJson, string curveSource)
    {
        var xpTable = ParseCurve(curveJson, curveSource);
        var file = DataJson.Deserialize<SkillsFileModel>(skillsJson, skillsSource);
        if (file.Skills is not { Count: > 0 } entries)
            throw new GameDataException($"{skillsSource}: 'skills' must list at least one skill.");

        var skills = new List<SkillDefinition>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < entries.Count; i++)
        {
            var skill = ParseSkill(entries[i], $"{skillsSource}: skills[{i}]", xpTable.MaxLevel);
            if (!seen.Add(skill.Id))
                throw new GameDataException($"{skillsSource}: duplicate skill id '{skill.Id}'.");
            skills.Add(skill);
        }

        return new SkillCatalog(skills, xpTable);
    }

    private static XpTable ParseCurve(string json, string source)
    {
        var curve = DataJson.Deserialize<XpCurveFileModel>(json, source);
        if (curve.FirstLevelXp is not long first || curve.GrowthPerLevel is not decimal growth
            || curve.MaxLevel is not int maxLevel || curve.MaxXp is not long maxXp)
            throw new GameDataException($"{source}: 'firstLevelXp', 'growthPerLevel', 'maxLevel' and 'maxXp' are required.");

        try
        {
            return new XpTable(first, growth, maxLevel, maxXp);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            throw new GameDataException($"{source}: {ex.Message}", ex);
        }
    }

    private static SkillDefinition ParseSkill(SkillFileModel entry, string where, int maxLevel)
    {
        if (string.IsNullOrWhiteSpace(entry.Id) || !IdPattern().IsMatch(entry.Id))
            throw new GameDataException($"{where}: 'id' must be lowercase letters, digits and underscores.");
        if (string.IsNullOrWhiteSpace(entry.Name))
            throw new GameDataException($"{where}: 'name' is required.");
        if (!Enum.TryParse<SkillGroup>(entry.Group, ignoreCase: true, out var group) || !Enum.IsDefined(group))
            throw new GameDataException($"{where}: 'group' must be one of {string.Join(", ", Enum.GetNames<SkillGroup>()).ToLowerInvariant()}.");

        int startLevel = entry.StartLevel ?? XpTable.MinLevel;
        if (startLevel < XpTable.MinLevel || startLevel > maxLevel)
            throw new GameDataException($"{where}: 'startLevel' must be from {XpTable.MinLevel} to {maxLevel}.");
        if (entry.AffectsCombatLevel == true && group != SkillGroup.Combat)
            throw new GameDataException($"{where}: only combat skills can affect the Combat Level.");

        return new SkillDefinition(entry.Id, entry.Name, group, entry.AffectsCombatLevel ?? false, startLevel);
    }

    [GeneratedRegex("^[a-z][a-z0-9_]*$")]
    private static partial Regex IdPattern();

    private sealed class SkillsFileModel
    {
        public List<SkillFileModel>? Skills { get; set; }
    }

    private sealed class SkillFileModel
    {
        public string? Id { get; set; }

        public string? Name { get; set; }

        public string? Group { get; set; }

        public bool? AffectsCombatLevel { get; set; }

        public int? StartLevel { get; set; }
    }

    private sealed class XpCurveFileModel
    {
        public long? FirstLevelXp { get; set; }

        public decimal? GrowthPerLevel { get; set; }

        public int? MaxLevel { get; set; }

        public long? MaxXp { get; set; }
    }
}
