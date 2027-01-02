# Check a completed -shopPreview log. Fail on missed checks or managed errors.
param([Parameter(Mandatory=$true)][string]$Log)
$ErrorActionPreference='Stop'
$lines=Get-Content -LiteralPath $Log
$failures=$lines | Where-Object {$_ -match 'Exception|: False|Pickup failed|Crash!!!|Cannot save|Error:'}
if ($failures) { throw ($failures -join [Environment]::NewLine) }
$checks=@(
    'The Spell Shop 0.0.6 pre-alpha'
    'Architect layout round trip: True'
    'Architect history: True'
    'Architect original route: True'
    'Architect obstruction rejected: True'
    'Architect catalogue: True'
    'Counter relocation: True'
    'Decor selection: True'
    'Fixed pillars: True'
    'Architect selection: True'
    'Architect playtest: True'
    'Scenario restored: True'
    'Subject lock: True'
    'Phase and flight: True'
    'Home Bed: True'
    'Home Register: True'
    'Home Calendar: True'
    'Home Letter: True'
    'Home Compendium: True'
    'Illustrated bindings loaded: 264'
    'Save and recovery check: True'
    'Mode gate: True'
    'Upstairs exploration: True'
    'Staged shelf copies: True'
    'Live Compendium: True'
    'Morning sign: True'
    'Doors open: True'
    'Ledger opened: True'
    'Next morning: True'
    'Class list pickup: True'
    'Charlene assignment 1 passed: True'
    'Charlene assignment 2 passed: True'
    'Charlene assignment 3 passed: True'
    'Campaign restored: True'
    'Accessible book spines: 1320'
    'Counter staged: True'
    'Next class list on counter: True'
    'Daily close: True, sold 18, shelves 162'
    'Overnight restock: day 2, shelves 180'
)
if (@($lines | Where-Object {$_ -eq 'Stair traversal: True'}).Count -ne 4) { throw 'Check both staircases.' }
if (@($lines | Where-Object {$_ -match '^Spiral leg [01]: True'}).Count -ne 2) {throw 'Check spiral staircase.'}
foreach ($check in $checks) {
    if ($lines -notcontains $check) { throw "Missing preview checkpoint $check" }
}
Write-Host "$($checks.Count) player checkpoints passed."
