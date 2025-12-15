#!/bin/bash
# Setup script for MealTracker SQLite database

set -e

echo "Setting up MealTracker SQLite database..."

# Determine database directory based on OS
if [[ "$OSTYPE" == "darwin"* ]]; then
    # macOS
    DB_DIR="$HOME/Library/Application Support/MealTracker"
elif [[ "$OSTYPE" == "msys" ]] || [[ "$OSTYPE" == "win32" ]]; then
    # Windows (Git Bash)
    DB_DIR="$APPDATA/MealTracker"
else
    # Linux
    if [ -n "$XDG_DATA_HOME" ]; then
        DB_DIR="$XDG_DATA_HOME/MealTracker"
    else
        DB_DIR="$HOME/.local/share/MealTracker"
    fi
fi

DB_FILE="$DB_DIR/mealtracker.db"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SCHEMA_FILE="$SCRIPT_DIR/../database/schema.sql"

# Create directory if it doesn't exist
mkdir -p "$DB_DIR"

# Check if schema file exists
if [ ! -f "$SCHEMA_FILE" ]; then
    echo "Error: Schema file not found at $SCHEMA_FILE"
    exit 1
fi

# Check if database already exists
if [ -f "$DB_FILE" ]; then
    echo "Database already exists at: $DB_FILE"
    read -p "Do you want to recreate it? This will delete all data. (y/N) " -n 1 -r
    echo
    if [[ ! $REPLY =~ ^[Yy]$ ]]; then
        echo "Keeping existing database."
        exit 0
    fi
    rm -f "$DB_FILE"
    rm -f "$DB_FILE-shm"
    rm -f "$DB_FILE-wal"
fi

# Create database and apply schema
echo "Creating database at: $DB_FILE"
sqlite3 "$DB_FILE" < "$SCHEMA_FILE"

# Enable WAL mode
sqlite3 "$DB_FILE" "PRAGMA journal_mode=WAL;"

echo ""
echo "Database setup complete!"
echo "Database path: $DB_FILE"
echo "Database size: $(du -h "$DB_FILE" | cut -f1)"
echo ""
echo "Next steps:"
echo "1. Download USDA FoodData Central CSV from:"
echo "   https://fdc.nal.usda.gov/download-datasets.html"
echo ""
echo "2. Import the data:"
echo "   python3 $SCRIPT_DIR/import_usda_csv.py /path/to/food.csv"
