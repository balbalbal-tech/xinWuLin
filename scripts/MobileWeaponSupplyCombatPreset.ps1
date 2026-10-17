# Independent NEW18-capability weapon-supply profile. Daxumi18 remains separate.
. (Join-Path $PSScriptRoot 'MobileIronSpearCombatPreset.ps1')
function Get-MobileWeaponSupplyCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $preset = Get-MobileIronSpearCombatPreset $Target
    $preset.Name = 'weapon-supply-combat-test-20261017-v1'
    $preset.SaveFolder = 'runtime/saves-mobile-weapon-supply-combat-20261017-v1'
    $preset.ClientLauncher = 'Start-MobileWeaponSupplyCombat-Client.bat'
    $preset.EnabledSwitches = @($preset.EnabledSwitches) + @('MobileWeaponSupply')
    return $preset
}
