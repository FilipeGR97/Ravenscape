namespace Ravenscape.Shared.Protocol.Messages;

public sealed record GameLoadedMessage(long WorldTick, bool LoadedFromSave) : ServerMessage;
