# Independent NEW20-capability profile. Existing five profiles remain unchanged.
. (Join-Path $PSScriptRoot 'MobileWeaponSupplyCombatPreset.ps1')
function Get-MobileFuhuTimingCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $preset = Get-MobileWeaponSupplyCombatPreset $Target
    $preset.Name = 'fuhu-timing-combat-test-20261017-v1'
    $preset.SaveFolder = 'runtime/saves-mobile-fuhu-timing-combat-20261017-v1'
    $preset.ClientLauncher = 'Start-MobileTest-Client.bat'
    $preset.EnabledSwitches = @($preset.EnabledSwitches) + @('MobileCombatFuhu','MobileCombatFuhuTiming')
    return $preset
}
