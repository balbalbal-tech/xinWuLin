# NEW default-off single-root combat, independent of menu22 action demonstration.
function Get-MobileBladeRootCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'blade-root-combat-menu-20261018-v1-catalog17'
        SaveFolder = 'runtime/saves-mobile-blade-root-combat-20261018-v1-catalog17'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        RuntimeProfile = 'new-mobile-blade-root-combat-25-8-v1'
        EquipmentCrossMap = $true
        BoundedPortalLifetime = ($Target -eq 'Server')
        EnabledSwitches = @('MobileMultiCornerPath','BladeRootCombat')
    }
}
