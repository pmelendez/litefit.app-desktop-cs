using MealTracker.Core.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MealTracker.Core.Data.Repositories;

public class FoodSearchRepository : IFoodSearchRepository
{
    private readonly string _connectionString;

    public FoodSearchRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<USDAFood>> SearchAsync(string query, int limit = 50)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<USDAFood>();

        var foods = new List<USDAFood>();

        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        // Use FTS5 full-text search with ranking
        // Escape special FTS5 characters and add prefix matching
        var searchQuery = EscapeFts5Query(query) + "*";

        var sql = @"
            SELECT f.fdc_id, f.description, f.data_type, f.brand_owner, f.brand_name,
                   f.serving_size, f.serving_size_unit, f.household_serving,
                   f.calories, f.protein, f.carbohydrate, f.total_fat, f.fiber,
                   f.sugar, f.saturated_fat, f.sodium, f.created_at
            FROM usda_foods_fts fts
            JOIN usda_foods f ON f.fdc_id = fts.rowid
            WHERE usda_foods_fts MATCH @query
            ORDER BY rank, f.description
            LIMIT @limit";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@query", searchQuery);
        command.Parameters.AddWithValue("@limit", limit);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            foods.Add(MapToUSDAFood(reader));
        }

        return foods;
    }

    public async Task<USDAFood?> GetByIdAsync(int fdcId)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT fdc_id, description, data_type, brand_owner, brand_name,
                   serving_size, serving_size_unit, household_serving,
                   calories, protein, carbohydrate, total_fat, fiber,
                   sugar, saturated_fat, sodium, created_at
            FROM usda_foods
            WHERE fdc_id = @fdcId";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@fdcId", fdcId);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapToUSDAFood(reader);
        }

        return null;
    }

    private static string EscapeFts5Query(string query)
    {
        // Escape special FTS5 characters: " ' - ( ) *
        // Replace with spaces to avoid query errors
        return query
            .Replace("\"", " ")
            .Replace("'", " ")
            .Replace("-", " ")
            .Replace("(", " ")
            .Replace(")", " ")
            .Replace("*", " ")
            .Trim();
    }

    private static USDAFood MapToUSDAFood(SqliteDataReader reader)
    {
        return new USDAFood
        {
            FdcId = reader.GetInt32(reader.GetOrdinal("fdc_id")),
            Description = reader.GetString(reader.GetOrdinal("description")),
            DataType = GetNullableString(reader, "data_type"),
            BrandOwner = GetNullableString(reader, "brand_owner"),
            BrandName = GetNullableString(reader, "brand_name"),
            ServingSize = GetNullableDecimal(reader, "serving_size"),
            ServingSizeUnit = GetNullableString(reader, "serving_size_unit"),
            HouseholdServing = GetNullableString(reader, "household_serving"),
            Calories = GetNullableDecimal(reader, "calories"),
            Protein = GetNullableDecimal(reader, "protein"),
            Carbohydrate = GetNullableDecimal(reader, "carbohydrate"),
            TotalFat = GetNullableDecimal(reader, "total_fat"),
            Fiber = GetNullableDecimal(reader, "fiber"),
            Sugar = GetNullableDecimal(reader, "sugar"),
            SaturatedFat = GetNullableDecimal(reader, "saturated_fat"),
            Sodium = GetNullableDecimal(reader, "sodium"),
            CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("created_at")))
        };
    }

    private static string? GetNullableString(SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    private static decimal? GetNullableDecimal(SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : (decimal)reader.GetDouble(ordinal);
    }
}
