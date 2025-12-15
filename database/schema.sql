-- MealTracker SQLite Database Schema
-- Version: 1.0
-- Requires SQLite 3.35+ with FTS5 support

-- Enable foreign keys
PRAGMA foreign_keys = ON;

-- ============================================
-- Table: usda_foods
-- USDA FoodData Central records (~1M entries)
-- ============================================
CREATE TABLE IF NOT EXISTS usda_foods (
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

    created_at TEXT DEFAULT (datetime('now'))
);

-- FTS5 virtual table for full-text search on usda_foods
CREATE VIRTUAL TABLE IF NOT EXISTS usda_foods_fts USING fts5(
    description,
    brand_name,
    content='usda_foods',
    content_rowid='fdc_id'
);

-- Triggers to keep FTS index in sync with usda_foods
CREATE TRIGGER IF NOT EXISTS usda_foods_ai AFTER INSERT ON usda_foods BEGIN
    INSERT INTO usda_foods_fts(rowid, description, brand_name)
    VALUES (new.fdc_id, new.description, new.brand_name);
END;

CREATE TRIGGER IF NOT EXISTS usda_foods_ad AFTER DELETE ON usda_foods BEGIN
    INSERT INTO usda_foods_fts(usda_foods_fts, rowid, description, brand_name)
    VALUES('delete', old.fdc_id, old.description, old.brand_name);
END;

CREATE TRIGGER IF NOT EXISTS usda_foods_au AFTER UPDATE ON usda_foods BEGIN
    INSERT INTO usda_foods_fts(usda_foods_fts, rowid, description, brand_name)
    VALUES('delete', old.fdc_id, old.description, old.brand_name);
    INSERT INTO usda_foods_fts(rowid, description, brand_name)
    VALUES (new.fdc_id, new.description, new.brand_name);
END;

-- ============================================
-- Table: macro_goals
-- User's macronutrient targets
-- ============================================
CREATE TABLE IF NOT EXISTS macro_goals (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    protein_grams REAL NOT NULL,
    carbs_grams REAL NOT NULL,
    fat_grams REAL NOT NULL,
    -- Calories calculated: (protein * 4) + (carbs * 4) + (fat * 9)
    calories INTEGER GENERATED ALWAYS AS (
        CAST((protein_grams * 4) + (carbs_grams * 4) + (fat_grams * 9) AS INTEGER)
    ) STORED,
    is_active INTEGER DEFAULT 0 CHECK(is_active IN (0, 1)),
    created_at TEXT DEFAULT (datetime('now')),
    updated_at TEXT DEFAULT (datetime('now'))
);

CREATE INDEX IF NOT EXISTS idx_macro_goals_active ON macro_goals(is_active);

-- Trigger to update updated_at timestamp
CREATE TRIGGER IF NOT EXISTS macro_goals_updated AFTER UPDATE ON macro_goals BEGIN
    UPDATE macro_goals SET updated_at = datetime('now') WHERE id = NEW.id;
END;

-- ============================================
-- Table: daily_logs
-- One record per day for tracking
-- ============================================
CREATE TABLE IF NOT EXISTS daily_logs (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    log_date TEXT NOT NULL UNIQUE,
    macro_goal_id INTEGER,
    notes TEXT,
    created_at TEXT DEFAULT (datetime('now')),
    updated_at TEXT DEFAULT (datetime('now')),
    FOREIGN KEY (macro_goal_id) REFERENCES macro_goals(id) ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS idx_daily_logs_date ON daily_logs(log_date);

-- Trigger to update updated_at timestamp
CREATE TRIGGER IF NOT EXISTS daily_logs_updated AFTER UPDATE ON daily_logs BEGIN
    UPDATE daily_logs SET updated_at = datetime('now') WHERE id = NEW.id;
END;

-- ============================================
-- Table: custom_foods
-- User-created food items
-- ============================================
CREATE TABLE IF NOT EXISTS custom_foods (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    brand TEXT,
    serving_size REAL NOT NULL,
    serving_size_unit TEXT NOT NULL,
    household_serving TEXT,

    -- Nutritional values per serving
    calories REAL NOT NULL,
    protein REAL NOT NULL,
    carbohydrate REAL NOT NULL,
    total_fat REAL NOT NULL,
    fiber REAL,
    sugar REAL,
    saturated_fat REAL,
    sodium REAL,

    created_at TEXT DEFAULT (datetime('now')),
    updated_at TEXT DEFAULT (datetime('now'))
);

-- FTS5 virtual table for custom foods search
CREATE VIRTUAL TABLE IF NOT EXISTS custom_foods_fts USING fts5(
    name,
    brand,
    content='custom_foods',
    content_rowid='id'
);

-- Triggers to keep FTS index in sync
CREATE TRIGGER IF NOT EXISTS custom_foods_ai AFTER INSERT ON custom_foods BEGIN
    INSERT INTO custom_foods_fts(rowid, name, brand)
    VALUES (new.id, new.name, new.brand);
END;

CREATE TRIGGER IF NOT EXISTS custom_foods_ad AFTER DELETE ON custom_foods BEGIN
    INSERT INTO custom_foods_fts(custom_foods_fts, rowid, name, brand)
    VALUES('delete', old.id, old.name, old.brand);
END;

CREATE TRIGGER IF NOT EXISTS custom_foods_au AFTER UPDATE ON custom_foods BEGIN
    INSERT INTO custom_foods_fts(custom_foods_fts, rowid, name, brand)
    VALUES('delete', old.id, old.name, old.brand);
    INSERT INTO custom_foods_fts(rowid, name, brand)
    VALUES (new.id, new.name, new.brand);
END;

-- ============================================
-- Table: recipes
-- Multi-ingredient recipes
-- ============================================
CREATE TABLE IF NOT EXISTS recipes (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    servings INTEGER NOT NULL DEFAULT 1,
    instructions TEXT,
    notes TEXT,

    -- Cached totals (computed from ingredients)
    total_calories REAL,
    total_protein REAL,
    total_carbohydrate REAL,
    total_fat REAL,

    created_at TEXT DEFAULT (datetime('now')),
    updated_at TEXT DEFAULT (datetime('now'))
);

-- FTS5 virtual table for recipe search
CREATE VIRTUAL TABLE IF NOT EXISTS recipes_fts USING fts5(
    name,
    content='recipes',
    content_rowid='id'
);

-- Triggers to keep FTS index in sync
CREATE TRIGGER IF NOT EXISTS recipes_ai AFTER INSERT ON recipes BEGIN
    INSERT INTO recipes_fts(rowid, name) VALUES (new.id, new.name);
END;

CREATE TRIGGER IF NOT EXISTS recipes_ad AFTER DELETE ON recipes BEGIN
    INSERT INTO recipes_fts(recipes_fts, rowid, name) VALUES('delete', old.id, old.name);
END;

CREATE TRIGGER IF NOT EXISTS recipes_au AFTER UPDATE ON recipes BEGIN
    INSERT INTO recipes_fts(recipes_fts, rowid, name) VALUES('delete', old.id, old.name);
    INSERT INTO recipes_fts(rowid, name) VALUES (new.id, new.name);
END;

-- ============================================
-- Table: recipe_ingredients
-- Ingredients for each recipe
-- ============================================
CREATE TABLE IF NOT EXISTS recipe_ingredients (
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

CREATE INDEX IF NOT EXISTS idx_recipe_ingredients_recipe ON recipe_ingredients(recipe_id);

-- ============================================
-- Table: meal_entries
-- Individual food entries linked to daily logs
-- ============================================
CREATE TABLE IF NOT EXISTS meal_entries (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    daily_log_id INTEGER NOT NULL,
    meal_type TEXT NOT NULL CHECK(meal_type IN ('breakfast', 'lunch', 'dinner', 'snacks')),

    -- Food reference (one of three, enforced by CHECK constraint)
    fdc_id INTEGER,
    custom_food_id INTEGER,
    recipe_id INTEGER,

    -- Display name (cached for historical accuracy)
    food_name TEXT NOT NULL,

    quantity REAL NOT NULL,
    unit TEXT NOT NULL,
    gram_weight REAL,

    -- Cached nutritional values (for historical accuracy)
    calories REAL NOT NULL,
    protein REAL NOT NULL,
    carbohydrate REAL NOT NULL,
    total_fat REAL NOT NULL,
    fiber REAL,

    logged_at TEXT DEFAULT (datetime('now')),

    FOREIGN KEY (daily_log_id) REFERENCES daily_logs(id) ON DELETE CASCADE,
    FOREIGN KEY (fdc_id) REFERENCES usda_foods(fdc_id) ON DELETE SET NULL,
    FOREIGN KEY (custom_food_id) REFERENCES custom_foods(id) ON DELETE SET NULL,
    FOREIGN KEY (recipe_id) REFERENCES recipes(id) ON DELETE SET NULL,

    -- Ensure exactly one food reference is set
    CHECK (
        (fdc_id IS NOT NULL AND custom_food_id IS NULL AND recipe_id IS NULL) OR
        (fdc_id IS NULL AND custom_food_id IS NOT NULL AND recipe_id IS NULL) OR
        (fdc_id IS NULL AND custom_food_id IS NULL AND recipe_id IS NOT NULL)
    )
);

CREATE INDEX IF NOT EXISTS idx_meal_entries_daily_log ON meal_entries(daily_log_id, meal_type);
CREATE INDEX IF NOT EXISTS idx_meal_entries_logged_at ON meal_entries(logged_at);
