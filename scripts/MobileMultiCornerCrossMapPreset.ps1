# Independent route preset. Reuse only resource paths and guarded second-client build preflight.
. (Join-Path $PSScriptRoot 'MobileRemoteCombatPreset.ps1')
function Get-MobileMultiCornerCrossMapPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'multicorner-crossmap-menu-test-20261018-v1'
        SaveFolder = 'runtime/saves-mobile-multicorner-crossmap-menu-20261018-v1'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        EquipmentCrossMap = $true
        BoundedPortalLifetime = ($Target -eq 'Server')
        EnabledSwitches = @('MobileMultiCornerPath')
    }
}
