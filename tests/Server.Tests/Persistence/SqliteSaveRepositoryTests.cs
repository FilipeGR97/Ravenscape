using Microsoft.Data.Sqlite;
using Ravenscape.Server.Persistence;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Tests.Persistence;

public sealed class SqliteSaveRepositoryTests : IDisposable
{
    private static readonly DateTimeOffset SavedAt = new(2026, 11, 28, 15, 30, 0, TimeSpan.Zero);
    private readonly TempSaveFile _file = new();

    public void Dispose() => _file.Dispose();

    [Fact]
    public void Load_WhenFileDoesNotExist_ReturnsNullWithoutCreatingFile()
    {
        var repository = new SqliteSaveRepository(_file.Path);

        Assert.Null(repository.Load());
        Assert.False(File.Exists(_file.Path));
    }

    [Fact]
    public void SaveThenLoad_RoundTrips()
    {
        var repository = new SqliteSaveRepository(_file.Path);

        repository.Save(new SaveData(1234, SavedAt));

        Assert.Equal(new SaveData(1234, SavedAt), repository.Load());
    }

    [Fact]
    public void Save_Twice_KeepsOnlyLatest()
    {
        var repository = new SqliteSaveRepository(_file.Path);

        repository.Save(new SaveData(10, SavedAt));
        repository.Save(new SaveData(20, SavedAt.AddMinutes(1)));

        Assert.Equal(new SaveData(20, SavedAt.AddMinutes(1)), repository.Load());
        Assert.Equal(1L, Scalar("SELECT COUNT(*) FROM world_state;"));
    }

    [Fact]
    public void Save_SurvivesNewRepositoryInstance()
    {
        new SqliteSaveRepository(_file.Path).Save(new SaveData(77, SavedAt));

        Assert.Equal(77, new SqliteSaveRepository(_file.Path).Load()?.WorldTick);
    }

    [Fact]
    public void Save_SetsSchemaVersion()
    {
        new SqliteSaveRepository(_file.Path).Save(new SaveData(1, SavedAt));

        Assert.Equal(2L, Scalar("PRAGMA user_version;"));
    }

    [Fact]
    public void SaveThenLoad_RoundTripsPlayerPosition()
    {
        var repository = new SqliteSaveRepository(_file.Path);

        repository.Save(new SaveData(9, SavedAt, new TilePosition(31, 17)));

        Assert.Equal(new TilePosition(31, 17), repository.Load()?.PlayerPosition);
    }

    [Fact]
    public void Load_VersionOneSave_MigratesKeepsTickAndBacksUpOriginal()
    {
        // A real save from Patch 0: schema v1, no position columns.
        Execute("""
            CREATE TABLE world_state (
                id INTEGER PRIMARY KEY CHECK (id = 1),
                world_tick INTEGER NOT NULL CHECK (world_tick >= 0),
                saved_at_utc TEXT NOT NULL);
            INSERT INTO world_state VALUES (1, 321, '2026-11-28T15:30:00.0000000+00:00');
            PRAGMA user_version = 1;
            """);
        var repository = new SqliteSaveRepository(_file.Path);

        var loaded = repository.Load();

        Assert.Equal(321, loaded?.WorldTick);
        Assert.Null(loaded?.PlayerPosition);
        Assert.Equal(2L, Scalar("PRAGMA user_version;"));
        string backup = repository.BackupPathFor(1);
        Assert.True(File.Exists(backup), "Backup of the v1 save was not created.");
        Assert.Equal(1L, ScalarOn(backup, "PRAGMA user_version;"));
        Assert.Equal(321L, ScalarOn(backup, "SELECT world_tick FROM world_state;"));
    }

    [Fact]
    public void Save_NewFile_DoesNotCreateBackup()
    {
        var repository = new SqliteSaveRepository(_file.Path);

        repository.Save(new SaveData(1, SavedAt));

        Assert.False(File.Exists(repository.BackupPathFor(0)));
        Assert.False(File.Exists(repository.BackupPathFor(1)));
    }

    [Fact]
    public void Save_NegativeTick_FailsAndKeepsPreviousSave()
    {
        var repository = new SqliteSaveRepository(_file.Path);
        repository.Save(new SaveData(50, SavedAt));

        Assert.Throws<PersistenceException>(() => repository.Save(new SaveData(-1, SavedAt)));
        Assert.Equal(50, repository.Load()?.WorldTick);
    }

    [Fact]
    public void Load_CorruptFile_ThrowsPersistenceExceptionAndLeavesFileUntouched()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_file.Path)!);
        byte[] garbage = "isto nao e um banco sqlite"u8.ToArray();
        File.WriteAllBytes(_file.Path, garbage);

        Assert.Throws<PersistenceException>(() => new SqliteSaveRepository(_file.Path).Load());
        Assert.Equal(garbage, File.ReadAllBytes(_file.Path));
    }

    [Fact]
    public void Load_SaveFromNewerSchema_Throws()
    {
        new SqliteSaveRepository(_file.Path).Save(new SaveData(1, SavedAt));
        Execute("PRAGMA user_version = 999;");

        byte[] before = File.ReadAllBytes(_file.Path);

        var error = Assert.Throws<PersistenceException>(() => new SqliteSaveRepository(_file.Path).Load());
        Assert.Contains("newer", error.Message);
        Assert.Equal(before, File.ReadAllBytes(_file.Path));
    }

    [Fact]
    public void AcquireSessionLock_WhileHeld_SecondAttemptFails()
    {
        var repository = new SqliteSaveRepository(_file.Path);
        using var first = repository.AcquireSessionLock();

        var error = Assert.Throws<PersistenceException>(() => new SqliteSaveRepository(_file.Path).AcquireSessionLock());
        Assert.Contains("already in use", error.Message);
    }

    [Fact]
    public void AcquireSessionLock_AfterRelease_SucceedsAgainAndRemovesLockFile()
    {
        var repository = new SqliteSaveRepository(_file.Path);
        repository.AcquireSessionLock().Dispose();

        Assert.False(File.Exists(repository.LockFilePath));
        using var second = repository.AcquireSessionLock();
    }

    [Fact]
    public void Constructor_EmptyPath_Throws()
    {
        Assert.Throws<ArgumentException>(() => new SqliteSaveRepository(" "));
    }

    private object? Scalar(string sql)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    private void Execute(string sql)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    private static object? ScalarOn(string path, string sql)
    {
        using var connection = new SqliteConnection($"Data Source={path};Pooling=False");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    private SqliteConnection Open()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_file.Path)!);
        var connection = new SqliteConnection($"Data Source={_file.Path};Pooling=False");
        connection.Open();
        return connection;
    }
}
