# Menu metadata for the existing exact single-player female equipment branch.
# EnabledSwitches describes its two negotiated capabilities; dispatch passes only
# -FemaleEquipmentMap25. Do not compose these names as launcher switches.
function Get-MobileFemaleEquipmentPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'female-equipment-map25-menu-v1'
        SaveFolder = 'runtime/saves-mobile-female-equipment-map25-v1'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        RuntimeProfile = 'new-mobile-female-equipment-map25-v1'
        EquipmentCrossMap = $false
        BoundedPortalLifetime = $false
        EnabledSwitches = @('FemaleProfile','FemaleEquipment')
    }
}
