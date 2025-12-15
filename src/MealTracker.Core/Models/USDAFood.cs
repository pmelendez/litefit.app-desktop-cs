using System;

namespace MealTracker.Core.Models;

public class USDAFood
{
    public int FdcId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? DataType { get; set; }
    public string? BrandOwner { get; set; }
    public string? BrandName { get; set; }
    public decimal? ServingSize { get; set; }
    public string? ServingSizeUnit { get; set; }
    public string? HouseholdServing { get; set; }

    // Nutritional values per 100g
    public decimal? Calories { get; set; }
    public decimal? Protein { get; set; }
    public decimal? Carbohydrate { get; set; }
    public decimal? TotalFat { get; set; }
    public decimal? Fiber { get; set; }
    public decimal? Sugar { get; set; }
    public decimal? SaturatedFat { get; set; }
    public decimal? Sodium { get; set; }

    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets the display name including brand if available.
    /// </summary>
    public string DisplayName => string.IsNullOrWhiteSpace(BrandName)
        ? Description
        : $"{Description} ({BrandName})";

    /// <summary>
    /// Calculates nutritional values for a given gram weight.
    /// </summary>
    public NutritionalValues CalculateForGrams(decimal grams)
    {
        var factor = grams / 100m;
        return new NutritionalValues
        {
            Calories = (Calories ?? 0) * factor,
            Protein = (Protein ?? 0) * factor,
            Carbohydrate = (Carbohydrate ?? 0) * factor,
            TotalFat = (TotalFat ?? 0) * factor,
            Fiber = Fiber.HasValue ? Fiber.Value * factor : null
        };
    }
}

public class NutritionalValues
{
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Carbohydrate { get; set; }
    public decimal TotalFat { get; set; }
    public decimal? Fiber { get; set; }
}
