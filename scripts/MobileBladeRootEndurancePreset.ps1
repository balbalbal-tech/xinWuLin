# NEW default-off single-target endurance, independent of menu22/23/24.
function Get-MobileBladeRootEndurancePreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'blade-root-endurance-menu-20261018-v1-catalog13'
        SaveFolder = 'runtime/saves-mobile-blade-root-endurance-20261018-v1-catalog13'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        RuntimeProfile = 'new-mobile-blade-root-endurance-25-8-v1'
        EquipmentCrossMap = $true
        BoundedPortalLifetime = ($Target -eq 'Server')
        EnabledSwitches = @('MobileMultiCornerPath','BladeRootEndurance')
    }
}
