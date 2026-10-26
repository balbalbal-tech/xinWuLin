# NEW 独立世界：重连与资源失败恢复性复核

本入口仍是 **NEW 临时独立世界**；原 worlddb 仅为数据输入，**GS 原版 authority 未恢复**。本次不重跑 849 条旅行矩阵，不修改旧世界/旧存档规则。

## 两处确认的问题与最小修复

1. **启动资源修复后不能通过“重新连接”恢复。** 旧实现仅在 `_Ready` 读取 catalog/population；读取中途失败会留下空 hash / 不完整字段，重连不再读取。现在每次 Connect 先通过无状态纯托管 loader 读取一个完整快照，成功后一次发布；首次失败或文件后来修复均能重试。null map 数组或数组元素变为明确的输入错误。
2. **资源结构错误可越过接收异常边界，停留未确认的 roster。** 实际 MapLoader 使用 `JsonElement.GetProperty/GetInt32/this[int]` 等 API；缺字段、超范围整数、短数组分别可能抛出 `KeyNotFoundException` / `FormatException` / `IndexOutOfRangeException`。旧 dispatcher 策略未包含它们，Mount 失败后也不会发送本页 ACK。现在把这些有明确来源的异常及文件权限错误导向现有 Fail 路径，立即撤销连接和世界，再允许用户重连。未增加 UI 状态或吞掉任意异常；OOM、AccessViolation、NullReference、Overflow 均不在新增恢复策略中。

补丁仅为 `client/Business/New_ConfiguredWorldMain.cs` 与新增 `New_ConfiguredWorldClientInputs.cs`。基于 root Main SHA256 `5bb9813eaaf5587aa0ebb1576286384a681df5e3f8451a0a5681a7db9c70218d`，保留 header Theme 及同步退役世界节点的已有改动。Host、save、launcher 没有修改。

## 新的托管证据

- **客户端 31 次断言通过**：缺失/损坏/null catalog、缺失/损坏 population 修复后，实际 loader 重读成功并刷新当前 hash。真实 GameConnection + FrameCodec + Dispatcher 经内存 Stream 接收；原策略对三类实际 JSON API 错误全部逃逸并保留连接；补丁全部立即退役并清空下一页，之后换新 transport 可收包。不创建 token、不读写任何角色存档。
- **Host 7 类中断，71 次断言通过**：join 前 cancellation/EOF；roster 途中 cancellation/EOF；idle pending-read cancellation；移动途中 EOF；roster 写失败。使用真实 private Serve、生产 save 和内存 Stream，不开 listener。每个会话在测试的三秒等待限内结束；传输故障不误锁存储故障，位置仍在原生导航内，释放租约后冷重载一致。拒绝外来旧存档哨兵目录且不新增/修改文件。
- 上述计数是本次断言次数，不是独立玩法数量或全游戏覆盖。客户端原始失败是实际 dispatcher + 资源解析 API 的纯托管复现，**不是执行了 Godot MapLoader/真实 UI**。最终客户端编译及 Mono 场景实测由 root 单独完成。

## 安全和剩余边界

- 正常退出或断线：Host 在 finally 撤销 pending receive 和人口 owner，最后只提交当前 NEW 角色；客户端 ClearWorld/Fail 不写存档。启动器先指定 NEW profile，服务端完成资源预检才创建独立存储并监听；没有调用旧 GS 初始化或旧存档迁移。
- 客户端连接失败现有等待上限为八秒；服务端 join 期限十五秒，roster ACK 期限一百二十秒。新增异常分流避免已知结构错误白等 roster 期限；没有改变这些协议期限。
- 没有执行 Windows PowerShell 启动器、OS 信号/强杀、Godot Quit、GPU/渲染/UI、真实 TCP 或原版玩法验收。
- **任意断电自动恢复不在保证中**：若在 atomic 临时文件建立后、rename 前强杀，`.tmp-*` 残留会被严格目录白名单安全拒绝；首次建档在 marker 提交前中断也可能被拒绝。当前策略宁可要求定向恢复，也不猜测/覆盖已有数据。本次未扩大存储清理权限或改变规则。

## 本次工作区复现

在保留本次验证目录和已核验依赖的工作区执行（不启动网络 listener）：

```bash
source cumulative-compile-20261025/env.sh
dotnet run --project configured-world-recovery-review-20261026/check/RecoveryCheck.csproj -c Release -- "$PWD"
dotnet run --project configured-world-recovery-review-20261026/host-check/HostRecovery.csproj -c Release -- "$PWD"
```

测试只在自己新建的临时目录写 fixture，finally 删除它们；交付证据不含 token、角色存档、bin/obj 或 SDK/cache。`test-sources/` 保存本次已执行测试的原样源码/project 文本；源测试文件及输入摘要也记录于 lane manifest，非声明这些 scratch 相对路径是发布后仓库工具命令。
