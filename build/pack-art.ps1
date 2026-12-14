param(
    [string]$GodotBin = ""
)

# Builds YamiMod.pck from the generated character art.
# Requires Godot 4.5.x editor. Set GODOT_BIN or pass -GodotBin.

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$srcDir = Join-Path $root "art/generated/character"
$workDir = Join-Path $root "artifacts/godot_pack"
$pckOut = Join-Path $root "artifacts/pck/YamiMod.pck"

if ([string]::IsNullOrEmpty($GodotBin)) {
    $GodotBin = $env:GODOT_BIN
}
if ([string]::IsNullOrEmpty($GodotBin)) {
    $candidates = @(
        "E:\tools\godot-4.5.1-mono\Godot_v4.5.1-stable_mono_win64_console.exe",
        "E:\tools\godot-4.5.1-mono\Godot_v4.5.1-stable_mono_win64.exe"
    )
    foreach ($candidate in $candidates) {
        if (Test-Path -LiteralPath $candidate) {
            $GodotBin = $candidate
            break
        }
    }
}
if ([string]::IsNullOrEmpty($GodotBin) -or -not (Test-Path -LiteralPath $GodotBin)) {
    Write-Warning "Godot 4.5 editor not found; keeping existing pck (if any)."
    exit 0
}

if (-not (Test-Path -LiteralPath $srcDir)) {
    Write-Warning "Generated character art not found: $srcDir"
    exit 0
}

if (Test-Path -LiteralPath $workDir) {
    Remove-Item -LiteralPath $workDir -Recurse -Force
}
New-Item -ItemType Directory -Path (Join-Path $workDir "assets") -Force | Out-Null

$assets = @(
    @("yamimod-character_select_icon.png", "character_select_icon.png"),
    @("yamimod-character_select_icon_locked.png", "character_select_icon_locked.png"),
    @("yamimod-character_map_marker.png", "character_map_marker.png")
)
foreach ($pair in $assets) {
    $source = Join-Path $srcDir $pair[0]
    if (-not (Test-Path -LiteralPath $source)) {
        Write-Error "Missing art: $source"
    }
    Copy-Item -LiteralPath $source -Destination (Join-Path $workDir ("assets/" + $pair[1]))
}

@'
config_version=5

[application]
config/name="YamiModArtPack"
config/features=PackedStringArray("4.5", "GL Compatibility")
'@ | Set-Content -LiteralPath (Join-Path $workDir "project.godot") -Encoding ASCII

@'
extends SceneTree

func _init() -> void:
	var pck := PCKPacker.new()
	var err := pck.pck_start("res://YamiMod.pck")
	if err != OK:
		push_error("pck_start failed: %s" % err)
		quit(1)
		return

	var mapping := {
		"yamimod-character_select_icon.ctex": "character_select_icon.png-",
		"yamimod-character_select_icon_locked.ctex": "character_select_icon_locked.png-",
		"yamimod-character_map_marker.ctex": "character_map_marker.png-",
	}
	var imported_dir := "res://.godot/imported"
	var files := DirAccess.get_files_at(imported_dir)
	for target in mapping:
		var prefix: String = mapping[target]
		var found := ""
		for file in files:
			if file.begins_with(prefix) and file.ends_with(".ctex"):
				found = file
				break
		if found == "":
			push_error("missing imported ctex for " + target)
			quit(1)
			return
		err = pck.add_file("res://mods/YamiMod/character/" + target, imported_dir + "/" + found)
		print("add ", target, " -> ", err)

	err = pck.flush()
	print("flush -> ", err)
	quit(0)
'@ | Set-Content -LiteralPath (Join-Path $workDir "pack.gd") -Encoding ASCII

Write-Host "Importing art with Godot..."
& $GodotBin --headless --path $workDir --editor --quit | Out-Null
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "Packing YamiMod.pck..."
& $GodotBin --headless --path $workDir --script "res://pack.gd"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$built = Join-Path $workDir "YamiMod.pck"
if (-not (Test-Path -LiteralPath $built)) {
    Write-Error "Pck not produced: $built"
}
New-Item -ItemType Directory -Path (Split-Path -Parent $pckOut) -Force | Out-Null
Copy-Item -LiteralPath $built -Destination $pckOut -Force
Write-Host ("Packed " + $pckOut)
