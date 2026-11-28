using Microsoft.Data.Sqlite;
using Ravenscape.Server.Persistence;
using Ravenscape.Server.Tests.TestDoubles;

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

        Assert.Equal(1L, Scalar("PRAGMA user_version;"));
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

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection($"Data Source={_file.Path};Pooling=False");
        connection.Open();
        return connection;
    }
}
