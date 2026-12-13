# Playbook: new feature

Use for new behavior: a screen, a report, an import step, an export.

1. Router -> planner. The planner writes the goal, affected files and steps with tests.
2. If the plan depends on unknown APIs or the backup format -> researcher.
3. The owner accepts the plan (or picks an option).
4. Create a branch `feature/<short-name>` from the current base branch.
5. Builder works test-first, one step per commit. Skills: xunit-testing, plus wpf-mvvm or sqlite-data.
6. Builder runs dotnet-build-test. All green, zero warnings.
7. Reviewer reviews `git diff master...HEAD`. Loop to the builder on CHANGES REQUESTED (max three loops).
8. Report (developer instructions, section 5). Add lessons to `memory/MEMORY.md`.

Done when: tests are green, the reviewer approves, and nothing is pushed without the owner.
