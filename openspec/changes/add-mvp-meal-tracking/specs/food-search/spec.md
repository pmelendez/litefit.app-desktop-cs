## ADDED Requirements

### Requirement: USDA Food Search

The system SHALL provide full-text search against the USDA FoodData Central database.

#### Scenario: Search by food description

- **WHEN** user searches for "chicken breast"
- **THEN** foods with matching descriptions are returned
- **AND** results are ranked by relevance
- **AND** response time is less than 100ms

#### Scenario: Search by brand name

- **WHEN** user searches for a brand name like "Kirkland"
- **THEN** foods with matching brand names are returned
- **AND** results include the brand information

#### Scenario: Partial word matching

- **WHEN** user searches for "chick"
- **THEN** foods containing words starting with "chick" are returned
- **AND** "chicken", "chickpea", etc. are included in results

#### Scenario: Empty search query

- **WHEN** user provides an empty search query
- **THEN** no results are returned
- **AND** no error occurs

#### Scenario: Search result limit

- **WHEN** search matches many foods
- **THEN** results are limited to a configurable maximum (default 50)
- **AND** most relevant results are returned first

### Requirement: Food Details

The system SHALL display complete nutritional information for USDA foods.

#### Scenario: Nutritional values displayed

- **WHEN** a food is selected from search results
- **THEN** the following values are shown: calories, protein, carbohydrates, total fat
- **AND** additional values are shown if available: fiber, sugar, saturated fat, sodium

#### Scenario: Serving size information

- **WHEN** a food has serving size data
- **THEN** the serving size and unit are displayed
- **AND** household serving description is shown if available

### Requirement: USDA Data Import

The system SHALL support importing USDA FoodData Central data from CSV files.

#### Scenario: Bulk import from CSV

- **WHEN** user runs the import script with a valid USDA CSV file
- **THEN** foods are inserted into the database in batches
- **AND** progress is reported during import
- **AND** FTS5 index is rebuilt after import

#### Scenario: Import handles duplicates

- **WHEN** a food with the same fdc_id already exists
- **THEN** the existing record is updated (upsert)
- **AND** no duplicate records are created
