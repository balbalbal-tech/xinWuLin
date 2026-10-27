param([Parameter(Mandatory=$true)][ValidateSet('Server','Client')][string]$Target)
$ErrorActionPreference = 'Stop'

# A selector for already-published exact presets. It does not compose capabilities.
function Get-MobileTestPresetDefinitions {
    return @(
        @{Key='Field'; Switch='FieldCombatPreset'; Helper='MobileFieldCombatPreset.ps1'; Function='Get-MobileFieldCombatPreset'; Label='基础野外测试'; Detail='双药、移动与追击；不含韦陀、大须弥或领枪/领弓'}
        @{Key='Weituo'; Switch='WeituoCombatPreset'; Helper='MobileWeituoCombatPreset.ps1'; Function='Get-MobileWeituoCombatPreset'; Label='韦陀测试'; Detail='基础野外＋韦陀；不含大须弥或领枪/领弓'}
        @{Key='IronSpear'; Switch='IronSpearCombatPreset'; Helper='MobileIronSpearCombatPreset.ps1'; Function='Get-MobileIronSpearCombatPreset'; Label='铁枪测试'; Detail='基础野外＋韦陀＋铁枪领取；不含大须弥或竹木弓领取'}
        @{Key='Daxumi'; Switch='DaxumiCombatPreset'; Helper='MobileDaxumiCombatPreset.ps1'; Function='Get-MobileDaxumiCombatPreset'; Label='大须弥测试'; Detail='基础野外＋韦陀＋铁枪＋大须弥；不含竹木弓领取。NEW：韦陀正常结束后，服务器开启4秒一次大须弥'}
        @{Key='WeaponSupply'; Switch='WeaponSupplyCombatPreset'; Helper='MobileWeaponSupplyCombatPreset.ps1'; Function='Get-MobileWeaponSupplyCombatPreset'; Label='竹木弓补给测试'; Detail='基础野外＋韦陀＋铁枪＋竹木弓领取；不含大须弥，也不是完整技能组合'}
        @{Key='FuhuTiming'; Switch='FuhuTimingCombatPreset'; Helper='MobileFuhuTimingCombatPreset.ps1'; Function='Get-MobileFuhuTimingCombatPreset'; Label='伏虎原阶段时序测试'; Detail='基础野外＋韦陀＋铁枪＋竹木弓＋伏虎193动作/读条；不含大须弥。仍沿NEW633ms结算适配，非完整原GS时钟'}
        @{Key='LuohanTiming'; Switch='LuohanTimingCombatPreset'; Helper='MobileLuohanTimingCombatPreset.ps1'; Function='Get-MobileLuohanTimingCombatPreset'; Label='罗汉＋伏虎原阶段时序测试'; Detail='基础野外＋韦陀＋铁枪＋竹木弓＋罗汉/伏虎原193194195；不含大须弥、文殊或迦叶。伤害仍沿已验证NEW时钟'}
        @{Key='JiayeTiming'; Switch='JiayeTimingCombatPreset'; Helper='MobileJiayeTimingCombatPreset.ps1'; Function='Get-MobileJiayeTimingCombatPreset'; Label='罗汉＋迦叶＋伏虎原阶段时序测试（旧专项）'; Detail='基础野外＋韦陀＋铁枪＋竹木弓＋罗汉/迦叶/伏虎原193194195；不含大须弥或文殊。伤害仍沿已验证NEW时钟'}
        @{Key='WeaponInstance'; Switch='WeaponInstanceCombatPreset'; Helper='MobileWeaponInstanceCombatPreset.ps1'; Function='Get-MobileWeaponInstanceCombatPreset'; Label='武器实例持久化测试'; Detail='罗汉时序组合＋新铁枪/竹木弓原seed/time与攻击对冷重建；独立新存档，旧外观物品不补值，当前伤害不增加'}
        @{Key='SourceLoop'; Switch='SourceLoopCombatPreset'; Helper='MobileSourceLoopCombatPreset.ps1'; Function='Get-MobileSourceLoopCombatPreset'; Label='GS源循环调度测试'; Detail='迦叶时序组合原能力＋仅服务端源循环调度；独立新存档。不含武器实例、大须弥、文殊或普通攻击；不改变技能伤害适配'}
        @{Key='BasicAttack'; Switch='BasicAttackCombatPreset'; Helper='MobileBasicAttackCombatPreset.ps1'; Function='Get-MobileBasicAttackCombatPreset'; Label='1级空手普通攻击测试'; Detail='男1011、无武器；图8无赖先点选中，再点同一目标请求一次。无需完成261或学35；不含武器实战、源循环开关或自动连击'}
        @{Key='CombinedCombat'; Switch='CombinedCombatPreset'; Helper='MobileCombinedCombatPreset.ps1'; Function='Get-MobileCombinedCombatPreset'; Label='综合战斗测试'; Detail='同档野外29、双药、罗汉/迦叶/伏虎阶段、韦陀/大须弥、枪弓补给实例、空手普攻；持武器须卸下才普攻，技能仍需学习。不含武器实战、源循环、文殊或复活'}
        @{Key='EquipmentCombat'; Switch='EquipmentCombatPreset'; Helper='MobileEquipmentCombatPreset.ps1'; Function='Get-MobileEquipmentCombatPreset'; Label='装备原属性测试（五基值各10）'; Detail='NEW独立新存档，仅罗汉拳原魔攻分支；新枪/弓改变物攻，罗汉拳伤害不因此增加。旧100组合与旧物品不变，不含普通攻击或其他教学'}
        @{Key='RemoteCombat'; Switch='RemoteCombatPreset'; Helper='MobileRemoteCombatPreset.ps1'; Function='Get-MobileRemoteCombatPreset'; Label='双人罗汉技能同步测试'; Detail='仅罗汉35、三目标；两不同账号/角色，每端最多一位已知远端。施法者可一键261→2级→35，观察者可保持1级不准备；本项无药品/枪弓补给。首客户端构建成功后第二客户端复用'}
        @{Key='RemoteJiaye'; Switch='RemoteJiayeCombatPreset'; Helper='MobileRemoteJiayeCombatPreset.ps1'; Function='Get-MobileRemoteJiayeCombatPreset'; Label='双人迦叶同步（第14项的36扩展）'; Detail='第14项35同步＋36；施法者必须实际学35再学36，观察者无需学。两不同账号/角色，原双人容量；独立新存档，无药品/枪弓补给'}
        @{Key='RemoteFuhu'; Switch='RemoteFuhuCombatPreset'; Helper='MobileRemoteFuhuCombatPreset.ps1'; Function='Get-MobileRemoteFuhuCombatPreset'; Label='双人三技能同步（35/36/46，旧专项）'; Detail='第15项的46扩展：含35/36/46，不含其他技能同步。施法者实际学三技，观察者无需学；两不同账号/角色，每端一位远端。独立新存档，无药品/枪弓补给，46仍需MP≥8'}
        @{Key='LuohanStop'; Switch='LuohanStopCombatPreset'; Helper='MobileLuohanStopCombatPreset.ps1'; Function='Get-MobileLuohanStopCombatPreset'; Label='罗汉自身施法结束包验证'; Detail='单客户端专项，仅自身35的197结束包；完成261→2级→学35。原0/166/300ms表现与400/900ms伤害时序保持；独立新存档，无远端或其他技能能力'}
        @{Key='PracticeStop'; Switch='PracticeStopCombatPreset'; Helper='MobilePracticeStopCombatPreset.ps1'; Function='Get-MobilePracticeStopCombatPreset'; Label='三技能自身结束包验证（35/36/46）'; Detail='第17项的36/46扩展，单客户端专项；三技必须实际学习，伏虎MP≥8。仅自身197结束包，无远端同步或其他技能；独立新存档，原伤害时序保持'}
        @{Key='MultiCornerCrossMap'; Switch='MultiCornerCrossMapPreset'; Helper='MobileMultiCornerCrossMapPreset.ps1'; Function='Get-MobileMultiCornerCrossMapPreset'; Label='双人两图多拐点移动'; Detail='泉州25↔泉州府西8，最多两人；两个客户端均启用新路径。独立新存档，两不同账号/角色；首客户端构建、第二复用，无需旧cap观察者选项。不含战斗/药品/新武器补给，末端位置差异仍可能存在'}
        @{Key='FemaleEquipment'; Switch='FemaleEquipmentMap25'; Helper='MobileFemaleEquipmentPreset.ps1'; Function='Get-MobileFemaleEquipmentPreset'; Label='单人女角色三武器（琴/笛/灵枝）'; Detail='真实女角色，泉州25基础移动；接近野叟2米内领取玉韵琴、短笛、白羽各一次，在背包装卸查看原外观。独立女装备档；无攻击/技能、跨图或多人'}
        @{Key='FemaleEquipmentTwoPlayer'; Switch='FemaleEquipmentTwoPlayerMap25'; Helper='MobileFemaleEquipmentTwoPlayerPreset.ps1'; Function='Get-MobileFemaleEquipmentTwoPlayerPreset'; Label='双人女角色换装互看（琴/笛/灵枝）'; Detail='泉州25，两不同账号/角色；接近野叟2米内各领三武器一次，背包装卸互看。独立双女档，每端一位远端；首客户端构建、第二复用，无攻击/技能或跨图'}
        @{Key='BladeActionDemo'; Switch='BladeActionDemo'; Helper='MobileTumoDemoPreset.ps1'; Function='Get-MobileBladeActionDemoPreset'; Label='屠魔＋无怖刀法动作与耗蓝演示v2（单人）'; Detail='NEW单人独立新档，泉州25↔泉州府西8；仅屠魔1038/无怖11027动作与实际耗蓝，不造成伤害。先按I装备本档戒刀，再到图8选中真实无赖目标；K明确选刀法，快捷1演示。只开一个客户端，无需升级或学习六技。旧屠魔v1档保留，须原版本读取；本版选择独立新档'}
        @{Key='BladeRootCombat'; Switch='BladeRootCombat'; Helper='MobileBladeRootCombatPreset.ps1'; Function='Get-MobileBladeRootCombatPreset'; Label='十三项单主根试验战斗（可双客户端）'; Detail='NEW单主根试验战斗，原机制未完整；图8真实无赖目标。目录18独立存档，泉州25↔泉州府西8。最多两位不同账号/角色；首客户端构建成功后第二窗口选2复用，两端同一预设。I按技能要求装备本档戒刀、飞鱼手或锡杖，K从十三项选择，靠近当前活目标并停稳后按1；切换目标不自动攻击。真实MP/Gas和独立冷却以服务器为准；K可点“补满测试气（NEW）”，只补Gas10，不补HP/MP或清冷却。无常1910和达摩172各有一次额外伤害，首击致死跳过；击退、定身、眩晕及其他子链/部分特效未完整。旧目录档保留且不迁移，第22项仍是无伤害演示；详细装备、耗费和缺项见docs/mobile-skill-coverage/README.md。'}
        @{Key='BladeRootField'; Switch='BladeRootField'; Helper='MobileBladeRootFieldPreset.ps1'; Function='Get-MobileBladeRootFieldPreset'; Label='野外29人形怪单主根试验（可双客户端）'; Detail='服务器最多29条已知活目标，非完整AI或29并发压测；第23项保持单怪独立档。目录18独立存档，泉州25↔泉州府西8。最多两位不同账号/角色；首客户端构建成功后第二窗口选2复用，两端同一预设。I按技能要求装备本档戒刀、飞鱼手或锡杖，K从十三项选择，靠近当前活目标并停稳后按1；切换目标不自动攻击。真实MP/Gas和独立冷却以服务器为准；K可点“补满测试气（NEW）”，只补Gas10，不补HP/MP或清冷却。无常1910和达摩172各有一次额外伤害，首击致死跳过；击退、定身、眩晕及其他子链/部分特效未完整。旧目录档保留且不迁移，第22项仍是无伤害演示；详细装备、耗费和缺项见docs/mobile-skill-coverage/README.md。'}
        @{Key='BladeRootEndurance'; Switch='BladeRootEndurance'; Helper='MobileBladeRootEndurancePreset.ps1'; Function='Get-MobileBladeRootEndurancePreset'; Label='单个耐打目标×10（可双客户端）'; Detail='仅无赖28732，NEW基准144×10，最大生命1440；不改变第23单怪或第24野外29目标血量。目录18独立存档，泉州25↔泉州府西8。最多两位不同账号/角色；首客户端构建成功后第二窗口选2复用，两端同一预设。I按技能要求装备本档戒刀、飞鱼手或锡杖，K从十三项选择，靠近当前活目标并停稳后按1；切换目标不自动攻击。真实MP/Gas和独立冷却以服务器为准；K可点“补满测试气（NEW）”，只补Gas10，不补HP/MP或清冷却。无常1910和达摩172各有一次额外伤害，首击致死跳过；击退、定身、眩晕及其他子链/部分特效未完整。旧目录档保留且不迁移，第22项仍是无伤害演示；详细装备、耗费和缺项见docs/mobile-skill-coverage/README.md。'}
    )
}
# Display-only headings; original array order and number-to-key mapping stay fixed.
function Get-MobileTestGroupHeading([int]$Number) {
    switch ($Number) {
        1 { return '专项测试（1–11）' }
        12 { return '综合测试（12）' }
        13 { return '装备专项（13）' }
        14 { return '双人同步（14–16）' }
        17 { return '自身结束包专项（17–18）' }
        19 { return '两图移动（19）' }
        20 { return '女角色装备（20）' }
        21 { return '双女换装互看（21）' }
        22 { return '单人动作演示（22）' }
        23 { return '单主根试验战斗（23）' }
        24 { return '野外人形怪单主根试验（24）' }
        25 { return '单个耐打目标（25）' }
        default { return '' }
    }
}
function Get-MobileTestPresets([string]$Root,[ValidateSet('Server','Client')][string]$Target) {
    foreach ($entry in Get-MobileTestPresetDefinitions) {
        . (Join-Path (Join-Path $Root 'scripts') $entry.Helper)
        $preset = & $entry.Function $Target
        [pscustomobject]@{Key=$entry.Key; Switch=$entry.Switch; Label=$entry.Label; Detail=$entry.Detail; Preset=$preset}
    }
}
function Read-MobileTestServerSelection([string]$Root) {
    $path = Join-Path $Root 'runtime/mobile-test-launcher-selection.json'
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { return $null }
    $text = Get-Content -LiteralPath $path -Raw
    if (-not $text.TrimStart().StartsWith('{')) { throw '启动选择文件必须是 JSON 对象。没有修改旧配置或存档。' }
    $saved = $text | ConvertFrom-Json
    $names = @($saved.PSObject.Properties.Name)
    if ($names.Count -ne 2 -or -not ($names -ccontains 'Version') -or -not ($names -ccontains 'ServerPreset') -or
        ($saved.Version -isnot [int] -and $saved.Version -isnot [long]) -or $saved.Version -ne 1 -or
        $saved.ServerPreset -isnot [string] -or -not ((@(Get-MobileTestPresetDefinitions | ForEach-Object {$_.Key}) -ccontains $saved.ServerPreset) -or $saved.ServerPreset -ceq 'TumoDemo')) {
        throw '启动选择文件只接受 Version=1 和已知 ServerPreset 名称。没有修改旧配置或存档。'
    }
    if ($saved.ServerPreset -ceq 'TumoDemo') {
        Write-Host '旧第22项屠魔v1已升级为共享刀法演示v2，请重新选择22及独立新档；旧选择记录和存档保持原样，旧档需原版本读取。' -ForegroundColor Yellow
        return $null
    }
    return $saved.ServerPreset
}
function Save-MobileTestServerSelection([string]$Root,[string]$Key) {
    if (-not (@(Get-MobileTestPresetDefinitions | ForEach-Object {$_.Key}) -ccontains $Key)) { throw '未知测试预设，未写入选择。' }
    $directory = Join-Path $Root 'runtime'
    if (-not (Test-Path -LiteralPath $directory -PathType Container)) { $null = New-Item -ItemType Directory -Path $directory }
    $path = Join-Path $directory 'mobile-test-launcher-selection.json'
    @{Version=1;ServerPreset=$Key} | ConvertTo-Json -Compress | Set-Content -LiteralPath $path -Encoding UTF8
}
function Resolve-MobileTestChoice([string]$Text,[string]$DefaultKey) {
    $definitions = @(Get-MobileTestPresetDefinitions)
    if (-not (@($definitions | ForEach-Object {$_.Key}) -ccontains $DefaultKey)) { throw '未知默认测试预设。' }
    $choice = $Text.Trim()
    if ($choice -ceq 'q' -or $choice -ceq 'Q') { return $null }
    if ($choice -eq '') { return $DefaultKey }
    # A separate launcher, not a legacy capability preset. Existing 1-25 stay fixed.
    if ($choice -ceq '26' -or $choice -ceq 'ConfiguredWorld') { return 'ConfiguredWorld' }
    if ($choice -ceq '27' -or $choice -ceq 'All31Combat') { return 'All31Combat' }
    if ($choice -ceq '28' -or $choice -ceq 'All31ManualMotion') { return 'All31ManualMotion' }
    for ($i=0; $i -lt $definitions.Count; $i++) {
        if ($choice -ceq [string]($i+1) -or $choice -ceq $definitions[$i].Key) { return $definitions[$i].Key }
    }
    throw '请输入菜单编号、精确预设名称，或 Q 退出。'
}
function Resolve-MobileRemoteClientBuildChoice([string]$Text) {
    switch -CaseSensitive ($Text.Trim()) {
        '' { return 'Build' }
        '1' { return 'Build' }
        '2' { return 'Reuse' }
        'q' { return $null }
        'Q' { return $null }
        default { throw '请输入 1 首客户端构建、2 第二客户端复用，或 Q 退出。' }
    }
}
function Invoke-MobileTestPreset([string]$Root,[ValidateSet('Server','Client')][string]$Target,[string]$Key,[switch]$ReuseClientBuild) {
    if ($Key -ceq 'All31ManualMotion') {
        if ($ReuseClientBuild) { throw 'NEW手动升级联合入口不接受旧客户端复用开关，请正常构建。' }
        Write-Host '28：NEW战斗＋源动作＋手动逐级扣经验；本次联合实际验收仅地图1/2，不是全31新验收或原GS成长恢复。'
        Write-Host '独立schema5新档runtime/saves-new-world-all31-manual-motion-schema5-v1及专用token；两端都选28，9007不能与26/27并行。旧档不导入、不迁移。'
        Write-Host '派生等级不改变创建等级1、HP、属性、职业成长、技能或默认战斗平衡。'
        & (Join-Path $Root 'scripts/Start-ConfiguredWorld.ps1') -Target $Target -All31Combat -All31SourceMotion -ManualLevel
        return
    }
    if ($Key -ceq 'All31Combat') {
        if ($ReuseClientBuild) { throw 'NEW全31战斗不接受旧客户端复用开关，请正常构建。' }
        Write-Host '27：NEW全31地图战斗与源动作＋地图1任务1201/1202/1203；临时规则与服务器回执后源动作，不是原GS完整恢复。'
        Write-Host '独立9007，runtime/saves-new-world-all31-combat-v1；必须两端都选27，不读取或迁移旧档。'
        & (Join-Path $Root 'scripts/Start-ConfiguredWorld.ps1') -Target $Target -All31Combat -All31SourceMotion
        return
    }
    if ($Key -ceq 'ConfiguredWorld') {
        if ($ReuseClientBuild) { throw 'NEW配置世界不使用旧双人客户端复用开关；请正常构建后启动。' }
        Write-Host ('选择：26 NEW 配置世界 / 31 maps | {0}' -f $Target) -ForegroundColor Cyan
        Write-Host '独立端口9007与runtime/new-configured-world-road168-170-v1-save；不迁移旧档，不改变旧菜单默认或上次选择。'
        # Bypass Start-MobileRepeatedLocal and its native/Lua/pak requirements.
        # Only Target is forwarded; the NEW launcher reads the existing Godot path.
        & (Join-Path $Root 'scripts/Start-ConfiguredWorld.ps1') -Target $Target
        return
    }
    if ($ReuseClientBuild -and ($Target -cne 'Client' -or $Key -cnotin @('RemoteCombat','RemoteJiaye','RemoteFuhu','MultiCornerCrossMap','FemaleEquipmentTwoPlayer','BladeRootCombat','BladeRootField','BladeRootEndurance'))) { throw '第二客户端复用只适用于第14–16、19、21、23–25项的客户端。' }
    $selected = @(Get-MobileTestPresets $Root $Target | Where-Object {$_.Key -ceq $Key})
    if ($selected.Count -ne 1) { throw '未知测试预设，没有启动进程。' }
    $entry = $selected[0]
    if ($ReuseClientBuild) {
        . (Join-Path $Root 'scripts/MobileRemoteCombatPreset.ps1')
        Assert-MobileRemoteClientReuse $Root
    }
    Write-Host ("选择：{0} | {1}" -f $entry.Label,$Target) -ForegroundColor Cyan
    Write-Host ("独立存档：{0}" -f (Join-Path $Root $entry.Preset.SaveFolder))
    Write-Host '两端必须选择同一项。菜单记录仅是服务器上次选择，不能证明当前正在运行的服务器实例。'
    if ($Target -ceq 'Server') { Save-MobileTestServerSelection $Root $Key }
    $arguments = @{Target=$Target}
    $arguments[$entry.Switch] = $true
    if ($ReuseClientBuild) { $arguments.SkipClientBuild = $true }
    # Keep the existing preset's exact save, three resource paths and capability validation.
    & (Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1') @arguments
}

try {
    $Root = Split-Path $PSScriptRoot -Parent
    $last = Read-MobileTestServerSelection $Root
    $defaultKey = if ($null -ne $last) { $last } else { 'JiayeTiming' }
    $entries = @(Get-MobileTestPresets $Root $Target)
    Write-Host ("新版移动测试 | {0}" -f $Target) -ForegroundColor Cyan
    Write-Host '先启动服务端再打开客户端，两端选择同一项。旧1-25使用9001；NEW第26/27项独立使用9007，二者不能同时占用该端口。'
    Write-Host '十三项试验技能请选择23–25，初次试打可选25；首次默认仍为8，请明确输入编号。22仅两项无伤害演示。'
    if ($null -ne $last) { Write-Host ("服务器上次明确选择：{0}（仅选择记录，不是运行状态）" -f $last) }
    Write-Host '快速定位：综合测试12；双人同步14–16；两图移动19；女角色装备20；双女互看21；屠魔＋无怖动作演示22；单主根试验战斗23；野外29人形怪单主根试验24；单个耐打目标25；专项1–11、13、17–18。旧编号和首次默认保持。'
    for ($i=0; $i -lt $entries.Count; $i++) {
        $heading = Get-MobileTestGroupHeading ($i+1)
        if ($heading) { Write-Host ("`n{0}" -f $heading) -ForegroundColor Cyan }
        $entry = $entries[$i]
        Write-Host ("{0}. {1} [{2}] / 固定能力 {3}" -f ($i+1),$entry.Label,$entry.Key,@($entry.Preset.EnabledSwitches).Count)
        Write-Host ("   {0}" -f $entry.Detail)
        Write-Host ("   save: {0}" -f $entry.Preset.SaveFolder)
    }
    Write-Host ''
    Write-Host 'NEW 配置世界（26；战斗试验27）' -ForegroundColor Cyan
    Write-Host '26. NEW configured world / 31 maps [ConfiguredWorld]'
    Write-Host '   已接入31图（29张原导航＋168/170 NEW点式道路）；配置目录189条（非实装总数）。未接入条目仅作当前资源集配置参考。独立9007端口和新档，不继承旧技能/存档。'
    Write-Host '   save: runtime/new-configured-world-road168-170-v1-save；只复用已有Godot路径，不要求旧Lua/pak。'
    Write-Host '27. NEW全31地图战斗与源动作＋地图1任务1201/1202/1203 [All31Combat]；独立9007与runtime/saves-new-world-all31-combat-v1。'
    Write-Host '   6088源允许战斗候选，9源受保护实体仅显示；临时HP/伤害/复活规则。1203仅显式地点确认，不执行原陪同战斗剧情。'
    Write-Host '28：NEW战斗＋源动作＋手动升级 [All31ManualMotion]；独立schema5新档，联合实测仅图1/2；非原GS成长，HP/技能不变。'
    Write-Host '旧存档不迁移、不合并。旧1-25继续使用原预设三项资源路径；第26项不修改旧选择记录。'
    while ($true) {
        try { $key = Resolve-MobileTestChoice (Read-Host ("输入编号，回车选 {0}，Q退出" -f $defaultKey)) $defaultKey; break }
        catch { Write-Host $_.Exception.Message -ForegroundColor Yellow }
    }
    if ($null -eq $key) { exit 0 }
    $global:LASTEXITCODE = 0
    $reuseClientBuild = $false
    if ($Target -ceq 'Client' -and $key -cin @('RemoteCombat','RemoteJiaye','RemoteFuhu','MultiCornerCrossMap','FemaleEquipmentTwoPlayer','BladeRootCombat','BladeRootField','BladeRootEndurance')) {
        Write-Host '需要两个不同账号/角色。现有容量为两人，每端一位已知远端；两端选择同一预设和服务器。'
        Write-Host '首次打开选 1，等构建/导入成功并进入游戏后，第二个窗口选 2。源码更新后请关闭两个客户端再重新构建。'
        while ($true) {
            try { $mode = Resolve-MobileRemoteClientBuildChoice (Read-Host '1 首客户端构建（默认） / 2 第二客户端复用 / Q退出'); break }
            catch { Write-Host $_.Exception.Message -ForegroundColor Yellow }
        }
        if ($null -eq $mode) { exit 0 }
        $reuseClientBuild = $mode -ceq 'Reuse'
    }
    Invoke-MobileTestPreset $Root $Target $key -ReuseClientBuild:$reuseClientBuild
    exit $LASTEXITCODE
} catch {
    Write-Host ("启动停止：{0}" -f $_.Exception.Message) -ForegroundColor Red
    exit 1
}
