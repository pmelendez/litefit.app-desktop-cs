using MealTracker.Core.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MealTracker.Core.Data.Repositories;

public class MealEntryRepository : IMealEntryRepository
{
    private readonly string _connectionString;

    public MealEntryRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<MealEntry>> GetByDailyLogIdAsync(int dailyLogId)
    {
        var entries = new List<MealEntry>();

        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT id, daily_log_id, meal_type, fdc_id, custom_food_id, recipe_id,
                   food_name, quantity, unit, gram_weight, calories, protein,
                   carbohydrate, total_fat, fiber, logged_at
            FROM meal_entries
            WHERE daily_log_id = @dailyLogId
            ORDER BY logged_at";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@dailyLogId", dailyLogId);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            entries.Add(MapToMealEntry(reader));
        }

        return entries;
    }

    public async Task<MealEntry?> GetByIdAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT id, daily_log_id, meal_type, fdc_id, custom_food_id, recipe_id,
                   food_name, quantity, unit, gram_weight, calories, protein,
                   carbohydrate, total_fat, fiber, logged_at
            FROM meal_entries
            WHERE id = @id";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapToMealEntry(reader);
        }

        return null;
    }

    public async Task<int> CreateAsync(MealEntry entry)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            INSERT INTO meal_entries (
                daily_log_id, meal_type, fdc_id, custom_food_id, recipe_id,
                food_name, quantity, unit, gram_weight, calories, protein,
                carbohydrate, total_fat, fiber
            ) VALUES (
                @dailyLogId, @mealType, @fdcId, @customFoodId, @recipeId,
                @foodName, @quantity, @unit, @gramWeight, @calories, @protein,
                @carbohydrate, @totalFat, @fiber
            );
            SELECT last_insert_rowid();";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@dailyLogId", entry.DailyLogId);
        command.Parameters.AddWithValue("@mealType", entry.MealType.ToDbValue());
        command.Parameters.AddWithValue("@fdcId", entry.FdcId.HasValue ? entry.FdcId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@customFoodId", entry.CustomFoodId.HasValue ? entry.CustomFoodId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@recipeId", entry.RecipeId.HasValue ? entry.RecipeId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@foodName", entry.FoodName);
        command.Parameters.AddWithValue("@quantity", (double)entry.Quantity);
        command.Parameters.AddWithValue("@unit", entry.Unit);
        command.Parameters.AddWithValue("@gramWeight", entry.GramWeight.HasValue ? (double)entry.GramWeight.Value : DBNull.Value);
        command.Parameters.AddWithValue("@calories", (double)entry.Calories);
        command.Parameters.AddWithValue("@protein", (double)entry.Protein);
        command.Parameters.AddWithValue("@carbohydrate", (double)entry.Carbohydrate);
        command.Parameters.AddWithValue("@totalFat", (double)entry.TotalFat);
        command.Parameters.AddWithValue("@fiber", entry.Fiber.HasValue ? (double)entry.Fiber.Value : DBNull.Value);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(MealEntry entry)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            UPDATE meal_entries
            SET meal_type = @mealType,
                food_name = @foodName,
                quantity = @quantity,
                unit = @unit,
                gram_weight = @gramWeight,
                calories = @calories,
                protein = @protein,
                carbohydrate = @carbohydrate,
                total_fat = @totalFat,
                fiber = @fiber
            WHERE id = @id";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@id", entry.Id);
        command.Parameters.AddWithValue("@mealType", entry.MealType.ToDbValue());
        command.Parameters.AddWithValue("@foodName", entry.FoodName);
        command.Parameters.AddWithValue("@quantity", (double)entry.Quantity);
        command.Parameters.AddWithValue("@unit", entry.Unit);
        command.Parameters.AddWithValue("@gramWeight", entry.GramWeight.HasValue ? (double)entry.GramWeight.Value : DBNull.Value);
        command.Parameters.AddWithValue("@calories", (double)entry.Calories);
        command.Parameters.AddWithValue("@protein", (double)entry.Protein);
        command.Parameters.AddWithValue("@carbohydrate", (double)entry.Carbohydrate);
        command.Parameters.AddWithValue("@totalFat", (double)entry.TotalFat);
        command.Parameters.AddWithValue("@fiber", entry.Fiber.HasValue ? (double)entry.Fiber.Value : DBNull.Value);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = "DELETE FROM meal_entries WHERE id = @id";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static MealEntry MapToMealEntry(SqliteDataReader reader)
    {
        return new MealEntry
        {
            Id = reader.GetInt32(reader.GetOrdinal("id")),
            DailyLogId = reader.GetInt32(reader.GetOrdinal("daily_log_id")),
            MealType = MealTypeExtensions.FromDbValue(reader.GetString(reader.GetOrdinal("meal_type"))),
            FdcId = GetNullableInt(reader, "fdc_id"),
            CustomFoodId = GetNullableInt(reader, "custom_food_id"),
            RecipeId = GetNullableInt(reader, "recipe_id"),
            FoodName = reader.GetString(reader.GetOrdinal("food_name")),
            Quantity = (decimal)reader.GetDouble(reader.GetOrdinal("quantity")),
            Unit = reader.GetString(reader.GetOrdinal("unit")),
            GramWeight = GetNullableDecimal(reader, "gram_weight"),
            Calories = (decimal)reader.GetDouble(reader.GetOrdinal("calories")),
            Protein = (decimal)reader.GetDouble(reader.GetOrdinal("protein")),
            Carbohydrate = (decimal)reader.GetDouble(reader.GetOrdinal("carbohydrate")),
            TotalFat = (decimal)reader.GetDouble(reader.GetOrdinal("total_fat")),
            Fiber = GetNullableDecimal(reader, "fiber"),
            LoggedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("logged_at")))
        };
    }

    private static int? GetNullableInt(SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
    }

    private static decimal? GetNullableDecimal(SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : (decimal)reader.GetDouble(ordinal);
    }
}
