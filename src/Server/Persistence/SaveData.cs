namespace Ravenscape.Server.Persistence;

/// <summary>Snapshot written to and read from the save file.</summary>
public sealed record SaveData(long WorldTick, DateTimeOffset SavedAtUtc);
