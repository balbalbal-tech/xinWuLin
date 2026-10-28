# NEW 有界 NPC 接近：真实客户端验收（2026-10-28）

## 行为与来源边界

普通世界中点击远处可交互 NPC，客户端提交一次既有 Move；只有当前 owner/连接代次/地图范围及源 NPC 仍一致、真实服务器位置已经到达 native 接近终点，才提交一次既有 Open。Move revision 已确认不等于已经到达。意图在 Open 之前退休，不自动 Accept、Talk、末页 ACK、Submit、奖励或传送。

原始证据为 `docs/NpcApproach/source/MoveToAction.cs.txt`，固定原仓库 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8/MoveToAction.cs` 与文档副本字节相同；原 `LocatableController` 的完成回调及距离检查也已逐源核对。这证明存在原移动完成后 OnClick 路径，**不证明所有 NPC 点击原来都经该路径，也不代表恢复了原服务端授权**。

本次 NEW 规则：native 有界候选/路线、接近终点距源点 1.15m、本地接触 1.8m、权威到达容差 0.08m、最长 128m/45 秒。服务器现有接触与动作校验仍为最终裁决。新的点击、地面移动、攻击键、Esc、世界地图、关闭、死亡、换范围、断连及相关拒绝均可退休待处理意图；取消对话意图**不承诺停止已被服务器接受的移动路径**。helper 本身没有 player-life 令牌；死亡隔离依赖 Main 已有 HP 退休及地图/连接代次门禁。

## 本次精确已运行组合

| 组件 | SHA-256 |
|---|---|
| Client（1223 源，合入 bundle/Manual gate/模型2008/approach） | `31c772e818ee7cf61280c52def0ae73779f4da9961b356dd5145555837019f12` |
| Shared（202 源） | `b15ebc2e7d996c8e5bd6d157ae26b44f7082491d1030f9fefafb1d4c09c98e3d` |
| Host（765 源） | `d6a7a8b306267335b63dc68f16b26c2eb757d74f5b61564df51c8f301103c07e` |

这些是本次冻结候选实际 DLL，不是任何后续重新组合 DLL 的运行结论。7 个 approach 源不因下面的夹具诊断而修改；Main 已与 bundle/read gate 窄合，不能用单路旧 Main 整体覆盖。

## A：fresh 普通泉州 25，真实 Host + Main + terrain + 正常指针

**218 个唯一客户端检查 + 4 个 outer 检查通过**；28.617 秒，Host/engine exit 0，私有分配峰 20,484,096B，双进程加代理 RSS 峰 2,958,438,400B。两份原始日志逐序一致，无 WARNING/ERROR；2122 次分组 pin 复核不变（组间可重复）。原始资源只读；949 个不可变资产、961 个 staged 文件。

- 真正 fresh 角色从配置的泉州出生点入场；完整 31 导航（29 native + 2 road），原地形、68 源实体/65 NPC、3 页 roster 及最后 ACK、完整空城市怪物健康集均实际完成。
- 出生后远距点击源 NPC `100024845`，一次普通 Move。实际日志中 revision 已确认而仍未到达的 State **没有触发 Open**；到达真实终点后才一次 Open。空源菜单正常可见，关闭/近距重开不再次移动。
- 四个独立取消场景各自先真实地面点击移动、到达、自然相机稳定，再选当前确实可点击且距 3–5.5m 的 canonical NPC。实际选点距离 4.06/4.99/5.13/4.64m；覆盖换 NPC、Esc、地面替代、M 信息地图。旧意图到达不能重开菜单；替换只打开新目标。M 不发送 Travel。
- 选择器与最终点击共用真实 MouseMotion 后的 `GuiGetHoveredControl == null`、精确 NPC/no portal 判据。24 次真实未按下预览均未新增 Move/Open/Travel/Attack；14 次稳定选择预览权威位置/owner 不变。11 次实际 HFlow/VBox 遮挡被拒，再选可点击源目标。没有禁 HUD、挪相机/NPC/源点或反射发游戏动作。
- 真 native 地面路线走近 `100024841`，两条源绑定 `quest:662:publisher` / `quest:661:verifier` 的 6 页文本、Back、关闭/重开、只读不可执行、modal 工具栏/Key1 门禁及 world/hero/camera 保持均通过。
- 全程 1 Join、14 Move、3 roster ACK、5 Open、8 Read、2 typed Manual Read；13 个 NPC 返回都仍为 unsupported-read-only。无 Travel/攻击/任务接受或奖励包。
- 实际持久化 15 个 aggregate commits，仅 1 个 map Genesis mutation，城市 combat targets 空，XP 0、背包空、等级 1，未接受/完成任务或造成伤害。

每个取消场景本次第 1 次真实 ground setup 即成功；允许第 2/3 次重定位的有界备用分支**未触发**。此普通地图没有自然 HP 死亡；也没有“带自然 pending 意图执行真实 Travel”的正例。

## B：实际 Main 的受控死亡、晚包及 observed ACK 边界

独立 Godot 夹具 **69 个唯一检查通过**，2.326 秒、engine exit 0、私有峰 18,944,000B。精确加载同 Client/Shared；真实 GameConnection 的成功/阻塞/失败/断连/同对象重绑写入路径均执行。

明确受控范围：用真实 native93 planner 和当前 owner **显式 seed** pending helper，起始距离样本为合成 3m；HP cause、完整 monster admission/world 等边界为注入。未调用 Main._Ready、未启动 Host/TCP，不能称为自然 Host 死亡或普通 NPC 点击准入。

实际 Main 接受 HP 死亡时立即退休意图；晚原 NPC/status 回复不能重开。正复活 proof 先到、旧 world 观察、新 world 已到而最后 ACK 仍阻塞、最终 SocketWriteCompleted 都不能恢复旧意图，必须新点击。旧 epoch/不相关 NPC request 拒绝与当前不相关拒绝、外部关闭、按键、world reference 变化及同 transport 新 receive generation 均核对。

有且仅有 **3 条预期 fail-closed ACK warning（含栈）**，分别对应写失败、断连 no-op、同 transport 重绑；没有非预期 ERROR。这里不是“全日志无警告”。SocketWriteCompleted 只证明本地写完成，不能替代真实服务器 ACK。

## 保留的失败与限制

A r1/r2/r3 分别在 77/71/62 项后失败：先是 NPC 屏幕点被 header 容器遮挡，再是连续场景固定目标已不够远，最后是 selector 只筛 Button/Label/PanelContainer 而漏普通 Container。最终 r4 修的是夹具真实预览/独立 setup，并保留全部失败日志、save、输入 pins；没有为通过放松最终 hover、far 或权威到达断言。

B r1 fixture 编译歧义、r2 未执行前发现 notice 断言落后均保留，r3 绑定当前实际文本。另作者终审首次错误地要求初始尚未 attach map 的 aggregate 已有 map hash；失败审计保留，修正为允许初始空集合且要求最终真实 map25，未改运行结果。

纯组件另有 92 项通过，但不能替代上述 Main/Host 证据。实际输入为 Godot viewport software pointer，透明只读 TCP 代理保持 payload/顺序，**不是 direct-TCP 时延等价、Windows OS 指针或 GPU 像素验收**。没有旧存档兼容/迁移测试；未读写用户已有存档。

## 证据索引

- 产品与原始来源：`configured-npc-approach-intent-r1-20261028`、`configured-npc-approach-main-integration-r1-20261028`。
- 实际 A：`configured-npc-approach-main-world-preparation-r4-20261028/run-once`；实际 A 作者只读终审 `configured-npc-approach-actual-review-r1-20261028/actual-ordinary-a-r4.json`。
- 实际 B：`configured-npc-approach-controlled-main-root-r3-20261028/evidence`；作者只读终审 `configured-npc-approach-actual-review-r1-20261028/actual-controlled-b-r3.json`。
- 独立 B 源审：`configured-npc-approach-controlled-main-independent-review-r1-20261028/receipt.json`；源码审不能冒称 engine 运行。
