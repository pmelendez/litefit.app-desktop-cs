# Design: MVP Meal Tracking

## Context

This is a greenfield desktop application for offline meal tracking. The application must work completely offline, store all data locally in SQLite, and provide fast search against ~1M USDA food records. The target platforms are Windows 10+, macOS 10.15+, and Linux (Ubuntu 20.04+).

**Constraints:**
- No network connectivity required
- Single-user, no authentication
- Cross-platform via Avalonia UI
- No ORM - direct ADO.NET for performance
- Embedded SQLite database

## Goals / Non-Goals

**Goals:**
- Deliver a functional meal tracking application
- Fast food search (<100ms against 1M records)
- Clean MVVM architecture with testable code
- Responsive UI (60 FPS)
- Simple deployment (single executable + database file)

**Non-Goals:**
- Cloud sync or multi-device support
- Multi-user or authentication
- Mobile support
- Automatic USDA database updates
- Plugin/extension system

## Decisions

### 1. Project Structure

**Decision:** Two-project solution with shared core library.

```
MealTracker/
├── src/
│   ├── MealTracker.Core/      # Models, repositories, business logic
│   └── MealTracker.Desktop/   # Avalonia UI, views, view models
└── database/
    └── schema.sql             # SQLite schema
```

**Rationale:** Separating core logic from UI enables future reuse (e.g., CLI tool, mobile app) and simplifies testing. The core library has no UI dependencies.

### 2. Database Location

**Decision:** Store database in user's application data directory.

- Windows: `%APPDATA%\MealTracker\mealtracker.db`
- macOS: `~/Library/Application Support/MealTracker/mealtracker.db`
- Linux: `~/.local/share/MealTracker/mealtracker.db`

**Rationale:** Standard OS-specific locations for user data. Survives app reinstalls and is easily backed up.

### 3. Connection Management

**Decision:** Create new connections per repository operation, enable WAL mode and foreign keys.

```csharp
public async Task<T> ExecuteAsync<T>(Func<SqliteConnection, Task<T>> operation)
{
    using var connection = new SqliteConnection(_connectionString);
    await connection.OpenAsync();

    // Enable foreign keys (disabled by default in SQLite)
    using var pragmaCmd = connection.CreateCommand();
    pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
    await pragmaCmd.ExecuteNonQueryAsync();

    return await operation(connection);
}
```

**Rationale:** SQLite handles connection pooling internally. Creating connections per operation is simple and avoids connection state issues. WAL mode improves concurrent read performance.

### 4. Full-Text Search Strategy

**Decision:** Use FTS5 virtual tables with content sync triggers.

```sql
CREATE VIRTUAL TABLE usda_foods_fts USING fts5(
    description,
    brand_name,
    content='usda_foods',
    content_rowid='fdc_id'
);
```

**Rationale:** FTS5 provides fast full-text search with ranking. Content tables avoid data duplication while triggers keep the index in sync.

### 5. MVVM Implementation

**Decision:** Use ReactiveUI with `ViewModelBase` base class.

```csharp
public class ViewModelBase : ReactiveObject, IActivatableViewModel
{
    public ViewModelActivator Activator { get; } = new();
}
```

**Rationale:** ReactiveUI provides robust reactive patterns, command handling, and Avalonia integration. The activator pattern enables proper lifecycle management.

### 6. Dependency Injection

**Decision:** Microsoft.Extensions.DependencyInjection with constructor injection.

```csharp
services.AddSingleton<IFoodSearchRepository, FoodSearchRepository>();
services.AddTransient<DailyLogViewModel>();
```

**Rationale:** Standard .NET DI container. Repositories as singletons (stateless), ViewModels as transient (per-view instance).

### 7. Nutritional Value Caching

**Decision:** Cache nutritional values in meal_entries at insert time.

```sql
INSERT INTO meal_entries (..., calories, protein, carbohydrate, total_fat, ...)
VALUES (..., @calories, @protein, @carbs, @fat, ...);
```

**Rationale:** If USDA data is updated or corrected, historical logs should reflect what was actually tracked at the time. Caching preserves historical accuracy.

### 8. Design System

**Decision:** AXAML resource dictionaries with muted color palette.

```xml
<!-- Styles/MutedColors.axaml -->
<Color x:Key="PrimaryColor">#87A6B7</Color>
<Color x:Key="SuccessColor">#99B5A0</Color>
<Color x:Key="ErrorColor">#C79994</Color>
```

**Rationale:** Centralized styles enable consistent theming. Muted colors provide a calming, focused experience for daily use.

## Risks / Trade-offs

| Risk | Impact | Mitigation |
|------|--------|------------|
| Large USDA import takes too long | Poor first-run experience | Batch inserts, progress indicator, run in background |
| FTS5 index corrupts | Search fails | Rebuild trigger, PRAGMA integrity_check on startup |
| SQLite file locked by external tool | App can't write | Informative error message, retry logic |
| Cross-platform UI inconsistencies | Visual bugs on some platforms | Test on all 3 platforms before release |

## Data Flow

```
User Action → View (XAML)
    ↓
Command → ViewModel (ReactiveUI)
    ↓
Async Call → Repository (ADO.NET)
    ↓
SQL Query → SQLite (FTS5)
    ↓
Data → ViewModel → Observable Property → View
```

## Open Questions

1. **USDA Data Distribution:** Should we include a pre-populated database file or require users to download and import?
   - *Recommendation:* Require import for MVP to reduce distribution size. Pre-populated database can be a post-MVP enhancement.

2. **Decimal Precision:** Should we use `decimal` or `double` for nutritional values?
   - *Recommendation:* Use `decimal` in C# for accuracy, `REAL` in SQLite (which stores as double). Precision loss is acceptable for nutrition tracking.
