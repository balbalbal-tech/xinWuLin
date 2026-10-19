# NEW default-off single-root combat, independent of menu22 action demo and menu23 single-target combat.
function Get-MobileBladeRootFieldPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'blade-root-field-menu-20261018-v1-catalog15'
        SaveFolder = 'runtime/saves-mobile-blade-root-field-20261018-v1-catalog15'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        RuntimeProfile = 'new-mobile-blade-root-field-25-8-v1'
        EquipmentCrossMap = $true
        BoundedPortalLifetime = ($Target -eq 'Server')
        EnabledSwitches = @('MobileMultiCornerPath','BladeRootField')
    }
}
