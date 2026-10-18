# Exact independent extension of menu15. Never mutate the parent capability array or save.
. (Join-Path $PSScriptRoot 'MobileRemoteJiayeCombatPreset.ps1')
function Get-MobileRemoteFuhuCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $parent = Get-MobileRemoteJiayeCombatPreset $Target
    return @{
        Name = 'remote-fuhu-preview-test-20261017-v1'
        SaveFolder = 'runtime/saves-mobile-remote-fuhu-preview-20261017-v1'
        ClientLauncher = $parent.ClientLauncher
        EquipmentCrossMap = $parent.EquipmentCrossMap
        BoundedPortalLifetime = $parent.BoundedPortalLifetime
        EnabledSwitches = @($parent.EnabledSwitches) + @('MobileCombatFuhu','MobileCombatFuhuTiming','MobileRemoteCombatFuhuPreview')
    }
}
