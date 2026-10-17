# One independent new save; enumerate the existing exact Jiaye helper, not a guessed count.
. (Join-Path $PSScriptRoot 'MobileJiayeTimingCombatPreset.ps1')
function Get-MobileCombinedCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $preset = Get-MobileJiayeTimingCombatPreset $Target
    $preset.Name = 'combined-combat-test-20261017-v1'
    $preset.SaveFolder = 'runtime/saves-mobile-combined-combat-20261017-v1'
    $preset.ClientLauncher = 'Start-MobileTest-Client.bat'
    $preset.EnabledSwitches = @($preset.EnabledSwitches) + @('MobileCombatDaxumi','MobileWeaponInstance','MobileCombatBasicAttack')
    return $preset
}
