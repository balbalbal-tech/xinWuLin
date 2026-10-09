param(
    [Parameter(Mandatory=$true)][string]$Maps,
    [Parameter(Mandatory=$true)][string]$NativeLibrary,
    [Parameter(Mandatory=$true)][string]$SaveDirectory,
    [string]$Python = 'python',
    [ValidateRange(1024,65535)][int]$Port = 9001,
    [switch]$Resume,
    [switch]$EnableShaolinTravel,
    [switch]$EnableQuest283
)
if ($EnableQuest283 -and -not $EnableShaolinTravel) { throw 'EnableQuest283 requires EnableShaolinTravel.' }
. (Join-Path $PSScriptRoot 'Windows-BusinessCommon.ps1')
Require-WindowsBusiness
$Root = Split-Path $PSScriptRoot -Parent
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
if (-not [IO.Path]::IsPathRooted($SaveDirectory)) { throw 'Supply an absolute separate playtest SaveDirectory.' }
$SaveDirectory = [IO.Path]::GetFullPath($SaveDirectory)
$Marker = Join-Path $SaveDirectory 'windows-business-playtest.json'
if (Test-Path -LiteralPath $SaveDirectory) {
    if (-not $Resume) { throw 'SaveDirectory already exists. Use a new folder, or -Resume for a folder created by this script.' }
    $null = Require-BusinessPath $Marker
    $savedMarker = Get-Content -LiteralPath $Marker -Raw | ConvertFrom-Json
    if ($savedMarker.schema -ne 'windows-business-playtest-v1') { throw 'Unrecognized playtest save marker.' }
} elseif ($Resume) { throw 'Cannot resume a missing playtest save.' }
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
    if (-not (Test-Path -LiteralPath $SaveDirectory)) {
        $null = New-Item -ItemType Directory -Path $SaveDirectory
        @{ schema='windows-business-playtest-v1'; createdUtc=[DateTime]::UtcNow.ToString('o') } | ConvertTo-Json | Set-Content -LiteralPath $Marker -Encoding UTF8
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
    if ($EnableShaolinTravel) { $HostArguments += '--enable-shaolin-travel' }
    if ($EnableQuest283) { $HostArguments += '--enable-quest283' }
    Write-Host "Quest 283 enabled: $EnableQuest283 (requires Shaolin travel; disabled by default)."
    Write-Host "Shaolin departures enabled: $EnableShaolinTravel (return-to-departure is a NEW temporary rule)."
    Write-Host "Local playtest save: $SaveDirectory"
    Write-Host "Wait for business-ui listening 127.0.0.1:$Port before starting the client. Ctrl+C stops the server."
    & dotnet @HostArguments
    if ($LASTEXITCODE -ne 0) { throw "BusinessHost exited with code $LASTEXITCODE" }
} finally {
    $env:PATH = $OldPath
    $env:STARTER_TOWN_SOURCE_CONTRACT = $OldContract
    Pop-Location
}

