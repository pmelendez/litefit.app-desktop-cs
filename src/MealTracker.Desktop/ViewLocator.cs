using System;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using MealTracker.Desktop.ViewModels;
using MealTracker.Desktop.Views.DailyLog;
using MealTracker.Desktop.Views.FoodSearch;
using MealTracker.Desktop.Views.Goals;

namespace MealTracker.Desktop;

/// <summary>
/// Given a view model, returns the corresponding view if possible.
/// </summary>
public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param)
    {
        if (param is null)
            return null;

        return param switch
        {
            DailyLogViewModel => new DailyLogView(),
            GoalsViewModel => new GoalsView(),
            FoodSearchViewModel => new FoodSearchView(),
            _ => new TextBlock { Text = "View not found for: " + param.GetType().Name }
        };
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}
