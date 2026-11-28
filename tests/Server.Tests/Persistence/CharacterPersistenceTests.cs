using Microsoft.Data.Sqlite;
using Ravenscape.Server.Persistence;
using Ravenscape.Server.Players;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.Persistence;

public sealed class CharacterPersistenceTests : IDisposable
{
    private static readonly DateTimeOffset SavedAt = new(2026, 11, 28, 15, 0, 0, TimeSpan.Zero);
    private readonly TempSaveFile _file = new();

    public void Dispose() => _file.Dispose();

    [Fact]
    public void Character_RoundTripsThroughSqlite()
    {
        var character = new CharacterSaveData(
            new Dictionary<string, long> { ["woodcutting"] = 1234, ["life"] = 1154 },
            new[] { new SavedInventorySlot(0, "log_pine", 1), new SavedInventorySlot(27, "ore_iron", 1) },
            new[] { "tool_flint", "tool_hatchet_field" });
        var repository = new SqliteSaveRepository(_file.Path);

        repository.Save(new SaveData(5, SavedAt, new TilePosition(3, 4), character));
        var loaded = repository.Load()!.Character!;

        Assert.Equal(character.SkillXp, loaded.SkillXp);
        Assert.Equal(character.Inventory, loaded.Inventory);
        Assert.Equal(character.Tools.Order(), loaded.Tools.Order());
    }

    [Fact]
    public void RunState_RoundTripsThroughSqliteAndTheCharacter()
    {
        var repository = new SqliteSaveRepository(_file.Path);
        var original = CharacterSnapshots.FromSave(null, TestWorlds.RealContent, new RecordingLogger());
        original.Run.Restore(4321, running: true);

        repository.Save(new SaveData(5, SavedAt, null, CharacterSnapshots.ToSave(original)));
        var loaded = CharacterSnapshots.FromSave(repository.Load()!.Character, TestWorlds.RealContent, new RecordingLogger());

        Assert.Equal(4321, loaded.Run.Energy);
        Assert.True(loaded.Run.IsRunning);
    }

    [Fact]
    public void SaveWithoutRunState_LoadsRested_AndWalking()
    {
        var saved = new CharacterSaveData(new Dictionary<string, long>(), Array.Empty<SavedInventorySlot>(), new[] { "tool_flint" });

        var character = CharacterSnapshots.FromSave(saved, TestWorlds.RealContent, new RecordingLogger());

        Assert.Equal(TestWorlds.RealContent.RunEnergy.MaxEnergy, character.Run.Energy);
        Assert.False(character.Run.IsRunning);
    }

    [Fact]
    public void SavedRunEnergyAboveTheMaximum_IsCapped()
    {
        var saved = new CharacterSaveData(
            new Dictionary<string, long>(), Array.Empty<SavedInventorySlot>(), new[] { "tool_flint" }, new SavedRunState(999_999, true));

        var character = CharacterSnapshots.FromSave(saved, TestWorlds.RealContent, new RecordingLogger());

        Assert.Equal(TestWorlds.RealContent.RunEnergy.MaxEnergy, character.Run.Energy);
    }

    [Fact]
    public void SavingAgain_ReplacesTheWholeCharacter()
    {
        var repository = new SqliteSaveRepository(_file.Path);
        repository.Save(new SaveData(1, SavedAt, null, Character(("log_pine", 0), ("log_pine", 1))));

        repository.Save(new SaveData(2, SavedAt, null, Character(("ore_tin", 5))));

        var loaded = repository.Load()!.Character!;
        Assert.Equal(new[] { new SavedInventorySlot(5, "ore_tin", 1) }, loaded.Inventory);
    }

    [Fact]
    public void InvalidCharacterRow_FailsTheWholeSave_AndKeepsThePreviousOne()
    {
        var repository = new SqliteSaveRepository(_file.Path);
        repository.Save(new SaveData(1, SavedAt, null, Character(("log_pine", 0))));

        // Slot 40 violates the table constraint: nothing of this save may be written.
        Assert.Throws<PersistenceException>(() => repository.Save(new SaveData(2, SavedAt, null, Character(("ore_tin", 40)))));

        var loaded = repository.Load()!;
        Assert.Equal(1, loaded.WorldTick);
        Assert.Equal("log_pine", Assert.Single(loaded.Character!.Inventory).ItemId);
    }

    [Fact]
    public void VersionTwoSave_MigratesWithBackup_AndHasNoCharacterYet()
    {
        CreateVersionTwoSave(tick: 77, x: 5, z: 6);
        var repository = new SqliteSaveRepository(_file.Path);

        var loaded = repository.Load()!;

        Assert.Equal(77, loaded.WorldTick);
        Assert.Equal(new TilePosition(5, 6), loaded.PlayerPosition);
        Assert.Null(loaded.Character);
        Assert.True(File.Exists(repository.BackupPathFor(2)));
    }

    [Fact]
    public void SaveWithoutCharacter_BecomesANewCharacterWithTheStartingKit()
    {
        var character = CharacterSnapshots.FromSave(null, TestWorlds.RealContent, new RecordingLogger());

        Assert.Equal(TestWorlds.RealContent.StartingTools.Order(), character.Tools.Tools.Order());
        Assert.Equal(28, character.Inventory.FreeSlots);
    }

    [Fact]
    public void UnknownIdsInTheSave_RefuseTheLoad_AndNothingIsOverwritten()
    {
        // Regression (review of Patch 2, P1): skipping unknown entries let the next autosave
        // erase them for good. Now the load is refused and the save stays as it was.
        var saved = new CharacterSaveData(
            new Dictionary<string, long> { ["woodcutting"] = 100, ["dancing"] = 5 },
            new[] { new SavedInventorySlot(0, "log_pine", 1), new SavedInventorySlot(1, "log_magic", 1) },
            new[] { "tool_flint", "tool_wand" });
        var repository = new InMemorySaveRepository(new SaveData(10, SavedAt, new TilePosition(1, 1), saved));
        var logger = new RecordingLogger();

        var error = Assert.Throws<PersistenceException>(() => TestWorlds.Simulation(TestWorlds.OpenField(), repository, logger));

        Assert.Contains("log_magic", error.Message);
        Assert.Contains("dancing", error.Message);
        Assert.Contains("tool_wand", error.Message);
        Assert.Single(repository.Saves); // Only the original; no autosave ever ran.
        Assert.NotEmpty(logger.Errors);
    }

    [Theory]
    [InlineData("tool_flint", 0, 1)]
    [InlineData("log_pine", 0, 3)]
    [InlineData("log_pine", 0, 0)]
    [InlineData("log_pine", 31, 1)]
    public void ImpossibleInventoryRows_RefuseTheLoad(string item, int slot, int quantity)
    {
        var saved = new CharacterSaveData(
            new Dictionary<string, long> { ["woodcutting"] = 0 },
            new[] { new SavedInventorySlot(slot, item, quantity) },
            TestSaves.AllTools);

        Assert.Throws<PersistenceException>(() => CharacterSnapshots.FromSave(saved, TestWorlds.RealContent, new RecordingLogger()));
    }

    [Fact]
    public void NonToolInTheToolBag_RefusesTheLoad()
    {
        var saved = new CharacterSaveData(new Dictionary<string, long>(), Array.Empty<SavedInventorySlot>(), new[] { "ore_tin" });

        Assert.Throws<PersistenceException>(() => CharacterSnapshots.FromSave(saved, TestWorlds.RealContent, new RecordingLogger()));
    }

    private static CharacterSaveData Character(params (string Item, int Slot)[] items) => new(
        new Dictionary<string, long> { ["woodcutting"] = 0 },
        items.Select(i => new SavedInventorySlot(i.Slot, i.Item, 1)).ToList(),
        TestSaves.AllTools);

    private void CreateVersionTwoSave(long tick, int x, int z)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_file.Path)!);
        using var connection = new SqliteConnection($"Data Source={_file.Path};Pooling=False");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"""
            CREATE TABLE world_state (
                id INTEGER PRIMARY KEY CHECK (id = 1),
                world_tick INTEGER NOT NULL CHECK (world_tick >= 0),
                saved_at_utc TEXT NOT NULL,
                player_x INTEGER NULL,
                player_z INTEGER NULL);
            INSERT INTO world_state VALUES (1, {tick}, '2026-11-28T15:00:00.0000000+00:00', {x}, {z});
            PRAGMA user_version = 2;
            """;
        command.ExecuteNonQuery();
    }
}
