param(
    [string]$Configuration = "Release",
    [string]$OutputPath = ""
)

# NOTE: This script is ASCII-only on purpose. Windows PowerShell 5.1 reads
# script files as ANSI, so non-ASCII comments can break parsing.

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot

if ([string]::IsNullOrEmpty($OutputPath)) {
    $OutputPath = Join-Path $root "artifacts/mods/YamiMod"
}

Write-Host "Building YamiMod.Game ($Configuration)"
dotnet build (Join-Path $root "src/YamiMod.Game/YamiMod.Game.csproj") -c $Configuration --nologo -v q
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$binDir = Join-Path $root "src/YamiMod.Game/bin/$Configuration"
if (-not (Test-Path -LiteralPath $binDir)) {
    Write-Error "Build output not found: $binDir"
}

if (Test-Path -LiteralPath $OutputPath) {
    Remove-Item -LiteralPath $OutputPath -Recurse -Force
}
New-Item -ItemType Directory -Path $OutputPath -Force | Out-Null

# Copy only our own assemblies. Game assemblies must never be packaged.
# Core sources are compiled into YamiMod.dll, so YamiMod.Core.dll is not shipped.
$assemblies = @("YamiMod.dll")
foreach ($name in $assemblies) {
    $source = Join-Path $binDir $name
    if (-not (Test-Path -LiteralPath $source)) {
        Write-Error "Missing build output: $name"
    }
    Copy-Item -LiteralPath $source -Destination (Join-Path $OutputPath $name)
}

$manifest = Join-Path $root "packaging/manifest.template.json"
if (-not (Test-Path -LiteralPath $manifest)) {
    Write-Error "Missing packaging/manifest.template.json"
}
Copy-Item -LiteralPath $manifest -Destination (Join-Path $OutputPath "YamiMod.json")

# Generated art (dev assets). Kept outside the repository; package if present.
$artDir = Join-Path $root "art/generated"
if (Test-Path -LiteralPath $artDir) {
    $destArt = Join-Path $OutputPath "art"
    New-Item -ItemType Directory -Path $destArt -Force | Out-Null
    Copy-Item -Path (Join-Path $artDir "*") -Destination $destArt -Recurse -Force
    Write-Host "Included generated art"
}

# Build the optional pck from generated character art when Godot is available.
$packArt = Join-Path $PSScriptRoot "pack-art.ps1"
if (Test-Path -LiteralPath $packArt) {
    & $packArt
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}

# Optional pck. Phase one ships without assets, so hasPck stays false.
$pckPath = Join-Path $root "artifacts/pck/YamiMod.pck"
if (Test-Path -LiteralPath $pckPath) {
    Copy-Item -LiteralPath $pckPath -Destination (Join-Path $OutputPath "YamiMod.pck")
    Write-Host "Included YamiMod.pck"
}

Write-Host "Packed to $OutputPath"
Get-ChildItem -LiteralPath $OutputPath | Select-Object Name, Length | Format-Table -AutoSize

# Safety gate: no game assembly may end up in the package.
$forbidden = @("sts2.dll", "GodotSharp.dll", "0Harmony.dll")
$leaked = Get-ChildItem -LiteralPath $OutputPath -Filter *.dll |
    Where-Object { $forbidden -contains $_.Name }
if ($leaked) {
    Write-Error ("Game assemblies leaked into package: " + ($leaked.Name -join ", "))
}

Write-Host "OK: package contains no game assemblies"
