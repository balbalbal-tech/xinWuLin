# Independent NEW18-capability preset. Existing presets return fresh maps.
. (Join-Path $PSScriptRoot 'MobileIronSpearCombatPreset.ps1')
function Get-MobileDaxumiCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $preset = Get-MobileIronSpearCombatPreset $Target
    $preset.Name = 'daxumi-combat-test-20261017-v1'
    $preset.SaveFolder = 'runtime/saves-mobile-daxumi-combat-20261017-v1'
    $preset.ClientLauncher = 'Start-MobileDaxumiCombat-Client.bat'
    $preset.EnabledSwitches = @($preset.EnabledSwitches) + @('MobileCombatDaxumi')
    return $preset
}
