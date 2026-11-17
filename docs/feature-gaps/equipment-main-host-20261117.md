# 装备确认、返回与背包重读：当前源码验收边界

核对日期：2026-11-17。此记录只描述当前仓库与现存回归入口，不把分离的 Host 测试和客户端组件检查合并成玩家端到端验收。

## 当前源码可复现检查

- `tests/TrainingEquipmentReturnCurrent` 当前源码组件回归通过 17 项，覆盖重复确认、transport outcome unknown、迟到回执、未知结果保持锁定、返回后的新背包读取，以及 session-lock 保护。
- `tests/TrainingEquipmentReturnHostTcpCurrent` 当前源码真实 loopback Host/TCP 回归通过 20 项，覆盖 Equip Prepare/Confirm、相同与新序号重放拒绝、同一 owner 背包重读及 revision/digest 一致。
- 这两个测试入口分别验证客户端状态组件和实际服务端 wire；前者不引用 `client/Jianxia2.Client.csproj`、`Main.tscn` 或 `NewConfiguredWorldMain`，后者驱动 Wire 而不运行 Godot Main。

## 当前 Main 与 live Host 尚未闭合

当前生产入口是 `client/Main.tscn` / `Main.cs` 中的 `NewConfiguredWorldMain`。现存装备按钮 UI fixture 固定于旧源码提交，使用 Main 摘录和合成回复；不能证明当前 Main 对当前 Host 的装备确认、明确返回及刷新流程。

本地缓存的 `client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll` 与对应 PDB 没有可核对源码身份清单；其时间早于当前 `main`，不能冒充当前程序集。现有云端 Godot 是普通 4.6.3，而不是 .NET/Mono 可执行文件。用户此前授权的官方 Godot 4.6.3 Mono ZIP 在 Library 中仍有匹配名称和 100,887,313 字节元数据，但此次合规下载流程在数据传输开始前返回 `hosted apps tools/list request failed: network`；没有下载字节或取得签名链接，也没有重试。

## 结论

本轮没有发现可由源码/测试证明的装备 UI 生产缺陷，没有修改未知结果锁。要闭合三阶段玩家流程，需要当前源码身份固定的 Client build、可持续运行的本地 schema22 Host/owner/token，以及可实际操作真实 `Main.tscn` 的 UI runner；现有两个通过的测试仍各自限于其声明范围。
