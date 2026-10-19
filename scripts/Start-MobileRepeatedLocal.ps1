param([Parameter(Mandatory=$true)][ValidateSet('Server','Client')][string]$Target, [switch]$OrdinaryCreature, [ValidateSet('25','8')][int]$MobileMap = 25, [switch]$CrossMap, [switch]$TwoPlayer, [switch]$TwoPlayerCrossMap, [switch]$EquipmentPreview, [switch]$EquipmentCrossMap, [switch]$SkipClientBuild, [switch]$BoundedPortalLifetime, [switch]$MobileManualLevelUp, [switch]$MobileStarter261, [switch]$MobileCombatPractice, [switch]$MobileCombatDensity, [switch]$MobileCombatSecond, [switch]$MobileCombatField, [switch]$MobileCombatRetaliation, [switch]$MobileCombatRevive, [switch]$MobileCombatRemoteLife, [switch]$MobileCombatFuhu, [switch]$MobileCombatFuhuTiming, [switch]$MobileCombatLuohanTiming, [switch]$MobileCombatLuohanStop, [switch]$MobileCombatJiayeStop, [switch]$MobileCombatFuhuStop, [switch]$MobileCombatJiayeTiming, [switch]$MobileCombatBasicAttack, [switch]$MobileCombatWenshu, [switch]$MobileCombatWeituo, [switch]$MobileCombatDaxumi, [switch]$MobileCombatMedicine, [switch]$MobileCombatHpMedicine, [switch]$MobileCombatWander, [switch]$MobileCombatChase, [switch]$MobileCombatDensityChase, [switch]$MobileMedicineShortcut, [switch]$MobileHpMedicineShortcut, [switch]$MobileCombatDensityWander, [switch]$MobileCombatFieldWander, [switch]$FieldCombatPreset, [switch]$WeituoCombatPreset, [switch]$MobileIronSpear, [switch]$IronSpearCombatPreset, [switch]$DaxumiCombatPreset, [switch]$MobileWeaponSupply, [switch]$WeaponSupplyCombatPreset, [switch]$FuhuTimingCombatPreset, [switch]$LuohanTimingCombatPreset, [switch]$MobileWeaponInstance, [switch]$WeaponInstanceCombatPreset, [switch]$JiayeTimingCombatPreset, [switch]$SourceLoopCombatPreset, [switch]$BasicAttackCombatPreset, [switch]$CombinedCombatPreset, [switch]$MobileEquipmentCombat, [switch]$EquipmentCombatPreset, [switch]$MobileRemoteCombatPreview, [switch]$MobileRemoteCombatJiayePreview, [switch]$MobileRemoteCombatFuhuPreview, [switch]$RemoteCombatPreset, [switch]$RemoteJiayeCombatPreset, [switch]$RemoteFuhuCombatPreset, [switch]$LuohanStopCombatPreset, [switch]$PracticeStopCombatPreset, [switch]$MobileMultiCornerPath, [switch]$MultiCornerCrossMapPreset, [switch]$FemaleMap25, [switch]$FemaleEquipmentMap25, [switch]$FemaleEquipmentTwoPlayerMap25, [switch]$TumoDemo, [switch]$BladeActionDemo, [switch]$BladeRootCombat, [switch]$BladeRootField, [switch]$BladeRootEndurance)
if ($PSBoundParameters.ContainsKey('TumoDemo')) { throw '旧TumoDemo v1入口已由BladeActionDemo v2替代。请使用 -BladeActionDemo 和独立新档；旧存档保留，不迁移、不重发戒刀。' }
# NEW independent root-only combat. The old menu22 action demo remains isolated.
if ($BladeRootEndurance) {
    foreach ($key in $PSBoundParameters.Keys) {
        if ($key -notin @('Target','BladeRootEndurance') -and -not ($Target -eq 'Client' -and $key -eq 'SkipClientBuild')) { throw "BladeRootEndurance has fixed capabilities; only Client may use SkipClientBuild; do not combine it with $key." }
    }
    $EquipmentCrossMap = $true
    $OrdinaryCreature = $true
    $MobileMultiCornerPath = $true
    $BoundedPortalLifetime = ($Target -eq 'Server')
    . (Join-Path $PSScriptRoot 'MobileFieldCombatPreset.ps1')
}
if ($BladeRootField) {
    foreach ($key in $PSBoundParameters.Keys) {
        if ($key -notin @('Target','BladeRootField') -and -not ($Target -eq 'Client' -and $key -eq 'SkipClientBuild')) { throw "BladeRootField has fixed capabilities; only Client may use SkipClientBuild; do not combine it with $key." }
    }
    $EquipmentCrossMap = $true
    $OrdinaryCreature = $true
    $MobileMultiCornerPath = $true
    $BoundedPortalLifetime = ($Target -eq 'Server')
    . (Join-Path $PSScriptRoot 'MobileFieldCombatPreset.ps1')
}
if ($BladeRootCombat) {
    foreach ($key in $PSBoundParameters.Keys) {
        if ($key -notin @('Target','BladeRootCombat') -and -not ($Target -eq 'Client' -and $key -eq 'SkipClientBuild')) { throw "BladeRootCombat has fixed capabilities; only Client may use SkipClientBuild; do not combine it with $key." }
    }
    $EquipmentCrossMap = $true
    $OrdinaryCreature = $true
    $MobileMultiCornerPath = $true
    $BoundedPortalLifetime = ($Target -eq 'Server')
    . (Join-Path $PSScriptRoot 'MobileFieldCombatPreset.ps1')
}
# NEW isolated action-demo entry. Read resource paths only, with its own save.
# Do not turn a shared JSON setting or an old appearance item into demo authority.
if ($BladeActionDemo) {
    foreach ($key in $PSBoundParameters.Keys) {
        if ($key -notin @('Target','BladeActionDemo')) { throw "BladeActionDemo has fixed capabilities and one client; do not combine it with $key." }
    }
    $EquipmentCrossMap = $true
    $OrdinaryCreature = $true
    $MobileMultiCornerPath = $true
    $BoundedPortalLifetime = ($Target -eq 'Server')
    . (Join-Path $PSScriptRoot 'MobileFieldCombatPreset.ps1')
}
# Explicit separate NEW test preset. Reject per-call overrides instead of quietly
# combining unrelated experimental flags; existing launchers never enter this branch.
if ($FemaleEquipmentTwoPlayerMap25) {
    if ($PSBoundParameters.ContainsKey('FemaleMap25') -or $PSBoundParameters.ContainsKey('FemaleEquipmentMap25')) { throw 'Choose only FemaleEquipmentTwoPlayerMap25.' }
    $FemaleEquipmentMap25 = $true
}
if ($FemaleEquipmentMap25) {
    if ($PSBoundParameters.ContainsKey('FemaleMap25')) { throw 'Choose either FemaleMap25 or FemaleEquipmentMap25, not both.' }
    $FemaleMap25 = $true
}
if ($FemaleMap25) {
    $FemaleSwitch = if ($FemaleEquipmentTwoPlayerMap25) { 'FemaleEquipmentTwoPlayerMap25' } elseif ($FemaleEquipmentMap25) { 'FemaleEquipmentMap25' } else { 'FemaleMap25' }
    foreach ($key in $PSBoundParameters.Keys) {
        if ($key -notin @('Target',$FemaleSwitch) -and -not ($FemaleEquipmentTwoPlayerMap25 -and $Target -eq 'Client' -and $key -eq 'SkipClientBuild')) { throw "FemaleMap25 is an isolated fixed profile; do not combine it with $key." }
    }
    . (Join-Path $PSScriptRoot 'MobileFieldCombatPreset.ps1')
}
$FieldPreset = $null
$PairedCombatPreset = $FieldCombatPreset -or $WeituoCombatPreset -or $IronSpearCombatPreset -or $DaxumiCombatPreset -or $WeaponSupplyCombatPreset -or $FuhuTimingCombatPreset -or $LuohanTimingCombatPreset -or $WeaponInstanceCombatPreset -or $JiayeTimingCombatPreset -or $SourceLoopCombatPreset -or $BasicAttackCombatPreset -or $CombinedCombatPreset -or $EquipmentCombatPreset -or $RemoteCombatPreset -or $RemoteJiayeCombatPreset -or $RemoteFuhuCombatPreset -or $LuohanStopCombatPreset -or $PracticeStopCombatPreset -or $MultiCornerCrossMapPreset
if (@($FieldCombatPreset,$WeituoCombatPreset,$IronSpearCombatPreset,$DaxumiCombatPreset,$WeaponSupplyCombatPreset,$FuhuTimingCombatPreset,$LuohanTimingCombatPreset,$WeaponInstanceCombatPreset,$JiayeTimingCombatPreset,$SourceLoopCombatPreset,$BasicAttackCombatPreset,$CombinedCombatPreset,$EquipmentCombatPreset,$RemoteCombatPreset,$RemoteJiayeCombatPreset,$RemoteFuhuCombatPreset,$LuohanStopCombatPreset,$PracticeStopCombatPreset,$MultiCornerCrossMapPreset | Where-Object { $_ }).Count -gt 1) { throw 'Choose one fixed paired combat preset; presets cannot be combined.' }
if ($PairedCombatPreset) {
    $PresetSwitch = if ($MultiCornerCrossMapPreset) { 'MultiCornerCrossMapPreset' } elseif ($PracticeStopCombatPreset) { 'PracticeStopCombatPreset' } elseif ($LuohanStopCombatPreset) { 'LuohanStopCombatPreset' } elseif ($RemoteFuhuCombatPreset) { 'RemoteFuhuCombatPreset' } elseif ($RemoteJiayeCombatPreset) { 'RemoteJiayeCombatPreset' } elseif ($RemoteCombatPreset) { 'RemoteCombatPreset' } elseif ($CombinedCombatPreset) { 'CombinedCombatPreset' } elseif ($BasicAttackCombatPreset) { 'BasicAttackCombatPreset' } elseif ($EquipmentCombatPreset) { 'EquipmentCombatPreset' } elseif ($SourceLoopCombatPreset) { 'SourceLoopCombatPreset' } elseif ($WeaponInstanceCombatPreset) { 'WeaponInstanceCombatPreset' } elseif ($JiayeTimingCombatPreset) { 'JiayeTimingCombatPreset' } elseif ($LuohanTimingCombatPreset) { 'LuohanTimingCombatPreset' } elseif ($FuhuTimingCombatPreset) { 'FuhuTimingCombatPreset' } elseif ($WeaponSupplyCombatPreset) { 'WeaponSupplyCombatPreset' } elseif ($DaxumiCombatPreset) { 'DaxumiCombatPreset' } elseif ($IronSpearCombatPreset) { 'IronSpearCombatPreset' } elseif ($WeituoCombatPreset) { 'WeituoCombatPreset' } else { 'FieldCombatPreset' }
    foreach ($key in $PSBoundParameters.Keys) {
        if ($key -notin @('Target',$PresetSwitch,'SkipClientBuild')) {
            throw "$PresetSwitch has fixed paired capabilities; do not combine it with $key. Use an existing launcher for custom settings."
        }
    }
    if ($MultiCornerCrossMapPreset) {
        . (Join-Path $PSScriptRoot 'MobileMultiCornerCrossMapPreset.ps1')
        $FieldPreset = Get-MobileMultiCornerCrossMapPreset $Target
    } elseif ($PracticeStopCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobilePracticeStopCombatPreset.ps1')
        $FieldPreset = Get-MobilePracticeStopCombatPreset $Target
    } elseif ($LuohanStopCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileLuohanStopCombatPreset.ps1')
        $FieldPreset = Get-MobileLuohanStopCombatPreset $Target
    } elseif ($RemoteFuhuCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileRemoteFuhuCombatPreset.ps1')
        $FieldPreset = Get-MobileRemoteFuhuCombatPreset $Target
    } elseif ($RemoteJiayeCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileRemoteJiayeCombatPreset.ps1')
        $FieldPreset = Get-MobileRemoteJiayeCombatPreset $Target
    } elseif ($RemoteCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileRemoteCombatPreset.ps1')
        $FieldPreset = Get-MobileRemoteCombatPreset $Target
    } elseif ($CombinedCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileCombinedCombatPreset.ps1')
        $FieldPreset = Get-MobileCombinedCombatPreset $Target
    } elseif ($BasicAttackCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileBasicAttackCombatPreset.ps1')
        $FieldPreset = Get-MobileBasicAttackCombatPreset $Target
    } elseif ($EquipmentCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileEquipmentCombatPreset.ps1')
        $FieldPreset = Get-MobileEquipmentCombatPreset $Target
    } elseif ($SourceLoopCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileSourceLoopCombatPreset.ps1')
        $FieldPreset = Get-MobileSourceLoopCombatPreset $Target
    } elseif ($WeaponInstanceCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileWeaponInstanceCombatPreset.ps1')
        $FieldPreset = Get-MobileWeaponInstanceCombatPreset $Target
    } elseif ($JiayeTimingCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileJiayeTimingCombatPreset.ps1')
        $FieldPreset = Get-MobileJiayeTimingCombatPreset $Target
    } elseif ($LuohanTimingCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileLuohanTimingCombatPreset.ps1')
        $FieldPreset = Get-MobileLuohanTimingCombatPreset $Target
    } elseif ($FuhuTimingCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileFuhuTimingCombatPreset.ps1')
        $FieldPreset = Get-MobileFuhuTimingCombatPreset $Target
    } elseif ($WeaponSupplyCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileWeaponSupplyCombatPreset.ps1')
        $FieldPreset = Get-MobileWeaponSupplyCombatPreset $Target
    } elseif ($DaxumiCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileDaxumiCombatPreset.ps1')
        $FieldPreset = Get-MobileDaxumiCombatPreset $Target
    } elseif ($IronSpearCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileIronSpearCombatPreset.ps1')
        $FieldPreset = Get-MobileIronSpearCombatPreset $Target
    } elseif ($WeituoCombatPreset) {
        . (Join-Path $PSScriptRoot 'MobileWeituoCombatPreset.ps1')
        $FieldPreset = Get-MobileWeituoCombatPreset $Target
    } else {
        . (Join-Path $PSScriptRoot 'MobileFieldCombatPreset.ps1')
        $FieldPreset = Get-MobileFieldCombatPreset $Target
    }
    $EquipmentCrossMap = $FieldPreset.EquipmentCrossMap
    $BoundedPortalLifetime = $FieldPreset.BoundedPortalLifetime
    foreach ($key in $FieldPreset.EnabledSwitches) { Set-Variable -Name $key -Value $true }
}
if ($BoundedPortalLifetime -and ($Target -ne 'Server' -or -not $EquipmentCrossMap -or $EquipmentPreview -or $TwoPlayer -or $TwoPlayerCrossMap -or $CrossMap -or $SkipClientBuild)) {
    throw 'BoundedPortalLifetime requires Server with EquipmentCrossMap only; it is an experimental idle-only network transfer with original gameplay map events deferred.'
}
# Explicit experimental entry point; never calls or changes the ordinary/combat launcher.
. (Join-Path $PSScriptRoot 'Windows-BusinessCommon.ps1')
$Root = Split-Path $PSScriptRoot -Parent
$Port = 9001
$Profile = 'new-mobile-repeated-v1'
$SaveFolder = 'runtime/saves-mobile-repeated-v1'
$ClientLauncher = 'Start-MobileRepeated-Client.bat'
if ($FemaleMap25) {
    $Profile = if ($FemaleEquipmentTwoPlayerMap25) { 'new-mobile-two-female-equipment-map25-v1' } elseif ($FemaleEquipmentMap25) { 'new-mobile-female-equipment-map25-v1' } else { 'new-mobile-female-map25-v1' }
    $SaveFolder = if ($FemaleEquipmentTwoPlayerMap25) { 'runtime/saves-mobile-two-female-equipment-map25-v1' } elseif ($FemaleEquipmentMap25) { 'runtime/saves-mobile-female-equipment-map25-v1' } else { 'runtime/saves-mobile-female-map25-v1' }
}
if ($OrdinaryCreature) {
    $Profile = 'new-mobile-ordinary-creature-repeated-v1'
    $SaveFolder = 'runtime/saves-mobile-ordinary-creature-repeated-v1'
    $ClientLauncher = 'Start-MobileOrdinaryRepeated-Client.bat'
}
if ($CrossMap) {
    if ($MobileMap -ne 25) { throw 'CrossMap launcher starts at map25. Reopen the same save to resume its persisted map; do not combine with fixed Map8.' }
    $OrdinaryCreature = $true
    $Profile = 'new-mobile-ordinary-creature-repeated-crossmap-v1'
    $SaveFolder = 'runtime/saves-mobile-crossmap-v1'
    $ClientLauncher = 'Start-MobileCrossMap-Client.bat'
}
if ($TwoPlayer) {
    if ($CrossMap -or $MobileMap -ne 25) { throw 'TwoPlayer is fixed map25 and cannot combine with CrossMap or fixed Map8.' }
    $OrdinaryCreature = $true
    $Profile = 'new-mobile-two-player-repeated-v1'
    $SaveFolder = 'runtime/saves-mobile-two-player-v1'
    $ClientLauncher = 'Start-MobileTwoPlayer-Client.bat'
}
if ($TwoPlayerCrossMap) {
    if ($TwoPlayer -or $CrossMap) { throw 'Use TwoPlayerCrossMap alone; do not combine the older single-purpose flags.' }
    $OrdinaryCreature = $true
    $Profile = 'new-mobile-two-player-crossmap-v1'
    $SaveFolder = 'runtime/saves-mobile-two-player-crossmap-task-v1'
    $ClientLauncher = 'Start-MobileTwoPlayerCrossMap-Client.bat'
}
if ($EquipmentPreview) {
    if ($EquipmentCrossMap -or $TwoPlayer -or $TwoPlayerCrossMap -or $CrossMap -or $MobileMap -ne 25) { throw 'EquipmentPreview is fixed map25; use it alone without other two-player or cross-map flags.' }
    $OrdinaryCreature = $true
    $Profile = 'new-mobile-two-player-equipment-preview-v1'
    $SaveFolder = 'runtime/saves-mobile-two-player-equipment-preview-v1'
    $ClientLauncher = 'Start-MobileEquipmentPreview-Client.bat'
}
if ($EquipmentCrossMap) {
    if ($EquipmentPreview -or $TwoPlayer -or $TwoPlayerCrossMap -or $CrossMap) { throw 'Use EquipmentCrossMap alone; do not combine the older equipment, two-player or cross-map flags.' }
    $OrdinaryCreature = $true
    $Profile = 'new-mobile-two-player-equipment-crossmap-v1'
    $SaveFolder = 'runtime/saves-mobile-two-player-equipment-crossmap-v1'
    $ClientLauncher = 'Start-MobileEquipmentCrossMap-Client.bat'
}
if ($PairedCombatPreset) {
    $SaveFolder = $FieldPreset.SaveFolder
    $ClientLauncher = $FieldPreset.ClientLauncher
}
if ($SkipClientBuild -and ((-not $TwoPlayer -and -not $TwoPlayerCrossMap -and -not $EquipmentPreview -and -not $EquipmentCrossMap -and -not $FemaleEquipmentTwoPlayerMap25) -or $Target -ne 'Client')) { throw 'SkipClientBuild is only for the second two-player client after a successful first launch.' }
$LockedClientBuild = $TwoPlayer -or $TwoPlayerCrossMap -or $EquipmentPreview -or $EquipmentCrossMap -or $FemaleEquipmentTwoPlayerMap25
$MarkerProfile = $Profile
if ($CrossMap -or $TwoPlayerCrossMap -or $EquipmentCrossMap) { $MarkerProfile += '/portal25-8-radius2-v1' }
if ($MobileMap -eq 8 -and -not $TwoPlayerCrossMap -and -not $EquipmentCrossMap) {
    if (-not $OrdinaryCreature -or $Target -ne 'Server') { throw 'Map8 is a server-only ordinary repeated opt-in. Use the normal ordinary repeated client.' }
    $SaveFolder = 'runtime/saves-mobile-ordinary-creature-repeated-map8-v1'
    $MarkerProfile += '/fresh-mobile8-scene8-resource10008-gs105-v1'
}
if ($BladeActionDemo) { $MarkerProfile = 'new-mobile-blade-action-demo-25-8-v2'; $SaveFolder = 'runtime/saves-mobile-blade-action-demo-20261018-v2' }
if ($BladeRootCombat) { $MarkerProfile = 'new-mobile-blade-root-combat-25-8-v1'; $SaveFolder = 'runtime/saves-mobile-blade-root-combat-20261018-v1-catalog18' }
if ($BladeRootField) { $MarkerProfile = 'new-mobile-blade-root-field-25-8-v1'; $SaveFolder = 'runtime/saves-mobile-blade-root-field-20261018-v1-catalog18' }
if ($BladeRootEndurance) { $MarkerProfile = 'new-mobile-blade-root-endurance-25-8-v1'; $SaveFolder = 'runtime/saves-mobile-blade-root-endurance-20261018-v1-catalog18' }
$Python = 'python' 
$ConfigPath = Join-Path $Root 'runtime/business-launcher.local.json'
$ResourceConfigPath = if ($PairedCombatPreset -or $FemaleMap25 -or $BladeActionDemo -or $BladeRootCombat -or $BladeRootField -or $BladeRootEndurance) { Join-Path $Root 'runtime/mobile-field-combat.local.json' } else { $ConfigPath }
$Config = @{}
$MobileOriginalNpcDialogue = $false
$MobileNpcDialogueTest = $false
$MobileNpcDialogue = $false
$MobileTaskValueNotifications = $false
$MobileTaskValueNotificationsServer = $false

function Resolve-RepeatedFile([string]$Value, [string]$Label) {
    $Value = $Value.Trim().Trim('"')
    if ([string]::IsNullOrWhiteSpace($Value)) { throw "$Label path was not supplied." }
    if (-not [IO.Path]::IsPathRooted($Value)) { $Value = Join-Path $Root $Value }
    return Require-BusinessPath $Value
}
function Get-RepeatedFile([string]$Key, [string]$Label, [string[]]$Candidates) {
    if ($Config.ContainsKey($Key)) { return Resolve-RepeatedFile $Config[$Key] $Label }
    foreach ($candidate in $Candidates) {
        if (Test-Path -LiteralPath $candidate -PathType Leaf) { return Resolve-RepeatedFile $candidate $Label }
    }
    throw "$Label not found. Set $Key in $ResourceConfigPath (paths only for FieldCombat), or use the documented default location. No files were overwritten and no software was installed."
}
# Server scheduling mode, not a client authentication capability. Only the new
# fixed preset opts in; shared JSON and every existing profile keep the old path.
function Get-RepeatedServerOnlyArguments {
    if ($Target -ceq 'Server' -and $SourceLoopCombatPreset) { return @('--mobile-source-loop', 'true') }
}
function Get-RepeatedPathArguments {
    if (-not $MobileMultiCornerPath) { return }
    if ($CrossMap -or $TwoPlayer -or $TwoPlayerCrossMap -or $EquipmentPreview -or $MobileMap -ne 25 -or ($PairedCombatPreset -and -not $MultiCornerCrossMapPreset) -or
        ([bool]$OrdinaryCreature -ne [bool]$EquipmentCrossMap) -or
        ($EquipmentCrossMap -and $Target -eq 'Server' -and -not $BoundedPortalLifetime)) {
        throw 'MobileMultiCornerPath requires the isolated single-player repeated map25 or bounded EquipmentCrossMap profile. Start at map25; persisted portal25/8 may resume. The EquipmentCrossMap server requires BoundedPortalLifetime.'
    }
    return @('--mobile-multicorner-path', 'true')
}
function Get-RepeatedGrowthArguments {
    if ($MobileRemoteCombatFuhuPreview -and -not $MobileRemoteCombatPreview) { throw 'MobileRemoteCombatFuhuPreview requires MobileRemoteCombatPreview=true.' }
    if ($MobileRemoteCombatJiayePreview -and -not $MobileRemoteCombatPreview) { throw 'MobileRemoteCombatJiayePreview requires MobileRemoteCombatPreview=true.' }
    if ($MobileRemoteCombatPreview -and -not $MobileCombatPractice) { throw 'MobileRemoteCombatPreview requires MobileCombatPractice=true.' }
    if ($MobileEquipmentCombat -and (-not $MobileWeaponInstance -or -not $MobileCombatPractice)) { throw 'MobileEquipmentCombat requires MobileWeaponInstance and MobileCombatPractice.' }
    if ($MobileEquipmentCombat -and (Get-Variable MobileCombatBasicAttack -ValueOnly -ErrorAction SilentlyContinue)) { throw 'MobileEquipmentCombat and MobileCombatBasicAttack cannot be combined.' }
    if ($MobileWeaponInstance -and -not $MobileWeaponSupply) { throw 'MobileWeaponInstance requires MobileWeaponSupply=true.' }
    if ($MobileWeaponSupply -and -not $MobileIronSpear) { throw 'MobileWeaponSupply requires MobileIronSpear=true.' }
    if ($MobileIronSpear -and (-not $EquipmentCrossMap -or -not $MobileStarter261 -or -not $MobileCombatPractice)) { throw 'MobileIronSpear requires EquipmentCrossMap, MobileStarter261 and MobileCombatPractice.' }
    if (-not $MobileManualLevelUp -and -not $MobileStarter261 -and -not $MobileCombatPractice -and -not $MobileCombatDensity -and -not $MobileCombatSecond -and -not $MobileCombatField -and -not $MobileCombatRetaliation -and -not $MobileCombatRevive -and -not $MobileCombatRemoteLife -and -not $MobileCombatFuhu -and -not $MobileCombatFuhuTiming -and -not $MobileCombatLuohanTiming -and -not $MobileCombatLuohanStop -and -not $MobileCombatJiayeStop -and -not $MobileCombatFuhuStop -and -not $MobileCombatJiayeTiming -and -not $MobileCombatBasicAttack -and -not $MobileCombatWenshu -and -not $MobileCombatWeituo -and -not $MobileCombatDaxumi -and -not $MobileCombatMedicine -and -not $MobileCombatHpMedicine -and -not $MobileCombatWander -and -not $MobileCombatChase -and -not $MobileCombatDensityChase -and -not $MobileMedicineShortcut -and -not $MobileHpMedicineShortcut -and -not $MobileCombatDensityWander -and -not $MobileCombatFieldWander -and -not $MobileIronSpear -and -not $MobileWeaponSupply -and -not $MobileWeaponInstance -and -not $MobileEquipmentCombat -and -not $MobileRemoteCombatPreview -and -not $MobileRemoteCombatJiayePreview -and -not $MobileRemoteCombatFuhuPreview) { return }
    if ($MobileHpMedicineShortcut -and (-not $MobileCombatHpMedicine -or -not $MobileMedicineShortcut)) { throw 'MobileHpMedicineShortcut requires MobileCombatHpMedicine=true and MobileMedicineShortcut=true.' }
    if ($MobileMedicineShortcut -and -not $MobileCombatMedicine) { throw 'MobileMedicineShortcut requires MobileCombatMedicine=true.' }
    if ($MobileCombatDensityWander -and (-not $MobileCombatWander -or -not $MobileCombatDensity)) { throw 'MobileCombatDensityWander requires MobileCombatWander=true and MobileCombatDensity=true.' }
    if ($MobileCombatFieldWander -and (-not $MobileCombatDensityWander -or -not $MobileCombatField)) { throw 'MobileCombatFieldWander requires MobileCombatDensityWander=true and MobileCombatField=true.' }
    if ($MobileCombatChase -and (-not $MobileCombatWander -or -not $MobileCombatRetaliation)) { throw 'MobileCombatChase requires MobileCombatWander=true and MobileCombatRetaliation=true.' }
    if ($MobileCombatDensityChase -and (-not $MobileCombatChase -or -not $MobileCombatDensityWander)) { throw 'MobileCombatDensityChase requires MobileCombatChase=true and MobileCombatDensityWander=true.' }
    if ($MobileCombatWander -and -not $MobileCombatPractice) { throw 'MobileCombatWander requires MobileCombatPractice=true.' }
    if ($MobileCombatHpMedicine -and -not $MobileCombatMedicine) { throw 'MobileCombatHpMedicine requires MobileCombatMedicine=true.' }
    if ($MobileCombatMedicine -and -not $MobileCombatPractice) { throw 'MobileCombatMedicine requires MobileCombatPractice=true.' }
    if ($MobileCombatWenshu -and -not $MobileCombatPractice) { throw 'MobileCombatWenshu requires MobileCombatPractice=true.' }
    if ($MobileCombatWeituo -and -not $MobileCombatPractice) { throw 'MobileCombatWeituo requires MobileCombatPractice=true.' }
    if ($MobileCombatDaxumi -and (-not $MobileCombatPractice -or -not $MobileCombatWeituo)) { throw 'MobileCombatDaxumi requires MobileCombatPractice=true and MobileCombatWeituo=true.' }
    if ($MobileCombatBasicAttack -and -not $MobileCombatPractice) { throw 'MobileCombatBasicAttack requires MobileCombatPractice=true.' }
    if ($MobileCombatJiayeTiming -and (-not $MobileCombatPractice -or -not $MobileCombatSecond)) { throw 'MobileCombatJiayeTiming requires MobileCombatPractice=true and MobileCombatSecond=true.' }
    if ($MobileCombatLuohanStop -and (-not $MobileCombatPractice -or -not $MobileCombatLuohanTiming)) { throw 'MobileCombatLuohanStop requires MobileCombatPractice=true and MobileCombatLuohanTiming=true.' }
    if ($MobileCombatJiayeStop -and (-not $MobileCombatPractice -or -not $MobileCombatJiayeTiming)) { throw 'MobileCombatJiayeStop requires MobileCombatPractice=true and MobileCombatJiayeTiming=true.' }
    if ($MobileCombatFuhuStop -and (-not $MobileCombatPractice -or -not $MobileCombatFuhuTiming)) { throw 'MobileCombatFuhuStop requires MobileCombatPractice=true and MobileCombatFuhuTiming=true.' }
    if ($MobileCombatLuohanTiming -and -not $MobileCombatPractice) { throw 'MobileCombatLuohanTiming requires MobileCombatPractice=true.' }
    if ($MobileCombatFuhuTiming -and (-not $MobileCombatPractice -or -not $MobileCombatFuhu)) { throw 'MobileCombatFuhuTiming requires MobileCombatPractice=true and MobileCombatFuhu=true.' }
    if ($MobileCombatFuhu -and -not $MobileCombatPractice) { throw 'MobileCombatFuhu requires MobileCombatPractice=true.' }
    if ($MobileCombatRemoteLife -and -not $MobileCombatRevive) { throw 'MobileCombatRemoteLife requires MobileCombatRevive=true.' }
    if ($MobileCombatRevive -and -not $MobileCombatRetaliation) { throw 'MobileCombatRevive requires MobileCombatRetaliation=true.' }
    if ($MobileCombatRetaliation -and -not $MobileCombatPractice) { throw 'MobileCombatRetaliation requires MobileCombatPractice=true.' }
    if ($MobileCombatField -and -not $MobileCombatDensity) { throw 'MobileCombatField requires MobileCombatDensity=true.' }
    if ($MobileCombatSecond -and -not $MobileCombatPractice) { throw 'MobileCombatSecond requires MobileCombatPractice=true.' }
    if ($MobileCombatDensity -and -not $MobileCombatPractice) { throw 'MobileCombatDensity requires MobileCombatPractice=true.' }
    if ($MobileCombatPractice -and (-not $MobileManualLevelUp -or -not $MobileStarter261)) { throw 'MobileCombatPractice requires MobileManualLevelUp=true and MobileStarter261=true.' }
    if ($MobileStarter261 -and -not $MobileManualLevelUp) { throw 'MobileStarter261 requires MobileManualLevelUp=true.' }
    if (-not $EquipmentCrossMap -or ($Target -eq 'Server' -and -not $BoundedPortalLifetime)) {
        throw 'Mobile growth requires the equipment cross-map client or the bounded equipment cross-map server.'
    }
    $result = @('--mobile-manual-level-up', 'true')
    if ($Target -eq 'Server') {
        $growth = Require-BusinessPath (Join-Path $Root 'server-business/ModernLua/data/mobile-growth/growth') 'Container'
        $experience = Require-BusinessPath (Join-Path $Root 'server-business/ModernLua/data/mobile-growth/experience') 'Container'
        $result += @('--ordinary-growth-data', $growth, '--ordinary-growth-experience-data', $experience)
    }
    if ($MobileStarter261) {
        $result += @('--mobile-starter-261', 'true')
        if ($Target -eq 'Server') {
            $starter = Require-BusinessPath (Join-Path $Root 'server-business/Online/StarterStory/Resources') 'Container'
            $result += @('--starter-story-data', $starter)
        }
    }
    if ($MobileCombatPractice) { $result += @('--mobile-combat-practice', 'true') }
    if ($MobileCombatDensity) { $result += @('--mobile-combat-density', 'true') }
    if ($MobileCombatSecond) { $result += @('--mobile-combat-second', 'true') }
    if ($MobileCombatField) { $result += @('--mobile-combat-field', 'true') }
    if ($MobileCombatRetaliation) { $result += @('--mobile-combat-retaliation', 'true') }
    if ($MobileCombatRevive) { $result += @('--mobile-combat-revive', 'true') }
    if ($MobileCombatRemoteLife) { $result += @('--mobile-combat-remote-life', 'true') }
    if ($MobileCombatFuhu) { $result += @('--mobile-combat-fuhu', 'true') }
    if ($MobileCombatFuhuTiming) { $result += @('--mobile-combat-fuhu-timing', 'true') }
    if ($MobileCombatLuohanTiming) { $result += @('--mobile-combat-luohan-timing', 'true') }
    if ($MobileCombatLuohanStop) { $result += @('--mobile-combat-luohan-stop', 'true') }
    if ($MobileCombatJiayeStop) { $result += @('--mobile-combat-jiaye-stop', 'true') }
    if ($MobileCombatFuhuStop) { $result += @('--mobile-combat-fuhu-stop', 'true') }
    if ($MobileCombatJiayeTiming) { $result += @('--mobile-combat-jiaye-timing', 'true') }
    if ($MobileCombatBasicAttack) { $result += @('--mobile-combat-basic-attack', 'true') }
    if ($MobileCombatWenshu) { $result += @('--mobile-combat-wenshu', 'true') }
    if ($MobileCombatWeituo) { $result += @('--mobile-combat-weituo', 'true') }
    if ($MobileCombatDaxumi) { $result += @('--mobile-combat-daxumi', 'true') }
    if ($MobileIronSpear) { $result += @('--mobile-iron-spear', 'true') }
    if ($MobileWeaponSupply) { $result += @('--mobile-weapon-supply', 'true') }
    if ($MobileWeaponInstance) { $result += @('--mobile-weapon-instance', 'true') }
    if ($MobileEquipmentCombat) { $result += @('--mobile-equipment-combat', 'true') }
    if ($MobileRemoteCombatPreview) { $result += @('--mobile-remote-combat-preview', 'true') }
    if ($MobileRemoteCombatJiayePreview) { $result += @('--mobile-remote-combat-jiaye-preview', 'true') }
    if ($MobileRemoteCombatFuhuPreview) { $result += @('--mobile-remote-combat-fuhu-preview', 'true') }
    if ($MobileCombatMedicine) { $result += @('--mobile-combat-medicine', 'true') }
    if ($MobileCombatHpMedicine) { $result += @('--mobile-combat-hp-medicine', 'true') }
    if ($MobileCombatWander) { $result += @('--mobile-combat-wander', 'true') }
    if ($MobileCombatDensityWander) { $result += @('--mobile-combat-density-wander', 'true') }
    if ($MobileCombatFieldWander) { $result += @('--mobile-combat-field-wander', 'true') }
    if ($MobileCombatChase) { $result += @('--mobile-combat-chase', 'true') }
    if ($MobileCombatDensityChase) { $result += @('--mobile-combat-density-chase', 'true') }
    if ($MobileMedicineShortcut) { $result += @('--mobile-medicine-shortcut', 'true') }
    if ($MobileHpMedicineShortcut) { $result += @('--mobile-hp-medicine-shortcut', 'true') }
    return $result
}

function Start-RepeatedServer {
    $SaveDirectory = [IO.Path]::GetFullPath((Join-Path $Root $SaveFolder))
    $NativeLibrary = if ($PairedCombatPreset -or $FemaleMap25 -or $BladeActionDemo -or $BladeRootCombat -or $BladeRootField -or $BladeRootEndurance) {
        Get-RepeatedFile 'NativeLibrary' 'Windows business_lua.dll' @((Join-Path $Root 'runtime/native-win64-business-01/business_lua.dll'))
    } else { Resolve-RepeatedFile 'runtime/native-win64-business-01/business_lua.dll' 'Windows native library' }
    $Maps = Get-RepeatedFile 'Maps' 'maps_s.pak' @(
        (Join-Path $Root 'maps_s.pak'),
        (Join-Path $Root 'runtime/maps_s.pak'),
        (Join-Path $Root 'runtime/native-win64-business-01/maps_s.pak')
    )
    $SourceSha256 = '84969d34e014c9861f85dbff4eaa14ee265b8b9fe1d620b6fe4d6cb6a758b40e'
    # This marker identifies a separately created profile. It is not a migration or
    # permission to relabel an ordinary save; the Host independently validates it.
    if (-not [IO.Path]::IsPathRooted($SaveDirectory)) { throw 'Supply an absolute, separate mobile-bootstrap SaveDirectory.' }
    $SaveDirectory = [IO.Path]::GetFullPath($SaveDirectory)
    $Marker = Join-Path $SaveDirectory 'mobile-bootstrap-save.json'
    $CreatingSave = -not (Test-Path -LiteralPath $SaveDirectory)
    if (-not $CreatingSave) {
        $null = Require-BusinessPath $SaveDirectory 'Container'
        $null = Require-BusinessPath $Marker
        [string]$markerJson = Get-Content -LiteralPath $Marker -Raw
        if (-not $markerJson.TrimStart().StartsWith('{')) { throw 'Expected a mobile-bootstrap save marker object.' }
        $saved = $markerJson | ConvertFrom-Json
        foreach ($name in @('schema', 'profile', 'sourceSha256')) {
            $property = $saved.PSObject.Properties[$name]
            if ($null -eq $property -or $property.Value -isnot [string]) { throw 'Unrecognized mobile-bootstrap save marker.' }
        }
        if ($saved.schema -cne 'mobile-bootstrap-separate-save-v1' -or $saved.profile -cne $MarkerProfile -or $saved.sourceSha256 -cne $SourceSha256) {
            throw 'Save profile mismatch. Choose a fresh separate folder; do not edit, migrate or relabel a save.'
        }
    } else {
        Write-Host "FIRST RUN: creating a NEW experimental repeated-movement save: $SaveDirectory" -ForegroundColor Yellow
        Write-Host 'A new test account/character is required. No ordinary, combat or onepath progress is copied.'
    }

    $Projection = Join-Path $Root 'docs/mobile-bootstrap-godot/godot-static-projection.json'
    $Projection = Require-BusinessPath $Projection
    $Maps = Require-BusinessPath $Maps
    $NativeLibrary = Require-BusinessPath $NativeLibrary
    if ([IO.Path]::GetFileName($NativeLibrary) -ne 'business_lua.dll') { throw 'Expected business_lua.dll.' }
    . (Join-Path $Root 'scripts/MobilePythonPreflight.ps1')
    $pythonRuntime = Assert-MobilePython64 $Python
    Write-Host ("Python runtime: {0} | Python {1} | {2}-bit." -f $pythonRuntime.Executable, $pythonRuntime.Major, $pythonRuntime.Bits)
    & $Python (Join-Path $Root 'tools/modern_lua_business/probe_native.py') --library $NativeLibrary
    if ($LASTEXITCODE -ne 0) { throw 'Native DLL validation failed; no server was started. Rebuild business_lua.dll from the current repository with tools/modern_lua_business/build_native_windows.py and your existing source/output arguments. The current growth_lua_ordinary_api_version must be 1.' }
    $ModuleLibrary = $null
    if ($MobileOriginalNpcDialogue) {
        $moduleCandidate = Join-Path (Split-Path $NativeLibrary -Parent) 'fixed_module_lua.dll'
        if (-not (Test-Path -LiteralPath $moduleCandidate -PathType Leaf)) {
            throw 'Original NPC mode requires fixed_module_lua.dll. Rebuild the current sources with tools/modern_lua_business/build_native_windows.py --with-module-loader and your existing source/output arguments; no server was started.'
        }
        $ModuleLibrary = Require-BusinessPath $moduleCandidate
        & $Python (Join-Path $Root 'tools/modern_lua_business/probe_native.py') --library $ModuleLibrary --kind module-loader
        if ($LASTEXITCODE -ne 0) { throw 'Original NPC module-loader ABI mismatch. Rebuild current sources with build_native_windows.py --with-module-loader; no server was started.' }
    }
    $BusinessData = Require-BusinessPath (Join-Path $Root 'server-business/ModernLua/data/npc-learning') 'Container'
    $Navigation = Require-BusinessPath (Join-Path $Root 'client/assets/maps/10025_quanzhou/navigation.json.gz')
    $MapArguments = @()
    if ($MobileMap -eq 8 -or $CrossMap -or $TwoPlayerCrossMap -or $EquipmentCrossMap) {
        $MapNavigation = Require-BusinessPath (Join-Path $Root 'client/assets/maps/10008_quanzhoufuxi/navigation.json.gz')
        $MapArguments = @('--mobile-map', "$MobileMap", '--mobile-navigation', $MapNavigation)
    }
    $Check = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, $Port)
    try { $Check.Start() } finally { $Check.Stop() }
    Push-Location $Root
    $OldPath = $env:PATH
    try {
        & dotnet build server-business/Online/Jianxia2.BusinessHost.csproj -c Debug -m:1 --nologo
        if ($LASTEXITCODE -ne 0) { throw 'BusinessHost build failed.' }
        $HostDirectory = Join-Path $Root 'server-business/Online/bin/Debug/net8.0'
        $HostDll = Require-BusinessPath (Join-Path $HostDirectory 'Jianxia2.BusinessHost.dll')
        $AdjacentNative = Join-Path $HostDirectory 'business_lua.dll'
        if (Test-Path -LiteralPath $AdjacentNative) {
            if ((Get-FileHash -LiteralPath $AdjacentNative -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $NativeLibrary -Algorithm SHA256).Hash) {
                throw 'A different business_lua.dll exists beside BusinessHost. Review it manually; this script will not replace it.'
            }
        } else { Copy-Item -LiteralPath $NativeLibrary -Destination $AdjacentNative -ErrorAction Stop }
        if ($ModuleLibrary) {
            $AdjacentModule = Join-Path $HostDirectory 'fixed_module_lua.dll'
            if (Test-Path -LiteralPath $AdjacentModule) {
                if ((Get-FileHash -LiteralPath $AdjacentModule -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $ModuleLibrary -Algorithm SHA256).Hash) {
                    throw 'A different fixed_module_lua.dll exists beside BusinessHost. Review it manually; it was not replaced.'
                }
            } else { Copy-Item -LiteralPath $ModuleLibrary -Destination $AdjacentModule -ErrorAction Stop }
        }
        if ($CreatingSave -and (Test-Path -LiteralPath $SaveDirectory)) { throw 'SaveDirectory appeared during startup. Choose a new folder; no save was opened.' }
        $env:PATH = (Split-Path $NativeLibrary -Parent) + ';' + $OldPath
        # Only the experimental repeated profile. Do not reuse Run-BusinessServer.ps1,
        # whose ordinary gameplay capabilities intentionally differ from this one.
        $HostArguments = @(
            $HostDll, '--business-data', $BusinessData, '--maps', $Maps,
            '--data-dir', $SaveDirectory, '--adventure-navigation', $Navigation,
            '--mobile-bootstrap-profile', $Profile, '--mobile-bootstrap-projection', $Projection,
            '--port', "$Port"
        )
        $HostArguments += $MapArguments
        $HostArguments += $GrowthArguments
        $HostArguments += @(Get-RepeatedServerOnlyArguments)
        if ($MobileTaskValueNotificationsServer) { $HostArguments += @('--mobile-task-value-notifications', 'true') }
        if ($BoundedPortalLifetime) {
            Write-Host 'EXPERIMENTAL: idle-only same Player/NPC portal transfer; original immediate13 and gameplay map events deferred.' -ForegroundColor Yellow
            $HostArguments += @('--mobile-bounded-portal-lifetime', 'true')
        }
        if ($MobileOriginalNpcDialogue) {
            $HostArguments += @('--mobile-original-npc-dialogue', 'true', '--mobile-original-npc-realm', (Resolve-RepeatedFile $Config['OriginalNpcRealm'] 'Original NPC realm configuration'))
        }
        if ($MobileNpcDialogueTest) {
            $HostArguments += @('--mobile-npc-dialogue-test', 'true')
        }
        if ($PairedCombatPreset) {
            if ($MultiCornerCrossMapPreset) { Write-Host 'NEW multi-corner25/8 movement: both clients choose menu19 and use different accounts. Existing six appearance-only equipment items; no combat or supply capabilities.' }
            elseif ($CombinedCombatPreset) { Write-Host 'NEW CombinedCombat: actual Jiaye23 plus Daxumi, WeaponInstance and BasicAttack. Independent save, no EquipmentCombat or SourceLoop.' }
            elseif ($BasicAttackCombatPreset) { Write-Host 'NEW BasicAttack: current male1011, level1 unarmed, one explicit request. No261 completion or learned35 is required.' }
            elseif ($WeaponSupplyCombatPreset) { Write-Host 'See docs/mobile-weapon-supply-catalog/README.md. Reuse configured resource paths; this preset has its own bounded-catalog save.' }
            elseif ($DaxumiCombatPreset) { Write-Host 'NEW DaxumiCombat: IronSpear17 plus GS41/11075. Server-resolved Weituo opens one four-second Daxumi window; original232 is not restored.' }
            elseif ($IronSpearCombatPreset) { Write-Host 'NEW IronSpearCombat: Field15 plus Weituo and one separately claimed iron spear appearance. No combat-stat grant.' }
            elseif ($WeituoCombatPreset) { Write-Host 'NEW WeituoCombat test: existing Field15 capabilities plus negotiated GS38/11072. Explicit teacher learning is required.' }
            else { Write-Host 'NEW FieldCombat test: Field29 wander, received-hit chase only for28732/28733/28734, and HP/MP shortcut consumers.' }
            if (-not $BasicAttackCombatPreset -and -not $CombinedCombatPreset -and -not $MultiCornerCrossMapPreset) { Write-Host 'The six equipment items remain appearance-only. Combat skills still require actual level2 and explicit teacher learning.' }
        } elseif ($BladeRootEndurance) {
            Write-Host 'NEW isolated BladeRootEndurance: one male1011, one target28732. Server-confirmed NEW base144 x10, max1440; not original balance or Field29 HP changes. Catalog18 adds independent NEW cooldowns; Wuchang retains one Next1910 continuation at11 accepted Core frames, MP6 once; Damo Next172/18 and the fresh passive grant remain; existing first-root formulas remain, actual mana is server-confirmed (Zhanmo MP2, Ranmu MP5, Fengmo MP3, Wuchang MP6, Damo MP14).'
        } elseif ($BladeRootField) {
            Write-Host 'NEW isolated BladeRootField: one male1011, original field29 humanoid identities and a fresh true-blade save. Only current server-known live targets qualify. Manual K/shortcut1 root-only combat; not full AI or a29-concurrent load test.'
        } elseif ($BladeRootCombat) {
            Write-Host 'NEW isolated BladeRootCombat: one male1011 and a fresh true-blade save. K selects Tumo1038, Wubu11027, Zhanmo11036, Ranmu11037, Fengmo11040, Wuchang11041 or Damo11038 or Luohan11069/Jiaye11070/Weituo11072/Wenshu11073/Daxumi11075/Fuhu11046 from confirmed catalog18; shortcut1 submits one combat trial. Catalog18 adds independent NEW cooldowns; Wuchang retains one Next1910 hit after 11 accepted Core frames, MP6 once; Damo keeps one Next172 hit after 18 accepted Core frames; first-hit death skips it. MP14 once. No knockback, vertigo or other child chains; not complete original balance.'
        } elseif ($BladeActionDemo) {
            Write-Host 'NEW isolated BladeActionDemo: one male1011 on its new source-instance blade save. K explicitly selects Tumo1038 or Wubu11027; shortcut1 submits the selected action only; no176 damage, no ordinary six-skill learning.'
        } elseif ($EquipmentCrossMap) {
            Write-Host 'NEW two-account equipment cross-map25/8 profile. Both navigation files are required. Use two DIFFERENT accounts and fresh characters.'
            Write-Host 'Six saved appearance-only items follow their character across the existing portal. I or F4 opens the inventory; transfer closes the old inventory scope.'
            Write-Host 'No combat stats or migration from the fixed-map25 preview save.'
        } elseif ($EquipmentPreview) {
            Write-Host 'NEW fixed-map25 two-account equipment preview. Use two DIFFERENT accounts and create fresh characters in this separate save.'
            Write-Host 'Each new character owns six saved appearance-test items. I or F4 opens the inventory; equipment changes are server-confirmed.'
            Write-Host 'Appearance only: five verified weapons and male Blue Whale armor. No combat stats or old-save item migration.'
        } elseif ($TwoPlayerCrossMap) {
            Write-Host 'NEW two-account cross-map25/8 profile. Both navigation files are required. Use two DIFFERENT accounts.'
            Write-Host 'Fresh task-version1 roles only. Unsupported old saves are not migrated or deleted; use the new separate folder.'
        } elseif ($TwoPlayer) {
            Write-Host 'NEW fixed-map25 two-player profile. Use two DIFFERENT accounts. Same character selects replace its prior session.'
        } elseif ($CrossMap) {
            Write-Host 'NEW cross-map 25/8: paired crossmap client required; fresh separate save, resume saved map; runtime NPC state is not saved.'
        } elseif ($MobileMap -eq 8) {
            Write-Host 'NEW fresh map8 / scene8 / resource10008 / GS105 business bridge. Hero repeated movement, no ordinary NPC.'
            Write-Host 'Separate fresh launch only; no runtime cross-map travel.'
        } else { Write-Host 'EXPERIMENTAL repeated movement: GS100 / mobile25 type1 / Godot asset10025.' }
        if (-not $PairedCombatPreset -and -not ($BladeRootCombat -or $BladeRootField -or $BladeRootEndurance)) {
            if ($MobileMultiCornerPath) { Write-Host 'Multi-corner movement uses one original47; no automatic endpoint correction or combat.' }
            else { Write-Host 'Repeated clear-segment movement only; no automatic server correction or combat.' }
            Write-Host 'Hero CharPrototype is NEW diagnostic metadata and is unused by Godot; no verified Unity row is claimed.'
        }
        if (-not $PairedCombatPreset -and $OrdinaryCreature -and $MobileMap -eq 25 -and -not ($BladeRootCombat -or $BladeRootField -or $BladeRootEndurance)) {
            Write-Host 'Canonical ordinary NPC + repeated Hero movement. NPC state lasts only for this server process.'
            Write-Host 'NPC health sampling uses its current runtime state; this launcher does not inject combat or health changes.'
        }
        Write-Host "Profile: $Profile"
        Write-Host "Separate save: $SaveDirectory"
        if ($MultiCornerCrossMapPreset) {
            Write-Host "Wait for business-ui listening 127.0.0.1:$Port, then open $ClientLauncher and choose19 in both client windows. First client: build/import; second: reuse after the first enters. No observer-only option is needed."
        } elseif ($BladeRootEndurance) {
            Write-Host "Wait for business-ui listening 127.0.0.1:$Port, then open $ClientLauncher and choose25 in both client windows. First: build/import; second: reuse with a different account/character; menu22/23/24 remain separate."
        } elseif ($BladeRootField) {
            Write-Host "Wait for business-ui listening 127.0.0.1:$Port, then open $ClientLauncher and choose24 in both client windows. First: build/import; second: reuse with a different account/character; menu23 remains the separate single-target root test."
        } elseif ($BladeRootCombat) {
            Write-Host "Wait for business-ui listening 127.0.0.1:$Port, then open $ClientLauncher and choose23 in both client windows. First: build/import; second: reuse with a different account/character; menu22 remains the separate no-damage demo."
        } elseif ($BladeActionDemo) {
            Write-Host "Wait for business-ui listening 127.0.0.1:$Port, then run scripts/Start-MobileRepeatedLocal.ps1 -Target Client -BladeActionDemo. One client only; Ctrl+C stops the server."
        } elseif ($MobileMultiCornerPath -and $EquipmentCrossMap) {
            Write-Host "Wait for business-ui listening 127.0.0.1:$Port. Mover: scripts/Start-MobileRepeatedLocal.ps1 -Target Client -EquipmentCrossMap -MobileMultiCornerPath. Old-cap observer: same command with -MobileMultiCornerPath:`$false -SkipClientBuild. Use two DIFFERENT accounts; Ctrl+C stops the server."
        } elseif ($MobileMultiCornerPath) { Write-Host "Wait for business-ui listening 127.0.0.1:$Port; start scripts/Start-MobileRepeatedLocal.ps1 -Target Client -MobileMultiCornerPath. Both processes require the flag. Ctrl+C stops the server." }
        elseif ($FemaleMap25) { Write-Host "Wait for business-ui listening 127.0.0.1:$Port, then run scripts/Start-MobileRepeatedLocal.ps1 -Target Client -$FemaleSwitch. Both endpoints require the same profile." }
        else { Write-Host "Wait for business-ui listening 127.0.0.1:$Port, then double-click $ClientLauncher. Ctrl+C stops the server." }
        & dotnet @HostArguments
        if ($LASTEXITCODE -ne 0) { throw "BusinessHost exited with code $LASTEXITCODE" }
    } finally {
        $env:PATH = $OldPath
        Pop-Location
    }

}
function Start-RepeatedClient {
    if ($LockedClientBuild) { . (Join-Path $Root 'scripts/MobileClientBuildReceipt.ps1') }
    $Godot = Require-BusinessPath $Godot
    $Version = & $Godot --version
    if ($LASTEXITCODE -ne 0 -or ($Version -join '') -notmatch '^4\.6\.3\..*mono') {
        throw 'Use Godot 4.6.3 .NET (mono), Windows x64, matching the client SDK.'
    }
    $null = Require-BusinessPath (Join-Path $Root 'client/Business/Business.tscn')
    if ($RemoteCombatPreset -and $SkipClientBuild) { Assert-MobileRemoteClientReuse $Root }
    if ($RemoteJiayeCombatPreset -and $SkipClientBuild) { Assert-MobileRemoteClientReuse $Root }
    if ($RemoteFuhuCombatPreset -and $SkipClientBuild) { Assert-MobileRemoteClientReuse $Root }
    if ($MultiCornerCrossMapPreset -and $SkipClientBuild) { Assert-MobileRemoteClientReuse $Root }
    $ClientBuildLease = $null
    $ClientBuildGeneration = $null
    $ClientBuildLock = Join-Path $Root 'runtime/mobile-two-player-crossmap-client-build.lock'
    Push-Location $Root
    try {
    if ($LockedClientBuild) {
        try {
            if ($SkipClientBuild) { $ClientBuildLease = [IO.File]::Open($ClientBuildLock, [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::Read) }
            else { $ClientBuildLease = [IO.File]::Open($ClientBuildLock, [IO.FileMode]::OpenOrCreate, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None) }
        } catch { throw 'Client build is running, or an existing client holds this build. Use option 2 only after the first successful build/import; close clients before rebuilding.' }
    }
        if (-not $SkipClientBuild) {
        if ($LockedClientBuild) { $ClientBuildGeneration = Start-MobileClientBuildGeneration $Root $ClientBuildLease }
        $ClientStageWatch = [Diagnostics.Stopwatch]::StartNew()
        Write-Host ("[client 1/4 build] Started {0}. Waiting for the compiler process to exit." -f (Get-Date).ToString('yyyy-MM-dd HH:mm:ss'))
        & dotnet build client/Jianxia2.Client.csproj -c Debug -m:1 --nologo
        $ClientStageWatch.Stop()
        Write-Host ("[client 1/4 build] Process exited: code={0}; elapsed={1:F1}s." -f $LASTEXITCODE,$ClientStageWatch.Elapsed.TotalSeconds)
        if ($LASTEXITCODE -ne 0) { throw 'Client build failed.' }
        $ClientStageWatch = [Diagnostics.Stopwatch]::StartNew()
        Write-Host ("[client 2/4 import] Started {0}. Waiting for Godot to import resources and exit." -f (Get-Date).ToString('yyyy-MM-dd HH:mm:ss'))
        Write-Host '[client 2/4 import] A first_scan_filesystem DONE line is only a sub-step, not process completion. Keep this window open; do not start another build.'
        & $Godot --headless --path (Join-Path $Root 'client') --editor --import --quit
        $ClientStageWatch.Stop()
        Write-Host ("[client 2/4 import] Process exited: code={0}; elapsed={1:F1}s." -f $LASTEXITCODE,$ClientStageWatch.Elapsed.TotalSeconds)
        if ($LASTEXITCODE -ne 0) { throw 'Godot import failed.' }
        if ($LockedClientBuild) {
            $ClientStageWatch = [Diagnostics.Stopwatch]::StartNew()
            Write-Host ("[client 3/4 receipt] Started {0}. Recording the completed build/import and checking its shared read lock." -f (Get-Date).ToString('yyyy-MM-dd HH:mm:ss'))
            Complete-MobileClientBuildGeneration $Root $ClientBuildLease $ClientBuildGeneration
            $ClientBuildLease.Dispose(); $ClientBuildLease = $null
            $ClientBuildLease = [IO.File]::Open($ClientBuildLock, [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::Read)
            Assert-MobileClientBuildReceipt $Root $ClientBuildLease $ClientBuildGeneration.Generation
            $ClientStageWatch.Stop()
            Write-Host ("[client 3/4 receipt] Generation verified; elapsed={0:F1}s." -f $ClientStageWatch.Elapsed.TotalSeconds)
        }
        } else {
            $ClientStageWatch = [Diagnostics.Stopwatch]::StartNew()
            Write-Host ("[client 3/4 reuse] Started {0}. Checking the recorded generation; build/import are skipped only after this succeeds." -f (Get-Date).ToString('yyyy-MM-dd HH:mm:ss'))
            Assert-MobileClientBuildReceipt $Root $ClientBuildLease
            $null = Require-BusinessPath (Join-Path $Root 'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll')
            $ClientStageWatch.Stop()
            Write-Host ("[client 3/4 reuse] Generation verified; elapsed={0:F1}s." -f $ClientStageWatch.Elapsed.TotalSeconds)
            Write-Host 'Verified the recorded successful build/import generation. Reusing it under the shared client lock; choose option1 after source updates.'
        }
        $ClientArguments = @('--path', (Join-Path $Root 'client'), 'res://Business/Business.tscn', '--', '--business-port', "$Port")
        $ClientArguments += @('--business-world-profile', 'mobile-decompressed-bootstrap-v1', '--mobile-repeated-v1')
        if ($FemaleMap25) { $ClientArguments += '--mobile-female-map25-v1' }
        if ($FemaleEquipmentMap25) { $ClientArguments += '--mobile-female-equipment-map25-v1' }
        if ($FemaleEquipmentTwoPlayerMap25) { $ClientArguments += '--mobile-two-female-equipment-map25-v1' }
        if ($OrdinaryCreature) { $ClientArguments += '--mobile-ordinary-creature-v1' }
        if ($CrossMap) { $ClientArguments += '--mobile-crossmap-v1' }
        if ($TwoPlayer) { $ClientArguments += '--mobile-two-player-v1' }
        if ($TwoPlayerCrossMap) { $ClientArguments += '--mobile-two-player-crossmap-v1' }
        if ($EquipmentPreview) { $ClientArguments += '--mobile-equipment-preview-v1' }
        if ($EquipmentCrossMap) { $ClientArguments += '--mobile-equipment-crossmap-v1' }
        if ($MobileNpcDialogue) { $ClientArguments += '--mobile-npc-dialogue-v1' }
        if ($MobileTaskValueNotifications) { $ClientArguments += '--mobile-task-value-notifications-v1' }
        $ClientArguments += $GrowthArguments
        $ClientStageWatch = [Diagnostics.Stopwatch]::StartNew()
        Write-Host ("[client 4/4 game] Launching {0}. Look for the game window; this console waits until the game exits." -f (Get-Date).ToString('yyyy-MM-dd HH:mm:ss'))
        & $Godot @ClientArguments
        $ClientStageWatch.Stop()
        Write-Host ("[client 4/4 game] Process exited: code={0}; elapsed={1:F1}s." -f $LASTEXITCODE,$ClientStageWatch.Elapsed.TotalSeconds)
        if ($LASTEXITCODE -ne 0) { throw "Business client exited with code $LASTEXITCODE" }
    } finally { if ($null -ne $ClientBuildLease) { $ClientBuildLease.Dispose() }; Pop-Location }


}

try {
    Require-WindowsBusiness
    # Reuse only resource/tool paths. In particular, never use or rewrite SaveDirectory.
    if ($BladeRootEndurance) {
        $Config = Import-MobileFieldCombatPaths $ConfigPath $ResourceConfigPath
        Write-Host '目录18：十三项试验技能。I按所选技能装备本档戒刀、飞鱼手或锡杖；K选择，靠近真实活目标后按1。实际MP/Gas与独立冷却以服务器为准。K可显式补满测试气（NEW），只补Gas10，不补生命/内力或清冷却。原完整子链和特效仍有缺项，详见docs/mobile-skill-coverage/README.md。旧目录档不迁移、不覆盖；22仍为两项无伤害演示。' -ForegroundColor Yellow
        Write-Host 'NEW 单个耐打目标×10：仅无赖28732，服务器确认NEW基准144×10，最大生命1440；不改变Field29全场血量。' -ForegroundColor Yellow
        Write-Host "Separate fresh save: $SaveFolder. Both endpoints choose25 or use -BladeRootEndurance; old saves remain unchanged. Up to two clients: first build/import successfully, then select reuse for the second; use different accounts/characters."
        Write-Host 'I equips this profile blade, glove or staff as required by the selected skill; use map guidance and the original25-to8 portal. K selects Tumo/Wubu/Zhanmo/Ranmu/Fengmo/Wuchang/Damo or Luohan11069/Jiaye11070/Weituo11072/Wenshu11073/Daxumi11075/Fuhu11046 from confirmed catalog18, click the actual current target, then shortcut1 once. Selection never auto-attacks.'
        Write-Host 'Existing first-root formulas remain; catalog18 adds independent NEW cooldowns; Wuchang retains one Next1910 hit after 11 accepted Core frames, MP6 once; Damo keeps one Next172 hit after 18 accepted Core frames, skipped on first-hit death. MP14 once; no knockback, child168/missile58, vertigo, child173/174 or missile59. Selected definition requires its server-confirmed instance: blade1001 for the original seven, glove1005 for Luohan35 or Jiaye36/Gas1 and Weituo38/Wenshu39/Daxumi41/Gas2, Fuhu46 requires staff1010 and MP8 without Gas debit; not original skill learning. Mana, current HP and target-health policy are server data. Misses remain possible; no other child chains, automatic refill or arbitrary HP settings. Menu22 keeps two demo actions;23/24 retain their own target-health policies.'
    } elseif ($BladeRootField) {
        $Config = Import-MobileFieldCombatPaths $ConfigPath $ResourceConfigPath
        Write-Host '目录18：十三项试验技能。I按所选技能装备本档戒刀、飞鱼手或锡杖；K选择，靠近真实活目标后按1。实际MP/Gas与独立冷却以服务器为准。K可显式补满测试气（NEW），只补Gas10，不补生命/内力或清冷却。原完整子链和特效仍有缺项，详见docs/mobile-skill-coverage/README.md。旧目录档不迁移、不覆盖；22仍为两项无伤害演示。' -ForegroundColor Yellow
        Write-Host 'NEW 野外29人形怪单主根试验：只接受本图服务器已确认的当前活目标，不表示完整AI或29并发压测。' -ForegroundColor Yellow
        Write-Host "Separate fresh save: $SaveFolder. Both endpoints choose24 or use -BladeRootField; old saves remain unchanged. Up to two clients: first build/import successfully, then select reuse for the second; use different accounts/characters."
        Write-Host 'I equips this profile blade, glove or staff as required by the selected skill; use map guidance for the original25-to8 portal. K selects Tumo/Wubu/Zhanmo/Ranmu/Fengmo/Wuchang/Damo or Luohan11069/Jiaye11070/Weituo11072/Wenshu11073/Daxumi11075/Fuhu11046 from confirmed catalog18; click an actual current target, then shortcut1 once. Changing selection never auto-attacks.'
        Write-Host 'Existing first-root formulas and target HP remain; catalog18 adds independent NEW cooldowns; Wuchang retains one Next1910 hit after 11 accepted Core frames, MP6 once; Damo keeps one Next172 hit after 18 accepted Core frames, skipped on first-hit death. Server MP14 once; no knockback, child168/missile58, vertigo, child173/174 or missile59; selected definition requires real blade1001, glove1005 or staff1010; Luohan35/Jiaye36 spend Gas1 and Weituo38/Wenshu39/Daxumi41 spend Gas2 from NEW initial10 with explicit K Gas-only refill; Fuhu46 requires staff1010 and MP8 without Gas debit. Actual MP/target HP are server data; misses remain possible. No other child chains, automatic refill or endpoint correction. Menu22 and23 remain separate.'
    } elseif ($BladeRootCombat) {
        $Config = Import-MobileFieldCombatPaths $ConfigPath $ResourceConfigPath
        Write-Host '目录18：十三项试验技能。I按所选技能装备本档戒刀、飞鱼手或锡杖；K选择，靠近真实活目标后按1。实际MP/Gas与独立冷却以服务器为准。K可显式补满测试气（NEW），只补Gas10，不补生命/内力或清冷却。原完整子链和特效仍有缺项，详见docs/mobile-skill-coverage/README.md。旧目录档不迁移、不覆盖；22仍为两项无伤害演示。' -ForegroundColor Yellow
        Write-Host 'NEW BladeRootCombat: single-root experimental combat, not complete original mechanics or balance. Menu22 remains no-damage action demo.' -ForegroundColor Yellow
        Write-Host "Separate fresh save: $SaveFolder. Both endpoints choose23 or use -BladeRootCombat; old JSON/save data is not migrated."
        Write-Host 'Press I and equip this profile''s confirmed blade, glove or staff as required by the skill. K explicitly selects Tumo1038, Wubu11027, Zhanmo11036, Ranmu11037, Fengmo11040, Wuchang11041 or Damo11038 or Luohan11069/Jiaye11070/Weituo11072/Wenshu11073/Daxumi11075/Fuhu11046 from confirmed catalog18; select the actual live thug28732 in map8, then use shortcut1 once. Actual MP and target HP come from server state.'
        Write-Host 'NEW test attributes and rules apply; misses are possible. Only Wuchang1910/Damo172 follow-ups are enabled; no other child skills, auto-targeting, auto-refill, auto-attacks or endpoint correction. Existing bounded25/8 portals remain.'
    } elseif ($BladeActionDemo) {
        $Config = Import-MobileFieldCombatPaths $ConfigPath $ResourceConfigPath
        Write-Host 'NEW BladeActionDemo: one male1011, original GS2359 / mobile1038 or GS2360 / mobile11027 action and sound only; no damage or normal learned skill book.' -ForegroundColor Yellow
        Write-Host "Separate fresh save: $SaveFolder. Both endpoints use -BladeActionDemo. Shared JSON flags and old SaveDirectory are not read or changed."
        Write-Host 'The fresh source-instance blade starts in bag0. Press I and explicitly equip it; old six appearance items are not added to this profile.'
        Write-Host 'The server alone confirms the source-instance blade and MP cost. K selects one of the two server-confirmed actions; select the real live map8 thug28732, then click original shortcut1 or press1 once. No automatic targeting, refill or attack loop.'
        Write-Host 'Existing25/8 portals and original47 multi-corner movement remain; final predicted/server stop positions may differ. No54 proof or endpoint correction is enabled.'
    } elseif ($FemaleMap25) {
        $Config = Import-MobileFieldCombatPaths $ConfigPath $ResourceConfigPath
        if ($FemaleEquipmentTwoPlayerMap25) { Write-Host 'NEW FemaleEquipmentTwoPlayerMap25: two real female10212 characters; one known remote Body2 and original equipped appearance per client.' -ForegroundColor Yellow }
        elseif ($FemaleEquipmentMap25) { Write-Host 'NEW FemaleEquipmentMap25: female10212, original Body2 and three weapon appearances; talk to the real Yesou NPC for one-time test grants.' -ForegroundColor Yellow }
        else { Write-Host 'NEW FemaleMap25: original female10212/Body2 appearance and basic movement only.' -ForegroundColor Yellow }
        Write-Host "Separate fresh-only save: $SaveFolder. Create a new female character; no migration of old saves."
        if ($FemaleEquipmentTwoPlayerMap25) { Write-Host 'Use two DIFFERENT accounts/characters. First client builds/imports; second may use -SkipClientBuild after it finishes. Each private 64-slot bag and one-time claim ledger stays independent; only Player82/417 appearance and motion are shared. No combat or cross-map.' }
        elseif ($FemaleEquipmentMap25) { Write-Host 'One client/map25, separate empty 64-slot inventory. Click Yesou, claim one item per conversation, then press I to equip. No combat, growth or cross-map.' }
        else { Write-Host 'One client, map25, empty inventory. No NPCs, tasks, growth, combat, cross-map or equipment claims.' }
        Write-Host "Both endpoints use -$FemaleSwitch. Only Maps, NativeLibrary and Godot paths are reused; shared feature switches are ignored."
    } elseif ($PairedCombatPreset) {
        $Config = Import-MobileFieldCombatPaths $ConfigPath $ResourceConfigPath
        Write-Host "NEW TEST PRESET: $($FieldPreset.Name)" -ForegroundColor Yellow
        Write-Host "Fixed separate save: $SaveFolder. No old save is selected, copied, relabelled or migrated."
        if ($MultiCornerCrossMapPreset) { Write-Host 'Two-player original47 multi-corner movement on25/8, both clients opted in. Independent save; existing appearance equipment only, no combat teaching, medicine or weapon supply.' }
        elseif ($PracticeStopCombatPreset) { Write-Host 'Owner GS35/36/46 cast-stop197 verification; single-client twelve-capability focused test.' }
        elseif ($LuohanStopCombatPreset) { Write-Host 'Owner GS35 cast-stop197 verification with three map8 practice targets; single-client focused test.' }
        elseif ($RemoteFuhuCombatPreset) { Write-Host 'Recommended for current three-skill two-player sync: GS35/36/46 only; still one known remote player per client.' }
        elseif ($RemoteJiayeCombatPreset) { Write-Host 'Two-player GS35/36 remote preview; extension of menu14, still one known remote player per client.' }
        elseif ($RemoteCombatPreset) { Write-Host 'Two-player GS35 remote preview with three map8 targets; one known remote player per client.' }
        elseif ($CombinedCombatPreset) { Write-Host 'Existing Field29, received-hit chase, paired medicines, learned skill stages and server-confirmed equipment instances share one independent save.' }
        elseif ($BasicAttackCombatPreset) { Write-Host 'Finite unarmed BasicAttack with three map8 practice targets; no field wander, chase, medicine shortcuts, weapon combat or source-loop option.' }
        elseif ($FuhuTimingCombatPreset -or $LuohanTimingCombatPreset -or $JiayeTimingCombatPreset -or $SourceLoopCombatPreset) { Write-Host 'Existing field movement/chase and paired HP/MP shortcuts are included.' }
        else {Write-Host 'Field29 wander + exact three-target received-hit chase + HP/MP shortcuts; original active enemy search is NOT enabled.' }
        Write-Host 'Shared JSON feature switches and SaveDirectory are ignored by this explicit preset; all configuration files remain unchanged.'
        Write-Host 'Optional path overrides only: runtime/mobile-field-combat.local.json (Maps, NativeLibrary, Godot).'
        if ($MultiCornerCrossMapPreset) {
            Write-Host 'Select19 MultiCornerCrossMap on the server and each client. First client builds/imports; the second reuses the completed build. Use two different accounts and characters.'
            Write-Host 'Ground clicks use the existing planner and original47 point list. Travel through the existing25/8 portal after actual movement/FIFO is idle; no new teleport button.'
            Write-Host 'No level-up or skill learning is required. Final predicted and actual stop positions can differ; this preset does not enable54 or automatic correction.'
        } elseif ($PracticeStopCombatPreset) {
            Write-Host 'Select18 PracticeStop in the server and one client menu. This independently verifies the casting Hero GS35/36/46 stop197 roots; no remote preview capability is enabled.'
            Write-Host 'Explicit preparation follows261, level2 and actual35/36/46 learning. Enter map8 practice targets; Fuhu still requires current MP>=8. No second client is needed.'
            Write-Host 'Exact twelve capabilities: ManualLevelUp, Starter261, Practice, Density, Second, Fuhu, FuhuTiming, LuohanTiming, LuohanStop, JiayeStop, FuhuStop, JiayeTiming.'
            Write-Host 'Existing damage adapters remain35=400/900ms,36=300/600ms,46=633ms. Matching197 ends its own held root; actual176 owns damage and fresh2435 owns readiness.'
            Write-Host 'Independent new save; no medicine, weapon supply, revive, basic attack, source-loop or sourcebuffer option. This entry adds only finite PowerShell checks, not a new TCP or GUI claim.'
        } elseif ($LuohanStopCombatPreset) {
            Write-Host 'Select17 LuohanStop in the stable server and one client menu. This is only the casting Hero GS35 stop197 test on its independent new save.'
            Write-Host 'Complete261, use earned EXP for level2 and explicitly learn GS35; then enter map8 and cast at an existing practice target. No second client is required.'
            Write-Host 'Fixed six capabilities: ManualLevelUp, Starter261, Practice, Density, LuohanTiming and LuohanStop. No remote preview, other skill, medicine, weapon supply, source-loop or basic attack capability is enabled.'
            Write-Host 'Existing original0/166/300ms presentation and NEW400/900ms real damage timing remain unchanged. Matching owner197 ends only its accepted35 root; actual176 owns damage and following2435 owns state/readiness.'
            Write-Host 'This entry adds PowerShell parameter checks only; Windows double-click and rendered game visuals are not verified here.'
        } elseif ($RemoteFuhuCombatPreset) {
            Write-Host 'Menu16 RemoteFuhu is the current three-skill two-player test: GS35/36/46 only, no other skill synchronization. Old menus14/15 and the JiayeTiming initial default remain.'
            Write-Host 'Select16 in one server and two clients with two different accounts/roles on its independent save; current two-player/single-known-remote capacity remains.'
            Write-Host 'Caster must actually learn GS35, GS36 and GS46 at level2; explicit one-key preparation follows261, level2 and these available skills. Observer may stay level1 without learning; GS46 still requires current MP>=8.'
            Write-Host 'First client builds/imports successfully before second chooses reuse; missing DLL/import/lock products stop with a clear first-client message. Close both before rebuilding changed sources.'
            Write-Host 'Exact twelve capabilities are menu15 nine plus Fuhu, FuhuTiming and RemoteCombatFuhuPreview. No medicine, spear/bow supply, revive, source-loop, basic attack or other advanced skills are enabled.'
            Write-Host 'Actual176 owns damage. GS46 uses the existing NEW633ms commit adapter; this entry adds no new TCP or GUI claim.'
        } elseif ($RemoteJiayeCombatPreset) {
            Write-Host 'Menu15 RemoteJiaye is the GS36 extension of menu14 GS35. Select15 in one server and two clients, using two different accounts/roles on this independent save; current two-player/single-known-remote capacity remains.'
            Write-Host 'Caster must actually learn GS35 then GS36 at level2; explicit one-key preparation in this profile plans only261, level2,35 and36. Observer need not learn either skill and may stay level1.'
            Write-Host 'First client builds/imports; second selects reuse only after success. Missing DLL/import/lock products stop. Source changes require closing both clients then rebuilding.'
            Write-Host 'Exact nine capabilities are menu14 six plus Second, JiayeTiming and RemoteCombatJiayePreview. No medicine, spear/bow supply, revive, other advanced skill or source-loop option is enabled.'
            Write-Host 'Only known same-map creations receive public193194195/176/197. Existing300/600ms damage remains server-owned; this launcher preparation does not claim GUI or a new symmetric TCP run.'
        } elseif ($RemoteCombatPreset) {
            Write-Host 'Select RemoteCombat in all three stable menus: one server and two clients with two different accounts and roles. One known remote player per client is the existing limit.'
            Write-Host 'First client: build/import and enter the game. Second client: choose reuse only after that succeeds; missing build/import products stop with a clear message. Close both clients before rebuilding after source changes.'
            Write-Host 'Caster: male1011, complete261, use earned EXP for level2, explicitly learn GS35. Observer may remain level1 without learning35. Both enter the same map8 instance and must know the current caster and target.'
            Write-Host 'Fixed six capabilities: ManualLevelUp, Starter261, Practice, Density, LuohanTiming and RemoteCombatPreview. Only GS35 remote193194195/176/197 is admitted; no other advanced skill, weapon instance, revive or source-loop option.'
            Write-Host 'This isolated launcher uses symmetric capabilities. Earlier actual73 TCP checked an asymmetric learned caster and unlearned observer; launcher checks do not claim a second GUI or symmetric TCP acceptance.'
        } elseif ($CombinedCombatPreset) {
            Write-Host 'Both stable menus select CombinedCombat. Fixed26 capabilities: actual JiayeTiming plus Daxumi, WeaponInstance and BasicAttack. No EquipmentCombat, SourceLoop, Wenshu or revive.'
            Write-Host 'Level1 male1011 may use BasicAttack immediately while the actual weapon slot is empty: select a live target, then click it again once. A held weapon blocks this unarmed request; unequip and wait for server confirmation.'
            Write-Host 'For learned skills, complete261, earn level2, learn35 then separately36,46,38; learn41 only after38. A server-resolved38 opens the NEW four-second, one-use41 window; BasicAttack does not extend it.'
            Write-Host 'Spear/bow supply and original instance seed/time persist here. Weapon instances do not grant EquipmentCombat damage. BasicAttack and learned skills share one pending request.'
            Write-Host 'All HP/MP/Gas, medicine counts, cooldowns and damage remain server-owned. No automatic learning, refill, resurrection, approach or attack loop.'
        } elseif ($BasicAttackCombatPreset) {
            Write-Host 'Both stable menus select BasicAttack. Create a male1011 role on this separate new save; level1 is sufficient. Do not complete261 or learn35 for this test.'
            Write-Host 'Walk through Quanzhou-to-West portal on map25 (30.77,79.62); then approach a map8 thug near (34.10,52.30), stop, click once to select and click the same current target again for one request.'
            Write-Host 'Keep the actual weapon slot empty. Original GS root1 damage is server-owned;193 starts the original mobile11001 action,194 sound and195 never repeats it. No automatic attack loop or approach.'
            Write-Host 'ManualLevelUp/Starter261/Practice are transport parent capabilities, not completed quests or learned skills. Density only admits the three existing practice targets.'
        } elseif ($EquipmentCombatPreset) {
            Write-Host 'NEW explicit five bases10 and zero corrections. Only GS35/177/178 source magic Attack is enabled.'
            Write-Host 'Spear/bow source physical Attack changes; these physical weapons do not raise GS35 magic damage. Expect lower damage than the old fixed100 profile.'
            Write-Host 'Fresh separate save only; no original birth-default claim, no old item migration, no BasicAttack or other skill profile.'
        } elseif ($SourceLoopCombatPreset) {
            Write-Host 'Select SourceLoop in both stable menus; this is a separate new JiayeTiming save.'
            Write-Host 'The exact JiayeTiming capabilities are unchanged. Only the server enables --mobile-source-loop true; no extra client capability is added.'
            Write-Host 'The bounded source gate starts at original rate18 with NEW .NET wall/process CPU observations. Skill damage adapters remain unchanged; this is not full native GS timing parity.'
            Write-Host 'Includes Luohan/Jiaye/Fuhu stages and Weituo plus spear/bow supply. No WeaponInstance, Daxumi, Wenshu or BasicAttack is enabled.'
        } elseif ($WeaponInstanceCombatPreset) {
            Write-Host 'Use both stable menus and explicitly select WeaponInstance on its separate new save.'
            Write-Host 'NEW: server-generated seed/time and original source-derived weapon pairs persist atomically with each new spear/bow claim. Old appearance-only supply saves are refused, never backfilled.'
            Write-Host 'Luohan/Fuhu/Weituo features match the LuohanTiming preset. Equipment damage is unchanged until the original complete actor Attack producer is restored.'
        } elseif ($JiayeTimingCombatPreset) {
            Write-Host 'Use the stable Server and Client menus; both select JiayeTiming on this new save.'
            Write-Host 'Includes original Luohan, Jiaye and Fuhu stages, Weituo, iron spear and bamboo bow. Daxumi and Wenshu are not enabled.'
            Write-Host 'Complete task261, use earned EXP to reach level2, explicitly learn GS35 then GS36. Learn GS46 or GS38 separately for Fuhu or Weituo.'
            Write-Host 'Jiaye193 starts its original action without a bar;194 is silent;166ms195 does not restart it. Actual176 owns damage and jyt hit sound; NEW300/600ms damage stays unchanged.'
            Write-Host 'Luohan NEW400/900ms and Fuhu NEW633ms damage adapters remain. This restores mobile stages, not the complete original GS scheduler.'
        } elseif ($LuohanTimingCombatPreset) {
            Write-Host 'Use the stable Server and Client menus; both select LuohanTiming on this new save.'
            Write-Host 'Includes original Luohan and Fuhu stages, Weituo, iron spear and bamboo bow. Daxumi, Wenshu and Jiaye are not enabled.'
            Write-Host 'Complete task261, use earned EXP to reach level2, explicitly learn GS35. Learn GS46 or GS38 separately to test Fuhu or Weituo.'
            Write-Host 'Luohan193 starts action with no bar;194 is silent;166ms195 does not restart action. Existing NEW400/900ms real damage deadlines stay unchanged.'
            Write-Host 'Fuhu193 still shows633ms bar. These stage adapters do not restore the complete original GS scheduler; actual176 owns damage and hit sound.'
        } elseif ($FuhuTimingCombatPreset) {
            Write-Host 'Use the stable Start-MobileTest-Server.bat and Start-MobileTest-Client.bat menus; both select FuhuTiming on this new save.'
            Write-Host 'Includes Weituo, iron spear, bamboo bow and Fuhu timing. Daxumi and Wenshu are not enabled.'
            Write-Host 'Complete task261, use earned EXP to reach level2, explicitly learn GS35 then GS46 from the wild elder, and travel to map8. GS38 is separately learnable.'
            Write-Host 'Original193 starts Fuhu action and633ms castbar;194 has empty soundGo;195 does not restart the action. Actual176 still owns damage and hit sound.'
            Write-Host 'Settlement retains the existing NEW633ms adapter; this is not the full original GS scheduler. No automatic learning, refill or revive.'
        } elseif ($WeaponSupplyCombatPreset) {
            Write-Host 'Use Start-MobileWeaponSupplyCombat-Server.bat with Start-MobileWeaponSupplyCombat-Client.bat on this separate new save.'
            Write-Host 'NEW bounded catalog: original bamboo bow1008 and published iron spear1006 share one supplier. Talk to the wild elder on map25, claim one per contact, then equip from the original bag.'
            Write-Host 'The bow uses its original left-hand socket and male stand/walk/run. Supply adds no attack stats, bow projectiles or ranged mechanics.'
            Write-Host 'NEW domain: character IDs must fit24 bits. Out-of-domain saves are refused without rewriting or renumbering. Existing preset saves are not migrated.'
        } elseif ($DaxumiCombatPreset) {
            Write-Host 'Use Start-MobileDaxumiCombat-Server.bat with Start-MobileDaxumiCombat-Client.bat on the separate Daxumi save.'
            Write-Host 'Finish task261, use earned EXP for level2, explicitly learn GS35 then GS38 then GS41 from the wild elder, and travel to map8.'
            Write-Host 'NEW rule: normally resolved Weituo opens a server-controlled four-second, one-use Daxumi window. Choose a living target; actual Gas and cooldown still apply.'
            Write-Host 'Original limit232 is not restored. No automatic learning, level-up, refill or revive. Iron spear remains a separate appearance-only claim.'
        } elseif ($IronSpearCombatPreset) {
            Write-Host 'Use Start-MobileIronSpearCombat-Server.bat with Start-MobileIronSpearCombat-Client.bat, on this new save only.'
            Write-Host 'Talk to the wild elder on map25 and choose the NEW iron spear claim; then equip it in the original bag. Claiming adds no attack stats.'
            Write-Host 'For Weituo, finish task261, earn level2, explicitly learn GS35 then GS38. No automatic progression or refill.'
        } elseif ($WeituoCombatPreset) {
            Write-Host 'Use the paired Start-MobileWeituoCombat-Server.bat and Start-MobileWeituoCombat-Client.bat.'
            Write-Host 'Fresh character: complete task261, use earned EXP for level2, explicitly learn GS35 then Weituo GS38, and travel to map8. The Weituo skill button appears only after confirmed learning.'
            Write-Host 'No automatic learning, level-up, refill, revive, IronSpear, Wenshu or unrelated experimental capabilities are enabled.'
        } else {
            Write-Host 'Use the paired Start-MobileFieldCombat-Server.bat and Start-MobileFieldCombat-Client.bat.'
            Write-Host 'Fresh character: accept/finish task261 with the wild elder, use earned EXP to reach level2, then explicitly learn GS35 and travel to map8.'
            Write-Host 'No extra lessons, automatic level-up, refill, revive, original NPC module, or unrelated experimental capabilities are enabled.'
        }
    } elseif (Test-Path -LiteralPath $ConfigPath) {
        $json = Get-Content -LiteralPath $ConfigPath -Raw
        if (-not $json.TrimStart().StartsWith('{')) { throw "Expected a JSON object in $ConfigPath" }
        $saved = $json | ConvertFrom-Json
        foreach ($key in @('Maps','Godot','OriginalNpcRealm')) {
            $property = $saved.PSObject.Properties[$key]
            if ($null -ne $property) {
                if ($property.Value -isnot [string] -or [string]::IsNullOrWhiteSpace($property.Value)) { throw "Invalid $key path in $ConfigPath" }
                $Config[$key] = $property.Value
            }
        }
    }
    # Optional JSON booleans are strict: the string "false" must never enable a feature.
    # The explicit preset consumes resource paths only, never shared feature flags.
    if (-not $PairedCombatPreset -and -not $FemaleMap25 -and -not $BladeActionDemo -and -not $BladeRootCombat -and -not $BladeRootField -and -not $BladeRootEndurance -and (Test-Path -LiteralPath $ConfigPath)) {
        foreach ($key in @('MobileMultiCornerPath','MobileNpcDialogueTest','MobileNpcDialogue','MobileTaskValueNotifications','MobileTaskValueNotificationsServer','MobileOriginalNpcDialogue','MobileManualLevelUp','MobileStarter261','MobileCombatPractice','MobileCombatDensity','MobileCombatSecond','MobileCombatField','MobileCombatRetaliation','MobileCombatRevive','MobileCombatRemoteLife','MobileCombatFuhu','MobileCombatFuhuTiming','MobileCombatLuohanTiming','MobileCombatLuohanStop','MobileCombatJiayeStop','MobileCombatFuhuStop','MobileCombatJiayeTiming','MobileCombatBasicAttack','MobileCombatWenshu','MobileCombatWeituo','MobileCombatDaxumi','MobileCombatMedicine','MobileCombatHpMedicine','MobileCombatWander','MobileCombatChase','MobileCombatDensityChase','MobileMedicineShortcut','MobileHpMedicineShortcut','MobileCombatDensityWander','MobileCombatFieldWander','MobileEquipmentCombat','MobileRemoteCombatPreview','MobileRemoteCombatJiayePreview','MobileRemoteCombatFuhuPreview')) {
            $property = $saved.PSObject.Properties[$key]
            if ($null -ne $property) {
                if ($property.Value -isnot [bool]) { throw "$key must be a JSON boolean (true or false) in $ConfigPath" }
                if (-not $PSBoundParameters.ContainsKey($key)) { Set-Variable -Name $key -Value $property.Value }
            }
        }
    }
    $PathArguments = @(Get-RepeatedPathArguments)
    $GrowthArguments = @(Get-RepeatedGrowthArguments) + $PathArguments
    if ($BladeActionDemo) { $GrowthArguments += @('--mobile-blade-action-demo', 'true') }
    if ($BladeRootCombat) { $GrowthArguments += @('--mobile-blade-root-combat', 'true') }
    if ($BladeRootField) { $GrowthArguments += @('--mobile-blade-root-field', 'true') }
    if ($BladeRootEndurance) { $GrowthArguments += @('--mobile-blade-root-endurance', 'true') }
    if ($MobileMultiCornerPath) {
        if ($EquipmentCrossMap) {
            if (-not $MultiCornerCrossMapPreset -and -not $BladeActionDemo -and -not $BladeRootCombat -and -not $BladeRootField -and -not $BladeRootEndurance) { $SaveFolder = 'runtime/saves-mobile-multicorner-equipment-crossmap-v1' }
            if ($BladeRootEndurance) { Write-Host 'NEW BladeRootEndurance: single target health policy is confirmed by the server; no client HP multiplication, automatic targeting or attack.' -ForegroundColor Yellow }
            elseif ($BladeRootField) { Write-Host 'NEW BladeRootField uses one live player and existing bounded25/8 movement. Current known-target directory is at most29; no automatic target or attack selection.' -ForegroundColor Yellow }
            elseif ($BladeRootCombat) { Write-Host 'NEW BladeRootCombat uses one live player and existing bounded25/8 movement; no move-proof or endpoint correction.' -ForegroundColor Yellow }
            elseif ($BladeActionDemo) { Write-Host 'NEW BladeActionDemo uses one live player and bounded portal25/8 transfer; the multi-corner capability is movement-only.' -ForegroundColor Yellow }
            elseif ($MultiCornerCrossMapPreset) { Write-Host 'NEW menu19: both clients use MultiCornerPath; the server fixes bounded portal transfer. At most two accounts, fresh independent save. Final prediction/server position may differ.' -ForegroundColor Yellow }
            else { Write-Host 'NEW bounded equipment portal25/8 multi-corner movement, at most two players. Each client independently opts in; an old-cap observer keeps its original single-target movement. The server requires BoundedPortalLifetime. Final prediction/server position may differ.' -ForegroundColor Yellow }
        } else {
            $SaveFolder = 'runtime/saves-mobile-multicorner-path-v1'
            Write-Host 'NEW isolated map25 multi-corner movement: original47 point list;256points/256m bounds. Final prediction/server position may differ. Both endpoints must explicitly enable this capability.' -ForegroundColor Yellow
        }
    }
    if ($MobileWeaponSupply) { Write-Host 'Weapon supply follows the current published catalog. Both endpoints must use the same catalog version; existing per-item claim and save rules apply.' -ForegroundColor Yellow }
    if ($MobileMedicineShortcut) { Write-Host 'NEW finite medicine shortcut capability enabled.' -ForegroundColor Yellow }
    if ($MobileCombatDensityChase) { Write-Host 'NEW exact three-target received-hit chase enabled: actor/NPC exclusive ownership, actual same-map navigation, 3m live stop, 20s expiry.' -ForegroundColor Yellow }
    elseif ($MobileCombatChase) { Write-Host 'NEW single-target received-hit chase enabled: first positive hit, actual same-map owner, 3m live stop, 20s expiry.' -ForegroundColor Yellow }
    if ($MobileCombatFieldWander) { Write-Host 'NEW 29-target source-owned field wander enabled; private occupancy is nonblocking and mutual avoidance is not restored.' -ForegroundColor Yellow }
    elseif ($MobileCombatDensityWander) { Write-Host 'NEW three-target ordinary NPC wander enabled; other Field targets stay static.' -ForegroundColor Yellow }
    elseif ($MobileCombatWander) { Write-Host 'NEW single-target ordinary NPC wander enabled.' -ForegroundColor Yellow }
    if ($MobileCombatHpMedicine) { Write-Host 'NEW finite HP medicine slot7 and real server HP recovery enabled.' -ForegroundColor Yellow }
    if ($MobileCombatMedicine) { Write-Host 'NEW finite practice medicine inventory and MP recovery enabled.' -ForegroundColor Yellow }
    if ($MobileCombatWenshu) { Write-Host 'NEW negotiated GS39 stationary missile practice enabled; requires actual practice learning.' -ForegroundColor Yellow }
    if ($MobileCombatFuhu) { Write-Host 'NEW negotiated GS46 practice skill enabled; requires actual practice learning.' -ForegroundColor Yellow }
    if ($MobileCombatRemoteLife) { Write-Host 'NEW negotiated remote Player death/revive messages enabled; older observers refresh through 83 then a current 82 snapshot.' -ForegroundColor Yellow }
    if ($MobileCombatRevive) { Write-Host 'NEW practice death and in-place revive enabled: retaliation can reduce HP to 0; an explicit default revive request restores server-owned HP to 50/100. Both endpoints must accept this capability.' -ForegroundColor Yellow }
    if ($MobileCombatRetaliation -and -not $MobileCombatRevive) { Write-Host 'NEW nonlethal practice retaliation enabled: an eligible surviving target may counterattack; Player HP is held at least 1. Both endpoints must explicitly accept this capability.' -ForegroundColor Yellow }
    if ($MobileCombatField) { Write-Host 'NEW fixed practice field enabled: 29 source placements with explicit bounded practice ownership; both peers must accept field capability. No additional skill is granted.' -ForegroundColor Yellow }
    if ($MobileCombatSecond) { Write-Host 'NEW second practice lesson enabled: explicit teacher learning grants GS36L1 after actual GS35 practice ownership; shared Gas/RNG and no refill. Both peers must accept the capability.' -ForegroundColor Yellow }
    if ($MobileCombatPractice) {
        Write-Host 'NEW finite combat practice enabled: actual level2 plus explicit practice learning grants GS35; independent Gas10. Both peers must accept the capability. No original level12 or task273 acquisition is claimed.' -ForegroundColor Yellow
    }
    if ($MobileManualLevelUp) {
        Write-Host 'NEW finite growth enabled: original earned10 EXP permits level1 to2 only. Use a fresh marked character; existing unmarked saves/characters are not migrated. Authentication must accept the requested capability.' -ForegroundColor Yellow
    }
    if ($MobileStarter261) {
        Write-Host 'NEW source-backed task261 adapter enabled: select the actual wild elder to accept/finish its one original reward. Later tasks remain unavailable.' -ForegroundColor Yellow
    }
    if ($Target -eq 'Server' -and $MobileOriginalNpcDialogue) {
        if (-not $EquipmentCrossMap -or -not $BoundedPortalLifetime -or -not $MobileNpcDialogueTest) {
            throw 'MobileOriginalNpcDialogue requires the bounded equipment cross-map server and MobileNpcDialogueTest=true.'
        }
        if (-not $Config.ContainsKey('OriginalNpcRealm')) { throw 'Set OriginalNpcRealm to your actual server INI file before enabling MobileOriginalNpcDialogue.' }
        $null = Resolve-RepeatedFile $Config['OriginalNpcRealm'] 'Original NPC realm configuration'
        Write-Host 'Original NPC mode: real initialization and Say/exit only. Startup failure is fatal; no compatibility fallback. Full calendar and other choices remain unavailable.' -ForegroundColor Yellow
    }
    if ($Target -eq 'Server' -and $MobileNpcDialogueTest) {
        if (-not $EquipmentCrossMap -or -not $BoundedPortalLifetime) {
            throw 'MobileNpcDialogueTest requires Start-MobileEquipmentCrossMap-BoundedExperimental-Server.bat; other server launchers do not enable NPC RPC.'
        }
        if (-not $MobileOriginalNpcDialogue) { Write-Host 'NPC compatibility RPC TEST enabled; original mode is disabled.' -ForegroundColor Yellow }
    } elseif ($Target -eq 'Server') { Write-Host 'NPC RPC TEST server disabled (default). Set JSON MobileNpcDialogueTest=true only for the bounded equipment cross-map server.' }
    if ($Target -eq 'Client' -and $MobileNpcDialogue) {
        if (-not $EquipmentCrossMap) { throw 'MobileNpcDialogue requires Start-MobileEquipmentCrossMap-Client.bat.' }
        Write-Host 'NPC RPC TEST client facade enabled; server separately requires MobileNpcDialogueTest=true. No NPC UI or automatic request.' -ForegroundColor Yellow
    } elseif ($Target -eq 'Client') { Write-Host 'NPC RPC TEST client disabled (default). JSON MobileNpcDialogue controls only this client.' }
    if ($Target -eq 'Server' -and $MobileTaskValueNotificationsServer) {
        Write-Host 'NEW task-value server capability enabled. Only successfully authenticated clients requesting and receiving acceptance can receive it.' -ForegroundColor Yellow
    }
    if ($Target -eq 'Client' -and $MobileTaskValueNotifications) {
        Write-Host 'NEW task-value client capability requested. Requires compatible server with MobileTaskValueNotificationsServer=true; unsupported versions fail explicitly without automatic downgrade.' -ForegroundColor Yellow
    }
    Write-Host "Profile: $Profile"
    Write-Host "EXPERIMENTAL repeated movement | $Target | repository: $Root | port: $Port" -ForegroundColor Yellow
    if ($Target -eq 'Server') { Start-RepeatedServer } else {
        $directoryName = 'Godot_v4.6.3-stable_mono_win64'
        $candidates = @()
        foreach ($directory in @((Join-Path (Split-Path $Root -Parent) $directoryName), "D:\$directoryName", (Join-Path $Root $directoryName))) {
            $candidates += Join-Path $directory 'Godot_v4.6.3-stable_mono_win64_console.exe'
            $candidates += Join-Path $directory 'Godot_v4.6.3-stable_mono_win64.exe'
        }
        $Godot = Get-RepeatedFile 'Godot' 'Godot 4.6.3 .NET x64 executable' $candidates
        Write-Host 'Start only the repeated server first; wait for business-ui listening 127.0.0.1:9001.'
        Start-RepeatedClient
    }
    exit 0
} catch {
    Write-Host "Launch failed: $($_.Exception.Message)" -ForegroundColor Red
    if ($CombinedCombatPreset) { Write-Host 'See docs/mobile-combined-combat-preset/README.md. Both stable menus select CombinedCombat on its independent save.' }
    elseif ($BasicAttackCombatPreset) { Write-Host 'See docs/mobile-basic-attack-preset/README.md. Both stable menus select BasicAttack; level1 and no teacher lesson are sufficient.' }
    elseif ($JiayeTimingCombatPreset) { Write-Host 'See docs/mobile-jiaye-timing-preset/README.md. Both stable menus must select JiayeTiming on its independent save.' }
    elseif ($LuohanTimingCombatPreset) { Write-Host 'See docs/mobile-luohan-timing-preset/README.md. Both stable menus must select LuohanTiming on its independent save.' }
    elseif ($FuhuTimingCombatPreset) { Write-Host 'See docs/mobile-fuhu-timing-preset/README.md. Use the stable Client menu and select FuhuTiming; this preset has its own save.' }
    elseif ($DaxumiCombatPreset) { Write-Host 'See docs/mobile-daxumi-combat-launcher/README.md. Reuse the three configured resource paths; this preset has its own save.' }
    elseif ($IronSpearCombatPreset) { Write-Host 'See docs/mobile-iron-spear-inventory/README.md. Reuse configured resource paths; this preset has its own save.' }
    elseif ($WeituoCombatPreset) { Write-Host 'See docs/mobile-weituo-combat-launcher/README.md. Existing resource paths are reused from runtime/mobile-field-combat.local.json; saves remain separate.' }
    elseif ($FieldCombatPreset) { Write-Host 'See docs/mobile-field-combat-launcher/README.md. Missing resource paths can be set in runtime/mobile-field-combat.local.json; old configuration stays unchanged.' }
    elseif ($EquipmentCrossMap) { Write-Host 'See docs/windows-mobile-equipment-crossmap/README.md.' }
    elseif ($EquipmentPreview) { Write-Host 'See docs/windows-mobile-equipment-preview/README.md.' }
    elseif ($TwoPlayerCrossMap) { Write-Host 'See docs/windows-mobile-two-player-crossmap/README.md.' }
    elseif ($TwoPlayer) { Write-Host 'See docs/windows-mobile-two-player/README.md.' }
    elseif ($CrossMap) { Write-Host 'See docs/mobile-portal-travel/WINDOWS.md.' }
    elseif ($MobileMap -eq 8) { Write-Host 'See docs/windows-mobile-map8/README.md.' }
    elseif ($OrdinaryCreature) { Write-Host 'See docs/windows-ordinary-repeated/README.md.' }
    else { Write-Host 'See docs/windows-mobile-repeated-20261014/README.md.' }
    Write-Host 'Do not edit save markers to bypass errors.'
    exit 1
}
