param(
    [Parameter(Mandatory=$true)][ValidateSet('Server','Client')][string]$Target,
    [string]$Godot = '',
    [ValidateRange(1024,65535)][int]$Port = 9007,
    [uint32]$StartMap = 0,
    [string]$SaveDirectory = '',
    [switch]$NoBuild,
    [switch]$NativeOnly
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$Root = [IO.Path]::GetFullPath((Split-Path $PSScriptRoot -Parent))
$ClientRoot = Join-Path $Root 'client'
# Both ends select the same immutable catalog and navigation policy.
# NativeOnly retains the prior 29-map catalog and save without migration.
$MapsRelative = if ($NativeOnly) { 'config/configured-world/maps.v1.json' } else { 'config/configured-world/maps.NEW168-170.v1.json' }
$Navigation = if ($NativeOnly) { 'native-only' } else { 'NEW-map168-map170-point-agent-isolated-test-v1' }
$DefaultSave = if ($NativeOnly) { 'runtime/new-configured-world-v1-save' } else { 'runtime/new-configured-world-road168-170-v1-save' }
$Maps = Join-Path $Root $MapsRelative
$Population = Join-Path $Root 'config/new-configured-world/population.packed.v1.json'
$NpcSource = Join-Path $Root 'config/new-configured-world/npc-readonly-source.v1.json.gz'
if (-not $SaveDirectory) { $SaveDirectory = Join-Path $Root $DefaultSave }
$SaveDirectory = [IO.Path]::GetFullPath($SaveDirectory)
if (-not (Test-Path -LiteralPath $Maps -PathType Leaf)) { throw "Configured world catalog missing: $Maps" }
if (-not (Test-Path -LiteralPath $Population -PathType Leaf)) { throw "Population configuration missing: $Population" }
if (-not (Test-Path -LiteralPath $NpcSource -PathType Leaf)) { throw "NPC source catalog missing: $NpcSource" }
. (Join-Path $Root 'scripts/Windows-BusinessCommon.ps1')
Require-WindowsBusiness
$dotnet = (Get-Command dotnet -ErrorAction Stop).Source
Write-Host 'NEW independent configured world. This entry is NOT menu25, NOT original GS recovery, and does not import old saves.'
Write-Host "Separate local character save: $SaveDirectory"
Write-Host 'NPC source menus/dialogue are read-only previews. Quest accept/complete/rewards are not enabled by this entry.'
if (-not $NativeOnly) { Write-Host 'Maps 168 and 170 use NEW point-agent road navigation, not recovered original NavMesh. Existing saves are never migrated or reset.' }
Write-Host 'Currently integrated: 29 maps. Configuration catalog: 189 entries (not the original game''s implemented-map total). Unmatched entries are configuration references, not proof that original-game maps are missing or unreleased.'
if ($Target -eq 'Server') {
    $project = Join-Path $Root 'server-business/Online/Jianxia2.BusinessHost.csproj'
    $dll = Join-Path $Root 'server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.dll'
    if (-not $NoBuild) { & $dotnet build $project -c Release; if ($LASTEXITCODE -ne 0) { throw 'Server build failed; nothing launched.' } }
    if (-not (Test-Path -LiteralPath $dll -PathType Leaf)) { throw "Built server missing: $dll" }
    $arguments = @($dll,'--configured-world-profile','new-configured-world-v1','--configured-world-config',$Maps,
        '--configured-world-navigation',$Navigation,'--configured-world-npc-source',$NpcSource,'--configured-world-assets',$ClientRoot,'--configured-world-population',$Population,'--data-dir',$SaveDirectory,'--port',"$Port")
    if ($StartMap -gt 0) { $arguments += @('--configured-world-start-map',"$StartMap") }
    & $dotnet @arguments
    exit $LASTEXITCODE
}
$token = Join-Path $SaveDirectory 'new-configured-world.access-token'
if (-not (Test-Path -LiteralPath $token -PathType Leaf)) { throw 'Start the matching NEW configured-world server first. Never point this at an old save.' }
# Read only the existing Godot executable path. Never inherit old Maps,
# NativeLibrary, SaveDirectory, profile or gameplay flags, and never rewrite JSON.
if (-not $Godot) {
    foreach ($configPath in @((Join-Path $Root 'runtime/business-launcher.local.json'), (Join-Path $Root 'runtime/mobile-field-combat.local.json'))) {
        if (-not (Test-Path -LiteralPath $configPath -PathType Leaf)) { continue }
        $text = Get-Content -LiteralPath $configPath -Raw
        if (-not $text.TrimStart().StartsWith('{')) { throw "Expected a JSON object in $configPath. No settings were changed." }
        $saved = $text | ConvertFrom-Json
        $property = $saved.PSObject.Properties['Godot']
        if ($null -ne $property) {
            if ($property.Value -isnot [string] -or [string]::IsNullOrWhiteSpace($property.Value)) { throw "Invalid Godot path in $configPath. No settings were changed." }
            $Godot = $property.Value.Trim().Trim('"')
        }
    }
}
if (-not $Godot) {
    $directoryName = 'Godot_v4.6.3-stable_mono_win64'
    $candidates = @()
    foreach ($directory in @((Join-Path (Split-Path $Root -Parent) $directoryName), "D:\$directoryName", (Join-Path $Root $directoryName), (Join-Path $Root "runtime/$directoryName"), (Join-Path $Root "tools/$directoryName"))) {
        $candidates += Join-Path $directory 'Godot_v4.6.3-stable_mono_win64_console.exe'
        $candidates += Join-Path $directory 'Godot_v4.6.3-stable_mono_win64.exe'
    }
    foreach ($candidate in $candidates) { if (Test-Path -LiteralPath $candidate -PathType Leaf) { $Godot=$candidate; break } }
    if (-not $Godot) { $command = Get-Command godot -ErrorAction SilentlyContinue; if ($command) { $Godot=$command.Source } }
    if (-not $Godot) { $Godot = (Read-Host 'Full path of the existing Godot .NET executable').Trim().Trim('"') }
}
$Godot = $Godot.Trim().Trim('"')
if (-not [IO.Path]::IsPathRooted($Godot)) { $Godot = Join-Path $Root $Godot }
if (-not (Test-Path -LiteralPath $Godot -PathType Leaf)) { throw "Godot .NET executable not found: $Godot" }
$version = & $Godot --version
if ($LASTEXITCODE -ne 0 -or ($version -join '') -notmatch '^4\.6\.3\..*mono') { throw 'Use the existing Godot 4.6.3 .NET (mono) Windows x64 executable, matching the client SDK.' }
if (-not $NoBuild) {
    Write-Host '[build] Building NEW client. Keep this window open until the process exits.'
    & $dotnet build (Join-Path $ClientRoot 'Jianxia2.Client.csproj') -c Debug -m:1 --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Client build failed; nothing launched.' }
}
# NEW runtime consumers read source PNG/TTF/model bytes directly. Do not run a
# full-library editor import on every launch or create duplicate import caches.
if (-not (Test-Path -LiteralPath (Join-Path $ClientRoot '.godot/mono/temp/bin/Debug/Jianxia2.Client.dll') -PathType Leaf)) { throw 'Built client missing. Run without -NoBuild after pulling changes.' }
& $Godot --path $ClientRoot 'res://Business/Business.tscn' -- '--configured-world-profile' 'new-configured-world-v1' '--configured-world-config' $Maps '--configured-world-navigation' $Navigation '--configured-world-population' $Population '--configured-world-npc-source' $NpcSource '--configured-world-token-file' $token '--port' "$Port"
exit $LASTEXITCODE
