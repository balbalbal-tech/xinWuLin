# Independent NEW21-capability profile. Existing six profiles remain unchanged.
. (Join-Path $PSScriptRoot 'MobileFuhuTimingCombatPreset.ps1')
function Get-MobileLuohanTimingCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $preset = Get-MobileFuhuTimingCombatPreset $Target
    $preset.Name = 'luohan-timing-combat-test-20261017-v1'
    $preset.SaveFolder = 'runtime/saves-mobile-luohan-timing-combat-20261017-v1'
    $preset.ClientLauncher = 'Start-MobileTest-Client.bat'
    $preset.EnabledSwitches = @($preset.EnabledSwitches) + @('MobileCombatLuohanTiming')
    return $preset
}
