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
    Save-LocalConfig
    return $path
}

function Save-LocalConfig {
    $directory = Split-Path $ConfigPath -Parent
    if (-not (Test-Path -LiteralPath $directory)) { $null = New-Item -ItemType Directory -Path $directory }
    $Config | ConvertTo-Json | Set-Content -LiteralPath $ConfigPath -Encoding UTF8
}
function Resolve-SavePath([string]$Value) {
    $Value = $Value.Trim().Trim('"')
    if ([string]::IsNullOrWhiteSpace($Value)) { throw 'Save selection cancelled.' }
    if (-not [IO.Path]::IsPathRooted($Value)) { $Value = Join-Path $Root $Value }
    return [IO.Path]::GetFullPath($Value)
}
function Test-CombatSave([string]$Directory) {
    $marker = Join-Path $Directory 'windows-business-playtest.json'
    if (-not (Test-Path -LiteralPath $Directory -PathType Container) -or -not (Test-Path -LiteralPath $marker -PathType Leaf)) { return $false }
    try {
        $text = Get-Content -LiteralPath $marker -Raw
        if (-not $text.TrimStart().StartsWith('{')) { return $false }
        $value = $text | ConvertFrom-Json
        return ($value.PSObject.Properties['schema'] -and $value.PSObject.Properties['mode'] -and
            $value.schema -is [string] -and $value.mode -is [string] -and
            $value.schema -eq 'windows-business-playtest-v2' -and $value.mode -eq 'combat-test')
    } catch { return $false }
}
function Select-CombatSave {
    if ($Config.ContainsKey('SaveDirectory')) {
        $path = Resolve-SavePath $Config['SaveDirectory']
        if (-not (Test-CombatSave $path)) {
            throw "Configured combat-test save is missing or has an incompatible marker: $path. Restore the original directory or remove only SaveDirectory from $ConfigPath to select again. Do not edit the save marker/world."
        }
        return @{ Path=$path; Resume=$true }
    }
    $runtime = Join-Path $Root 'runtime'
    $choices = @()
    if (Test-Path -LiteralPath $runtime -PathType Container) {
        $choices = @(Get-ChildItem -LiteralPath $runtime -Directory | Sort-Object Name | Where-Object { Test-CombatSave $_.FullName })
    }
    if ($choices.Count -eq 1) {
        return @{ Path=$choices[0].FullName; Resume=$true }
    }
    Write-Host 'Ordinary/legacy saves cannot be resumed in combat-test mode. They will be left unchanged.'
    Write-Host 'Choose an existing combat-test save. No newest-save guessing or ordinary-save migration is performed.'
    for ($i = 0; $i -lt $choices.Count; $i++) { Write-Host "$($i + 1): $($choices[$i].FullName)" }
    $newPath = Join-Path $runtime 'combat-test-save-01'
    Write-Host 'E: Enter another EXISTING combat-test directory'
    Write-Host "N: Create a NEW separate combat-test save at $newPath (new test account/character; ordinary progress is not copied)"
    Write-Host 'Q or Enter: Cancel'
    $answer = (Read-Host 'Selection').Trim()
    if ($answer -eq 'E') {
        $path = Resolve-SavePath (Read-Host 'Existing combat-test save directory')
        if (-not (Test-CombatSave $path)) { throw "Not a recognized existing combat-test save: $path. No save was changed." }
        return @{ Path=$path; Resume=$true }
    }
    if ($answer -eq 'N') {
        if (Test-Path -LiteralPath $newPath) { throw "New save destination already exists: $newPath. Nothing was overwritten. Select an existing valid combat-test save instead." }
        return @{ Path=$newPath; Resume=$false }
    }
    $index = 0
    if ([int]::TryParse($answer, [ref]$index) -and $index -ge 1 -and $index -le $choices.Count) {
        return @{ Path=$choices[$index - 1].FullName; Resume=$true }
    }
    throw 'Save selection cancelled; no save was created or changed.'
}

function Import-LocalConfig {
    if (-not (Test-Path -LiteralPath $ConfigPath)) { return }
    $json = Get-Content -LiteralPath $ConfigPath -Raw
    if (-not $json.TrimStart().StartsWith('{')) { throw "Expected a JSON object in $ConfigPath" }
    $saved = $json | ConvertFrom-Json
    foreach ($property in $saved.PSObject.Properties) {
        if ($property.Name -in @('TumoDemo','BladeActionDemo','BladeRootCombat','BladeRootField','BladeRootEndurance')) {
            if ($property.Value -isnot [bool]) { throw "$($property.Name) must be a JSON boolean." }
            if ($property.Value) {
                if ($property.Name -eq 'TumoDemo') { throw '旧TumoDemo v1已替换，请使用 -BladeActionDemo 和独立新档；旧存档不会迁移。' }
                if ($property.Name -eq 'BladeRootEndurance') { throw 'BladeRootEndurance is an isolated catalog18 fresh mobile profile (Tumo/Wubu/Zhanmo/Ranmu/Fengmo/Wuchang/Damo/Luohan/Jiaye/Weituo/Wenshu/Daxumi/Fuhu); old catalog saves are not migrated. Use test menu25 or scripts/Start-MobileRepeatedLocal.ps1 -Target Server or Client -BladeRootEndurance; this ordinary launcher cannot enable it.' }
                if ($property.Name -eq 'BladeRootField') { throw 'BladeRootField is an isolated catalog18 fresh mobile profile (Tumo/Wubu/Zhanmo/Ranmu/Fengmo/Wuchang/Damo/Luohan/Jiaye/Weituo/Wenshu/Daxumi/Fuhu); old catalog saves are not migrated. Use test menu24 or scripts/Start-MobileRepeatedLocal.ps1 -Target Server or Client -BladeRootField; this ordinary launcher cannot enable it.' }
                if ($property.Name -eq 'BladeRootCombat') { throw 'BladeRootCombat is an isolated catalog18 fresh mobile profile (Tumo/Wubu/Zhanmo/Ranmu/Fengmo/Wuchang/Damo/Luohan/Jiaye/Weituo/Wenshu/Daxumi/Fuhu); old catalog saves are not migrated. Use test menu23 or scripts/Start-MobileRepeatedLocal.ps1 -Target Server or Client -BladeRootCombat; this ordinary launcher cannot enable it.' }
                throw 'BladeActionDemo is an isolated fresh mobile profile. Use scripts/Start-MobileRepeatedLocal.ps1 -Target Server or Client -BladeActionDemo; this ordinary launcher cannot enable it.'
            }
            $Config[$property.Name] = $property.Value
            continue
        }
        if ($property.Name -in @('MobileMultiCornerPath','MobileNpcDialogue','MobileTaskValueNotifications','MobileTaskValueNotificationsServer','MobileOriginalNpcDialogue','MobileManualLevelUp','MobileStarter261','MobileCombatPractice','MobileCombatDensity','MobileCombatSecond','MobileCombatField','MobileCombatRetaliation','MobileCombatRevive','MobileCombatRemoteLife','MobileCombatFuhu','MobileCombatFuhuTiming','MobileCombatLuohanTiming','MobileCombatLuohanStop','MobileCombatJiayeStop','MobileCombatFuhuStop','MobileCombatJiayeTiming','MobileCombatBasicAttack','MobileCombatWenshu','MobileCombatWeituo','MobileCombatDaxumi','MobileCombatMedicine','MobileCombatHpMedicine','MobileCombatWander','MobileCombatChase','MobileCombatDensityChase','MobileMedicineShortcut','MobileHpMedicineShortcut','MobileCombatDensityWander','MobileCombatFieldWander','MobileEquipmentCombat','MobileRemoteCombatPreview','MobileRemoteCombatJiayePreview','MobileRemoteCombatFuhuPreview')) {
            if ($property.Value -isnot [bool]) { throw "$($property.Name) must be a JSON boolean (true or false) in $ConfigPath" }
            # Preserve the other launcher's explicit setting; never enable it here.
            $Config[$property.Name] = $property.Value
            if ($property.Value) {
                Write-Host "$($property.Name)=true applies only to its supported mobile launcher. This ordinary/combat launcher does not enable mobile extensions; the setting is preserved."
            }
        } elseif ($property.Name -in @('Maps','Godot','SaveDirectory','OriginalNpcRealm')) {
            if ($property.Value -isnot [string] -or [string]::IsNullOrWhiteSpace($property.Value)) { throw "Invalid $($property.Name) path in $ConfigPath" }
            $Config[$property.Name] = $property.Value
        } else {
            throw "Invalid launcher setting '$($property.Name)' in $ConfigPath. Supported: Maps, Godot, SaveDirectory, MobileMultiCornerPath, MobileNpcDialogueTest, MobileNpcDialogue, MobileTaskValueNotifications, MobileTaskValueNotificationsServer, MobileOriginalNpcDialogue, MobileManualLevelUp, MobileStarter261, MobileCombatPractice, MobileCombatDensity, MobileCombatSecond, MobileCombatField, MobileCombatRetaliation, MobileCombatRevive, MobileCombatRemoteLife, MobileCombatFuhu, MobileCombatFuhuTiming, MobileCombatLuohanTiming, MobileCombatLuohanStop, MobileCombatJiayeStop, MobileCombatFuhuStop, MobileCombatJiayeTiming, MobileCombatBasicAttack, MobileCombatWenshu, MobileCombatWeituo, MobileCombatDaxumi, MobileCombatMedicine, MobileCombatHpMedicine, MobileCombatWander, MobileCombatChase, MobileCombatDensityChase, MobileMedicineShortcut, MobileHpMedicineShortcut, MobileCombatDensityWander, MobileCombatFieldWander, MobileEquipmentCombat, MobileRemoteCombatPreview, MobileRemoteCombatJiayePreview, MobileRemoteCombatFuhuPreview and OriginalNpcRealm."
        }
    }
}

try {
    . (Join-Path $PSScriptRoot 'Windows-BusinessCommon.ps1')
    Require-WindowsBusiness
    Import-LocalConfig
    Write-Host "xinWuLin $Target | repository: $Root | port: 9001"
    if ($Target -eq 'Server') {
        $selection = Select-CombatSave
        $save = $selection.Path
        $native = Resolve-LocalFile 'runtime/native-win64-business-01/business_lua.dll' 'Windows native library'
        if (-not (Get-Command python -ErrorAction SilentlyContinue)) { throw 'x64 Python (python on PATH) is required for the native ABI probe.' }
        $maps = Get-LocalFile 'Maps' 'maps_s.pak' @(
            (Join-Path $Root 'maps_s.pak'),
            (Join-Path $Root 'runtime/maps_s.pak'),
            (Join-Path $Root 'runtime/native-win64-business-01/maps_s.pak')
        )
        if ($selection.Resume) {
            $Config['SaveDirectory'] = $save
            Save-LocalConfig
            Write-Host "Resuming combat-test save: $save"
        } else { Write-Host "Creating explicitly selected separate combat-test save: $save" }
        try {
            & (Join-Path $PSScriptRoot 'Run-BusinessServer.ps1') -Maps $maps -NativeLibrary $native -SaveDirectory $save -Port 9001 -Resume:$selection.Resume -EnableCombatTest
        } finally {
            # The official launcher alone creates the marker/save. Remember only
            # a directory it actually created, never a failed pending new path.
            if (-not $selection.Resume -and (Test-CombatSave $save)) {
                $Config['SaveDirectory'] = $save
                Save-LocalConfig
            }
        }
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
