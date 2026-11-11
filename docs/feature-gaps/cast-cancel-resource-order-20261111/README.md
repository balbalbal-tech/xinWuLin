# 施放取消、目标失效与资源先后：原版对照增量

## 基线与结论范围

- 当前实现固定在 `balbalbal-tech/xinWuLin@1a1a5d288a5a1f890e02173223e33e868efef794`。下文的“当前”只指此提交，不代表之后的客户端候选已经发布或验证。
- 原客户端固定在 `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。本轮重新取得 11 个完整文件并核对 Git blob；引用行号及原文在 [evidence.json](evidence.json)。这些是包含反编译痕迹的客户端源材料，不等于原客户端实际运行结果。
- GS 部分沿用现有 `skill-frame-periodic-gate-20261108`、`blue-boss-cast-state7-20261108` 静态归档。本轮重新核对 5 个归档函数文本的 Git blob，并将显示的连续机器码字节在内存中重新计算 SHA-256，与既有 SOURCE_PINS 一致，共 12,339 字节。没有重新获取或执行原 ELF，不能把归档字节复核写成新的原 GS 运行证明。
- 原客户端协议与 GS 归档属于不同来源层，尚无证据把客户端 187/189/197/198 和 GS 地址、技能 701 拼成同一条完整服务链。下面分别给出结论，再与 NEW 观察式普通攻击准备链比较。

本次最重要的边界：**取消请求、取消应答、施放停止、冷却更新、资源变化是不同事件。NEW 的 300ms、零施法资源、准备期间取消不结算、结算成功才占普通攻击 CD，均是当前临时规则，不能借用原版名义。**

## 1. 原客户端：哪些次序已能确定

### 1.1 真正的施放入口不是空壳方法

`PlayerController.CastSpellByPress(uint, Vector3)` 在本来源的 2461–2463 行是空体，不能据它断言“原版没有施放”。有实质逻辑的是 [HeroController.cs 350–389](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/HeroController.cs#L350-L389)，证据 `O-HERO-CAST`：

1. 未指定槽位时，把 `spellIdx` 改为负的 `spellID`。
2. 自身已死则返回 0；目标是已死 Unit 且技能没有 `isTargetDeadable` 则返回 0。
3. 已在施放且不是特例技能则返回 0。
4. 通过上述检查后 `++m_SpellSNSeed`；仅 exclusive 技能写前台 SN。
5. 发送 `SendSpellCast`，返回 SN。

这里没有扣 HP/MP 或启动 CD 的语句。它不能证明原服务端不收费，也不能证明所有调用都经过完整的资源前检。`AutoState` 另有先检查 HP/MP、再检查目标死亡与敌友关系的路径（1107–1123），但死目标技能、可空目标技能、自身/无目标技能有独立分支，不能把这一处前检推广成所有技能的结算规则。

`Hero.CanCastSpell4HP/MP`（939–952，`O-HERO-RESET-COST`）只是可用性判断：将固定消耗、最大资源百分比和技能修正组合后，`ceil(max(0, ...))` 与当前 HP/MP 比较；没有在这些方法里减资源。其公式也不能直接套到另一版本 GS 的整数属性计算。

### 1.2 187、189、190、197、198、199 不可合并

| 事件 | 固定源码与条件 | 已能确定的含义 | 仍不能确定 |
| --- | --- | --- | --- |
| 发起施放 | `GameSession.cs` 574–589，`O-SEND` | 先 `FlushAllPathFrags()`，再发 187，带槽/负技能 ID、SN、目标 GUID、效果位置、SpeedSync、玩家实位和方向。 | 服务端何时扣费、何时记 CD；网络到达与落盘先后。 |
| 请求中断 | 同文件 591–595 | 189 只写 `spellInstGuid` 后发送。 | 发出请求是否已停止、是否退费。 |
| 施放应答 | `GameSessionHandler.cs` 3789–3804，`O-PACKETS` | 188 读 SN、实例 GUID、错误码；仅匹配前台 SN 才清 SN；错误码非 0 会调用停止回调。 | 错误回调不构成资源回滚凭证。 |
| 中断应答 | 同文件 3830–3833、4503 | 190 的处理函数为空，直接返回成功状态。 | 不能以此 ACK 作为已取消的完整状态证明。 |
| 实际停止同步 | 同文件 3928–3945、4509 | 197 独立带 actor、实例 GUID、技能 ID/等级、目标、SN、castFlags、isCanceled、interruptType，再调用 `SpellStop`。 | 不包含“退款成功”或“CD 被清除”的证明。 |
| 冷却增加/删除 | 同文件 3949–3971、4510–4511 | 198/199 独立处理；仅 actor GUID 等于 Hero 时，按 type/key 更新或删除冷却。 | 这些包相对伤害、资源属性包的服务端发送顺序未接通。 |

[GameSession.cs 574–595](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L574-L595)；[处理器 3928–3972](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L3928-L3972)。

`HeroController` 401–435 分开注册 SN 和 instance GUID 两类停止回调；收到 `OnSpellCastStoped` 后分别调用并删除对应键。可以移植“请求身份与运行实例身份分离、通知一次后移除”的设计，但不能宣称现有 NEW preparationSequence 就是原 spellSN/instance 的等价物。

### 1.3 Stop 对本地状态的作用是有条件的

[SpellExhibitionMgr.cs 111–161](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellExhibitionMgr.cs#L111-L161)，`O-STOP`：

- 找不到技能原型或控制器便返回；这里还有反编译来源的空值调用顺序异常，不能无条件照抄。
- 只有 `isExclusive && (spellCastFlags & 0x100) == 0` 才清角色施放标志和 Hero 前台实例状态。
- Hero 另行收到带 SN/实例的停止回调。
- 已死、特殊技能、非 exclusive 或冲刺技能直接退出后续站立动画恢复，避免把死亡等状态覆盖成普通站立。
- 技能 50004 的自动控制分支会设置一个 4 秒的 `AutoState` 施法条限制。这不是所有技能的通用 CD，也不是 NEW 的 750ms 普攻 CD。

上述函数及空 190 处理器中没有本地扣费回滚、清除 198 冷却表的操作。**准确结论是“这些路径未提供退款/清 CD 证据”，不是“原版取消永不退款”。**

`CoolDownMgr` 80–130（`O-COOLDOWN`）同时存在两套容器。198/199 使用 `m_cooldownMap[type][key]`；`ClearAllCoolDown()` 清理的是旧的 global/map 集合，没有在该函数里清 `m_cooldownMap`。不能凭函数名就承诺切图/死亡会清除当前冷却。

## 2. 移动、目标死亡、玩家死亡、切图

| 场景 | 原版静态证据 | 当前 NEW 差异与移植边界 |
| --- | --- | --- |
| 移动输入 | `PlayerController.cs` 1902–1925、1968–1987（`O-MOVE`）检查 `isCastMovable` 或 `isCanCancel` 后才允许相应移动。该段没有直接调用 189。 | 当前观察式准备要求没有 `MovementPending`，并冻结玩家位置记录；任意位置记录变化可取消。它是一条严格临时规则，不是所有原技能“移动即取消”。移动允许与取消允许需要分开建模。 |
| 目标无效/死亡 | `HeroController` 362–381 与 `AutoState` 490–550、1107–1123（`O-TARGET`）是施放前的检查、重新选目标或追近；死目标技能明确允许例外。 | 当前准备与推进都会要求目标存在、HP>0、相同 generation/revision。它没有恢复复活、友方、无目标、死目标技能，也没有从原源证明“施放中任意目标 revision 变化都应取消”。 |
| 玩家死亡 | `GameSessionHandler` 1090–1124（`O-PACKETS`）先走死亡表现，再置 Dead、停移动、清效果、发死亡事件；Hero 还停自动战斗。Stop 展示分支尊重 Dead 状态。 | 这些片段没有把死亡映射为退款或清 CD。当前 owner HP/lifeSequence 失效使尚未结算的准备终止，是 NEW 所有权边界；不能把网络未知结果改写成死亡取消成功。 |
| 离图 | `GameSessionHandler` 582–591 | 置 `IsInWorld=false`，匹配 Hero 后清移动和 Buff。仅此处不证明全部施法/CD状态清除。 |
| 入图 | 同文件 563–574 → `MapState.NewInstance` 17–22 → `ComponentFactory.Reset/New` 21–42 → `SpellCasting.Reset` 53–57 | 前台 SN/实例会清 0，但 `Reset()` 返回 true 的组件被保留，字典复用；`SpellCasting` 还缓存静态实例。**不能只靠组件引用不同来隔离旧包。** |
| 入图回调 | `Hero.OnNewInstance` 705–715 → `HeroController.ClearSpellCastStopeds` 438–440 | 另行清移动/Buff/技能修正与停止回调注册。可以可靠借鉴“清前台状态 + 清旧回调”；仍需要当前 NEW 的显式连接/map/life scope，不能从原代码推导已有可靠 epoch 协议。 |

[MapState.cs 15–23](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/MapState.cs#L15-L23)；[ComponentFactory.cs 21–42](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ComponentFactory.cs#L21-L42)；[SpellCasting.cs 53–57](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellCasting.cs#L53-L57)；[Hero.cs 705–715](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/Hero.cs#L705-L715)。

## 3. GS 周期施放：资源不足不等于原子拒绝

这里是独立的 GS 静态归档结论，不是客户端 187 的服务端实现证明，也不是原 701 已经端到端恢复。

### 3.1 必须保留调用条件

1. `5d74f8`（`G-LOOKUP`，1–40）只在 NPC 状态为 `7/8/0xF/0xE/0x10` 时，用有符号 skill WORD、level BYTE 调 `6c0140` 获取当前技能。
2. `5bea98` 1–21（`G-STATE7`）：技能不存在时清当前 skill/level，调用 `5b6276` 后退出。不能将清 slot 等同于资源退款。
3. `5b55b6` 1–14（`G-FINISHED`）做有符号 `NPC[0x18B0] >= NPC[0x18AC]` 比较。它不是当前 NEW 的毫秒钟。
4. 未完成分支 `5bea98` 276–295 先调用 `69c818`；再重读 NPC 状态，并继续特定类型/属性处理。最终 `5bf044` 是否调用 `5b9fb8`，取决于 **当前 tick 恰好等于** 算出的门槛（328–362），不是 `>=`。这与 NEW “now >= due 时结算一次”不是同一语义。

### 3.2 周期成本的真实顺序

[69c818.asm 41–119](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/feature-gaps/blue-boss-cast-state7-20261108/69c818.asm#L41-L119)，`G-PERIODIC`：

- 使用传入有符号 tick 对 18 求余，余数 0 才进入周期扣费；包括 tick 0，不能直接解释为每 18 秒或每 18ms。
- 若备用 skill ID 为正且查找成功，可只为成本选用备用技能/等级；失败则保留原技能。不能把“扣费选择的 skill”当作后续所有效果的 skill。
- 调用 `69ea1c(selectedSkill, npcIndex, level, 0, 1)`：第 4 参数是实际修改模式，第 5 参数是周期分支。
- 返回 0 时调用 `5ab1b0` 请求 action 8，传的是原技能 ID；**这里只证实请求，不能称已进入 FIFO 队列**。调用返回后直接落到 `69ca0c` 读取原技能 flags，没有在此处 return。该 caller 没有显式回滚语句，但本专题尚未闭合 callee 的分支、副作用和后续执行，不能据此断言整个链没有退款，也不能写成“此刻已取消/已死亡”。

[69ea1c.asm 471–547](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/feature-gaps/skill-frame-periodic-gate-20261108/69ea1c.asm#L471-L547)，`G-COST`：

- 进入相应正 HP 成本分支后，比较属性 2 与成本。检查模式不足会直接返回 0；实际修改模式不足则调用属性修改函数，以 mode 0 写 HP=1，把本地结果标为 0，再继续到 MP 分支。足够则以 mode 1 减成本。
- 存在关联对象且 MP 成本为正时，随后比较属性 0xF。检查模式不足直接返回 0；实际修改模式不足则以 mode 0 写 MP=0、标失败，再继续。足够则减成本。
- 周期参数为 1 会跳过对应尾部成本和道具循环；这不表示此前 HP/MP 分支没有发生修改，也不表示完整初始施放只有 HP/MP 两项成本。

这些结论重申已有 GS 成本归档的限制，新增价值是与当前准备/取消/未知结果语义逐项对齐。**不能实现成“先统一验证全部资源，失败完全不变，成功一次性扣费”并称原版等价，也不能把尚未闭合的 action 8 请求/返回路径塞进 NEW `Cancelled` 后自动退款。** 如果将来选择更一致的原子规则，应继续明确标 NEW，而不是篡改原版证据。

### 3.3 完成分支的时间字段不能直接叫通用 CD

`5bea98` 31–116：只有完成门槛成立才进入这一分支，先 `5b6276`，执行部分类型/关联处理，再写 `NPC+0x13A2` 和 `NPC+0x13A4`。后者使用全局帧值，加上 `(技能虚表 selector 0x13 的值 + 属性 0x110 + 关联有符号 byte) × 全局倍率`，保留原 32 位运算。

这能证明字段写在此完成分支中，但此函数后面还有关联回调和链式技能逻辑。尚未把该字段的全部消费者及技能专属/公共/充能冷却对应关系接齐，不能据此断言“所有技能只在完成时开始 CD”，更不能换算为 NEW 750ms。

## 4. 当前 NEW 观察式 300ms 链的精确次序

来源：[PreparedStrike.cs 204–380](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/New_ConfiguredManualLevelCombatSession.PreparedStrike.cs#L204-L380)，`C-OBSERVED`；[WorldCombatCore.cs 88–132](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/All31Combat/core/WorldCombatCore.cs#L88-L132)，`C-CORE`。

1. **协商**：观察式 v2 只接受 schema14，独立 mode/slot，不因出现 schema22 或 schema23 就兼容。300ms 来自 `NewConfiguredObservedPreparedStrikeProtocol.PreparationMilliseconds`（`C-WIRE`），不是原技能数据。
2. **准备**：校验 owner/连接租约、map/epoch、战斗实例、活着的 lifeSequence、无待处理移动、当前位置与目标 generation/revision，捕获 `ObservedCommitContext` 后记 due。此步骤没有施法 HP/MP/气值成本，也没有预占 750ms 攻击 CD。
3. **取消**：精确匹配 scope/sequence，未知或故障时拒绝；settling/observing 时拒绝；尚未进入真正结算调用前，即使 due 已经过也可由串行取消先取得终态。只清 pending 并退休 context。该先后规则是 NEW，并非从原 189 推导。
4. **推进**：先检查未知/故障、时钟、owner 与准备位置、目标存在/存活/generation/revision，再检查 due。所有权或目标失效可在 due 之前取消。`Read` 不触发结算。
5. **到点结算**：设置 settling，调用私有 `AttackOwned`。它先消费会话请求序号、验 scope 与自身存活，保存位置/刷新 owner，再绑定 settlement。不能把所有 `Rejected` 泛称“完全无任何状态变化”；序号和位置持久化可能已发生。
6. **观察式目标位置**：起始 pose revision 必须精确匹配 Store；结算绑定当前 pose revision，保留原 intent 与目标观察上下文（`C-CONTEXT` 17–49）。因此 v2 不是把目标坐标或 pose revision 永远冻结，也不是放弃校验直接追踪任意新目标。
7. **普通攻击 CD/伤害**：core 先验 target life/revision、时钟与 CD，然后取得当前 pose、验距离/伤害参数/几何。构造 Damage mutation 时同时写目标新 revision 与 `LastAcceptedAttackAtMilliseconds=now`；只有精确持久确认后才发布内存状态。普通攻击 CD 常量为 750ms（`C-CONTRACT`），不是原技能 CD。
8. **命中为零仍可占 CD**：core 没有 `damage>0` 才发布的条件；有效的零伤害/未命中若收到 `Committed`，仍推进战斗/目标 revision 和普通攻击 CD。不能把 `miss` 显示成“未发生攻击，可原序号重试”。
9. **未知结果**：保存/提交的异常可能发生在持久写入之后。`OutcomeUnknown` 保持锁定，不转为取消或重新发伤害；退休时也不能将已有未知结果改标成功取消。此为当前 NEW 持久化安全语义，不是声称原版拥有同款机制。

这些源码已经在固定 main 中。单独准备的 6 文件 v2 客户端入口候选不在本提交的已发布/已验证范围内，本节不以其存在提高玩家可达性状态。旧来源中的“future Host integration”等注释也不能代替对当前路由的实际核验；本文不以旧注释否认已有 Host 源码接线。

## 5. 后续移植应如何使用本次差距

| 项目 | 本次状态 | 下一项依据/交付 |
| --- | --- | --- |
| 身份与终态 | 原 SN/instance 回调、独立 Stop 已定位；NEW scope/sequence/Unknown 已有源 | 保留“请求不等于实例、不以 ACK/超时猜成功”；新增技能类型时明确状态和身份映射。 |
| 移动/目标策略 | 原 flags/目标类型分支已定位；NEW 目前只限活敌普通攻击 | 把可移动、可取消、可死目标、可空目标作为独立能力；未取得实际技能数据前不能默认所有技能相同。 |
| 入图/死亡 | 原清前台状态和回调可定位；客户端没有足够证据推断收费/CD结果 | 状态/UI清理与权威结算结果分开。保留 NEW epoch/life 隔离，未知伤害不得重发。 |
| CD | 原独立198/199、两套容器与 GS 完成字段已区分；NEW仅750ms普攻CD | 找到原服务端CD写入/消费/同步的同版本完整链，再决定专属、公共、充能CD的配置和单位。 |
| 资源 | 原客户端只做部分前检；GS周期修改顺序已定位，但不是完整187扣费链 | 继续追初始成本调用者、action8请求的实际分支、资源属性同步、取消后的权威变化；不能先假定自动退款。 |
| 原技能701 | 本增量没有把上述来源接成701完整施放/命中链 | 保持701技能选择、属性、施放、命中、资源与CD为独立缺口，不以掉落、普通攻击或300ms准备代替。 |

验证分层：本轮为**原源/归档静态对照 + 当前已发布源码阅读**。只运行文档 JSON、文本行段、Git blob 和归档显示字节的静态校验。没有新增组件编译/运行证据，没有完整客户端、Host、Godot 或玩家取消/死亡/切图实测。历史组件验证如有，仍只属于其原提交和原范围。

本文件是 FEATURE-GAPS 的新增专题索引，不覆盖原条目及未合并历史分支。发布前应核对当前 main 的引用文件是否变化；若已变化，保留本固定基线结论并另加增量，不将旧行号自动当作新版本证明。
