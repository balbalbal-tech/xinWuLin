param(
    [string]$RepositoryRoot = (Split-Path $PSScriptRoot -Parent),
    [string]$ReportPath
)
# Real PowerShell execution of the unchanged launcher in an isolated fixture.
# All dotnet/Python calls are function mocks. No build, native library load,
# BusinessHost process, Godot, real game resources or user save is used.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$RepositoryRoot = (Resolve-Path -LiteralPath $RepositoryRoot).Path
$sourceLauncher = Join-Path $RepositoryRoot 'scripts/Run-BusinessServer.ps1'
$sourceCommon = Join-Path $RepositoryRoot 'scripts/Windows-BusinessCommon.ps1'
$temp = Join-Path ([IO.Path]::GetTempPath()) ('business-launcher-test-' + [Guid]::NewGuid().ToString('N'))
$fixture = Join-Path $temp 'fixture with spaces'
# Invoked production scripts create their own script scope. A single guarded
# global context lets function mocks share counters across that boundary.
if (Get-Variable -Name BusinessLauncherTestState -Scope Global -ErrorAction SilentlyContinue) {
    throw 'A launcher test context already exists; use a fresh PowerShell process.'
}
$global:BusinessLauncherTestState = [pscustomobject]@{
    Results = [Collections.Generic.List[string]]::new()
    Calls = [Collections.Generic.List[object]]::new()
    ProbeCalls = 0; BuildCode = 0; ProbeCode = 0; HostCode = 0; RaceSave = $null
    Fixture = $fixture
}
$oldOs = $env:OS
$oldPath = $env:PATH
$oldContract = $env:STARTER_TOWN_SOURCE_CONTRACT
$oldLocation = (Get-Location).Path

function Assert-Launcher([bool]$Condition, [string]$Message) {
    if (-not $Condition) { throw "Assertion failed: $Message" }
    $global:BusinessLauncherTestState.Results.Add($Message)
}
function Write-FixtureFile([string]$Path, [string]$Text = 'mock bytes; never executed') {
    $parent = Split-Path $Path -Parent
    if (-not (Test-Path -LiteralPath $parent)) { $null = New-Item -ItemType Directory -Path $parent }
    [IO.File]::WriteAllText($Path, $Text)
}
function dotnet {
    [string[]]$argv = @($args)
    $global:BusinessLauncherTestState.Calls.Add([pscustomobject]@{ Arguments = $argv })
    $global:LASTEXITCODE = 0
    if ($argv.Count -eq 1 -and $argv[0] -eq '--list-sdks') { '8.0.999 [mock SDK]'; return }
    if ($argv.Count -eq 1 -and $argv[0] -eq '--info') { 'RID: win-x64 (mock)'; return }
    if ($argv.Count -gt 1 -and $argv[0] -eq 'build') {
        $global:LASTEXITCODE = $global:BusinessLauncherTestState.BuildCode
        if ($global:BusinessLauncherTestState.BuildCode -eq 0) { Write-FixtureFile (Join-Path $global:BusinessLauncherTestState.Fixture 'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll') }
        if ($null -ne $global:BusinessLauncherTestState.RaceSave) { $null = New-Item -ItemType Directory -Path $global:BusinessLauncherTestState.RaceSave }
        return
    }
    if ($argv.Count -gt 1 -and [IO.Path]::GetFileName($argv[0]) -eq 'Jianxia2.BusinessHost.dll') {
        $global:LASTEXITCODE = $global:BusinessLauncherTestState.HostCode
        return
    }
    throw 'Unexpected mocked dotnet invocation. No external process was started.'
}
function LauncherProbeMock {
    if ($args.Count -ne 3 -or $args[1] -ne '--library') { throw 'Unexpected native probe arguments.' }
    $global:BusinessLauncherTestState.ProbeCalls++
    $global:LASTEXITCODE = $global:BusinessLauncherTestState.ProbeCode
}
function Host-Calls { @($global:BusinessLauncherTestState.Calls | Where-Object { [IO.Path]::GetFileName($_.Arguments[0]) -eq 'Jianxia2.BusinessHost.dll' }) }
function Build-Calls { @($global:BusinessLauncherTestState.Calls | Where-Object { $_.Arguments[0] -eq 'build' }) }
function Invoke-Launcher([string]$Save, [hashtable]$Extra = @{}, [string]$ExpectedError = '', [int]$ExpectedHostCalls = 0) {
    $global:BusinessLauncherTestState.Calls.Clear()
    $global:BusinessLauncherTestState.ProbeCalls = 0
    $p = @{ Maps = $maps; NativeLibrary = $native; SaveDirectory = $Save; Python = 'LauncherProbeMock'; Port = $port }
    foreach ($key in $Extra.Keys) { $p[$key] = $Extra[$key] }
    $failure = $null
    try { & (Join-Path $fixture 'scripts/Run-BusinessServer.ps1') @p }
    catch { $failure = $_.Exception.Message }
    if ($ExpectedError.Length -gt 0) {
        Assert-Launcher ($null -ne $failure -and $failure -like "*$ExpectedError*") "Rejected expected case: $ExpectedError"
        Assert-Launcher (@(Host-Calls).Count -eq $ExpectedHostCalls) 'Failed launch invoked only the expected number of mocked Hosts'
    } elseif ($null -ne $failure) { throw $failure }
    Assert-Launcher ($env:PATH -eq $oldPath -and $env:STARTER_TOWN_SOURCE_CONTRACT -eq $oldContract -and (Get-Location).Path -eq $oldLocation) 'Launch restored PATH, source contract and location'
}
function Write-Marker([string]$Save, [hashtable]$Value) {
    Write-FixtureFile (Join-Path $Save 'windows-business-playtest.json') ($Value | ConvertTo-Json)
}
function Marker([string]$Save) { Get-Content -LiteralPath (Join-Path $Save 'windows-business-playtest.json') -Raw | ConvertFrom-Json }
function Argument-Value([string[]]$Arguments, [string]$Name) {
    $index = [Array]::IndexOf($Arguments, $Name)
    if ($index -lt 0 -or $index + 1 -ge $Arguments.Count) { throw "Missing Host argument: $Name" }
    return $Arguments[$index + 1]
}
try {
    if ((Get-Command dotnet).CommandType -ne 'Function' -or (Get-Command LauncherProbeMock).CommandType -ne 'Function') {
        throw 'Test mocks are shadowed by a shell alias. Run in a fresh PowerShell -NoProfile process; no launch was attempted.'
    }
    $null = New-Item -ItemType Directory -Path (Join-Path $fixture 'scripts')
    Copy-Item -LiteralPath $sourceLauncher -Destination (Join-Path $fixture 'scripts/Run-BusinessServer.ps1')
    Copy-Item -LiteralPath $sourceCommon -Destination (Join-Path $fixture 'scripts/Windows-BusinessCommon.ps1')
    Assert-Launcher ((Get-FileHash $sourceLauncher).Hash -eq (Get-FileHash (Join-Path $fixture 'scripts/Run-BusinessServer.ps1')).Hash) 'Fixture uses unchanged production launcher bytes'
    $tokens = $null; $parseErrors = $null
    $null = [Management.Automation.Language.Parser]::ParseFile($sourceLauncher, [ref]$tokens, [ref]$parseErrors)
    Assert-Launcher ($parseErrors.Count -eq 0) 'PowerShell parsed production launcher without errors'
    foreach ($relative in @(
        'server-business/ModernLua/data/npc-learning', 'server-business/Online/StarterStory/Resources',
        'server-business/Online/CityTour/Resources', 'server-business/Online/StarterTraining/Resources',
        'server-business/Online/StarterTown/Resources', 'server-business/ModernLua/data/player-growth',
        'server-business/Online/WantedCombat/ExperienceSources', 'server-business/Online/NoviceHunting/Resources',
        'server-business/Online/OrdinaryCrafting/Resources')) {
        $null = New-Item -ItemType Directory -Path (Join-Path $fixture $relative)
    }
    foreach ($relative in @(
        'client/assets/maps/10025_quanzhou/navigation.json.gz',
        'server-business/Online/FactionTravel/Resources/shaolin-navigation.json.gz',
        'server-business/Online/StarterTown/Resources/source-contract.json')) { Write-FixtureFile (Join-Path $fixture $relative) }
    $maps = Join-Path $fixture 'input resources/maps_s.pak'
    $native = Join-Path $fixture 'input resources/business_lua.dll'
    Write-FixtureFile $maps; Write-FixtureFile $native
    $listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, 0)
    try { $listener.Start(); $port = $listener.LocalEndpoint.Port } finally { $listener.Stop() }
    # This only exercises the launcher's OS/RID branch with mocks. It is not
    # proof of Windows runtime, SDK, ABI, TCP protocol or rendered gameplay.
    $env:OS = 'Windows_NT'
    $ordinary = Join-Path $temp 'ordinary new'
    Invoke-Launcher $ordinary
    $ordinaryArgs = @(Host-Calls)[0].Arguments
    Assert-Launcher (@(Host-Calls).Count -eq 1) 'Ordinary startup invoked Host exactly once'
    Assert-Launcher ($ordinaryArgs -notcontains '--enable-combat-test' -and $ordinaryArgs -notcontains '--combat-test-map-data' -and $ordinaryArgs -notcontains '--combat-test-item-data') 'Default ordinary startup forwards no combat-test options and needs no test resources'
    Assert-Launcher ((Marker $ordinary).schema -eq 'windows-business-playtest-v2' -and (Marker $ordinary).mode -eq 'ordinary') 'New ordinary save marker binds ordinary mode'
    Assert-Launcher ((Argument-Value $ordinaryArgs '--data-dir') -eq $ordinary -and (Argument-Value $ordinaryArgs '--maps') -eq $maps) 'Paths containing spaces remain distinct Host arguments'
    Write-FixtureFile (Join-Path $ordinary 'business-world.json') 'synthetic ordinary sentinel'
    $ordinaryHash = (Get-FileHash (Join-Path $ordinary 'business-world.json')).Hash
    $ordinaryMarkerHash = (Get-FileHash (Join-Path $ordinary 'windows-business-playtest.json')).Hash
    Invoke-Launcher $ordinary @{ Resume = $true }
    Assert-Launcher ((Get-FileHash (Join-Path $ordinary 'windows-business-playtest.json')).Hash -eq $ordinaryMarkerHash) 'Ordinary resume preserves marker bytes'
    Invoke-Launcher $ordinary @{ Resume = $true; EnableCombatTest = $true } 'Save mode mismatch'
    Assert-Launcher (@(Build-Calls).Count -eq 0 -and $global:BusinessLauncherTestState.ProbeCalls -eq 0) 'Cross-mode rejection precedes build and native probe'
    Invoke-Launcher $ordinary @{} 'SaveDirectory already exists'
    Assert-Launcher ((Get-FileHash (Join-Path $ordinary 'business-world.json')).Hash -eq $ordinaryHash) 'Ordinary world bytes were never rewritten'
    $missingTest = Join-Path $temp 'missing resources'
    Invoke-Launcher $missingTest @{ EnableCombatTest = $true } 'Missing required Container path'
    Assert-Launcher (-not (Test-Path $missingTest) -and @(Build-Calls).Count -eq 0) 'Missing test resources create no save and start no build'
    foreach ($file in @('npcs.original.txt', 'quanzhou-west.ini.raw', 'quanzhou-west-Npc_S.dat', 'quanzhou-west-navigation.json.gz')) {
        Write-FixtureFile (Join-Path $fixture ('server-business/Online/CombatTestMap/Resources/' + $file))
    }
    Write-FixtureFile (Join-Path $fixture 'server-business/Online/CombatTestItems/Resources/catalog.json')
    $testSave = Join-Path $temp 'combat test new'
    Invoke-Launcher $testSave @{ EnableCombatTest = $true }
    $testArgs = @(Host-Calls)[0].Arguments
    Assert-Launcher (@($testArgs | Where-Object { $_ -eq '--enable-combat-test' }).Count -eq 1) 'Explicit test startup forwards combat flag exactly once'
    Assert-Launcher ((Argument-Value $testArgs '--combat-test-map-data') -eq (Join-Path $fixture 'server-business/Online/CombatTestMap/Resources')) 'Test map path reaches Host'
    Assert-Launcher ((Argument-Value $testArgs '--combat-test-item-data') -eq (Join-Path $fixture 'server-business/Online/CombatTestItems/Resources')) 'Test item path reaches Host'
    Assert-Launcher ((Marker $testSave).mode -eq 'combat-test') 'New test save marker binds combat-test mode'
    Write-FixtureFile (Join-Path $testSave 'business-world.json') 'synthetic combat-test sentinel'
    $testHash = (Get-FileHash (Join-Path $testSave 'business-world.json')).Hash
    $testMarkerHash = (Get-FileHash (Join-Path $testSave 'windows-business-playtest.json')).Hash
    Invoke-Launcher $testSave @{ Resume = $true } 'Save mode mismatch'
    Invoke-Launcher $testSave @{ Resume = $true; EnableCombatTest = $true }
    Assert-Launcher ((Get-FileHash (Join-Path $testSave 'windows-business-playtest.json')).Hash -eq $testMarkerHash) 'Test resume preserves marker bytes'
    Assert-Launcher ((Get-FileHash (Join-Path $testSave 'business-world.json')).Hash -eq $testHash) 'Test world bytes were never rewritten'
    $legacy = Join-Path $temp 'legacy'
    Write-Marker $legacy @{ schema = 'windows-business-playtest-v1'; createdUtc = '2026-01-01T00:00:00Z' }
    $legacyHash = (Get-FileHash (Join-Path $legacy 'windows-business-playtest.json')).Hash
    Invoke-Launcher $legacy @{ Resume = $true }
    Invoke-Launcher $legacy @{ Resume = $true; EnableCombatTest = $true } 'legacy ordinary save'
    Assert-Launcher ((Get-FileHash (Join-Path $legacy 'windows-business-playtest.json')).Hash -eq $legacyHash) 'Legacy v1 ordinary resume does not migrate or relabel marker'
    $missing = Join-Path $temp 'missing save'
    Invoke-Launcher $missing @{ Resume = $true; EnableCombatTest = $true } 'Cannot resume a missing'
    Invoke-Launcher 'relative-save' @{ EnableCombatTest = $true } 'absolute separate'
    $noMarker = Join-Path $temp 'unmarked'
    $null = New-Item -ItemType Directory -Path $noMarker
    Invoke-Launcher $noMarker @{ Resume = $true; EnableCombatTest = $true } 'Missing required Leaf path'
    $badMarker = Join-Path $temp 'bad marker'
    Write-Marker $badMarker @{ schema = 'unrecognized-v999' }
    Invoke-Launcher $badMarker @{ Resume = $true } 'Unrecognized playtest save marker'
    Write-Marker $badMarker @{ schema = 'windows-business-playtest-v2' }
    Invoke-Launcher $badMarker @{ Resume = $true } 'Save mode mismatch'
    Write-Marker $badMarker @{ schema = 'windows-business-playtest-v2'; mode = 'unknown' }
    Invoke-Launcher $badMarker @{ Resume = $true; EnableCombatTest = $true } 'Save mode mismatch'
    Write-FixtureFile (Join-Path $badMarker 'windows-business-playtest.json') '{'
    Invoke-Launcher $badMarker @{ Resume = $true } '*'
    Assert-Launcher (@(Build-Calls).Count -eq 0 -and $global:BusinessLauncherTestState.ProbeCalls -eq 0) 'Corrupt JSON marker fails before build or probe'
    Write-Marker $badMarker @{ schema = @('windows-business-playtest-v1') }
    Invoke-Launcher $badMarker @{ Resume = $true } 'Unrecognized playtest save marker'
    Write-Marker $badMarker @{ schema = 'windows-business-playtest-v2'; mode = @('combat-test') }
    Invoke-Launcher $badMarker @{ Resume = $true; EnableCombatTest = $true } 'Save mode mismatch'
    foreach ($wholeJson in @('null', '[]', '[{"schema":"windows-business-playtest-v2","mode":"combat-test"}]', '[{"schema":"windows-business-playtest-v2","mode":"combat-test"},{"schema":"windows-business-playtest-v2","mode":"combat-test"}]')) {
        Write-FixtureFile (Join-Path $badMarker 'windows-business-playtest.json') $wholeJson
        Invoke-Launcher $badMarker @{ Resume = $true; EnableCombatTest = $true } '*'
        Assert-Launcher (@(Build-Calls).Count -eq 0 -and $global:BusinessLauncherTestState.ProbeCalls -eq 0) 'Non-object marker fails before build or probe'
    }
    $hostFailure = Join-Path $temp 'host failure'
    $global:BusinessLauncherTestState.HostCode = 7
    Invoke-Launcher $hostFailure @{ EnableCombatTest = $true } 'BusinessHost exited with code 7' 1
    $global:BusinessLauncherTestState.HostCode = 0
    Assert-Launcher ((Marker $hostFailure).mode -eq 'combat-test') 'Failed Host preserves the explicit test marker for a deliberate resume'
    $adjacent = Join-Path $fixture 'server-business/Online/bin/Debug/net8.0/business_lua.dll'
    Write-FixtureFile $adjacent 'different adjacent native library'
    $collisionHash = (Get-FileHash $adjacent).Hash
    $collisionSave = Join-Path $temp 'native collision'
    Invoke-Launcher $collisionSave @{ EnableCombatTest = $true } 'different business_lua.dll'
    Assert-Launcher ((Get-FileHash $adjacent).Hash -eq $collisionHash -and -not (Test-Path $collisionSave)) 'Conflicting app-local native library is not overwritten and no save is created'
    Copy-Item -LiteralPath $native -Destination $adjacent -Force
    $buildFailure = Join-Path $temp 'build failure'
    $global:BusinessLauncherTestState.BuildCode = 1
    Invoke-Launcher $buildFailure @{ EnableCombatTest = $true } 'BusinessHost build failed'
    $global:BusinessLauncherTestState.BuildCode = 0
    Assert-Launcher (-not (Test-Path $buildFailure)) 'Build failure creates no save'
    $probeFailure = Join-Path $temp 'probe failure'
    $global:BusinessLauncherTestState.ProbeCode = 1
    Invoke-Launcher $probeFailure @{ EnableCombatTest = $true } 'Native DLL validation failed'
    $global:BusinessLauncherTestState.ProbeCode = 0
    Assert-Launcher (-not (Test-Path $probeFailure) -and @(Build-Calls).Count -eq 0) 'Probe failure creates no save and starts no build'
    $global:BusinessLauncherTestState.RaceSave = Join-Path $temp 'appeared during build'
    Invoke-Launcher $global:BusinessLauncherTestState.RaceSave @{ EnableCombatTest = $true } 'appeared during startup'
    Assert-Launcher (-not (Test-Path (Join-Path $global:BusinessLauncherTestState.RaceSave 'windows-business-playtest.json'))) 'Concurrent appearing directory is not marked or opened'
    $global:BusinessLauncherTestState.RaceSave = $null
    $enabledLegacy = Join-Path $temp 'ordinary options'
    Invoke-Launcher $enabledLegacy @{ EnableShaolinTravel = $true; EnableQuest283 = $true }
    $optionArgs = @(Host-Calls)[0].Arguments
    Assert-Launcher ($optionArgs -contains '--enable-shaolin-travel' -and $optionArgs -contains '--enable-quest283' -and $optionArgs -notcontains '--enable-combat-test') 'Existing Shaolin and Quest283 options remain independent of test mode'
    Invoke-Launcher (Join-Path $temp 'bad quest options') @{ EnableQuest283 = $true } 'requires EnableShaolinTravel'
    $result = [ordered]@{
        schema = 'windows-business-launcher-mocked-powershell-v1'; passed = $true
        assertions = $global:BusinessLauncherTestState.Results.Count; checks = $global:BusinessLauncherTestState.Results.ToArray()
        runtime = $PSVersionTable.PSVersion.ToString(); platform = [Environment]::OSVersion.ToString()
        launcherSha256 = (Get-FileHash $sourceLauncher -Algorithm SHA256).Hash.ToLowerInvariant()
        testScriptSha256 = (Get-FileHash $PSCommandPath -Algorithm SHA256).Hash.ToLowerInvariant()
        unchangedCommonSha256 = (Get-FileHash $sourceCommon -Algorithm SHA256).Hash.ToLowerInvariant()
        realDotnetBuild = $false; realNativeProbe = $false; realBusinessHost = $false; realGodot = $false
        windowsGameplayValidated = $false
    }
    if ($ReportPath) {
        if (Test-Path -LiteralPath $ReportPath) { throw 'ReportPath already exists; choose a new report path.' }
        $result | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $ReportPath -Encoding UTF8
    }
    Write-Host "PASS: $($global:BusinessLauncherTestState.Results.Count) mocked PowerShell launcher assertions. This is not Windows gameplay validation."
} finally {
    $env:OS = $oldOs
    $env:PATH = $oldPath
    $env:STARTER_TOWN_SOURCE_CONTRACT = $oldContract
    Remove-Variable -Name BusinessLauncherTestState -Scope Global
    # Only this test's uniquely created fixture is removed, never a user save.
    if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp -Recurse -Force }
}
