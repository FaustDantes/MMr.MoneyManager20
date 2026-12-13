# Playbook: bug fix

Learning mode applies: investigation -> diagnosis -> fix.

1. Ask the owner what evidence exists: steps, stack trace, log, screenshot, sample input (synthetic).
2. Planner lists likely root causes. For each, the evidence that confirms or rejects it.
3. Reproduce the bug with a failing test first. No failing test, no fix.
4. Confirm the root cause. State it as a fact only when the evidence supports it.
5. Create a branch `bugfix/<short-name>`. Builder makes the smallest fix that turns the test green.
6. Run the full suite (dotnet-build-test).
7. Reviewer checks the fix and looks for the same bug pattern in other places.
8. Report with these sections: Root Cause Analysis, Debug Plan, Fix Explanation, Prevention Strategy.
9. Add the lesson to `memory/MEMORY.md` if it can happen again.
