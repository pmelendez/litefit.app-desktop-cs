using System;
using System.Reactive;
using System.Reactive.Linq;
using ReactiveUI;

namespace MealTracker.Desktop.ViewModels;

public class MainWindowViewModel : ViewModelBase, IScreen
{
    public RoutingState Router { get; } = new();

    private ViewModelBase? _currentView;
    public ViewModelBase? CurrentView
    {
        get => _currentView;
        set => this.RaiseAndSetIfChanged(ref _currentView, value);
    }

    public ReactiveCommand<Unit, Unit> NavigateToDailyLogCommand { get; }
    public ReactiveCommand<Unit, Unit> NavigateToGoalsCommand { get; }
    public ReactiveCommand<Unit, Unit> NavigateToSearchCommand { get; }

    public MainWindowViewModel()
    {
        NavigateToDailyLogCommand = ReactiveCommand.Create(NavigateToDailyLog);
        NavigateToGoalsCommand = ReactiveCommand.Create(NavigateToGoals);
        NavigateToSearchCommand = ReactiveCommand.Create(NavigateToSearch);

        // Start with daily log view
        NavigateToDailyLog();
    }

    private void NavigateToDailyLog()
    {
        CurrentView = App.GetService<DailyLogViewModel>();
    }

    private void NavigateToGoals()
    {
        CurrentView = App.GetService<GoalsViewModel>();
    }

    private void NavigateToSearch()
    {
        CurrentView = App.GetService<FoodSearchViewModel>();
    }
}
