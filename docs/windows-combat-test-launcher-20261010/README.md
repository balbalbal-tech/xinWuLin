# Windows 显式战斗测试启动入口

## 当前可做什么

`scripts/Run-BusinessServer.ps1` 新增 `-EnableCombatTest`。省略它仍是普通模式；不会出现测试 NPC，也不会自动升级、学习、发物品或传送。显式开启后，仍需在客户端逐项点击 NPC 菜单。

本说明更新至 `0a6eeee413ff868020675f31851395db844a8dc9`；启动脚本及其依赖的前像与此前验证基线相同。该客户端已接入 NPC 五项入口：提升到 60 级、学习所有门派技能（1 级）、领取测试装备、补满测试药品、前往野外测试区 GS105 / Unity10008。此前四项版本曾禁用第五项；请同时更新客户端与服务端，不要通过修改存档、伪造 RPC 或绕过校验强行启用。已发布的 [C1 联机验收](../CombatTestC1Live/README.md) 在 Linux 无头环境通过 174 项真实控件/控制器/TCP 检查，覆盖五项菜单、野外就绪、一次 GS78 代理施法与返城；这份 C1 验收未包含背包装备/用药，也不代表 Windows 实际画面或音效已经验收。

截至本次文档更新，[C2 独立联机验收与停机读盘](../combat-test-client-c2-items-20261010/live/README.md) 已通过 278 项真实检查，覆盖背包/提示控件、手套换装、恢复原剑、一次服药及正常停机后的持久记录核对。此为 C2 独立构建的结果；FX 与 C2 合成版本正在以新构建产物另行验收，尚未认定全部通过。C1、C2 与本次 Linux PowerShell mock 证据各有范围，均不能代替真实 Windows OS、实际画面和音效验收。

“全部技能”指原 GS 表中 Faction 为正的 1,245 行，均学习为 1 级，不是所有技能都可完整施放。服务端仅对 136 项提供临时单目标代理执行，其余 1,109 项只学习；本入口不承诺完整原版技能机制、战斗特效或 Windows 野外体验。装备发放为 19 件测试装备，三类药品各补到 990。临时规则和原版差异见 [服务端说明](../combat-test-server-20261010/README.md)。

## 1. 更新并保留普通存档

在 Windows x64 PowerShell 中进入自己的仓库，正常 pull。本入口需要 .NET 8 SDK、x64 Python、已验证的 `maps_s.pak` 和 Windows x64 `business_lua.dll`。客户端沿用 Godot 4.6.3 .NET / mono x64。不要将 Linux `.so` 改名当作 DLL。

```powershell
Set-Location D:\xinWuLin
git pull --ff-only
Select-String -Path .\scripts\Run-BusinessServer.ps1 -Pattern 'switch.*EnableCombatTest'
```

若最后一条没有输出，当前 checkout 还没有这个入口；先核对 pull 结果，不要把开关传给旧脚本。保留已有普通存档目录及其标记，不迁移、不改标记、不复制普通角色到测试目录。只在单独的测试目录注册本地测试账号，不使用真实账号或密码。

## 2. 用全新的测试目录启动服务端

以下交互读取之前已验证的资源路径，不猜测你机器上的资源位置。粘贴路径时无需额外包引号。`$TestSave` 使用唯一的新目录，且位于仓库外；不要预先创建它。

```powershell
Set-Location D:\xinWuLin
$Maps = Read-Host '已验证 maps_s.pak 的完整路径'
$Native = Read-Host '已验证 business_lua.dll 的完整路径'
$TestSave = Join-Path 'D:\xinWuLin-playtests' ('combat-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8))
.\scripts\Run-BusinessServer.ps1 -Maps $Maps -NativeLibrary $Native -SaveDirectory $TestSave -Port 9001 -EnableCombatTest
```

脚本会先验证隔离存档模式，再沿用 x64/native ABI 检查、所需资源检查、端口探测和项目构建。测试模式额外传入真实 Host 参数 `--enable-combat-test`、`--combat-test-map-data`、`--combat-test-item-data`。资源原字节、物品表、规则和历史绑定仍由服务端校验，启动脚本不跳过它们。

检查控制台：

- `Combat test enabled: True` 与 `Playtest mode: combat-test`
- `Local playtest save:` 后显示刚选的新测试目录，记下这个路径
- NPC 提示：`combat-test-npc, Quanzhou (76, 0, 79), model npc_10094`
- 最终真正出现 `business-ui listening 127.0.0.1:9001`，再启动客户端。单独看到“Wait for …”只是等待提示，不能当作监听成功

如果 9001 已被占用，先确认是不是此前的普通服务端。在其原控制台按 Ctrl+C 停止，或本次给服务端和客户端都换成相同的空闲端口，例如 9002。脚本不会杀掉别的进程。

## 3. 启动客户端，找到战斗测试员

保持服务端窗口打开，在第二个 Windows x64 PowerShell 窗口运行：

```powershell
Set-Location D:\xinWuLin
$Godot = Read-Host 'Godot 4.6.3 .NET mono x64 可执行文件的完整路径'
.\scripts\Run-BusinessClient.ps1 -Godot $Godot -Port 9001
```

在这个独立服务端中新建本地测试账号和新角色，进入泉州。不要先做普通主线、手动升级或其他普通进度；测试授予要求新的隔离角色档案。

验收检查表：

1. 地图为泉州：GS100 / Unity10025。找名字“战斗测试员”的 NPC，模型 `npc_10094`，呈现坐标 `(76, 0, 79)`。这是新加的测试摆放位置，不是声称原版就有该 NPC。坐标供定位和日志核对，不要求客户端必须有坐标输入框。
2. 走近或点击 NPC，等角色停稳、地图与存档状态同步后打开菜单。远离、移动中、未 Ready 或存档未确认时操作可能被拒绝，这是保护逻辑。
3. 点击“提升到60级”，等“测试操作已确认 · 已保存”；再核对角色等级。每次独立操作都等确认后再点下一项。
4. 点击“学习所有门派技能（1级）”，等保存确认。已学后该操作不应重复授予；当前 C1 已核对 1,245 项、26 个服务端分页以及技能面板选择/绑定 GS78 1 级；其他技能机制与视觉不由本启动脚本保证。
5. 点击“领取测试装备”和“补满测试药品”，分别等保存确认；查看背包。领取不等于已经装备。C2 独立验收已覆盖实际换装、服药与停机读盘；请按当前合成版本的单独验收结果判断 FX 与 C2 整体兼容性。
6. 更新后的第五项“前往野外测试区”在角色与地图状态就绪后可用；进入泉州府西并等待原地图 Ready 后，才检查五类怪物与技能面板。已发布 C1 覆盖一次 GS78 代理伤害、资源扣除与测试返城；该份 C1 报告未包含背包装备/用药，相关独立 C2 证据见上文。Windows 实际画面、音效、完整技能视觉以及断线/冷重连分支仍未由这些结果证明。若第五项仍禁用，先确认客户端是否仍为旧版本、地图资源是否完整以及就绪状态，不要绕过门控。

如果看不到 NPC，先核对服务端 `True`、正确端口、新测试存档与新建角色，以及客户端确实从同一次更新的仓库重建。`Run-Server.ps1` / 旧服务端入口并不会因为存在测试文件就自动启用此模式。

## 4. 正确停止、恢复与切回普通模式

先退出客户端，在服务端原窗口按 Ctrl+C 正常停止。恢复相同测试档必须使用相同目录，且再次显式启用：

```powershell
# 同一 PowerShell 窗口仍保留前面设置的 $Maps / $Native / $TestSave。
# 若已换窗口，重新赋值为之前记录的实际路径，不生成一个新目录来做 Resume。
.\scripts\Run-BusinessServer.ps1 -Maps $Maps -NativeLibrary $Native -SaveDirectory $TestSave -Port 9001 -Resume -EnableCombatTest
```

模式保护：

- 新目录写入 `windows-business-playtest-v2` 启动标记，绑定 `ordinary` 或 `combat-test`
- 测试目录缺少 `-EnableCombatTest`、普通目录带上此开关，均拒绝恢复
- 旧脚本的 `windows-business-playtest-v1` 标记仅兼容普通 `-Resume`，不会被自动迁移或重新标记为测试
- 已存在目录不带 `-Resume`、缺少/损坏/陌生标记、对不存在目录使用 `-Resume`，均拒绝
- 构建过程中突然出现同名目录也拒绝，不会把它当作新测试目录接管
- 启动标记不能替代服务端存档校验。服务端还会拒绝混用普通历史、漏开测试模式、规则摘要不匹配及不兼容的旧测试历史

切回普通模式时，用你原来的普通存档目录和原来的启动参数，去掉 `-EnableCombatTest`；已有目录保留 `-Resume`。不要把 `$TestSave` 当作普通存档启动。不要编辑 `business-world.json` 或启动标记来“修复”模式错误；需要新测试时直接选择另一个不存在的新目录。

## 5. 验证范围与可复现脚本测试

已核对固定 main 的 Git 原字节、实际 Host 参数、服务器隔离 guard、NPC 名称/位置及最新客户端地图接线。云端仅在独立目录局部安装微软官方 PowerShell 7.6.6；使用微软公布的 2025 公钥验证 Debian 13 Release 签名，再逐级核对 Packages.gz 与软件包 SHA256。未注册系统软件源、未提升系统权限。下述行为测试已在 Linux pwsh 7.6.6 中通过 106 项断言；真实 Windows OS、Windows PowerShell 5.1 和完整游戏启动仍未实测。

仓库附带不依赖 Pester 的行为测试。它将原启动脚本逐字复制到一次性临时目录，在真正的 PowerShell 解释器中执行，模拟所有 dotnet/Python 调用，只使用伪资源与伪存档；不会构建、不运行 Host/Godot、不加载 native DLL、不接触已有游戏存档。模拟 OS/RID 检查不代表 Windows 实测。

```powershell
Set-Location D:\xinWuLin
$Report = Join-Path $env:TEMP ('business-launcher-' + [Guid]::NewGuid().ToString('N') + '.json')
.\scripts\Test-BusinessServerLauncher.ps1 -ReportPath $Report
```

测试覆盖默认普通模式不转发测试参数、显式测试参数与带空格路径、v1/v2 同模式恢复与跨模式拒绝、原存档/标记字节不变、资源缺失、构建/ABI 探测失败、启动期间目录出现、原少林/任务 283 参数及环境恢复。报告明确区分模拟脚本行为与真实游戏启动。真实 Windows 验收仍需完成第 2–4 节；Linux C1 结果与本次 Linux PowerShell mock 结果应分别阅读，不能相互替代或当作 Windows 端到端通过。
