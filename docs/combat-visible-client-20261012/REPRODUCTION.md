# 组件复现入口

实际工具版本：.NET SDK 8.0.425；Godot 4.6.3 stable mono official。从包含本次补丁与原资源的仓库根执行。Client 构建需要该 Godot 发行包的 GodotSharp/Tools/nupkgs 本地源；不要把旧 DLL 当新源码的编译结果。

## 编译与纯测试

- Host 项目：server-business/Online/Jianxia2.BusinessHost.csproj。
- Client 项目：client/Jianxia2.Client.csproj。
- 装备纯项目：tests/EquipmentAppearance/EquipmentAppearance.csproj，预期有序 40 项。
- 回执纯项目：tests/CombatTestVisualReceipts/CombatTestVisualReceipts.Tests.csproj，预期 131 项；运行参数必须传 `--repository-root <仓库绝对路径>`，其 PDB 检查会读取实际对应源码。

构建 Debug 后用 `dotnet <测试项目输出 DLL>` 执行纯测试。构建、运行日志及结果应独立保留；本报告计数来自已执行的原有序检查，不是仅从源码推算。

## 同一 Client DLL 的引擎节点测试

1. 选择尚不存在的绝对输出目录，不提前创建（由 probe 负责创建），设置 `JIANXIA_COMBAT_VISIBLE_LOOP_OUTPUT` 指向它，同时设置 `JIANXIA_COMBAT_VISIBLE_LOOP_CAPTURE_PIXELS=0`。
2. 执行 `godot --headless --path <仓库>/client --audio-driver Dummy res://QA/CombatVisibleLoopProbe.tscn`。预期自然退出 0、41 个有序 PASS 和 result.json；其 frames 应为空。
3. 清除上述测试环境变量。执行 `godot --headless --path <仓库>/client --audio-driver Dummy res://QA/EquipmentAppearanceSceneProbe.tscn`。预期自然退出 0，stdout 的 EQUIPMENT_APPEARANCE_PASS 含有序 47 项；第二次切回刀的重复标签必须按顺序保留。

本次实际执行使用独立运行副本，源、资源、全部 DLL/PDB 和 Shared 副本均在运行前后比对；没有再次编译。生产回执、模型、动作与装备代码均由同一已核 Client DLL 提供。

## 图像与联机验收仍待进行

在允许正常图形显示的环境中，另行运行截图场并检查真实像素。当前沙箱拒绝 AF_UNIX 是已确认的环境限制，不修改安全设置或改用其他传输方式规避。节点通过不等于截图通过。

真实 Host／NPC／玩家输入验收需单独场次。此前仅检查代理伤害且要求一般技能不产生任何视觉反馈的旧测试断言与本次修复不兼容，不能未经更新便拿旧通过结论代替。
