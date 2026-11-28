using System.Text.RegularExpressions;

namespace Ravenscape.Shared.Data;

/// <summary>The id rule for every data entry: lowercase letters, digits and underscores, starting with a letter.</summary>
public static partial class DataIds
{
    public static bool IsValid(string? id) => id is not null && Pattern().IsMatch(id);

    public static string Require(string? id, string where)
    {
        if (!IsValid(id))
            throw new GameDataException($"{where}: id '{id}' must be lowercase letters, digits and underscores, starting with a letter.");
        return id!;
    }

    public static string RequireText(string? value, string where)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new GameDataException($"{where}: text is required.");
        return value;
    }

    [GeneratedRegex("^[a-z][a-z0-9_]*$")]
    private static partial Regex Pattern();
}
