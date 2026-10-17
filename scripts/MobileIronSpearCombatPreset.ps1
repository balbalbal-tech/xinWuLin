# Independent NEW17-capability test profile. The two previously shipped presets remain unchanged.
. (Join-Path $PSScriptRoot 'MobileWeituoCombatPreset.ps1')
function Get-MobileIronSpearCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $preset = Get-MobileWeituoCombatPreset $Target
    $preset.Name = 'iron-spear-combat-test-20261017-v1'
    $preset.SaveFolder = 'runtime/saves-mobile-iron-spear-combat-20261017-v1'
    $preset.ClientLauncher = 'Start-MobileIronSpearCombat-Client.bat'
    $preset.EnabledSwitches = @($preset.EnabledSwitches) + @('MobileIronSpear')
    return $preset
}
