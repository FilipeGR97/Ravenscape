using System.Globalization;
using Microsoft.Data.Sqlite;

namespace Ravenscape.Server.Persistence;

/// <summary>Save file backed by a local SQLite database.</summary>
public sealed class SqliteSaveRepository : ISaveRepository
{
    private readonly string _connectionString;

    public SqliteSaveRepository(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Save file path is required.", nameof(filePath));

        FilePath = Path.GetFullPath(filePath);
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = FilePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            // No pooling: the file handle is released as soon as each operation ends.
            Pooling = false,
        }.ToString();
    }

    public string FilePath { get; }

    public string LockFilePath => FilePath + ".lock";

    public IDisposable AcquireSessionLock()
    {
        try
        {
            EnsureDirectoryExists();
            // FileShare.None is enforced by the OS across processes; the handle is the lock.
            return new FileStream(
                LockFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None,
                bufferSize: 1, FileOptions.DeleteOnClose);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new PersistenceException(
                $"The save '{FilePath}' is already in use. Is the game open in another window?", ex);
        }
    }

    public SaveData? Load()
    {
        if (!File.Exists(FilePath))
            return null;

        return Execute("load", connection =>
        {
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT world_tick, saved_at_utc FROM world_state WHERE id = 1;";
            using var reader = command.ExecuteReader();
            if (!reader.Read())
                return null;

            return new SaveData(
                reader.GetInt64(0),
                DateTimeOffset.Parse(reader.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind));
        });
    }

    public void Save(SaveData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        Execute<object?>("save", connection =>
        {
            using var transaction = connection.BeginTransaction();
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO world_state (id, world_tick, saved_at_utc) VALUES (1, $tick, $savedAt)
                ON CONFLICT(id) DO UPDATE SET world_tick = excluded.world_tick, saved_at_utc = excluded.saved_at_utc;
                """;
            command.Parameters.AddWithValue("$tick", data.WorldTick);
            command.Parameters.AddWithValue("$savedAt", data.SavedAtUtc.ToString("O", CultureInfo.InvariantCulture));
            command.ExecuteNonQuery();
            transaction.Commit();
            return null;
        });
    }

    private T Execute<T>(string operation, Func<SqliteConnection, T> action)
    {
        try
        {
            EnsureDirectoryExists();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            SaveSchemaMigrator.Migrate(connection);
            return action(connection);
        }
        catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException or FormatException)
        {
            throw new PersistenceException($"Failed to {operation} save file '{FilePath}': {ex.Message}", ex);
        }
    }

    private void EnsureDirectoryExists()
    {
        string? directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
    }
}
