## ADDED Requirements

### Requirement: Add Meal Entry

The system SHALL allow users to add food items to their daily log.

#### Scenario: Add food from search

- **WHEN** user searches for a food and selects it
- **THEN** an add meal dialog opens
- **AND** user can specify quantity, unit, and meal type

#### Scenario: Select meal type

- **WHEN** adding a meal entry
- **THEN** user can select from: Breakfast, Lunch, Dinner, Snacks
- **AND** the default is based on current time of day

#### Scenario: Specify quantity

- **WHEN** adding a meal entry
- **THEN** user enters a quantity (e.g., 150)
- **AND** user selects a unit (e.g., grams, serving)
- **AND** gram weight is calculated if unit is not grams

#### Scenario: Nutritional values cached

- **WHEN** a meal entry is saved
- **THEN** the calculated nutritional values are stored in the meal_entry record
- **AND** values are based on the quantity and food's per-100g values
- **AND** values do not change if the source food is later modified

#### Scenario: Daily totals updated

- **WHEN** a meal entry is added
- **THEN** the daily log view updates immediately
- **AND** macro totals reflect the new entry

### Requirement: Edit Meal Entry

The system SHALL allow users to edit existing meal entries.

#### Scenario: Edit quantity

- **WHEN** user edits an entry's quantity
- **THEN** nutritional values are recalculated
- **AND** daily totals are updated

#### Scenario: Change meal type

- **WHEN** user moves an entry to a different meal type
- **THEN** the entry appears under the new meal section
- **AND** section subtotals are updated

### Requirement: Delete Meal Entry

The system SHALL allow users to delete meal entries.

#### Scenario: Delete single entry

- **WHEN** user deletes a meal entry
- **THEN** the entry is removed from the database
- **AND** daily totals are recalculated
- **AND** the UI updates immediately

#### Scenario: Confirm deletion

- **WHEN** user initiates deletion
- **THEN** a confirmation is requested (or undo is available)
- **AND** accidental deletions can be recovered

### Requirement: Meal Entry Display

The system SHALL display meal entries with relevant information.

#### Scenario: Entry card content

- **WHEN** a meal entry is displayed
- **THEN** the food name, quantity, and unit are shown
- **AND** calories and primary macros (P/C/F) are displayed
- **AND** brand name is shown if available

#### Scenario: Compact list view

- **WHEN** multiple entries exist in a meal section
- **THEN** entries are displayed in a scrollable list
- **AND** each entry can be tapped/clicked to edit or delete
