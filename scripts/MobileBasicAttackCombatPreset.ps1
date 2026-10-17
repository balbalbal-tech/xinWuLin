# Reuse only the existing strict three-resource-path helper. This preset is not Field15.
. (Join-Path $PSScriptRoot 'MobileFieldCombatPreset.ps1')
function Get-MobileBasicAttackCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'basic-attack-unarmed-test-20261017-v1'
        SaveFolder = 'runtime/saves-mobile-basic-attack-unarmed-20261017-v1'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        EquipmentCrossMap = $true
        BoundedPortalLifetime = ($Target -eq 'Server')
        EnabledSwitches = @('MobileManualLevelUp','MobileStarter261','MobileCombatPractice','MobileCombatDensity','MobileCombatBasicAttack')
    }
}
