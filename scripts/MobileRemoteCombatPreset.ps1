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
        throw '缺少首客户端的构建或资源导入产物。请先选「1 首客户端构建」，成功进入游戏后再选「2 第二客户端复用」。'
    }
    if (@(Get-ChildItem -LiteralPath $imports -File | Select-Object -First 1).Count -eq 0) {
        throw '首客户端的资源导入目录仍为空。请先完成「1 首客户端构建」并进入游戏，再启动第二客户端。'
    }
    # The existing launcher then takes its shared read lease; an active build still rejects reuse.
    # Presence is a preflight, not a source freshness claim. Close both clients before rebuilding.
}
