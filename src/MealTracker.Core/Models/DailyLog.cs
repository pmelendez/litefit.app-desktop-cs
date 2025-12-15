using System;
using System.Collections.Generic;
using System.Linq;

namespace MealTracker.Core.Models;

public class DailyLog
{
    public int Id { get; set; }
    public DateOnly LogDate { get; set; }
    public int? MacroGoalId { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// The macro goal associated with this daily log.
    /// </summary>
    public MacroGoal? MacroGoal { get; set; }

    /// <summary>
    /// All meal entries for this day.
    /// </summary>
    public List<MealEntry> Entries { get; set; } = new();

    /// <summary>
    /// Gets entries grouped by meal type.
    /// </summary>
    public ILookup<MealType, MealEntry> EntriesByMealType =>
        Entries.ToLookup(e => e.MealType);

    /// <summary>
    /// Gets total calories for the day.
    /// </summary>
    public decimal TotalCalories => Entries.Sum(e => e.Calories);

    /// <summary>
    /// Gets total protein for the day.
    /// </summary>
    public decimal TotalProtein => Entries.Sum(e => e.Protein);

    /// <summary>
    /// Gets total carbohydrates for the day.
    /// </summary>
    public decimal TotalCarbohydrate => Entries.Sum(e => e.Carbohydrate);

    /// <summary>
    /// Gets total fat for the day.
    /// </summary>
    public decimal TotalFat => Entries.Sum(e => e.TotalFat);

    /// <summary>
    /// Gets the totals as a summary object.
    /// </summary>
    public DailyTotals GetTotals() => new()
    {
        Calories = TotalCalories,
        Protein = TotalProtein,
        Carbohydrate = TotalCarbohydrate,
        TotalFat = TotalFat
    };

    /// <summary>
    /// Creates a new daily log for today.
    /// </summary>
    public static DailyLog CreateForToday(int? macroGoalId = null)
    {
        return new DailyLog
        {
            LogDate = DateOnly.FromDateTime(DateTime.Today),
            MacroGoalId = macroGoalId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Creates a new daily log for a specific date.
    /// </summary>
    public static DailyLog CreateForDate(DateOnly date, int? macroGoalId = null)
    {
        return new DailyLog
        {
            LogDate = date,
            MacroGoalId = macroGoalId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}

public class DailyTotals
{
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Carbohydrate { get; set; }
    public decimal TotalFat { get; set; }
}
