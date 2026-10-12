# 测试地图传送前置提示

状态：已通过当前组合的服务端、测试程序及客户端编译，52 项真实 Service/Store 暖冷回归通过。源码包含已通过的原技能 UI 与 GS24；本小包只更新下述旅行提示文件。当前 Git 提交仍待处理，本包可用于原项目恢复备份，不声明已发布到 main。

## 用户操作

在泉州 map100 的战斗测试员（76, 0, 79）菜单中，手动选择“提升到60级”和“学习所有门派技能（1级）”，两项完成后再选择“前往野外测试区”。两项先后次序均已经真实服务测试。菜单会显示当前等级、已学测试技能数量和缺少的步骤，并同步禁用尚不满足条件的传送项。

既有权威条件严格保持“等级等于60且已学技能数量大于0”。拒绝代码 combat_test_training_required 改为中文步骤提示。异常大于60级只提示保留存档并报告；补丁不自动训练、不删档、不迁移存档，不修改升级、技能包哈希或战斗/导航规则。

## 实际验证

- Host＋测试程序重新编译通过；Client 重新编译通过，均为0警告、0错误。
- 52 个有序断言全部通过：真实角色创建、两种手动训练顺序、未完成前置时权威拒绝且不改存档、已完成前置后的菜单、持久保存后重新打开 Store、技能哈希与原存档字节保持、重复学习无变更、实际传送后 map105。
- 测试使用生产 Service/Store、WireJson 和客户端纯文字帮助类。调用者授权/接触检查为测试委托；没有启动完整 BusinessServer/TCP，也未运行或截图显示该新菜单。61级案例只验证文字帮助类的异常提示。
- 实际新构建身份：69 对 PE/PDB、15 个项目、831 个 Compile 项、786 个手写源文档与1222个生成文档，共2008个物化 PDB 源；5份 Shared 实现副本一致。每项目 PDB 文档与 Compile 加物化生成源双向相等，实际产物在后继阶段保持不变。
- 最初一次租约预检因缺少 compositionSha256 拒绝，未启动 SDK、未建 run-001、未发业务请求。根补发准确租约后完成本次唯一 SDK 运行；初始记录保留。

## 最小复现

使用本项目既有官方 .NET 8 与 Godot 4.6.3 Mono 工具，先编译 tests/CombatTestTravelReadiness/CombatTestTravelReadiness.csproj，再编译 Client，Client 保持 BuildProjectReferences=false 使用同场新 Shared。运行生成的 Jianxia2.BusinessHost.Tests.dll，两个参数依次是完整仓库根和一个尚不存在的绝对输出目录。测试自行创建输出；不重复使用旧目录。将 result.json 交 tests/CombatTestTravelReadiness/validate_result.py，预期 EXPECTED_RESULT.json 中52标签的完整顺序。

本包4生产文件：CombatTestService.cs 菜单表达式、BusinessMain.CombatTest.cs 的3处提示文字、GameUi.CombatTestNpc.cs 状态/点击前置展示，以及新增 CombatTestTrainingPresentation.cs。原权威 Depart 与验证规则不变。实际身份及范围见 RESULT.json 与 SOURCE_IDENTITY.json。
