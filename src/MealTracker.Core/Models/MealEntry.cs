using System;

namespace MealTracker.Core.Models;

public class MealEntry
{
    public int Id { get; set; }
    public int DailyLogId { get; set; }
    public MealType MealType { get; set; }

    // Food reference (exactly one should be set)
    public int? FdcId { get; set; }
    public int? CustomFoodId { get; set; }
    public int? RecipeId { get; set; }

    // Display name (cached for historical accuracy)
    public string FoodName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "g";
    public decimal? GramWeight { get; set; }

    // Cached nutritional values (for historical accuracy)
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Carbohydrate { get; set; }
    public decimal TotalFat { get; set; }
    public decimal? Fiber { get; set; }

    public DateTime LoggedAt { get; set; }

    /// <summary>
    /// Gets a formatted display string for the quantity and unit.
    /// </summary>
    public string QuantityDisplay => $"{Quantity:0.#} {Unit}";

    /// <summary>
    /// Gets a compact macro display string.
    /// </summary>
    public string MacroDisplay => $"P: {Protein:0.#}g | C: {Carbohydrate:0.#}g | F: {TotalFat:0.#}g";

    /// <summary>
    /// Creates a meal entry from a USDA food.
    /// </summary>
    public static MealEntry FromUSDAFood(
        USDAFood food,
        int dailyLogId,
        MealType mealType,
        decimal quantity,
        string unit,
        decimal? gramWeight = null)
    {
        var grams = gramWeight ?? quantity;
        var nutrition = food.CalculateForGrams(grams);

        return new MealEntry
        {
            DailyLogId = dailyLogId,
            MealType = mealType,
            FdcId = food.FdcId,
            FoodName = food.DisplayName,
            Quantity = quantity,
            Unit = unit,
            GramWeight = grams,
            Calories = nutrition.Calories,
            Protein = nutrition.Protein,
            Carbohydrate = nutrition.Carbohydrate,
            TotalFat = nutrition.TotalFat,
            Fiber = nutrition.Fiber,
            LoggedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Updates nutritional values based on a new quantity.
    /// </summary>
    public void UpdateQuantity(decimal newQuantity, decimal? newGramWeight = null)
    {
        if (GramWeight.HasValue && GramWeight.Value > 0)
        {
            var oldGrams = GramWeight.Value;
            var newGrams = newGramWeight ?? (newQuantity / Quantity * oldGrams);
            var factor = newGrams / oldGrams;

            Calories *= factor;
            Protein *= factor;
            Carbohydrate *= factor;
            TotalFat *= factor;
            if (Fiber.HasValue) Fiber *= factor;

            GramWeight = newGrams;
        }
        Quantity = newQuantity;
    }
}
