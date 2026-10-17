# Independent NEW22-capability instance profile; no old supply-save migration.
. (Join-Path $PSScriptRoot 'MobileLuohanTimingCombatPreset.ps1')
function Get-MobileWeaponInstanceCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $preset = Get-MobileLuohanTimingCombatPreset $Target
    $preset.Name = 'weapon-instance-combat-test-20261017-v1'
    $preset.SaveFolder = 'runtime/saves-mobile-weapon-instance-combat-20261017-v1'
    $preset.ClientLauncher = 'Start-MobileTest-Client.bat'
    $preset.EnabledSwitches = @($preset.EnabledSwitches) + @('MobileWeaponInstance')
    return $preset
}
