using MealTracker.Core.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MealTracker.Core.Data.Repositories;

public class MacroGoalRepository : IMacroGoalRepository
{
    private readonly string _connectionString;

    public MacroGoalRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<MacroGoal>> GetAllAsync()
    {
        var goals = new List<MacroGoal>();

        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT id, name, protein_grams, carbs_grams, fat_grams,
                   calories, is_active, created_at, updated_at
            FROM macro_goals
            ORDER BY is_active DESC, created_at DESC";

        using var command = new SqliteCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            goals.Add(MapToMacroGoal(reader));
        }

        return goals;
    }

    public async Task<MacroGoal?> GetActiveAsync()
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT id, name, protein_grams, carbs_grams, fat_grams,
                   calories, is_active, created_at, updated_at
            FROM macro_goals
            WHERE is_active = 1
            LIMIT 1";

        using var command = new SqliteCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapToMacroGoal(reader);
        }

        return null;
    }

    public async Task<MacroGoal?> GetByIdAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT id, name, protein_grams, carbs_grams, fat_grams,
                   calories, is_active, created_at, updated_at
            FROM macro_goals
            WHERE id = @id";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapToMacroGoal(reader);
        }

        return null;
    }

    public async Task<int> CreateAsync(MacroGoal goal)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            INSERT INTO macro_goals (name, protein_grams, carbs_grams, fat_grams, is_active)
            VALUES (@name, @protein, @carbs, @fat, @isActive);
            SELECT last_insert_rowid();";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@name", goal.Name);
        command.Parameters.AddWithValue("@protein", (double)goal.ProteinGrams);
        command.Parameters.AddWithValue("@carbs", (double)goal.CarbsGrams);
        command.Parameters.AddWithValue("@fat", (double)goal.FatGrams);
        command.Parameters.AddWithValue("@isActive", goal.IsActive ? 1 : 0);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(MacroGoal goal)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            UPDATE macro_goals
            SET name = @name,
                protein_grams = @protein,
                carbs_grams = @carbs,
                fat_grams = @fat,
                is_active = @isActive
            WHERE id = @id";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@id", goal.Id);
        command.Parameters.AddWithValue("@name", goal.Name);
        command.Parameters.AddWithValue("@protein", (double)goal.ProteinGrams);
        command.Parameters.AddWithValue("@carbs", (double)goal.CarbsGrams);
        command.Parameters.AddWithValue("@fat", (double)goal.FatGrams);
        command.Parameters.AddWithValue("@isActive", goal.IsActive ? 1 : 0);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = "DELETE FROM macro_goals WHERE id = @id";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> SetActiveAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        using var transaction = connection.BeginTransaction();

        try
        {
            // Deactivate all goals
            var deactivateSql = "UPDATE macro_goals SET is_active = 0";
            using (var deactivateCommand = new SqliteCommand(deactivateSql, connection, transaction))
            {
                await deactivateCommand.ExecuteNonQueryAsync();
            }

            // Activate the selected goal
            var activateSql = "UPDATE macro_goals SET is_active = 1 WHERE id = @id";
            using (var activateCommand = new SqliteCommand(activateSql, connection, transaction))
            {
                activateCommand.Parameters.AddWithValue("@id", id);
                await activateCommand.ExecuteNonQueryAsync();
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static MacroGoal MapToMacroGoal(SqliteDataReader reader)
    {
        return new MacroGoal
        {
            Id = reader.GetInt32(reader.GetOrdinal("id")),
            Name = reader.GetString(reader.GetOrdinal("name")),
            ProteinGrams = (decimal)reader.GetDouble(reader.GetOrdinal("protein_grams")),
            CarbsGrams = (decimal)reader.GetDouble(reader.GetOrdinal("carbs_grams")),
            FatGrams = (decimal)reader.GetDouble(reader.GetOrdinal("fat_grams")),
            IsActive = reader.GetInt32(reader.GetOrdinal("is_active")) == 1,
            CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("created_at"))),
            UpdatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("updated_at")))
        };
    }
}
