namespace MealTracker.Core.Models;

public enum MealType
{
    Breakfast,
    Lunch,
    Dinner,
    Snacks
}

public static class MealTypeExtensions
{
    public static string ToDbValue(this MealType mealType) => mealType switch
    {
        MealType.Breakfast => "breakfast",
        MealType.Lunch => "lunch",
        MealType.Dinner => "dinner",
        MealType.Snacks => "snacks",
        _ => throw new ArgumentOutOfRangeException(nameof(mealType))
    };

    public static MealType FromDbValue(string value) => value.ToLowerInvariant() switch
    {
        "breakfast" => MealType.Breakfast,
        "lunch" => MealType.Lunch,
        "dinner" => MealType.Dinner,
        "snacks" => MealType.Snacks,
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static MealType GetDefaultForTime(TimeOnly time)
    {
        return time.Hour switch
        {
            >= 5 and < 11 => MealType.Breakfast,
            >= 11 and < 15 => MealType.Lunch,
            >= 15 and < 21 => MealType.Dinner,
            _ => MealType.Snacks
        };
    }

    public static MealType GetDefaultForCurrentTime() =>
        GetDefaultForTime(TimeOnly.FromDateTime(DateTime.Now));
}
