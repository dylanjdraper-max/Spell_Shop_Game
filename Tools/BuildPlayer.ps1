# Recompile scripts for the tested Mono player. Any scene, asset or package
# changes require a full Unity build via ShopBuild.Windows instead.
param(
    [switch]$Development,
    [string]$Template = 'Builds\VerifiedPlayer',
    [string]$Output = 'Builds\Playtest-0.0.6',
    [string]$Editor = 'D:\Unity\6000.0.62f1\Editor'
)
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    & .\Tools\Check.ps1
    if ([IO.Path]::IsPathRooted($Output) -or ($Output -split "[/\\]") -contains "..") { throw "Output must be a relative project path." }
    $src = (Resolve-Path -LiteralPath $Template).Path
    $dest = [IO.Path]::GetFullPath((Join-Path $pwd $Output))
    if ((Test-Path $dest) -or $dest.StartsWith($src + '\',[StringComparison]::OrdinalIgnoreCase)) { throw 'Choose an unused output directory outside the template.' }
    $managed = 'SpellShop_Data\Managed'
    $data = 'SpellShop_Data\StreamingAssets'
    $dll = 'Assembly-CSharp.dll'
    $compiler = "$Editor\Data\DotNetSdkRoslyn\csc.dll"
    $dotnet = "$Editor\Data\NetCoreRuntime\dotnet.exe"
    foreach ($path in "$src\SpellShop.exe","$src\$managed\$dll",$compiler,$dotnet) {
        if (!(Test-Path -LiteralPath $path)) { throw "Missing $path" }
    }
    $files = Get-ChildItem -LiteralPath $src -Recurse -File
    foreach ($file in $files) {
        $rel = $file.FullName.Substring($src.Length+1)
        if ($rel -notmatch '^(D3D12\\|MonoBleedingEdge\\|SpellShop_Data\\|SpellShop\.exe$|UnityCrashHandler64\.exe$|UnityPlayer\.dll$)') { continue }
        if ($rel -eq "$managed\$dll" -or $rel.StartsWith("$data\") -or $rel -match '\.(log|png|pdb)$') { continue }
        $target = Join-Path $dest $rel
        [IO.Directory]::CreateDirectory((Split-Path $target)) | Out-Null
        [IO.File]::Copy($file.FullName,$target,$false)
    }
    [IO.Directory]::CreateDirectory("$dest\$data") | Out-Null
    foreach ($file in Get-ChildItem Assets\StreamingAssets -File | Where-Object Extension -ne '.meta') {
        [IO.File]::Copy($file.FullName,"$dest\$data\$($file.Name)",$false)
    }
    [IO.File]::Copy("$pwd\Assets\Resources\Bindings.bytes","$dest\SpellShop_Data\Bindings.bytes",$false)
    $refs = Get-ChildItem "$dest\$managed" -Filter '*.dll' | ForEach-Object { "/reference:$($_.FullName)" }
    $flags = @()
    if ($Development) { $flags += "/define:SPELLSHOP_DEV" }
    & $dotnet $compiler @flags /nologo /nostdlib /target:library /deterministic /optimize+ /langversion:9 "/out:$dest\$managed\$dll" @refs Assets\*.cs
    if ($LASTEXITCODE) { throw 'Player compilation failed.' }
    Write-Host "Compiled $dest\SpellShop.exe"
}
finally { Pop-Location }
