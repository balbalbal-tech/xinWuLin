# Explicit independent extension of the exact Remote35 helper. Never mutate its array or save.
. (Join-Path $PSScriptRoot 'MobileRemoteCombatPreset.ps1')
function Get-MobileRemoteJiayeCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $parent = Get-MobileRemoteCombatPreset $Target
    return @{
        Name = 'remote-jiaye-preview-test-20261017-v1'
        SaveFolder = 'runtime/saves-mobile-remote-jiaye-preview-20261017-v1'
        ClientLauncher = $parent.ClientLauncher
        EquipmentCrossMap = $parent.EquipmentCrossMap
        BoundedPortalLifetime = $parent.BoundedPortalLifetime
        EnabledSwitches = @($parent.EnabledSwitches) + @('MobileCombatSecond','MobileCombatJiayeTiming','MobileRemoteCombatJiayePreview')
    }
}
