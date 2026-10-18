# Metadata for the isolated BladeActionDemo launcher branch. The menu only passes -BladeActionDemo.
# These two optional capabilities are metadata; the launcher supplies its existing
# repeated/native-clock/ordinary-creature/equipment-crossmap presentation parents.
# The base cross-map transport does not authorize a second player in this profile.
function Get-MobileBladeActionDemoPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'blade-action-demo-menu-20261018-v2'
        SaveFolder = 'runtime/saves-mobile-blade-action-demo-20261018-v2'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        RuntimeProfile = 'new-mobile-blade-action-demo-25-8-v2'
        EquipmentCrossMap = $true
        BoundedPortalLifetime = ($Target -eq 'Server')
        EnabledSwitches = @('MobileMultiCornerPath','BladeActionDemo')
    }
}
