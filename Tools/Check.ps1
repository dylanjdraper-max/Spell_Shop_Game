$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    $tables = Get-ChildItem Assets\StreamingAssets -File |
        Where-Object Extension -ne '.meta' | Select-Object -ExpandProperty Name
    $expected = 'Catalogue.psv','Courses.csv','Sections.csv','Visits.csv'
    if (Compare-Object $tables $expected) { throw 'Review the active data tables before building.' }
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (!(Test-Path $compiler)) { $compiler = (Get-Command csc.exe).Source }
    [IO.Directory]::CreateDirectory("$PWD\Builds") | Out-Null
    & $compiler /nologo /out:Builds\RulesCheck.exe Assets\ShopData.cs Assets\ShopValidation.cs Assets\ShopSave.cs Tests\Orders.cs Tests\Integrity.cs
    if ($LASTEXITCODE) { throw 'Rules compilation failed.' }
    & .\Builds\RulesCheck.exe
    if ($LASTEXITCODE) { throw 'Order simulation failed.' }
} finally {
    Pop-Location
}
