# Independent owner-GS35 stop preset. Reuse path helpers, not another profile's capabilities.
. (Join-Path $PSScriptRoot 'MobileFieldCombatPreset.ps1')
function Get-MobileLuohanStopCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'luohan-stop-test-20261017-v1'
        SaveFolder = 'runtime/saves-mobile-luohan-stop-20261017-v1'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        EquipmentCrossMap = $true
        BoundedPortalLifetime = ($Target -eq 'Server')
        EnabledSwitches = @('MobileManualLevelUp','MobileStarter261','MobileCombatPractice','MobileCombatDensity','MobileCombatLuohanTiming','MobileCombatLuohanStop')
    }
}
