# Tasks: MVP Meal Tracking

## 1. Project Setup

- [ ] 1.1 Create .NET 8 solution with `MealTracker.sln`
- [ ] 1.2 Create `MealTracker.Core` class library project
- [ ] 1.3 Create `MealTracker.Desktop` Avalonia application project
- [ ] 1.4 Add NuGet packages: Microsoft.Data.Sqlite, Avalonia, ReactiveUI, Microsoft.Extensions.DI
- [ ] 1.5 Configure project structure with folders: Models, Data, ViewModels, Views, Styles

## 2. Database Schema

- [ ] 2.1 Create `database/schema.sql` with all table definitions
- [ ] 2.2 Create FTS5 virtual tables and sync triggers
- [ ] 2.3 Create `DatabaseConfig` class for connection string resolution
- [ ] 2.4 Create `DatabaseInitializer` to run schema on first launch
- [ ] 2.5 Implement WAL mode and foreign key pragma setup

## 3. Core Models

- [ ] 3.1 Create `USDAFood` model with all nutritional properties
- [ ] 3.2 Create `MacroGoal` model with calculated calories property
- [ ] 3.3 Create `DailyLog` model with date and goal reference
- [ ] 3.4 Create `MealEntry` model with cached nutritional values
- [ ] 3.5 Create `MealType` enum (Breakfast, Lunch, Dinner, Snacks)

## 4. Repository Layer

- [ ] 4.1 Create `IFoodSearchRepository` interface and implementation
- [ ] 4.2 Create `IMacroGoalRepository` interface and implementation
- [ ] 4.3 Create `IDailyLogRepository` interface and implementation
- [ ] 4.4 Create `IMealEntryRepository` interface and implementation
- [ ] 4.5 Implement FTS5 search query in `FoodSearchRepository`

## 5. USDA Data Import

- [ ] 5.1 Create Python import script `scripts/import_usda_csv.py`
- [ ] 5.2 Implement batch insert with progress reporting
- [ ] 5.3 Create shell script `scripts/setup_database.sh`
- [ ] 5.4 Test import with sample USDA data
- [ ] 5.5 Document import process in README

## 6. Design System

- [ ] 6.1 Create `Styles/MutedColors.axaml` with color palette
- [ ] 6.2 Create `Styles/Typography.axaml` with font styles
- [ ] 6.3 Create `Styles/Spacing.axaml` with margin/padding values
- [ ] 6.4 Create `Styles/ButtonStyles.axaml` for button variants
- [ ] 6.5 Create `App.axaml` with merged resource dictionaries

## 7. MVVM Infrastructure

- [ ] 7.1 Create `ViewModelBase` class with ReactiveUI
- [ ] 7.2 Create `ViewLocator` for view resolution
- [ ] 7.3 Configure dependency injection in `App.axaml.cs`
- [ ] 7.4 Create `MainWindowViewModel` with navigation
- [ ] 7.5 Create `MainWindow.axaml` shell with navigation frame

## 8. Food Search Feature

- [ ] 8.1 Create `FoodSearchViewModel` with search command
- [ ] 8.2 Implement search debouncing (300ms delay)
- [ ] 8.3 Create `FoodSearchView.axaml` with search box and results list
- [ ] 8.4 Create `FoodCard` control for search result display
- [ ] 8.5 Add loading indicator during search

## 9. Macro Goals Feature

- [ ] 9.1 Create `GoalsViewModel` with CRUD commands
- [ ] 9.2 Create `GoalsView.axaml` with goal list
- [ ] 9.3 Create `EditGoalView.axaml` dialog for create/edit
- [ ] 9.4 Implement active goal selection with transaction
- [ ] 9.5 Add validation for goal input fields

## 10. Daily Log Feature

- [ ] 10.1 Create `DailyLogViewModel` with meal sections
- [ ] 10.2 Create `DailyLogView.axaml` with meal groups
- [ ] 10.3 Create `MacroProgressView.axaml` with progress bars
- [ ] 10.4 Implement date navigation (prev/next/picker)
- [ ] 10.5 Create `MealSectionView.axaml` for grouped entries

## 11. Meal Entry Feature

- [ ] 11.1 Create `AddMealViewModel` with quantity and unit input
- [ ] 11.2 Create `AddMealDialog.axaml` for entry creation
- [ ] 11.3 Implement nutritional value calculation
- [ ] 11.4 Create `MealCard` control for entry display
- [ ] 11.5 Add edit and delete functionality for entries

## 12. Integration and Polish

- [ ] 12.1 Wire up navigation between views
- [ ] 12.2 Add empty state displays for no data scenarios
- [ ] 12.3 Implement error handling with user-friendly messages
- [ ] 12.4 Add loading states for async operations
- [ ] 12.5 Test end-to-end user flows on Windows

## 13. Documentation

- [ ] 13.1 Create README.md with project overview
- [ ] 13.2 Document build and run instructions
- [ ] 13.3 Document USDA data import process
- [ ] 13.4 Add architecture overview diagram
- [ ] 13.5 Create CHANGELOG.md for version tracking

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

- [ ] Application launches in <2 seconds
- [ ] Food search returns results in <100ms
- [ ] All CRUD operations for goals work correctly
- [ ] Daily log shows correct macro totals
- [ ] Meal entries can be added, edited, and deleted
- [ ] Date navigation works correctly
- [ ] UI renders at 60 FPS with smooth scrolling
