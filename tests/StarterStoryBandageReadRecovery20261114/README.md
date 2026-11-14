# 合法绷带行囊回包修复：恢复后的新验证

生产改动仅为 `client/Business/StarterStoryEnvelope.cs` 的合法绷带物品分支。原文件 Git blob `52a2bed102a2b27669a43477b07b535ae7c480cb`，修复后 `2ffbb1999eb3b24d88dabce3b0bcf458dd8893ab`；SHA-256 `de70335d930fee97b14e7c4bd17f341353ac45c23b421d6c3abe5956df981aa2`。与重启前修复逐字节相同，不增加使用、穿戴、制作、仓库或叠加权限。

环境恢复为旧快照，重启前五份检查文件与日志已丢失。这五份 QA 是重新建立的证据，不是旧文件的冒名恢复。历史报告曾称完整 Client 类型编译通过；原日志当前不可读，本次没有重跑完整 Client，不将它计入本次结果。

## 本次实际检查

使用官方 .NET SDK 8.0.428 / runtime 8.0.34，下载 SHA-512 已按官方发布元数据核对。`RESULT.json` 记录实际 UTC、四阶段终态、输入未变与输出。第一次跑成功但 `/noconfig` 在响应文件中被忽略而产生 CS2023；随后把该参数移到命令行重跑，最终四阶段全部退出 0、编译无诊断。两次结果均保留。SDK 窗口结束后无 dotnet/csc 进程。

完整真实 StarterStoryEnvelope、StarterStoryProtocol、Journal/Quest283 receipt helper、FrameCodec 与相关 DTO 进入对照。WireJson、Versioned、Vec3、部分 DTO 与 AdventureEnvelope.Object 是从固定 `1fd4153d` 原源精确切片。仅未调用的 PlayerValid 与 source-world Target 构造为显式抛异常边界；不是成功假桩，不能据此声称完整世界、客户端或服务类型图编译。

同一个受控协议回包在旧代码拒绝、修复后通过，并保留物品实例及 inventory context；11 个非法变体继续拒绝；旧窝头、行囊护腕、已装备护腕继续通过。受控回包由真实 DTO 构建，不是从用户真实存档读取。没有运行 Store、Host、Main、服务入口、Godot 或编译后的游戏/API 产物。真实存档恢复、原生界面和联机验收均未做。

## 复现

`run.py --root <isolated-check-root> --dotnet <SDK8.0.428-dotnet>` 只启动隔离 envelope 检查程序。根目录需包含 `PINS.json` 所列相对源文件、`before/StarterStoryEnvelope.cs`、`candidate/client/Business/StarterStoryEnvelope.cs` 和 `qa/Checks.cs`；固定源来自上述 main 提交，工具不联网或启动应用。`sdk-ref/` 是 .NET 8.0.34 ref/net8.0 文件的归一化标签，不是源仓库路径。输入 SHA 见 PINS；只有本说明、Checks、run、PINS、RESULT 五份检查记录进入本批。
