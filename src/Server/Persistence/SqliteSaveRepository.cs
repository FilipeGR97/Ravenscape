using System.Globalization;
using Microsoft.Data.Sqlite;
using Ravenscape.Shared.World;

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
            SaveData? world;
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT world_tick, saved_at_utc, player_x, player_z FROM world_state WHERE id = 1;";
                using var reader = command.ExecuteReader();
                if (!reader.Read())
                    return null;

                TilePosition? position = reader.IsDBNull(2) || reader.IsDBNull(3)
                    ? null
                    : new TilePosition(reader.GetInt32(2), reader.GetInt32(3));
                world = new SaveData(
                    reader.GetInt64(0),
                    DateTimeOffset.Parse(reader.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                    position);
            }

            return world with { Character = CharacterRows.Read(connection) };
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
                INSERT INTO world_state (id, world_tick, saved_at_utc, player_x, player_z)
                VALUES (1, $tick, $savedAt, $playerX, $playerZ)
                ON CONFLICT(id) DO UPDATE SET
                    world_tick = excluded.world_tick,
                    saved_at_utc = excluded.saved_at_utc,
                    player_x = excluded.player_x,
                    player_z = excluded.player_z;
                """;
            command.Parameters.AddWithValue("$tick", data.WorldTick);
            command.Parameters.AddWithValue("$savedAt", data.SavedAtUtc.ToString("O", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$playerX", (object?)data.PlayerPosition?.X ?? DBNull.Value);
            command.Parameters.AddWithValue("$playerZ", (object?)data.PlayerPosition?.Z ?? DBNull.Value);
            command.ExecuteNonQuery();
            if (data.Character is not null)
                CharacterRows.Write(connection, transaction, data.Character);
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
            SaveSchemaMigrator.Migrate(connection, oldVersion => BackUp(connection, oldVersion));
            return action(connection);
        }
        // Overflow/InvalidCast: a tampered or corrupted value that does not fit its column type.
        catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException
                                       or FormatException or OverflowException or InvalidCastException)
        {
            throw new PersistenceException($"Failed to {operation} save file '{FilePath}': {ex.Message}", ex);
        }
    }

    public string BackupPathFor(int schemaVersion) => $"{FilePath}.v{schemaVersion}.bak";

    // SQLite's online backup copies a consistent snapshot even while the connection is open.
    private void BackUp(SqliteConnection connection, int schemaVersion)
    {
        string backupPath = BackupPathFor(schemaVersion);
        using var backup = new SqliteConnection(
            new SqliteConnectionStringBuilder { DataSource = backupPath, Pooling = false }.ToString());
        backup.Open();
        connection.BackupDatabase(backup);
    }

    private void EnsureDirectoryExists()
    {
        string? directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
    }
}
