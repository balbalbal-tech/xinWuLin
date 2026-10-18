# Menu metadata for the already validated two-female equipment runtime.
# The two existing negotiated capabilities are metadata; menu dispatch passes
# only -FemaleEquipmentTwoPlayerMap25 and optionally -SkipClientBuild.
function Get-MobileFemaleEquipmentTwoPlayerPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'female-equipment-two-player-map25-menu-v1'
        SaveFolder = 'runtime/saves-mobile-two-female-equipment-map25-v1'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        RuntimeProfile = 'new-mobile-two-female-equipment-map25-v1'
        EquipmentCrossMap = $false
        BoundedPortalLifetime = $false
        EnabledSwitches = @('FemaleProfile','FemaleEquipment')
    }
}
