using Ravenscape.Shared.Data;

namespace Ravenscape.Shared.Text;

/// <summary>
/// Player-facing message templates from data/skills/messages.json. The simulation sends a key
/// plus arguments; the client turns them into text. Placeholders look like {level}.
/// </summary>
public sealed class GameTextCatalog
{
    private readonly IReadOnlyDictionary<string, string> _templates;

    public GameTextCatalog(IReadOnlyDictionary<string, string> templates) =>
        _templates = templates ?? throw new ArgumentNullException(nameof(templates));

    public static string FilePath(string dataDirectory) => Path.Combine(dataDirectory, "skills", "messages.json");

    public IEnumerable<string> Keys => _templates.Keys;

    public static GameTextCatalog Load(string dataDirectory)
    {
        string path = FilePath(dataDirectory);
        return Parse(DataJson.ReadFile(path), path);
    }

    public static GameTextCatalog Parse(string json, string source)
    {
        var file = DataJson.Deserialize<MessagesFile>(json, source);
        if (file.Messages is not { Count: > 0 } messages)
            throw new GameDataException($"{source}: 'messages' must have at least one entry.");

        foreach (var (key, text) in messages)
        {
            DataIds.Require(key, $"{source}: message key");
            DataIds.RequireText(text, $"{source}: message '{key}'");
        }

        return new GameTextCatalog(new Dictionary<string, string>(messages, StringComparer.Ordinal));
    }

    public bool Contains(string key) => _templates.ContainsKey(key);

    /// <summary>Unknown keys come back as "[key]" so a missing text is visible, never a crash.</summary>
    public string Format(string key, IReadOnlyDictionary<string, string>? args = null)
    {
        if (!_templates.TryGetValue(key, out string? template))
            return $"[{key}]";

        if (args is null)
            return template;
        foreach (var (name, value) in args)
            template = template.Replace("{" + name + "}", value, StringComparison.Ordinal);
        return template;
    }

    private sealed class MessagesFile
    {
        public Dictionary<string, string>? Messages { get; set; }
    }
}
