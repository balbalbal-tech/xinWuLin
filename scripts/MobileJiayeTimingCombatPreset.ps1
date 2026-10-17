# Independent NEW23-capability profile. Existing seven profiles remain unchanged.
. (Join-Path $PSScriptRoot 'MobileLuohanTimingCombatPreset.ps1')
function Get-MobileJiayeTimingCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $preset = Get-MobileLuohanTimingCombatPreset $Target
    $preset.Name = 'jiaye-timing-combat-test-20261017-v1'
    $preset.SaveFolder = 'runtime/saves-mobile-jiaye-timing-combat-20261017-v1'
    $preset.ClientLauncher = 'Start-MobileTest-Client.bat'
    $preset.EnabledSwitches = @($preset.EnabledSwitches) + @('MobileCombatSecond','MobileCombatJiayeTiming')
    return $preset
}
