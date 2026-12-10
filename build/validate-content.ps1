param(
    [string]$Root = ""
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrEmpty($Root)) {
    $Root = Split-Path -Parent $PSScriptRoot
}

$errors = New-Object System.Collections.ArrayList
function Add-Error([string]$Message) {
    [void]$errors.Add($Message)
}

$cardsPath  = Join-Path $Root "content/cards.json"
$relicsPath = Join-Path $Root "content/relics.json"

foreach ($p in @($cardsPath, $relicsPath)) {
    if (-not (Test-Path $p)) {
        Write-Host "Missing data file: $p" -ForegroundColor Red
        exit 1
    }
}

$cards  = @((Get-Content -Raw -Encoding UTF8 $cardsPath  | ConvertFrom-Json).cards)
$relics = @((Get-Content -Raw -Encoding UTF8 $relicsPath | ConvertFrom-Json).relics)

$allowedEvents = @(
    "yami.event.taiyaki_stall",
    "yami.event.golden_darkness_mirror",
    "yami.event.lunatique_wreck",
    "yami.event.school_festival",
    "yami.event.nano_lab"
)

$idPattern  = '^yami\.(character|card|token|curse|relic|event|power|keyword)\.[a-z][a-z0-9_]*(\.[a-z][a-z0-9_]*)*$'
$types      = @("attack", "skill", "power", "curse")
$schools    = @("general", "blade", "space", "creation", "dark", "curse")
$cardRarity = @{
    basic = 4; common = 26; uncommon = 28; rare = 17
    token = 1; event = 10; curse = 2
}
$relicRarity = @{ starter = 1; common = 4; uncommon = 4; rare = 4; boss = 1 }

# ---- IDs ----
$allIds = New-Object System.Collections.ArrayList
foreach ($c in $cards)  { [void]$allIds.Add($c.id) }
foreach ($r in $relics) { [void]$allIds.Add($r.id) }

foreach ($id in $allIds) {
    if (-not [regex]::IsMatch([string]$id, $idPattern)) {
        Add-Error "Invalid id: $id"
    }
}

$dupes = $allIds | Group-Object | Where-Object { $_.Count -gt 1 }
foreach ($d in $dupes) {
    Add-Error "Duplicate id: $($d.Name) x$($d.Count)"
}

# ---- rarity prefixes ----
foreach ($c in $cards) {
    $prefix = switch ($c.rarity) {
        "token"  { "yami.token." }
        "curse"  { "yami.curse." }
        default  { "yami.card." }
    }
    if (-not ([string]$c.id).StartsWith($prefix)) {
        Add-Error "Rarity/prefix mismatch: $($c.id) is $($c.rarity), expected $prefix"
    }
}

# ---- counts ----
$cardGroups  = $cards  | Group-Object rarity
$relicGroups = $relics | Group-Object rarity

foreach ($key in $cardRarity.Keys) {
    $g = $cardGroups | Where-Object { $_.Name -eq $key }
    $n = if ($g) { $g.Count } else { 0 }
    if ($n -ne $cardRarity[$key]) {
        Add-Error "Card count for '$key': expected $($cardRarity[$key]), got $n"
    }
}
foreach ($key in $relicRarity.Keys) {
    $g = $relicGroups | Where-Object { $_.Name -eq $key }
    $n = if ($g) { $g.Count } else { 0 }
    if ($n -ne $relicRarity[$key]) {
        Add-Error "Relic count for '$key': expected $($relicRarity[$key]), got $n"
    }
}

$characterCards = @($cards | Where-Object { $_.rarity -in @("basic", "common", "uncommon", "rare") })
if ($characterCards.Count -ne 75) {
    Add-Error "Character card total: expected 75, got $($characterCards.Count)"
}

# ---- per card ----
foreach ($c in $cards) {
    if ($types -notcontains $c.type) {
        Add-Error "$($c.id): invalid type '$($c.type)'"
    }
    if ($schools -notcontains $c.school) {
        Add-Error "$($c.id): invalid school '$($c.school)'"
    }

    $cost = @($c.cost)
    if (@(1, 2, 4) -notcontains $cost.Count) {
        Add-Error "$($c.id): cost must have 1, 2 or 4 entries"
    }
    foreach ($v in $cost) {
        if ($v -lt 0 -or $v -gt 3) {
            Add-Error "$($c.id): cost $v out of range 0..3"
        }
    }

    $isUpgradeable = -not ($c.PSObject.Properties.Name -contains "upgradeable" -and $c.upgradeable -eq $false)

    foreach ($prop in $c.values.PSObject.Properties) {
        $arr = @($prop.Value)
        if ($arr.Count -eq 4) {
            if ($c.type -ne "attack") {
                Add-Error "$($c.id): 4-column value '$($prop.Name)' on non-attack card"
            }
        }
        elseif ($arr.Count -eq 1) {
            if ($isUpgradeable) {
                Add-Error "$($c.id): 1-column value '$($prop.Name)' on upgradeable card"
            }
        }
        elseif ($arr.Count -ne 2) {
            Add-Error "$($c.id): value '$($prop.Name)' has $($arr.Count) columns, expected 2 or 4"
        }
    }

    if ($c.rarity -eq "event") {
        if ($allowedEvents -notcontains $c.event) {
            Add-Error "$($c.id): unknown event '$($c.event)'"
        }
    }
}

# ---- required event cards ----
$eventCards = @($cards | Where-Object { $_.rarity -eq "event" })
if ($eventCards.Count -ne 10) {
    Add-Error "Event cards: expected 10, got $($eventCards.Count)"
}
foreach ($e in $allowedEvents) {
    $n = @($eventCards | Where-Object { $_.event -eq $e }).Count
    if ($n -eq 0) {
        Add-Error "Event has no cards: $e"
    }
}

# ---- design rules ----
foreach ($must in @("yami.card.water_blade", "yami.token.water_blade", "yami.card.restraint")) {
    if ($allIds -notcontains $must) {
        Add-Error "Missing required content: $must"
    }
}

$restraint = $cards | Where-Object { $_.id -eq "yami.card.restraint" }
if ($restraint) {
    $mech = @($restraint.mechanics)
    if ($mech -notcontains "darkfallException") {
        Add-Error "yami.card.restraint must carry 'darkfallException'"
    }
}

# ---- spot check against design v0.4 section 8.6 ----
$expected = @{
    "yami.card.slash"           = @{ damage = "6,9,9,12" }
    "yami.card.claw"            = @{ damage = "4,5,4,5"; hits = "2,2,3,3" }
    "yami.card.knee_strike"     = @{ damage = "3,4,5,6" }
    "yami.card.crush_stone"     = @{ damage = "6,7,9,10" }
    "yami.card.dash"            = @{ damage = "5,6,9,10" }
    "yami.card.hammer"          = @{ damage = "12,14,16,18" }
    "yami.card.earth_spear"     = @{ damage = "8,10,12,14" }
    "yami.card.iron_fist"       = @{ damage = "7,8,7,8"; bonusCap = "3,3,5,5" }
    "yami.card.execute"         = @{ damage = "8,8,8,8"; executeDamage = "16,20,16,20" }
    "yami.card.starfall"        = @{ damage = "20,24,30,34"; executeDamage = "38,44,44,48" }
    "yami.card.thousand_blades" = @{ damagePerDarkness = "3,4,4,5" }
    "yami.card.power_surge"     = @{ damagePerDarkness = "3,4" }
    "yami.card.darkfall_end"    = @{ damagePerDarkness = "3,4" }
}

foreach ($id in $expected.Keys) {
    $card = $cards | Where-Object { $_.id -eq $id }
    if (-not $card) {
        Add-Error "Spot check: missing $id"
        continue
    }
    foreach ($key in $expected[$id].Keys) {
        $vals = @($card.values.$key)
        if ($key -eq "damagePerDarkness") {
            # Formula strings ("3x darkness") are compared by numeric prefix only,
            # so this script stays ASCII-only and safe for PowerShell 5.1.
            $actual = (($vals | ForEach-Object {
                $s = [string]$_
                if ($s -match '^(\d+)') { $Matches[1] } else { $s }
            }) -join ",")
        }
        else {
            $actual = ($vals -join ",")
        }
        $want = $expected[$id][$key]
        if ($actual -ne $want) {
            Add-Error "Spot check $id.$key : expected [$want], got [$actual]"
        }
    }
}

# ---- summary ----
Write-Host ""
Write-Host "Content validation"
Write-Host ("  cards : {0} (character {1} / token {2} / event {3} / curse {4})" -f `
    $cards.Count, $characterCards.Count, `
    @($cards | Where-Object { $_.rarity -eq 'token' }).Count, `
    $eventCards.Count, `
    @($cards | Where-Object { $_.rarity -eq 'curse' }).Count)
Write-Host ("  relics: {0}" -f $relics.Count)

if ($errors.Count -gt 0) {
    Write-Host ""
    Write-Host ("FAILED: {0} error(s)" -f $errors.Count) -ForegroundColor Red
    foreach ($e in $errors) {
        Write-Host ("  - " + $e) -ForegroundColor Red
    }
    exit 1
}

Write-Host "  OK" -ForegroundColor Green
exit 0
