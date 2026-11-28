using Ravenscape.Shared.World;

namespace Ravenscape.Server.Persistence;

/// <summary>Snapshot written to and read from the save file.</summary>
/// <param name="PlayerPosition">Null in saves made before positions were stored (schema v1).</param>
/// <param name="Character">Null in saves made before skills and items existed (schema v2 or older).</param>
public sealed record SaveData(
    long WorldTick,
    DateTimeOffset SavedAtUtc,
    TilePosition? PlayerPosition = null,
    CharacterSaveData? Character = null);
