# NEW 普通 NPC 接近收尾提示：受控 8 组

实际单窗编译与 8 组检查均 exit 0，总计 1.536 秒；8 CHECK + 1 PASS 精确匹配。编译日志 129 B，仅编译器 banner；测试日志 424 B，两 stderr 为 0。原 receipt SHA256: c77d5479995c099dd562d6904d7a8bb810b871373c930a2e63ed48ab0549443e。

真实源码覆盖：完整 Notice / Intent / HeaderStatusOwnership，以及六个完整 adapter 方法切片。外部 UI、准入、导航、任务、网络及打开动作是明确受控 facade。含真实可控 TimeProvider 的 44.999 / 45 秒边界、同文新写 token、末尾 tracker / setter 重入、Consumed 清 owner、未登记 Esc/Space 原分支。没有执行真实 Main、Godot/native、catalog 或网络。

新增行为仅给普通 RequestNpcInteraction 的本地 intent 记录提示归属。主动输入取消与被动结束分别说明；成功打开不报取消。已发服务器步行不被取消，commandRevision/epoch/queuedMove 记账不变。不会把较新任务/地图文案或同文新写覆盖成旧提示。真实 base-typed/native Label 写入不在 token 保证内。

当前关系：已发布 f75f73c9 + NPC adapter / Notice 两文件候选；Main 不修改。Combat HeaderStatusOwnership 已发布。独立 known-Client compile-only 已通过：1531 份已知 Client/linked 源 + GlobalUsings，167 refs、真实 Godot generator，2480 生成文件；Header 属性桥和 3 个 NPC 方法桥均核。csc exit 0，37.873 秒；全窗 38.171 秒，12 条 CS9258 info、0 warning/error。结果 DLL 未执行，不代表完整资源/MSBuild/引擎运行。旧 89156 仍 UNKNOWN，catalog12 不标通过。

可移植 tests/NpcApproachNoticeChecks 包提供 10 份实际源、4 份日志、相对路径绑定、记录和 prepare-only 配方，不携带 SDK、授权原文或内部主机路径。

编译基线固定 f75，未包含随后 ffe1a91d 的 MapLoader 文案改动；最终仅发布 NPC adapter 与 Notice，不替换 Main 或其他文件。编译原 stdout 3725 B，原 SHA256 c2690c0b0b29d1ff1b329427b26e48c86b9b834d3ed8f7c568b21ef15aae3b8d；附带日志仅移除主机源根前缀，投影 hash 另列。原 receipt SHA256 30228f6040f0753c9d85de2fb9815ec8b84a855daf114cfe36ff6b6bee244c88。两窗口均只证明各自同窗 process-group 关闭，不冒充跨调用 PID-start/flock 清场证明。
