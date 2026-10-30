# 普通动态位置与追击 schema11：本轮验收范围

基线：`ff8e5df0cc2e0532917d6a4703a1d9063bb6ff54`。本轮从固定提交重新恢复源码，
并重新编译、运行组件测试；历史会话和旧日志不作为本轮通过证据。

## 已实际通过

| 范围 | 当前结果 |
|---|---|
| 完整组合 BusinessHost | 编译成功，0 warning / 0 error；最终组合编译 24.34 秒 |
| 完整组合 Godot .NET Client | 编译成功，0 warning / 0 error |
| 普通追击策略与 63057 协议 | 真实 Shared 项目，76 项通过 |
| 客户端普通 pose 状态机 | 真实 Shared 项目 + 当前客户端源，34 项通过 |
| 普通动态 pose Store | 59 项通过，包含动态位置命中、geometry race、复活刷新、冷恢复、注入提交故障，以及重算哈希后的错误命中位置/版本拒绝 |
| 普通玩家生命回归 | 50 项通过 |
| All31 战斗核心回归 | 109 cases / 715 assertions 通过 |
| 真实普通 Host TCP / 原生导航 | 第二次运行 21 项全通过，8.52 秒；map27 / entity100025095 |
| 成功 TCP 根独立只读审计 | 22 个根 / 11 次 pose-only / 2 次怪物伤害 / 2 次地图进入；SHA 链、固定源行、命中与前根 pose 一致性均通过 |

完整组合输入按 SHA-256 冻结。Store 最终修改与组合编译使用的输入已逐项比对一致。

新增可运行边界测试：

```sh
dotnet run --project tests/OrdinaryPoseServerBoundary/OrdinaryPoseServerBoundary.csproj
dotnet run --project tests/OrdinaryMonsterPoseStoreSmoke/OrdinaryMonsterPoseStoreSmoke.csproj -- /absolute/repository-root /absolute/new-test-output-directory
dotnet run --project tests/OrdinaryPoseHostWireSmoke/OrdinaryPoseHostWireSmoke.csproj -- /absolute/repository-root /absolute/nonexistent-test-save
```

具体 Store 测试参数及运行要求见该测试目录 README。测试必须使用单独新目录，
不能指向玩家存档；旧 schema10/更早存档不迁移、不删除、不重置。

## 真实 TCP 复核范围

恢复并逐文件验证完整导航输入后，实际 Host TCP 测试第二次运行全通过 21 项。
真实 31 图 catalog 保持不变；测试选择原生地图27 / 来源实体100025095，不走 Field 控制器。
通过逐页 roster ACK、63057 全量、移动命令后的同 world revision 重绑、当前 pose 命中、
0.4 米追击增量、玩家处于旧 spawn 攻击距离之外时的动态位置反击25伤害、过期 pose 拒绝、
1.2 米停步、再次击中移动后的目标，以及重连新 epoch / source idle / 双方 HP 不回血。
实际耗时 8.52 秒，进程组峰值 RSS 548,564 KiB。

首跑在九个检查之后因测试 harness 对正在重建的多页 health 字典直接索引导致
`KeyNotFoundException`；这是测试观察器缺少部分页保护，未判为业务通过。
修正观察器后使用另一个全新根重跑通过；生产 Host/Session/Store/Client 源码未因此修改。
成功运行仅使用公开 Host API、实际 Store/Core、真实 TCP 和原生导航数据，不经过 CLI 的
客户端 mesh/texture 完整性检查，因此不将它写成 CLI/完整场景启动通过。

## 尚未建立的结论

- 尚未实际验收普通怪在 Godot 场景中的移动、受击/死亡动画、拾取与选中交互。
- 尚未执行 Windows 两 BAT / PowerShell 实机启动、APK 或移动设备验证。
- 不声称全部 31 图玩法或原版 GS AI、数值、寻路、原始存档语义恢复。
- 不执行原 GS 程序或 APK。本轮编译与组件测试使用重建 C# 实现。

## 发布内容与临时规则

同一普通角色 aggregate 新增 active-map sparse pose；命中和近身反击都读取它，
不会改写源怪物身份或把 spawn 当动态命中位置。63057 支持完整/增量发布、严格根/生命/版本绑定。
启动仍只有 `server.bat` 和 `client.bat`，普通默认目录换为
`runtime/saves-new-world-ordinary-pose-schema11-v1`，仅新人物。

追击为明确 NEW：受到有效非致死打击后，每 200 毫秒最多一个 0.4 米直线导航候选步，
1.2 米停步、12 米出生点范围；堵路/越界原地停并退追，不回血、不瞬移。
重连/切图的新地图轮次将怪物位置重置到来源出生点并停止追击，但保留当前 HP/生命代次；
不续跑离线 AI，不启用 Field 地图/白名单。

实现与协议细节见 [普通动态位置与追击](../NEW-ordinary-durable-pose-chase.md)。
