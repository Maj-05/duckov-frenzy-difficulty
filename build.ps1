param(
    [string]$GameDir = 'E:\steam\steamapps\common\Escape from Duckov',
    [switch]$Install
)

$ErrorActionPreference = 'Stop'
$root    = $PSScriptRoot
$managed = Join-Path $GameDir 'Duckov_Data\Managed'
$out     = Join-Path $root 'bin\DeltaForceDifficulty.dll'
$csc     = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'

if (-not (Test-Path $csc)) { throw "csc.exe not found: $csc" }
if (-not (Test-Path (Join-Path $managed 'TeamSoda.Duckov.Core.dll'))) { throw "Game not found: $GameDir" }

New-Item -ItemType Directory -Force -Path (Join-Path $root 'bin') | Out-Null

$refs = @(
    'TeamSoda.Duckov.Core',
    'UnityEngine.CoreModule',
    'UnityEngine.IMGUIModule',
    'UnityEngine.InputLegacyModule',
    'Unity.InputSystem',
    'UnityEngine.TextRenderingModule',
    'netstandard'
) | ForEach-Object { '/r:"' + (Join-Path $managed ($_ + '.dll')) + '"' }

$src = Get-ChildItem (Join-Path $root 'src\*.cs') | ForEach-Object { '"' + $_.FullName + '"' }

Write-Host 'Compiling DeltaForceDifficulty.dll ...' -ForegroundColor Cyan
& $csc /nologo /target:library /langversion:5 /optimize+ /out:"$out" $refs $src
if ($LASTEXITCODE -ne 0) { throw "compile failed ($LASTEXITCODE)" }

$size = (Get-Item $out).Length
Write-Host ("OK  {0}  ({1} bytes)" -f $out, $size) -ForegroundColor Green

if ($Install) {
    $modDir = Join-Path $GameDir 'Duckov_Data\Mods\DeltaForceDifficulty'
    New-Item -ItemType Directory -Force -Path $modDir | Out-Null
    Copy-Item $out $modDir -Force
    Copy-Item (Join-Path $root 'info.ini') $modDir -Force -ErrorAction SilentlyContinue
    if (Test-Path (Join-Path $root 'preview.png')) { Copy-Item (Join-Path $root 'preview.png') $modDir -Force }
    Write-Host ("Installed to {0}" -f $modDir) -ForegroundColor Green
}
