using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Server.Skills;

/// <summary>Builds chat-box messages. The text itself lives in data/; the simulation only picks the key.</summary>
public static class Texts
{
    public static GameTextMessage Make(string key, params (string Name, string Value)[] args) =>
        new(key, args.ToDictionary(a => a.Name, a => a.Value, StringComparer.Ordinal));
}
