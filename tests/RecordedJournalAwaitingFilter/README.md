> 历史阶段证据说明：本目录严格绑定原第三档筛选阶段的 source-binding。以下“仓库根运行”仅适用于与其绑定源码匹配的快照，例如精确 3df8c26aaf66b467c7da7d78c3eea54b2af4ee6f 发布状态。叠加任务记录概览后，旧 reader 会因生产 View 身份不同而拒绝；这不是历史 8 组行为失败，也不应削弱旧校验。当前筛选＋概览组合行为请运行 tests/RecordedJournalCombined14/verify_evidence.py。原阶段源码、日志与下述历史说明均保留不改。

# NEW 任务记录第三档筛选

筛选按钮按“全部记录 → 未完成记录 → 待提交记录 → 全部记录”循环。待提交记录只表示上次确认的 Category 为 AwaitingSubmit，不代表当前可提交、领取或导航资格。没有新增请求、任务结算或权限。

生产仅 View 与纯展示 helper 两文件。保留原 Selection 回退、owner/generation/row-revision 保护。关闭再开默认全部；同 owner 刷新保留筛选，owner 改变退休旧界面。Main、协议、状态机、导航、发送代码未改。

## 本轮验证
- 8 组实际受控检查：整个真实 View/helper，真实 State/Protocol/Selection/Presentation，明确 managed UI facade。覆盖三档循环、准确类别、无外部操作、选择回退、旧行/generation 回调、空匹配、同 owner 刷新/状态变化、换 owner、Close 重开。
- 固定 ffe1a91d 已知 Client 图加上述2文件，真实 Godot API/generator compile-only 通过。1531 Client/linked 源 + 1 GlobalUsings，2480生成文件；0 warnings/errors，保留12条既有 CS9258 info。
- 未运行生成 Client DLL 或 Godot/native/Main。该 fixed ffe 编译图未叠入当时独立的 NPC27，不代表资源完整 MSBuild、素材或 textures 下 C# 穷尽。
- 历史 filter60/progress74 不冒充本轮重跑；旧 fullClient session 89156 仍未知。

NPC27 后续已独立发布为 bea033fd5296442228c780242c9843719cb26394，协调者现报告 main 为 e61a8e34。本轮编译基线仍固定 ffe，不宣称编译了新 main；本包只含 Journal 两个生产文件，不覆盖 NPC27/Main。

## 查看与复现准备
仓库根运行 python3 -B tests/RecordedJournalAwaitingFilter/verify_evidence.py，只读核对公开源码、日志和证据投影，不重跑 C#。
prepare.py --sdk /your/dotnet-8.0.428 --output /new/empty/directory 只生成 RSP、runtimeconfig、隔离环境与命令文本，不启动进程或下载依赖。检查 compiler + 163 BCL pins，不是原 supervisor，也不提供超时、logcap 或组清理。实际命令须另行受到适当监督；portable recipe 未执行 C#，迁移路径后不承诺产物哈希相同。csproj 仅辅助查看9源，本轮 direct csc，不声称 MSBuild 已验证。

evidence/controlled.json 与 known-client.json 为相对路径公开投影，保留原 receipt/日志/产物哈希。known-client 日志只移除原源码根前缀，原 hash 与投影 hash 分列。两份 generated 是本轮原样生成证据，不参与受控编译。
