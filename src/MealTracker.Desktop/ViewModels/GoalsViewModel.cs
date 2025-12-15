using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using MealTracker.Core.Data.Repositories;
using MealTracker.Core.Models;
using ReactiveUI;

namespace MealTracker.Desktop.ViewModels;

public class GoalsViewModel : ViewModelBase
{
    private readonly IMacroGoalRepository _macroGoalRepository;

    public ObservableCollection<MacroGoal> Goals { get; } = new();

    private MacroGoal? _selectedGoal;
    public MacroGoal? SelectedGoal
    {
        get => _selectedGoal;
        set => this.RaiseAndSetIfChanged(ref _selectedGoal, value);
    }

    private bool _isEditing;
    public bool IsEditing
    {
        get => _isEditing;
        set => this.RaiseAndSetIfChanged(ref _isEditing, value);
    }

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set => this.RaiseAndSetIfChanged(ref _isLoading, value);
    }

    // Edit form fields
    private string _editName = string.Empty;
    public string EditName
    {
        get => _editName;
        set => this.RaiseAndSetIfChanged(ref _editName, value);
    }

    private decimal _editProtein;
    public decimal EditProtein
    {
        get => _editProtein;
        set => this.RaiseAndSetIfChanged(ref _editProtein, value);
    }

    private decimal _editCarbs;
    public decimal EditCarbs
    {
        get => _editCarbs;
        set => this.RaiseAndSetIfChanged(ref _editCarbs, value);
    }

    private decimal _editFat;
    public decimal EditFat
    {
        get => _editFat;
        set => this.RaiseAndSetIfChanged(ref _editFat, value);
    }

    public int EditCalories => (int)((EditProtein * 4) + (EditCarbs * 4) + (EditFat * 9));

    // Commands
    public ReactiveCommand<Unit, Unit> RefreshCommand { get; }
    public ReactiveCommand<Unit, Unit> CreateNewCommand { get; }
    public ReactiveCommand<MacroGoal, Unit> EditCommand { get; }
    public ReactiveCommand<MacroGoal, Unit> DeleteCommand { get; }
    public ReactiveCommand<MacroGoal, Unit> SetActiveCommand { get; }
    public ReactiveCommand<Unit, Unit> SaveCommand { get; }
    public ReactiveCommand<Unit, Unit> CancelCommand { get; }

    public GoalsViewModel(IMacroGoalRepository macroGoalRepository)
    {
        _macroGoalRepository = macroGoalRepository;

        RefreshCommand = ReactiveCommand.CreateFromTask(LoadGoalsAsync);
        CreateNewCommand = ReactiveCommand.Create(StartCreateNew);
        EditCommand = ReactiveCommand.Create<MacroGoal>(StartEdit);
        DeleteCommand = ReactiveCommand.CreateFromTask<MacroGoal>(DeleteGoalAsync);
        SetActiveCommand = ReactiveCommand.CreateFromTask<MacroGoal>(SetActiveAsync);
        SaveCommand = ReactiveCommand.CreateFromTask(SaveGoalAsync);
        CancelCommand = ReactiveCommand.Create(CancelEdit);

        // Update calculated calories when macros change
        this.WhenAnyValue(x => x.EditProtein, x => x.EditCarbs, x => x.EditFat)
            .Subscribe(_ => this.RaisePropertyChanged(nameof(EditCalories)));

    }

    private async Task LoadGoalsAsync()
    {
        IsLoading = true;
        try
        {
            Goals.Clear();
            var goals = await _macroGoalRepository.GetAllAsync();
            foreach (var goal in goals)
            {
                Goals.Add(goal);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void StartCreateNew()
    {
        SelectedGoal = null;
        EditName = "New Goal";
        EditProtein = 150;
        EditCarbs = 200;
        EditFat = 65;
        IsEditing = true;
    }

    private void StartEdit(MacroGoal goal)
    {
        SelectedGoal = goal;
        EditName = goal.Name;
        EditProtein = goal.ProteinGrams;
        EditCarbs = goal.CarbsGrams;
        EditFat = goal.FatGrams;
        IsEditing = true;
    }

    private async Task SaveGoalAsync()
    {
        if (string.IsNullOrWhiteSpace(EditName)) return;

        if (SelectedGoal == null)
        {
            // Create new
            var newGoal = new MacroGoal
            {
                Name = EditName,
                ProteinGrams = EditProtein,
                CarbsGrams = EditCarbs,
                FatGrams = EditFat
            };
            await _macroGoalRepository.CreateAsync(newGoal);
        }
        else
        {
            // Update existing
            SelectedGoal.Name = EditName;
            SelectedGoal.ProteinGrams = EditProtein;
            SelectedGoal.CarbsGrams = EditCarbs;
            SelectedGoal.FatGrams = EditFat;
            await _macroGoalRepository.UpdateAsync(SelectedGoal);
        }

        IsEditing = false;
        await LoadGoalsAsync();
    }

    private void CancelEdit()
    {
        IsEditing = false;
        SelectedGoal = null;
    }

    private async Task DeleteGoalAsync(MacroGoal goal)
    {
        await _macroGoalRepository.DeleteAsync(goal.Id);
        await LoadGoalsAsync();
    }

    private async Task SetActiveAsync(MacroGoal goal)
    {
        await _macroGoalRepository.SetActiveAsync(goal.Id);
        await LoadGoalsAsync();
    }
}
