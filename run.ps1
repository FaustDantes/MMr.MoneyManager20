<#
.SYNOPSIS
  Launch the MMr.MoneyManager20 agent team in Claude Code.
.EXAMPLE
  ./run.ps1 "Add a monthly totals view to the dashboard"
  ./run.ps1 -Playbook bugfix "Category list is empty after restart"
  ./run.ps1 -Headless "Review the current branch"
#>
param(
    [Parameter(Mandatory = $true, Position = 0)] [string] $Task,
    [ValidateSet('feature', 'bugfix', 'db-migration')] [string] $Playbook = 'feature',
    [switch] $Headless
)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

if (-not (Get-Command claude -ErrorAction SilentlyContinue)) {
    Write-Error 'Claude Code (claude) is not on PATH. Install it first.'
}

$prompt = @"
Use the router agent to run this task with the team in .claude/agents.
Follow playbooks/$Playbook.md and .claude/CLAUDE.md.
Task: $Task
"@

if ($Headless) {
    # Print mode: runs once and prints the result. Permissions from .claude/settings.json apply.
    claude -p $prompt
} else {
    claude $prompt
}
