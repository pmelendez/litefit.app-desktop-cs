using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using MealTracker.Core.Data.Repositories;
using MealTracker.Core.Models;
using ReactiveUI;

namespace MealTracker.Desktop.ViewModels;

public class FoodSearchViewModel : ViewModelBase
{
    private readonly IFoodSearchRepository _foodSearchRepository;
    private readonly IDailyLogRepository _dailyLogRepository;
    private readonly IMealEntryRepository _mealEntryRepository;

    private string _searchQuery = string.Empty;
    public string SearchQuery
    {
        get => _searchQuery;
        set => this.RaiseAndSetIfChanged(ref _searchQuery, value);
    }

    private bool _isSearching;
    public bool IsSearching
    {
        get => _isSearching;
        set => this.RaiseAndSetIfChanged(ref _isSearching, value);
    }

    private USDAFood? _selectedFood;
    public USDAFood? SelectedFood
    {
        get => _selectedFood;
        set => this.RaiseAndSetIfChanged(ref _selectedFood, value);
    }

    private bool _isAddingMeal;
    public bool IsAddingMeal
    {
        get => _isAddingMeal;
        set => this.RaiseAndSetIfChanged(ref _isAddingMeal, value);
    }

    // Add meal dialog fields
    private decimal _quantity = 100;
    public decimal Quantity
    {
        get => _quantity;
        set => this.RaiseAndSetIfChanged(ref _quantity, value);
    }

    private string _unit = "g";
    public string Unit
    {
        get => _unit;
        set => this.RaiseAndSetIfChanged(ref _unit, value);
    }

    private MealType _selectedMealType;
    public MealType SelectedMealType
    {
        get => _selectedMealType;
        set => this.RaiseAndSetIfChanged(ref _selectedMealType, value);
    }

    // Calculated nutrition for current quantity
    public decimal CalculatedCalories => SelectedFood?.CalculateForGrams(Quantity).Calories ?? 0;
    public decimal CalculatedProtein => SelectedFood?.CalculateForGrams(Quantity).Protein ?? 0;
    public decimal CalculatedCarbs => SelectedFood?.CalculateForGrams(Quantity).Carbohydrate ?? 0;
    public decimal CalculatedFat => SelectedFood?.CalculateForGrams(Quantity).TotalFat ?? 0;

    public ObservableCollection<USDAFood> SearchResults { get; } = new();

    // Commands
    public ReactiveCommand<Unit, Unit> SearchCommand { get; }
    public ReactiveCommand<USDAFood, Unit> SelectFoodCommand { get; }
    public ReactiveCommand<Unit, Unit> AddMealCommand { get; }
    public ReactiveCommand<Unit, Unit> CancelAddCommand { get; }

    public FoodSearchViewModel(
        IFoodSearchRepository foodSearchRepository,
        IDailyLogRepository dailyLogRepository,
        IMealEntryRepository mealEntryRepository)
    {
        _foodSearchRepository = foodSearchRepository;
        _dailyLogRepository = dailyLogRepository;
        _mealEntryRepository = mealEntryRepository;

        _selectedMealType = MealTypeExtensions.GetDefaultForCurrentTime();

        SearchCommand = ReactiveCommand.CreateFromTask(SearchAsync);
        SelectFoodCommand = ReactiveCommand.Create<USDAFood>(SelectFood);
        AddMealCommand = ReactiveCommand.CreateFromTask(AddMealAsync);
        CancelAddCommand = ReactiveCommand.Create(CancelAdd);

        // Debounced search on query change
        this.WhenAnyValue(x => x.SearchQuery)
            .Throttle(TimeSpan.FromMilliseconds(300))
            .Where(query => !string.IsNullOrWhiteSpace(query) && query.Length >= 2)
            .Subscribe(async _ => await SearchAsync());

        // Update calculated values when quantity or selected food changes
        this.WhenAnyValue(x => x.Quantity, x => x.SelectedFood)
            .Subscribe(_ =>
            {
                this.RaisePropertyChanged(nameof(CalculatedCalories));
                this.RaisePropertyChanged(nameof(CalculatedProtein));
                this.RaisePropertyChanged(nameof(CalculatedCarbs));
                this.RaisePropertyChanged(nameof(CalculatedFat));
            });
    }

    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery) || SearchQuery.Length < 2)
        {
            SearchResults.Clear();
            return;
        }

        IsSearching = true;
        try
        {
            SearchResults.Clear();
            var results = await _foodSearchRepository.SearchAsync(SearchQuery);
            foreach (var food in results)
            {
                SearchResults.Add(food);
            }
        }
        finally
        {
            IsSearching = false;
        }
    }

    private void SelectFood(USDAFood food)
    {
        SelectedFood = food;
        Quantity = food.ServingSize ?? 100;
        Unit = food.ServingSizeUnit ?? "g";
        SelectedMealType = MealTypeExtensions.GetDefaultForCurrentTime();
        IsAddingMeal = true;
    }

    private async Task AddMealAsync()
    {
        if (SelectedFood == null) return;

        // Get or create today's log
        var today = DateOnly.FromDateTime(DateTime.Today);
        var dailyLog = await _dailyLogRepository.GetOrCreateAsync(today);

        // Create meal entry
        var entry = MealEntry.FromUSDAFood(
            SelectedFood,
            dailyLog.Id,
            SelectedMealType,
            Quantity,
            Unit,
            Quantity); // Assuming quantity is in grams for simplicity

        await _mealEntryRepository.CreateAsync(entry);

        // Reset state
        IsAddingMeal = false;
        SelectedFood = null;
        SearchQuery = string.Empty;
        SearchResults.Clear();
    }

    private void CancelAdd()
    {
        IsAddingMeal = false;
        SelectedFood = null;
    }
}
