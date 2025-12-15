#!/usr/bin/env python3
"""
USDA FoodData Central Import Script
Imports food data from CSV files into SQLite database.

Usage:
    python3 import_usda_csv.py <path_to_usda_csv>

The CSV should have the following columns (USDA FoodData Central format):
    fdc_id, description, data_type, brand_owner, brand_name,
    serving_size, serving_size_unit, household_serving,
    calories, protein, carbohydrate, total_fat, fiber,
    sugar, saturated_fat, sodium
"""

import csv
import sqlite3
import sys
import os
import argparse
from pathlib import Path


def get_database_path():
    """Get the database path based on OS."""
    if sys.platform == "win32":
        app_data = os.environ.get("APPDATA", "")
        return os.path.join(app_data, "MealTracker", "mealtracker.db")
    elif sys.platform == "darwin":
        home = os.path.expanduser("~")
        return os.path.join(home, "Library", "Application Support", "MealTracker", "mealtracker.db")
    else:
        # Linux and other Unix-like systems
        xdg_data_home = os.environ.get("XDG_DATA_HOME")
        if xdg_data_home:
            return os.path.join(xdg_data_home, "MealTracker", "mealtracker.db")
        home = os.path.expanduser("~")
        return os.path.join(home, ".local", "share", "MealTracker", "mealtracker.db")


def create_connection(db_path=None):
    """Create database connection."""
    if db_path is None:
        db_path = get_database_path()

    # Ensure directory exists
    db_dir = os.path.dirname(db_path)
    os.makedirs(db_dir, exist_ok=True)

    try:
        connection = sqlite3.connect(db_path)
        print(f"Connected to database: {db_path}")
        return connection
    except Exception as e:
        print(f"Error connecting to SQLite: {e}")
        sys.exit(1)


def safe_float(value):
    """Convert value to float, returning None if empty or invalid."""
    if value is None or value == "":
        return None
    try:
        return float(value)
    except (ValueError, TypeError):
        return None


def safe_int(value):
    """Convert value to int, returning None if empty or invalid."""
    if value is None or value == "":
        return None
    try:
        return int(float(value))  # Handle values like "123.0"
    except (ValueError, TypeError):
        return None


def import_foods(connection, csv_file_path):
    """Import foods from USDA CSV file."""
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

    with open(csv_file_path, "r", encoding="utf-8") as csvfile:
        reader = csv.DictReader(csvfile)
        batch = []
        batch_size = 1000
        total_imported = 0

        for row in reader:
            # Map CSV columns to database columns
            # Handle different possible column names
            values = (
                safe_int(row.get("fdc_id") or row.get("fdcId")),
                row.get("description", ""),
                row.get("data_type") or row.get("dataType"),
                row.get("brand_owner") or row.get("brandOwner"),
                row.get("brand_name") or row.get("brandName"),
                safe_float(row.get("serving_size") or row.get("servingSize")),
                row.get("serving_size_unit") or row.get("servingSizeUnit"),
                row.get("household_serving") or row.get("householdServingFullText"),
                safe_float(row.get("calories") or row.get("energy")),
                safe_float(row.get("protein")),
                safe_float(row.get("carbohydrate") or row.get("carbohydrates")),
                safe_float(row.get("total_fat") or row.get("totalFat") or row.get("fat")),
                safe_float(row.get("fiber")),
                safe_float(row.get("sugar") or row.get("sugars")),
                safe_float(row.get("saturated_fat") or row.get("saturatedFat")),
                safe_float(row.get("sodium")),
            )

            # Skip if no fdc_id
            if values[0] is None:
                continue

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
    return total_imported


def rebuild_fts_index(connection):
    """Rebuild the FTS5 index."""
    print("Rebuilding FTS5 index...")
    cursor = connection.cursor()
    cursor.execute("INSERT INTO usda_foods_fts(usda_foods_fts) VALUES('rebuild')")
    connection.commit()
    cursor.close()
    print("FTS5 index rebuilt successfully!")


def main():
    parser = argparse.ArgumentParser(
        description="Import USDA FoodData Central data into SQLite database"
    )
    parser.add_argument(
        "--food-csv",
        type=str,
        required=True,
        help="Path to USDA food.csv file"
    )
    parser.add_argument(
        "--nutrient-csv",
        type=str,
        help="Path to USDA food_nutrient.csv file (optional)"
    )
    parser.add_argument(
        "--db",
        type=str,
        help="Path to SQLite database file (optional)"
    )

    args = parser.parse_args()

    csv_file = Path(args.food_csv)

    if not csv_file.exists():
        print(f"Error: File not found: {csv_file}")
        sys.exit(1)

    connection = create_connection(args.db)

    try:
        # Enable foreign keys
        connection.execute("PRAGMA foreign_keys = ON")

        total = import_foods(connection, csv_file)

        if total > 0:
            rebuild_fts_index(connection)

        print("\nImport complete!")
        print(f"Total foods in database: {total}")

        # Print database size
        final_db_path = get_database_path() if args.db is None else args.db
        if os.path.exists(final_db_path):
            size_mb = os.path.getsize(final_db_path) / (1024 * 1024)
            print(f"Database size: {size_mb:.2f} MB")

    except Exception as e:
        print(f"Error during import: {e}")
        sys.exit(1)
    finally:
        connection.close()


if __name__ == "__main__":
    main()
