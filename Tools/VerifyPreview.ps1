# Check a completed -shopPreview log. Fail on missed checks or managed errors.
param([Parameter(Mandatory=$true)][string]$Log)
$ErrorActionPreference='Stop'
$lines=Get-Content -LiteralPath $Log
$failures=$lines | Where-Object {$_ -match 'Exception|: False|Pickup failed|Crash!!!|Cannot save|Error:'}
if ($failures) { throw ($failures -join [Environment]::NewLine) }
$checks=@(
    'The Spell Shop 0.0.2 pre-alpha'
    'Illustrated bindings loaded: 200'
    'Save and recovery check: True'
    'Morning sign: True'
    'Doors open: True'
    'Ledger opened: True'
    'Next morning: True'
    'Class list pickup: True'
    'Charlene assignment 1 passed: True'
    'Charlene assignment 2 passed: True'
    'Charlene assignment 3 passed: True'
    'Campaign restored: True'
    'Accessible book spines: 1000'
    'Counter staged: True'
    'Next class list on counter: True'
    'Daily close: True, sold 18, shelves 77'
    'Overnight restock: day 2, shelves 95'
)
if (@($lines | Where-Object {$_ -eq 'Stair traversal: True'}).Count -ne 4) { throw 'Check both staircases.' }
foreach ($check in $checks) {
    if ($lines -notcontains $check) { throw "Missing preview checkpoint $check" }
}
Write-Host "$($checks.Count) player checkpoints passed."
