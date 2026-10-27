# NEW Generic Talk 同根存档组件（默认未启用）

本组件增加显式 `CreateGeneric` / `OpenGeneric`，使用独立 fresh-only schema8：`NEW-all31-generic-talk-root-fresh-v1`（带 owned field policy 时再限定其 profile）。**普通启动、当前 schema5、Host/NPC/UI 路由不启用它；不会迁移、重置或导入旧存档。**

Generic 任务回执进入既有战斗／任务／手动等级的同一个 root CAS。经验由该 root 内的回执推导，不把独立 TalkDiskJournal 当作第二份 XP 账本；既有1201、1202、1203槽不被复用。旧 Generic `Restore`／`ResumeScope` 保持原语义；新增 root-bound 恢复只接受完整 root 历史已经证明的等级变化。

所有者、当前已进入的 MapJournal、连接与地图作用域须在授权、回调和提交周围保持一致。竞争者必须重新取当前 root；提交结果不明或写后权威投影漂移会锁住 root，冷恢复以已提交磁盘前缀为准，不能先补发奖励再猜提交结果。

## 本次验证范围

- 小域真实磁盘测试 **119 唯一断言（96＋23）**：冷重开、重复奖励、双 owner、升级与 Submit 并发 CAS、三处提交异常、写后漂移、MapJournal 撤销、重复 Attach、部署变更、schema5／8互拒等。失败的观察器运行27项不计入。
- 既有 Generic4692字节 golden不变；固定 schema5 aggregate／record／marker／snapshot及 RewardLedgerHash新旧相同。另以实际1201领取、对话确认、提交取得70XP，再手动升2级：旧 d62 Store冷开新默认 schema5存档，确认已花10、余额60；新增字段即使显式 null也拒绝。此为具体旧存档样本，非所有历史存档证明。
- **完整 Host753 普通 SDK重新编译通过**：源未改，仅依赖新 Generic／Store。产物与旧 Host字节相同是确定性结果；实际采用新输出路径和新依赖。118程序集／565引用闭包保留全部415个旧 Generic和576个旧 Store公共元数据项。
- 实际普通 Host启动／TCP控制 **10项通过**：显式 start25测试输入、31图名单、旧 field opcode拒绝、两次 root提交仍为 schema5、Career1／等级1／零XP、无 Generic字段；118程序集及2502只读资源前后pin不变。使用合成TCP探针，不是 Godot或生产Client输入测试。
- 已完成 v3 field／health存档的**独立副本**以新 Store执行 Open／Read／Dispose，**15项通过**：恢复原root字节，164源实体身份完整、156动态／8静态及唯一不复活源实体100013673保持。原92文件未改，副本内容也未改；不执行 Bind／Commit／Host。Open会取可写lease并SyncDirectory，因此没有直接打开原证据目录。

测试成功任务90001204／90001205、可信接触与连接输入是明确的 **NEW测试数据**，不代表原任务已经开放。当前 Career1不变；按现有NEW位掩码政策仍不满足原1204的sourceCareer4。该字段原服务端含义未恢复，不以测试输入放行真实角色。

## 尚未完成

本次只发布六个生产源码和本文；**便携回归项目尚未加入仓库**，上述为已执行隔离验证，不冒称 CI。还没有 Generic Host入口、NPC真实接触／任务授权、协议或UI；没有原1204的实际可领证明。Map93 v4组合未包含，组合后须重验旧／新golden与真实领域依赖。后续接入只能显式选择新profile／新目录，并复核真实任务资格及现有权威门禁；不能自动升级 schema5。
