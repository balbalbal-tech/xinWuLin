# 被动 1228：双容量纯合同测试

本目录是已经实际运行的独立纯测试包。2026-10-11 的 68 个 C# 用例与四个执行阶段全部通过；编译 0 警告、0 错误。10 个手写源码和 3 个生成源码的 PE/PDB 关联、前后文件身份一致。详见 `ACTUAL_RESULT.json` 与 `SOURCE_IDENTITY.json`。

## 范围

- 3 个新的纯模块分别实现显式 CapacityClose/会话续接/唯一返城合同、真实序列化字节及尾部上界、绑定完整快照的计量票据。
- 6 个原纯模块按实测原字节放入 `reference/`，用于原状态/回放/算术依赖；测试程序是第 10 个 C# 文件。
- 所有独立来源都是明确标记、预先冻结的合成测试数据。测试没有启动 Host、Godot 或客户端，没有实现真实 Saved 来源 provider、落盘事务或地图 105 接线。
- 原 69 项设计计划与 68 个运行标签是不同集合。设计范围含 36 项纯组件、19 项部分纯验证、14 项待 Host 集成，不能把纯测试成功视作整项玩法完成。

新格式提案显式使用 storage3/runtime-v3。它仍位于独立测试目录，未加入 Online 默认编译范围，也没有修改 Shared/Client 能力常量。旧实验 v2 与旧客户端 450/62 的历史结果不能作为新版本接线的通过证据。

## 已验证的纯边界

- 原普通条目上限 252、总上限 256，同时保留 Journal 256 KiB、Window 512 KiB、Source 768 KiB、整盘 4 MiB。没有抬高持久化预算。
- 每 owner 的 Stop、Close、唯一 return 与固定最新 session 槽均计入尾部预算；整盘计入所有 owner 份额、全局计数字宽增长以及独立原返城义务。
- Close 保持真实 Online 状态，并关闭被动。移动中的安全 Stop 使用该 owner 已保存的帧，Close 使用实际待接纳边界；不生成治疗或虚构离线。
- 独立来源的 CommitRevision 表示当前完整 Saved 快照的全局提交号，AcceptedFrame 表示该 owner 的已保存源帧，两者不可互换。
- 同 ticket 的合法 AuthResume 与新登录都要求真实独立认证来源、新 movement session 和序号 0。最新会话槽覆盖仅表达最新会话一致性，不冒称完整历史会话重放。
- 唯一 seal 的三个哈希分别来自版本化 Source/Window/Journal 的精确 compact 编码：保留 Prefix 和 Close，将 ReturnTail 与 LatestSession 置 null。后继槽覆盖不改变封存范围。
- 三份尾记录按真实层级 depth5 计量；已占会话槽只保留非负的最坏增长。私有候选可在独立 8 MiB 工作缓冲内计量，超过 4 MiB 会识别为 WholeBytes。只有当前 Saved 已有受保护的预留、currentOwner 对应已存在且未关闭的窗口时，才可能建议 CloseCurrent；全局准入可返回 RejectNoReservation。实际保存和冷读取仍硬限 4 MiB。
- 原返城 intent/receipt/resolution 的确定字段连接、重复/旧版本/错帧/CAS/来源/nonce/会话与封存摘要等反例有直接纯测试。原完整 combat/RNG/库存回放仍由未来真实 provider 完成。

## 仍待接线

真实独立来源、全局旧子系统预留义务、原子保存和 unknown-after-replace 恢复、跨 owner 部分提交、真实路线重建、关闭态协议与 NPC 客户端入口，以及新的完整 Host/Client 回归均未由本包完成。计量票据不替代权限、来源、事务或完整语义重放。

## 本地复现

需要已安装 .NET SDK 8.0.425。从本目录执行：

```sh
dotnet build tests/Capacity1228.csproj --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false --configfile NuGet.Config --verbosity minimal
dotnet tests/bin/Debug/net8.0/Capacity1228.dll
```

唯一成功末行：

```text
SUMMARY PASS=68 FAIL=0 TOTAL=68 SCOPE=PURE_ONLY HOST_INTEGRATION=NOT_RUN
```

项目无 PackageReference/ProjectReference，随附 NuGet.Config 清空包源；原相对路径与 13 个实际编译输入字节全部保留。仓库位置变化后自行重编会生成对应新路径的 PE/PDB，不能据本次二进制哈希声称新构建产物相同。
