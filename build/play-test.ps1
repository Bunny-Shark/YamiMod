param(
    [int]$WaitSeconds = 150,
    [switch]$NoLaunch
)

# NOTE: ASCII-only on purpose. Windows PowerShell 5.1 reads scripts as ANSI.
#
# Fully unattended end-to-end test:
#   1. build + package + install
#   2. enable the in-mod autopilot and the game's own AutoSlayer
#   3. launch the game directly (needs steam_appid.txt, created if missing)
#   4. AutoSlayer plays a whole run: menu -> character -> map -> combat -> rewards
#   5. autopilot plays cards; force-darkfall makes weaponization testable
#   6. verify from the log

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$gameRoot = "E:\SteamLibrary\steamapps\common\Slay the Spire 2"
$gameMods = Join-Path $gameRoot "mods\YamiMod"
$exe = Join-Path $gameRoot "SlayTheSpire2.exe"
$logDir = Join-Path $env:APPDATA "SlayTheSpire2\logs"

Write-Host "=== YamiMod end-to-end test (AutoSlayer) ==="

Write-Host "[1/5] build + package"
& (Join-Path $root "build/package.ps1")
if ($LASTEXITCODE -ne 0) { throw "package failed" }

Write-Host "[2/5] stop game"
Get-Process -Name "SlayTheSpire2" -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 3

Write-Host "[3/5] install"
if (Test-Path $gameMods) { Remove-Item -Recurse -Force $gameMods }
New-Item -ItemType Directory -Path $gameMods -Force | Out-Null
Copy-Item -Path (Join-Path $root "artifacts/mods/YamiMod/*") -Destination $gameMods -Recurse -Force

Set-Content -Path (Join-Path $gameMods "autoslay.txt") -Value "YAMIAUTO" -Encoding ASCII
Set-Content -Path (Join-Path $gameMods "autopilot.txt") -Value @("1", "force-darkfall") -Encoding ASCII

# The game refuses to run unless Steam provides the app id.
$appIdFile = Join-Path $gameRoot "steam_appid.txt"
if (-not (Test-Path $appIdFile)) {
    Set-Content -Path $appIdFile -Value "2868840" -Encoding ASCII
    Write-Host "  created steam_appid.txt (dev only)"
}

if ($NoLaunch) { Write-Host "NoLaunch set"; exit 0 }

Write-Host "[4/5] launch"
$before = Get-Date
Start-Process -FilePath $exe -WorkingDirectory $gameRoot

Write-Host "[5/5] waiting for AutoSlayer + autopilot"
$deadline = (Get-Date).AddSeconds($WaitSeconds)
$weaponized = 0
$entry = 0
$autoPlays = 0

while ((Get-Date) -lt $deadline) {
    Start-Sleep -Seconds 10
    $log = Get-ChildItem $logDir -Filter *.log | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($log.LastWriteTime -lt $before) { continue }

    $lines = Select-String -Path $log.FullName -Pattern "YamiMod" -Encoding UTF8 | ForEach-Object { $_.Line }
    $weaponized = @($lines | Where-Object { $_ -match "weaponized" }).Count
    $entry = @($lines | Where-Object { $_ -match "entered darkfall" }).Count
    $autoPlays = @(Select-String -Path $log.FullName -Pattern "autopilot playing|\[AutoSlay\] Playing" -Encoding UTF8).Count

    if ($weaponized -gt 0) { break }
}

$log = Get-ChildItem $logDir -Filter *.log | Sort-Object LastWriteTime -Descending | Select-Object -First 1
Write-Host ""
Write-Host "--- YamiMod log (last 25) ---"
Select-String -Path $log.FullName -Pattern "YamiMod" -Encoding UTF8 |
    Select-Object -Last 25 | ForEach-Object { Write-Host $_.Line }

Write-Host ""
Write-Host "--- result ---"
Write-Host ("card plays       : {0}" -f $autoPlays)
Write-Host ("darkfall entries : {0}" -f $entry)
Write-Host ("weaponized       : {0}" -f $weaponized)

if ($autoPlays -eq 0) {
    Write-Host "FAIL: no card was played" -ForegroundColor Red
    exit 1
}

if ($weaponized -eq 0) {
    Write-Host "FAIL: no weaponized skill recorded" -ForegroundColor Red
    exit 1
}

Write-Host "PASS" -ForegroundColor Green
exit 0
