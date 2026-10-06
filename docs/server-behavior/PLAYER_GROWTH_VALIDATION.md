# 手动成长86→87：运行与验收

本片实际完成一次86→87成长：扣除原表经验477,764,379，实有潜能增加11，保留余经验，下一门槛554,206,680。角色等级、战斗观察等级、经验、潜能和派生档案由同一存档持有。当前HP保持，不借升级复活或自动连续升级。

属性增量、天命效果映射、毒伤过滤、任务字节解释和计时调度属于明确NEW规则，见[策略与原值替换计划](PLAYER_GROWTH_PLAN.md)。这不是完整原生LevelUp、全部职业／等级、潜能分配或原成长界面的完成声明。

## 使用

在已有生命周期、世界战斗和原普通经验模式上增加：

```sh
--player-growth-data server-business/ModernLua/data/player-growth
```

需同时提供既有 `--wanted-lifecycle-data`、`--wanted-combat-config`、`--wanted-death-data`、`--wanted-experience-data`、地图及业务来源。正常通缉令路线还需已验收的 `--wanted-warrant-data` 和真实已知VIP事实；不会因为启用成长就授予VIP。恢复功能继续单独使用 `--wanted-recovery`。

原有角色的潜能／禁止升级状态、所需任务值、PK和NEW装备／读书上下文未知时不自动填值。停服且持有独占存档锁后，可使用 `--import-player-growth TRUSTED.json`，配合成长来源、经验来源、生命周期和地图参数，导入明确事实及声明的NEW策略。格式是 `TrustedPlayerGrowthImport`，见[公开结构](../../server-business/Online/PlayerGrowth/PlayerGrowthModels.cs)及[隔离夹具示例](../../tests/PlayerGrowthHost/GrowthFixture.cs)。夹具的37点潜能、任务值、VIP、增量和初始经验不是生产默认值。

运行 `server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll` 时直接传这些参数；从默认 `server/Jianxia2.Server.dll` 进入业务模式时另加 `--business-runtime`。默认demo保持原入口。含成长记录的存档必须继续配置成长运行时，省略会在监听前拒绝启动。

原有native库没有本片固定入口，不能混用。使用已核验的官方Lua5.5.1源码在新的工作目录构建：

```sh
python3 tools/modern_lua_business/build_native.py \
  --archive /approved/lua-5.5.1.tar.gz --output /fresh/growth-native
dotnet build server-business/Online/Jianxia2.BusinessHost.csproj \
  --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
```

设置 `LD_LIBRARY_PATH=/fresh/growth-native` 后启动宿主。构建器验证官方归档SHA256并保留Lua许可，不安装系统级库。此阶段已验证Linux x64、.NET8.0.425和Godot.NET4.6.3；没有新增Windows/macOS原生构建验收。

## 已执行的独立证据

| 范围 | 最终结果 |
|---|---:|
| 固定源码／保护桥 | 12组，396断言 |
| C ABI ASan+UBSan | 7,014断言；LeakSanitizer未启用 |
| 权威、导入、状态与容量 | 162断言 |
| 实际TCP | 30场景，312断言 |
| 实际宿主→生产Godot控制器 | 7模式，392断言 |
| 升级→原通缉令真实旅行组合 | TCP60、Godot95断言 |
| 最终客户端消息／导航 | 8套，1,483断言 |
| 成长关闭时的旧功能兼容 | 108场景，2,654断言 |

源码、宿主、客户端及默认服务器最终构建均通过。真实宿主、现代Lua和游戏存储实际运行；原GS可执行文件未运行。四个基础／组合运行清单的生产源、native与地图摘要并集为196项，凡重复记录的项均一致；其中157项在四份清单中均存在。

主要入口：

- [来源和native证据](../../tests/PlayerGrowthSource/results/source-report-r1.json)、[sanitizers](../../tests/PlayerGrowthSource/results/sanitizer-report.json)
- [最终权威边界](../../tests/PlayerGrowthAuthority/results/report-r5.json)、[旧功能兼容](../../tests/PlayerGrowthAuthority/results/compatibility-final-20261006/verification.json)
- [大型报告无损压缩映射](../../tests/PlayerGrowthHost/results/PACKAGING_INDEX.json)
- [实际TCP／Godot分组与精确指纹](../../tests/PlayerGrowthHost/results/growth-live-evidence.json)、[详细验收限定](../../tests/PlayerGrowthHost/results/VALIDATION.md)
- [最终客户端闭包](../../client/QA/player-growth-final-results-20261006/PlayerGrowthClientValidationHashes.json)、[客户端验收说明](../../client/QA/PlayerGrowthClientAcceptance.md)

基础30场景与7模式的后续击杀使用明确的可信宿主到达夹具；它们证明实际等级87的死亡脚本给90,828经验。新增组合例进一步用源脚本实际获得的通缉令、真实VIP菜单和不透明选项，验证NewWorld先持久化87级与原行坐标+3，随后SetFightState，再真实到达／战斗／奖励及新进程认证读盘。该组合明确没有测试到达注入。VIP值仍是隔离测试的已知观察，没有未知权益补授。

基础案例的QA程序早于新增组合，二者测试DLL不同；生产代码、native和地图相同。最后的8套客户端回归使用与成功组合相同的最终客户端DLL。原报告与指纹分别保留，不把不同程序版本合称一次运行。

## 失败、容量与后续状态

测试覆盖精确／余量／不足经验、禁止／未知状态、五个版本栅栏、角色归属、重复请求、真实战斗及倒地拒绝、9个升级和4个计时源写入前缀、独立进程认证重开。存储失败保留已发生的真实前缀；已经持久预留的源调用中断后不盲目重放。完成步骤补存成功只清除该次临时保存错误，不重复潜能或回调效果。

成长1MiB、战斗3MiB和共享8MiB各自保护未完成操作的预留空间。实际有效快照的边界测试证明：额外导入被拒绝时内存／磁盘不变，原来已接受的计时／刷新仍有空间完成。没有把只看当前字节数当成未来写入保障。

混合存档中的旧通缉／交付保存失败会先补存已有快照，随后计时器继续；不会卡死其它角色，也不重跑旧源调用。保存仍失败时读取可显示真实未保存状态，但不能顺带启动新的死亡源调用。玩家离开成长页后异步恢复的升级仍推送实际角色和战斗数据；旧攻击／对话／动画上下文撤销，重新进入获取87级和新属性。

计时器评估保留的导入NEW行为／装备上下文，不能称原GS行为的实时读取。当前战斗仍只有物理调度，毒抗验证是实际有归属的类型过滤接口，完整毒技能／持续伤害／装备读书进度仍待实现。本片Godot为headless脚本验证；未新增原UI素材恢复、人工鼠键／布局或成长录像验收。
