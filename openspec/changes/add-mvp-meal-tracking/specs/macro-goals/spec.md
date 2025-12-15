## ADDED Requirements

### Requirement: Macro Goal Creation

The system SHALL allow users to create macro goals with target values for protein, carbohydrates, and fat.

#### Scenario: Create new goal

- **WHEN** user creates a macro goal with name "Cutting", protein 180g, carbs 200g, fat 60g
- **THEN** the goal is saved to the database
- **AND** calories are automatically calculated as (180*4 + 200*4 + 60*9) = 2060

#### Scenario: Goal name required

- **WHEN** user attempts to create a goal without a name
- **THEN** validation fails
- **AND** an error message is displayed

#### Scenario: Macro values must be non-negative

- **WHEN** user enters a negative value for any macro
- **THEN** validation fails
- **AND** an error message is displayed

### Requirement: Macro Goal Management

The system SHALL allow users to view, edit, and delete macro goals.

#### Scenario: List all goals

- **WHEN** user navigates to goals view
- **THEN** all saved goals are displayed
- **AND** the active goal is highlighted

#### Scenario: Edit existing goal

- **WHEN** user edits a goal's macro values
- **THEN** the changes are saved
- **AND** calories are recalculated

#### Scenario: Delete goal

- **WHEN** user deletes a goal
- **THEN** the goal is removed from the database
- **AND** associated daily logs retain their historical goal reference (SET NULL)

### Requirement: Active Goal Selection

The system SHALL allow users to set one goal as active at a time.

#### Scenario: Set active goal

- **WHEN** user sets a goal as active
- **THEN** the selected goal becomes active
- **AND** any previously active goal is deactivated
- **AND** this happens atomically in a transaction

#### Scenario: Active goal displayed on dashboard

- **WHEN** an active goal exists
- **THEN** the goal name and targets are displayed on the main dashboard
- **AND** progress bars show current vs target values

#### Scenario: No active goal

- **WHEN** no goal is set as active
- **THEN** the dashboard shows a prompt to create or select a goal
- **AND** meal tracking still functions without targets
