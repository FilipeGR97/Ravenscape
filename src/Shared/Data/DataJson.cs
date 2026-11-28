using System.Text.Json;

namespace Ravenscape.Shared.Data;

/// <summary>Shared JSON reading for every file under data/: same options and the same error style everywhere.</summary>
public static class DataJson
{
    public static JsonSerializerOptions Options { get; } = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public static string ReadFile(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        try
        {
            return File.ReadAllText(filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new GameDataException($"Cannot read data file '{filePath}': {ex.Message}", ex);
        }
    }

    public static T Deserialize<T>(string json, string sourceName)
        where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, Options)
                ?? throw new GameDataException($"{sourceName}: file is empty.");
        }
        catch (JsonException ex)
        {
            throw new GameDataException($"{sourceName}: invalid JSON: {ex.Message}", ex);
        }
    }
}
