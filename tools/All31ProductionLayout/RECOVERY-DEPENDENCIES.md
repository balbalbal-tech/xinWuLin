# Schema 与恢复依赖（供最终生产组装）

- 新 Host 显式模式 `NEW-all31-source-gated-combat-quest1201-1203-v1`，默认建议 save `runtime/saves-new-world-all31-combat-v1`；marker `all31combat-world.profile.json`、token `all31combat.access-token`、lease `all31combat-world.lease`、同一 `aggregate/`。生产交付不能打包运行 token/lease/实际存档。
- 新 aggregate **schema 4**、profile `NEW-all31-content-addressed-combat-quest1201-1203-fresh-v1`。不导入/覆盖旧 1201/1202/1203 存档，不因不兼容而自动清档。旧模式及其旧组件全部保留。
- 精确 registry 数据 `config/new-configured-world/all31-monster-registry.v1.json` SHA `a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990`；map catalog SHA `b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8`。必须同时供 Host/client 使用正确版本，不能把静态源行数视为原 GS 动态全集。
- 运行还需要真实地图/导航资产、packed population、NPC source gzip、固定 1201 policy；具体 SHA/路径由冻结 Host README/source inputs 与现有启动器显式传入。本包只核验编译布局，未替换这些资源。
- 恢复依赖完整 commit 链、当前 aggregate manifest、其引用的全部 `map-<SHA>.json`、quest/source policy 和 registry。不能只复制最新 map JSON，不能单独恢复 XP 文件（没有独立 XP 权威文件）。未引用 payload 是失败提交孤儿，不是可恢复权威。
- 已存地图必须 RestoreCommitted，不得以死亡或零候选为由 CreateFresh。原子 Resume 同时绑定新 epoch/world/connection；严格保留 instance、HP、generation、任务/死亡/奖励消费账本。网络 owner handle/capability/death receipt 对象不会反序列化或复用。
- 每图恢复 logical clock floor = 最后持久 ObservedAt + 新进程单调时间；离线/非活跃地图时间暂停是明确 NEW 政策，不能用墙钟补进度。11 条 source respawn=false 永不自动复活；9 只读源怪不出 HP；12 零候选图仍有合法完整 hash 的 1 页空健康快照。
- I/O Unknown 锁死会话且不外发成功/死亡/目标地图；磁盘重新打开验证原子 before 或 after。预算耗尽拒绝，不清档：31 map partitions、每图 4096 core mutations、131072 aggregate commits、24MiB aggregate、512MiB save。
- Linux durability 已独立验证；本布局验证不构成 Windows 文件系统执行证明、engine 验收、原 GS 脚本恢复或真实多人并发保证。

组件来源 pins 位于 `stage.json`，准确生产图位于 `resolved-project-graph.json`；交付必须保留上面 schema 与来源政策配套，不能混入旧同名但不同实现的二进制。
