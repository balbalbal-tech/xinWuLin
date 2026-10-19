# Explicit NEW two-player GS35 preview. Reuse only strict resource paths, not Field15 flags.
. (Join-Path $PSScriptRoot 'MobileFieldCombatPreset.ps1')
function Get-MobileRemoteCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'remote-luohan-preview-test-20261017-v1'
        SaveFolder = 'runtime/saves-mobile-remote-luohan-preview-20261017-v1'
        ClientLauncher = 'Start-MobileTest-Client.bat'
        EquipmentCrossMap = $true
        BoundedPortalLifetime = ($Target -eq 'Server')
        EnabledSwitches = @('MobileManualLevelUp','MobileStarter261','MobileCombatPractice','MobileCombatDensity','MobileCombatLuohanTiming','MobileRemoteCombatPreview')
    }
}
function Assert-MobileRemoteClientReuse([string]$Root) {
    $dll = Join-Path $Root 'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll'
    $imports = Join-Path $Root 'client/.godot/imported'
    $lease = Join-Path $Root 'runtime/mobile-two-player-crossmap-client-build.lock'
    if (-not (Test-Path -LiteralPath $dll -PathType Leaf) -or
        -not (Test-Path -LiteralPath $imports -PathType Container) -or
        -not (Test-Path -LiteralPath $lease -PathType Leaf)) {
        throw 'First-client build or imported resources are missing. Select option 1 to build the first client and enter the game, then select option 2 to reuse it for the second client.'
    }
    if (@(Get-ChildItem -LiteralPath $imports -File | Select-Object -First 1).Count -eq 0) {
        throw 'The first-client import directory is empty. Complete option 1 and enter the game before starting the second client.'
    }
    # The existing launcher then takes its shared read lease; an active build still rejects reuse.
    # Presence is a preflight, not a source freshness claim. Close both clients before rebuilding.
}
