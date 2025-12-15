using MealTracker.Core.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Threading.Tasks;

namespace MealTracker.Core.Data.Repositories;

public class DailyLogRepository : IDailyLogRepository
{
    private readonly string _connectionString;
    private readonly IMacroGoalRepository _macroGoalRepository;
    private readonly IMealEntryRepository _mealEntryRepository;

    public DailyLogRepository(
        string connectionString,
        IMacroGoalRepository macroGoalRepository,
        IMealEntryRepository mealEntryRepository)
    {
        _connectionString = connectionString;
        _macroGoalRepository = macroGoalRepository;
        _mealEntryRepository = mealEntryRepository;
    }

    public async Task<DailyLog?> GetByDateAsync(DateOnly date)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT id, log_date, macro_goal_id, notes, created_at, updated_at
            FROM daily_logs
            WHERE log_date = @date";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            var log = MapToDailyLog(reader);

            // Load associated macro goal
            if (log.MacroGoalId.HasValue)
            {
                log.MacroGoal = await _macroGoalRepository.GetByIdAsync(log.MacroGoalId.Value);
            }

            // Load meal entries
            log.Entries = await _mealEntryRepository.GetByDailyLogIdAsync(log.Id);

            return log;
        }

        return null;
    }

    public async Task<DailyLog> GetOrCreateAsync(DateOnly date)
    {
        var existing = await GetByDateAsync(date);
        if (existing != null)
        {
            return existing;
        }

        // Get active goal for the new log
        var activeGoal = await _macroGoalRepository.GetActiveAsync();

        var newLog = DailyLog.CreateForDate(date, activeGoal?.Id);
        newLog.Id = await CreateAsync(newLog);
        newLog.MacroGoal = activeGoal;

        return newLog;
    }

    public async Task<int> CreateAsync(DailyLog log)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            INSERT INTO daily_logs (log_date, macro_goal_id, notes)
            VALUES (@date, @goalId, @notes);
            SELECT last_insert_rowid();";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@date", log.LogDate.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@goalId", log.MacroGoalId.HasValue ? log.MacroGoalId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@notes", log.Notes ?? (object)DBNull.Value);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(DailyLog log)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            UPDATE daily_logs
            SET macro_goal_id = @goalId, notes = @notes
            WHERE id = @id";

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@id", log.Id);
        command.Parameters.AddWithValue("@goalId", log.MacroGoalId.HasValue ? log.MacroGoalId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@notes", log.Notes ?? (object)DBNull.Value);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static DailyLog MapToDailyLog(SqliteDataReader reader)
    {
        var macroGoalIdOrdinal = reader.GetOrdinal("macro_goal_id");
        var notesOrdinal = reader.GetOrdinal("notes");

        return new DailyLog
        {
            Id = reader.GetInt32(reader.GetOrdinal("id")),
            LogDate = DateOnly.Parse(reader.GetString(reader.GetOrdinal("log_date"))),
            MacroGoalId = reader.IsDBNull(macroGoalIdOrdinal) ? null : reader.GetInt32(macroGoalIdOrdinal),
            Notes = reader.IsDBNull(notesOrdinal) ? null : reader.GetString(notesOrdinal),
            CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("created_at"))),
            UpdatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("updated_at")))
        };
    }
}
