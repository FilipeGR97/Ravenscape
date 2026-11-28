namespace Ravenscape.Shared.Protocol.Messages;

/// <summary>A line for the chat box. The client formats <see cref="Key"/> with the text catalog in data/.</summary>
public sealed record GameTextMessage(string Key, IReadOnlyDictionary<string, string> Args) : ServerMessage
{
    public static GameTextMessage Of(string key) => new(key, new Dictionary<string, string>());
}
