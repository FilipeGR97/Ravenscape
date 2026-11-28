namespace Ravenscape.Shared.Protocol.Messages;

/// <param name="PlayerEntityId">Which entity in the snapshots is the local player.</param>
public sealed record GameLoadedMessage(long WorldTick, bool LoadedFromSave, string MapId, int PlayerEntityId) : ServerMessage;
