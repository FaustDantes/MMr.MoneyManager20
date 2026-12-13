# MMr.MoneyManager20
Application for managing money and integrating with 3th party mobile app

## Agent team

This repository contains a Claude Code agent team for development work.

```
.claude/
  CLAUDE.md           rules and style
  settings.json       permissions and hook registration
  hooks/              guardrails (PowerShell)
    session-start.ps1   load branch, recent commits and team memory
    pre-tool-use.ps1    block push, rm -rf, db/secret files, warning suppression
    post-tool-use.ps1   record edited files, remind about tests
    stop.ps1            run dotnet test when code changed
  agents/             the team
    router.md           picks the next step
    planner.md          makes the plan
    researcher.md       finds facts
    builder.md          writes code and tests (uses docs/agents/dotnet-desktop-developer.md)
    reviewer.md         finds weak spots
  skills/             reusable abilities
    dotnet-build-test, wpf-mvvm, sqlite-data, xunit-testing
playbooks/            repeat jobs: feature, bugfix, db-migration
memory/MEMORY.md      what the team learned
run.ps1               launch the team: ./run.ps1 "task text"
```
