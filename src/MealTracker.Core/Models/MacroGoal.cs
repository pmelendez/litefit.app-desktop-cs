using System;

namespace MealTracker.Core.Models;

public class MacroGoal
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal ProteinGrams { get; set; }
    public decimal CarbsGrams { get; set; }
    public decimal FatGrams { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Calculated calories based on macros.
    /// Protein: 4 cal/g, Carbs: 4 cal/g, Fat: 9 cal/g
    /// </summary>
    public int Calories => (int)((ProteinGrams * 4) + (CarbsGrams * 4) + (FatGrams * 9));

    /// <summary>
    /// Creates a new macro goal with default values.
    /// </summary>
    public static MacroGoal CreateDefault(string name = "New Goal")
    {
        return new MacroGoal
        {
            Name = name,
            ProteinGrams = 150,
            CarbsGrams = 200,
            FatGrams = 65,
            IsActive = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}
