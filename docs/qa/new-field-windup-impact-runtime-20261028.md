# NEW 怪物前摇落点伤害：实际运行验收（2026-10-28）

## 规则与边界

仅显式 V4 玩家健康配置可将 `damageTiming` 设为 `NEW-source-policy-windup-current-contact-impact`。默认配置保持 `NEW-instant-current-contact-not-original-windup`，默认各原型伤害10，配置文件字节未改。旧 map3 不接受这个新增选项；没有新模式、存档迁移、第二套玩家生命账本或额外 BAT。

启动攻击时服务器先发送展示 cue，不扣玩家 HP；至配置前摇到点后，重新检查当前 owner/lease/末 ACK、地图/epoch/生命、怪物与玩家存活、真实当前位置距离和导航线段。玩家可以正常移动躲避。每个落点意图仅能消费一次，取消/过期不补伤害；冷却在启动消费时计入，不因落空退回。旅行、死亡、复活会退休旧意图；新控制器重新绑定实际配置。玩家生命仍仅在本连接会话内保存，旅行不回满，显式复活才恢复。

这属于可配置 **NEW 临时玩法**。500 ms、范围/伤害/冷却均不代表已还原原 GS 技能公式或原施法时点；source 原型、模型、技能关联和原始坐标未修改。

## 已完成的分层证据

- 完整 Host767 构建通过，产物 SHA256 `88f933ca04be87368be0b8b4244914718332ca9191b32ac4a11b81bb83e4cc12`，Shared202 `a1345390b5c04556da8fc4e6d133f06fba71cc6d143359162990e77d00b65385`。921 输入、58 资源、85 引用核对通过。
- 小组件8场景/91唯一检查：直接使用实际 config/session/Core/Store/native 导航；覆盖前摇、当前范围躲避、一次消费、异常/重入退休、Travel/Revive 重新绑定。时钟和 owner/ACK 回调受控，因此不代替网络证据。
- 真实 TCP **16唯一检查**通过，31.622秒，两个 fresh Host 均 exit0；991 外部输入后验未变，无监控故障。测试显式配置伤害17，不改变发布默认10。
  - map9 完整181/真实末 ACK 后 HP100；收到前摇500的启动 cue 时没有 ContactDamage。
  - 正常 Move 到1.5范围外，在保守最早落点前239.556 ms到达；后续怪物重新追击在最早过期前174.105 ms已发生，排除“只是意图超时未伤害”的替代解释。
  - 下一轮收到启动 cue 后约505.866 ms观察到唯一17伤害；落点不再重发启动 cue。该间隔是此次网络观察值，不是原 GS 时序结论。
  - 真实 Guide9→39：完整254/末 ACK/TransferProof 保持83 HP；旧前摇被退休。后续自然伤害66、49、32、15、0，致死实际扣15。
  - 真实39显式复活：完整254/末 ACK/正证明后 life2/100；新控制器仍前摇后扣17。Guide39→93完整55后仍83，不用 Snapshot 回满。
  - 另一 fresh 根验证默认即时伤害10，未经过可选前摇分支。
  - 两根 journal 分别13/4提交，恰3/1次预期玩家对怪物 Damage25；完整490/181源身份、静态4/4/0和无关 HP 不变，无额外 XP/背包变化或持久玩家生命账。

## 真实 Client/Main 场景验证

绑定实际 Client `f4b32fbef76cc4f1343d6bfe0ac24332680509811a4daf0e64934afc7d8637ab`、上述 Shareda134/Host88f。r3 实际 **39个唯一 Main 检查＋9个唯一外层检查**通过，19.024秒，私有峰值26,460,160字节；Host/engine均exit0，透明代理由runner正常终止（-15），无监控故障或Host/engine错误。

- 实际 Main 挂载 map9 原 native 地形、完整181怪物健康/姿态和186源population，包含4静态实体；真实最后 roster ACK 后才允许玩家行动。
- 从最多32个真实 native 接近点中，用正常GUI/portal/NPC/monster picker与当前射线筛选，实际鼠标地面输入走到1.1m接触点。一次真实怪物点击通过 GameConnection 提交玩家攻击25，目标HP100→75。
- 第一轮攻击 cue 出现时玩家仍100 HP，正常移动仍可用；第二次真实地面鼠标输入离开1.5范围，第一轮没有扣血。第二轮自然攻击 cue 驱动实际 Actor 的 attack AnimationPlayer/真实轨道播放，此时玩家仍100且英雄没有health hurt。
- 之后服务器唯一17伤害使玩家100→83/revision2，实际英雄hurt开始播放。321个自然 `_Process` 场景样本中，第二轮攻击播放且HP100有54行，随后HP83且英雄hurt有2行；首次这两个观察之间为449.332 ms。该值包含收包/显示/采样差异，不等于服务器500ms配置时长，更不是原GS时序。
- 全程只有2次Move、1次Attack，没有Travel/Revive/NPC执行；两端代理字节一致，没有延迟注入、包改写、旧包重放或伪造HP/时钟/坐标。落点未重复发送启动cue。
- fresh根5次提交（序号0–4），仅Genesis和一次实体100020882的Damage25 map mutation。源181身份/坐标、静态4的HP、XP和背包不变；本场景不冒称Main旅行或复活，相关重新绑定由上面的真实raw16覆盖。
- 作者终审重哈希6167个唯一输入路径、严格118程序集/566引用及4份独立应用DLL，1758个资产链接仍等于其canonical源。实际DLL/MVID与声明组合一致。

### 保留的夹具失败

r1已通过23个启动检查，但唯一接近点被真实Guide portal picker截获，未发Move/Attack，安全失败。r2采用有限native候选后Main39全部通过，但末尾真实hurt断言后立即清理，下一次 `_Process` 尚未把hurt写进live数组，外层第6项正确失败。r3仅在原断言后等两次真实ProcessFrame，再由原采样器记录；没有手造样本、放宽断言或产品补丁。r1/r2源、日志、保存和失败结果完整保留。

## 证据位置与诚实口径

- `field-monster-windup-impact-integration-r2-20261028/tests/test-result.json`
- `field-monster-windup-impact-host767-preparation-r1-20261028/logs/host.json`
- `field-monster-windup-impact-tcp-r1-20261028/run-once/result.json`
- `field-monster-windup-impact-raw-author-review-r1-20261028/receipt.json`
- `field-monster-windup-impact-tcp-independent-postreview-r1-20261028/manifest.json`
- `field-monster-windup-impact-main-preparation-r1-20261028/run-once/runner-result.json`（保留失败）
- `field-monster-windup-impact-main-preparation-r2-20261028/run-once/runner-result.json`（保留采样夹具失败）
- `field-monster-windup-impact-main-preparation-r3-20261028/run-once/runner-result.json`
- `field-monster-windup-impact-main-author-review-r3-20261028/receipt.json`

无 Windows、GPU画面、全怪自然作战或原版 AI/技能公式恢复声明。未进行旧存档兼容回归或自动迁移。
