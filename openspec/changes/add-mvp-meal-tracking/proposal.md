# Change: Add MVP Meal Tracking

## Why

This is the first MVP release of the Meal Tracker desktop application. Users need a functional application to track their daily food intake and monitor progress toward their macronutrient goals. The MVP delivers the core value proposition: offline meal tracking with access to the USDA foods database.

## What Changes

### New Capabilities

- **data-persistence**: SQLite database schema, connection management, and repository infrastructure
- **food-search**: Full-text search (FTS5) against ~1M USDA food records
- **macro-goals**: Create, view, and set active macro goals (protein, carbs, fat targets)
- **daily-log**: View and navigate daily logs with aggregated macro totals
- **meal-entry**: Add, edit, and delete meal entries for breakfast, lunch, dinner, and snacks

### MVP Scope

**Included:**
- .NET 8 solution with Avalonia UI desktop application
- SQLite database with FTS5 full-text search
- USDA foods database import capability
- Macro goal management (CRUD, set active goal)
- Daily log view with macro progress visualization
- Food search with instant results
- Meal entry management (add/edit/delete)
- Date navigation between days
- Muted color theme design system

**Excluded (Post-MVP):**
- Custom foods creation
- Recipe builder
- Data import/export
- Advanced settings
- Onboarding wizard
- Keyboard shortcuts
- Unit/integration tests (will be added in follow-up)

## Impact

- **Affected specs**: Creates 5 new capability specs (data-persistence, food-search, macro-goals, daily-log, meal-entry)
- **Affected code**: Creates entire application from scratch
  - `src/MealTracker.Core/` - Models, repositories, data access
  - `src/MealTracker.Desktop/` - Avalonia UI views and view models
  - `database/` - Schema and import scripts

## Success Criteria

1. User can set a macro goal and see it reflected in the UI
2. User can search for foods and see results in <100ms
3. User can add a meal entry and see macros update immediately
4. User can navigate between days and see historical data
5. Application launches in <2 seconds cold start
