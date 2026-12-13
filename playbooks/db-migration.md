# Playbook: database schema change

The schema is created by `EnsureCreatedAsync()` today. There is no migration mechanism yet.
The first schema change must start with a decision, not with code.

1. Planner gives options with pros and cons, for example:
   - `PRAGMA user_version` plus ordered SQL scripts run at startup (small, no new dependency).
   - A migration library (more features, new dependency to learn and maintain).
   - EF Core migrations (needs EF Core; a large change from plain ADO.NET).
   The owner decides. Record the decision in `memory/MEMORY.md`.
2. Researcher checks SQLite limits for the change (ALTER TABLE supports only some operations; table rebuild may be needed).
3. Branch `db/<short-name>`.
4. Builder writes a test that creates the OLD schema in a temporary database, inserts synthetic rows, runs the migration, and checks the NEW schema and the kept data.
5. Each migration runs in one transaction. It is forward-only and safe to run once.
6. Never run a migration against the real database file from an agent session. The owner makes a backup first.
7. Reviewer checks data loss risk, transaction use and the version number.
