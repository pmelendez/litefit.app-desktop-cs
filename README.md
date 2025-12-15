# MealTracker

A cross-platform desktop application for tracking meals and macronutrient goals, built with .NET 8 and Avalonia UI.

## Features

- **Food Search**: Search through USDA FoodData Central database using fast full-text search (FTS5)
- **Macro Goals**: Create and manage daily macronutrient targets (protein, carbs, fat)
- **Daily Log**: Track meals by category (Breakfast, Lunch, Dinner, Snacks)
- **Progress Tracking**: Visual progress bars showing daily macro consumption vs goals
- **Offline Support**: All data stored locally in SQLite - no internet required

## Technology Stack

- **.NET 8** - Cross-platform runtime
- **Avalonia UI 11** - Cross-platform XAML UI framework
- **SQLite** - Embedded database with FTS5 full-text search
- **ReactiveUI** - MVVM framework with reactive extensions
- **Microsoft.Data.Sqlite** - ADO.NET provider for SQLite

## Project Structure

```
MealTracker/
├── src/
│   ├── MealTracker.Core/          # Core business logic
│   │   ├── Data/
│   │   │   ├── Repositories/      # Data access layer
│   │   │   ├── DatabaseConfig.cs
│   │   │   ├── DatabaseInitializer.cs
│   │   │   └── DbConnectionFactory.cs
│   │   └── Models/                # Domain models
│   └── MealTracker.Desktop/       # Avalonia UI application
│       ├── ViewModels/            # MVVM ViewModels
│       ├── Views/                 # XAML Views
│       └── Styles/                # Design system
├── database/
│   └── schema.sql                 # Database schema
└── scripts/
    ├── import_usda_csv.py         # USDA data import script
    └── setup_database.sh          # Database setup script
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Python 3.8+](https://www.python.org/downloads/) (for USDA data import)
- SQLite 3.35+ (included with .NET SDK)

## Build and Run

### Clone and Build

```bash
# Clone the repository
git clone <repository-url>
cd litefit-c#-standalone

# Build the solution
dotnet build

# Run the application
dotnet run --project src/MealTracker.Desktop
```

### Database Location

The SQLite database is automatically created on first run at:

- **Linux/macOS**: `~/.local/share/MealTracker/mealtracker.db`
- **Windows**: `%LOCALAPPDATA%\MealTracker\mealtracker.db`

## USDA Data Import

The food search feature requires importing USDA FoodData Central data.

### Download USDA Data

1. Visit [USDA FoodData Central](https://fdc.nal.usda.gov/download-datasets.html)
2. Download the "Foundation Foods" or "SR Legacy" CSV files
3. Extract the downloaded files

### Import Data

```bash
# Using the Python import script
python scripts/import_usda_csv.py \
    --food-csv /path/to/food.csv \
    --nutrient-csv /path/to/food_nutrient.csv \
    --db ~/.local/share/MealTracker/mealtracker.db

# Or use the setup script
./scripts/setup_database.sh /path/to/usda-data/
```

The import process:
1. Creates the database if it doesn't exist
2. Parses USDA food and nutrient CSV files
3. Batch-inserts records (1000 per transaction)
4. Automatically populates the FTS5 index via triggers

## Architecture

### Data Layer

The application uses a repository pattern with direct ADO.NET SQL for optimal performance:

- **FoodSearchRepository**: FTS5 full-text search on food descriptions
- **MacroGoalRepository**: CRUD operations for macro goals
- **DailyLogRepository**: Daily log management with meal entries
- **MealEntryRepository**: Individual meal entry operations

### MVVM Architecture

Built with ReactiveUI for reactive data binding:

- **ViewModelBase**: Base class with `ReactiveObject` and `IActivatableViewModel`
- **ViewLocator**: Automatic view resolution for ViewModels
- **Dependency Injection**: `Microsoft.Extensions.DependencyInjection` for service management

### Design System

Consistent UI styling with XAML resource dictionaries:

- **MutedColors.axaml**: Muted color palette for a calm UI
- **Typography.axaml**: Font sizes and text styles
- **Spacing.axaml**: Consistent margins and padding
- **ButtonStyles.axaml**: Primary, Secondary, Ghost, Danger button variants

## Configuration

The application uses OS-specific paths for data storage:

```csharp
// Connection string resolution
DatabaseConfig.GetConnectionString()  // Returns SQLite connection string

// Example: Data Source=/home/user/.local/share/MealTracker/mealtracker.db
```

## Development

### Adding New Features

1. **Models**: Add domain models in `MealTracker.Core/Models/`
2. **Repository**: Create interface and implementation in `Data/Repositories/`
3. **ViewModel**: Create ViewModel in `MealTracker.Desktop/ViewModels/`
4. **View**: Create XAML view in `MealTracker.Desktop/Views/`
5. **Register**: Add services in `App.axaml.cs` `ConfigureServices()`

### Running Tests

```bash
dotnet test
```

## License

MIT License - See LICENSE file for details.
