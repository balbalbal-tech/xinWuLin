param(
    [Parameter(Mandatory=$true)][string]$Maps,
    [Parameter(Mandatory=$true)][string]$NativeLibrary,
    [Parameter(Mandatory=$true)][string]$SaveDirectory,
    [string]$Python = 'python',
    [ValidateRange(1024,65535)][int]$Port = 9001,
    [switch]$Resume,
    [switch]$EnableShaolinTravel,
    [switch]$EnableQuest283,
    [switch]$EnableQuest293Fresh,
    [switch]$EnableQuest294,
    [switch]$EnableHeadgearFocusFresh,
    [switch]$EnableQuest295,
    [switch]$EnableCombatTest,
    [switch]$EnableOrdinaryRest,
    [ValidateSet('ordinary')][string]$LaunchMode
)
if ($LaunchMode -eq 'ordinary' -and $EnableCombatTest) { throw 'Explicit ordinary mode cannot use CombatTest.' }
if ($EnableOrdinaryRest -and $EnableCombatTest) { throw 'Ordinary Rest cannot use CombatTest.' }
if ($EnableQuest283 -and -not $EnableShaolinTravel) { throw 'EnableQuest283 requires EnableShaolinTravel.' }
if ($EnableQuest294 -and -not $EnableQuest293Fresh) { throw 'Quest294 requires explicit Quest293 fresh policy; existing characters are not upgraded.' }
if ($EnableHeadgearFocusFresh -and ($EnableCombatTest -or $EnableOrdinaryRest)) { throw 'Headgear focus fresh requires ordinary mode without Rest or CombatTest.' }
if ($EnableQuest295 -and -not $EnableQuest294) { throw 'Quest295 requires explicit Quest294 and its complete receipt; existing characters are not upgraded.' }
if ($EnableQuest293Fresh -and ($EnableCombatTest -or $EnableOrdinaryRest -or -not $EnableQuest283 -or -not $EnableShaolinTravel)) { throw 'Quest293 fresh requires ordinary Shaolin + Quest283; Rest and CombatTest are separate policies.' }
. (Join-Path $PSScriptRoot 'Windows-BusinessCommon.ps1')
Require-WindowsBusiness
$Root = Split-Path $PSScriptRoot -Parent
# The marker records launch mode only; the authoritative server validates its
# own save. Never import, rewrite, or relabel a world to change modes.
if (-not [IO.Path]::IsPathRooted($SaveDirectory)) { throw 'Supply an absolute separate playtest SaveDirectory.' }
$SaveDirectory = [IO.Path]::GetFullPath($SaveDirectory)
$Marker = Join-Path $SaveDirectory 'windows-business-playtest.json'
$PlaytestMode = if ($EnableCombatTest) { 'combat-test' } elseif ($EnableOrdinaryRest) { 'ordinary-rest-v3' } else { 'ordinary' }
$CreatingSave = -not (Test-Path -LiteralPath $SaveDirectory)
if (-not $CreatingSave) {
    if (-not $Resume) { throw 'SaveDirectory already exists. Use a new folder, or -Resume for a folder created by this script.' }
    $null = Require-BusinessPath $SaveDirectory 'Container'
    $null = Require-BusinessPath $Marker
    [string]$markerJson = Get-Content -LiteralPath $Marker -Raw
    # ConvertFrom-Json unwraps a one-element array; require an object root first.
    if (-not $markerJson.TrimStart().StartsWith('{')) { throw 'Unrecognized playtest save marker: expected a JSON object.' }
    $savedMarker = $markerJson | ConvertFrom-Json
    $schemaProperty = $savedMarker.PSObject.Properties['schema']
    $modeProperty = $savedMarker.PSObject.Properties['mode']
    if ($null -eq $schemaProperty -or $schemaProperty.Value -isnot [string]) { throw 'Unrecognized playtest save marker.' }
    if ($schemaProperty.Value -eq 'windows-business-playtest-v1') {
        # Older launchers had no test switch. Preserve ordinary resume only.
        if ($EnableCombatTest -or $EnableOrdinaryRest -or $null -ne $modeProperty) {
            throw 'A legacy ordinary save cannot acquire CombatTest or Rest. Choose a new SaveDirectory; do not edit the marker or world.'
        }
    } elseif ($schemaProperty.Value -eq 'windows-business-playtest-v2') {
        if ($null -eq $modeProperty -or $modeProperty.Value -isnot [string] -or $modeProperty.Value -ne $PlaytestMode) {
            throw 'Save mode mismatch. Ordinary and combat-test saves are separate. A combat-test resume also requires -EnableCombatTest; do not edit the marker or world.'
        }
    } else { throw 'Unrecognized playtest save marker.' }
} elseif ($Resume) { throw 'Cannot resume a missing playtest save.' }
$Maps = Require-BusinessPath $Maps
$NativeLibrary = Require-BusinessPath $NativeLibrary
if ([IO.Path]::GetFileName($NativeLibrary) -ne 'business_lua.dll') { throw 'Expected business_lua.dll.' }
if (-not (Get-Command $Python -ErrorAction SilentlyContinue)) { throw 'x64 Python is required for the native ABI probe.' }
& $Python (Join-Path $Root 'tools/modern_lua_business/probe_native.py') --library $NativeLibrary
if ($LASTEXITCODE -ne 0) { throw 'Native DLL validation failed; no server was started.' }
# These paths match the ordinary production configuration, not seeded QA modes.
$Resources = @(
    'server-business/ModernLua/data/npc-learning',
    'server-business/Online/StarterStory/Resources',
    'server-business/Online/CityTour/Resources',
    'server-business/Online/StarterTraining/Resources',
    'server-business/Online/StarterTown/Resources',
    'server-business/ModernLua/data/player-growth',
    'server-business/Online/WantedCombat/ExperienceSources',
    'server-business/Online/NoviceHunting/Resources',
    'server-business/Online/OrdinaryCrafting/Resources'
)
foreach ($r in $Resources) { $null = Require-BusinessPath (Join-Path $Root $r) 'Container' }
$Navigation = Require-BusinessPath (Join-Path $Root 'client/assets/maps/10025_quanzhou/navigation.json.gz')
# Keep this resource available even when new departures are disabled: saved
# away journeys still need their authoritative map and NEW return capability.
$ShaolinNavigation = Require-BusinessPath (Join-Path $Root 'server-business/Online/FactionTravel/Resources/shaolin-navigation.json.gz')
$Contract = Require-BusinessPath (Join-Path $Root 'server-business/Online/StarterTown/Resources/source-contract.json')
if ($EnableCombatTest) {
    $CombatTestMapData = Require-BusinessPath (Join-Path $Root 'server-business/Online/CombatTestMap/Resources') 'Container'
    $CombatTestItemData = Require-BusinessPath (Join-Path $Root 'server-business/Online/CombatTestItems/Resources') 'Container'
    foreach ($file in @('npcs.original.txt', 'quanzhou-west.ini.raw', 'quanzhou-west-Npc_S.dat', 'quanzhou-west-navigation.json.gz')) {
        $null = Require-BusinessPath (Join-Path $CombatTestMapData $file)
    }
    $null = Require-BusinessPath (Join-Path $CombatTestItemData 'catalog.json')
    # Host still checks source bytes, item tables, rules and saved history.
}
# Diagnose a busy local port without terminating another process.
$Check = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, $Port)
try { $Check.Start() } finally { $Check.Stop() }
Push-Location $Root
$OldPath = $env:PATH
$OldContract = $env:STARTER_TOWN_SOURCE_CONTRACT
try {
    & dotnet build server-business/Online/Jianxia2.BusinessHost.csproj -c Debug -m:1 --nologo
    if ($LASTEXITCODE -ne 0) { throw 'BusinessHost build failed.' }
    $HostDirectory = Join-Path $Root 'server-business/Online/bin/Debug/net8.0'
    $HostDll = Require-BusinessPath (Join-Path $HostDirectory 'Jianxia2.BusinessHost.dll')
    # App-local DLL takes precedence over PATH. Never silently overwrite one.
    $AdjacentNative = Join-Path $HostDirectory 'business_lua.dll'
    if (Test-Path -LiteralPath $AdjacentNative) {
        if ((Get-FileHash -LiteralPath $AdjacentNative -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $NativeLibrary -Algorithm SHA256).Hash) {
            throw 'A different business_lua.dll exists beside BusinessHost. Review it manually; this script will not replace it.'
        }
    } else { Copy-Item -LiteralPath $NativeLibrary -Destination $AdjacentNative -ErrorAction Stop }
    if ($CreatingSave) {
        if (Test-Path -LiteralPath $SaveDirectory) { throw 'SaveDirectory appeared during startup. Choose a new folder; no save was opened.' }
        $null = New-Item -ItemType Directory -Path $SaveDirectory
        if ($EnableOrdinaryRest) {
            # New directory only; atomic marker creation never overwrites another
            # root or removes partial evidence after an exception.
            $markerText = @{ schema='windows-business-playtest-v2'; mode=$PlaytestMode; createdUtc=[DateTime]::UtcNow.ToString('o') } | ConvertTo-Json
            $markerBytes = [Text.UTF8Encoding]::new($false).GetBytes($markerText)
            $markerStream = [IO.File]::Open($Marker,[IO.FileMode]::CreateNew,[IO.FileAccess]::Write,[IO.FileShare]::None)
            try { $markerStream.Write($markerBytes,0,$markerBytes.Length); $markerStream.Flush($true) } finally { $markerStream.Dispose() }
        } else {
        @{ schema='windows-business-playtest-v2'; mode=$PlaytestMode; createdUtc=[DateTime]::UtcNow.ToString('o') } | ConvertTo-Json | Set-Content -LiteralPath $Marker -Encoding UTF8
        }
    }
    $env:PATH = (Split-Path $NativeLibrary -Parent) + ';' + $OldPath
    $env:STARTER_TOWN_SOURCE_CONTRACT = $Contract
    $HostArguments = @(
        $HostDll, '--business-data', (Join-Path $Root $Resources[0]), '--maps', $Maps,
        '--data-dir', $SaveDirectory, '--adventure-navigation', $Navigation,
        '--shaolin-navigation', $ShaolinNavigation,
        '--starter-story-data', (Join-Path $Root $Resources[1]),
        '--city-tour-data', (Join-Path $Root $Resources[2]),
        '--starter-training-data', (Join-Path $Root $Resources[3]),
        '--starter-town-data', (Join-Path $Root $Resources[4]),
        '--starter-town-teacher-policy', 'new-local-teacher-anti-enthrallment0-v1',
        '--ordinary-growth-data', (Join-Path $Root $Resources[5]),
        '--ordinary-growth-experience-data', (Join-Path $Root $Resources[6]),
        '--novice-hunting-data', (Join-Path $Root $Resources[7]),
        '--ordinary-crafting-data', (Join-Path $Root $Resources[8]),
        '--enable-starter-story', '--enable-ordinary-storage', '--enable-ordinary-combat', '--port', "$Port"
    )
    if ($EnableCombatTest) {
        $HostArguments += @('--enable-combat-test', '--combat-test-map-data', $CombatTestMapData, '--combat-test-item-data', $CombatTestItemData)
    }
    if ($EnableOrdinaryRest) { $HostArguments += '--enable-ordinary-rest' }
    if ($EnableShaolinTravel) { $HostArguments += '--enable-shaolin-travel' }
    if ($EnableQuest283) { $HostArguments += '--enable-quest283' }
    if ($EnableHeadgearFocusFresh) { $HostArguments += '--enable-headgear-focus-fresh' }
    Write-Host 'NEW headgear switch is default-off birth/read/equip/unequip admission, NOT a kill-switch. An existing persisted birth with equipped location16 retains scoped +5 ATTACK INPUT after restart without the switch; no automatic old-character grant. Source defense12/4 is metadata only, not incoming damage mitigation.'
    if ($EnableQuest293Fresh) { $HostArguments += '--enable-quest293-fresh'; Write-Host 'NEW Quest293 fresh: explicitly create a fresh male Quest293 character. Complete Quest283, then explicitly accept at Xuanci and submit at Xuanming. Only newly created Quest293 characters acquire this paired policy; existing characters are not upgraded. Ordinary save mode remains unchanged; Rest combination unavailable.' }
    if ($EnableQuest294) { $HostArguments += '--enable-quest294'; Write-Host 'NEW Quest294: requires full Quest293 completion receipt; explicit Xuanming accept and Huogong finish. No new birth policy or legacy adoption.' }
    if ($EnableQuest295) { $HostArguments += '--enable-quest295'; Write-Host 'NEW Quest295: requires full Quest294 completion receipt; explicit Huogong accept and Xuanming finish. No new birth policy or legacy adoption.' }
    Write-Host "Quest 283 enabled: $EnableQuest283 (requires Shaolin travel; disabled by default)."
    Write-Host "Shaolin departures enabled: $EnableShaolinTravel (return-to-departure is a NEW temporary rule)."
    Write-Host "Combat test enabled: $EnableCombatTest (explicit opt-in; separate saves only)."
    Write-Host "Playtest mode: $PlaytestMode"
    if ($EnableOrdinaryRest) { Write-Host 'NEW ordinary Rest: explicitly choose a fresh Rest character; 10 seconds, up to20 stamina, cap100, bounded64 rest records. Existing characters are not upgraded. Not original regeneration. Resume requires this same separate mode; no reset/migration.' }
    if ($EnableCombatTest) {
        Write-Host 'Combat-test NPC: combat-test-npc, Quanzhou (76, 0, 79), model npc_10094.'
        Write-Host 'Choose NPC options separately to grant level 60, learned skills, equipment and potions.'
        Write-Host 'Field travel/combat availability also depends on the client build. See docs/windows-combat-test-launcher-20261010/README.md.'
    }
    Write-Host "Local playtest save: $SaveDirectory"
    Write-Host "Wait for business-ui listening 127.0.0.1:$Port before starting the client. Ctrl+C stops the server."
    & dotnet @HostArguments
    if ($LASTEXITCODE -ne 0) { throw "BusinessHost exited with code $LASTEXITCODE" }
} finally {
    $env:PATH = $OldPath
    $env:STARTER_TOWN_SOURCE_CONTRACT = $OldContract
    Pop-Location
}

