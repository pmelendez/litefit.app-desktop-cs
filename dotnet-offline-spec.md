# Meal Tracker Desktop App - .NET/Avalonia Offline Architecture Specification

**Version:** 1.0
**Date:** December 14, 2025
**Target Platform:** Windows 10+, macOS 10.15+, Linux (Ubuntu 20.04+)
**Architecture:** Standalone Offline Application
**Database:** MySQL 8.0+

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

This specification defines the architecture and implementation plan for building a standalone Meal Tracker desktop application using .NET and Avalonia UI, with MySQL as a local database. The application is designed to work completely offline without any cloud dependencies.

### Key Design Decisions

| Component | Technology | Rationale |
|-----------|------------|-----------|
| **Frontend** | C# + Avalonia UI | Cross-platform XAML UI framework |
| **Platform** | Native Desktop (Win/Mac/Linux) | Single codebase, native performance |
| **Database** | MySQL 8.0+ | Robust, well-documented, full-text search |
| **Data Access** | ADO.NET (MySqlConnector) | Lightweight, no ORM overhead |
| **Theme** | Muted color palette | Calming, focused UI experience |
| **Authentication** | None | Single-user offline application |
| **Deployment** | Portable executable | No installer required, run from folder |

### Core Value Propositions

- **Complete Offline**: No internet connection required, all data stored locally
- **Cross-Platform**: Run natively on Windows, macOS, and Linux with a single codebase
- **Lightweight**: No ORM overhead, direct SQL for maximum performance
- **Privacy-First**: All data stays on your machine, no cloud sync
- **Zero-Cost**: No cloud infrastructure, no subscription fees
- **Simple Setup**: Install MySQL, import USDA data, run the app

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
│  │  - MySqlConnection management                          │    │
│  │  - Direct SQL queries (no ORM)                         │    │
│  │  - Full-text search                                    │    │
│  └────────────────┬───────────────────────────────────────┘    │
└───────────────────┼──────────────────────────────────────────────┘
                    │
                    ↓
        ┌───────────────────────┐
        │   MySQL Database       │
        │   (Local Server)       │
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
   Repository creates MySqlConnection → Executes parameterized SQL → Returns data

4. UI Update:
   ViewModel updates ObservableCollection → UI automatically reflects changes

5. Food Search:
   User types search query → ViewModel debounces input → Repository executes FULLTEXT search → Results displayed instantly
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
| **Data Access** | MySqlConnector | 2.3+ | MySQL ADO.NET driver |
| **JSON** | System.Text.Json | Built-in | Configuration, recipes |
| **Dependency Injection** | Microsoft.Extensions.DI | Built-in | Service container |
| **Reactive Extensions** | ReactiveUI | 19.0+ | MVVM framework for Avalonia |
| **Dependency Management** | NuGet | Built-in | Package management |

### Database

| Component | Technology | Version | Purpose |
|-----------|------------|---------|---------|
| **RDBMS** | MySQL | 8.0+ | Local database server |
| **Storage Engine** | InnoDB | Default | ACID compliance, transactions |
| **Full-Text Search** | MySQL FULLTEXT | Built-in | Food search functionality |
| **Character Set** | utf8mb4 | Default | Full Unicode support |

### Development Tools

| Tool | Purpose |
|------|---------|
| **Visual Studio 2022** | Windows IDE |
| **JetBrains Rider** | Cross-platform IDE |
| **MySQL Workbench** | Database administration |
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

### MySQL Database Schema

#### Table 1: `usda_foods`

```sql
CREATE TABLE usda_foods (
    fdc_id INT PRIMARY KEY,
    description VARCHAR(255) NOT NULL,
    data_type VARCHAR(50),
    brand_owner VARCHAR(255),
    brand_name VARCHAR(255),
    serving_size DECIMAL(10,2),
    serving_size_unit VARCHAR(50),
    household_serving VARCHAR(100),

    -- Nutritional values per 100g
    calories DECIMAL(10,2),
    protein DECIMAL(10,2),
    carbohydrate DECIMAL(10,2),
    total_fat DECIMAL(10,2),
    fiber DECIMAL(10,2),
    sugar DECIMAL(10,2),
    saturated_fat DECIMAL(10,2),
    sodium DECIMAL(10,2),

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    -- Full-text search index
    FULLTEXT KEY idx_description (description, brand_name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

#### Table 2: `macro_goals`

```sql
CREATE TABLE macro_goals (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    protein_grams DECIMAL(6,2) NOT NULL,
    carbs_grams DECIMAL(6,2) NOT NULL,
    fat_grams DECIMAL(6,2) NOT NULL,
    calories INT GENERATED ALWAYS AS (
        (protein_grams * 4) + (carbs_grams * 4) + (fat_grams * 9)
    ) STORED,
    is_active BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

    INDEX idx_active (is_active)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

#### Table 3: `daily_logs`

```sql
CREATE TABLE daily_logs (
    id INT AUTO_INCREMENT PRIMARY KEY,
    log_date DATE NOT NULL UNIQUE,
    macro_goal_id INT,
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

    FOREIGN KEY (macro_goal_id) REFERENCES macro_goals(id) ON DELETE SET NULL,
    INDEX idx_log_date (log_date)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

#### Table 4: `meal_entries`

```sql
CREATE TABLE meal_entries (
    id INT AUTO_INCREMENT PRIMARY KEY,
    daily_log_id INT NOT NULL,
    meal_type ENUM('breakfast', 'lunch', 'dinner', 'snacks') NOT NULL,

    -- Food reference (one of three, enforced by CHECK constraint)
    fdc_id INT,
    custom_food_id INT,
    recipe_id INT,

    quantity DECIMAL(10,2) NOT NULL,
    unit VARCHAR(50) NOT NULL,
    gram_weight DECIMAL(10,2),

    -- Cached nutritional values (for historical accuracy)
    calories DECIMAL(10,2) NOT NULL,
    protein DECIMAL(10,2) NOT NULL,
    carbohydrate DECIMAL(10,2) NOT NULL,
    total_fat DECIMAL(10,2) NOT NULL,
    fiber DECIMAL(10,2),

    logged_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (daily_log_id) REFERENCES daily_logs(id) ON DELETE CASCADE,
    FOREIGN KEY (fdc_id) REFERENCES usda_foods(fdc_id) ON DELETE SET NULL,
    FOREIGN KEY (custom_food_id) REFERENCES custom_foods(id) ON DELETE SET NULL,
    FOREIGN KEY (recipe_id) REFERENCES recipes(id) ON DELETE SET NULL,

    INDEX idx_daily_log_meal (daily_log_id, meal_type),
    INDEX idx_logged_at (logged_at),

    -- Ensure only one food reference is set
    CHECK (
        (fdc_id IS NOT NULL AND custom_food_id IS NULL AND recipe_id IS NULL) OR
        (fdc_id IS NULL AND custom_food_id IS NOT NULL AND recipe_id IS NULL) OR
        (fdc_id IS NULL AND custom_food_id IS NULL AND recipe_id IS NOT NULL)
    )
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

#### Table 5: `custom_foods`

```sql
CREATE TABLE custom_foods (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    brand VARCHAR(255),
    serving_size DECIMAL(10,2) NOT NULL,
    serving_size_unit VARCHAR(50) NOT NULL,
    household_serving VARCHAR(100),

    -- Nutritional values
    calories DECIMAL(10,2) NOT NULL,
    protein DECIMAL(10,2) NOT NULL,
    carbohydrate DECIMAL(10,2) NOT NULL,
    total_fat DECIMAL(10,2) NOT NULL,
    fiber DECIMAL(10,2),
    sugar DECIMAL(10,2),
    saturated_fat DECIMAL(10,2),
    sodium DECIMAL(10,2),

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

    FULLTEXT KEY idx_name (name, brand)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

#### Table 6: `recipes`

```sql
CREATE TABLE recipes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    servings INT NOT NULL,
    instructions TEXT,
    notes TEXT,

    -- Cached totals (computed from ingredients)
    total_calories DECIMAL(10,2),
    total_protein DECIMAL(10,2),
    total_carbohydrate DECIMAL(10,2),
    total_fat DECIMAL(10,2),

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

    FULLTEXT KEY idx_name (name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

#### Table 7: `recipe_ingredients`

```sql
CREATE TABLE recipe_ingredients (
    id INT AUTO_INCREMENT PRIMARY KEY,
    recipe_id INT NOT NULL,

    -- Food reference (one of two)
    fdc_id INT,
    custom_food_id INT,

    quantity DECIMAL(10,2) NOT NULL,
    unit VARCHAR(50) NOT NULL,
    gram_weight DECIMAL(10,2),

    FOREIGN KEY (recipe_id) REFERENCES recipes(id) ON DELETE CASCADE,
    FOREIGN KEY (fdc_id) REFERENCES usda_foods(fdc_id) ON DELETE CASCADE,
    FOREIGN KEY (custom_food_id) REFERENCES custom_foods(id) ON DELETE CASCADE,

    INDEX idx_recipe (recipe_id),

    -- Ensure only one food reference is set
    CHECK (
        (fdc_id IS NOT NULL AND custom_food_id IS NULL) OR
        (fdc_id IS NULL AND custom_food_id IS NOT NULL)
    )
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

### Database Indexes Strategy

```sql
-- Food search optimization
ALTER TABLE usda_foods ADD FULLTEXT INDEX idx_food_search (description, brand_name, brand_owner);

-- Date range queries
ALTER TABLE daily_logs ADD INDEX idx_date_range (log_date);

-- Meal entry lookups
ALTER TABLE meal_entries ADD INDEX idx_daily_log_meal_type (daily_log_id, meal_type);

-- Recipe ingredient lookups
ALTER TABLE recipe_ingredients ADD INDEX idx_recipe_food (recipe_id, fdc_id, custom_food_id);
```

---

## Database Access Layer

### Connection Management

```csharp
// Data/DatabaseConnection.cs
using MySqlConnector;
using System;

namespace MealTracker.Core.Data
{
    public class DatabaseConnection : IDisposable
    {
        private readonly string _connectionString;
        private MySqlConnection? _connection;

        public DatabaseConnection(string connectionString)
        {
            _connectionString = connectionString;
        }

        public MySqlConnection GetConnection()
        {
            if (_connection == null || _connection.State != System.Data.ConnectionState.Open)
            {
                _connection = new MySqlConnection(_connectionString);
                _connection.Open();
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
            // Load from appsettings.json or environment variables
            return new MySqlConnectionStringBuilder
            {
                Server = "localhost",
                Database = "meal_tracker",
                UserID = "meal_tracker_user",
                Password = "your_secure_password",
                Port = 3306,
                CharacterSet = "utf8mb4",
                ConnectionTimeout = 30,
                AllowUserVariables = true
            }.ToString();
        }
    }
}
```

### Repository Pattern (No ORM)

```csharp
// Data/Repositories/MacroGoalRepository.cs
using MySqlConnector;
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
        Task<int> CreateAsync(MacroGoal goal);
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

            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT id, name, protein_grams, carbs_grams, fat_grams,
                       calories, is_active, created_at, updated_at
                FROM macro_goals
                ORDER BY is_active DESC, created_at DESC";

            using var command = new MySqlCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                goals.Add(new MacroGoal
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
                });
            }

            return goals;
        }

        public async Task<MacroGoal?> GetActiveAsync()
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT id, name, protein_grams, carbs_grams, fat_grams,
                       calories, is_active, created_at, updated_at
                FROM macro_goals
                WHERE is_active = TRUE
                LIMIT 1";

            using var command = new MySqlCommand(sql, connection);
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

        public async Task<int> CreateAsync(MacroGoal goal)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                INSERT INTO macro_goals (name, protein_grams, carbs_grams, fat_grams, is_active)
                VALUES (@name, @protein, @carbs, @fat, @isActive);
                SELECT LAST_INSERT_ID();";

            using var command = new MySqlCommand(sql, connection);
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
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                UPDATE macro_goals
                SET name = @name,
                    protein_grams = @protein,
                    carbs_grams = @carbs,
                    fat_grams = @fat,
                    is_active = @isActive
                WHERE id = @id";

            using var command = new MySqlCommand(sql, connection);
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
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = "DELETE FROM macro_goals WHERE id = @id";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> SetActiveAsync(int id)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // Deactivate all goals
                var deactivateSql = "UPDATE macro_goals SET is_active = FALSE";
                using (var deactivateCommand = new MySqlCommand(deactivateSql, connection, transaction))
                {
                    await deactivateCommand.ExecuteNonQueryAsync();
                }

                // Activate the selected goal
                var activateSql = "UPDATE macro_goals SET is_active = TRUE WHERE id = @id";
                using (var activateCommand = new MySqlCommand(activateSql, connection, transaction))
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
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT id, name, protein_grams, carbs_grams, fat_grams,
                       calories, is_active, created_at, updated_at
                FROM macro_goals
                WHERE id = @id";

            using var command = new MySqlCommand(sql, connection);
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
using MySqlConnector;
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

            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            // Use MySQL FULLTEXT search for fast searching
            var sql = @"
                SELECT fdc_id, description, data_type, brand_owner, brand_name,
                       serving_size, serving_size_unit, household_serving,
                       calories, protein, carbohydrate, total_fat, fiber,
                       sugar, saturated_fat, sodium,
                       MATCH(description, brand_name) AGAINST(@query IN NATURAL LANGUAGE MODE) AS relevance
                FROM usda_foods
                WHERE MATCH(description, brand_name) AGAINST(@query IN NATURAL LANGUAGE MODE)
                ORDER BY relevance DESC, description
                LIMIT @limit";

            using var command = new MySqlCommand(sql, connection);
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
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT fdc_id, description, data_type, brand_owner, brand_name,
                       serving_size, serving_size_unit, household_serving,
                       calories, protein, carbohydrate, total_fat, fiber,
                       sugar, saturated_fat, sodium
                FROM usda_foods
                WHERE fdc_id = @fdcId";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@fdcId", fdcId);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapToUSDAFood(reader);
            }

            return null;
        }

        private USDAFood MapToUSDAFood(MySqlDataReader reader)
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
    "Server": "localhost",
    "Port": 3306,
    "Database": "meal_tracker",
    "UserId": "meal_tracker_user",
    "Password": "your_secure_password",
    "CharSet": "utf8mb4"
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

The USDA FoodData Central database will be imported from CSV files into MySQL.

### Database Setup Script

```bash
#!/bin/bash
# scripts/setup_database.sh

echo "Setting up Meal Tracker database..."

# Create database and user
mysql -u root -p << EOF
CREATE DATABASE IF NOT EXISTS meal_tracker
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

CREATE USER IF NOT EXISTS 'meal_tracker_user'@'localhost'
    IDENTIFIED BY 'your_secure_password';

GRANT ALL PRIVILEGES ON meal_tracker.*
    TO 'meal_tracker_user'@'localhost';

FLUSH PRIVILEGES;
EOF

# Import schema
echo "Creating tables..."
mysql -u meal_tracker_user -p meal_tracker < database/schema.sql

echo "Database setup complete!"
```

### USDA Data Import Script

```python
#!/usr/bin/env python3
# scripts/import_usda_csv.py

import csv
import mysql.connector
from mysql.connector import Error
import sys
from pathlib import Path

def create_connection():
    """Create database connection"""
    try:
        connection = mysql.connector.connect(
            host='localhost',
            database='meal_tracker',
            user='meal_tracker_user',
            password='your_secure_password'
        )
        return connection
    except Error as e:
        print(f"Error connecting to MySQL: {e}")
        sys.exit(1)

def import_foods(connection, csv_file_path):
    """Import foods from USDA CSV file"""
    cursor = connection.cursor()

    insert_sql = """
        INSERT INTO usda_foods (
            fdc_id, description, data_type, brand_owner, brand_name,
            serving_size, serving_size_unit, household_serving,
            calories, protein, carbohydrate, total_fat, fiber,
            sugar, saturated_fat, sodium
        ) VALUES (
            %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s
        ) ON DUPLICATE KEY UPDATE
            description = VALUES(description),
            data_type = VALUES(data_type),
            brand_owner = VALUES(brand_owner),
            brand_name = VALUES(brand_name),
            serving_size = VALUES(serving_size),
            serving_size_unit = VALUES(serving_size_unit),
            household_serving = VALUES(household_serving),
            calories = VALUES(calories),
            protein = VALUES(protein),
            carbohydrate = VALUES(carbohydrate),
            total_fat = VALUES(total_fat),
            fiber = VALUES(fiber),
            sugar = VALUES(sugar),
            saturated_fat = VALUES(saturated_fat),
            sodium = VALUES(sodium)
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
        print("\nImport complete! Optimizing indexes...")

        cursor = connection.cursor()
        cursor.execute("OPTIMIZE TABLE usda_foods")
        cursor.close()

        print("Done!")
    except Exception as e:
        print(f"Error during import: {e}")
        sys.exit(1)
    finally:
        if connection.is_connected():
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
mysql -u meal_tracker_user -p -e "SELECT COUNT(*) FROM meal_tracker.usda_foods;"
```

---

## Performance Requirements

### Desktop App Performance

| Metric | Target | Notes |
|--------|--------|-------|
| App Launch (Cold) | < 2 seconds | Time to first screen |
| App Launch (Warm) | < 0.5 seconds | Subsequent launches |
| Screen Transition | < 0.2 seconds | MVVM navigation |
| Food Search (Local) | < 0.1 seconds | MySQL FULLTEXT search |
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
   - FULLTEXT indexes for food search
   - Composite indexes for common queries
   - Generated columns for computed values (calories)
   - Connection pooling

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
- [ ] Create MySQL schema
- [ ] Set up FULLTEXT indexes
- [ ] Import USDA database (~1M records)
- [ ] Create sample macro goals

**Desktop App**
- [ ] Create .NET solution with Avalonia UI
- [ ] Implement design system (AXAML styles)
- [ ] Create core data models
- [ ] Set up MySqlConnector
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
- [ ] Food search with FULLTEXT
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

### MySQL Installation

**Windows:**
```bash
# Download MySQL Installer from mysql.com
# Install MySQL Server 8.0
# Set root password during installation
```

**macOS:**
```bash
brew install mysql
brew services start mysql
mysql_secure_installation
```

**Linux (Ubuntu/Debian):**
```bash
sudo apt update
sudo apt install mysql-server
sudo mysql_secure_installation
```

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

```sql
-- Backup database
mysqldump -u meal_tracker_user -p meal_tracker > backup.sql

-- Restore database
mysql -u meal_tracker_user -p meal_tracker < backup.sql

-- Optimize tables
OPTIMIZE TABLE usda_foods, macro_goals, daily_logs, meal_entries;

-- Check index usage
SHOW INDEX FROM usda_foods;

-- Analyze query performance
EXPLAIN SELECT * FROM usda_foods WHERE MATCH(description) AGAINST('chicken');
```

### Troubleshooting

**Connection Issues:**
```bash
# Check MySQL is running
sudo systemctl status mysql

# Check user permissions
mysql -u root -p -e "SHOW GRANTS FOR 'meal_tracker_user'@'localhost';"
```

**Performance Issues:**
```sql
-- Check slow queries
SHOW FULL PROCESSLIST;

-- Enable slow query log
SET GLOBAL slow_query_log = 'ON';
SET GLOBAL long_query_time = 1;
```

### References

- [.NET Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [Avalonia UI Documentation](https://docs.avaloniaui.net/)
- [ReactiveUI Documentation](https://www.reactiveui.net/)
- [MySQL Documentation](https://dev.mysql.com/doc/)
- [MySqlConnector Documentation](https://mysqlconnector.net/)
- [USDA FoodData Central](https://fdc.nal.usda.gov/)

---

**Document Version:** 1.0
**Last Updated:** December 14, 2025
**Status:** Draft for Review
**Next Review:** After Phase 1 completion
