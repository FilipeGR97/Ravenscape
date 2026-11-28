using Microsoft.Data.Sqlite;

namespace Ravenscape.Server.Persistence;

/// <summary>Reads and writes the character tables. Always called inside the caller's save transaction.</summary>
internal static class CharacterRows
{
    /// <returns>Null when the save has no character yet (made before Patch 2).</returns>
    public static CharacterSaveData? Read(SqliteConnection connection)
    {
        var skills = new Dictionary<string, long>(StringComparer.Ordinal);
        foreach (var row in Query(connection, "SELECT skill_id, xp FROM player_skills;"))
            skills[row.GetString(0)] = row.GetInt64(1);
        if (skills.Count == 0)
            return null;

        var inventory = new List<SavedInventorySlot>();
        foreach (var row in Query(connection, "SELECT slot, item_id, quantity FROM player_inventory ORDER BY slot;"))
            inventory.Add(new SavedInventorySlot(row.GetInt32(0), row.GetString(1), row.GetInt32(2)));

        var tools = new List<string>();
        foreach (var row in Query(connection, "SELECT tool_id FROM player_tools ORDER BY tool_id;"))
            tools.Add(row.GetString(0));

        SavedRunState? run = null;
        foreach (var row in Query(connection, "SELECT energy, running FROM player_run WHERE id = 1;"))
            run = new SavedRunState(row.GetInt32(0), row.GetInt32(1) == 1);

        return new CharacterSaveData(skills, inventory, tools, run);
    }

    /// <summary>Replaces every character row. Part of the save transaction: all or nothing.</summary>
    public static void Write(SqliteConnection connection, SqliteTransaction transaction, CharacterSaveData character)
    {
        Execute(connection, transaction, "DELETE FROM player_skills; DELETE FROM player_inventory; DELETE FROM player_tools; DELETE FROM player_run;");

        foreach (var (skillId, xp) in character.SkillXp)
            Execute(connection, transaction, "INSERT INTO player_skills (skill_id, xp) VALUES ($id, $xp);", ("$id", skillId), ("$xp", xp));
        foreach (var slot in character.Inventory)
        {
            Execute(connection, transaction, "INSERT INTO player_inventory (slot, item_id, quantity) VALUES ($slot, $item, $qty);",
                ("$slot", slot.Slot), ("$item", slot.ItemId), ("$qty", slot.Quantity));
        }

        foreach (string tool in character.Tools)
            Execute(connection, transaction, "INSERT INTO player_tools (tool_id) VALUES ($id);", ("$id", tool));

        if (character.Run is { } run)
        {
            Execute(connection, transaction, "INSERT INTO player_run (id, energy, running) VALUES (1, $energy, $running);",
                ("$energy", run.Energy), ("$running", run.Running ? 1 : 0));
        }
    }

    private static IEnumerable<SqliteDataReader> Query(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        while (reader.Read())
            yield return reader;
    }

    private static void Execute(SqliteConnection connection, SqliteTransaction transaction, string sql, params (string Name, object Value)[] parameters)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value);
        command.ExecuteNonQuery();
    }
}
