# map93 按原型接触伤害：NEW 临时规则

> 本项为明确 NEW 临时数值规则。完整构建、真实 TCP 及组合受控 Main 分层通过；不声称变量伤害已完成全场景 MainReady 或 Windows 验收。

## 规则与边界

- 不增加模式、地图权限或存档 profile。仍为显式 Field V4 / map93 和 map-owned 玩家生命；默认关闭，角色生命100。
- 健康配置只用完整 `prototypeDamageRules` 表：2006/1536、2007/1537、2008/4177、2009/4343；整数伤害1–100，发布默认各10。删除全局 `contactDamage`，多填/漏填/重复/错模型均拒绝。
- 范围与冷却继续只来自原型 Field V4 策略，不在健康配置再造一套。精确服务端许可、当前 owner/租约、末页ACK、生命/姿态、当前距离和导航区域线段检查仍保留。
- 实际扣减为 `min(配置伤害, 剩余HP)`，尾击不扣成负数。客户端只接受相邻 health revision 且前后HP等于实际 Cause 扣减；不能由 cue 或 Snapshot 增加伤害/回血。
- 来源原型/模型/技能关联不变；GS 原伤害公式、技能等级与原AI规则仍未恢复。导航区域线段检查不等于原墙体遮挡/碰撞。
- 会话生命不写入聚合存档；死亡停止行动，显式复活必须匹配当前死亡证明和本图完整新入场。重连满血、不扣XP/物品是明确 NEW 规则。只测新人物与其当前存档保存/恢复，不做旧档迁移/兼容。
- 既有模式名 `NEW-map-owned-session-hp100-contact10-v2` 中的 contact10 是初始/默认命名，不是第二个运行伤害来源。

## 已实际完成

| 分层 | 精确结果 | 范围 |
|---|---|---|
| 小组件 | 6场景 / 238检查 | 实际Core/Store/native93、当前fresh磁盘保存；内部ACK与测试时钟受控，不是Host/TCP |
| 完整构建 | Shared200 / Host760 / Client1214 全部成功 | 当前 aaf4 图，保留1184模型与两Actor guard；不含未发布Generic |
| 真实TCP外层 | 15唯一检查 | 当前实际Host、真实token/入场ACK、当前pose反打、死后拒绝、动态死亡证明、复活及fresh重开 |
| 实际Client网络组件 | 31条检查记录 / 29唯一名 | 实际GameConnection、Client生命状态、完整55健康/双片姿态与显式复活；161条网络收发记录，不能与检查数混为一谈 |

完整 DLL：Host `dcdbbd501e0eeb7293ff80e06438fa7dc3f5fb6bf3e7adda29cc1ad6e158fc80`；Client `e96905a0894f306f80dc68f8812ec7793546d13eeb41c0946ee9b36b8097c31e`；Shared `5bd62ae7a14ec515364c35e23471e0950749376547fcd1ce1dc83f4c50e0cdb1`。

TCP私有启用配置只把2009/4343改为14，发布默认文件仍全10且disabled。实际状态为86、72、58、44、30、16、2、0，尾扣2、死亡revision9。raw两life共16次；actualClient独立8次后显式复活到life2/full100。真实走动中死亡时已行进0.68044m、离目标仍3.31956m，无提前自动warp。该次首个玩家攻击直接Committed，未使用预备的受限cooldown重试。

两个Host均exit0，总75.730s，私有峰4,202,496B，2650外部输入与准备清单复核不变。每个聚合commit/raw文件hash、map引用与有序战斗事务ID均重新核对；actualClient新增map链严格为Resume/Damage25/Resume，唯一一次玩家伤害25。所有55来源身份（包括原spawn）不变；quest/inventory/XP/level语义字段无副作用。

## 组合 UI 验证

合并 Client `60d6d3aeabcfb1a77f0aeed85c7946835bc6b0d428b2b85f37814ea62bf4f1e2` 在已测网络 Client e969 图上仅窄替 PortalCarrier 与 Main.BasicAttack 两源；167引用、7资源和3个本项 Client 源完全相同。新增独立受控 Main 夹具实际通过129条检查/112唯一名：保留原113检查，追加16个真实工具栏 owner/ready/death/ACK 可见性边界。实际运行6.309s、私有峰19,025,920B，engine exit0、postflight0；双日志各恰3条预期ACK写故障警告，无额外ERROR。1447行输入（1442唯一路径）复核不变。

受控生命事件为逐次7/14（尾扣9）与另一life单次100，不使用revision1直接跳11合成死亡。实际 GameConnection observed-write 夹具覆盖末ACK尚未完成、写入失败、已断线、传输重绑，以及positive proof先于新State/健康/ACK的顺序。控制世界/生命输入不等于完整MainReady或真实Host入场。

本次网络组件不调用Main.Ready、不加载完整terrain55场景或验证GPU画面。此前默认10的完整Main93场景不能冒充这次变量伤害的全场景证明。PowerShell只有静态文案改动，不声明Windows执行；不运行原GS/APK/Lua。

## 工作区证据

- `map93-prototype-contact-balance-r4-20261028/small-result.json`（r1–r3失败完整保留）
- `map93-prototype-contact-full-build-mainaaf4-r1-20261028/logs/{shared,host,client}.json`
- `map93-prototype-contact-tcp-preparation-r1-20261028/run-once/result.json`
- `map93-prototype-contact-tcp-postreview-r1-20261028/receipt.json`
- `map93-prototype-contact-tcp-independent-postreview-r1-20261028/receipt.json`

- `map93-prototype-contact-combined60d6-review-r1-20261028/receipt.json`（两个Client图精确差异）
- `map93-prototype-contact-modal-main-preparation-r2-20261028/manifest.json`（冻结的129受控Main输入）
- `map93-prototype-contact-modal-main-root-r1-20261028/evidence/{ui-result,monitor-result}.json`（actual60d6/5bd，129/112）
- `map93-prototype-contact-modal-main-postreview-r1-20261028/receipt.json`
