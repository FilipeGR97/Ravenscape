using System.Text.Json;
using Ravenscape.Shared.Data;

namespace Ravenscape.Shared.Combat;

/// <summary>Reads and validates data/combat/combat_rules.json.</summary>
public static class CombatRulesLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public static string FilePath(string dataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        return Path.Combine(dataDirectory, "combat", "combat_rules.json");
    }

    public static CombatRules Load(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        string json;
        try
        {
            json = File.ReadAllText(filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new GameDataException($"Cannot read combat rules '{filePath}': {ex.Message}", ex);
        }

        return Parse(json, filePath);
    }

    public static CombatRules Parse(string json, string sourceName)
    {
        CombatRulesFileModel? model;
        try
        {
            model = JsonSerializer.Deserialize<CombatRulesFileModel>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new GameDataException($"{sourceName}: invalid JSON: {ex.Message}", ex);
        }

        var level = model?.CombatLevel
            ?? throw new GameDataException($"{sourceName}: 'combatLevel' is required.");
        return new CombatRules(new CombatLevelFormula(
            RequirePositive(level.DefensiveWeight, sourceName, "combatLevel.defensiveWeight"),
            RequirePositive(level.OffensiveWeight, sourceName, "combatLevel.offensiveWeight"),
            RequirePositive(level.OffensiveLevelMultiplier, sourceName, "combatLevel.offensiveLevelMultiplier")));
    }

    private static decimal RequirePositive(decimal? value, string source, string field)
    {
        if (value is not decimal number || number <= 0)
            throw new GameDataException($"{source}: '{field}' must be a number greater than 0.");
        return number;
    }

    private sealed class CombatRulesFileModel
    {
        public CombatLevelFileModel? CombatLevel { get; set; }
    }

    private sealed class CombatLevelFileModel
    {
        public decimal? DefensiveWeight { get; set; }

        public decimal? OffensiveWeight { get; set; }

        public decimal? OffensiveLevelMultiplier { get; set; }
    }
}
