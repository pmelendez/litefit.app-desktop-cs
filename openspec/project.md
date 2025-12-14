# Project Context

## Purpose
Standalone Meal Tracker desktop application for tracking daily food intake and macronutrients (protein, carbs, fat). The application is designed to work completely offline without any cloud dependencies, providing users with a privacy-first, zero-cost solution for managing their nutrition goals.

**Core Value Propositions:**
- Complete offline functionality - no internet required
- Cross-platform native desktop app (Windows, macOS, Linux)
- Privacy-first - all data stays local
- Zero-cost - no cloud infrastructure or subscriptions
- Access to ~1M USDA foods database

## Tech Stack

### Frontend/Desktop
- **Language:** C# 12.0+ (.NET 8)
- **UI Framework:** Avalonia UI 11.0+ (cross-platform XAML)
- **Architecture:** MVVM with ReactiveUI 19.0+
- **Dependency Injection:** Microsoft.Extensions.DI

### Backend/Data
- **Database:** MySQL 8.0+ (local server, InnoDB storage)
- **Data Access:** ADO.NET with MySqlConnector 2.3+ (no ORM)
- **Pattern:** Repository pattern with direct SQL
- **Search:** MySQL FULLTEXT indexes

### Development Tools
- Visual Studio 2022 / JetBrains Rider
- MySQL Workbench (database administration)
- NuGet (package management)
- Git (version control)

## Project Conventions

### Code Style
- **Language:** C# with .NET 8 conventions
- **Naming:**
  - PascalCase for classes, methods, properties, public members
  - camelCase for private fields with `_` prefix (e.g., `_connectionString`)
  - Interface names prefixed with `I` (e.g., `IMacroGoalRepository`)
- **Files:** One class per file, file name matches class name
- **Async:** Use `async`/`await` pattern, suffix async methods with `Async`
- **Nullability:** Use nullable reference types (`?`) explicitly
- **Using statements:** Prefer `using` declarations for disposables

### Architecture Patterns
- **MVVM (Model-View-ViewModel):** Strict separation of UI and business logic
  - Views: Avalonia XAML files (`.axaml`)
  - ViewModels: ReactiveUI-based, inherit from `ViewModelBase`
  - Models: Plain C# classes for data structures
- **Repository Pattern:** Data access abstraction
  - Interface-based repositories (e.g., `IMacroGoalRepository`)
  - No ORM - direct ADO.NET/SQL for performance
  - Each repository manages its own connections
- **Dependency Injection:** Constructor injection for all dependencies
- **Direct SQL:** Parameterized queries, no ORM overhead
- **Data Flow:**
  ```
  View (XAML) → ViewModel (ReactiveUI) → Repository (ADO.NET) → MySQL
  ```

### Testing Strategy
- **Unit Tests:** Repository logic, macro calculations, business logic
- **Integration Tests:** Database operations with real MySQL instance
- **UI Tests:** Critical user flows (add meal, search food, track macros)
- **Performance Tests:** Database query performance, search latency
- **Test Framework:** xUnit or NUnit with Moq for mocking
- **Coverage:** Focus on repositories and business logic (>80% target)

### Git Workflow
- Feature branches from `main`
- Commit messages: conventional commits format
- Pull requests required for merging to `main`
- Squash commits when merging
- Tag releases with semantic versioning

## Domain Context

### Nutrition & Macronutrients
- **Macros:** Protein, Carbohydrates, Fat (measured in grams)
- **Calorie Calculation:**
  - Protein: 4 calories/gram
  - Carbs: 4 calories/gram
  - Fat: 9 calories/gram
- **Macro Goals:** User-defined daily targets for each macronutrient
- **Meal Types:** Breakfast, Lunch, Dinner, Snacks

### Database Schema
- **usda_foods:** ~1 million USDA FoodData Central records
  - Nutritional values per 100g
  - FULLTEXT search on description and brand name
- **macro_goals:** User's macro targets (one active at a time)
- **daily_logs:** One record per date for tracking
- **meal_entries:** Individual food entries linked to meals
  - References USDA foods, custom foods, or recipes
  - Caches nutritional values for historical accuracy
- **custom_foods:** User-created food items
- **recipes:** Multi-ingredient recipes with serving calculations
- **recipe_ingredients:** Ingredients for each recipe

### Data Relationships
- Each daily log has a macro goal
- Each meal entry belongs to a daily log and references exactly one food source
- Recipes contain ingredients (USDA or custom foods)
- Nutritional values are cached in meal entries to preserve history

### Performance Targets
- Food search: <100ms for queries against 1M+ records
- Add meal entry: <200ms including recalculation
- App launch: <2 seconds cold start
- UI responsiveness: 60 FPS

## Important Constraints

### Technical Constraints
- **Offline-Only:** No network connectivity required or used
- **Local Database:** MySQL must be installed and running locally
- **Single-User:** No authentication or multi-user support needed
- **No ORM:** Direct SQL via ADO.NET for performance (no Entity Framework)
- **Cross-Platform:** Must work on Windows 10+, macOS 10.15+, Linux (Ubuntu 20.04+)
- **Portable:** Preferably single-file executable or minimal installation

### Business Constraints
- **Zero-Cost:** No cloud infrastructure costs
- **Privacy-First:** All data remains on user's machine
- **Simple Setup:** Minimize installation complexity
- **No Subscriptions:** One-time setup, free to use

### Data Constraints
- **Large Dataset:** USDA database contains ~1M food records
- **Search Performance:** Full-text search must be fast despite dataset size
- **Historical Accuracy:** Cached nutritional values prevent retroactive changes
- **Data Integrity:** Foreign key constraints and CHECK constraints enforced

### Design Constraints
- **Muted Color Theme:** Calming, focused UI with soft blues, earthy tones
- **Native Desktop:** No web-based UI, pure native desktop experience
- **XAML-Based:** Avalonia UI with declarative XAML syntax

## External Dependencies

### Required Software
- **MySQL 8.0+:** Local database server (user must install separately)
  - InnoDB storage engine
  - utf8mb4 character set
  - FULLTEXT search capabilities
- **.NET 8 Runtime:** Required for running the application
  - Bundled in self-contained builds
  - Or installed separately for framework-dependent builds

### Data Sources
- **USDA FoodData Central:** One-time CSV import
  - Download from: https://fdc.nal.usda.gov/download-datasets.html
  - ~1 million food records
  - Import via Python script or SQL bulk load
  - Periodic manual updates (not automatic)

### NuGet Packages
- **MySqlConnector** (2.3+): MySQL ADO.NET driver
- **Avalonia** (11.0+): Cross-platform UI framework
- **ReactiveUI** (19.0+): MVVM framework
- **Microsoft.Extensions.DependencyInjection:** DI container
- **System.Text.Json:** Configuration and data serialization

### Development Dependencies
- Visual Studio 2022 or JetBrains Rider
- MySQL Workbench (optional, for database admin)
- .NET 8 SDK (for building)

### No External Services
- No API calls
- No cloud storage
- No authentication services
- No telemetry or analytics
- No automatic updates
