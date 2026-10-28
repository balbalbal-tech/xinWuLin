# NEW 源任务 Talk → Kill 验收记录

## 功能边界

这是新的、默认关闭的四任务测试模式：职业2的1204→1205、职业3的1207→1208。Talk前置必须在同一角色、同一持久根中真实完成；原任务配置为Talk70经验、Kill指定1087×3后显式提交200经验。不能跳过前置或由客户端上报击杀计数。

当前验收范围是地图1的普通源怪与实际源NPC，使用原源spawn13349、13354、15361，位置未移动；不可达13176不计入成功。普通怪HP100/每次伤害25/冷却750ms属于明确的NEW规则，不宣称已恢复原GS战斗AI，也不代表FieldV4、全地图、全部NPC任务均已完成。

必须新建测试人物/使用独立新存档，不提供旧档迁移、兼容或重标。发布的两职业creation模板保持`enabled:false`；操作者须另复制一份并明确将副本`enabled`改成JSON布尔值`true`，仅Server引用该副本，不是默认启用。不要手改旧存档profile以绕过隔离。

## 已验证证据

| 层级 | 结果 | 证明范围 |
|---|---|---|
| 真实Host TCP | 51 PASS，两职业 | 同根Talk页ACK→70、3个持久死亡→Kill提交200一次、进程重开仍270 |
| 实际Main客户端 | 两职业各211项，外层16项PASS | 真实NPC点击/源菜单、原生路线、12次普通攻击、3个死亡、显式提交；累计270、手动升阶花10后可用260，关闭并重开NPC任务界面核验（不是Main进程重启） |
| Portable协议测试 | 32 PASS | 请求/回复roundtrip、严格JSON与重复/未知字段拒绝、scope/root形状、非法CreditDeath/Talk动作拒绝、预算/奖励ACK形状 |

Main最终一代的测试HostWrapper runtimeconfig单独设置`System.GC.HeapHardLimit=1610612736`（1.5GiB）；原2GiB Host RSS守卫没有修改。该设置仅限制managed heap，不是RSS上限；Godot GC未改，该设置不在生产BAT/产品中。r5外层观察的Host RSS峰为1,429,721,088B；短测试不代表生产内存问题已修复、泄漏已定位或无泄漏。Main没有进行进程冷重启，进程重开仍270属于上行独立raw TCP51证据。

Main最终一代运行190.646秒，watchdog无故障；前后输入pins一致，进程及串行锁已释放。环境是Linux headless实际Main，不是Windows/GPU/全屏交互实机结论。Windows仍需要用户独立测试。

失败历史保留：Main r1在NPC picker遮挡后中止；r2因审查标签契约在创建project前冷拒绝；r3 career2玩法已到270/260但缺5项菜单textclip检查，外层整体失败；r4触发Host RSS限制。没有删除这些失败或把它们拼成双职业成功。最终r5完整独立运行通过。

七条Kill来源前言只预览，不发送Talk ACK、不计击杀；关闭窗口不取消已持久化任务。

## 复现最小协议测试

安装.NET8 SDK及net8.0 targeting pack，在仓库根运行：

```text
dotnet restore tests/ConfiguredKillProtocol.Tests/ConfiguredKillProtocol.Tests.csproj --configfile tests/ConfiguredKillProtocol.Tests/NuGet.Config
dotnet run --project tests/ConfiguredKillProtocol.Tests/ConfiguredKillProtocol.Tests.csproj --no-restore
```

没有PackageReference，NuGet源清空；直接编译仓库当前`shared/New_ConfiguredKillTaskProtocol.cs`，不需要游戏资源或私有工作区。此测试不是完整Store/Host/Main回归替代品，Accept/Submit roundtrip也不代表真实授权。原源资产缺失时不能宣称完整运行闭包已复现。

## 已有两BAT的显式新人物入口（未Windows实机执行）


无参数的两BAT仍是泉州地图25出生与31图入口；本Kill模式仅显式独立普通地图1。不要叠加FieldAi/PlayerHealth等其它模式。

在仓库根目录使用已有两个BAT；它们已带 `-All31Combat -All31SourceMotion -ManualLevel`，不要重复添加。以下选项已核对 `scripts/Start-ConfiguredWorld.ps1` 的实际参数，**不表示Windows实机通过**。

1. 选职业2或3，复制对应 `config/new-configured-world/talk-kill-fresh-career2.new.v1.json` / `talk-kill-fresh-career3.new.v1.json` 到自己的配置副本。发布模板保持 `enabled:false`；只将副本的 `enabled` 改成JSON布尔值 `true`，保留其余字段。示例副本名为 `runtime/kill-creation-career2.enabled.json`。
2. 两端指定同一**全新独立** `-SaveDirectory`。不能使用旧Talk-only/Blade/普通存档；不迁移、不重标旧profile。默认端口9007，若改端口两端必须一致。
3. 先Server，确认listening后再Client。**只有Server带GenericCreation**。

```powershell
.\server.bat -KillTask -SaveDirectory runtime/saves-kill-career2-new `
  -GenericDeployment config/new-configured-world/talk-kill-source-deployment.v1.json `
  -GenericDialogue config/new-configured-world/talk-family-source-dialogue.v1.json `
  -KillSource config/new-configured-world/talk-kill-source-dialogue.v1.json `
  -GenericCreation runtime/kill-creation-career2.enabled.json
```

```powershell
.\client.bat -KillTask -SaveDirectory runtime/saves-kill-career2-new `
  -GenericDeployment config/new-configured-world/talk-kill-source-deployment.v1.json `
  -GenericDialogue config/new-configured-world/talk-family-source-dialogue.v1.json `
  -KillSource config/new-configured-world/talk-kill-source-dialogue.v1.json
```

职业3改用career3模板副本和另一个新存档目录，其余参数不变。不要叠加FieldAi/PlayerHealth等其他opt-in模式。测试GC预算只存在云端验收Wrapper，不自动写入用户Server/Client。

## 固定输入身份

- 四任务raw输入SHA256：`bc3dd4efbe16aa1e9411dd7e1c5491e0adff6f8affe6dcf8ef2473bb73669913`
- 规范化执行deployment：`8211f8ce9ce0beb1349ad68b17721eaa252a72b30dfeb4b2dfa7e913ede3d165`
- 整体绑定：`1d8485d0c6335f64484a2547c96a2a44e8fb220057d4c82a3c9cbc3224a860f1`
- Talk子绑定：`034e6423e17dd06eb3f044d09b91c8acdadef73108f8c99ac96265014fcd7b65`

raw hash、完整deployment身份、Talk投影身份各不相同，不能互相替换。两种能力共享完整四任务Store部署，不过滤掉Kill前置。

完整冷编译图：Client1233源/167引用/7资源（保留两个Actor停步修复）、Shared208源/9资源、Host777源/85引用/58资源。Client原7个Godot生成器：2220输出不变、3个Main变更、5个KillView新增；0错误/0警告，5条原有info。

被验收二进制SHA256：Client`cf8ad8cab1764d4e3082e33e9839d4b265b299ff88beb44111ee66a19f8ce3a3`、Host`4381c524ab7e9e78d1cea63086fd46c231c2c645e06182eb8d2e64fd138ff713`、Shared`6c95ffaae55b3e9d344e2ef1d325fe997f2c4f940d9752db753ff62fe4d446ba`、Core`5130761ea25a4bf1222b2beb4d421ca10d122ea1309a7f8218cbb224a6c62303`、Store`47438245d9f6c382f36b8b038a6bbfe492abeeed6f157c15d3425974383b9ba3`。它们记录本次证据对象，并非要求用户重新编译必须字节相同。

## 明确延期、不在本次功能内

- Tracker55：独立只读任务追踪组件及真实clone Store测试已通过，但未接入当前Host/HUD，打怪后的任务展示仍按当前实际界面交互刷新。
- Guide108：1206/1209仅FakeBackend纯组件，尚无真实Store/Host接线或原GS完成逻辑证明；不在当前四任务发布中。

历史云端运行目录若归档了可再生应用DLL副本，重放前必须依归档receipt/恢复脚本恢复精确SHA文件；保留的结果不是再次运行证明。源文件/完整资源缺失时不能声称完整回归已复现。
