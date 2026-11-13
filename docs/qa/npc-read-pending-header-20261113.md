# NPC pending-read header notice: NEW

本批仅两生产文件：Main 的三个接入 hunk 与新 NpcReadPendingNotice partial。协议、State、View、Accept/Reject/Close、task 权限均不变。正文仍是上次确认资料，等待不是“已成功发送/服务端已接受”。

8 组实际受控检查：
1. 原尾段无提示，候选有提示；CloseNpcStatus → SetPending → Read → Send 顺序与确切 request。
2. Read 失败、不存在/非当前 request、重复发起不新增提示/发送。
3. 重复 tick 幂等，同文及不同文的新 token 受保护。
4. 手动 Close 下一帧、同作用域精确恢复，重复清理幂等。
5. 接收/拒绝/已有过期/失败 header 优先；较新 Pending 不被旧记录退休。
6. Main owner/map/transport/receive-generation 变化不恢复旧文案；换 label、排队删除、退出。
7. 显示 setter 中取消或发起新 Read，以及同次 setter 的较新 header。
8. 退休 setter 中新 Read 的 record/request 均保留。

这些是实际 Notice/ownership/protocol + 精确尾段的 double 组合，并非真实 controller 网络事件复现。manual Close 到下一帧仍可能短暂显示等待，是明确 NEW 设计边界。新 token 同文覆盖属于真实 managed API 行为，native/base-typed 写入未测。

已执行的固定 524 known-Client API 编译和受控 8 检查分开记录。源图 1,843 → 1,844，Client/component 1,537 → 1,538；wrapper 另计 1。只增加 Notice，与 Main 三 hunk；没有 Observed 候选或后发 Cancel29。引用三库来自已完成的前置 csc 阶段，不把其早期包含 Client OOM 的整个窗口改写为通过。生成角色/文件数全部核对，Main 因文件名与类名关系本无 ScriptPath，核的是实际 NPC View ScriptPath，不杜撰 Main 路径证明。

受控原日志逐字保留。API stdout 仅将统一 source-root 前缀替换为仓库相对路径，原 SHA/bytes 与投影 SHA/bytes 分列；12 条 info 完整保留，stderr 为空。公开 generated excerpts 是原文件中的精确摘录，带完整原文件 SHA，但不是附带完整桥文件或完整库存。全量 actual、原 call/session/receipt 在审计档案保留哈希。没有新执行或补造原始证据。

旧 reader 审计未发现本次需要迁移的相关当前门。Accept 真实旧 reader 只读两次通过；旧整 Main 身份门本就属于较早阶段，未弱化。旧命令、暂停链、未知 89156 和原生测试边界保持。
