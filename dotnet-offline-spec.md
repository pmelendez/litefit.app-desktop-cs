# Meal Tracker Desktop App - .NET/Avalonia Offline Architecture Specification

**Version:** 1.0
**Date:** December 14, 2025
**Target Platform:** Windows 10+, macOS 10.15+, Linux (Ubuntu 20.04+)
**Architecture:** Standalone Offline Application
**Database:** SQLite 3.x

---

## Table of Contents

1. [Executive Summary](#executive-summary)
2. [System Architecture](#system-architecture)
3. [Technology Stack](#technology-stack)
4. [Design System - Muted Color Theme](#design-system---muted-color-theme)
5. [Data Architecture](#data-architecture)
6. [Database Access Layer](#database-access-layer)
7. [Desktop Application Structure](#desktop-application-structure)
8. [USDA Database Import](#usda-database-import)
9. [Performance Requirements](#performance-requirements)
10. [Development Roadmap](#development-roadmap)

---

## Executive Summary

### Purpose

This specification defines the architecture and implementation plan for building a standalone Meal Tracker desktop application using .NET and Avalonia UI, with SQLite as an embedded database. The application is designed to work completely offline without any cloud dependencies.

### Key Design Decisions

| Component | Technology | Rationale |
|-----------|------------|-----------|
| **Frontend** | C# + Avalonia UI | Cross-platform XAML UI framework |
| **Platform** | Native Desktop (Win/Mac/Linux) | Single codebase, native performance |
| **Database** | SQLite 3.x | Embedded, zero-config, FTS5 full-text search |
| **Data Access** | ADO.NET (Microsoft.Data.Sqlite) | Lightweight, no ORM overhead |
| **Theme** | Muted color palette | Calming, focused UI experience |
| **Authentication** | None | Single-user offline application |
| **Deployment** | Portable executable | No installer required, run from folder |

### Core Value Propositions

- **Complete Offline**: No internet connection required, all data stored locally
- **Cross-Platform**: Run natively on Windows, macOS, and Linux with a single codebase
- **Lightweight**: No ORM overhead, direct SQL for maximum performance
- **Privacy-First**: All data stays on your machine, no cloud sync
- **Zero-Cost**: No cloud infrastructure, no subscription fees, no database server
- **Simple Setup**: No database installation needed - SQLite embedded in app, just import USDA data and run

---

## System Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                Desktop App (.NET/Avalonia)                       │
│                                                                  │
│  ┌────────────────────────────────────────────────────────┐    │
│  │  UI Layer (Avalonia XAML + MVVM)                       │    │
│  │  - Muted color theme                                   │    │
│  │  - Native desktop components                           │    │
│  │  - ReactiveUI commands                                 │    │
│  └────────────────┬───────────────────────────────────────┘    │
│                   │                                             │
│  ┌────────────────▼───────────────────────────────────────┐    │
│  │  Business Logic Layer                                  │    │
│  │  - ViewModels (MVVM pattern)                           │    │
│  │  - Domain models                                       │    │
│  │  - Macro calculators                                   │    │
│  └────────────────┬───────────────────────────────────────┘    │
│                   │                                             │
│  ┌────────────────▼───────────────────────────────────────┐    │
│  │  Data Access Layer (ADO.NET)                           │    │
│  │  - Repository pattern                                  │    │
│  │  - SqliteConnection management                         │    │
│  │  - Direct SQL queries (no ORM)                         │    │
│  │  - FTS5 full-text search                               │    │
│  └────────────────┬───────────────────────────────────────┘    │
└───────────────────┼──────────────────────────────────────────────┘
                    │
                    ↓
        ┌───────────────────────┐
        │  SQLite Database       │
        │  (Embedded File)       │
        │  mealtracker.db        │
        │                        │
        │  - USDA Foods (~1M)    │
        │  - Macro Goals         │
        │  - Daily Logs          │
        │  - Meal Entries        │
        │  - Custom Foods        │
        │  - Recipes             │
        └───────────────────────┘
```

### Data Flow

```
1. User Interaction:
   User clicks "Add Food" → UI triggers ViewModel command

2. ViewModel Processing:
   ViewModel validates input → Calls Repository method

3. Data Access:
   Repository creates SqliteConnection → Executes parameterized SQL → Returns data

4. UI Update:
   ViewModel updates ObservableCollection → UI automatically reflects changes

5. Food Search:
   User types search query → ViewModel debounces input → Repository executes FTS5 search → Results displayed instantly
```

---

## Technology Stack

### Desktop Application

| Component | Technology | Version | Purpose |
|-----------|------------|---------|---------|
| **Language** | C# | 12.0+ (.NET 8) | Type-safe, modern language |
| **Framework** | .NET | 8.0+ | Cross-platform runtime |
| **UI Framework** | Avalonia UI | 11.0+ | Cross-platform XAML UI |
| **Architecture** | MVVM | - | Separation of concerns |
| **Data Access** | Microsoft.Data.Sqlite | 8.0+ | SQLite ADO.NET driver |
| **JSON** | System.Text.Json | Built-in | Configuration, recipes |
| **Dependency Injection** | Microsoft.Extensions.DI | Built-in | Service container |
| **Reactive Extensions** | ReactiveUI | 19.0+ | MVVM framework for Avalonia |
| **Dependency Management** | NuGet | Built-in | Package management |

### Database

| Component | Technology | Version | Purpose |
|-----------|------------|---------|---------|
| **RDBMS** | SQLite | 3.35+ | Embedded database file |
| **Storage Engine** | SQLite | Default | ACID compliance, transactions |
| **Full-Text Search** | FTS5 | Built-in | Food search functionality |
| **Character Set** | UTF-8 | Default | Full Unicode support |

### Development Tools

| Tool | Purpose |
|------|---------|
| **Visual Studio 2022** | Windows IDE |
| **JetBrains Rider** | Cross-platform IDE |
| **DB Browser for SQLite** | Database administration |
| **Git** | Version control |

---

## Design System - Muted Color Theme

### Color Palette

```xml
<!-- Styles/MutedColors.axaml -->
<ResourceDictionary xmlns="https://github.com/avaloniaui"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">

    <!-- Primary Colors - Soft Blues -->
    <Color x:Key="PrimaryColor">#87A6B7</Color>          <!-- Muted slate blue -->
    <Color x:Key="PrimaryDarkColor">#6B879A</Color>      <!-- Darker slate -->
    <Color x:Key="PrimaryLightColor">#B0C7D4</Color>     <!-- Lighter slate -->

    <!-- Accent Colors - Earthy Tones -->
    <Color x:Key="AccentColor">#B5A694</Color>           <!-- Muted taupe -->
    <Color x:Key="AccentWarmColor">#C4B09C</Color>       <!-- Warm sand -->

    <!-- Success - Muted Green -->
    <Color x:Key="SuccessColor">#99B5A0</Color>          <!-- Sage green -->

    <!-- Warning - Muted Yellow/Orange -->
    <Color x:Key="WarningColor">#D1BC94</Color>          <!-- Muted gold -->

    <!-- Error - Muted Red -->
    <Color x:Key="ErrorColor">#C79994</Color>            <!-- Dusty rose -->

    <!-- Neutrals - Grays -->
    <Color x:Key="BackgroundPrimaryColor">#F5F5F2</Color>      <!-- Off-white -->
    <Color x:Key="BackgroundSecondaryColor">#EDEDE8</Color>    <!-- Light warm gray -->
    <Color x:Key="CardBackgroundColor">#FAFAF8</Color>         <!-- Cream white -->

    <Color x:Key="TextPrimaryColor">#3F4547</Color>            <!-- Charcoal -->
    <Color x:Key="TextSecondaryColor">#858A8C</Color>          <!-- Medium gray -->
    <Color x:Key="TextTertiaryColor">#ADB0B2</Color>           <!-- Light gray -->

    <Color x:Key="DividerColor">#D9DBDB</Color>                <!-- Subtle divider -->

    <!-- Macro-specific Colors (Muted) -->
    <Color x:Key="ProteinColor">#AFA0B5</Color>          <!-- Muted lavender -->
    <Color x:Key="CarbsColor">#BFB89C</Color>            <!-- Muted wheat -->
    <Color x:Key="FatColor">#BFAB99</Color>              <!-- Muted beige -->

    <!-- Brushes for easier use -->
    <SolidColorBrush x:Key="PrimaryBrush" Color="{StaticResource PrimaryColor}" />
    <SolidColorBrush x:Key="PrimaryDarkBrush" Color="{StaticResource PrimaryDarkColor}" />
    <!-- ... other brushes ... -->
</ResourceDictionary>
```

### Typography & Spacing

*(Same as serverless version - see Design System section)*

---

## Data Architecture

### SQLite Database Schema

#### Table 1: `usda_foods`

```sql
CREATE TABLE usda_foods (
    fdc_id INTEGER PRIMARY KEY,
    description TEXT NOT NULL,
    data_type TEXT,
    brand_owner TEXT,
    brand_name TEXT,
    serving_size REAL,
    serving_size_unit TEXT,
    household_serving TEXT,

    -- Nutritional values per 100g
    calories REAL,
    protein REAL,
    carbohydrate REAL,
    total_fat REAL,
    fiber REAL,
    sugar REAL,
    saturated_fat REAL,
    sodium REAL,

    created_at TEXT DEFAULT CURRENT_TIMESTAMP
);

-- FTS5 virtual table for full-text search
CREATE VIRTUAL TABLE usda_foods_fts USING fts5(
    description,
    brand_name,
    content='usda_foods',
    content_rowid='fdc_id'
);

-- Triggers to keep FTS index in sync
CREATE TRIGGER usda_foods_ai AFTER INSERT ON usda_foods BEGIN
  INSERT INTO usda_foods_fts(rowid, description, brand_name)
  VALUES (new.fdc_id, new.description, new.brand_name);
END;

CREATE TRIGGER usda_foods_ad AFTER DELETE ON usda_foods BEGIN
  INSERT INTO usda_foods_fts(usda_foods_fts, rowid, description, brand_name)
  VALUES('delete', old.fdc_id, old.description, old.brand_name);
END;

CREATE TRIGGER usda_foods_au AFTER UPDATE ON usda_foods BEGIN
  INSERT INTO usda_foods_fts(usda_foods_fts, rowid, description, brand_name)
  VALUES('delete', old.fdc_id, old.description, old.brand_name);
  INSERT INTO usda_foods_fts(rowid, description, brand_name)
  VALUES (new.fdc_id, new.description, new.brand_name);
END;
```

#### Table 2: `macro_goals`

```sql
CREATE TABLE macro_goals (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    protein_grams REAL NOT NULL,
    carbs_grams REAL NOT NULL,
    fat_grams REAL NOT NULL,
    calories INTEGER GENERATED ALWAYS AS (
        (protein_grams * 4) + (carbs_grams * 4) + (fat_grams * 9)
    ) STORED,
    is_active INTEGER DEFAULT 0 CHECK(is_active IN (0, 1)),
    created_at TEXT DEFAULT CURRENT_TIMESTAMP,
    updated_at TEXT DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_active ON macro_goals(is_active);

-- Trigger to update updated_at timestamp
CREATE TRIGGER macro_goals_updated AFTER UPDATE ON macro_goals BEGIN
  UPDATE macro_goals SET updated_at = CURRENT_TIMESTAMP WHERE id = NEW.id;
END;
```

#### Table 3: `daily_logs`

```sql
CREATE TABLE daily_logs (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    log_date TEXT NOT NULL UNIQUE,
    macro_goal_id INTEGER,
    notes TEXT,
    created_at TEXT DEFAULT CURRENT_TIMESTAMP,
    updated_at TEXT DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (macro_goal_id) REFERENCES macro_goals(id) ON DELETE SET NULL
);

CREATE INDEX idx_log_date ON daily_logs(log_date);

-- Trigger to update updated_at timestamp
CREATE TRIGGER daily_logs_updated AFTER UPDATE ON daily_logs BEGIN
  UPDATE daily_logs SET updated_at = CURRENT_TIMESTAMP WHERE id = NEW.id;
END;
```

#### Table 4: `meal_entries`

```sql
CREATE TABLE meal_entries (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    daily_log_id INTEGER NOT NULL,
    meal_type TEXT NOT NULL CHECK(meal_type IN ('breakfast', 'lunch', 'dinner', 'snacks')),

    -- Food reference (one of three, enforced by CHECK constraint)
    fdc_id INTEGER,
    custom_food_id INTEGER,
    recipe_id INTEGER,

    quantity REAL NOT NULL,
    unit TEXT NOT NULL,
    gram_weight REAL,

    -- Cached nutritional values (for historical accuracy)
    calories REAL NOT NULL,
    protein REAL NOT NULL,
    carbohydrate REAL NOT NULL,
    total_fat REAL NOT NULL,
    fiber REAL,

    logged_at TEXT DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (daily_log_id) REFERENCES daily_logs(id) ON DELETE CASCADE,
    FOREIGN KEY (fdc_id) REFERENCES usda_foods(fdc_id) ON DELETE SET NULL,
    FOREIGN KEY (custom_food_id) REFERENCES custom_foods(id) ON DELETE SET NULL,
    FOREIGN KEY (recipe_id) REFERENCES recipes(id) ON DELETE SET NULL,

    -- Ensure only one food reference is set
    CHECK (
        (fdc_id IS NOT NULL AND custom_food_id IS NULL AND recipe_id IS NULL) OR
        (fdc_id IS NULL AND custom_food_id IS NOT NULL AND recipe_id IS NULL) OR
        (fdc_id IS NULL AND custom_food_id IS NULL AND recipe_id IS NOT NULL)
    )
);

CREATE INDEX idx_daily_log_meal ON meal_entries(daily_log_id, meal_type);
CREATE INDEX idx_logged_at ON meal_entries(logged_at);
```

#### Table 5: `custom_foods`

```sql
CREATE TABLE custom_foods (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    brand TEXT,
    serving_size REAL NOT NULL,
    serving_size_unit TEXT NOT NULL,
    household_serving TEXT,

    -- Nutritional values
    calories REAL NOT NULL,
    protein REAL NOT NULL,
    carbohydrate REAL NOT NULL,
    total_fat REAL NOT NULL,
    fiber REAL,
    sugar REAL,
    saturated_fat REAL,
    sodium REAL,

    created_at TEXT DEFAULT CURRENT_TIMESTAMP,
    updated_at TEXT DEFAULT CURRENT_TIMESTAMP
);

-- FTS5 virtual table for custom foods search
CREATE VIRTUAL TABLE custom_foods_fts USING fts5(
    name,
    brand,
    content='custom_foods',
    content_rowid='id'
);

-- Triggers to keep FTS index in sync
CREATE TRIGGER custom_foods_ai AFTER INSERT ON custom_foods BEGIN
  INSERT INTO custom_foods_fts(rowid, name, brand)
  VALUES (new.id, new.name, new.brand);
END;

CREATE TRIGGER custom_foods_ad AFTER DELETE ON custom_foods BEGIN
  INSERT INTO custom_foods_fts(custom_foods_fts, rowid, name, brand)
  VALUES('delete', old.id, old.name, old.brand);
END;

CREATE TRIGGER custom_foods_au AFTER UPDATE ON custom_foods BEGIN
  INSERT INTO custom_foods_fts(custom_foods_fts, rowid, name, brand)
  VALUES('delete', old.id, old.name, old.brand);
  INSERT INTO custom_foods_fts(rowid, name, brand)
  VALUES (new.id, new.name, new.brand);
  UPDATE custom_foods SET updated_at = CURRENT_TIMESTAMP WHERE id = NEW.id;
END;
```

#### Table 6: `recipes`

```sql
CREATE TABLE recipes (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    servings INTEGER NOT NULL,
    instructions TEXT,
    notes TEXT,

    -- Cached totals (computed from ingredients)
    total_calories REAL,
    total_protein REAL,
    total_carbohydrate REAL,
    total_fat REAL,

    created_at TEXT DEFAULT CURRENT_TIMESTAMP,
    updated_at TEXT DEFAULT CURRENT_TIMESTAMP
);

-- FTS5 virtual table for recipe search
CREATE VIRTUAL TABLE recipes_fts USING fts5(
    name,
    content='recipes',
    content_rowid='id'
);

-- Triggers to keep FTS index in sync
CREATE TRIGGER recipes_ai AFTER INSERT ON recipes BEGIN
  INSERT INTO recipes_fts(rowid, name) VALUES (new.id, new.name);
END;

CREATE TRIGGER recipes_ad AFTER DELETE ON recipes BEGIN
  INSERT INTO recipes_fts(recipes_fts, rowid, name) VALUES('delete', old.id, old.name);
END;

CREATE TRIGGER recipes_au AFTER UPDATE ON recipes BEGIN
  INSERT INTO recipes_fts(recipes_fts, rowid, name) VALUES('delete', old.id, old.name);
  INSERT INTO recipes_fts(rowid, name) VALUES (new.id, new.name);
  UPDATE recipes SET updated_at = CURRENT_TIMESTAMP WHERE id = NEW.id;
END;
```

#### Table 7: `recipe_ingredients`

```sql
CREATE TABLE recipe_ingredients (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    recipe_id INTEGER NOT NULL,

    -- Food reference (one of two)
    fdc_id INTEGER,
    custom_food_id INTEGER,

    quantity REAL NOT NULL,
    unit TEXT NOT NULL,
    gram_weight REAL,

    FOREIGN KEY (recipe_id) REFERENCES recipes(id) ON DELETE CASCADE,
    FOREIGN KEY (fdc_id) REFERENCES usda_foods(fdc_id) ON DELETE CASCADE,
    FOREIGN KEY (custom_food_id) REFERENCES custom_foods(id) ON DELETE CASCADE,

    -- Ensure only one food reference is set
    CHECK (
        (fdc_id IS NOT NULL AND custom_food_id IS NULL) OR
        (fdc_id IS NULL AND custom_food_id IS NOT NULL)
    )
);

CREATE INDEX idx_recipe ON recipe_ingredients(recipe_id);
```

### Database Indexes Strategy

SQLite indexes are created as separate statements (shown above in table definitions):

- **FTS5 Full-Text Search**: Virtual tables (`usda_foods_fts`, `custom_foods_fts`, `recipes_fts`) provide fast full-text search with automatic synchronization via triggers
- **Date Range Queries**: `idx_log_date` on `daily_logs(log_date)` for efficient date filtering
- **Meal Entry Lookups**: `idx_daily_log_meal` on `meal_entries(daily_log_id, meal_type)` for grouped meal queries
- **Recipe Lookups**: `idx_recipe` on `recipe_ingredients(recipe_id)` for ingredient queries
- **Active Goal Lookup**: `idx_active` on `macro_goals(is_active)` for fast active goal retrieval

All indexes are automatically maintained by SQLite.

---

## Database Access Layer

### Connection Management

```csharp
// Data/DatabaseConnection.cs
using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace MealTracker.Core.Data
{
    public class DatabaseConnection : IDisposable
    {
        private readonly string _connectionString;
        private SqliteConnection? _connection;

        public DatabaseConnection(string connectionString)
        {
            _connectionString = connectionString;
        }

        public SqliteConnection GetConnection()
        {
            if (_connection == null || _connection.State != System.Data.ConnectionState.Open)
            {
                _connection = new SqliteConnection(_connectionString);
                _connection.Open();

                // Enable foreign keys (not enabled by default in SQLite)
                using var cmd = _connection.CreateCommand();
                cmd.CommandText = "PRAGMA foreign_keys = ON;";
                cmd.ExecuteNonQuery();
            }
            return _connection;
        }

        public void Dispose()
        {
            _connection?.Close();
            _connection?.Dispose();
        }
    }

    public static class DatabaseConfig
    {
        public static string GetConnectionString()
        {
            // Database file stored in user's app data directory
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dbDirectory = Path.Combine(appDataPath, "MealTracker");
            Directory.CreateDirectory(dbDirectory);

            var dbPath = Path.Combine(dbDirectory, "mealtracker.db");

            return new SqliteConnectionStringBuilder
            {
                DataSource = dbPath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Cache = SqliteCacheMode.Shared
            }.ToString();
        }
    }
}
```

### Repository Pattern (No ORM)

```csharp
// Data/Repositories/MacroGoalRepository.cs
using Microsoft.Data.Sqlite;
using MealTracker.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MealTracker.Core.Data.Repositories
{
    public interface IMacroGoalRepository
    {
        Task<List<MacroGoal>> GetAllAsync();
        Task<MacroGoal?> GetActiveAsync();
        Task<MacroGoal?> GetByIdAsync(int id);
        Task<long> CreateAsync(MacroGoal goal);
        Task<bool> UpdateAsync(MacroGoal goal);
        Task<bool> DeleteAsync(int id);
        Task<bool> SetActiveAsync(int id);
    }

    public class MacroGoalRepository : IMacroGoalRepository
    {
        private readonly string _connectionString;

        public MacroGoalRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<MacroGoal>> GetAllAsync()
        {
            var goals = new List<MacroGoal>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT id, name, protein_grams, carbs_grams, fat_grams,
                       calories, is_active, created_at, updated_at
                FROM macro_goals
                ORDER BY is_active DESC, created_at DESC";

            using var command = new SqliteCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                goals.Add(new MacroGoal
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    ProteinGrams = (decimal)reader.GetDouble(2),
                    CarbsGrams = (decimal)reader.GetDouble(3),
                    FatGrams = (decimal)reader.GetDouble(4),
                    Calories = reader.GetInt32(5),
                    IsActive = reader.GetInt32(6) == 1,
                    CreatedAt = DateTime.Parse(reader.GetString(7)),
                    UpdatedAt = DateTime.Parse(reader.GetString(8))
                });
            }

            return goals;
        }

        public async Task<MacroGoal?> GetActiveAsync()
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT id, name, protein_grams, carbs_grams, fat_grams,
                       calories, is_active, created_at, updated_at
                FROM macro_goals
                WHERE is_active = 1
                LIMIT 1";

            using var command = new SqliteCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new MacroGoal
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    ProteinGrams = (decimal)reader.GetDouble(2),
                    CarbsGrams = (decimal)reader.GetDouble(3),
                    FatGrams = (decimal)reader.GetDouble(4),
                    Calories = reader.GetInt32(5),
                    IsActive = reader.GetInt32(6) == 1,
                    CreatedAt = DateTime.Parse(reader.GetString(7)),
                    UpdatedAt = DateTime.Parse(reader.GetString(8))
                };
            }

            return null;
        }

        public async Task<long> CreateAsync(MacroGoal goal)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                INSERT INTO macro_goals (name, protein_grams, carbs_grams, fat_grams, is_active)
                VALUES (@name, @protein, @carbs, @fat, @isActive);
                SELECT last_insert_rowid();";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@name", goal.Name);
            command.Parameters.AddWithValue("@protein", goal.ProteinGrams);
            command.Parameters.AddWithValue("@carbs", goal.CarbsGrams);
            command.Parameters.AddWithValue("@fat", goal.FatGrams);
            command.Parameters.AddWithValue("@isActive", goal.IsActive);

            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateAsync(MacroGoal goal)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                UPDATE macro_goals
                SET name = @name,
                    protein_grams = @protein,
                    carbs_grams = @carbs,
                    fat_grams = @fat,
                    is_active = @isActive
                WHERE id = @id";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@id", goal.Id);
            command.Parameters.AddWithValue("@name", goal.Name);
            command.Parameters.AddWithValue("@protein", goal.ProteinGrams);
            command.Parameters.AddWithValue("@carbs", goal.CarbsGrams);
            command.Parameters.AddWithValue("@fat", goal.FatGrams);
            command.Parameters.AddWithValue("@isActive", goal.IsActive);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = "DELETE FROM macro_goals WHERE id = @id";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> SetActiveAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // Deactivate all goals
                var deactivateSql = "UPDATE macro_goals SET is_active = 0";
                using (var deactivateCommand = new SqliteCommand(deactivateSql, connection, transaction))
                {
                    await deactivateCommand.ExecuteNonQueryAsync();
                }

                // Activate the selected goal
                var activateSql = "UPDATE macro_goals SET is_active = 1 WHERE id = @id";
                using (var activateCommand = new SqliteCommand(activateSql, connection, transaction))
                {
                    activateCommand.Parameters.AddWithValue("@id", id);
                    await activateCommand.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<MacroGoal?> GetByIdAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT id, name, protein_grams, carbs_grams, fat_grams,
                       calories, is_active, created_at, updated_at
                FROM macro_goals
                WHERE id = @id";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new MacroGoal
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name"),
                    ProteinGrams = reader.GetDecimal("protein_grams"),
                    CarbsGrams = reader.GetDecimal("carbs_grams"),
                    FatGrams = reader.GetDecimal("fat_grams"),
                    Calories = reader.GetInt32("calories"),
                    IsActive = reader.GetBoolean("is_active"),
                    CreatedAt = reader.GetDateTime("created_at"),
                    UpdatedAt = reader.GetDateTime("updated_at")
                };
            }

            return null;
        }
    }
}
```

### Full-Text Search Repository

```csharp
// Data/Repositories/FoodSearchRepository.cs
using Microsoft.Data.Sqlite;
using MealTracker.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MealTracker.Core.Data.Repositories
{
    public interface IFoodSearchRepository
    {
        Task<List<USDAFood>> SearchAsync(string query, int limit = 50);
        Task<USDAFood?> GetByIdAsync(int fdcId);
    }

    public class FoodSearchRepository : IFoodSearchRepository
    {
        private readonly string _connectionString;

        public FoodSearchRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<USDAFood>> SearchAsync(string query, int limit = 50)
        {
            var foods = new List<USDAFood>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // Use SQLite FTS5 full-text search for fast searching
            var sql = @"
                SELECT f.fdc_id, f.description, f.data_type, f.brand_owner, f.brand_name,
                       f.serving_size, f.serving_size_unit, f.household_serving,
                       f.calories, f.protein, f.carbohydrate, f.total_fat, f.fiber,
                       f.sugar, f.saturated_fat, f.sodium,
                       fts.rank AS relevance
                FROM usda_foods_fts fts
                JOIN usda_foods f ON f.fdc_id = fts.rowid
                WHERE usda_foods_fts MATCH @query
                ORDER BY fts.rank, f.description
                LIMIT @limit";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@query", query);
            command.Parameters.AddWithValue("@limit", limit);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                foods.Add(MapToUSDAFood(reader));
            }

            return foods;
        }

        public async Task<USDAFood?> GetByIdAsync(int fdcId)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT fdc_id, description, data_type, brand_owner, brand_name,
                       serving_size, serving_size_unit, household_serving,
                       calories, protein, carbohydrate, total_fat, fiber,
                       sugar, saturated_fat, sodium
                FROM usda_foods
                WHERE fdc_id = @fdcId";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@fdcId", fdcId);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapToUSDAFood(reader);
            }

            return null;
        }

        private USDAFood MapToUSDAFood(SqliteDataReader reader)
        {
            return new USDAFood
            {
                FdcId = reader.GetInt32("fdc_id"),
                Description = reader.GetString("description"),
                DataType = reader.IsDBNull(reader.GetOrdinal("data_type"))
                    ? null : reader.GetString("data_type"),
                BrandOwner = reader.IsDBNull(reader.GetOrdinal("brand_owner"))
                    ? null : reader.GetString("brand_owner"),
                BrandName = reader.IsDBNull(reader.GetOrdinal("brand_name"))
                    ? null : reader.GetString("brand_name"),
                ServingSize = reader.IsDBNull(reader.GetOrdinal("serving_size"))
                    ? null : reader.GetDecimal("serving_size"),
                ServingSizeUnit = reader.IsDBNull(reader.GetOrdinal("serving_size_unit"))
                    ? null : reader.GetString("serving_size_unit"),
                HouseholdServing = reader.IsDBNull(reader.GetOrdinal("household_serving"))
                    ? null : reader.GetString("household_serving"),
                Calories = reader.IsDBNull(reader.GetOrdinal("calories"))
                    ? null : reader.GetDecimal("calories"),
                Protein = reader.IsDBNull(reader.GetOrdinal("protein"))
                    ? null : reader.GetDecimal("protein"),
                Carbohydrate = reader.IsDBNull(reader.GetOrdinal("carbohydrate"))
                    ? null : reader.GetDecimal("carbohydrate"),
                TotalFat = reader.IsDBNull(reader.GetOrdinal("total_fat"))
                    ? null : reader.GetDecimal("total_fat"),
                Fiber = reader.IsDBNull(reader.GetOrdinal("fiber"))
                    ? null : reader.GetDecimal("fiber"),
                Sugar = reader.IsDBNull(reader.GetOrdinal("sugar"))
                    ? null : reader.GetDecimal("sugar"),
                SaturatedFat = reader.IsDBNull(reader.GetOrdinal("saturated_fat"))
                    ? null : reader.GetDecimal("saturated_fat"),
                Sodium = reader.IsDBNull(reader.GetOrdinal("sodium"))
                    ? null : reader.GetDecimal("sodium")
            };
        }
    }
}
```

---

## Desktop Application Structure

### Project Organization

```
MealTracker/
├── MealTracker.sln
├── src/
│   ├── MealTracker.Desktop/                    # Main desktop app
│   │   ├── MealTracker.Desktop.csproj
│   │   ├── Program.cs                          # App entry point
│   │   ├── App.axaml                           # Application definition
│   │   ├── App.axaml.cs
│   │   ├── ViewLocator.cs                      # MVVM view locator
│   │   ├── appsettings.json                    # Database connection
│   │   ├── Views/
│   │   │   ├── MainWindow.axaml
│   │   │   ├── MainWindow.axaml.cs
│   │   │   ├── Onboarding/
│   │   │   │   └── GoalSetupView.axaml
│   │   │   ├── DailyLog/
│   │   │   │   ├── DailyLogView.axaml
│   │   │   │   ├── MacroProgressView.axaml
│   │   │   │   └── MealSectionView.axaml
│   │   │   ├── FoodSearch/
│   │   │   │   ├── FoodSearchView.axaml
│   │   │   │   └── AddMealDialog.axaml
│   │   │   ├── CustomFoods/
│   │   │   │   ├── CustomFoodsView.axaml
│   │   │   │   └── CreateCustomFoodView.axaml
│   │   │   ├── Recipes/
│   │   │   │   ├── RecipesView.axaml
│   │   │   │   └── CreateRecipeView.axaml
│   │   │   ├── Goals/
│   │   │   │   ├── GoalsView.axaml
│   │   │   │   └── EditGoalView.axaml
│   │   │   └── Settings/
│   │   │       └── SettingsView.axaml
│   │   ├── ViewModels/
│   │   │   ├── ViewModelBase.cs
│   │   │   ├── MainWindowViewModel.cs
│   │   │   ├── DailyLog/
│   │   │   │   └── DailyLogViewModel.cs
│   │   │   ├── FoodSearch/
│   │   │   │   └── FoodSearchViewModel.cs
│   │   │   ├── CustomFoods/
│   │   │   │   └── CustomFoodViewModel.cs
│   │   │   ├── Goals/
│   │   │   │   └── GoalsViewModel.cs
│   │   │   └── Settings/
│   │   │       └── SettingsViewModel.cs
│   │   ├── Styles/
│   │   │   ├── MutedColors.axaml
│   │   │   ├── Typography.axaml
│   │   │   ├── Spacing.axaml
│   │   │   └── ButtonStyles.axaml
│   │   ├── Controls/
│   │   │   ├── MacroProgressBar.axaml
│   │   │   ├── FoodCard.axaml
│   │   │   └── MealCard.axaml
│   │   └── Assets/
│   │       ├── Icons/
│   │       └── avalonia-logo.ico
│   ├── MealTracker.Core/                       # Shared business logic
│   │   ├── MealTracker.Core.csproj
│   │   ├── Models/
│   │   │   ├── MacroGoal.cs
│   │   │   ├── DailyLog.cs
│   │   │   ├── MealEntry.cs
│   │   │   ├── USDAFood.cs
│   │   │   ├── CustomFood.cs
│   │   │   └── Recipe.cs
│   │   ├── Data/
│   │   │   ├── DatabaseConnection.cs
│   │   │   └── Repositories/
│   │   │       ├── IMacroGoalRepository.cs
│   │   │       ├── MacroGoalRepository.cs
│   │   │       ├── IDailyLogRepository.cs
│   │   │       ├── DailyLogRepository.cs
│   │   │       ├── IMealEntryRepository.cs
│   │   │       ├── MealEntryRepository.cs
│   │   │       ├── IFoodSearchRepository.cs
│   │   │       ├── FoodSearchRepository.cs
│   │   │       ├── ICustomFoodRepository.cs
│   │   │       ├── CustomFoodRepository.cs
│   │   │       ├── IRecipeRepository.cs
│   │   │       └── RecipeRepository.cs
│   │   └── Utilities/
│   │       ├── MacroCalculator.cs
│   │       └── Extensions/
│   │           └── DateTimeExtensions.cs
│   └── MealTracker.Tests/                      # Unit tests
│       ├── MealTracker.Tests.csproj
│       ├── Repositories/
│       │   ├── MacroGoalRepositoryTests.cs
│       │   └── FoodSearchRepositoryTests.cs
│       └── Utilities/
│           └── MacroCalculatorTests.cs
├── database/
│   ├── schema.sql                               # Database schema
│   ├── seed_data.sql                            # Sample data
│   └── import_usda_data.sql                     # USDA import script
└── scripts/
    ├── setup_database.sh                        # Setup script
    ├── import_usda_csv.py                       # Python import script
    └── build.sh                                 # Build script
```

### Application Configuration

```json
// appsettings.json
{
  "Database": {
    "FileName": "mealtracker.db",
    "Location": "AppData"
  },
  "UI": {
    "Theme": "Muted",
    "DefaultMealTypes": ["Breakfast", "Lunch", "Dinner", "Snacks"]
  },
  "Search": {
    "MaxResults": 50,
    "MinQueryLength": 2
  }
}
```

---

## USDA Database Import

### Import Strategy

The USDA FoodData Central database will be imported from CSV files into SQLite using a Python script or C# bulk insert utility.

### Database Setup Script

```bash
#!/bin/bash
# scripts/setup_database.sh

echo "Setting up Meal Tracker SQLite database..."

# Database file location
DB_DIR="$HOME/.local/share/MealTracker"
DB_FILE="$DB_DIR/mealtracker.db"

# Create directory if it doesn't exist
mkdir -p "$DB_DIR"

# Create database and schema
echo "Creating database and tables..."
sqlite3 "$DB_FILE" < database/schema.sql

echo "Database setup complete at: $DB_FILE"
echo "Database size: $(du -h "$DB_FILE" | cut -f1)"
```

### USDA Data Import Script

```python
#!/usr/bin/env python3
# scripts/import_usda_csv.py

import csv
import sqlite3
import sys
from pathlib import Path
import os

def create_connection():
    """Create database connection"""
    try:
        db_dir = os.path.expanduser("~/.local/share/MealTracker")
        db_path = os.path.join(db_dir, "mealtracker.db")

        connection = sqlite3.connect(db_path
        )
        return connection
    except Exception as e:
        print(f"Error connecting to SQLite: {e}")
        sys.exit(1)

def import_foods(connection, csv_file_path):
    """Import foods from USDA CSV file"""
    cursor = connection.cursor()

    # SQLite UPSERT syntax (INSERT OR REPLACE)
    insert_sql = """
        INSERT OR REPLACE INTO usda_foods (
            fdc_id, description, data_type, brand_owner, brand_name,
            serving_size, serving_size_unit, household_serving,
            calories, protein, carbohydrate, total_fat, fiber,
            sugar, saturated_fat, sodium
        ) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
    """

    print(f"Importing foods from {csv_file_path}...")

    with open(csv_file_path, 'r', encoding='utf-8') as csvfile:
        reader = csv.DictReader(csvfile)
        batch = []
        batch_size = 1000
        total_imported = 0

        for row in reader:
            # Map CSV columns to database columns
            values = (
                int(row['fdc_id']),
                row['description'],
                row.get('data_type'),
                row.get('brand_owner'),
                row.get('brand_name'),
                float(row['serving_size']) if row.get('serving_size') else None,
                row.get('serving_size_unit'),
                row.get('household_serving'),
                float(row['calories']) if row.get('calories') else None,
                float(row['protein']) if row.get('protein') else None,
                float(row['carbohydrate']) if row.get('carbohydrate') else None,
                float(row['total_fat']) if row.get('total_fat') else None,
                float(row['fiber']) if row.get('fiber') else None,
                float(row['sugar']) if row.get('sugar') else None,
                float(row['saturated_fat']) if row.get('saturated_fat') else None,
                float(row['sodium']) if row.get('sodium') else None
            )

            batch.append(values)

            # Execute batch insert
            if len(batch) >= batch_size:
                cursor.executemany(insert_sql, batch)
                connection.commit()
                total_imported += len(batch)
                print(f"Imported {total_imported} foods...")
                batch = []

        # Insert remaining rows
        if batch:
            cursor.executemany(insert_sql, batch)
            connection.commit()
            total_imported += len(batch)

    print(f"Successfully imported {total_imported} foods!")
    cursor.close()

def main():
    if len(sys.argv) < 2:
        print("Usage: python import_usda_csv.py <path_to_usda_csv>")
        sys.exit(1)

    csv_file = Path(sys.argv[1])

    if not csv_file.exists():
        print(f"Error: File not found: {csv_file}")
        sys.exit(1)

    connection = create_connection()

    try:
        import_foods(connection, csv_file)
        print("\nImport complete! Rebuilding FTS5 index...")

        cursor = connection.cursor()
        cursor.execute("INSERT INTO usda_foods_fts(usda_foods_fts) VALUES('rebuild')")
        connection.commit()
        cursor.close()

        print("Done!")
    except Exception as e:
        print(f"Error during import: {e}")
        sys.exit(1)
    finally:
        connection.close()

if __name__ == "__main__":
    main()
```

### Usage Instructions

```bash
# 1. Download USDA FoodData Central CSV files
# https://fdc.nal.usda.gov/download-datasets.html

# 2. Set up the database
./scripts/setup_database.sh

# 3. Import USDA data
python3 scripts/import_usda_csv.py /path/to/FoodData_Central_csv_2024-10-31/food.csv

# 4. Verify import
sqlite3 ~/.local/share/MealTracker/mealtracker.db "SELECT COUNT(*) FROM usda_foods;"
```

---

## Performance Requirements

### Desktop App Performance

| Metric | Target | Notes |
|--------|--------|-------|
| App Launch (Cold) | < 2 seconds | Time to first screen |
| App Launch (Warm) | < 0.5 seconds | Subsequent launches |
| Screen Transition | < 0.2 seconds | MVVM navigation |
| Food Search (Local) | < 0.1 seconds | SQLite FTS5 search |
| Add Meal Entry | < 0.2 seconds | Insert + recalculate totals |
| UI Responsiveness | 60 FPS | Smooth rendering |
| Memory Usage | < 150 MB | Average usage |
| Executable Size | < 80 MB | Self-contained build |

### Database Performance

| Metric | Target | Notes |
|--------|--------|-------|
| Full-text search | < 50ms | 1M+ food records |
| Insert meal entry | < 20ms | Single record insert |
| Load daily log | < 30ms | Includes all meals |
| Load date range | < 100ms | 30-day range |
| Recipe calculation | < 50ms | With 10 ingredients |

### Optimization Strategies

1. **Database**
   - FTS5 virtual tables for food search
   - Composite indexes for common queries
   - Generated columns for computed values (calories)
   - WAL mode for better concurrency
   - PRAGMA optimizations (cache_size, temp_store)

2. **Application**
   - Lazy loading for views
   - Virtual scrolling for long lists
   - Debouncing for search input
   - Background threading for database operations
   - ObservableCollection updates on UI thread

3. **UI**
   - Hardware acceleration enabled
   - Minimal visual tree depth
   - Reusable item templates
   - Efficient data binding

---

## Development Roadmap

### Phase 1: Foundation (Week 1)

**Database**
- [ ] Create SQLite schema
- [ ] Set up FTS5 virtual tables
- [ ] Import USDA database (~1M records)
- [ ] Create sample macro goals

**Desktop App**
- [ ] Create .NET solution with Avalonia UI
- [ ] Implement design system (AXAML styles)
- [ ] Create core data models
- [ ] Set up Microsoft.Data.Sqlite
- [ ] Implement connection management

### Phase 2: Core Features (Weeks 2-3)

**Data Layer**
- [ ] Implement MacroGoalRepository
- [ ] Implement DailyLogRepository
- [ ] Implement MealEntryRepository
- [ ] Implement FoodSearchRepository
- [ ] Add transaction support

**UI Layer**
- [ ] Daily log screen with MVVM
- [ ] Macro progress visualization
- [ ] Food search with FTS5
- [ ] Add meal dialog
- [ ] Date navigator

### Phase 3: Advanced Features (Week 4)

**Features**
- [ ] Custom foods management
- [ ] Recipe builder with ingredients
- [ ] Goal management (CRUD)
- [ ] Settings screen
- [ ] Import/export data

**Polish**
- [ ] Error handling and validation
- [ ] Loading indicators
- [ ] Empty state screens
- [ ] Keyboard shortcuts

### Phase 4: Testing & Deployment (Week 5)

**Testing**
- [ ] Unit tests for repositories
- [ ] Integration tests for database
- [ ] UI tests for critical flows
- [ ] Performance testing

**Deployment**
- [ ] Create portable executable
- [ ] Write setup documentation
- [ ] Create user guide
- [ ] Package with database schema

---

## Appendix

### SQLite Installation

**Windows:**
```bash
# SQLite is typically pre-installed or available via:
# - Download from https://www.sqlite.org/download.html
# - Or install via package manager: choco install sqlite
# No server setup required - SQLite is embedded in the application
```

**macOS:**
```bash
# SQLite is pre-installed on macOS
# Verify with: sqlite3 --version
# Optional: Install newer version via Homebrew
brew install sqlite
```

**Linux (Ubuntu/Debian):**
```bash
# SQLite is typically pre-installed
# Verify with: sqlite3 --version
# If not installed:
sudo apt update
sudo apt install sqlite3
```

**Note:** SQLite is embedded directly in the application via Microsoft.Data.Sqlite NuGet package. The system sqlite3 CLI is only needed for manual database inspection and import scripts.

### .NET CLI Commands

```bash
# Restore dependencies
dotnet restore

# Build
dotnet build --configuration Release

# Run
dotnet run --project src/MealTracker.Desktop

# Test
dotnet test

# Publish (single-file executable)
dotnet publish src/MealTracker.Desktop/MealTracker.Desktop.csproj \
    -c Release \
    -r win-x64 \
    --self-contained true \
    -p:PublishSingleFile=true \
    -o ./publish/windows
```

### Database Maintenance

```bash
# Backup database (simple file copy)
cp ~/.local/share/MealTracker/mealtracker.db ~/backups/mealtracker_backup_$(date +%Y%m%d).db

# Restore database
cp ~/backups/mealtracker_backup_20251214.db ~/.local/share/MealTracker/mealtracker.db

# Vacuum database (reclaim space and optimize)
sqlite3 ~/.local/share/MealTracker/mealtracker.db "VACUUM;"

# Analyze database (update statistics for query optimizer)
sqlite3 ~/.local/share/MealTracker/mealtracker.db "ANALYZE;"

# Check database integrity
sqlite3 ~/.local/share/MealTracker/mealtracker.db "PRAGMA integrity_check;"

# Rebuild FTS5 indexes
sqlite3 ~/.local/share/MealTracker/mealtracker.db "INSERT INTO usda_foods_fts(usda_foods_fts) VALUES('rebuild');"

# View database size
du -h ~/.local/share/MealTracker/mealtracker.db

# Analyze query performance
sqlite3 ~/.local/share/MealTracker/mealtracker.db "EXPLAIN QUERY PLAN SELECT * FROM usda_foods_fts WHERE usda_foods_fts MATCH 'chicken';"
```

### Troubleshooting

**Database Locked Errors:**
```bash
# Check if database file exists and is writable
ls -l ~/.local/share/MealTracker/mealtracker.db

# Check for stale lock files (should not exist)
ls -l ~/.local/share/MealTracker/mealtracker.db-shm
ls -l ~/.local/share/MealTracker/mealtracker.db-wal

# If locked, ensure no other process is using the database
lsof ~/.local/share/MealTracker/mealtracker.db
```

**Performance Issues:**
```bash
# Check database file size
du -h ~/.local/share/MealTracker/mealtracker.db

# Rebuild FTS5 indexes if search is slow
sqlite3 ~/.local/share/MealTracker/mealtracker.db "INSERT INTO usda_foods_fts(usda_foods_fts) VALUES('rebuild');"

# Run VACUUM to optimize database
sqlite3 ~/.local/share/MealTracker/mealtracker.db "VACUUM;"

# Enable WAL mode for better concurrency
sqlite3 ~/.local/share/MealTracker/mealtracker.db "PRAGMA journal_mode=WAL;"
```

**Corrupted Database:**
```bash
# Check integrity
sqlite3 ~/.local/share/MealTracker/mealtracker.db "PRAGMA integrity_check;"

# If corrupted, restore from backup
cp ~/backups/mealtracker_backup_20251214.db ~/.local/share/MealTracker/mealtracker.db
```

### References

- [.NET Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [Avalonia UI Documentation](https://docs.avaloniaui.net/)
- [ReactiveUI Documentation](https://www.reactiveui.net/)
- [SQLite Documentation](https://www.sqlite.org/docs.html)
- [Microsoft.Data.Sqlite Documentation](https://docs.microsoft.com/en-us/dotnet/standard/data/sqlite/)
- [SQLite FTS5 Documentation](https://www.sqlite.org/fts5.html)
- [USDA FoodData Central](https://fdc.nal.usda.gov/)

---

**Document Version:** 1.0
**Last Updated:** December 14, 2025
**Status:** Draft for Review
**Next Review:** After Phase 1 completion
