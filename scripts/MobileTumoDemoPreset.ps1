# Metadata for the isolated TumoDemo launcher branch. The menu only passes -TumoDemo.
# These two optional capabilities are metadata; the launcher supplies its existing
# repeated/native-clock/ordinary-creature/equipment-crossmap presentation parents.
# The base cross-map transport does not authorize a second player in this profile.
function Get-MobileTumoDemoPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'tumo-demo-menu-20261018-v1'
        SaveFolder = 'runtime/saves-mobile-tumo-demo-20261018-v1'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        RuntimeProfile = 'new-mobile-tumo-demo-25-8-v1'
        EquipmentCrossMap = $true
        BoundedPortalLifetime = ($Target -eq 'Server')
        EnabledSwitches = @('MobileMultiCornerPath','TumoDemo')
    }
}
