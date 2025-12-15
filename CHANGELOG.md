# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.1.0] - 2024-12-15

### Added

#### Core Features
- Food search with USDA FoodData Central integration
- Full-text search using SQLite FTS5 for fast food lookups
- Macro goal management (create, edit, delete, set active)
- Daily log tracking with meal categories (Breakfast, Lunch, Dinner, Snacks)
- Meal entry creation with quantity and unit specification
- Visual macro progress tracking with progress bars

#### Technical Foundation
- .NET 8 cross-platform solution structure
- Avalonia UI 11 for desktop application
- SQLite database with embedded schema initialization
- ReactiveUI MVVM architecture
- Repository pattern for data access
- Microsoft.Extensions.DependencyInjection for IoC

#### UI/UX
- Muted color palette design system
- Typography and spacing standards
- Primary, Secondary, Ghost, and Danger button styles
- Date navigation for daily logs
- Empty state displays

#### Data Import
- Python script for USDA CSV data import
- Batch insert with progress reporting
- Automatic FTS5 index population via triggers

### Database Schema
- `usda_foods` - USDA FoodData Central records
- `usda_foods_fts` - FTS5 virtual table for search
- `macro_goals` - User macronutrient targets
- `daily_logs` - Daily tracking records
- `meal_entries` - Individual meal entries
- `custom_foods` - User-created food items
- `recipes` - Multi-ingredient recipes
- `recipe_ingredients` - Recipe ingredient list

## [Unreleased]

### Planned
- Recipe creation and management
- Custom food creation
- Data export functionality
- Statistics and trends view
- macOS and Windows native builds
