# Pure independent preset; reuse only the existing Field capability/path helpers.
# The old Field15 function returns a fresh map and remains unchanged.
. (Join-Path $PSScriptRoot 'MobileFieldCombatPreset.ps1')
function Get-MobileWeituoCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $preset = Get-MobileFieldCombatPreset $Target
    $preset.Name = 'weituo-combat-test-20261017-v1'
    $preset.SaveFolder = 'runtime/saves-mobile-weituo-combat-20261017-v1'
    $preset.ClientLauncher = 'Start-MobileWeituoCombat-Client.bat'
    $preset.EnabledSwitches = @($preset.EnabledSwitches) + @('MobileCombatWeituo')
    return $preset
}
