param(
    [switch]$NoLaunch,
    [int]$WaitSeconds = 90
)

# NOTE: ASCII-only on purpose. Windows PowerShell 5.1 reads scripts as ANSI.

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$mods = Join-Path $root "artifacts/mods/YamiMod"
$gameMods = "E:\SteamLibrary\steamapps\common\Slay the Spire 2\mods\YamiMod"
$logDir = Join-Path $env:APPDATA "SlayTheSpire2\logs"

Write-Host "=== YamiMod end-to-end test ==="

# 1. Build + package
Write-Host "[1/6] build + package"
& (Join-Path $root "build/package.ps1")
if ($LASTEXITCODE -ne 0) { throw "package failed" }

# 2. Stop running game
Write-Host "[2/6] stop game"
Get-Process -Name "SlayTheSpire2" -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 2

# 3. Install
Write-Host "[3/6] install"
if (Test-Path $gameMods) { Remove-Item -Recurse -Force $gameMods }
New-Item -ItemType Directory -Path $gameMods -Force | Out-Null
Copy-Item -Path (Join-Path $mods "*") -Destination $gameMods -Recurse -Force

# enable autopilot
Set-Content -Path (Join-Path $gameMods "autopilot.txt") -Value @("1","force-darkfall") -Encoding ASCII
Write-Host "  autopilot enabled"

if ($NoLaunch) {
    Write-Host "NoLaunch set, stopping"
    exit 0
}

# 4. Launch
Write-Host "[4/6] launch via steam"
$before = (Get-ChildItem $logDir -Filter *.log | Sort-Object LastWriteTime -Descending | Select-Object -First 1).LastWriteTime
Start-Process "steam://rungameid/2868840"

# 5. Wait for game + click continue
Write-Host "[5/6] waiting for main menu"
$deadline = (Get-Date).AddSeconds($WaitSeconds)
$game = $null
while ((Get-Date) -lt $deadline) {
    Start-Sleep -Seconds 3
    $game = Get-Process -Name "SlayTheSpire2" -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($game -and $game.MainWindowHandle -ne 0) { break }
}
if (-not $game) { throw "game did not start" }

Start-Sleep -Seconds 5
Write-Host "  waiting for main menu"
$menuDeadline = (Get-Date).AddSeconds(60)
while ((Get-Date) -lt $menuDeadline) {
    $lg = Get-ChildItem $logDir -Filter *.log | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    $ready = Select-String -Path $lg.FullName -Pattern "Time to main menu" -Encoding UTF8 -ErrorAction SilentlyContinue
    if ($ready) { break }
    Start-Sleep -Seconds 2
}
Start-Sleep -Seconds 3
Write-Host "  main menu ready, clicking continue"

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class Pt {
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
  [DllImport("user32.dll")] public static extern bool AttachThreadInput(uint a, uint b, bool f);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool BringWindowToTop(IntPtr h);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, uint dx, uint dy, uint d, IntPtr e);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
  public struct RECT { public int Left, Top, Right, Bottom; }
}
"@

$h = $game.MainWindowHandle

function Focus-Window($handle) {
    $fg = [Pt]::GetForegroundWindow()
    $tFg = [Pt]::GetWindowThreadProcessId($fg, [ref]([uint32]0))
    $tMe = [Pt]::GetCurrentThreadId()
    [Pt]::AttachThreadInput($tMe, $tFg, $true) | Out-Null
    [Pt]::BringWindowToTop($handle) | Out-Null
    [Pt]::SetForegroundWindow($handle) | Out-Null
    Start-Sleep -Milliseconds 400
    [Pt]::AttachThreadInput($tMe, $tFg, $false) | Out-Null
}

function Click-At($x, $y) {
    [Pt]::SetCursorPos($x, $y) | Out-Null
    Start-Sleep -Milliseconds 300
    [Pt]::mouse_event(0x0002,0,0,0,[IntPtr]::Zero)
    Start-Sleep -Milliseconds 100
    [Pt]::mouse_event(0x0004,0,0,0,[IntPtr]::Zero)
}

function Test-CombatStarted {
    $lg = Get-ChildItem $logDir -Filter *.log | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    $hit = Select-String -Path $lg.FullName -Pattern "Combat Room|autopilot playing" -Encoding UTF8 -ErrorAction SilentlyContinue
    return ($null -ne $hit)
}

$r = New-Object Pt+RECT
[Pt]::GetWindowRect($h, [ref]$r) | Out-Null
$w = $r.Right - $r.Left
$hgt = $r.Bottom - $r.Top
Write-Host "  window $($r.Left),$($r.Top) ${w}x${hgt}"

# Try several x ratios; stop as soon as combat starts.
$ratios = @(0.42, 0.50, 0.45, 0.38, 0.55)
$clicked = $false
foreach ($ratio in $ratios) {
    Focus-Window $h
    $x = $r.Left + [int]($w * $ratio)
    $y = $r.Top + [int]($hgt * 0.61)
    Write-Host "  try click at $x,$y (ratio $ratio)"
    Click-At $x $y
    Start-Sleep -Seconds 6

    if (Test-CombatStarted) {
        Write-Host "  combat started"
        $clicked = $true
        break
    }
}

if (-not $clicked) {
    Write-Host "WARN: could not confirm combat start, continuing anyway" -ForegroundColor Yellow
}

# 6. Wait for autopilot to play and verify
# Godot pauses when the window loses focus, so keep re-focusing the game
# while waiting, otherwise the turn never starts.
Write-Host "[6/6] waiting for autopilot combat"
$waitDeadline = (Get-Date).AddSeconds(75)
while ((Get-Date) -lt $waitDeadline) {
    Focus-Window $h
    Start-Sleep -Seconds 2

    $lg = Get-ChildItem $logDir -Filter *.log | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    $done = Select-String -Path $lg.FullName -Pattern "weaponized|debug forced darkfall" -Encoding UTF8 -ErrorAction SilentlyContinue
    if ($done) { break }
}
Start-Sleep -Seconds 3

$log = Get-ChildItem $logDir -Filter *.log | Sort-Object LastWriteTime -Descending | Select-Object -First 1
$lines = Select-String -Path $log.FullName -Pattern "YamiMod" -Encoding UTF8 | ForEach-Object { $_.Line }

Write-Host ""
Write-Host "--- YamiMod log ---"
$lines | Select-Object -Last 40 | ForEach-Object { Write-Host $_ }

Write-Host ""
$darkness = $lines | Where-Object { $_ -match "darkness \d+" }
$entered = $lines | Where-Object { $_ -match "entered darkfall" }
$autopilot = $lines | Where-Object { $_ -match "autopilot playing" }

Write-Host "--- result ---"
Write-Host ("darkness changes : {0}" -f @($darkness).Count)
Write-Host ("darkfall entries : {0}" -f @($entered).Count)
Write-Host ("autopilot plays  : {0}" -f @($autopilot).Count)
$weaponized = $lines | Where-Object { $_ -match "weaponized" }
Write-Host ("weaponized      : {0}" -f @($weaponized).Count)

if (@($autopilot).Count -eq 0) {
    Write-Host "FAIL: autopilot did not play any card" -ForegroundColor Red
    exit 1
}

if (@($darkness).Count -eq 0) {
    Write-Host "FAIL: no darkness change recorded" -ForegroundColor Red
    exit 1
}

if (@($weaponized).Count -eq 0) {
    Write-Host "FAIL: no weaponized skill recorded" -ForegroundColor Red
    exit 1
}

Write-Host "PASS" -ForegroundColor Green
exit 0
