using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using MealTracker.Core.Data.Repositories;
using MealTracker.Core.Models;
using ReactiveUI;

namespace MealTracker.Desktop.ViewModels;

public class DailyLogViewModel : ViewModelBase
{
    private readonly IDailyLogRepository _dailyLogRepository;
    private readonly IMacroGoalRepository _macroGoalRepository;

    private DateOnly _selectedDate;
    public DateOnly SelectedDate
    {
        get => _selectedDate;
        set => this.RaiseAndSetIfChanged(ref _selectedDate, value);
    }

    private DailyLog? _dailyLog;
    public DailyLog? DailyLog
    {
        get => _dailyLog;
        set => this.RaiseAndSetIfChanged(ref _dailyLog, value);
    }

    private MacroGoal? _activeGoal;
    public MacroGoal? ActiveGoal
    {
        get => _activeGoal;
        set => this.RaiseAndSetIfChanged(ref _activeGoal, value);
    }

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set => this.RaiseAndSetIfChanged(ref _isLoading, value);
    }

    // Macro progress properties
    public decimal TotalCalories => DailyLog?.TotalCalories ?? 0;
    public decimal TotalProtein => DailyLog?.TotalProtein ?? 0;
    public decimal TotalCarbs => DailyLog?.TotalCarbohydrate ?? 0;
    public decimal TotalFat => DailyLog?.TotalFat ?? 0;

    public decimal CaloriesProgress => ActiveGoal?.Calories > 0
        ? Math.Min(100, TotalCalories / ActiveGoal.Calories * 100) : 0;
    public decimal ProteinProgress => ActiveGoal?.ProteinGrams > 0
        ? Math.Min(100, TotalProtein / ActiveGoal.ProteinGrams * 100) : 0;
    public decimal CarbsProgress => ActiveGoal?.CarbsGrams > 0
        ? Math.Min(100, TotalCarbs / ActiveGoal.CarbsGrams * 100) : 0;
    public decimal FatProgress => ActiveGoal?.FatGrams > 0
        ? Math.Min(100, TotalFat / ActiveGoal.FatGrams * 100) : 0;

    // Meal entries by type
    public ObservableCollection<MealEntry> BreakfastEntries { get; } = new();
    public ObservableCollection<MealEntry> LunchEntries { get; } = new();
    public ObservableCollection<MealEntry> DinnerEntries { get; } = new();
    public ObservableCollection<MealEntry> SnacksEntries { get; } = new();

    // Commands
    public ReactiveCommand<Unit, Unit> PreviousDayCommand { get; }
    public ReactiveCommand<Unit, Unit> NextDayCommand { get; }
    public ReactiveCommand<Unit, Unit> RefreshCommand { get; }

    public DailyLogViewModel(IDailyLogRepository dailyLogRepository, IMacroGoalRepository macroGoalRepository)
    {
        _dailyLogRepository = dailyLogRepository;
        _macroGoalRepository = macroGoalRepository;

        _selectedDate = DateOnly.FromDateTime(DateTime.Today);

        PreviousDayCommand = ReactiveCommand.Create(GoToPreviousDay);
        NextDayCommand = ReactiveCommand.Create(GoToNextDay);
        RefreshCommand = ReactiveCommand.CreateFromTask(LoadDataAsync);

        // Load data when date changes
        this.WhenAnyValue(x => x.SelectedDate)
            .Throttle(TimeSpan.FromMilliseconds(100))
            .Subscribe(async _ => await LoadDataAsync());

        // Notify property changes when DailyLog changes
        this.WhenAnyValue(x => x.DailyLog)
            .Subscribe(_ =>
            {
                this.RaisePropertyChanged(nameof(TotalCalories));
                this.RaisePropertyChanged(nameof(TotalProtein));
                this.RaisePropertyChanged(nameof(TotalCarbs));
                this.RaisePropertyChanged(nameof(TotalFat));
                this.RaisePropertyChanged(nameof(CaloriesProgress));
                this.RaisePropertyChanged(nameof(ProteinProgress));
                this.RaisePropertyChanged(nameof(CarbsProgress));
                this.RaisePropertyChanged(nameof(FatProgress));
                UpdateMealEntries();
            });
    }

    private void GoToPreviousDay()
    {
        SelectedDate = SelectedDate.AddDays(-1);
    }

    private void GoToNextDay()
    {
        SelectedDate = SelectedDate.AddDays(1);
    }

    private async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            ActiveGoal = await _macroGoalRepository.GetActiveAsync();
            DailyLog = await _dailyLogRepository.GetOrCreateAsync(SelectedDate);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void UpdateMealEntries()
    {
        BreakfastEntries.Clear();
        LunchEntries.Clear();
        DinnerEntries.Clear();
        SnacksEntries.Clear();

        if (DailyLog?.Entries == null) return;

        foreach (var entry in DailyLog.Entries)
        {
            switch (entry.MealType)
            {
                case MealType.Breakfast:
                    BreakfastEntries.Add(entry);
                    break;
                case MealType.Lunch:
                    LunchEntries.Add(entry);
                    break;
                case MealType.Dinner:
                    DinnerEntries.Add(entry);
                    break;
                case MealType.Snacks:
                    SnacksEntries.Add(entry);
                    break;
            }
        }
    }

    public async Task DeleteEntryAsync(MealEntry entry)
    {
        if (DailyLog == null) return;

        var mealEntryRepository = App.GetService<IMealEntryRepository>();
        await mealEntryRepository.DeleteAsync(entry.Id);
        await LoadDataAsync();
    }
}
