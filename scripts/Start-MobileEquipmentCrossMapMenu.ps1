param([Parameter(Mandatory=$true)][ValidateSet('Server','Client')][string]$Target)
$ErrorActionPreference = 'Stop'

# This old BAT pair used to launch EquipmentCrossMap directly. Enter keeps that
# exact legacy profile; 26 is the same independent entry as the full test menu.
function Resolve-EquipmentCrossMapEntryChoice([string]$Text) {
    switch -CaseSensitive ($Text.Trim()) {
        '' { return 'Legacy' }
        '1' { return 'Legacy' }
        '26' { return 'ConfiguredWorld' }
        'ConfiguredWorld' { return 'ConfiguredWorld' }
        'm' { return 'Menu' }
        'M' { return 'Menu' }
        'q' { return $null }
        'Q' { return $null }
        default { throw '请输入1或回车保留旧装备跨图模式，26进入NEW配置世界，M打开完整旧菜单，Q退出。' }
    }
}
function Resolve-EquipmentCrossMapBuildChoice([string]$Text) {
    switch -CaseSensitive ($Text.Trim()) {
        '' { return 'Build' }
        '1' { return 'Build' }
        '2' { return 'Reuse' }
        'q' { return $null }
        'Q' { return $null }
        default { throw '请输入1构建首客户端、2复用已完成构建，或Q退出。' }
    }
}
function Invoke-EquipmentCrossMapEntry([string]$Root,[ValidateSet('Server','Client')][string]$Target,[string]$Key,[switch]$ReuseClientBuild) {
    if ($Key -ceq 'ConfiguredWorld') {
        if ($ReuseClientBuild) { throw 'NEW配置世界不接受旧SkipClientBuild开关。' }
        # Do not enter legacy native/Lua/pak validation or mutate its saved choice.
        & (Join-Path $Root 'scripts/Start-ConfiguredWorld.ps1') -Target $Target
        return
    }
    if ($Key -ceq 'Menu') {
        if ($ReuseClientBuild) { throw '请在完整菜单内选择客户端构建方式。' }
        & (Join-Path $Root 'scripts/Start-MobileTestMenu.ps1') -Target $Target
        return
    }
    if ($Key -cne 'Legacy') { throw '未知入口，没有启动进程。' }
    if ($ReuseClientBuild -and $Target -cne 'Client') { throw '旧客户端复用开关仅用于Client。' }
    $arguments = @{Target=$Target; EquipmentCrossMap=$true}
    if ($ReuseClientBuild) { $arguments.SkipClientBuild=$true }
    & (Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1') @arguments
}

try {
    $Root = Split-Path $PSScriptRoot -Parent
    Write-Host ('原装备跨图入口 | {0}' -f $Target) -ForegroundColor Cyan
    Write-Host '1 / 回车：保持原装备跨图25/8模式及原独立存档。'
    Write-Host '26：NEW configured world / 29 maps；独立9007与new-configured-world-v1-save，不迁移旧档。'
    Write-Host 'M：完整旧测试菜单（22/23/24/25保持原编号，26为NEW配置世界）；Q退出。'
    Write-Host '服务端与客户端必须明确选择同一模式。第26项只复用原Godot路径，不要求旧Lua/pak。'
    while ($true) {
        try { $key = Resolve-EquipmentCrossMapEntryChoice (Read-Host '输入编号，回车保持旧模式，M完整菜单，Q退出'); break }
        catch { Write-Host $_.Exception.Message -ForegroundColor Yellow }
    }
    if ($null -eq $key) { exit 0 }
    $reuseClientBuild=$false
    if ($key -ceq 'Legacy' -and $Target -ceq 'Client') {
        while ($true) {
            try { $build = Resolve-EquipmentCrossMapBuildChoice (Read-Host '1 构建/导入首客户端（默认） / 2 复用已完成构建 / Q退出'); break }
            catch { Write-Host $_.Exception.Message -ForegroundColor Yellow }
        }
        if ($null -eq $build) { exit 0 }
        $reuseClientBuild=$build -ceq 'Reuse'
    }
    $global:LASTEXITCODE=0
    Invoke-EquipmentCrossMapEntry $Root $Target $key -ReuseClientBuild:$reuseClientBuild
    exit $LASTEXITCODE
} catch {
    Write-Host ('启动停止：{0}' -f $_.Exception.Message) -ForegroundColor Red
    exit 1
}
