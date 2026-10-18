# Independent owner-GS35/36/46 stop preset. Reuse path helpers, not another profile's capabilities.
. (Join-Path $PSScriptRoot 'MobileFieldCombatPreset.ps1')
function Get-MobilePracticeStopCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'practice-stop-test-20261017-v1'
        SaveFolder = 'runtime/saves-mobile-practice-stop-20261017-v1'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        EquipmentCrossMap = $true
        BoundedPortalLifetime = ($Target -eq 'Server')
        EnabledSwitches = @('MobileManualLevelUp','MobileStarter261','MobileCombatPractice','MobileCombatDensity','MobileCombatSecond','MobileCombatFuhu','MobileCombatFuhuTiming','MobileCombatLuohanTiming','MobileCombatLuohanStop','MobileCombatJiayeStop','MobileCombatFuhuStop','MobileCombatJiayeTiming')
    }
}
