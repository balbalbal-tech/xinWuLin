# NEW NPC 只读等待提示

普通 NPC 菜单发出只读请求后，在现有 header 显示：
“NEW NPC：正在等待只读资料；正文保留上次确认内容”。

这是新增显示行为，不是请求重试或服务端权限判断。只有 State.Read 返回的确切当前 Pending、当前 Main/transport/receive-generation/map 作用域有效时才显示。保留原正文、禁用状态、关闭按钮、一次 Read / Send 顺序及 Accept/Reject/Close 语义。手动关闭后的清理发生在下一处理帧。原 socket 命令不因此取消。

记录只拥有自己的 managed header 写入 token。同文新写也会更换 token，因此新提示不会被清理覆盖。仅同一有效作用域且仍拥有 token 时恢复读取前文本；跨 owner/transport/map 不恢复旧文本。setter 重入不会退休较新请求或其提示。继承的 token API 不声称能追踪 native 或 base-typed Text 写入。

## 已执行与未执行

- 9 个受控编译源，8 个 before/candidate 检查，编译和运行均 exit 0。真实 Notice、HeaderStatusOwnership、协议、精确 Read 尾段；State.Read、transport、View、Godot Label 是显式 double，不是整份 Main。
- 独立 known-Client API 编译：固定 5246461b7d861ad968caa92a8900a1adea98e744 + 本包 Main/new partial，1,844 已知文件，1,538 Client/component 源 + 1 compiler wrapper，167 引用。csc exit 0，12 条 CS9258 info，0 warning/error，2,480 生成文件，7 个非空角色与空 Registrar。没有加载/运行输出 DLL。
- 该编译不含后发 Cancel29。发表前固定 e6d 的 Main/Ownership/协议字节未变，只证明这两文件可窄合入，不是 e6d 或后来 main 的全图编译。
- 未验证 native UI、整 Main、真实网络/catalog、服务端任务权限、资源完整性或 MSBuild 全构建。旧 89156 结果仍 UNKNOWN_AFTER_ENVIRONMENT_LOSS，未补证或重跑。
- 每次窗口保留 runner 的 process-group-closed 记录及后续空 SDK 扫描；不是旧跨执行 PID/start/flock/RSS 监督证明。

## 读取公开证据

仓库根运行：

    python3 -B tests/NpcReadPendingHeaderChecks/verify_evidence.py --self-test

这只核固定源副本、原始受控日志、API 日志的相对路径投影、记录与范围，不运行 SDK。API 全量生成库存及 DLL/PDB 没有重复装入本小包；其原报告 SHA、产物 SHA 与实际生成桥精确摘录被保留。因此公开 reader 不能重算未附的 DLL/PDB/全量库存。

可加 --repo-root . 严格核本阶段生产源码及三处 Main 变换。后续其他 Main 修改会使此精确历史身份门拒绝，不意味着这里的 8 组发生行为回归；在匹配 SOURCE-BINDINGS 的历史源码上检查，不得放宽旧 hash 门来制造通过。默认 reader 不要求当前 Main 始终等于旧阶段。

## 可移植准备，不执行

    python3 -B tests/NpcReadPendingHeaderChecks/prepare.py --sdk /path/to/dotnet-8.0.428 --out /new/empty/check-directory

校验已安装 SDK 的已列关键文件及全部 163 个 .NET 8.0.34 BCL 引用，然后只生成 response file、runtimeconfig、隔离环境与明确命令文本。不下载、不启动进程、不自动运行命令；目录存在即拒绝。实际执行须由独立审查的限时/日志/进程组监督负责，不能把此准备脚本当原 runner。此 recipe 只对应 8 组 managed fixture，不重建 API known-source 图。新物理路径与准备流程不承诺位级相同 DLL/PDB。

## 兼容性

LEGACY-COMPATIBILITY.json 记录固定 e6d 下有限、针对性的旧 reader 审计。Accept 旧 reader 在 in-memory before/candidate 文件映射下均通过；Move/FlushMove/SelectPortal/Accept 方法不变。更早的整 Main hash 门在本次 before 已不匹配，继续保留为历史证据。未重跑旧 native/engine 链，也未把远端目录列表说成全部测试执行。
