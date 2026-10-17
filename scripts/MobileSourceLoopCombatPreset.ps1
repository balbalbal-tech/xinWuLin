# Independent new save. Enumerate the actual Jiaye helper; add no client cap.
. (Join-Path $PSScriptRoot 'MobileJiayeTimingCombatPreset.ps1')
function Get-MobileSourceLoopCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $preset = Get-MobileJiayeTimingCombatPreset $Target
    $preset.Name = 'source-loop-jiaye-combat-test-20261017-v1'
    $preset.SaveFolder = 'runtime/saves-mobile-source-loop-jiaye-combat-20261017-v1'
    $preset.ClientLauncher = 'Start-MobileTest-Client.bat'
    return $preset
}
