# Team memory

What the agent team learned. The session-start hook loads the first 60 lines of this file.
Keep entries short, dated and factual. Remove entries that are no longer true.
Do not write personal financial data, amounts or account names here.

## Decisions
- 2026-12-13: Stack is .NET 10, WPF, SQLite (Microsoft.Data.Sqlite, plain ADO.NET), xUnit.
- 2026-12-13: Default branch is `master`. Agents never push or merge.
- 2026-12-13: Hooks are PowerShell scripts (`.claude/hooks/*.ps1`), run with `powershell.exe` so they work on Windows without Git Bash.

## Lessons
- (none yet)

## Open questions
- Schema migration approach is not chosen yet (see `playbooks/db-migration.md`).
- `.gitignore` does not yet ignore `*.db` and `*.sqlite`.
