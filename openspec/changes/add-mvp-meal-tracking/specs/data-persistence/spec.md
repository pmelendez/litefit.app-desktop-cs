## ADDED Requirements

### Requirement: Database Schema

The system SHALL provide a SQLite database schema that stores all application data locally.

#### Scenario: Schema includes core tables

- **WHEN** the database is initialized
- **THEN** the following tables exist: `usda_foods`, `macro_goals`, `daily_logs`, `meal_entries`, `custom_foods`, `recipes`, `recipe_ingredients`
- **AND** all tables have appropriate primary keys and foreign key constraints

#### Scenario: FTS5 virtual tables for search

- **WHEN** the database is initialized
- **THEN** FTS5 virtual tables exist for `usda_foods_fts`, `custom_foods_fts`, and `recipes_fts`
- **AND** triggers keep the FTS indexes synchronized with content tables

#### Scenario: Foreign keys enforced

- **WHEN** a connection is opened
- **THEN** `PRAGMA foreign_keys = ON` is executed
- **AND** referential integrity is enforced for all foreign key relationships

### Requirement: Connection Management

The system SHALL manage SQLite database connections with proper resource handling.

#### Scenario: Database file location

- **WHEN** the application starts
- **THEN** the database is stored in the user's application data directory
- **AND** the directory is created if it does not exist

#### Scenario: WAL mode enabled

- **WHEN** a connection is opened
- **THEN** WAL journal mode is used for better concurrent read performance

#### Scenario: Connection cleanup

- **WHEN** a database operation completes
- **THEN** the connection is properly disposed
- **AND** no connection leaks occur

### Requirement: Repository Pattern

The system SHALL use the repository pattern for all data access operations.

#### Scenario: Repository interface

- **WHEN** a repository is implemented
- **THEN** it implements a corresponding interface (e.g., `IMacroGoalRepository`)
- **AND** the interface defines all CRUD operations

#### Scenario: Parameterized queries

- **WHEN** a repository executes a query
- **THEN** all user-provided values use parameterized queries
- **AND** SQL injection is prevented

#### Scenario: Async operations

- **WHEN** a repository method performs database I/O
- **THEN** it uses async/await pattern
- **AND** the method name ends with `Async`
