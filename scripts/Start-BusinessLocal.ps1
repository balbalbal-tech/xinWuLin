param([Parameter(Mandatory=$true)][ValidateSet('Server','Client')][string]$Target)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$Root = Split-Path $PSScriptRoot -Parent
$ConfigPath = Join-Path $Root 'runtime/business-launcher.local.json'
$Config = @{}

function Resolve-LocalFile([string]$Value, [string]$Label) {
    $Value = $Value.Trim().Trim('"')
    if (-not [IO.Path]::IsPathRooted($Value)) { $Value = Join-Path $Root $Value }
    if (-not (Test-Path -LiteralPath $Value -PathType Leaf)) { throw "$Label not found: $Value" }
    return (Resolve-Path -LiteralPath $Value).Path
}
function Get-LocalFile([string]$Key, [string]$Label, [string[]]$Candidates) {
    if ($Config.ContainsKey($Key)) { return Resolve-LocalFile $Config[$Key] $Label }
    foreach ($candidate in $Candidates) {
        if ($candidate -and (Test-Path -LiteralPath $candidate -PathType Leaf)) { return Resolve-LocalFile $candidate $Label }
    }
    Write-Host "$Label was not found automatically. Enter its full file path once."
    Write-Host "The path is stored only in $ConfigPath (ignored by Git)."
    $path = Resolve-LocalFile (Read-Host $Label) $Label
    $Config[$Key] = $path
    $directory = Split-Path $ConfigPath -Parent
    if (-not (Test-Path -LiteralPath $directory)) { $null = New-Item -ItemType Directory -Path $directory }
    $Config | ConvertTo-Json | Set-Content -LiteralPath $ConfigPath -Encoding UTF8
    return $path
}

try {
    . (Join-Path $PSScriptRoot 'Windows-BusinessCommon.ps1')
    Require-WindowsBusiness
    if (Test-Path -LiteralPath $ConfigPath) {
        $json = Get-Content -LiteralPath $ConfigPath -Raw
        if (-not $json.TrimStart().StartsWith('{')) { throw "Expected a JSON object in $ConfigPath" }
        $saved = $json | ConvertFrom-Json
        foreach ($property in $saved.PSObject.Properties) {
            if ($property.Name -notin @('Maps','Godot') -or $property.Value -isnot [string] -or [string]::IsNullOrWhiteSpace($property.Value)) {
                throw "Invalid launcher setting '$($property.Name)' in $ConfigPath. Only Maps and Godot file paths are supported."
            }
            $Config[$property.Name] = $property.Value
        }
    }
    Write-Host "xinWuLin $Target | repository: $Root | port: 9001"
    if ($Target -eq 'Server') {
        $save = Join-Path $Root 'runtime/playtest-save-01'
        # Always resume. A missing/ordinary/incompatible save is never replaced.
        if (-not (Test-Path -LiteralPath $save -PathType Container)) { throw "Existing combat-test save not found: $save. Restore the original save; this launcher never creates a new one." }
        $native = Resolve-LocalFile 'runtime/native-win64-business-01/business_lua.dll' 'Windows native library'
        if (-not (Get-Command python -ErrorAction SilentlyContinue)) { throw 'x64 Python (python on PATH) is required for the native ABI probe.' }
        $maps = Get-LocalFile 'Maps' 'maps_s.pak' @(
            (Join-Path $Root 'maps_s.pak'),
            (Join-Path $Root 'runtime/maps_s.pak'),
            (Join-Path $Root 'runtime/native-win64-business-01/maps_s.pak')
        )
        Write-Host "Resuming combat-test save: $save"
        & (Join-Path $PSScriptRoot 'Run-BusinessServer.ps1') -Maps $maps -NativeLibrary $native -SaveDirectory $save -Port 9001 -Resume -EnableCombatTest
    } else {
        $godotDirectory = 'Godot_v4.6.3-stable_mono_win64'
        $godotExe = 'Godot_v4.6.3-stable_mono_win64_console.exe'
        $godotGui = 'Godot_v4.6.3-stable_mono_win64.exe'
        $candidates = @()
        foreach ($directory in @((Join-Path (Split-Path $Root -Parent) $godotDirectory), "D:\$godotDirectory", (Join-Path $Root $godotDirectory))) {
            $candidates += Join-Path $directory $godotExe
            $candidates += Join-Path $directory $godotGui
        }
        $godot = Get-LocalFile 'Godot' 'Godot 4.6.3 .NET x64 executable' $candidates
        Write-Host 'Start the server first; wait for the actual business-ui listening 127.0.0.1:9001 message.'
        & (Join-Path $PSScriptRoot 'Run-BusinessClient.ps1') -Godot $godot -Port 9001
    }
    exit 0
} catch {
    Write-Host ''
    Write-Host "Launch failed: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "See docs/windows-double-click-20261013/README.md. Local path settings: $ConfigPath"
    exit 1
}
