## ADDED Requirements

### Requirement: Daily Log View

The system SHALL display a daily log showing all meals and macro totals for a selected date.

#### Scenario: View today's log

- **WHEN** user opens the application
- **THEN** today's date is selected by default
- **AND** any existing meal entries for today are displayed
- **AND** macro totals are calculated and shown

#### Scenario: Empty day display

- **WHEN** no meals have been logged for the selected date
- **THEN** an empty state is displayed with prompt to add first meal
- **AND** macro totals show 0 for all values

#### Scenario: Meals grouped by type

- **WHEN** meals exist for a date
- **THEN** entries are grouped into sections: Breakfast, Lunch, Dinner, Snacks
- **AND** each section shows its subtotal

### Requirement: Macro Progress Display

The system SHALL show progress toward the active macro goal.

#### Scenario: Progress bars

- **WHEN** an active goal exists
- **THEN** progress bars display for protein, carbs, fat, and calories
- **AND** bars show percentage of target achieved
- **AND** numeric values show "current / target" format

#### Scenario: Goal exceeded indicator

- **WHEN** a macro value exceeds the target
- **THEN** the progress bar shows 100% filled
- **AND** a visual indicator (color change) shows the target was exceeded

#### Scenario: No goal progress display

- **WHEN** no active goal is set
- **THEN** only the current totals are displayed
- **AND** progress bars are hidden or show "No goal set"

### Requirement: Date Navigation

The system SHALL allow users to navigate between days.

#### Scenario: Navigate to previous day

- **WHEN** user clicks the previous day button
- **THEN** the view updates to show the previous day's log
- **AND** the date display updates accordingly

#### Scenario: Navigate to next day

- **WHEN** user clicks the next day button
- **THEN** the view updates to show the next day's log
- **AND** navigation beyond today is allowed (for planning)

#### Scenario: Select specific date

- **WHEN** user clicks on the date display
- **THEN** a date picker is shown
- **AND** user can select any date to view

#### Scenario: Daily log auto-creation

- **WHEN** user navigates to a date without an existing log
- **THEN** a new daily_log record is created automatically
- **AND** the current active goal is associated with the log
