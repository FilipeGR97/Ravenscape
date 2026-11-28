using Microsoft.Data.Sqlite;

namespace Ravenscape.Server.Persistence;

/// <summary>
/// Brings a save file up to the current schema using SQLite's user_version.
/// Each migration runs in its own transaction, so a crash mid-migration leaves the old schema intact.
/// </summary>
internal static class SaveSchemaMigrator
{
    public const int CurrentVersion = 4;

    private static readonly string[] Migrations =
    {
        // Version 1: single-row world state.
        """
        CREATE TABLE world_state (
            id INTEGER PRIMARY KEY CHECK (id = 1),
            world_tick INTEGER NOT NULL CHECK (world_tick >= 0),
            saved_at_utc TEXT NOT NULL
        );
        """,

        // Version 2 (Patch 1): player position. Null means "use the map spawn".
        """
        ALTER TABLE world_state ADD COLUMN player_x INTEGER NULL;
        ALTER TABLE world_state ADD COLUMN player_z INTEGER NULL;
        """,

        // Version 3 (Patch 2): skills, 28-slot inventory and tool bag.
        // Migrations are frozen history: the 28 below stays even if the slot count ever changes.
        """
        CREATE TABLE player_skills (
            skill_id TEXT PRIMARY KEY,
            xp INTEGER NOT NULL CHECK (xp >= 0)
        );
        CREATE TABLE player_inventory (
            slot INTEGER PRIMARY KEY CHECK (slot >= 0 AND slot < 28),
            item_id TEXT NOT NULL,
            quantity INTEGER NOT NULL CHECK (quantity > 0)
        );
        CREATE TABLE player_tools (
            tool_id TEXT PRIMARY KEY
        );
        """,

        // Version 4 (Patch 2.5): run energy. No row means a rested character.
        """
        CREATE TABLE player_run (
            id INTEGER PRIMARY KEY CHECK (id = 1),
            energy INTEGER NOT NULL CHECK (energy >= 0),
            running INTEGER NOT NULL CHECK (running IN (0, 1))
        );
        """,
    };

    /// <param name="beforeUpgradingExistingSave">
    /// Called with the old version before touching a save that already holds data, so the
    /// caller can back it up. A migration with a logic bug must never be the end of a save.
    /// </param>
    public static void Migrate(SqliteConnection connection, Action<int> beforeUpgradingExistingSave)
    {
        int version = ReadVersion(connection);
        if (version > CurrentVersion)
            throw new PersistenceException(
                $"Save schema version {version} is newer than supported version {CurrentVersion}. Update the game.");
        if (version == CurrentVersion)
            return;

        if (version > 0)
            beforeUpgradingExistingSave(version);

        for (int next = version + 1; next <= CurrentVersion; next++)
            Apply(connection, next);
    }

    private static int ReadVersion(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA user_version;";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static void Apply(SqliteConnection connection, int version)
    {
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        // PRAGMA does not accept parameters; version is an int we control.
        command.CommandText = Migrations[version - 1] + $"PRAGMA user_version = {version};";
        command.ExecuteNonQuery();
        transaction.Commit();
    }
}
