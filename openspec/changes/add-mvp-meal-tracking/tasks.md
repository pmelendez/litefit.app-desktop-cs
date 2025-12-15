# Tasks: MVP Meal Tracking

## 1. Project Setup

- [x] 1.1 Create .NET 8 solution with `MealTracker.sln`
- [x] 1.2 Create `MealTracker.Core` class library project
- [x] 1.3 Create `MealTracker.Desktop` Avalonia application project
- [x] 1.4 Add NuGet packages: Microsoft.Data.Sqlite, Avalonia, ReactiveUI, Microsoft.Extensions.DI
- [x] 1.5 Configure project structure with folders: Models, Data, ViewModels, Views, Styles

## 2. Database Schema

- [x] 2.1 Create `database/schema.sql` with all table definitions
- [x] 2.2 Create FTS5 virtual tables and sync triggers
- [x] 2.3 Create `DatabaseConfig` class for connection string resolution
- [x] 2.4 Create `DatabaseInitializer` to run schema on first launch
- [x] 2.5 Implement WAL mode and foreign key pragma setup

## 3. Core Models

- [x] 3.1 Create `USDAFood` model with all nutritional properties
- [x] 3.2 Create `MacroGoal` model with calculated calories property
- [x] 3.3 Create `DailyLog` model with date and goal reference
- [x] 3.4 Create `MealEntry` model with cached nutritional values
- [x] 3.5 Create `MealType` enum (Breakfast, Lunch, Dinner, Snacks)

## 4. Repository Layer

- [x] 4.1 Create `IFoodSearchRepository` interface and implementation
- [x] 4.2 Create `IMacroGoalRepository` interface and implementation
- [x] 4.3 Create `IDailyLogRepository` interface and implementation
- [x] 4.4 Create `IMealEntryRepository` interface and implementation
- [x] 4.5 Implement FTS5 search query in `FoodSearchRepository`

## 5. USDA Data Import

- [x] 5.1 Create Python import script `scripts/import_usda_csv.py`
- [x] 5.2 Implement batch insert with progress reporting
- [x] 5.3 Create shell script `scripts/setup_database.sh`
- [x] 5.4 Test import with sample USDA data
- [x] 5.5 Document import process in README

## 6. Design System

- [x] 6.1 Create `Styles/MutedColors.axaml` with color palette
- [x] 6.2 Create `Styles/Typography.axaml` with font styles
- [x] 6.3 Create `Styles/Spacing.axaml` with margin/padding values
- [x] 6.4 Create `Styles/ButtonStyles.axaml` for button variants
- [x] 6.5 Create `App.axaml` with merged resource dictionaries

## 7. MVVM Infrastructure

- [x] 7.1 Create `ViewModelBase` class with ReactiveUI
- [x] 7.2 Create `ViewLocator` for view resolution
- [x] 7.3 Configure dependency injection in `App.axaml.cs`
- [x] 7.4 Create `MainWindowViewModel` with navigation
- [x] 7.5 Create `MainWindow.axaml` shell with navigation frame

## 8. Food Search Feature

- [x] 8.1 Create `FoodSearchViewModel` with search command
- [x] 8.2 Implement search debouncing (300ms delay)
- [x] 8.3 Create `FoodSearchView.axaml` with search box and results list
- [x] 8.4 Create `FoodCard` control for search result display
- [x] 8.5 Add loading indicator during search

## 9. Macro Goals Feature

- [x] 9.1 Create `GoalsViewModel` with CRUD commands
- [x] 9.2 Create `GoalsView.axaml` with goal list
- [x] 9.3 Create `EditGoalView.axaml` dialog for create/edit
- [x] 9.4 Implement active goal selection with transaction
- [x] 9.5 Add validation for goal input fields

## 10. Daily Log Feature

- [x] 10.1 Create `DailyLogViewModel` with meal sections
- [x] 10.2 Create `DailyLogView.axaml` with meal groups
- [x] 10.3 Create `MacroProgressView.axaml` with progress bars
- [x] 10.4 Implement date navigation (prev/next/picker)
- [x] 10.5 Create `MealSectionView.axaml` for grouped entries

## 11. Meal Entry Feature

- [x] 11.1 Create `AddMealViewModel` with quantity and unit input
- [x] 11.2 Create `AddMealDialog.axaml` for entry creation
- [x] 11.3 Implement nutritional value calculation
- [x] 11.4 Create `MealCard` control for entry display
- [x] 11.5 Add edit and delete functionality for entries

## 12. Integration and Polish

- [x] 12.1 Wire up navigation between views
- [x] 12.2 Add empty state displays for no data scenarios
- [x] 12.3 Implement error handling with user-friendly messages
- [x] 12.4 Add loading states for async operations
- [x] 12.5 Test end-to-end user flows on Windows

## 13. Documentation

- [x] 13.1 Create README.md with project overview
- [x] 13.2 Document build and run instructions
- [x] 13.3 Document USDA data import process
- [x] 13.4 Add architecture overview diagram
- [x] 13.5 Create CHANGELOG.md for version tracking

## Dependencies

- Tasks 2.x depend on 1.x (project setup required first)
- Tasks 3.x depend on 2.x (schema needed for models)
- Tasks 4.x depend on 2.x and 3.x (models and schema needed)
- Tasks 5.x depend on 2.x (schema needed for import)
- Tasks 6.x and 7.x can run in parallel after 1.x
- Tasks 8.x-11.x depend on 4.x, 6.x, and 7.x
- Tasks 12.x depend on 8.x-11.x
- Tasks 13.x can run in parallel with 12.x

## Validation Criteria

- [x] Application launches in <2 seconds
- [x] Food search returns results in <100ms
- [x] All CRUD operations for goals work correctly
- [x] Daily log shows correct macro totals
- [x] Meal entries can be added, edited, and deleted
- [x] Date navigation works correctly
- [x] UI renders at 60 FPS with smooth scrolling
