# 原版功能差距：基线与社交链路

### FG-MAP-ENTRY-001：默认25入口不能由Map8素材或组件替代

[固定b9385d的窄对照](feature-gaps/default-map25-entry-assets-20261112/README.md)：原44按服务器InstGUID/位置选择MapInfo→scene资源；当前fresh默认25及最大导航面中心是明确NEW选择，不能用sidecar的旧camp spawn替代。默认25四核心原字节已核，可直接复用；887纹理目标中125份字节可从既有Map8素材池复用，余762目标/748唯一摘要仅在该明确池未找到。先完成25资源差集及独立预算，再验实际默认入口，不重下大map.json、不借Map8运行窗口、不把组件结果算作完整All31玩家闭环。

**当前main资源复核补记**：[2026-11-16核查](feature-gaps/map25-textures-current-main-20261116.md)已确认Map25 887/887目标PNG均存在、被Git跟踪且SHA-256与IHDR尺寸匹配；旧762/748数字仅表示“不在特定Map8素材池”，不代表当前仓库缺失。当前仍未闭合的是fresh角色出生地图/坐标的原版服务器选择语义及完整Main/Host玩家入口；该资源核查没有改变NEW默认出生点。


### FG-EQUIP-FEEDBACK-003：原装备关页、刷新与失败提示不是同一结果凭据

固定核对 `xinWuLin@68fe13bdd` 与 `jian2Code@28a9d045`；[原字节身份与行证据](feature-gaps/equipment-feedback-return-20261111/evidence.json)。这是[已有装备权威对照](feature-gaps/default-equipment-authority-review-20261110/README.md)的窄补充，不新增装备规则或运行结果。

原[装备详情](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/EquipTip_Single.cs#L1712-L1733)普通分支调用EquipItem后立即PopForm；卸下亦如此。ItemStorage的InvErrorOK仅跟在发送调用之后。原[99/101处理器](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L3074-L3105)只通知OnItemHandler，101另通知SpellInfoRefresh；实际物品创建、移除和更新各有独立处理器。关页或刷新事件本身没有提供持久化成功回执。

原[通用错误显示](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L1433-L1455)另按错误码查询ERROR_TEXT，并可用包内参数格式化后弹泡泡。本次未固定该错误表原文，也未证明某次98/100失败如何对应此通道及物品更新顺序；不能把当前NEW拒绝说明称为原版逐条提示恢复。

当前NEW已有匹配Confirm、root递增、新receipt和物品守恒校验后的领取/装备/卸下成功反馈，不是缺少成功提示。显式返回另经CanReturn门，按CloseTrainingEquipment→OpenInventory触发新的只读请求；View.Open重置本地筛选及页码。此返回策略不等于原PopForm的页面恢复，后续背包读取失败也不能反推已确认装备未保存。Unknown仍锁定，不为模仿原关页时机提前解锁。

已发[组合测试](../tests/qa/inventory-equipment-combinations-20261111/README.md)保留13场景/202断言与14场景/147断言各自的历史范围，397 Golden不相加；页分片检查不是真实显示页返回验收，新发布配方尚未完成端到端执行。后续新增的[当前源码Host/TCP夹具](../tests/TrainingEquipmentReturnHostTcpCurrent/README.md)以20项检查覆盖真实确认后的同owner库存重读及完整Store/inventory摘要一致，并验证超前revision被拒绝且不显示快照；它不实例化Godot Main或手动返回回调，超前revision拒绝也不代表正常会话读取失败。2026-11-17另有[当前源码验收边界记录](feature-gaps/equipment-main-host-20261117.md)：组件回归17项、Host/TCP 20项分别通过，但没有当前Main+live Host的装备流程入口；Unknown仍锁定。本次没有发现有依据的生产缺陷。


## 少林Route4真实角色接续（2026-11-11，核至1e366703）

[入口与最小依赖](feature-gaps/shaolin-route4-owner-20261111/README.md)：原302奖励显式调用SetPlayerRoute(4)；当前真实283 v3已保存Sect1/Route0，293已有真实Store只读计划但无生产提交。下一步是293收据、经验尾链、Host接触与冷校验，不重造planner，不用QA角色跳过转职；Mobile域仍不兼容。附原字节证据及两处旧文档事实纠偏，未运行游戏。

## 原技能身份与移植边界（2026-11-11）

以下专题保留各自固定来源与当时状态，后续进展仅在本索引追加；静态对应、NEW规则、源码接入和玩家验收分别记录。

- [701的原表与Lua身份](feature-gaps/npc701-table-lua-boundary-20261111/README.md)：原ID701对应NPC近外功攻击，空Lua分类不抹掉表内子弹199；已有701/L2敌方参数消费不等于玩家NEW 300ms普通攻击准备，更不是原玩家学习闭环。

- [42的学习条件与等级效果](feature-gaps/wuying42-player-learning-effect-20261111/README.md)：区分教师39/L6前置、表内FormerSkillID38951、42/188/189/190/191关系及等级曲线；首次48级条件以引擎未学等级返回0为前提，不把声望提示或顺序调用当作已证门槛、原子借记或完整施放。

- [42的真实入口与权威owner](feature-gaps/wuying42-entry-owner-boundary-20261111/README.md)：已有显式移动模式K/1–6、187请求、gas3受理及三击源码；当前1级/Route0有限角色域与原48级/Route4冲突。版本化解锁方案是待实现建议，不重造三击，不靠删约束伪装原学习。

- [42真实学习记录与可用性投影](feature-gaps/wuying42-real-learning-projection-20261111/README.md)：补充[已发入口与owner专题](feature-gaps/wuying42-entry-owner-boundary-20261111/README.md)。另一套MobilePractice的2级/Route0 owner已有39/L1学习writer、whole-save和冷载收据校验；peer能力会筛选Learned显示，不能据此判断持久学习已丢失。LearningActor.Skills是生活技能字典，不是42账本。建议从真实收据生成只读、版本化投影，42仍未授权；这项投影尚无实现或运行验收。

- [飞弹55的表值与接入边界](feature-gaps/wuying42-missile55-boundary-20261111/README.md)：五个技能表行都关联55；原子弹数、9×9范围值、五槽身份历史不能直接等同NEW三个ordinal、实际AOE或成功伤害账本。原玩家施放可达性与完整飞弹消费仍未验。

- [无常刀28击退跟进](combat/wuchang28-knockback-followup.md)：GS只确认 `damage_knockback` 行中的Z=1；单位、方向与执行时点仍未知。NEW schema65 profile 默认关闭，仅新鲜显式启动域用临时0.5米直线远离施法者规则；2026-11-17当前源码Host/TCP夹具157项通过，含实际NPC队列位移、回执去重、致死拒绝及冷恢复不重放。它不证明原版语义或Godot画面/游戏内验收。

- [飞弹55后续追踪（2026-11-17）](feature-gaps/wuying42-missile55-followup-20261117/README.md)：补记42/188/189的原始MissileWaitTime 5/3/3及当前碰撞观察切片；不推导单位、55运行时碰撞开关或空DamageNumLimit默认值。82183项只验证观察式移动辅助函数，不是55/42 Host测试；没有足够闭合证据加入真实碰撞伤害。
- [C8生产者与独立模板预算](feature-gaps/missile-c8-budget-producer-20261111/README.md)：后续已定位实际skill的selector70返回值写入C8，收窄上项冻结报告当时的C8未知边界；template+58是另一预算来源。原列名13B0FD7与表virtual48仍缺闭合证据，不能把调用参数−1或空DamageNumLimit当作实际结果，也不能据此给42填入C8值。

KTab数字列空值默认/转换已有第104–107节证据，沿用现有章节，不新增重复综述；已证virtual50不能替代上述待核virtual48。

发布状态增量（核至[a05a61a0](https://github.com/balbalbal-tech/xinWuLin/commit/a05a61a0f0fe379a72d4e64a51d3fcafd81ba551)）：[观察式v2客户端六源与有限QA](qa/observed-prepared-strike-client-r4-20261111.md)已在main，默认仍关闭；旧专题的“未发布客户端候选”保留为固定截点。纯组件及Main摘录检查不等于完整Client/Godot/Host玩家验收，也不证明原701或原42等价。本轮仅静态复核，无新增运行验收。

### FG-GUIDE-1267-LEVEL-20261111：真实1→3入口与同根650

[新增静态对照](feature-gaps/guide1267-real-level-entry-20261111/README.md)：固定54f09真实嵌入表给出1→2扣10、2→3扣20；对应职业1201/1204/1207的70是已有同根XP候选，原1267无1206/1209前置。首次BeginAccept已经写空Genesis，四页ACK不写任务且共享10秒，之后Accept/Visit/Submit形成其余三笔业务交易；分区revision不等于全局root。NEW确定650、原chance0未知、真实玩家升级与Host发奖验收分开。只追加此片段并核最新索引，不替换历史全文。

**2026-11-17只读状态增量**：[独立记录](feature-gaps/quest1267-verified-status-20261117.md)说明新客户端 tracker 可在同一已授权会话显示“上次服务端核验”的1267阶段/进度；写操作开始、root变化或未知结果会标旧/清空，不保存经验/奖励，不做owner rebind。当前源码17项tracker检查与Client build均通过；Main bridge仍受 `RequireDefault1267BridgeComplete` 安全门限制，因此不表示普通用户可见或游戏内验收通过。

## other.txt 载体边界与发布状态增量（2026-11-11，发布截至 `031072598611092e3f40d5339e8a6569fe071e36`）

- [other.txt 结构化载体与完整原字节的边界](feature-gaps/other-table-carrier-boundary-20261111/README.md)：已核32分块及完整压缩/展开载体；7,850行结构化记录的 `opaqueBase64` 为 null，不能视作完整原表已恢复。结论仅限本次检查的载体，不推断所有来源都没有原文件。
- **固定来源与后续状态分开。** 上述施放、服务端副作用、阶段和Content专题仍以 `1a1a5d288a5a1f890e02173223e33e868efef794` 为固定对照；本状态增量不改写其来源、行号或当时的候选状态，也不把Unity客户端与old GS拼成已经闭合的同版本服务链。
- **已发布范围。** 首批4项差距文档已随 [4995797c](https://github.com/balbalbal-tech/xinWuLin/commit/4995797c800e7947c8f47bbf3aef27c63c6d7495) 发布；装备死亡链2份源码及QA已随 [990ba7bb](https://github.com/balbalbal-tech/xinWuLin/commit/990ba7bba1d5cb2b372bc34384e4e116aea4a3a4) 发布；Client4及QA已随 [6ad5a4dc](https://github.com/balbalbal-tech/xinWuLin/commit/6ad5a4dcd315f699f330fdcf073c50bdbc31a562) 发布；Manual2份源码及QA已随 [03107259](https://github.com/balbalbal-tech/xinWuLin/commit/031072598611092e3f40d5339e8a6569fe071e36) 发布。这里仅校正发布状态，各项验证仍限其报告范围，不用发布本身证明完整玩家流程。
- **资源恢复状态已推进。** 44个Lua目标路径、30个唯一blob已在独立本地资源候选逐项物化并核验；这是本地资源恢复，不是Host部署或运行验证。完整other.txt原字节仍缺；CityTour的条件性输入边界与结构化SourceItemCatalog路径继续分别记录。冻结Content报告中的“尚未写回”保留为当时状态。
- **技能与玩家验证分开。** 技能196项纯逻辑检查已独立复核，但Main、Godot及Host玩家链仍未验收；不据此补齐原701、非空CD writer、取消退款或原版完整技能链。此次文档复核没有新增SDK、Lua、Host、游戏或ELF执行。

## Host Content 原字节与入口差距（2026-11-11，固定 main `1a1a5d288`）

- [45项逐项来源与消费边界](feature-gaps/host-content-source-availability-20261111/README.md)：44个Lua路径/30唯一blob已在现有原字节归档精确核验，可恢复但尚未写回；other.txt完整原字节仍待证。CityTour条件性入口与结构化物品发放分别核对，不把Content存在升级为技能或完整玩家验证。

## 技能阶段转换补证（2026-11-11，固定 main `1a1a5d288`）

- [零参数调用的真实 caller 与停止边界](feature-gaps/skill-phase-zero-argument-20261111/README.md)：结束门未通过时的精确阈值路径也调用 `6b421e(...,0,0,0)` 并请求 state8，故零参数不是取消退款的充分证据。CD writer/发送者及立即 selector8 缺原始字节，仍未闭合。

## 服务端副作用与通知顺序增量（2026-11-11，固定 main `1a1a5d288`）

- [原版立即命令、初始资源调用、队列 action 8 与 CD 边界](feature-gaps/server-side-effects-order-20261111/README.md)：区分已发生状态变化、效果尝试与通知提交，不把返回值当作原子成功。
- 已取得 `5ab1b0` 完整归档函数文本；立即 selector 8 映射、`6b421e` 与非空 CD 写入仍未闭合。队列 action 8 不等于立即 command 8，也不等于完整死亡。
- 当前 NEW 300ms 零施法资源普通攻击准备仍是临时规则；本轮只做静态原版对照，未新增组件或玩家运行验证。

## 施放取消与资源顺序增量（2026-11-11，固定 main `1a1a5d288`）

- [独立原版对照：取消、目标失效、死亡/切图、CD 与资源先后](feature-gaps/cast-cancel-resource-order-20261111/README.md)。原客户端 187/189/197 与冷却 198/199 分离；GS 周期扣费不足可能已改资源，不能直接当作原子退款。
- NEW 观察式 300ms 为零施法资源的普通攻击准备；取消、未知结果、750ms 普攻 CD 的提交顺序已按固定源码区分，不称原技能701等价。单独客户端候选不计入已发布/已验。
- 本增量仅静态原源与现有归档对照，未新增组件或完整玩家验证；保留其余历史条目与未合并分支。

## 发布与原版差距补正（2026-11-11，main 截至 `1a1a5d288a5a1f890e02173223e33e868efef794`）

本节优先于下面旧截点，历史正文原样保留。[本轮独立原版对照与证据](feature-gaps/active-lanes-status-20261111/README.md)分别记录原版规则、NEW临时规则、源码接入、组件检查与玩家流程；本轮仅静态核查，没有新增运行验收。

- **技能战斗保持独立主线。** 当前v1的300ms准备/取消与63071/63072客户端、Host源码已经存在；观察式v2的Host63073/63074也已接，但当前Main接收与快捷入口仍只有v1。v2服务端明确限schema14，显式22启动排斥prepared/observed；不将22发布当技能兼容。旧v2窄客户端候选记录保留，Store21/Store21-on22的具体旧产物本轮尚未恢复，不称从未实现或已验证上线。
- **原701的历史停止点已推进。** 有限cache和真实held NPC安装已恢复，base2/effectiveFF保留；不能再概括成仍停Lua或全部NPC安装未做。原技能选择/command3、玩家学习、资源借记、充能/类别冷却及默认玩家整链仍开放。当前来源伤害算术已接权威binding，但角色属性和概率种子含明确NEW规则。
- **任务与装备。** `1a1a5d2` 已发布Host5/Shared3及QA，只有显式22源码准备，默认14不改、无Client Main/UI发布；冷恢复/死亡/换图后的1267 owner续接及实际玩家旅程仍未验收。`6fc34c4` 的默认14升级UI契约修复已有真实客户端组件基线217/候选299检查，不等于Host/Store或完整UI联调。
- **地图。** `8010616` 已发布Map8素材与玩家验证状态：4核心+382PNG实际字节/结构与静态导航核验通过；未运行实际Godot加载和Map25↔Map8玩家切图。后续独立组件编译不代表当前main整包或玩家验收。
- **掉落单列。** Store23死亡→掉落→拾取存储小链及 `96fff828` 回执两源已发布，仍为NEW确定掉落和组件范围，无Host/wire/UI玩家接入；不代替技能战斗。
- **合并边界。** 旧social-boundaries分支已是main祖先；旧lobby-audit分支仍有2个未合分叉提交，保留其9路径，不用旧32行FEATURE-GAPS覆盖当前全文。完整Host未运行且仍缺45项Content；完整Client的OOM停止边界不变，空CI结果不写成通过。

---

## 发布增量校正（2026-11-10，main 截至 `495f08c00`）

本节只校正下面旧截点，历史全文原样保留。提交已发布不等于完整客户端、系统窗口、线上或原版验收；检查数不是独立用户场景数。

- **地图五步现已发布：** `5b599f20a` 坐标草稿356（78文件）、`6041623a7` 排序查询113（78文件）、`6349498a6` 显式重建442（82文件）、`13b37ef91` 精选纯10083＋原生444（200文件）、`3667769ae` 泉州三短标注4824（130文件）。精确依赖按此顺序组合，不再列未发布。757条/79图是来源与真实目录匹配，不是可交互数量；444只覆盖5张代表图、8场景、1920×1440与560×1440。4824主要为逐标记几何断言，实际8流程/14观测，保留6次既有本地PointWalk意图、NPC/Portal事件0，不称完整Main网络或笼统“0请求”。历史输入上限失败、夹具失败及纯10083的外部XDG_RUNTIME_DIR计量限制均保留。
- **战斗最小API7现已发布：** `495f08c00` 仅7份Core/Store生产源码与48份文字证据（55文件），覆盖目标观察35和最终提交上下文56组件。不是v2 Owner、Shared、Host、客户端或launcher上线，不额外开放技能、伤害或默认模式。新当前Chase/Owner组合首轮已编译，但固定获取目标的夹具前提失败，不能列组合通过；独立AI62仍按其原有范围成立。
- **原版伤害与技能边界：** 已有NEW准备攻击可结算已有普通攻击，但原版学习、等级/有效等级、MP及施放资格、原技能伤害公式和权限尚未由这些组件恢复。新固定GS技能来源小包仍是独立待发布审计，不是执行GS或开放玩法。完整当前Host编译的隔离能力探测两次均遇NETLINK_ROUTE权限错误，尚未执行SDK编译；用户已要求搁置该全Host隔离方向，不绕过隔离或将窄组件当全图通过。
- **仍为隔离候选：** NPC标记图层845（15观测）、背包读取失败提示纯195、任务对白展示名纯168等尚未发布；前两者的检查分别不代表所有NPC权限、完整View排版，168不代表原生七页或Main/Host验收。其他未列为已发的旧候选继续依各包范围，不因本次索引自动上线。
- **来源状态补正：** 原Task336/goods门禁26文本包已随 `7d6b907ad` 发布，下面旧段的“未发布”仅属当时截点。结论限已证goods加载/消费与表成员，不扩为完整CanEquip、最终携带实例或购买成功。新技能14文本与任务私有原型复制边界5文本另列候选，不混入该26包。

本截点由协调者核对远端，已查询CI statuses为空不等于CI通过。本次只增补此单文件，不附带来源包、生产改动或旧未发附录。

---

## 最新发布与候选索引（2026-11-10，远端 main 截至 `02cadd487`）

本节优先于下方旧截点；下方历史正文原样保留。**已发布、仅本地提交、隔离候选与运行检查分别记录，检查数量不等于完整客户端、线上或原版验收。** 本次只更新索引，不把尚未发布的来源文档或旧候选附录并入。

### 已发布的增量

- **战斗/技能：** v1 NEW 准备攻击的 route79、Host 窄组件53、Client52与原生45、攻击提示15已发布；默认关闭。v1 可结算已有普通攻击，不是“无伤害状态机”，但不额外开放原版技能伤害或权限。完整 Host、Main、系统窗口及 TCP 验收不能由这些窄检查替代。此前 AI101＋73 已覆盖限定普通试点的手动正伤后返位，旧来源审计提出的下一步不再直接当当前缺口。
- **怪物追击：** [直线恢复检查](../tests/OrdinaryChaseDirectRecovery/RESULT.md)随 `8863de96d` 发布。旧基线59与候选62分开记录，实际 map1 同一 Variant0/tick19 证明完整直线可通行后可直接追击且不多调用 FindPath；动态夹具首败保留。不是所有地图、Host或技能组合验收。
- **任务：** 首职业起点 `1178b3f72`、首任务来源点 `b37aa11f2` 已发布；来源点522项不是522个用户场景。普通对白的[提交状态检查](../tests/TalkSubmitStatus/README.md)171项随 `82f1ef37b` 发布，不增加任务资格或自动操作。
- **地图：** runtime74/300、快照标记285、图例291、来源点298，以及 `a3bbc22ba` 清空筛选106已发布。只读目录、来源点与界面检查不授传送、寻路或交互权限。地图原版精选51仍不能凭目录数量外推所有地图已恢复。
- **装备：** 已发布的登记/攻击输入详情78/130、真实服务端生产链47及旧背包读取、未知结果、返回入口等仍按各原报告边界。下面尚未发布的组合不计入当前线上功能。

- **装备六步已发布：** 退役通知20、领取提示37、槽位65、需求61、原生资料137（仅测试）、显式读取25已依次提交至 main（`3db040499` → `79a611513` → `1f702` → `9f65` → `a08` → `02cadd487`）。退役与领取提示的拒绝及具体授权后成功记录保留，不再列为未发布。静态逐 hunk 组合已核，不等于整体组合运行；137实测960×540，25只证明原生控件几何/指针与窄 Main 方法，不把设置尺寸当精确 viewport 实测。

上述发布截止由远端提交核对；已查询的 CI statuses 为空，不能写作 CI 通过。

### 已验证但尚未发布的隔离候选

- **装备新候选：** 精确原型查询159＋原生26、输入回调生命周期24、只读组合41、页脚24、B入口18、搜索框↓聚焦23均按各独立窄范围验证。↓基线7观察与两处夹具语法修正历史保留，23包含真实键盘与旧代次/旧owner反例；IME仍仅 API/纯逻辑边界，不是系统窗口输入法实测。故障 UI 的38服务＋24原生检查退出曾有资源泄漏警告，不能称无异常。独立 schema20 双同原型训练武器 Store69仅可信存储操作与旧14/15/16/18兼容，不是默认玩家可领取两件、完整装备比较或战斗效果；不得整文件覆盖冻结 schema19 候选。 新的背包禁用原因192组合矩阵已通过纯.NET与窄Main方法检查，保留owner/health getter顺序及原Disabled门禁；不是Godot tooltip或全Main验收。复用日志中native字样已在结果说明更正，旧日志不改。
- **任务候选：** schema19只读176；日志方向选择46、最大6条72、刷新组合44；本地追踪切换47＋原生38，停止显示42＋原生58。停止显示不是放弃任务，恢复仍需既有核验。纯42继承外部 XDG_RUNTIME_DIR 的历史计量限制保留，不能称全部缓存计入目标。新目标已显式隔离。默认1205/1208目标名称纯20＋原生44已通过；两次512 MiB RSS失败保留，唯一获批640 MiB重试通过，组768 MiB、heap384 MiB、60秒与48 MiB累计预算不变。Main Bind调用只静态检查，原生使用合成上下文/回执，不是实服。任务阅读键盘基线26只证明关闭按钮持焦时四键原来不滚动；便捷阅读候选52已通过两个实际viewport，严格限注册的可见启用操作/返回/关闭按钮持焦，本地翻页不操作任务。实际关闭按钮正例与内嵌编辑控件让行反例不是完整Main验收。
- **地图候选：** 坐标草稿356、排序查询113、显式重建442、扩展精选纯10083＋原生444尚未发布。原始758来源点经真实目录核对为757/79图，排除一个实际Monster；不是757个可交互NPC。444仅5张代表图、8场景、1920×1440与560×1440，不是79图原生或全面窄屏验收；纯10083是逐行重复断言且保留外部 XDG_RUNTIME_DIR计量更正。依赖按356→113→442→444精确组合，不把孤立旧View覆盖新View，排除独立229。普通角色自身小地图44也仍为候选。map25三条原版短标注新检查4824通过，主要为几何断言，实际8流程/14观测；6次既有本地 PointWalk 意图、NPC/Portal事件0，不可笼统写“0请求”或完整Main网络。首次来源文件1 MiB上限失败保留，唯一批准1088 KiB重试不改变其他保护。
- **v2技能候选：** Watch35、Final56、Owner247＋边界18、route101＋发布回调退役52、新Shared315、Host49及Client15生产者＋61消费者均为隔离候选。Host完整入口仍仅静态审计，使用固定旧Host通用类型，不是当前全Host编译或TCP验收。这些候选仍引用旧Chase，不能声称已经验证正式AI62的新组合；新增纯CLI/Lobby组件37已通过受控包检查，不是真实认证；客户端原生窄接线54也已通过，编译整个v2 Main partial及实际Life/All31/Lobby组件，完整Main接收准入与transport仍为明确边界。首轮Godot cwd导致身份路径失败、0行为检查，修正仅两个绝对donor路径后通过；不是完整Main、OS输入、TCP或当前全Host验收，正式接线仍未发布。默认关闭，无额外Read轮询、到期解未知锁或隐式权限扩展。

### 原版依据与仍缺的准入条件

独立未发布来源审计已闭合：原GS helper比较 item+0x4dc 阈值与Task336，原Lua将Task336称为“师门威望/师门贡献度”；固定goods加载路径把第8列（零基7）写入该阈值，空单元格由实际整数读取函数返回默认0。0/5/29水火棍、0/8/86锡杖对应两行均为空，因此只在该成功goods加载路径得出阈值0。已找到该goods对象的真实服务端消费门禁和配置商店表成员关系，但尚未证明具体NPC商店可达、购买成功、最终携带实例全部字段或完整CanEquip资格。不能据等级、空列、客户端图标或同名原型宣称恢复全部原版准入。未执行原GS或Lua业务。

下一步分别清偿已验证候选的精确发布、默认入口/真实服务组合及未闭合的原版消费者。触限和被拒目标保留证据，只按对应新授权处理，不以计划、源码哈希或静态组合替代运行结果。

---

## 以下为原样保留的历史正文


## 当前状态索引（2026-11-10，已发布截止 main `a16a684e7`）

先看此索引，再查下方按时间追加的来源记录。**下方旧“当前”、旧拒绝与旧测试状态均保留为历史截点，不自动代表今天。** 本索引不删除历史、失败记录或原始来源；模块通过数不等于完整客户端、线上或原版玩法验收。

### 默认普通双 BAT：当前 schema14

- **战斗与怪物 AI：** 默认角色目录走普通 ManualLevel owner，已有有效命中后的追击/近距反击，以及 map3/1183 的 NEW 主动索敌试点和有限返位；不是纯站桩，也不是 Field V4。实际入口见[启动基线](feature-gaps/ordinary-launch-baseline-correction-20261109/README.md)；本次进一步静态核查见[默认 AI owner](feature-gaps/default-monster-ai-owner-review-20261110/README.md)（本次来源审计包，不算功能发布或运行验收）。
- **装备/背包：** 25 条原版说明已接入，138 投影＋56 原生详情；[原生分片20及窄屏34](../tests/InventoryFragmentNative/README.md)、[本地筛选重置85](../tests/InventoryResetFilter/README.md)、[结果未知提示100](../tests/InventoryTrainingUnknownEntry/README.md)及[结算后返回背包31/窄Main86](../tests/TrainingInventoryReturn/README.md)已发。参见[说明证据](../tests/InventoryOriginalDescription/README.md)与[默认装备权威边界](feature-gaps/default-equipment-authority-review-20261110/README.md)。说明不是耐久、售价或使用权限；默认实际装备服务仍是训练1009。本批准批[装备登记与攻击输入详情78/130](https://github.com/balbalbal-tech/xinWuLin/commit/99630ddc889be3354dea7861fb661663f6176717)与[真实服务端生产链补证47](https://github.com/balbalbal-tech/xinWuLin/commit/697f4326533a62f7cc9514698b18cf2ba1ce94a5)已分别在 main；仍按各窄组件边界，不算完整客户端验收。
- **任务：** [上次确认进度74](../tests/RecordedJournalListProgress/README.md)、[导航不可用理由679＋60](../tests/RecordedNavigationUnavailableReason/README.md)、[当前角色名对白114＋255](../tests/OrdinaryDialoguePlayerName/README.md)已发。默认六任务域与独立1267域不能混用；同NPC重选1205/1208原已可达；[便捷续接入口131/115/33](https://github.com/balbalbal-tech/xinWuLin/commit/34007063c458c64eba89c46acd414d2420452c68)已在 main，完成1204/1207后只主动打开同NPC菜单，仍需自己选择后续任务并确认接取，不新增后端资格。
- **地图：** map25 精选51（481纯/204原生）、菜单键盘98与[返回本图视图151＋178](../tests/WorldMapCurrentContextNative/README.md)已发；[补充精选/同owner地图变化](../tests/WorldMapCurrentContextSupplementNative/README.md)明确边界。此外 `69608ad0b` 的[实体查询 Enter 唯一匹配只读定位259项](../tests/WorldMapEntitySubmitNative/README.md)已发布，0/多个匹配不猜目标；不改变行走或交互权限。本批准批[地图入口只读定位268](https://github.com/balbalbal-tech/xinWuLin/commit/0d63f2dd45c0cf468376f8ad2fe70227f8331735)与[来源点标签481](https://github.com/balbalbal-tech/xinWuLin/commit/a16a684e7e02b3bab6c3a0c5200de0613c9de0d9)已分别在 main。只读目录/视图不授传送、导航或物品权限。
- **原版差距专线：** `72794d42a` 已发布来源、技能生命周期、装备权威等17文件，阅读入口为[技能接线依赖](feature-gaps/default-skill-slot-dependency-20261110/README.md)、[原技能权威对照](feature-gaps/player-skill-authority-comparison-20261110/README.md)、[导航/受击来源边界](feature-gaps/navigation-hurt-boundaries-20261110/README.md)。不是所有历史差距已关闭。

### 独立 opt-in 与尚未发布

- Field V4 的接触停步62与[实际地图9/39导航134](../tests/FieldChaseNativeNavigation/README.md)是独立显式配置/profile 的 owner，不在默认目录角色上自动启用。默认普通追击已有自己的事务与网络生命周期，不能仅开 flag 就迁入 Field 保存状态。
- NEW 玩家准备技能的独立 owner69、当前 Store/目录 owner31、route79 检查已报告，但本索引截点**尚未提交，完整 Host 与 TCP 接线未验收**；不代表按键、完整网络或原技能已默认可用。Host first 曾因夹具未赋值字段 `OnObserve` 触发 CS0649（WarningsAsErrors）止于编译，失败记录保留；仅补显式 null 后 fixed01 组件53项通过，含65源 PE/MVID/PDB身份核验和4份完整 C# 候选语法检查。仍未发布，且不是完整 Host 语义编译或 TCP 验收。任务便捷续接原推送拒绝记录保留为历史，获本次具体批准后原操作已成功；发布状态见上方任务项。技能候选不混入本批。
- 本次来源审计包（不是功能发布/运行验收）： [NEW wire/原技能同步3文件](feature-gaps/prepared-route-wire-source-review-20261110/README.md)、[技能预览不等于获技能2文件](feature-gaps/skill-preview-authority-boundary-20261110/README.md)、[默认 AI 可达性2文件](feature-gaps/default-monster-ai-owner-review-20261110/README.md)。这些是静态审计，不是功能发布或运行验收。

### 仍需分别验收

真实默认 Main 完整构建/系统窗口、端到端网络及持久存档链、原 GS 策略与资源消费者均按各报告单独判断。窄 Main 提取、外围 spy、组件原生输入、独立 profile 或保全源码不能互相替代。历史失败与未完成候选继续保留，不据此重跑已触限目标。

---


本页在 xinWuLin `b40e2c87871573553ad2340f415fc12a3b67d7a2` 上进行静态对照。它是持续差距清单的第一批证据，不是全量功能验收，也不改变运行规则。未执行原 GS 二进制、Lua业务函数或客户端GUI；历史报告中的测试计数不作为本轮测试结果。

## 基线必须分开

本轮已推分支的[简短验证范围索引](feature-gaps/published-branch-scope-20261109/README.md)将Q单次选敌、schema16装备组件、只读任务桥/TLS与地图R格式测试分别列明；所列分支提交均尚非main b40e2c878的祖先；新增地图84条当前源码原生View与装备465条实际Store quick仍各有验收边界，旧UI验收不冒充新源码验收。本批索引另列Esc取消的129新增状态检查、只读任务选择器30项分域验证、schema15到期19组件及底图入口定位64原生检查；Main/视觉、真实事务和原版数据边界仍按各条保留。

- 当前普通启动入口与可玩边界须同时核对[两BAT与服务器启动链](feature-gaps/ordinary-launch-baseline-correction-20261109/README.md)及[README](../README.md)：已发布b40e2c878的默认训练域是NEW职业1/2/3、独立六任务子命名空间、单活动角色会话。此前本页“职业1/2”引用了过时README，现更正；旧1206验收不充当当前全量回归。31张地图配置也不代表全部玩法、职业能力或模型恢复。
- [FEATURE_MATRIX](FEATURE_MATRIX.md) 与 [SOURCE_FEATURE_BASELINE](SOURCE_FEATURE_BASELINE.md) 包含29地图、四角色槽、四人小队等较早NEW发布口径。它们记录另一发布范围，不能直接当作当前普通入口已接通的证明；本次不删改其历史证据。
- `jianxia2` Unity基线 `10997606fbcb870f23762487239e6a5fa9f7db72` 的桩/未迁移结论，不能扩展成“所有原版来源都没有该系统”。本次实际读取的 `jian2Code` 基线为 `28a9d045635b830e32b03ef55364de13c1c4f6d8`，其中存在更完整的组队与聊天客户端代码。
- GS参考基线为 `5988037fa7f800370581c30c23d3b12a37655a9c`。客户端与GS的版本、ID及端到端协议兼容性仍需逐项证明，不因名称相同而默认互通。

## FG-SOC-001：组队容量与真实成员链路仍不等价

**原客户端事实。** [TeamMgr.cs](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/TeamMgr.cs#L5-L9) 定义 `Team_Max_Member_Count = 8`、`Team_Max_Group_Count = 4`，并包含邀请、申请及成员信息处理方法。[GameSession.cs](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L1111-L1177) 包含创建254、邀请256、邀请应答258、申请260、申请应答262、退出264、踢人265、转移队长266、分配设置280的写包路径。发送函数存在不证明当前服务端接受这些包。

**当前实现与GS边界。** [SOCIAL](SOCIAL.md) 明确是NEW四人小队与1810–1813等新增协议，不能视为上述八人原协议恢复。[TeamStorage](../server/GS/WalkStep/NewMobileRuntimeRegistry.TeamStorage.cs) 只恢复新鲜Player的已知团队字段；正团队状态进入 `live_player_team_pool_not_bound` 拒绝，而非使用伪造空池。其 [历史验证](live-player-team-size/NOTE.md) 证明的是新鲜零团队读取/生命周期边界，不是创建、加入、离开或真实成员枚举。

**关闭条件。** 先恢复受生命周期约束的真实团队池及成员归属，再贯通上述请求/回包、邀请确认、队长权限、断线/跨图清理；测试原版容量与分组规则。不要仅将NEW人数上限从4改为8就标记完成。

## FG-SOC-002：团队Lua构造不等于团队业务可执行

[VerifiedMissionTeamEntry](../server-business/ModernLua/VerifiedMissionTeamEntry.cs) 的团队输入是精确路径 `\\settings\\static_script\\lib\\teamfunctions.lua`，不是同名 `script/lib/teamfunctions.lua`。保留资源为11790字节，Git blob为 `9d4da2c58ed10bd46c623853cc60fe0584f8bbb3`；本轮重新计算吻合。见 [原GS路径](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/static_script/lib/teamfunctions.lua)。

[构造适配报告](verified-mission-team/NOTE.md) 只覆盖固定Lua4语法转换和函数定义构造，不调用业务函数。缺少真实团队池、游戏API、完整拥有者和依赖调用链时，不能把19个函数定义存在视为组队恢复。后续移植必须保留精确路径与字节身份，防止两个同名脚本混用。

## FG-SOC-003：聊天配置恢复不等于原聊天发送链恢复

[原GameSession.SendChatMsg](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L881-L900) 使用opcode72，写入有符号频道、目标ObjGUID和打包正文/参数；[ChatSocialHandler](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ChatSocialHandler.cs) 还包含发送与显示路径。NEW社交1820/1821消息不能直接等同这一协议。

[GS chatctrl.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/chatctrl.ini) 本轮直接读取并验证36字节、blob `87dc20a7f0f038855efedb8a98229f008f044946`。TaskValue=2012，Interval=58。[当前配置拥有者](../server/GS/Configuration/New_FixedChatControllerConfiguration.cs) 保留低32位乘18得到1044，并在资源缺失/损坏时拒绝启动；这是明确NEW封装策略，与原缺文件保留构造值的分支不同。

[配置集成报告](player-chat-configuration/NOTE.md) 明确没有执行任务增量/setter、mission回调或发送。关闭差距需分别证明真实Player访问、计时/任务变更、频道与接收人路由及客户端收发；只加载配置不足以关闭此项。

## 本轮验证与后续顺序

1. `jian2Code` 的TeamMgr、GameSession、ChatSocialHandler读取内容重新计算Git blob，均匹配返回身份。GS聊天配置直接读取匹配；保留的团队Lua资源匹配其已固定blob。
2. 当前本地相关链接与源码标记检查通过；详细身份记录见 [静态证据](feature-gaps/social-boundaries-20261108.json)。这些是静态检查，不是多人/网络/完整构建通过。
3. 下一批先补当前普通入口的可达性证据，再实现真实团队池/所有权及原聊天发送链。保持NEW社交实现与原版恢复两条证据链独立，不扩展本轮冻结的技能、NPC及怪物候选。

## 第二批：好友、屏蔽与来源桩边界

本批仍对照同一xinWuLin与jian2Code固定提交，只更新本页与证据；已与背包装备、地图、NPC任务、技能/怪物资料路线核对范围，无文件冲突。没有据此执行社交业务或改动用户关系。

### FG-SOC-004：NEW有向好友不等于原关系记录

[原FriendInfo](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/FriendInfo.cs) 读取关系建立时间、类型及亲密等级；[social_friend](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/social_friend.cs) 序列化characterId、friendId、type、favorability、createTime，并区分temp/formal。类定义不是数据库恢复或服务端行为证明。

当前 [server/Social.cs](../server/Social.cs) 将每个角色的好友存为 `social_friends_v1:<id>` 下的排序ID数组，只允许add/remove，最多100个；[SocialProtocol](../shared/SocialProtocol.cs) 的SocialCharacter仅包含ID、姓名、等级、在线、地图和区域。该NEW路径未携带上述关系类型、创建时间、好感度/亲密字段。本结论仅针对所读实现，不宣称全仓不存在同名字段，也不宣称当前普通BusinessHost入口已经接通该旧GameServer模块。

关闭条件：确认当前普通入口真实拥有者与持久化模型，逐字段找到原版生产者/消费者，再测试临时/正式关系转换、重连和落盘；不能从原客户端字段直接杜撰好感度增长公式或把NEW上限100当作原版上限。

### FG-SOC-005：原客户端屏蔽显示与服务器拒收不能混为一谈

[原Social](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/Social.cs) 分开维护好友、屏蔽、仇人等集合；[FriendsForm](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/FriendsForm.cs) 分别显示好友/仇人/屏蔽项。[GameSession](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L815-L879) 使用384查询好友、385查询屏蔽、386查询仇人、389添加屏蔽；Social使用391删除屏蔽。

[ChatSocialHandler.ShowChatMessage](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ChatSocialHandler.cs#L106-L112) 在缓存前检查 `IsIgnore(sender.guid)` 并返回。这证明一个客户端显示/缓存过滤点，**不能证明GS不发送、不投递或不保存消息**。当前NEW SocialState没有屏蔽集合，FriendChange只有add/remove，不能把删除好友当成屏蔽。

关闭条件：独立确定屏蔽的持久化、收发端执行位置及不同频道规则，覆盖加屏蔽、解除、重连、离线、缓存更新。若采用NEW安全规则，应单独标明，不冒称上述客户端过滤已证明原服务端权限。

### FG-SOC-006：好友申请回调存在，但底层发送仍有空桩

原Social.AgreeApplyFriend/RefuseApplyFriend包含成功后刷新逻辑，但同一固定提交的GameSession.SendGetApplyFriendList、SendAgreeApplyFriend、SendRefuseApplyFriend均为空方法；Social.SendApplyFriend只处理不能添加自己的提示，没有完整申请发送。另一方面SendAddFriend确实发送397，不能概括成“好友发送全部为空”或“完整双向申请已实现”。

关闭条件：区分直接添加397与申请/批准流程，补来源服务端证据后再选择恢复路径。NEW有向add/remove已存在，不因此更改为未经证明的双向同意模型。

本批身份、空方法和当前NEW结构静态核验见 [好友/屏蔽证据](feature-gaps/friends-ignore-boundaries-20261108.json)。未运行GS、客户端UI、网络或存档回放，不提升任何旧验收状态。

## 第三批：坐骑、养成与同名Mount边界

继续使用上述固定源码基线，仅补证据，不修改坐骑规则、装备、移动或技能。范围不涉及其他开发路线的运行文件。

### FG-MOUNT-001：NEW起始坐骑不是原坐骑所有权/经济恢复

[当前GameServer.Mount](../server/Commands.cs) 明确采用NEW规则“每个拥有的角色有起始马”，拒绝死亡角色后保存Mounted布尔值；MoveSpeed按配置的MountSpeedMultiplier计算。[共享协议](../shared/Protocol.cs) 的Mount=1260、MountRequest仅包含Mounted；而 [UnityRuntime](../server/UnityRuntime.cs) 对该操作仍返回 `native_mount_ownership_unresolved`。这些是不同模式的实际代码边界，不能把NEW可切换骑乘等同于原生模式已恢复所有权，也不能据此确认当前普通BusinessHost入口可骑乘。

[jian2Code.ItemMountPrototype](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ItemMountPrototype.cs) 序列化itemTypeID、moveSpeed、itemModeId、durable等字段；[MountStrengthenup](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/MountStrengthenup.cs) 包含强化前后目标、职业、不同材料及数量列表。数据类不提供实际表行、消耗事务或服务端计算证明。关闭差距须补真实物品归属、配置值及服务端交易/耐久规则，不从字段名发明玩法。

### FG-MOUNT-002：养成发送部分为空，但不能概括全部为空

同一固定 [GameSession](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs) 中，SendMountUpdateName、SendMountDomesticatio、SendMountSkillUpgrade、SendMountUnbind、SendMountForgetSkill、SendMountSkillUnlock六个方法为空；不能把界面调用这些方法当作请求已经发出。

反例是 [MountForgeForm.RealSend](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/MountForgeForm.cs#L114-L132)，确实构造647请求并调用AsyncRPCInvoke。因此应逐功能恢复并记录，而非笼统说“所有坐骑功能都无网络代码”。本批只确认代码路径存在，未证明647服务端处理、回包、材料扣除或UI可达。

### FG-MOUNT-003：GS有限步行域与表现树Mount都不能充当骑乘验收

[WalkDispatcher.ClearMode](../server/GS/WalkDispatch/WalkDispatcher.cs) 在相应0x100骑乘标志分支明确拒绝 `Mounted mode helper outside finite on-foot domain` / `Mounted speed branch unsupported after mode clear`。这是所读有限适配器范围，不应通过清标志、改倍速或替换成功返回掩盖未恢复分支；也不能扩大成“全部GS骑乘源码不存在”。关闭条件是补该调用链所需真实状态、所有权、速度和模式转换，再分别测试步行/骑乘及退出生命周期。

[ordinary-mount-manifest-reuse](qa/ordinary-mount-manifest-reuse/README.md) 的Mount指一次同步表现树装载过程中复用manifest文档，证据是地图/actor表现契约及有限Main观察，**不是骑乘或坐骑养成验收**。查找功能时须区分这个工程术语与骑乘Mounted状态，避免用同名文档误关差距。

本批 [坐骑静态证据](feature-gaps/mount-boundaries-20261108.json) 验证来源字节、六个空方法、647正例及当前两类拒绝边界。没有新跑骑乘、养成、GS或GUI测试，旧表现测试保持原范围。

## 第四批：邮件操作与协议目录边界

本批仍以文首固定提交为基线，只读对照邮件，未修改物品、交易或网络实现。

### FG-MAIL-001：同名邮件不等于协议可互通

原 [GameSession](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L902-L978) 的六个邮件发送函数都使用79，再写入子操作：计数0、列表1、取附件2、查看3、写信4、删除5。另一方面当前 [GS协议目录](../server/GS/Network/Recovered_ProtocolCatalog.g.cs) 记录0x69对应C2S_Mail_Operation。这是两个来源的不同标识，不能仅凭功能同名直接连接；本批未证明版本对应、封包层转换或映射关系。

[目录检查器](../server/GS/Network/KProtocolProcess.cs) 明确Executed恒为false；合法且有目录项的帧返回HandlerUnimplemented。因此目录中存在邮件符号不是邮件处理器已执行的证据。关闭条件须补齐相应版本的请求布局、服务端处理、回包与存储链，并验证实际入口，不可把检查器返回改成成功掩盖缺口。

### FG-MAIL-002：发送成功返回不是附件事务成功

原SendWriteMail依次写入收件人数量及UID、物品数量及id/num、票据数量及type/value、标题和正文；调用SendAndDropNetPacket后直接return true。这只证明客户端构包/发送路径，不能证明投递、服务端接受、物品扣减、重复请求防护或离线持久化。[MailInfo](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/MailInfo.cs) 同样只是这些字段的容器。

原SendGetAttchment（原拼写）写入子操作2及传入uint列表；本批不把这些值擅自解释成背包物品ID，也不从发送端推断附件所有权、背包容量或领取原子性。关闭条件应覆盖重复领取、断线重试、容量不足、错误收件人、含附件删除及存储失败；具体处理规则须另有原版服务端依据或明确NEW规则。

### FG-MAIL-003：列表刷新、红点与领取验收须分开

原 [MailHandler](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/MailHandler.cs) 收到GET_ATTACHMENT分支即请求列表并派发MAIL_GET_ATTACHMENT事件；这一分支本身没有核验实际背包变化。列表处理先清空缓存，读取inst_mail及senderName，按未查看或有钱且未取附件条件累加mailNewCount。不能只凭刷新事件或红点消失判定附件到账，也不能把该计数简单等同于全部未读邮件。

当前 [GameUi.Source](../client/UI/GameUi.Source.cs) 与 [GameUi.Adventure](../client/UI/GameUi.Adventure.cs) 的相应初始化路径隐藏$mailMsgHint。这只说明这些HUD路径的显示处理，不证明整个仓库不存在邮箱或所有入口不可达。关闭差距须分别验证实际入口、列表/详情刷新、计数语义与服务端附件事务。

本批 [邮件静态证据](feature-gaps/mail-boundaries-20261108.json) 核验3份原版源码的Git blob身份、六个发送操作和当前目录边界；没有发送邮件、领取附件或运行GS/GUI测试，不提升任何运行验收状态。

## 第五批：仓库容量、游戏内银票与锁状态

本批只读仓库来源，不修改存取、装备、NPC或账号设置；所述Bank是游戏内仓库操作，不是现实银行账户。

### FG-STORAGE-001：35格一页不等于仓库总容量，NEW24槽不等于原版解锁

原 [WarehouseBagForm](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/WarehouseBagForm.cs) 以 `(m_page - 1) * 35` 定位页，以GetBankCapacity判断每格锁定，下一页上限取容量除35向上取整。因此35是该UI页大小，不能据此认定所有角色原版容量固定35。原 [WarehouseForm](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/WarehouseForm.cs) 打开主包、副包、仓库子窗并传递npcGuid，只证明客户端组织与上下文传递，不证明服务端距离或身份校验。

当前 [OrdinaryStoragePolicy](../server-business/Online/OrdinaryStorage/OrdinaryStoragePolicy.cs) 明确为new-ordinary-storage279-24-singleton-v1：Capacity=24，完成279记录及对应任务位共同解锁；Admitted要求数量1、代际1并满足既定来源/归属分支。不能因为UI保留35个原模板格就改业务容量，也不能把NEW解锁当成原任务恢复。[北站说明](NorthStorageNpc/README.md) 已明确旧805开箱链、密码、费用和复活点未恢复；本批仅引用这份历史差异说明，未重新执行其中原GS脚本或历史TCP断言。

关闭条件：另行证明原版容量增长、准入物品、解锁链及服务端NPC约束；保留当前NEW政策标识、归属和收据验证，不能用原UI页数覆盖当前业务规则。

### FG-STORAGE-002：物品存取协议不含原游戏内银票存取

原 [GameSession.BankCurrency](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L1500-L1514) 使用496，写入isToBank、ulong chequeNum和objGUID，异步读取整数结果为0才调用回调。WarehouseBagForm显示ChequeType.BankGold；这些证明客户端操作结构，不证明原服务端金额上限、余额原子更新或重试规则。

当前 [OrdinaryStorageProtocol](../shared/OrdinaryStorageProtocol.cs) 明确为NEW2420/2421/2422，Transfer请求携带实例、数量、代际、双revision、session和存入方向；不能将其中Deposit布尔值解释为已实现BankCurrency。当前 [OrdinaryStorage界面](../client/UI/GameUi.OrdinaryStorage.cs) 明确先禁用未恢复的原操作，包括原货币存取，仅开放NEW物品存取。关闭条件应独立取证原货币种类、单位、上下限、余额/仓库更新和错误回包，再评估实现，不能从物品事务成功扩张验收。

### FG-STORAGE-003：Unlocked不是密码解锁证明

原GameSession包含BankUnlock491、BankLock492、BankSetPWD493、BankModifyPWD494、BankClearPWD495。前四者有异步结果处理，ClearPWD只发送；不能将发送动作当成清除成功。WarehouseBagForm.RefreshLockStatus按两个Hero标志显示锁图标，也不能把图标当作服务端权限决定。

当前OrdinaryStorageState中的Unlocked与OrdinaryStoragePolicy的279进度准入相对应，不应推断为上述密码认证状态。OrdinaryStorage界面将密码子窗与$bank隐藏、输入框不可编辑。恢复前须分别明确仓库资格、锁状态、服务端授权及生命周期；禁止为使界面可用而默认接受任意密码或将锁图标改成成功。本批未读取、写入、传送或保存任何实际密码，也未执行任何锁状态变更。

本批 [仓库静态证据](feature-gaps/storage-boundaries-20261108.json) 核验3份来源blob、6个Bank发送函数及NEW容量/准入/界面边界。未跑存取、货币、密码、GS或GUI测试；既有历史验收保持原范围。

## 第六批：商店预览、计价与回购事务

只补来源及验收边界，不修改商品、价格、货币、交易或NPC入口。

### FG-SHOP-001：原发送路径与只读预览不是同一能力

原 [GameSession](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L1572-L1639) 的NpcShopBuyItem使用499并传npcGuid/shopItemId/buyCount，NpcShopSell使用497并传npcGuid/itemSlotType/itemSlot/itemCount，NpcShopBuyBack使用498并传npcGuid/index；三者都在异步整数结果为0后触发UPDATA_CHEQUE及回调。NpcShopGetSoldItems使用500，逐条解析返回的物品文本。它们证明客户端存在发送与响应处理，不证明当前服务端已接受或原版事务已复现。

当前 [SourceFixedShopPreviewWire](../shared/SourceWorld/SourceFixedShopPreviewWire.cs) 明确是NEW只读协议2990–2994，页面CanTransact恒为false；[目录](../server-business/Online/SourceFixedShopPreviewCatalog.cs) 明确没有物品分配、Lua、事务或实时目标权限。[生产预览处理](../server-business/Online/BusinessServer.SourceFixedShopPreview.cs) 对目标归属、生命周期、选择域与接触距离做校验，但这些保护只读预览，不能被解释为开放原交易。关闭条件须另行恢复并验证权威货单、货币、物品归属、容量、持久化及重复请求处理，不能只解除按钮禁用。

### FG-SHOP-002：回购显示价不是服务端扣款依据

原 [NpcBackBuyForm](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/NpcBackBuyForm.cs) 把物品数量同时传作数量上下界，以100000作为BuyData的basePrice，以itemSellPrice作为singlePrice。原 [BuyCostForm](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/BuyCostForm.cs) 显示basePrice + singlePrice × 当前数量。确认回调仅在count非0时调用NpcShopBuyBack，网络请求传商人GUID和slot.nIndex，不发送这个显示金额或count。

因此不能把100000直接定为当前服务端回购手续费，也不能假设界面数量可改变服务端回购数量。关闭条件须补原服务器列表索引绑定、过期/重排、物品数量和实际计价证据，验证同一玩家不同商人、出售后列表变化、连续回购及断线重试。当前 [OriginalShopPresentationView](../client/UI/OriginalShopPresentationView.cs) 已写明“回购记录尚未接入”和“空布局不代表没有已售物品”，不应把空布局当零条真实记录。

### FG-SHOP-003：保留已证明的Sale来源，不倒退为原始表缺失

[既有来源契约](OriginalShopPresentation/SOURCE_CONTRACT.md) 已明确较晚的buysell/goods恢复及Sale30静态索引、空数量默认1证据，较早“缺少buysell”的说法仅属历史。本批不重新执行该原件证明，也不重报其旧行数为本轮测试；更不能把本批新增差距写成上述原始输入仍完全缺失。

同一契约仍区分客户端uiType筛选与GS Sale编号，且实际扣款、完整物品构造和服务端OpenForm映射没有因此获准。当前OriginalShopPresentationView的确认按钮仍为OriginalShopTransactionBlocked并禁用。原表、布局、静态Sale关系与交易端到端验收必须分别关闭，避免用只读界面完成度代替经济系统完成度。

本批 [商店静态证据](feature-gaps/shop-boundaries-20261108.json) 验证3份来源blob、4个发送函数、回购显示参数及当前只读边界。未购买、出售、回购或执行GS/GUI测试。

## 第七批：帮会权限、容量与宴席依赖边界

本批只读帮会相关来源，仅新增差距文档，不修改社交、技能或任务运行代码。

### FG-GUILD-001：客户端权限请求不是服务端权限检查

原 [GameSession](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs) 包含创建290、邀请294、邀请响应296、申请298、离开302、踢人304、升职306、转让308、解散310以及设置权限329。SendSetGuildPermission写入guildId、byte条目数及每个职位/uint权限值；这证明客户端请求结构，不证明服务端认可调用者身份、职位、位掩码或条目数上限。不能根据客户端可传任意字段就实现无权限验证的服务端操作。

当前 [NEW社交协议](../shared/SocialProtocol.cs) 的SocialState包含好友、小队、邀请和交易，没有帮会状态；此结论仅限该协议，不能扩大为整个仓库没有任何帮会来源。关闭条件须先补对应版本的权威帮会/成员持久化、职位权限判定、邀请生命周期及转让/解散原子性，并核验过期成员与离线操作。不能把NEW小队换标签视为帮会完成。

### FG-GUILD-002：人数上限来自等级表，不从小队容量推断

原 [GuildSimpleData.Load](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GuildSimpleData.cs) 读取GuildInformation及成员数，再按guildInformation.Level查tblGuildLevel，使用peopleupperlimit设置m_memberCountMax。它还读取fundPool、创建时间和guildWarTimes。这是客户端展示数据来源，不证明各等级实际表值、资金变更权限、升级条件或帮战额度执行。

关闭条件须固定真实等级表行、服务端容量与升级规则，分别验证列表展示和加入时的权威上限。不能借用NEW四人队伍或原八人小队容量补默认值，也不能把字段存在当帮会资金/战争业务已完成。

### FG-GUILD-003：GS目录与宴席构造不构成帮会可玩链路

当前 [GS协议目录](../server/GS/Network/Recovered_ProtocolCatalog.g.cs) 有0x48的C2S_NewTongHanlder（保留原拼写），但 [检查器](../server/GS/Network/KProtocolProcess.cs) 的Executed恒为false，目录命中仍是HandlerUnimplemented。没有证据将此编号直接等同于上述客户端290–329；相同帮会概念不是版本或封包兼容证明。

[VerifiedTongFeastDependencyEntries](../server-business/ModernLua/VerifiedTongFeastDependencyEntries.cs) 明确只固定宴席构造依赖；[既有报告](logout-tong-feast-leaves/REPORT.md) 的12项历史检查只证明构造和保留函数引用，未执行logout、宴席、任务变更、relay、原GS或PC50分派。本批未重跑这些检查，不将旧计数作为新通过结果。关闭条件须对真实成员/帮会状态下的业务执行另建证据，不能把Include成功或捕获tf_PlayerLogout引用当帮会功能恢复。

本批 [帮会静态证据](feature-gaps/guild-boundaries-20261108.json) 核验2份原客户端blob、11个请求函数、等级容量引用及当前受限边界。未创建/解散帮会、修改权限、运行宴席、GS或GUI。

## 第八批：生活制作、原配方与资源核验边界

本批仅审计固定基线，不修改制作或任务规则；尤其不将任务282前置产出等同于任务282完成。

### FG-CRAFT-001：配方字段不等于全部生产系统已恢复

原 [LifeMakingSkill](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/LifeMakingSkill.cs) 对auto_life_making_skill序列化产物、完美产物概率、绑定、材料及数量、钱、精力、经验、学习等级、有效期和制作时间等字段；[ProduceSkill](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ProduceSkill.cs) 则是另一张auto_produce_spell表，关联spellID/spellLevel及消耗/奖励列表。类名相近不能证明二者与GS recipe.txt的ID或执行机制一一对应。字段存在不提供真实配方值、概率算法、时间单位或服务端扣费规则。

当前 [OrdinaryCraftingCatalog](../server-business/Online/OrdinaryCrafting/OrdinaryCraftingCatalog.cs) 仅固定配方1窝头：原MakeTime54、精力2、经验0、产物(1,1,1)，来源材料/工具数量为空；原usable最大叠加999。不能擅加材料门槛，也不能把这一配方推广为全部生活技能或原概率产物已实现。

### FG-CRAFT-002：已可制作的NEW规则必须保留标签

当前 [OrdinaryCraftingModels](../server-business/Online/OrdinaryCrafting/OrdinaryCraftingModels.cs) 明确初始精力100、成本2、DurationMs3000和128回执上限，政策名包含new-known-ordinary-recipe1-stamina100-reserved2-3000ms-singleton-v1。[产出服务](../server-business/Online/OrdinaryCrafting/OrdinaryCraftingService.cs) 创建Quantity=1，并以真实完成回执验证IsOwnedProduct；原最大叠加999不代表当前已经支持堆叠。

[既有说明](OrdinaryCrafting/README.md) 明确54到3000毫秒是NEW时间映射，关闭窗口不取消、离线不完成、未实现被动精力恢复或吃窝头恢复精力。本批没有重跑其历史TCP/GUI测试。关闭原版差距须另补原生时间单位、技能授予、精力恢复、产物堆叠和中断行为证据；不得只把NEW标签删掉或把原表字段直接当运行效果。

### FG-CRAFT-003：当前文件哈希匹配不等于启动函数执行哈希校验

本批逐字节核对 [资源清单](../server-business/Online/OrdinaryCrafting/Resources/source-manifest.json)：recipe.txt、skills_compose.txt、usable.txt的长度与SHA256均匹配；前两份有已记录Git blob且重新计算匹配，usable清单仅记录累计资源来源，本批不补造其远端Git身份。

但固定基线的OrdinaryCraftingCatalog.Row虽接收expected字符串，函数体只读取资源、解码和取行，**未使用expected或显式比较完整文件哈希**；Require验证的是选取字段。旧README“启动时校验三个完整文件哈希”的表述不能仅由此函数证明。这里限定为该函数与文档差异，不声称已排除其他启动层/打包层校验，也不声称发现资源篡改。

关闭条件：追踪实际资源加载与部署链，补完整字节身份校验和变异负测，覆盖所用行未变而其他字节改变的情况。当前静态哈希匹配只证明本次检查的三份资源，没有运行启动、变异或冷重载测试。本批不改变既有资源、规则或验收记录。

本批 [制作静态证据](feature-gaps/crafting-boundaries-20261108.json) 记录2份原客户端blob、3份当前资源哈希、NEW规则及Row参数未使用的检查，未执行制作、任务、GS或GUI。

## 第九批：车夫、静态出口与有限跨图

本批只读旅行来源，不改地图运行代码、资源校验策略或启动参数。

### FG-TRAVEL-001：车夫窗口名称不能替代实际发送路径

原 [GameSession](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs) 的SendTeleportInstance为151、SendTeleportByCoachman为155，两者均写入objGuid/funcId/tpId；SendTeleportInstances为152，写入transmitID/isByQuest；SendSwitchMapLine为149，写入lineId。函数名称相近不代表这些请求互换。

尤其原 [CarDriverTeleportForm.OnOpen](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/CarDriverTeleportForm.cs) 实际调用SendTeleportInstance，即151，不是名称看似更匹配的SendTeleportByCoachman。该窗按NPC entry匹配npc_function，再按funcParam与transmitFolder关联ItemTransmit并取transmitPlace。此事实不证明155死代码，也不证明所有车夫入口都走151；不能仅凭窗口或函数名移植。关闭条件应逐入口核对实际调用、表关联、目的地和服务端校验，避免把传送ID误当地图ID。

原 [NpcTeleportData](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/NpcTeleportData.cs) 同时有transmitPlace、funId和mapId，进一步提示这些字段须保留区别；它本身不提供有效目的地或费用规则。

### FG-TRAVEL-002：有限NEW门派往返不是全车夫系统

当前 [FactionTravelProtocol](../shared/FactionTravelProtocol.cs) 明示NEW有限往返2440–2445，政策new-faction-shaolin-roundtrip-v1及to-shaolin/return-departure；不是上述原151/155协议恢复。Ready包含地图、profile、加载token等上下文，注释明确token/Ready不授予所有权，服务器仍复核当前连接。不能把单纯场景加载完成当传送权限成功。

[既有少林客户端说明](shaolin-travel-client.md) 区分ACK丢失后的原操作查询与新请求，静态泉州出口则只显示提示，不替换为少林、不发送旅行Commit。这里保留其历史范围，不重报旧图形验收。关闭原版差距须补完整车夫目的地、费用/等级/任务准入及服务端迁移行为；有限往返可用不能概括31张地图均可旅行。

### FG-TRAVEL-003：自动触发、地图指南与原脚本执行分开

[25↔8传送门说明](mobile-portal-travel/NOTE.md) 明确：权威位置通过移动管线进入半径2后自动启动是NEW临时规则；原静态对象的triggerRadius、playScript16并不证明原触发实现，未声称原Script16已执行。源/目标生命周期和恢复约束不能因来源点位存在而省略。[完整worlddb静态解码](feature-gaps/quanzhou-script-scope-20261109/audit-summary.json)限定泉州map25为spawn281/282/283，对应prototype1167/1166/1165及playScript16；373属于其他地图的12个传送prototype，不能套用于泉州。已核script.bin907项均skills/、lua bundle7项，仍未证明SObjPlay到FX绑定，不据此推断原版无特效。

[地图/返程指南](mobile-map-travel-guide/README.md) 则是只读说明，打开关闭不发传送或移动请求，返回角色列表也不等于回城。它与上述有限门派往返、传送门属于不同模式/入口，不将各份历史文档的能力混合成一个全量当前承诺。关闭条件应在实际选用运行模式上分别验证触发、迁移、重连、旧消息和返程，而非仅看有地图名、标记或菜单。

本批 [旅行静态证据](feature-gaps/travel-boundaries-20261108.json) 核验3份原客户端blob、4个发送函数、车夫窗口实际151路径及当前NEW协议边界；未跑移动、跨图、恢复、GS或GUI，不新增运行时资源哈希检查。

## 第十批：PK模式、切磋及取消路径

仅记录玩家对战入口证据，不修改战斗、怪物AI、技能、资源或运行权限。

### FG-PVP-001：请求存在，不代表取消真正发出

原 [GameSession](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L1278-L1300) 的SendDuelRequest创建469、写入目标GUID并调用SendAndDropNetPacket；SendArrestRequest同样发送698。相反SendDuelCancel只调用NetPacket.New(472)，SendArrestCancel只调用NetPacket.New(701)，这两个方法体没有发送调用。它们并非严格空方法，不能误记为“什么也没做”；也不能因方法名Send或创建了包就认定取消已送达。

关闭条件：继续追踪该版本的包工厂副作用、完整调用与接收链，证明取消的实际线路，再实现并验证请求/拒绝/取消/过期/目标离线。这里仅定位两个方法体缺少显式发送，不推断整个客户端不存在别的取消入口，也不声称469或698在当前服务端已经可用。

### FG-PVP-002：PK模式界面限制不能替代服务端敌我规则

原 [PKModeView](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/PKModeView.cs) 从Hero.GetS32Value(17)取当前模式，排除它后列出候选；其中4、5直接使用枚举数值，本批不擅自命名。选择时在地图166提示不能切换，其余路径发送160及sbyte模式，通过AsyncRPCInvokeAndCheck后显示成功。

这只证明客户端筛选、地图条件与请求，不证明服务端所有地图限制、阵营、帮会/队伍关系、误伤、罪恶值或玩家伤害规则。关闭条件应取证服务端模式状态与目标合法性判定，验证绕过客户端限制时仍正确拒绝；不能用界面下拉选项替代权威权限。

### FG-PVP-003：怪物战斗和原PK目录不等于多人对战

固定基线 [README](../README.md) 明确普通启动是单活动角色会话，不是多玩家共享世界。旧 [GameServer.Cast](../server/Commands.cs) 的非UnityCombat分支对攻击目标查_monsters，治疗只允许自身/默认目标；它不构成玩家对玩家攻击实现。此结论限定所读分支，不能覆盖其他战斗入口或否认原版PK来源。

[GS目录](../server/GS/Network/Recovered_ProtocolCatalog.g.cs) 有0x2b的C2S_PK，但 [目录检查器](../server/GS/Network/KProtocolProcess.cs) 的Executed恒为false。它不是客户端160/469与服务端互通证明。关闭差距须分别建立共享世界会话/目标所有权、PK状态和切磋生命周期、权威伤害与断线清理，再做真实双角色链路验证，不应把单角色打怪验收扩张成PVP已完成。

本批 [PK静态证据](feature-gaps/pvp-boundaries-20261108.json) 核验2份原客户端blob、两项真实请求/两项仅建包取消、模式160与地图166边界及当前有限实现。未发送切磋/追捕、切换PK模式或执行战斗、GS、GUI测试。

## 第十一批：玩家交易、锁定与确认

仅对照游戏内物品/虚拟货币交易，不发起交易，不改装备、存储、多人会话或资源策略。

### FG-TRADE-001：原锁定和确认是分开的请求

原 [GameSession](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs) 有交易申请457、报价同步460、锁定462、确认464、取消466。SendTransactionSync先写isPut/isCheque，物品分支写itemSlot/itemCount，票据分支写type/value；不能把itemSlot直接当当前NEW实例ID，也不能把多种票据简化成同一种金币后称原版恢复。锁定和确认分别调用AsyncRPCInvoke，不是同一个步骤的两个名称。

当前 [SocialProtocol](../shared/SocialProtocol.cs) 使用NEW1830–1835，报价包含实例ID/数量与Gold，确认携带TradeId和Revision，没有相同的独立原462锁定请求。关闭差距应先证明原交易状态机、槽位身份、币种和双向确认规则，再选择恢复或保留明示NEW行为；不能只修改opcode数字对接。

### FG-TRADE-002：当前NEW防换物逻辑存在，但不证明原交易互通

当前 [Social.OfferSocialTrade/ConfirmSocialTrade](../server/Social.cs) 检查当前Revision，报价变更递增Revision并清除双方Confirmed，双方确认当前版本后才进入CommitSocialTrade；校验拥有、数量、已装备状态和报价内容变化。这些有限NEW保护不能因“尚非原版”而忽略，也不能被直接当作原服务器同等规则的证据。

该文件的NEW限制还包括每方最多8项、同地图同zone、6单位距离及同账号拒绝。[既有SOCIAL说明](SOCIAL.md) 标明本地重建规则和非原opcode，测试范围不能越过这个声明。关闭原版差距须补原版容量、距离、身份与事务规则，并分别测试报价后换物、过期确认、断线与存储失败；本批只读代码，没有重新执行这些场景。

### FG-TRADE-003：关闭窗口的取消与最终交易结果必须区分

原 [TradingForm](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/TradingForm.cs) 在打开时设m_isTrading=true，收到TradeCancel事件设false；关闭时仅在仍为true才调用SendTradingCancel。这是有条件的客户端取消路径，不证明关闭时服务端一定取消，也不能以窗口消失判定交易完成或资产未转移。

当前 [UnityRuntime](../server/UnityRuntime.cs) 对TradeInvite/Respond/Offer/Confirm明确返回native_trade_host_unavailable；而 [普通入口说明](../README.md) 是单活动角色、非多玩家共享世界。应区分旧NEW GameServer实现、原生模式拒绝与普通入口实际能力，不能把一个模块存在概括为当前普通入口已可双人交易。关闭条件须用实际选用模式的两个权威角色验证请求、持久化结果、断线恢复和客户端终态，而非复用单角色背包验收。

本批 [交易静态证据](feature-gaps/trade-boundaries-20261108.json) 核验2份来源blob、5个原请求、条件取消和NEW版本确认边界。未交易、运行双角色、GS或GUI，未新增运行检查。

## 第十二批：死亡复活类型、消耗与生命状态

仅对照复活入口，不改技能、怪物、死亡处理、数值、资源或运行策略。

### FG-REVIVE-001：Default不是所有复活类型的替代

原 [ReviveType](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ReviveType.cs) 顺序为InSitu=0、Lossless=1、Default=2、Private=3、AvatarItem=4；原 [GameSession](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs) 的SendPlayerRevive发送159及sbyte类型，SendPlayerAcceptRevive另发158且不写类型。本批未证明每个枚举值都可由当前界面触达或被当前服务器接受，不能把158与159视为同一动作。

原 [RelifeForm](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/RelifeForm.cs) 按MapSpecial.rune_type_revive切换显示；付费入口先检查rune_type_revive[0]/rune_num_revive[0]的物品是否足够，再发InSitu，普通入口发Default。该客户端检查不证明服务端真的扣物、原地复活位置、死亡惩罚或原子性。关闭条件须补类型对应的权威条件与事务，不应让所有类型都复用免费Default成功返回。

### FG-REVIVE-002：替身道具界面的倒计时与地图允许项仅是客户端证据

原 [AvatarReviveForm](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/AvatarReviveForm.cs) 初始化倒计数300、按1秒重复更新；地图allow_revive_type不含4则关闭，并按m_needOpenRelife回到RelifeForm。点击道具选项发送AvatarItem，再关闭且不打开普通复活窗。它只证明本窗选择/显示流程，不证明服务器倒计时、替身消耗或成功回包，不能由窗口关闭推断玩家已活。

关闭条件须独立核对服务端允许类型、实际道具归属与消耗、拒绝/超时后界面恢复；不能借用其他地图参数或默认300秒作为服务端全局规则。

### FG-REVIVE-003：当前有限复活政策与生命状态回包应分开验收

旧 [GameServer.Revive](../server/Commands.cs) 的非UnityCombat分支回SafeSpawn并补满HP/MP；[ReviveUnityPlayer](../server/UnityCombat.cs) 在死亡动作锁解除后回配置出生点、补PlayerMaxHp并增加代际。它们不是所有运行模式通用的原版规则。

[练习模式启动说明](mobile-player-revive/LAUNCH.md) 明确另有NEW原地HP50/100、保留MP/AP的有限政策。而当前 [MobileBootstrapClient.HeroLife](../client/Networking/MobileBootstrap/MobileBootstrapClient.HeroLife.cs) 发送Default后进入Reviving，需要实际复活通知及正HP证据才能回Alive；BladeRoot还有其特定HP契约，不直接沿用练习模式结论。

[原有限消费者报告](mobile-player-revive-network/SOURCE.md) 明确172仅携GUID、不补资源，159没有SN/ACK；本地身份/FIFO约束不是任意旧172跨第二次死亡的完整证明。该报告是历史范围，本批不重跑其测试或声称旧待验项目已完成。关闭原版差距须在所选实际模式逐项验证类型、位置/资源、消息顺序、重复请求、断线与旧死亡消息，不以收到172或按钮关闭作为复活完成。

本批 [复活静态证据](feature-gaps/revive-boundaries-20261108.json) 核验4份原客户端blob、枚举/发送/界面条件及当前双证据Alive边界。未执行死亡、复活、扣物、GS或GUI测试。

## 第十三批：掉落归属、拾取与物品来源查询

仅审计掉落到入包之间的移植边界，不改怪物死亡、掉率、物品或资源策略。

### FG-LOOT-001：显示模型、拾取名单和真正入包是三层证据

原 [CDropItemData](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/CDropItemData.cs) 包含playerCanPickUp列表和lootProtectedTime；本批没有从字段名推断时间单位、归属计算、超时开放或服务器执行规则。原 [DropItemModle](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/DropItemModle.cs) 只将itemTypeID关联resourceID，模型资源关联不授予拾取资格或物品所有权。

原 [GameSession.SendPickupItem](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L1693-L1701) 发送381、GUID和整数-1，使用5f的异步调用参数且回调体为空。本批保留-1为未知字段，不将它擅自解释为“全捡”或数量；回调为空也不证明其他属性同步没有处理。关闭条件须追踪服务端参数、掉落拥有者/保护期、容量与入包回包，不能以模型出现或RPC完成视为到账。

### FG-LOOT-002：已有精确三元组查询不能直接生成物品

当前 [SourceMonsterDropItemReferences](../server-business/Online/SourceMonsterDropItemReferences.cs) 返回精确Genre/Detail/Particular候选，明确区分无解码匹配、唯一与歧义，RuntimeEnabled恒为false；不是死亡钩子或物品创建授权。

[NativeLookupProjection](../server-business/Online/SourceNativeItemLookupProjection.cs) 另行保留原始、截断和查找三元组：Genre/Detail缩为byte，Particular缩为ushort，再在截断后(2,14)/(1,6)分支置Particular=1。此投影仍RuntimeEnabled=false，不改变原精确查询、不选首个候选。移植时不得把精确无匹配等同原生查找失败，也不得默默归一化后消除歧义。

[既有静态来源报告](source-monster-drop-item-reference/README.md) 与 [键投影说明](source-monster-drop-item-reference/native-key-projection.md) 已记录这些证据；本批只核对当前实现边界，不重报历史全表计数或执行原二进制。下一步应补真实原生表填充、重复项优先级、分类初始化和实例归属事务，不是简单将RuntimeEnabled改true。

### FG-LOOT-003：旧NEW战利品与普通入口能力不可混用

旧 [GameServer.Commands](../server/Commands.cs) 的怪物死亡路径创建60秒NEW战利品，Pickup检查存活、存在/过期、距离、背包容量，加入物品/金币后保存；其所读Pickup方法没有消费上述原playerCanPickUp/lootProtectedTime字段。这仅说明该旧分支，不能推断所有现有掉落入口都缺保护期或归属规则。

[共享协议](../shared/Protocol.cs) 使用NEW1252及LootId，而 [UnityRuntime](../server/UnityRuntime.cs) 对Op.Pickup明确返回native_item_effect_host_unavailable。因此旧NEW分支、原381请求和普通入口的具体任务掉落须分别查证。关闭差距须以目标模式验证竞争拾取、防重复、过期边界、背包满和保存失败，不用单次击杀或原表查询代替物品入包验收。

本批 [掉落静态证据](feature-gaps/loot-boundaries-20261108.json) 核验3份原客户端blob、381请求布局、归属/模型字段和当前查询/投影限制。未击杀、拾取、生成物品、运行GS或GUI。

## 第十四批：施法身份与冷却储能

服务技能/战斗后续移植，仅补来源对照，不改其代码或冻结候选。原版查询组件存在不等于已接Host/AI，更不能登记为可玩技能。

### FG-CAST-001：技能ID、请求序号和施法实例不可混用

原 [GameSession.SendSpellCast](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L574-L596) 先FlushAllPathFrags，再发送187：spellID、spellSN、targetGuid、tgtEffPos、SpeedSyncInst及真实位置/方向。中断189则只写ulong spellInstGuid。请求序号、技能ID、目标GUID与已接受施法实例是不同身份，不能以技能ID直接填中断实例，也不能忽略移动上下文。

[当前有限消费者](../client/Networking/MobileBootstrap/MobileBootstrapClient.CombatPractice.cs) 对188的SpellSerial、Error、InstanceId作关联检查；这个有限客户端入口不是任意原技能已获准的证明。关闭条件须对每个接入技能完整验证请求→接受/拒绝→实例→中断/结束生命周期、旧消息和移动同步，不凭动画播放或配置命中标记原技能恢复。

### FG-CD-001：原客户端冷却包含储能与修正，不是单一截止时间

原 [SpellCooldownInfo](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellCooldownInfo.cs) 读取RecoveryTime、StorageMax、已过时间、MoreCount、CDTime/CDPctTime及ExtraMax/ExtraRecover。Load按本地realtimeSinceStartup毫秒值重建StartTime，负已过时间使用哨兵；Flush按恢复周期增加MoreCount，并限制储能上限。MoreCount达到1时GetRemainder可为0，不能因此推断储能已满。

该客户端恢复时间计算还读取Hero属性14和13，加入百分比/固定修正并夹到非负；最大储能至少1。这些是客户端算法事实，不证明原GS对应属性含义、服务端时钟或重启持久化规则。关闭条件应补原198/199数据来源、各冷却类别、储能消费与恢复权威，再设计逐技能和跨类别测试，不能用统一固定秒数冒充原机制。

### FG-CD-002：两套原客户端冷却容器与NEW冷却须分别追踪

原 [CoolDownMgr](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/CoolDownMgr.cs) 同时保留旧m_mapSpell/m_mapItem/category/global容器与三份m_cooldownMap。AddCoolDownFast方法为空；ClearAllCoolDown清的是旧容器，函数体未清m_cooldownMap。这里不直接定性为原游戏缺陷，也不推断其他生命周期没有清理，只提示移植时须核对实际调用链，不能因方法叫ClearAll就假定所有冷却已清空。

当前 [练习冷却说明](mobile-combat-cooldown/README.md) 明确是NEW共享冷却，未恢复原198/199、加速或储能；[七技能来源边界](mobile-blade-cooldown/SOURCE_BOUNDARY.md) 与 [Host政策](mobile-blade-cooldown/HOST.md) 明确1500–8000毫秒是NEW测试分档，原CastInterval时间单位未由该证据确定，取消保留截止时间、MP消耗与冷重启UTC政策也有独立定义。不能把原客户端毫秒计算套到GS CastInterval作未经证明的转换，也不能因修好HUD倒计时就宣称原储能机制完成。

[阳炎刀2458专属冷却追踪](feature-gaps/cooldown-yangyan2458-20261117/README.md)已核GS 2458表行/脚本与原客户端198/199及储能结构；当前仍不能将其绑定具体Type/Key、恢复周期或充能值。现有1500ms属于显式NEW策略，本次不据此新增生产规则。

[无常刀28/11041冷却来源补记](feature-gaps/cooldown-wuchang28-20261117.md)：GS表有 `skill_cast_interval=144`，但表副本未给单位，GS 28脚本没有冷却字段；移动端脚本明确给L1 `cdTime=8000`，当前NEW生产规则也为8000ms且已有Host/TCP冷却账本。尚无144到8000ms或Type/Group到198/199 Type/Key的映射证明，保留现规则，不宣称原版语义已恢复。

本批 [施法/冷却静态证据](feature-gaps/cast-cooldown-boundaries-20261108.json) 核验3份来源blob、187/189布局、储能修正字段、空快速入口及ClearAll范围，并核对当前有限消费者与NEW声明。未施法、中断、操纵时钟、编译或执行GS/GUI。

## 第十五批：Buff身份、时钟与移动限制

与技能路线确认无重叠；仅记录Buff/状态效果接入所需边界，不添加服务器效果生产者或改移动/AI。

### FG-BUFF-001：Buff不能只以技能ID标识

原 [BuffDataInfo.FromPacket](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/BuffDataInfo.cs) 依次读取施法者GUID、施法实例GUID、技能ID、等级、effectIndex、isInAura、duration、surplustime及extraArgs；再按技能和等级取得effectIndex对应效果。移植时只保存spellID会丢失施法来源、实例、等级与效果位区别；本批不据此直接规定服务器叠加/覆盖唯一键。

同一类另有fAttrMultiple、nBuffCount及描述参数等字段，但它们不在这个FromPacket方法的上述读取序列内。[SyncBuffExtra](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SyncBuffExtra.cs) 列出AttrMultiple、DescArgs、DescExtraArgs、ChainAroundDamage等类别，不证明任意附加串可直接执行成伤害或属性修改。关闭条件须追踪完整增删/更新分发、附加参数格式和服务器效果拥有者，不能凭字段名发明倍率或层数规则。

### FG-BUFF-002：时长、剩余时长与到期值不能混用

BuffDataInfo.FromPacket先将收到的surplustime复制到durationOld；SetSurplusTime却把surplus/1000加到AppTime.RealServerTime后赋给surplustime。可见同名字段在这一更新方法后承载服务器时间基准下的到期值，不能一律当原始毫秒剩余值。只读到duration也不证明永久效果、离线计时或刷新覆盖规则。

关闭条件应核对每个调用阶段实际时间单位、整数截断和时钟基准，以及增删、重连和重新创建时的生命期。不要把冷却的本地realtimeSinceStartup或NEW UTC截止时间无条件复用到Buff，也不要仅凭图标倒计时归零执行服务器属性回滚。

### FG-BUFF-003：aura13移动门不是完整Buff系统

原 [Unit.IsOutOfMove/UpdateTurnAndMove](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/Unit.cs) 每次读取属性13的117512160掩码，受限即返回，不调用路径UpdateTurn/UpdateMove；该分支没有清路或完成回调。当前 [MobileBootstrapClient](../client/Networking/MobileBootstrap/MobileBootstrapClient.cs) 的AdvanceOnePath/AdvanceRepeated同样先查CanUseLocalPath，保持已有暂停边界，不应为新控制效果强行变成停止并伪造49。

[动态aura门报告](mobile-dynamic-aura-gate/REPORT.md) 仅证明有限self84/86属性13接收/应用；其报告明确86不通知，但仍影响后续读取，不新增Buff执行、视觉或服务器生产者。[活动路径暂停报告](mobile-active-aura-pause/REPORT.md) 另明确限制解除后可继续保留路线，原周期48生产者并未因此恢复。这些是历史有限证据，本批未重跑。

后续技能/怪物控制效果应分别补服务器施加/移除、实例与目标生命周期、权威移动限制和表现同步。客户端能消费aura13不证明怪物技能已能施加定身，也不能从“没有属性通知”推断状态未变。

本批 [Buff静态证据](feature-gaps/buff-boundaries-20261108.json) 核验3份来源blob、基础读取字段、时钟转换及原/现路径暂停边界。未施加或驱散Buff、运行移动、战斗、GS或GUI。

## 第十六批：飞行物表现与权威碰撞生命周期

仅补技能/怪物远程攻击移植所需边界，不修改技能代码、碰撞、伤害或资源策略。

### FG-MISSILE-001：原客户端飞行到达不等于服务器命中

原 [SpellEffect.Update](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellEffect.cs) 通过Vector3.MoveTowards按mSpeed×Time.deltaTime移动特效；非返回路径距离目标不超过0.001时把mTimeToLife设0，时间耗尽则将表现状态设-1。所读方法不执行服务器碰撞、目标筛选或伤害计算。因此不能用客户端特效到达/消失驱动权威伤害，也不能把视觉容差0.001当GS命中半径。

PlayFollowMultiSfx在该调用中保存目标当时位置；PlayLineMissileSfx可设置返回起点，Update在相应时间后把目标换为初始点。这里描述这些方法体，不据此断言所有原跟踪弹都不追踪，也不扩展为服务器回旋弹规则。关闭条件应按具体原技能的真实调用/更新链核对轨迹、目标跟踪、碰撞时点及服务端实例。

### FG-MISSILE-002：阶段、资源、锚点与延迟是不同维度

原 [SpellMissileInfo](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellMissileInfo.cs) 以spellCastID为键，持有阶段列表及每阶段instMissiles；单条记录包含instKey/group/type/args、instSfx、attachName、deferTime/delayTime、buffIndex、anchorType、isDirDisable和isSync。字段存在不证明任意instType、buffIndex或参数串已可执行，也不能以资源名唯一确定权威技能或子操作。

SpellEffect的部分表现方法把传入time及workTime-appearTime除1000用于延迟/寿命，但此处不能证明GS技能表时间单位，更不能直接替代当前服务端帧时钟。异步资源加载还需核验取消后回调、对象退休、目标消失和复用；原PlayLineMissileSfx加载回调会检查m_curSpellState==-1并销毁，这是一个实际清理点，而非所有特效路径均安全的完整证明。

### FG-MISSILE-003：现有静止弹生命周期决定器不授予碰撞或伤害

当前 [StationaryMissileLifecycle](../server-business/Online/ActiveSkills/StationaryMissileLifecycle.cs) 明示NEW accepted-Core时钟，只有Wait/Activate/ProbeCollision/Retire决定，不注册技能、不取得目标权限、不消费RNG或执行子技能。未激活时先看delay，激活同帧等待；已记录碰撞同帧等待、下一帧退休。不能看到ProbeCollision返回值就把它当已经命中。

[既有生命周期说明](skills/STATIONARY_MISSILE_LIFECYCLE.md) 限定根38/39/41的现有包装，不是原生逐弹visit时钟，未接NextSkill、Buff或新子操作。[普攻命中反馈说明](mobile-root-basic-hit-feedback/README.md) 则要求实际176及当前根/目标身份，且声明声音路由不等于原命中粒子恢复。这两类历史验收不能合并成“全部飞行物已可玩”。

后续远程技能应分别闭合原配置→运行实例、生命周期→碰撞/筛选、伤害→176、表现→清理四条链，并覆盖早取消、加载晚到、目标退休和重复命中序号。此批不重跑旧检查或更改其验收范围。

本批 [飞行物静态证据](feature-gaps/missile-boundaries-20261108.json) 核验2份原客户端blob、视觉移动/退休、异步取消分支及当前生命周期有限接口。未执行碰撞、伤害、编译、GS或GUI。

## 第十七批：选中、自动候选优先级与攻击资格

只审计客户端选目标证据，不触碰冻结的怪物追击/回位链，也不把玩家客户端选择算法当NPC AI。

### FG-TARGET-001：原“最近目标”并非纯距离排序

原 [PlayerController.GetNearestAttackUnitInObjs](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/PlayerController.cs) 遍历给定对象字典，排除ignoreGuidList，要求CheckUnitDistance及CheckUnitCanAttack；当前m_ChoosedTargetId额外加100优先级。CheckUnitDistance先取三维距离，垂直差超过±3时扣20，随后将方向Y置0计算夹角；超过maxAngle或attackDist则拒绝，否则按距离与弧度扣分。

因此不能仅按XZ最近者替换原函数，也不能把垂直差±3当硬拒绝边界（这里是扣分）。`priority >= num && priority > outPriority`及字典遍历共同影响同分结果，本批不声明跨运行环境的稳定排序或完整外层多集合优先级。关闭条件须固定调用者的角度/距离、忽略集合与外层outPriority流程，再建立确定的可复验等价范围。

### FG-TARGET-002：选中、可攻击与请求目标是不同层

同一原PlayerController.CheckUnitCanAttack排除null、死亡、消失和自身后调用CanAttack；该调用体之外的敌我规则未由本批恢复，不能默认其他单位全为敌人。ResetTargetNew清TargetGuidNew、m_ChoosedTargetId和追打标志，并清地圈。

原 [GameSession.SendChangeTarget](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L608-L614) 单独发送168及GUID。已有187施法请求另外携带目标，不能因本地地圈出现就假定168已发送、服务端认可或该目标可受本技能作用。关闭条件须分开验证UI选择、网络目标状态、技能自身目标类别、距离与权威可攻击性。

### FG-TARGET-003：现有原地圈与目标血条不是自动攻击AI

当前 [OriginalTargetSelection.Local](../client/World/TargetSelection/OriginalTargetSelection.Local.cs) 使用本地身份及Actor绑定，并检查死亡、表现资源、实体与退休回调；其身份令牌不是伪造的服务端战斗权限。[地圈来源说明](original-target-selection-20261012/README.md) 明确该增量没有攻击包、伤害或目标自动选择，死亡/重生后需重新选中。

[目标信息说明](mobile-combat-target-info/README.md) 明确借原Boss条作NEW有限练习目标展示，不声称原Boss资格或所有生物消费者已恢复；同UID替换不自动继承选中。关闭后续战斗目标链须保留角色/地图/目标creation身份，验证取消、目标死亡、替换和服务器拒绝，不能用地圈或血条的显示验收代替攻击权限/AI选敌验收。

本批 [目标静态证据](feature-gaps/target-boundaries-20261108.json) 核验2份原客户端blob、角度/距离/高度/选择加权、168请求及当前有限表现边界。未自动攻击、调用冻结追击链、编译或运行GS/GUI。

## 第十八批：施法资源、费用来源与扣费准备

只读技能资源边界，不改变扣费、学习、恢复、Gas或冻结候选。

### FG-COST-001：同名Cost表不能直接当每次施法消耗

原 [SpellCost](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellCost.cs) 是auto_spell_cost，字段为Id、spellId、spellLv、costMoney和costExp；它没有MP字段。仅凭名字不能把costMoney当法力，也不能在没有调用者证据时确定该表由学习、升级或施法哪一步消费。

另一原 [SpellLevelInfo](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellLevelInfo.cs) 的spell_level_info才有HP/MP固定值和百分比、PK专用MP字段、Buff/效果位/层数、物品ID/类型/数量及Battle/ShaQi/JuQi/TiLi点数。该序列化类不证明各成本相加顺序、百分比基数、取整、PK条件或实际表值。

关闭条件须把具体技能/等级原行与实际费用调用者绑定，分别确定学习费和施法费、单位与事务时点；不能把所有字段合成单一MP整数或从缺字段推出免费。

### FG-COST-002：准备能力不等于已扣费或任意成本获准

当前 [Registry.MetricMana](../server/GS/WalkStep/NewMobileRuntimeRegistry.MetricMana.cs) 的旧PrepareMetricMana仍只接受cost8；另有命名PrepareTumoDemoMana成本1入口。不能为新增技能直接放宽旧成本门。当前也已存在 [Configured准备入口](../server/GS/WalkStep/FiniteMetricMana.Configured.cs)，先验证ConfiguredSkillManaDebit再进入精确准备，故不能倒退为“当前全部只能使用命名成本”。该入口存在也不是任意外部整数获准的证明。

[既有MP8事务说明](mobile-practice-mana/OWNER.md) 区分准备、同一私有proposal的根/MP扣费、持久化发布、Apply及owner85；准备本身不完成业务事务。[早期MP1说明](mobile-tumo-mana/CONTRACT.md) 是当时独立叶验证，不可用其“尚未live”覆盖后续集成现状，也不可反向把纯fixture当Host事务证明。

关闭每个技能成本差距必须追踪当前真实调用到持久化和状态发送，验证拒绝不扣费、同操作重放不重复扣费、取消策略及不确定写入恢复。不得只用Prepare返回成功标记可玩技能或扣费完成。

### FG-COST-003：测试Gas补充不能替代MP或原恢复规则

[既有Gas补充政策](mobile-blade-gas-supply/HOST.md) 明确是NEW K菜单测试Gas补到10，使用2962/2963，不改变HP/MP，不发85；不是原药物或NPC补给恢复。它与原SpellLevelInfo的多资源字段不能仅凭中文名相似合并，更不能让Gas补充顺带补MP以掩盖技能成本不足。

[UnityRuntime](../server/UnityRuntime.cs) 对SkillUpgrade仍有native_learning_cost_unresolved边界，与施法扣费也是不同事项。后续验收应分别覆盖学习/升级拥有权、施法资源扣除、各资源恢复与UI显示，保留当前有限NEW声明。本批未重跑旧MP/Gas测试，也未更改其授权或运行策略。

本批 [技能费用静态证据](feature-gaps/cost-boundaries-20261108.json) 核验2份原客户端blob、两套费用字段、旧成本门与Configured验证入口及Gas边界。未学习、施法、扣费、补充资源、编译或执行GS/GUI。

## 第十九批：CombatTest冷却迁移的实际改动闭包

本批承接FG-CD，不重复原冷却机制介绍；根据技能路线指出的接入问题，独立核对固定基线中的真实状态、重放和消费者。只改文档，不实施迁移。

### FG-CD-003：原(Type,Key)冷却不能仅接客户端容器

重新核对原 [CoolDownMgr](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/CoolDownMgr.cs)：AddCoolDown/RemoveCoolDown/GetCoolDown以Type和Key访问m_cooldownMap，GetCoolDownSpell使用Type0。它与下述CombatTest的单一截止时间模型不是同构数据，不能把一个时间值复制到各技能槽就算完成原机制。

实际接入至少跨六处，须同一方案协调：

1. [持久化模型](../server-business/Online/CombatTest/CombatTestCombatModels.cs) 的StoredCombatTestCombat只有一个必填CooldownUntilMs。新增分类/技能储能须明确存档版本和旧数据处理，不能把未知历史自动填成满储能。
2. [请求准入及普通结算](../server-business/Online/CombatTest/CombatTestCombatService.cs) 在当前截止时间前拒绝，接受后写now+rules.CooldownMs；[原来源主攻击结算](../server-business/Online/CombatTest/CombatTestCombatService.SourcePrimary.cs) 和 [范围结算](../server-business/Online/CombatTest/CombatTestCombatService.Area.cs) 也写同一个字段。不能只改其中一个分支。
3. [账本重放](../server-business/Online/CombatTest/CombatTestCombatService.Ledger.cs) 以投影截止时间检查历史请求、重新计算截止时间，最终要求actual与projection相等；旅行返回还会清零该字段。运行状态改成多键而重放继续单键，会破坏验证一致性。需要一起决定不同技能/类别及旅行重置语义，不能跳过相等检查。
4. [共享快照](../shared/CombatTestCombatProtocol.cs) 仅输出ServerTimeMs和一个CooldownUntilMs；服务快照投影也复制这个字段。若新增键与储能，需要有确定的行身份、完整性和接受顺序，不能在客户端临时猜出未发送的状态。
5. [实际客户端准入](../client/Business/BusinessMain.CombatTestCast.cs) 用该截止时间、ServerTimeMs及经过时间调用RemainingCooldown。UI层变化不能给服务端授予施法权，也不能通过本地计时器生成额外充能。
6. 回归须覆盖不同技能共享/独立关系、同操作重放、取消/旅行/重连、历史重放相等、缺失/旧快照与资源扣费一致性。具体规则需原服务端证据或明确NEW决定，本批不预设原技能全部独立，也不新增执行权限。

这是CombatTest模式的迁移闭包，不外推到已有七技能Blade冷却或原生GS。原客户端Type/Key资料也尚未证明当前服务端分类、持久化或全部198/199行为。现有共享冷却是已声明NEW政策，不因差距记录就应绕开其拒绝。

本批 [冷却接入静态证据](feature-gaps/cooldown-integration-boundaries-20261108.json) 重新核验原CoolDownMgr blob，并核对7个当前源码文件的字段/调用点及链接；没有构建、修改状态、重放存档或执行施法。

## 第二十批：伤害通知、命中反馈与反击政策

仅对照结算到客户端反馈的边界，不改命中公式、RNG、怪物AI或冻结追击链。

### FG-DAMAGE-001：176是结算通知，不携带完整施法实例

原 [GameSessionHandler.HandleUnitHurt](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L1288-L1327) 注册为176，依次读取目标GUID、攻击者GUID、int结果、long伤害、long最终HP、uint技能ID。该布局没有请求序号、实例GUID或命中段序号。当前 [MobileCombatPracticeCodec](../shared/MobileWorldProtocol/MobileCombatPracticeCodec.cs) 的MobileUnitHurt保持这六字段；不能私自向原176追加字段再称兼容，也不能由相同技能ID认定是当前施法的命中。

当前 [BladeRootCombat消费者](../client/Networking/MobileBootstrap/MobileBootstrapClient.BladeRootCombat.cs) 通过NEW状态见证绑定已接受根的serial/instance、definition、目标creation和ordinal，再匹配176六字段；零伤害和闪避也消费一次ordinal。该补充是有限新契约，不证明原客户端具有同样见证协议。关闭其他技能差距须按所选模式补足关联、重复/延迟/旧目标消息处理，不以HP变化或计时器制造命中。

### FG-DAMAGE-002：飘字、音效与HP/死亡权威不可合并

原HandleUnitHurt取得目标UnitController后，把CombatLog交给其HealthComponent；还从技能等级原型/施法表选择hurt特效。原 [HealthComponent.OnNetDamage](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/HealthComponent.cs) 内有声音、图标及条件下重选攻击者等表现逻辑。这里不将方法参数名attacker当成实际发送者证据，实际调用传入的是所查目标controller。

当前BladeRoot消费者明确不写HP或死亡，85/171仍各有独立权威；它还明确不假设两次命中间HP连续，因为恢复/85可以插入。因此不能用FinalHp替换全部属性同步、用收到伤害包立即触发死亡或按前后HP差反算本次伤害。关闭条件应分别验证伤害结果、属性同步、死亡生命周期和视觉/声音，覆盖恢复夹入、致死段及乱序拒绝。

### FG-DAMAGE-003：原伤害核心接入不自动恢复怪物反击AI

当前 [CombatTest SourcePrimary](../server-business/Online/CombatTest/CombatTestCombatService.SourcePrimary.cs) 调用Type1PrimaryKernel后独立处理MonsterRetaliates；非致死时仍调用 [CombatTestCombatRules.RetaliationDamage](../server-business/Online/CombatTest/CombatTestCombatRules.cs)。该规则以物攻上下限中值加等级倍数、减外防，并按最小伤害和当前HP夹限，是这个模式的NEW反击政策，不等于怪物原技能选择、施法、追击或原伤害调用链。

因此应把“玩家主攻击恢复了某原算法”与“怪物AI已恢复”分开记录。后续接入需另外建立怪物技能拥有者/选择、目标许可、时间调度、RNG、资源及结算到通知链，不能用即时反击分支补成原AI成功。本批不触碰已冻结的追击/回位入口，不扩大查询组件的玩法能力。

本批 [伤害静态证据](feature-gaps/damage-boundaries-20261108.json) 核验2份原客户端blob、176字段顺序、当前见证/HP边界及NEW反击调用。未运行战斗、伤害、AI、编译、GS或GUI。

## 第二十一批：吟唱、引导、收招与终止包

只记录后续长吟唱/引导技能所需的阶段边界，不改技能时序、怪物AI或冻结候选。

### FG-STAGE-001：Cleanup与Stop不是同一阶段

原 [SpellStageType](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellStageType.cs) 包含Chant、Channel、Cast、Cleanup、Stop。原 [GameSessionHandler](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs) 将193/194/195/196分别映射上述前四阶段，197单独进SpellStop。196与前三阶段一样读取13字段（含AnimationTime/SubSkillId/CastSpeed对应尾部）；197只有12字段，末尾为bool取消标志及int中断原因。不能用同一个阶段包解码器硬读197，也不能把196等同最终取消。

当前 [MobileCombatPracticeCodec](../shared/MobileWorldProtocol/MobileCombatPracticeCodec.cs) 的Encode/DecodeSpellStage显式只接受193/194/195；[MobileSpellStopCodec](../shared/MobileWorldProtocol/MobileSpellStopCodec.cs) 独立处理197。这明确了该有限codec的196缺口，不证明整个仓库都没有收招概念。新增长技能前应决定所选运行域是否需要原196，贯通布局、阶段状态机、消费者与结束回执，不能只扩opcode白名单。

### FG-STAGE-002：中断原因枚举不等于每种中断都已实现

原 [SpellInterruptBy](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellInterruptBy.cs) 顺序为None0、Move1、Injured2、CastSpell3、PassiveStatus4、UseItem5。当前Stop codec限制0–5，是结构有效性，不证明移动、受伤、其他施法、控制状态或用物品都已能触发服务器中断。原197取消标志与中断原因也不能简单压成“成功/失败”一个布尔值。

关闭条件应按具体技能的可取消/可中断规则建立触发原因、权威当前实例、资源/冷却保留、已完成命中和后续段取消的测试，覆盖重复197及旧实例终止；不能看到枚举值存在就补造服务端触发事件。

### FG-STAGE-003：待应答请求同样可能占用施法状态

原 [SpellCasting](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellCasting.cs) 的IsFgSpellCasting在m_spellSN非0或m_spellInstGuid非0时都返回true。SetFgSpellSN与SyncFgSpellCasting分别写请求序号和已同步实例/原型/等级/阶段；Reset同时清两种身份。不能只在收到实例后才阻止新请求，也不能只清实例而遗留待应答序号。

该类是客户端前台状态，不授予服务器技能拥有权，也不证明实例ID或序号的生成/回收规则。后续阶段移植需把未应答、拒绝、接受、阶段推进、收招、终止和作用域退休分别验证，避免动画结束先释放尚未结束的权威根。

本批 [阶段静态证据](feature-gaps/stages-boundaries-20261108.json) 核验4份原客户端blob、193–197分派、196/197字段数与尾部、双身份占用以及当前有限codec拒绝域。未施法、中断、编译或执行GS/GUI。

## 第二十二批：技能拥有、学习条件与执行资格

仅补技能目录接入前必须区分的拥有权层，不改学习规则、装备或技能运行代码。

### FG-LEARN-001：原已学技能不是单一等级字典

原 [SpellState.LoadAllSpellLearnInfos](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellState.cs) 先清缓存，再读ushort数量，每条读取四个uint：技能ID、spellLevel、proficiency、extLevel，并关联原型和SpellStudy。[SpellLearnInfo](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellLearnInfo.cs) 分开保存这些值；不能将extLevel直接加到基础等级或把熟练度当经验消耗而不查原调用者。

原SpellState还将30个技能装备槽与已学字典分开；LoadAllSpellEquipInfos按非零技能ID才读取该槽等级。学会、装入快捷槽和施法执行是不同状态，不能因技能图标进槽就授予技能，也不能把槽位等级反写成权威已学等级。

### FG-LEARN-002：原学习条件字段不能由目录可查替代

原 [SpellStudy](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellStudy.cs) 的auto_spell_study含genreId/fence、studyLevel/maxLevel、studyStatus/userLevel/levelRequire、costType及costSpell/costSpellLevel列表。这里只核对字段，不把名称直接解释为确定的前置公式、消耗顺序或当前实际表值。

当前 [StoredCombatTestPlayer](../server-business/Online/CombatTest/CombatTestModels.cs) 使用Dictionary<int,int> Learned；[CombatTestService](../server-business/Online/CombatTest/CombatTestService.cs) 的NEW learn-all-skills动作在字典为空时把当前目录每项授予1级，且属于RequiresNpc动作。这是明确测试授予路径，不是原逐技能资格/熟练度/额外等级恢复。关闭差距须先取证学习/升级实际调用与原行值，再决定存档结构、前置和同步，不能直接调用客户端LearnOneSpellLearnInfo来完成服务端授权。

### FG-LEARN-003：默认不可执行、展示修饰与最终服务端准入须一起读

当前 [CombatTestCatalog.View](../server-business/Online/CombatTest/CombatTestCatalog.cs) 默认Executable=false并区分派生阶段/未实现执行器；但CombatTestService.ViewSkills/View随后会调用DecorateSkill。只读默认值就说“所有技能不可施放”同样错误。

[CombatTestCombatService](../server-business/Online/CombatTest/CombatTestCombatService.cs) 的实际Executable限定非派生、Type1、TargetType2、DamageType0/1/2及正UseRange，Cast另做当前请求检查。原目录可查、测试已授予、快照显示可执行与实际请求获准四步不能互相代替。派生阶段也不能因learn-all字典有记录就作为独立根施放。

后续原技能/怪物技能接入应分别证明配置读取、真实拥有者等级、执行器支持和当前目标/资源/生命周期，覆盖未知ID、超等级、派生阶段及过期快照。当前NPC只读查询/组合探针不因能返回配置就获得Host执行权限。

本批 [学习/拥有权静态证据](feature-gaps/learning-boundaries-20261108.json) 核验3份原客户端blob、四值读取和30槽边界，以及当前授予/修饰/执行筛选。未授予或学习技能、编译或执行GS/GUI。

## 第二十三批：怪物AI调度时钟与成功边界

本批限定调度入口及接入契约，不重做技能选择审计，不修改或执行追击/回位候选。以下当前实现仍指本文件固定基线，而非其他开发分支或最新main。

### FG-AITICK-001：原AI间隔是无符号严格比较，不是技能冷却

仓库保留的 [58b392原反汇编](reverse/gs-ai/phase1/evidence/58b392.asm) 在58b3a8取帧，32位减去保存帧，58b3c0以seta判断差值严格大于interval；相等时不执行到期分支。该函数没有把帧换算成毫秒，也没有按技能ID读取冷却。不能用CombatTest的单一CooldownUntilMs替代它，或以每帧调用选择器模拟原调度。

[DetachedBinding](../server/GS/ActiveAiOwnership/Recovered_Ef8DetachedBinding.cs) 保留unchecked uint差值与严格比较；[实际持有根前缀](../server/GS/WalkStep/FiniteHeldCommandPrefix.cs) 同样读取EF8/F14并比较。移植时需分别验证差值等于间隔、超过间隔、32位回绕和有符号模板间隔扩展，不能擅自将负模板值夹为零。本批只核对这些实现/指令，不宣称跑过边界用例。

### FG-AITICK-002：第二次取帧与回调完成不能被一次成功标志吞掉

原58b41b回调之后在58b427再次取帧，58b432保存该第二次值；策略或owner为空时也跳到第二次取帧并返回1。故调度返回1不证明执行了AI回调，更不证明已选技能、命中、扣血或完成整个心跳。

DetachedBinding允许两次帧观察不同；当共同前缀已经返回、第二次帧未知时，[待续写处理](../server/GS/ActiveAiOwnership/Recovered_AiCommonPrefix.cs) 保存pending，ResumeCommonPrefixStampAt58B427仅续写时间戳，不重放回调和先前写入。当前实际持有根前缀则将两处标为StableGlobalFrame并使用同一个sourceFrame，这是有限输入契约，不能据此声称原函数只读一次时钟。

后续主动施法接入应保留“未到期、到期但无回调、回调停在未知边界、回调返回但待时间戳、调度完成、命令消费、技能结算”的区别。重试不能重抽技能、重复入队或重复扣费；不得用动画、一次返回1或被动反击完成来填补这些阶段。

### FG-AITICK-003：真实持有根桥存在，但有限安装不等于任意怪物已启用

[持有根AI安装](../server/GS/NpcFreshConstruction/Recovered_HeldTable5Ai.cs) 明确只接收kind0及三个原模板键0xedacd627/0xeda8b81c/0xeda1e62c，并要求实际KNpc/self身份、两个已知空AI字段和同一registry的存活策略。该有限域对应原表47/49/107，设置vision300与interval9。不能把任意显示名称、移动端ID或另一个AI类型自动映射进这个域。

[安装桥](../server/GS/WalkStep/NewHeldTable5AiBridge.cs)要求独占已注册实际根；共同前缀继续依赖已有目标解析器或原生region/pool生产者，缺失时返回明确边界。该文件注释的“no scene factory or Host enables it”仅是此桥的声明，不作为全仓无其他入口的证明。后续接入应沿所选运行模式证明安装调用者、真实模板、region/pool归属、独立时钟、队列与消费者；只读查询、detached探针以及这个桥本身均不能替代整条实际链。已有有限接入也不能被笼统写成“完全没有AI”。

本批 [调度静态证据](feature-gaps/ai-scheduler-boundaries-20261108.json) 从保留反汇编重新拼接176字节并匹配既有函数pin，核对当前调度、续写和安装边界。未重新取得或执行完整原ELF，未运行AI、战斗、编译或GUI；没有新增运行时资源哈希要求。

## 第二十四批：怪物命令目标重查与区域搜索闭包

仅审计实际施法消费前的目标解析，不修改冻结追击、队列或目标生命周期。

### FG-AIUID-001：选中时的UID不是消费时的目标根授权

原 [64140a区域UID查询](reverse/gs-ai/region-uid-companion/evidence/64140a.asm) 对负world/region返回0，依次查询当前region的普通链、kind4链，再遍历八个邻区；找到正索引后提前返回。[6418f8链查询](reverse/gs-ai/region-uid-companion/evidence/6418f8.asm) 按链节点索引查询对应池，再比较实体UID，返回匹配节点索引，并非遍历一个任意Host对象列表。这里是UID查找，不是最近敌人、视线或射程筛选。

当前 [Original701目标解析](../server/GS/WalkStep/Recovered_Native701TargetResolution.cs) 从已经接纳的当前command3读取12F4=-1模式和12F8 UID，读取本根world/region，解析后再通过NPC池核对正索引对应的实际目标；玩家目标还核对Player池、保留槽、backing、UID及NPC绑定。这些CLR身份/所有权检查是NEW持有者适配，不是原生指针布局或原创建代次协议的直接证明。

因此后续主动技能消费不能直接沿用选择阶段缓存的对象、按UID新建替身，或将网络actor type1直接当作原kind5。需要在消费阶段重新证明目标仍属于对应region/池和生命周期，覆盖选择后退出、卸载、索引复用及旧命令。上述异常覆盖是迁移验收要求，不是本批已执行测试。

### FG-AIUID-002：未知邻区与确认无目标必须保持不同结果

当前同一解析器仅覆盖world100/region0及有限真实链。普通链查无匹配后，要求kind4链确为空，再读取八个邻区索引；若存在非负邻区，返回Unsupported而非“没有目标”。全部已知空域才形成Supported、索引0以及调用者return0映射。不能用空集合代替未知区域，不能把越域或身份失败当成原本正常未命中。

InspectCurrentOriginal701TargetLookup明确是只读诊断：它能核查真实当前命令的目标，但不继续挂起处理器、不再次pop，也不执行拒绝返回。旧 [目标解析验收说明](gs-npc-original701-target-resolution/SCOPE.md) 已将目标退休后的诊断失败与原调用者实际执行区分；本批没有重跑该历史验收。文件尾5b8fb6停点只是此切片边界，不表示后续独立续接全部缺失。

落地优先项是为所选运行模式提供真实邻区/池生产者和退休协议，再贯通解析结果至消费拒绝或后续技能检查。查到目标不代表关系、距离、冷却或技能效果已获准；不能为了通过lookup而借用场景显示对象或跳过Unknown。

本批 [目标解析静态证据](feature-gaps/ai-target-lookup-boundaries-20261108.json) 拼接两份保留反汇编并匹配既有函数pin，核对当前读取、身份及Unsupported边界。未重新取得完整ELF，未运行目标退休、AI、技能或构建；仅新增文档。

## 第二十五批：技能处理器随机源与单次消费

仅补怪物技能执行的随机契约，不改变随机算法、AI或冻结候选。

### FG-AIRNG-001：选择技能的样本不能代替处理器的seed/draw

保留的 [5b880c原处理器反汇编](reverse/gs-ai/phase2/payload/evidence/5b880c.asm) 在5b8fc0独立取帧，随后5b8fc7调用44c198、5b8fcc调用44bee8；既有 [原函数/外部符号pin](gs-npc-original701-handler-random/SOURCE_PINS.json) 将后两入口记录为srand/rand@GLIBC_2.2.5。本批重验处理器6060字节，不重新验证动态链接器或外部GLIBC实现。

当前 [处理器桥](../server/GS/WalkStep/Recovered_Native701HandlerRandom.cs) 将此独立读点适配为已接受CoreFrame，再对专属owner先seed后draw，不复用先前加权选择样本。[NewOwnedNpcHandlerRand](../server/GS/WalkStep/NewOwnedNpcHandlerRand.cs) 的System.Random模式将uint帧位模式映射成int种子，输出非负int32；这是明确NEW算法/隔离状态，不是原GLIBC序列。样本fixture同样只支持零或一个非负样本。相同种子或样本见证不能证明原随机分布、共享状态扰动或自然AI结果一致。

因此后续移植应明确选择器、处理器和伤害等各随机调用点的所有者、顺序、取值域与模式，不把一个全局随机值传遍所有阶段。若采用临时NEW规则，应记录算法差异，不将其标作原算法恢复。

### FG-AIRNG-002：随机输出写入不是命中结果；缺样本不能补零后继续

原处理器在5b8fd1对AL做符号扩展再调用setter。当前 [持有根写入桥](../server/GS/NpcFreshConstruction/Recovered_Held701HandlerRandom.cs) 将样本低字节写1440，并置1441/1442；不会据此写伤害或命中。Type0路径另清13C4头字节、十个记录标志以及13A0，不等于整块记录清零；UID来源1443保持独立。该桥和旧说明中的15次写入属于限定type0切片，不应推广到所有技能类型。

随机适配器在无样本时已经记录一次seed和一次draw尝试，但返回false；处理器停在5b8fcc，不推断输出或清理。此前真实命令已消费、目标前缀已写的事实不能被回滚叙述抹掉。owner只准一次seed/draw，重复调用和跨pair复用会拒绝。后续执行链必须保留这种部分完成边界，不能用0兜底、自动重抽或重新pop来制造成功。该文件5b9155只是本切片结束，不证明之后没有独立续接，也不证明已完成攻击。

本批 [随机边界静态证据](feature-gaps/ai-handler-random-boundaries-20261108.json) 核验保留处理器字节和当前适配/缺样本/写入代码。未运行随机、怪物、技能、编译或完整ELF；历史fixture结果未计作本批测试。

## 第二十六批：目标动作、递归归属与技能许可

本批补目标已找到之后的准入语义，避免把可查目标直接当作可攻击目标；不改AI或技能代码。

### FG-AISTATUS-001：动作5/6不是实体类型5/6，状态false不是最终允许

原 [4d4906](reverse/gs-ai/recursive-predicate-companion/evidence/4d4906.asm) 读取root+140并比较参数；[4d492a](reverse/gs-ai/recursive-predicate-companion/evidence/4d492a.asm) 先比较5，未中才比较6。因此这是动作值判断，不是kind+15C或移动端actor类型。[5d0c1a](reverse/gs-ai/recursive-predicate-companion/evidence/5d0c1a.asm) 在动作5/6时返回0；其他动作再检查属性C1的0x2、(C1&0xC000)==0x4000，仍未命中才读取C2的0x1。这里的数值不应未经其他证据直接命名为无敌、死亡或阵营规则。

当前 [Original701目标准入](../server/GS/WalkStep/Recovered_Native701TargetAdmission.cs) 保留重复动作读和C1/C2短路。即使记录字段名为TargetProtected，也只代表该有限谓词的观察：true停在尚未闭合的5d0f6c许可调用前，false到6a0a55仍没有6a0776最终成功值。不能将false直接转换为“允许攻击”，也不能将true当作整条原攻击规则的最终拒绝。

### FG-AISTATUS-002：归属递归与未知属性不能用默认值消除

原5d0c1a先查E8对应owner，非空时才读目标EC并比较owner UID；相等则递归调用同一谓词，而非继续仅检查本体动作。当前有限持有者在匹配owner的递归点5d0c84明确停止，在未知目标字段时返回相应未知边界。不能跳过owner递归、把未知C1/C2置零，或把没有观察到状态位当作确认为零。

[既有目标准入说明](gs-npc-original701-target-admission/SCOPE.md) 将当前零值追溯到实际reset及同实例存储，未宣称所有怪物/玩家默认零。本批仅审查该说明与当前读取器，不重新执行reset或历史fixture。迁移需先证明状态字段生产者、owner身份和生命周期，再覆盖动作5/6短路、C1遮罩、C2必要读、owner消失/UID不符/递归；未知域必须保留，不由UI目标、目录可查或冷却为零替代。

本批 [目标状态静态证据](feature-gaps/ai-target-status-boundaries-20261108.json) 对三份保留反汇编拼接字节匹配既有pin，核对当前动作/状态/递归边界。未执行状态注入、owner递归、AI、技能或构建。

## 第二十七批：当前技能准入、有效等级与替换入口

本批限定怪物command3消费后的准入，不修改拥有权、技能替换或冻结候选。

### FG-AIADMIT-001：有效槽等级、命令等级与当前技能不是一个字段

原 [5bfcb6准入](reverse/gs-ai/phase2/payload/evidence/5bfcb6.asm) 开头先清1394/1396，再查技能元数据；允许路径最终写1388/138A。当前 [持有根准入](../server/GS/NpcFreshConstruction/Recovered_Held701CurrentAdmission.cs) 只覆盖已安装701/L2、type0、nonPlayer分支，并从实际child槽读取有效等级字节。已知FF零扩展为255是该槽准入比较的值，不是把701施法等级设成255，也不是解除MaxExpand限制。

[命令/当前字段桥](../server/GS/WalkStep/Recovered_Native701CurrentAdmission.cs) 先以low16与(level>>16)&0xff解码命令，后续读取当前ID时转short、等级时转sbyte，并重复读取等级/ID用于缓存查询。所选1390/1392、当前1388/138A、默认child+4和已学/有效槽均须独立。推广至更高ID/等级前应验证各读点的宽度和符号，不能因目录是int字段就默认全范围可用。

### FG-AIADMIT-002：替换属性命中尚未覆盖，准入成功也不等于动作成功

原准入按四对属性145+i/149+i检查：两值非零，且首值low16或high16匹配技能ID，才进入5c00f4。当前持有根实现保留该匹配与读取顺序，但匹配即Unsupported；默认技能非零、有效等级不足等也有独立停点。这里不能把未覆盖分支当作“无替换继续”，更不能从图标、当前技能或配置子技能推断原替换后的动作。

当前已覆盖路径在写当前技能后返回1，但handler仍检查属性177；其正值变更/通知分支在5b8903停止，只有已知非正值才继续同owner缓存重查。前置清零和写入可能已发生，不能因后续停住就叙述为完全未执行或重新排队。返回1只证明这一准入callee成功，未改成功命令S或action140，也不证明目标/冷却/实际技能执行通过。

后续优先闭合实际属性生产者、替换匹配后的完整调用和177状态变化，再增加新技能运行域。需要覆盖零/非匹配/匹配替换、非零默认、等级边界与后续失败的已提交写入；这些是下一步测试要求，不是本批运行结果。

本批 [当前技能准入静态证据](feature-gaps/ai-current-admission-boundaries-20261108.json) 重组原准入函数字节匹配既有pin，核对当前字段宽度、替换停止和177边界；未执行准入、属性注入、AI、技能或构建。

## 第二十八批：技能队列消费与成功记录

### FG-AIQUEUE-001：C复制、pop、D复制与执行成功必须分开

原 [5af3cc命令消费](reverse/gs-ai/phase2/payload/evidence/5af3cc.asm) 先peek并调用readiness。通过后依次将三个qword复制到当前记录C（12F0/12F8/1300），在5af456调用pop，再复制到出队记录D（1308/1310/1318）。这不是“先执行成功再移除”，也不是一次不可分割的原生事务。

当前 [701消费者](../server/GS/WalkStep/Recovered_Native701ConsumerPrefix.cs) 保留上述顺序及每步实际持有根视图核对，随后清158并派发command3；成功记录S与action140不是此段写入。它还用真实同心跳的ReachedCommandBoundary消费令牌，不接受调用者声称“已就绪”。因此FIFO已经空、C/D相等、ReadinessReturned=true、Popped=true或已进入5b880c，都不能当作技能执行成功的证据。

readiness当前有限域仍要求type非20、kind非7、action0及实际ExtraSeries的bit4清零；未知或特殊分支在pop前停住。进入复制/pop后发生失败则可能已有提交写入，现消费者保留前缀并设置故障锁，不回滚、重排队或重放。扩展技能时应把未出队失败与出队后失败分开记录，再追踪同一命令到最终返回、S更新、动作与效果；不能为了重试把旧C重新入队或仅看队列计数补偿。

本批只核验固定基线的有限消费者与原函数指令顺序，未执行队列、故障注入或技能。[消费静态证据](feature-gaps/ai-command-consumption-boundaries-20261108.json) 匹配既有5af3cc函数pin并核对当前复制/pop顺序；不把历史fixture计入本批测试，不修改任何运行代码。

## 第二十九批：飞弹池与区域成员迁移6dd394

本批从固定gs提交重新取得SO2GameSvrD，验证Git blob及原包指纹，并使用仓库既有五块LZMA静态解包器得到已知ELF。仅作为数据反汇编，未加载或执行原GS。新 [来源与8个FDE函数pin](feature-gaps/missile-region-20261108/SOURCE_PINS.json) 和函数体可供后续实现复用。

### FG-MREGION-001：迁移要求实际飞弹池身份，不只是一对坐标

[6dd394](feature-gaps/missile-region-20261108/6dd394.asm) 的参数为this、旧region、新region、飞弹索引（由既有e2494c三个调用点的寄存器准备佐证）。入口要求索引>0且小于全局+14容量，调用 [5d78d2](feature-gaps/missile-region-20261108/5d78d2.asm) 取得MissleSet+78池基址，以0x120步长定位，并核对对象+2C等于索引。索引无效直接退出，不进入迁移或异常队列。

正常分支先从飞弹自身+3C选择旧world，按旧region调用 [6cf252](feature-gaps/missile-region-20261108/6cf252.asm)，再按this的region表及新region调用 [6cf16c](feature-gaps/missile-region-20261108/6cf16c.asm)。region步长为0x1F88，world步长为0xC70。旧world取自对象而新world取自this，不能未经证明将二者简化成同一场景。该函数本体没有直接写飞弹+90，不应把只改region字段视为成员迁移已完成。

### FG-MREGION-002：链节点计数是飞弹+114，不是region总数

6cf252仅在对象+114有符号大于0时，对内嵌节点+F8调用4f2344解绑，然后 [6d85ac](feature-gaps/missile-region-20261108/6d85ac.asm) 把节点+1C减一。6cf16c仅在+114等于0时，将该节点追加到region+98链，再由 [6d8590](feature-gaps/missile-region-20261108/6d8590.asm) 加一。+F8+1C=+114，因此这是同一节点上的计数字段，不能实现为region总数加减。

若原计数>1，移除后仍非零，追加分支不会执行；负值两侧都不进入。这里记录原分支，不宣称这些状态是正常可达。新安全适配若限制计数为0/1、验证链归属或阻止重复成员，应明确标NEW边界，不能靠重置计数掩盖状态不一致。该步骤只涉及成员链，不证明飞弹生成、碰撞或命中已接入。

### FG-MREGION-003：异常region排消息，不等于同步销毁

旧/新region任一负，或新region的 [69b9ec](feature-gaps/missile-region-20261108/69b9ec.asm) 返回0（读取region+1F80）时，6dd394调用 [6d85f4](feature-gaps/missile-region-20261108/6d85f4.asm)，目标为this+38，四值为0xFA1、飞弹索引、0、0。该callee分配记录并追加链；其失败返回值在6dd394中没有被检查。本批不将0xFA1命名为已证实销毁协议，不声称消息消费者或分配器完整恢复。

可落地顺序应为真实池/生命周期与容量生产者、区域表及节点归属、先移除后追加、异常消息生产与消费，再接运动调用者。纯坐标/垂直更新组件不能替代这些所有权和消息步骤。验证需覆盖无效索引、槽身份不符、负region、新region状态0、正常迁移及计数边界；本批只有字节/FDE静态核验，未运行上述用例或新增运行时哈希规则。

## 第三十批：飞弹0xFA1消费与退休后缀

继续使用上批已验证静态ELF，不执行GS。本批 [4个函数pin](feature-gaps/missile-release-20261108/SOURCE_PINS.json) 补足异常迁移消息的下游证据，未宣称所有依赖已恢复。

### FG-MRELEASE-001：找到消息消费者，但排队本身仍不等于退休完成

[6dcf58分派](feature-gaps/missile-release-20261108/6dcf58.asm) 读取消息+18类型；0xFA1分支在6dd0bc取+1C索引，并在6dd0cf调用g_MissleSet上的 [695770](feature-gaps/missile-release-20261108/695770.asm)。这补足上批未定的消费者调用目标，仍不能把6dd394生产消息时刻与该消费者执行时刻合并；队列调度、消息生命周期及延迟期间槽位复用须单独证明。

695770入口只在索引>0且池槽+2C等于索引时继续；本函数在第一次槽访问前未见上界比较，不能据此允许现代适配越界。它读取对象+3C world和+90 region；二者非负时先调用6cf252解除区域成员。接着按模板及技能类型分支清理其他集合和owner关联，包含6b522e/6b55e2等调用，不是单纯从region链移除。这些被调函数的完整语义本批没有验证，不从名称猜测效果。

### FG-MRELEASE-002：对象失效标记与池索引回收是两个步骤

695770尾部先调用 [e23670](feature-gaps/missile-release-20261108/e23670.asm)，再调用 [f6108e](feature-gaps/missile-release-20261108/f6108e.asm)。e23670先调用尚未在本批展开的e2d462，再将对象+2C、+90、+5C写为-1。f6108e另检查索引范围并维护池的索引表/反向位置与+0C计数，其作用不能以单个布尔Disposed代替；本批不把这些槽标记等同于整个对象内存清零或所有资源释放完毕。

因此飞弹可视对象消失、运动停止、区域解绑、消息已排、槽ID失效和池回收要分别记录。后续有限实现若先只支持成员迁移，应继续明确不具备完整销毁；接入退休需补真实队列执行、模板/owner清理、e2d462及池回收生产者，再覆盖重复消息、无效索引、旧消息撞复用槽与移除后的索引一致性。当前消息携带索引，不能凭空声称已有创建代次保护；若新增保护应标明NEW契约。

本批1752字节与4个FDE范围逐一核对原ELF，未运行消息、飞弹创建/销毁、原GS或构建。原包来源、静态解包和指纹沿用上批；未改变运行时资源检查要求。

### FG-MRELEASE-003：补核e2d462只清对象[8,F8)，不清成员节点

对上一批尚未展开的 [e2d462](feature-gaps/missile-release-20261108/e2d462.asm) 已补取48字节完整FDE：将this+8、零、长度0xF0传给 [44b268 PLT](feature-gaps/missile-release-20261108/44b268.asm)。静态重定位表确认该入口的GOT1E8E7D8为memset@GLIBC_2.2.5；未调用动态库或执行原GS。

因此这一步清零半开区间[8,F8)，包括+2C/+90/+5C，但不包括对象首8字节或从+F8开始的成员节点，+114计数也不在范围内。随后e23670再把三处字段设为-1。此证据补足清理顺序，不授权跳过先前区域解绑或后续池回收，也不关闭695770的模板/owner关联依赖。新增64字节（callee及PLT）均匹配原ELF，取证已共享技能路线。

## 第三十一批：飞弹空闲索引预览、创建提交与回收次序

### FG-MPOOL-001：6954a6先预览空闲ID，区域成功后才提交活动索引

新取 [6954a6](feature-gaps/missile-pool-create-20261108/6954a6.asm) 先拒绝负world，再经 [69ba00](feature-gaps/missile-pool-create-20261108/69ba00.asm) 调用 [f61386](feature-gaps/missile-pool-create-20261108/f61386.asm)，且第二参数为0。f61386读取+0C活动边界后的下一个ID；仅参数非零时才递增边界。因此本调用是预览而非已提交分配，不能因为返回正索引便宣布对象已创建。

6954a6随后把池槽+90/+94/+98/+9C/+A0地址交给6d9ade坐标转换，检查输出region及region状态。成功后才写+2C=index、+3C=world，调用6cf16c追加成员，再调用 [f611be](feature-gaps/missile-pool-create-20261108/f611be.asm) 提交活动索引，最后按非零附加参数维护两张关联表并返回index。坐标转换和关联表的内部完整语义本批未恢复，不能忽略这些依赖直接发布玩法生成器。

负region或无效region状态等失败在提交前返回-1，但转换可能已经写入槽坐标。故“未提交活动ID”不等于内存完全没变，也不需要臆造已经占用ID的回滚。新增NEW安全事务须明确与原写入顺序差异。

### FG-MPOOL-002：回收不是简单自由栈，复用次序由双向索引维护

池数组每个8字节条目兼有位置到ID及ID到位置字段，+0C划分活动前缀。f611be验证索引范围及其反向位置；已活动则不再提交，否则增加边界，必要时交换ID并更新双方反向位置。[f6108e回收](feature-gaps/missile-release-20261108/f6108e.asm) 对已在非活动区的索引不重复减计数；活动索引不在尾部时，将尾部ID换到原位置，把回收ID放到旧尾部位置，更新反向位置，最后减边界。

这个顺序决定下一次f61386(this,0)看到的ID。不能替换成单调递增ID、随机ID或另一个自由栈却宣称保持原池行为；也不能把成员链计数+114与活动边界+0C混用。实现还需证明初始索引表、容量、真实对象存储和单线程/独占调用域，不由纯整数数组测试证明Host池已接入。应验证活动头/中/尾回收、重复回收、已活动提交、容量耗尽及创建失败后的再次预览，均未在本批执行。

[本批4函数pin](feature-gaps/missile-pool-create-20261108/SOURCE_PINS.json) 共1151字节，与原ELF和FDE逐一核验；未运行原GS、飞弹创建/销毁或构建。证据已共享技能路线。

## 第三十二批：飞弹生成的实际区域坐标转换

### FG-MCOORD-001：原坐标拆分不是floor网格，也不是纯二维显示坐标

生成函数6954a6调用的 [6d9ade](feature-gaps/missile-coordinate-20261108/6d9ade.asm) 首先将输入X/512、Y/1024向零截断。负值通过加511/1023后算术移位实现，不能直接替换为floor或裸右移。它先清四个坐标输出，再按world+20/+24宽高和+2C/+30起点做半开范围检查；失败时region输出-1。

范围通过后，将两个网格值低16位打包给 [6dd720](feature-gaps/missile-coordinate-20261108/6dd720.asm)。该callee对低/高半字分别减起点，保留16位结果，再按有符号short检查非负及宽高，最后计算row*width+column。由此不能把无限int坐标直接套入原函数并宣称安全；必须证明实际world尺寸、起点和整数域，新增更严格拒绝应标NEW适配。

6d9ade若lookup结果>=world+28则输出-2；否则用region表读取+168/+16C作为坐标原点。它在该比较后没有单独的lookup<0检查，本批不为异常域补造原分支。正常路径先减region原点，向零除32得到两格坐标，再将各余量左移10得到两偏移。这些输出恰由6954a6传入的槽+90/+94/+98/+9C/+A0承接，不能用渲染单位浮点坐标直接写入。

真实接入还需region表、原点、world容量及范围生产者；这一步不是障碍检测、目标查找或碰撞命中。生成失败可能保留已清零/已写输出，不能宣称所有失败无写入。[2函数pin](feature-gaps/missile-coordinate-20261108/SOURCE_PINS.json) 共587字节匹配原ELF及FDE；未执行转换、生成、原GS或构建，证据已共享技能路线。

## 第三十三批：飞弹创建所需world区域映射前置

### FG-MWORLD-001：区域数组来自完整矩形，不能由资源文件存在性压缩

重新核验的 [6da5a6 world加载函数](feature-gaps/missile-world-layout-20261108/6da5a6.asm) 从矩形输入建立left/top、width/height与count，先分配并构造全部0x1F88区域槽、在6da9d1保存数组，再按行列赋坐标、自身索引与八邻接。后续才逐槽尝试Region_S读取。因此飞弹创建6954a6和坐标6d9ade需要的是完整world数组映射，不是仅含已找到PAK成员的稀疏列表。

[6cde00坐标赋值](feature-gaps/missile-world-layout-20261108/6cde00.asm) 将region坐标打包至+4，并写+168=X<<9、+16C=Y<<10及八个邻居packed值；邻居数组索引另由world布局写入。不能把packed身份、region数组索引和原点坐标混作一个ID。

当前 [RegionArrayLayout](../server/GS/RegionArrayLayout/Recovered_RegionArrayLayout.cs) 已保留构造、发布、前缀、赋坐标、reset、自身索引、邻接的有限顺序；[RegionTopology](../server/GS/RegionTopology/Recovered_RectangularRegionTopology.cs) 要求所有槽身份由调用方提供、数量完整且互异，验证world/array归属。应复用并证明这些输入，而非另造按资源文件排序的数组或裸object占位后声称原world恢复。

### FG-MWORLD-002：映射存在与region可用状态须分别证明

当前 [RegionConstruction](../server/GS/RegionConstruction/Recovered_RegionConstruction.cs) 构造写+1F80=0；正常坐标赋值不是激活调用。RegionArrayLayout的ArrayPublishedAt6da9d1只是原指针存储检查点，其LayoutBoundaryAt6dac3f也不是完整加载函数返回或world-ready声明。不可仅因槽存在、坐标可解析、邻接完整就给飞弹创建门提供非零region状态。

6954a6仍实际读取69b9ec的+1F80并拒绝0；6dd394异常路径也读取该字段。后续需追踪真实运行模式的激活/退休生产者，并与world、槽、池生命周期绑定。+1F80不是本批定义的永久布尔值，不能用构造后强置1替代来源。缺文件也不能直接推导全部地形、安全碰撞或区域激活状态。

[本批来源pin](feature-gaps/missile-world-layout-20261108/SOURCE_PINS.json) 核验2函数2361字节及9处当前标记。仅静态取证，不加载world、不激活区域、不生成飞弹；当前NEW有限组件与实际Host注册仍分别记账。

## 第三十四批：区域活动值的持有与衰减生产者

### FG-RACTIVE-001：+1F80不是布尔激活标志

补核 [5d6e20](feature-gaps/region-activity-20261108/5d6e20.asm)：有符号值<=18时写19，否则加1；[5d6e60](feature-gaps/region-activity-20261108/5d6e60.asm) 仅在值>18时减1，其余走日志分支而不是强置0。这里只记录指令语义，不把18解释成秒数，也不将加减称为已证明线程安全引用计数。

[6ce6a4](feature-gaps/region-activity-20261108/6ce6a4.asm) 的尾部在走到6cee74后，对1..18递减一次；减到0时进一步遍历飞弹链，调用6d85f4产生0xFA1消息。>18与非正值不走该递减。该函数前面还有实体更新分支，本批不宣称每次外层tick必定到达尾部或固定频率，更不能以墙钟秒数模拟18次。

因此将region+1F80临时设1只会放行当前非零门，不能模拟原持有/衰减生命周期；后续还可能触发0xFA1清理。完整世界注册要绑定真实调用来源、配对离开及调度，不能为飞弹创建直接伪造永久非零。

### FG-RACTIVE-002：部分生产者来自NPC成员，而非飞弹append

[6ceffc加入](feature-gaps/region-activity-20261108/6ceffc.asm) 在NPC成员操作后调用 [6d8688](feature-gaps/region-activity-20261108/6d8688.asm)，该getter只读NPC+1924字节；非零才调用5d6e20。[6cf0d2离开](feature-gaps/region-activity-20261108/6cf0d2.asm) 也按此字节决定5d6e60。不能仅凭它是玩家、kind5或可见对象就自行替代+1924生产者。

这也不同于飞弹6cf16c只修改内嵌节点/计数的路径。新增飞弹成员不会自动证明region被持有。当前文档提供这些真实调用边，尚未恢复+1924来源、所有其他调用者、完整region循环或消息时机；下一接入需逐一闭合，而不是重写区域结构或跳过活动门。

[6函数来源pin](feature-gaps/region-activity-20261108/SOURCE_PINS.json) 共2936字节与原ELF/FDE核验一致。仅静态审计，无激活、倒计时、销毁或原GS执行，证据已共享技能路线。

## 第三十五批：飞弹对象池构造与索引初始化

### FG-MINIT-001：对象构造与可用索引初始化是两条调用

[695168](feature-gaps/missile-pool-init-20261108/695168.asm) 先调用 [4a27ac](feature-gaps/missile-pool-init-20261108/4a27ac.asm) 将索引头指针、容量、活动边界置零，再初始化两张关联表。随后按全局+14容量申请cap*0x120+8字节，保存数组头数量，逐槽调用 [e235a8](feature-gaps/missile-pool-init-20261108/e235a8.asm)，最后发布对象数组基址到+78。这是原对象池正常构造链；不因看到分配调用而声称已取得真实配置容量或执行过构造。

e235a8安装vptr、构造+F8节点、调用e2d462清[8,F8)，并把+2C写-1。它与退休e23670的三处-1写入不同，不能共用一个未经区分的“重置对象”规则。

另一 [69540a](feature-gaps/missile-pool-init-20261108/69540a.asm) 才用全局容量调用索引初始化，并对槽cap-1到1写+110=i，清关联表、写manager+70=1。+110是内嵌节点+18，不能与槽有效身份+2C互换。该函数没有在索引初始化返回后检查成功值；现代安全owner应显式处理分配失败，但应标明NEW保护。

### FG-MINIT-002：同容量重置保留排列，不能每次重建递增ID

[f60fc2](feature-gaps/missile-pool-init-20261108/f60fc2.asm) 若请求容量等于现容量，仅调用 [f61318](feature-gaps/missile-pool-init-20261108/f61318.asm) 把活动边界+0C置0，保留索引排列与反向位置。容量不同时先经 [f60f78](feature-gaps/missile-pool-init-20261108/f60f78.asm) 释放旧索引存储；新分配成功后逐条令两个dword均为i。故只有新分配正常分支具有identity排列，不能把同容量reset后的下一可用ID固定为1。

f60f78在旧指针非空时才释放并清头部字段；本批不扩大到任意损坏状态或原异常展开等价。还需真实容量来源、对象数组与索引容量一致性、节点构造及关联表初始化，才能建立实际池。显式有效排列的NEW组件可继续存在，但不应将传入排列视作原bootstrap已运行。

[7函数来源pin](feature-gaps/missile-pool-init-20261108/SOURCE_PINS.json) 共978字节匹配原ELF/FDE；未运行分配、构造、reset或原GS。构造中的异常清理、完整allocator和全局容量配置仍不在本批关闭范围。

## 第三十六批：飞弹阶段退出与延迟回收请求

### FG-MRETIRE-001：进入阶段3、排队与实际释放是三个检查点

重新核验既有 [e275c4](reverse/gs-ai/phase2/payload/evidence/e275c4.asm) 完整函数：第二参数仅取低字节；非零分支以对象+3C定位world，再向world+38调用6d85f4(0xFA1,对象+2C,0,0)。此分支没有先写+8C，也没有直接调用695770、解绑或索引释放。队列分配可能失败，调用者不能把“调用已发生”当成“回收已完成”。

低字节为零时，若第三参数为0，则从对象+38读取**有符号字节**作为参数；随后先写+8C=3，再用对象+30技能指针的虚槽+18查询selector 0x48。仅返回值有符号>0时调用6a3260(skill,2,参数)。这里不把selector自动命名成已完整恢复的技能效果，也不把stage2调用视为碰撞/伤害成功。该分支直接解引用技能指针，本函数没有提供空指针保护；有限owner必须证明前置或明确拒绝，不能为无skill对象直接调用该路径。

### FG-MRETIRE-002：阶段分发不是同次调用内循环跑到销毁

经原ELF复核的 [e236ae](reverse/gs-ai/phase2/payload/evidence/e236ae.asm) 在e23a5f读取+8C并单次分发：0→e23b3e、1→e2494c、2→e272c8、3→[e2769a](feature-gaps/missile-retirement-phase-20261108/e2769a.asm)。某个处理器若在调用中将阶段改为3，该分发点不会回跳再次执行3分支。e2769a只是按world与对象索引排0xFA1；正常返回后仍进入共同尾部，包括+88递增。完整入口还有owner/目标身份与world检查，可能提前转e275c4(1,0)，不能忽略这些前置就拿阶段表替代原update。

故后续接入应分别观测阶段改变、队列请求、队列消费者调用695770及池释放。手动有限ReleaseOwned即使正确完成解绑/reset/索引释放，也不是原逐弹update或消息dispatcher已经接入。碰撞处理器是否触发此路径、消息何时被消费、重复请求与槽复用保护仍需独立闭合，不以“下一帧必销毁”替代实际调度证据。

[3函数来源pin](feature-gaps/missile-retirement-phase-20261108/SOURCE_PINS.json) 共1446字节匹配原ELF/FDE；复用两份既有汇编，仅新增e2769a。未执行原GS、碰撞、阶段切换或消息消费，本批不声称恢复实际战斗闭环。

## 第三十七批：world消息队列的消费时序

### FG-MQUEUE-001：原循环先出队，再处理；不是保留失败队首

[6ef994](feature-gaps/missile-queue-order-20261108/6ef994.asm) 获取首节点，向调用方临时记录写command与三个参数，随后unlink并经虚槽+8销毁原节点，最后返回1；空队列返回0。[6dced2](feature-gaps/missile-queue-order-20261108/6dced2.asm) 只有在出队返回非零后才把临时记录交给6dcf58，然后再次尝试出队。它没有预先捕获起始长度、每轮预算或失败自动重入队逻辑。

因此原消息节点在飞弹释放分支执行前已离开队列。现代有限owner若先做安全检查、遇到未知关联保留队首供重试，是合理的NEW契约，但不能宣称严格复现该pop/dispatch顺序。完整移植需要单独定义失败、重试和重复消费策略，不能让日志或模拟“已处理”代替真正释放。

原 [6dcf58](feature-gaps/missile-release-20261108/6dcf58.asm) 的0xFA1分支只取arg1传695770；相邻0x3E9分支才有arg2与当前NPC身份的比较。不能把NPC保护自动套到飞弹消息上并称已有原版generation。阶段/区域生产者已经排出的多个同索引请求，也不能仅因首次释放完成就当作带代次校验的幂等请求。

### FG-MQUEUE-002：全world消息阶段在全world更新之前

重新核验 [67b442](reverse/gs-ai/phase1/evidence/67b442.asm) 的新帧路径：67b668调用全部world的MsgLoop，67b698才调用全部world的MainLoop。[6e8744](gs-network-first-world-sync-20261013/asm/6e8744.asm) 按world索引递增、步长0xC70调用6dced2。故不应实现成“world0消息→world0更新→world1消息→world1更新”后称原顺序。

结合前批region/飞弹更新生产0xFA1的证据，本轮world更新阶段生成的消息已错过本轮这个消息阶段；在这条已证实主干上，要等后续消息阶段才有消费机会。这里不声称已排除所有其他调用入口或并发生产者，也不保证固定墙钟延迟。对单个world，循环持续读取队列而非入口快照，因此分发期间新入同队列的消息有机会在同次drain被读到；消息插入已走过的world与尚未走到的world也不能统称相同批次。

[4函数来源pin](feature-gaps/missile-queue-order-20261108/SOURCE_PINS.json) 共1377字节匹配原ELF/FDE，复用两个既有完整函数，仅新增pop与drain汇编。未执行原GS、消息消费者或调度；实际Host接入、线程模型和跨world注册仍须分别验证。

## 第三十八批：飞弹逐次访问与实时区域成员

### FG-MVISIT-001：调度读取当前活动值与链，不是帧入口快照

复核 [6d9762](reverse/gs-ai/phase1/evidence/6d9762.asm)：world+0C或+10为-1时提前返回；正常路径先6d8f02，再按region数组索引递增遍历。每个槽当场调用69b9ec读取+1F80，非零才进入6ce6a4。完整region布局与创建时非零观测，不等于之后每次调度都会访问该region；把帧入口的活动列表固定下来属于需要另记的NEW行为。

[6ce6a4](feature-gaps/region-activity-20261108/6ce6a4.asm) 直到6cecb5才从region+98读取当前飞弹链头。每轮先在6cecd7调用 [4f230c](reverse/gs-ai/region-uid-companion/evidence/4f230c.asm) 并保存next，随后从当前节点+18读池索引，以0x120步长解析飞弹；模板+20==1时还先调用64ae3e，再于6ced7c调用e236ae。回到6ced81使用之前保存的next，而不是重新从当前节点取next。

因此不能以池中活动索引快照直接替代region链访问，也不能在update后读取可能已迁移的当前节点next。保存next并不证明任意回调删除/复用后续节点都安全；64ae3e的副作用、回调可改变哪些成员及其所有权仍须单独闭合。原 [4f23a8](reverse/gs-ai/region-uid-companion/evidence/4f23a8.asm) 链头获取与4f230c哨兵判定也不能机械替换成包含哨兵的普通next指针。

### FG-MVISIT-002：访问次数不能直接替换成一次core帧

[e236ae](reverse/gs-ai/phase2/payload/evidence/e236ae.asm) 末尾在正常共同尾部对+88加1；前面的无效身份等分支可提前退出。该入口没有NPC+18E8式的全局frame去重门。因此NEW调度若明确限定稳定成员、每帧一次，可作为有限契约；不能宣称原所有动态迁移情形本来均保证一次。

既有e2494c→6dd394会调整飞弹区域成员；若允许任意实时跨区迁移，必须结合目标region是否已访问、保存的next及活动值生产者验证访问机会。这里不声称已构造实际重复飞弹访问或运行见证，也不批准随意增加去重改变轨迹/寿命。现有[checker迁移说明](gs-checker-cadence-20261013/REPORT.md)另有飞弹移动关联NPC导致Player重复访问的条件式证据，不能与飞弹自身访问混为一个已证结论。

[5函数来源pin](feature-gaps/missile-visit-order-20261108/SOURCE_PINS.json) 共4130字节匹配原ELF/FDE，全部复用已保留汇编，无重复提取大函数。未执行world更新、迁移、碰撞或原GS；仅为实际持有链和消息阶段的后续接入提供检查点。

## 第三十九批：碰撞阶段之后不一定直接销毁

### FG-MPHASE2-001：阶段2入口有帧门，不等于伤害已成功

复核 [e27224](reverse/gs-ai/phase2/payload/evidence/e27224.asm)：参数为0时取对象+38有符号字节，先写+8C=2，再按有符号global frame>=对象+CC决定是否调用e25d96。之后还查询skill虚槽+18的selector 0x47，仅正值调用6a3260(skill,1,参数)。写阶段、候选应用调用和后续技能阶段调用必须分别记账；不能仅凭阶段2或scan返回就确认HP变化。

既有[原版命中反馈说明](reverse/gs-ai/phase2/payload/PHASE3.md)记录AI通知早于效果接收门，也明确e25d96保留的是局部证据。本批不扩大该callee覆盖范围，不把碰撞扫描、AI反应、实际伤害三者合成单一成功布尔值。

### FG-MPHASE2-002：完整后继存在重绑与重新激活分支

新核验完整 [e272c8](feature-gaps/missile-phase2-20261108/e272c8.asm) 在+B9非零时先把+10清0。随后+B8非零的分支尝试按+B4查询NPC；若有对象，则可将原主关联信息写到+54/+58、更新方向，再将新对象索引/身份写+4C/+50，取其坐标到+74/+78并刷新方向分量。后续清+AC/+B0、把+8翻倍、清+B4/+CC及部分缓存。这里仅列字段和调用，未恢复这些flag的所有生产者，不能擅自命名为已实现的反弹规则。

无论+B4 lookup是否成功，这一+B8分支最终都会把+B8清0并调用e24486。故“查不到候选就立即删除”不是该函数的指令行为。方向计算/坐标查询等callee也有独立前置，不可用默认零替代未知返回。

+B8为0时，原指令对+6C字节做xor1/test，再检查有符号+B4：只有字节**恰为1且+B4<=0**时调用e24486，其余调用e275c4(force=0,参数=0)。不要把原始字节2、255等全部按nonzero=true映射到前一分支。e24486尚有自身资格与模板逻辑，调用它不保证激活成功；e275c4(force0)也只是先转阶段3及可选技能回调，并非当场回收。

本批提供phase2入口→下次阶段分发后继的原始边界，不能把当前静止弹有限“碰撞后下一帧退休”规则推广到全部原飞弹。[2函数来源pin](feature-gaps/missile-phase2-20261108/SOURCE_PINS.json) 共926字节匹配原ELF/FDE；仅新增后继函数，未执行原GS、碰撞、AI通知或伤害。

## 第四十批：飞弹步进返回值与碰撞探测顺序

### FG-MSTEP-001：0/1/2不是统一命中布尔值

复核 [e250ba](reverse/gs-ai/phase2/payload/evidence/e250ba.asm)：模板+20不等于2时，先以当前region、格坐标及子格偏移调用6d9e28；仅返回**低字节恰为1或3**时立即返回2。随后同样在模板类别不为2且第三参数非零时，才调用e2525c；其低字节非零返回1。类别2绕过这两个检查，不能因此宣称穿透所有物理/目标或伤害规则。

若未提前返回，第二参数为0且对象+24非零时直接返回0；否则按+24有符号值0或1..3等分支算位移，调用e26cbe，再将其低字节恰为1映射成0，其余映射成2。返回0可能意味着没有移动也没有扫描；返回1只表示到达候选扫描成功边界；返回2可能来自不同失败来源，不能自行等同“命中障碍”。e2525c、e26cbe仍各自有完整输入与副作用要求，不提供凭空默认返回。

[调用者e2494c](reverse/gs-ai/phase2/payload/evidence/e2494c.asm) 的e24c5c、e24dc2、e24e69三个callsite在返回后先检查region变化，必要时调用6dd394，再处理返回1→e27224或2→e275c4(force0)。因此有限接入不能先按bool退出而漏掉成员迁移。阶段回调、实际效果及延迟销毁仍沿前批边界分别闭合。

### FG-MSTEP-002：world探测先归一化邻区，缺邻区不是0

新保存的 [6d9e28](feature-gaps/missile-substep-gates-20261108/6d9e28.asm) 将两个附加偏移加到子格偏移，分别进行一次0x8000进/借位；随后先处理X格越界（16格宽），再处理Y（32格高），沿当前region邻接字段+130/+140、+138/+128移动。任一所需邻接为-1就返回-1；正常路径把子格偏移算术右移10位交给6cf71c。

这是每轴一次的有限归一化，不是可吞任意大位移的while或模运算。X迁移后Y查询使用更新后的region，不能直接以旧region的两个邻居任意拼接。函数也没有先验证任意world/region索引安全性，真实owner必须提供合法布局与输入域。

特别是-1在e250ba处截成低字节255，**不等于1或3**，故该位置并不直接返回2，后续扫描/移动仍可能处理它；这绝不等于证明地图缺失可通行。6cf71c及资源格状态生成者尚未在本批展开，不能以未知地形填0伪造兼容。

[3函数来源pin](feature-gaps/missile-substep-gates-20261108/SOURCE_PINS.json) 共2884字节匹配原ELF/FDE。仅新增world探测函数，未执行原GS、步进、碰撞或地形加载，证据已共享技能路线。

## 第四十一批：区域格形状与附加层返回值

### FG-RCELL-001：地形DWORD与附加byte层不是同一索引布局

补核上批world探测尾部调用的 [6cf71c](feature-gaps/region-cell-probe-20261108/6cf71c.asm)。输入为region、格x/y及子格u/v；先读region+0x170+4*(32*x+y)的DWORD，取低4位为候选返回值、bit4..7为形状。不能把这份数组按16*y+x读取，或直接把整个DWORD当阻挡类别。

形状2在u+v>32时清候选值，3在u<v时清，4在u>v时清，5在u+v<=31时清；其余形状保持原低4位。比较是原有符号dword算术，边界32、31及对角线等号都不能用视觉近似代替。本函数没有自带格坐标bounds检查；正常region及子格输入仍依赖上游，不授权对任意损坏输入索引。

### FG-RCELL-002：形状清零后仍要查询附加层

形状处理后若候选非零，直接返回该值。候选为零时，另按**16*y+x**查region+1570的byte层，非零返回5；否则查region+1170的byte层，非零返回4；都为零才返回0。因此静态低4位为0，或三角形判为非覆盖，都不能跳过后两层直接断言完全空闲。

这里仅以偏移区分附加层，不擅自给它们赋予NPC、物件或玩家类别；具体写入/加载生产者尚未补齐。两层优先级为1570在1170之前，不能合并成一个bool，也不能把未知层默认填零冒充原world已装载。

结合e250ba调用者的精确门，其当前位置检查只对返回低字节1/3走立即返回2；本函数的4/5及其他低4位并不在那个特定早退集合。不同移动/寻路调用者可能有不同判断，不能把飞弹门推广为地图全局“可行走”规则。后续地图资源与技能运行接入应分别验证格数据、子格形状、附加层和调用者策略。

[单函数来源pin](feature-gaps/region-cell-probe-20261108/SOURCE_PINS.json) 312字节与原ELF/FDE一致；未执行原GS、加载地图、探测真实格或改变碰撞规则。证据同时共享技能与地图路线。

## 第四十二批：不能直接复用移动探测叶子作为飞弹探测

### FG-RQUERY-001：两个相邻原函数的附加层读取门不同

上一批6cf71c与既有 [6cf854](gs-movement-probe/evidence/6cf854.asm) 使用相同格数组布局、低4位和形状公式，但附加层读取条件不同。6cf71c先做形状计算，**最终候选为0**才读附加层；6cf854在6cf8c1先看**原始低4位是否为0**，非零便进入形状分支，若形状返回0也直接返回，不再读附加层。

6cf854还有额外参数门：原始低4位为0时，仅在该参数非零才读+1570/+1170，否则直接返回0。6cf71c没有这个附加参数。相邻地址、相同三角公式和共同底层数组，不构成两个函数可互换的证据。

可手工核对的条件例：原始DWORD=0x21（形状2、低位1），u=20、v=20，+1570层非零。两函数都把三角候选清为0；6cf71c随后返回5，而6cf854直接返回0，不读取该层。另若raw=0、+1570非零，6cf854额外参数为0也返回0，而6cf71c返回5。这是静态分支推导示例，不是原GS运行结果，也不证明这些组合在真实已装载region中实际发生。

### FG-RQUERY-002：当前移动组件的正确实现不能被当成飞弹适配

固定基线的 [Recovered_DynamicBarrier](../server/GS/MovementProbe/Recovered_DynamicBarrier.cs) 明确保留6cf854的raw低位非零先返回，以及未知层只在实际读取分支阻塞；[MovementProbe契约](gs-movement-probe/CONTRACT.md)另限定稳定快照、坐标归一化及同格code4抑制。这些均不是6cf71c的等价接口。此次差距不是指出该移动组件有bug，而是阻止后续为飞弹直接借用它造成错误短路。

可以共享已经证明一致的纯形状算术，但必须把不同读取时序、额外参数、未知值和调用者返回码策略保留在各自叶子。尤其“未读取的未知附加层”与“需要读取但来源缺失”应有不同处理，不能统一填零，亦不能为了复用让所有分支额外读取。

[两叶子来源pin](feature-gaps/region-probe-distinction-20261108/SOURCE_PINS.json) 共651字节再次匹配原ELF/FDE，复用既有证据，无新增二进制片段或运行修改。未执行原GS、移动组件测试、地图加载或飞弹；既有历史验收计数未作为本批结果。

## 第四十三批：候选标记使用目标NPC持有的字节序列

### FG-MCAND-001：B4记录与B8标记不是一次伤害成功返回

重新核验 [e2525c](reverse/gs-ai/phase2/payload/evidence/e2525c.asm) 完整函数：入口有+0C有符号>0x113、+16/+17零、主关联NPC查询为空等提前返回0。中部还包含候选、状态、属性与技能查询门，本批不把这些callee假设为已恢复的通用命中测试。

在到达e25c12的路径上，先把候选NPC索引写入对象+B4，再查询skill虚槽+20的selector0x4C，带上该路径的level及主关联NPC；结果作为阈值传 [5d764a](feature-gaps/missile-candidate-state-20261108/5d764a.asm)。只有返回低字节非零才写+B8=1，假分支并不在这里写0。因此不要把一次未置位当作清除既有标记，也不能把B4或B8视为HP扣减凭据。前批e272c8消费这些字段的重绑分支仍是后续阶段行为。

### FG-MCAND-002：阈值检查先推进候选自己的状态，不是全局随机抽签

5d764a无条件先调用 [5ce05a](feature-gaps/missile-candidate-state-20261108/5ce05a.asm)。后者读取该NPC的sbyte(+1440)、byte(+1441)、byte(+1442)，返回以下表达式的低8位：((sbyte1440 * byte1441 + 50) * byte1442 + byte1441)。返回前推进+1442：旧值255写1，其余写旧值+1。这里的持有对象是传入的候选，不是飞弹或固定全局RNG。

5d764a再把返回byte取余100，以有符号比较判断余数<threshold；先消费后比较，没有threshold<=0或>=100的提前返回。故即使结果必假/必真，跳过消费也会改变该NPC后续序列。不要用新Random、GLIBC rand或固定百分比结果替代，亦不声称此字节映射在0..99均匀。

本批对原乘41/移位/减100指令的256个byte输入做Python算术核对，均与byte%100一致；这是静态算术模型核验，不是运行原GS或测试当前游戏。原1440/1441初始化与重置来源仍须绑定正确NPC生命周期，不能拿显式样例值冒充实际对象状态。

[3函数来源pin](feature-gaps/missile-candidate-state-20261108/SOURCE_PINS.json) 共3091字节匹配原ELF/FDE，复用完整scan，仅新增两个小callee。未执行碰撞、AI回调或伤害，已向技能路线共享。

## 第四十四批：候选序列的设置与推进不是同一种计数器

### FG-NSEQ-001：设置+1441总是把抽取游标+1442重置为1

补核 [5d75a8](feature-gaps/npc-sequence-reset-20261108/5d75a8.asm)：保存参数低8位到NPC+1441，然后无条件写+1442=1，不改+1440。即使设置值等于旧值，也会重置游标，不能把它优化成“值未变就不写”。[5d7612](feature-gaps/npc-sequence-reset-20261108/5d7612.asm) 先将另一参数低8位写+1440，再调用5d75a8设置+1441及游标；两个输入截断都属于原字节行为。

[5d75d0](feature-gaps/npc-sequence-reset-20261108/5d75d0.asm) 则先对+1441加1并存回byte，再把新byte交5d75a8。所以+1441在255时会变0并把+1442设1。这与上一批5ce05a每次抽取推进**+1442且255→1**不同，不能用一个统一“非零环形计数器”处理两个字段，也不能假定+1441永远非零。

### FG-NSEQ-002：当前有限初始化入口不是全NPC序列生命周期

固定基线 [Held701TargetPrefix](../server/GS/NpcFreshConstruction/Recovered_Held701TargetPrefix.cs) 在+1441为0时取NPC身份低byte，按原调用点写+1440、+1441=1、+1442=1，再写+1443；代码明确这一分支没有随机调用。另一个[HandlerRandom](../server/GS/NpcFreshConstruction/Recovered_Held701HandlerRandom.cs)使用自己的有界样本来源，不能把两者或上一批候选自身抽取混作同一个RNG。

新候选序列owner可以实现这些已证字节操作，但仍必须证明哪个真实NPC、哪个实际调用点有权设置或推进。当前701有限入口、其他NPC构造、技能执行前缀与碰撞候选读取应分别接线，不能只因字段名相同就重置每个候选，或在每次碰撞前用UID重新播种。本批不修改冻结的追击/回位或其调用入口。

[3函数来源pin](feature-gaps/npc-sequence-reset-20261108/SOURCE_PINS.json) 共162字节匹配原ELF/FDE。仅静态设置/推进边界，未执行原GS、NPC更新、候选抽取或构建；原全部调用者及顺序尚未宣称闭合。

## 第四十五批：格内候选选择与候选自身序列是两个来源

### FG-MCHOICE-001：原扫描不是所有可见NPC中任选

复核e2525c使用的 [6d22aa](reverse/gs-ai/phase2/payload/evidence/6d22aa.asm)：先要求格x在0..15、y在0..31。region+1170的byte计数为0时，只有附加标志低byte恰为1且region+1770+4*(16*y+x)的索引值为正才继续，否则返回空。此门不同于仅扫描一个现代碰撞空间索引，也不能用有地图坐标就推导候选存在。

正常候选来自region+08、+38两个成员链，之后按参数门可能加入+1770格索引对应的额外对象；期间有格匹配、状态、关系mask等检查。临时数组最多保留4个，通过后达到4会跳过后续收集。原链顺序、计数读数与过滤影响进入数组的对象，不能等价替换为先收集所有对象再排序/随机选最近者。这里不展开关系callee或断言两个链涵盖全部可碰撞实体。

### FG-MCHOICE-002：有候选才调用GLIBC rand，且一个候选也会调用

尾部仅在候选count为1..4时调用44bee8，静态PLT和GOT重定位确认这是rand@GLIBC_2.2.5；随后以返回值对count作有符号除余，取该数组元素。count=1仍消耗一次rand调用，不能优化掉；没有候选则不消耗。此函数内没有重新播种，也没有赋予调用方任意替换RNG的原版等价声明。

这与上批5d764a消耗**已选候选NPC自身1440/1441/1442**序列是两个先后独立来源。把两者共用一个新Random、把候选数为1时跳过全局消费，都会改变后续可观察序列。

可选输出指针也不是统一初始化的命中bool：到达额外对象阶段且参数非零才先写0；若最终选中的数组位置恰为该额外对象位置才写1。之前坐标/可用性提前返回或收集4个直接跳尾的路径不会保证把输出清零。调用者必须保留原输入/输出约定或显式标注NEW初始化，不能把未写输出视为已证明的false。

[完整函数来源pin](feature-gaps/missile-candidate-choice-20261108/SOURCE_PINS.json) 共1398字节匹配原ELF/FDE，并记录rand重定位。仅静态来源与消费顺序核验；未调用rand、执行原GS、候选扫描或伤害。

## 第四十六批：受击AI通知的资格对象与原始来源不同

### FG-AIHIT-001：关系门使用解析对象，回调仍传原始来源

复核飞弹效果链已引用的 [58ba7e](reverse/gs-ai/phase2/payload/evidence/58ba7e.asm)。来源参数为空即退出；随后通过来源的虚槽+10/+08分支，直接取来源或按来源+178到NPC池解析一个对象。此解析对象用于后续关系资格，不等于可以把原始参数替换掉。

还要求接收端当前AI指针（此子对象+A8）存在，owner（+B8）不处于4d4906检查的action5/6。关系查询结果若包含0x62001任一位，会再经5ce6fc、4e3452解析并重查关系。最终严格要求结果**等于8**，而非仅含bit8；额外关系位不能在此自动接受。所涉虚方法与关系callee仍有各自前置，不按名字推测所有来源类别。

通过后先写接收子对象+2C=0，再调用当前AI的虚槽+08，event参数为0、owner为+B8、两个附加指针为子对象+04/+08；关键source参数重新从**最初传入的来源**取出，而不是前面用于关系判断、甚至二次转换后的对象。后续实现必须同时保留原source和资格解析对象，否则即使资格判定相同，AI事件内容也会变化。

### FG-AIHIT-002：AI资格通过不等于技能执行或伤害成功

既有[命中反馈证据](reverse/gs-ai/phase2/payload/PHASE3.md)将这一通知置于效果接收门之前；它不是“扣血成功后才反击”的证明。58ba7e调用的是当前持有AI的虚方法，不能把任意NPC替换成固定701或通用反击处理器，也不能因为进入回调就确认已经排技能、开始追击或命中。

可落地的有限接入应显式传递原source、接收owner、实际当前AI身份与关系返回值，再分别记录回调是否调用及其后续动作；未知转换与身份不能用空占位通过。只读原证据不改变冻结的追击/回位路径，本批未触碰其代码。

[完整函数来源pin](feature-gaps/ai-hit-source-routing-20261108/SOURCE_PINS.json) 共559字节与原ELF/FDE一致，复用已有汇编。未执行AI事件、技能、伤害或原GS；未把历史局部callee证据升级为整个战斗闭环。

## 第四十七批：效果接收返回值不是伤害事务结果

### FG-ERECV-001：返回0可能已经有写入与属性变更调用

复核 [5b5dfc](reverse/gs-ai/phase2/payload/evidence/5b5dfc.asm)：先按来源索引查NPC并调用6c0140查询技能，任一为空返回0。成功取得二者后，先通过4b9edc读取来源字段并写接收者+1240，才进入后续属性门。因此不能把所有返回0当成“完全未修改”。

接收者属性0x15F>0且技能ID不为0x16E时，还查询skill虚槽+10的selector6；值为9、11、13、16、18之一的分支调用60abe0(...,0x15F,-1,1)，再重新查询属性，非正时还调用60e794(...,0x157)，最后返回0。本批不为这些属性擅自取护盾/免疫业务名，也不声称外部callee全等价，但确实不能在返回0时自动回滚为无事发生。

### FG-ERECV-002：应用分支与第二技能没有统一成功短路

正常路径继续查询selector6/8，调用5c372a取得两个输出，随后按分支调用5c5d52、5c4904或5c4008等效果处理器，还包含其他后续调用。共同尾部返回1不是一个从HP差值、扣血结果或所有callee返回值汇总的成功值；完整伤害/状态公式仍需各callee证据，不能只恢复此分发壳就宣称原版伤害实现。

[5b4484](reverse/gs-ai/phase2/payload/evidence/5b4484.asm) 在5b535f调用5b5dfc后没有测试其返回值，而是直接检查另一组参数：第二技能ID在1..65535、level在1..20时，于5b53b1再调用5b5dfc。故第一技能返回0不构成这里“跳过第二技能”的门，也不能为两个调用擅自添加共同原子事务。

这与此前AI通知先于效果接收的证据一起，要求区分来源通知、效果资格、局部写入、每次技能分发和最终伤害观察。后续有限实现可以对未知callee显式停住，但应记录已经发生的持有状态变化，不能靠一个HitSucceeded布尔值假装覆盖整条链。

[两函数来源pin](feature-gaps/effect-receiver-return-20261108/SOURCE_PINS.json) 共5548字节匹配原ELF/FDE，复用已有完整汇编；未执行属性变更、效果处理器、伤害或原GS。此批没有把未展开的callee标为已恢复。

## 第四十八批：同一次效果分发可连续进入三个处理通道

### FG-ECHANNEL-001：三个门是顺序执行，不是互斥switch

进一步核验 [5b5dfc](reverse/gs-ai/phase2/payload/evidence/5b5dfc.asm) 的5b6025..5b6184段：先调用5d6f4c(skill,0,level)，返回值有符号>0则调用5c5d52；返回后继续查询通道1，接收者kind不为4或14且查询值>0则调用5c4904；随后仍查询通道2，按同样kind和值门决定5c4008。通道0没有这一段kind4/14跳过门，不能把后两个门提到所有通道前面。

因此一技能一次分发可在条件满足时进入多个处理器，而不是选一个类型后整体返回。5c5d52、5c4904、5c4008的返回寄存器没有在此用于短路下一通道。后两次还共享此前初始化的同一个局部byte地址（rbp-39）作为输出参数，不应擅自为每次调用换成独立副本；具体用途与写入仍属callee待查边界。

### FG-ECHANNEL-002：level查询来自三个独立表，未知输入不等于0

[5d6f4c](reverse/gs-ai/phase2/payload/evidence/5d6f4c.asm) 是直接dword读取：selector0读取skill+1D84+4*level，selector1读取+93F8+4*level，其他selector读取+10A6C+4*level。本函数没有selector==2检查，也没有level范围或数组是否加载检查。当前调用点确实传0/1/2，不可据此宣称函数本身拒绝其他值。

后续托管组件应由已验证skill对象与level提供这三个来源值；未加载或越界须明确NEW拒绝，不能填0伪造“原表表示无需处理”。仅看到查询值为正，只证明到达特定效果处理器，不证明伤害数值、Buff或即时效果已实现；本批不为三个表擅自恢复完整业务名称。

[两函数来源pin](feature-gaps/effect-channel-order-20261108/SOURCE_PINS.json) 共1241字节匹配原ELF/FDE，均复用现有证据。该批细化上一批分发边界，不新增玩法或执行伤害；完整三个处理器仍待独立恢复与验证。

## 第四十九批：效果记录地址与跨通道共享标记

### FG-ERECORD-001：数量表和记录表是不同布局

新核验 [5d6fac](feature-gaps/effect-record-layout-20261108/5d6fac.asm) 是地址计算，不是上一批5d6f4c的数量dword读取。它按selector0/1/其他分别返回skill基址+1DD8/+944C/+10AC0，再加level*0x5A0和recordIndex*0x48。每条记录72字节，level步幅1440字节，但本函数没有level、recordIndex或selector的合法性检查，不能因步幅可容20条就宣称所有表必定填满20条。

[5c4008](feature-gaps/effect-record-layout-20261108/5c4008.asm) 入口以selector2、传入level、recordIndex0取得首记录。它另使用上层传入的数量，并进行更多属性/skill查询、记录转换与后续处理；不能直接把数量表中的一个值当作伤害数值或完整效果对象。托管恢复应分别证明数量、记录集合和加载来源，未知不能用默认空数组静默通过。

### FG-ERECORD-002：共享byte确有读取与写入，不能每通道重置

上批指出后两通道收到同一个局部byte地址；5c4008在5c432b实际读取这个指针，按原byte xor1/test分支。其特定属性与记录门通过后，在5c4442调用60abe0改变属性0x15F，必要时5c447f调用60e794处理0x157，随后5c4488把共享byte写1并继续记录循环。进入这一分支之前的完整资格门仍需保留，不能无条件把这些调用当作所有效果的共同步骤。

该byte不是一个仅供最终返回的装饰输出，也不自动代表HP扣减成功。若在第二、第三通道之间重置，或将每条记录分别复制一个独立byte，就可能改变后续分支。这里只证明该消费者的可观察读写，尚未展开另一通道全部生产者与每条记录的业务效果。

[2函数来源pin](feature-gaps/effect-record-layout-20261108/SOURCE_PINS.json) 共2481字节匹配原ELF/FDE。完整函数体保存不等于所有callee语义已恢复；未执行原GS、属性变更、效果或构建，已共享技能路线。

## 第五十批：动态占用层的实际写入叶子与Ready调用点

### FG-OCCPROD-001：+1170/+1570由计数操作产生，不是永久bool

补取完整 [6cfab6 Add](feature-gaps/region-occupancy-producers-20261108/6cfab6.asm) 与 [6d048c Remove](feature-gaps/region-occupancy-producers-20261108/6d048c.asm)。两者先检查格x在0..15、y在0..31。mode0作用于+1170，mode1作用于+1370，mode2先作用于中心+1170，再处理+1570九格足迹；各byte按增加上限255、减少下限0分别处理，不把重复调用视为幂等。

mode2中心已饱和（Add255）或为空（Remove0）时直接返回0，不触碰足迹；否则先改中心，足迹按(0,+1)、(0,-1)、(0,0)、(+1,+1)、(+1,-1)、(+1,0)、(-1,+1)、(-1,-1)、(-1,0)顺序访问。每格独立裁剪在本region范围内，独立跳过饱和/空值，没有跨邻区补写或全足迹原子预检。Add的value参数在mode0/1/2路径未使用。

因此+1570不是从“这个NPC在此格”直接写1而来，也不能由当前帧空间查询临时生成后冒称原持有计数。mode3是另一种DWORD格索引路径，不在现有有限byte操作支持范围内；不能用mode0替代或把它当无效mode。

### FG-OCCPROD-002：普通Ready先入成员链，再登记占格

复核 [6745d6 Ready](gs-network-first-world-sync-20261013/asm/6745d6.asm) 的普通已到达路径：6746c8先调用6ceffc加入region NPC链；随后读取NPC+15C，恰为4则传mode2，否则mode0，以NPC+80/+84格坐标、+74 world和+7C region调用6cfab6，value=0。67473e返回值在此没有被测试，之后继续67477c→6dd9c4接收者注册。这不是所有NPC出生/所有登录分支的统一入口，也不是仅收到Ready就已保证上述前置成立。

占格参数mode与NPC kind在这一**具体调用点**有映射，不能给全系统直接定义mode=kind。也不能先设region活动非零、把overlay清零，再用这一个调用点证明所有现存NPC已登记；完整entry/exit/移动配对仍需实际owner与来源。

### FG-OCCPROD-003：复用已有叶子，但不能把观测副本当真实世界

固定基线 [MovementOccupancy](../server/GS/MovementOccupancy/Recovered_MovementOccupancy.cs) 已恢复mode0/1/2有限byte操作和相同足迹顺序。其New_OwnedOccupancyState复制三层显式nullable观测；未知不是0，遇到后续未知可能已有前写，不能无条件重试或回滚。应复用这些已证运算，并让飞弹6cf71c读取同一持有层的当前结果，而不是每次重新创建一个全零或孤立快照。

但现有组件本身不证明真实Ready、移动、退出均已接线；原同格Remove再Add、饱和及部分状态也不是代数可逆事务。未满足实际世界资格时，安全有限实现必须继续报告缺失，不伪造空地形/空占用。

[3函数来源pin](feature-gaps/region-occupancy-producers-20261108/SOURCE_PINS.json) 共6673字节匹配原ELF/FDE；未执行原GS、Ready、占格变更或构建。原函数体和可用复用边界已共享技能路线，冻结的追击/回位代码未修改。

## 第五十一批：mode3是覆盖式候选索引足迹，不是byte占用计数

### FG-OWNGRID-001：写入value与清零均不核对旧owner

在上批完整Add/Remove函数中继续核验mode3分支：[6cfab6](feature-gaps/region-occupancy-producers-20261108/6cfab6.asm) 从6d015e开始，按与mode2相同九格顺序，在本region边界裁剪后向+1770+4*(16*y+x)写入传入value。不是加1，不是集合追加，不先检查旧值是否相同，也不在此检查value为正。完成后写region+1F7C=1并返回1。

[6d048c](feature-gaps/region-occupancy-producers-20261108/6d048c.asm) 的6d0b30分支同样逐格裁剪，但直接把这些DWORD写0，函数参数中没有待删除owner索引，分支也未比较旧值。因此两个足迹重叠时，较后Add会覆盖前者；较后Remove也不能按“只删除自己的索引”解释。这个条件式后果不证明实际调用链允许任意重叠，本批不据此宣布原版缺陷或擅自修复。

Add的+1F7C写入不能类推为Remove也会写；本次Remove完整函数没有对应标记写入。+1F7C的消费者和真实mode3调用资格仍未闭合，不以名称猜测刷新调度。

### FG-OWNGRID-002：此层进入候选收集，不等于地形阻挡层

前批 [6d22aa](reverse/gs-ai/phase2/payload/evidence/6d22aa.asm) 额外对象分支会从这份+1770 DWORD索引取NPC，再经对象/状态/关系门加入至多4个候选。它不是+1170/+1570 byte层，6cf71c地形叶子也不直接读取+1770。仅给现有动态byte层赋值，并不能声称该额外候选来源已可用。

当前MovementOccupancy明确不支持mode3，这一限制应继续保留到真实写入者、对象身份和所有权得到证实。若现代owner选择防止覆盖、核对代次或限定不重叠，应标为NEW约束；不要把byte计数、集合或身份安全删除冒称原mode3算法。即使补齐这个DWORD层，候选过滤、rand选择及后续效果仍各有独立门。

[三函数来源pin](feature-gaps/region-owner-footprint-20261108/SOURCE_PINS.json) 共6423字节匹配原ELF/FDE，全部复用已保留证据。未执行mode3、生成NPC、修改占用或运行原GS；共享给技能路线的是准确的未接入边界。

## 第五十二批：type4创建占用与移动占用不能只按kind统一

### FG-NPCOCC-001：创建有候选查询分流，移动重新选mode

完整 [4ca9f6](feature-gaps/npc-occupancy-lifecycle-20261108/4ca9f6.asm) 在位置与region资格门之后先于4cad05调用6ceffc加入成员，再读新对象+15C。非4走4cb232的Add(mode0,value0)；等于4则进入一串6d22aa查询。查询非空会短路至4cb130，最终走4cb1d9的Add(mode0,value0)，随后写对象+1354=1；这些查询均空则走4cb17d的Add(mode2,value0)，随后写+1354=0。三处Add返回值均未作为随后返回对象指针的成功门。

这不是只看+1170是否空的九格容量测试。6d22aa是前批已核实的候选筛选/选择函数；不能替换成“任意非零byte即有人”。本批不把+1354命名为永久碰撞开关，也没有证明整个对象后续生命周期只由这一个字段决定。

完整 [5ffd94](reverse/gs-ai/phase2/payload/evidence/5ffd94.asm) 在本次移动通过其前置后，于5fff68以0x400查询5d6ebe；结果为0才执行旧格Remove。Remove的mode在5fff82重新由解析得到的NPC根+15C选择：4为2，其余0，未读取+1354。位置更新后6002b9再次查询0x400，允许时6002cb重新按kind选mode并于60033c调用新格Add。不能缓存一次flag/kind替代所有原读取，也不能把首次创建选择的mode直接当移动mode。

### FG-NPCOCC-002：成员、计数与动作结果是不同资格

已有 [MovementOccupancy说明](../server/GS/MovementOccupancy/README.md) 明确记录type4创建/移动差异并阻止live type4激活，本批补齐完整创建FDE及可复核分支依据，不宣称这个缺口已修复。原叶子会饱和或拒绝中心写入，而上述调用处不据返回值撤销成员资格；不能把成员存在等同于完整足迹成功登记。

后续接入应先证明同一真实region owner、对象身份和实际生命周期路径，并继续区分普通Ready、完整创建和移动。不能借本批静态证据重新执行冻结构造/追击入口，也不能把独立overlay组件或shadow移动结果注册为第二份权威占用。若限定有限类型或加入事务/一致性门，应明确为NEW边界而非声称原调用链已有这些保证。

[两函数来源pin](feature-gaps/npc-occupancy-lifecycle-20261108/SOURCE_PINS.json) 共4173字节逐字节匹配原ELF与完整FDE。只读静态对照，无原GS执行、运行接入、构建或NPC创建；已与技能路线共享。

## 第五十三批：移动返回0仍可能恢复坐标并再次生产占用

### FG-MOVERESTORE-001：缺邻区路径不是无副作用拒绝

继续核验完整 [5ffd94](reverse/gs-ai/phase2/payload/evidence/5ffd94.asm)：6001cb检查X处理后的region为负时跳600346；那里只比较region是否精确为-1。等于-1才从局部保存值恢复+7C、+80、+84、+8C、+90，即region、格坐标和两个offset，然后按解析根+15C的kind4=>mode2、其余mode0，于600405调用Add，60040a返回0。不应把该分支扩展成所有负数都恢复，也不能给原函数补出不存在的通用非法region保护。

这个恢复没有还原整个对象。此前5ffeb1调用6005ae写方向，保存旧region/位置发生在其后；该恢复段仅上述五个字段写回。Add返回值也被随后明确写eax=0覆盖。因此“动作结果0”不等于“没有更新方向或占用”，更不是可以任意重放请求的幂等保证。

### FG-MOVERESTORE-002：正常路径的flag门不能搬到恢复Add

新保留的 [5d6ebe](feature-gaps/npc-move-restore-20261108/5d6ebe.asm) 是精确的DWORD +138按传入mask执行AND并返回原结果，不归一化为1。移动前后调用以0x400检测是否为零；其含义不能从函数名猜成通用可移动性。

正常旧格Remove与新格Add各有一次这个门，但600356至600405的恢复路径没有再调用5d6ebe，也不以旧Remove返回值为条件。移植时若加“只在确实Remove成功后补Add”的一致性保护，应明确是NEW策略而非原分支复刻。仅凭这一静态路径，不足以断言实际世界必然能触发占用泄漏或证明哪种输入可达；原前置探测、有效region关系与对象生命周期仍需共同取证。

固定基线 [FiniteWalkStep](../server/GS/WalkStep/FiniteWalkStep.cs) 在越出本region格范围时报告Unsupported，不执行这一跨区恢复尾部。这是明确的有限域，不应为了给飞弹提供“动态占用”而把其shadow结果或上述缺邻区恢复推断当真实现场更新。

[两函数来源pin](feature-gaps/npc-move-restore-20261108/SOURCE_PINS.json) 共2077字节匹配原ELF与完整FDE。无原GS执行、运行链修改或构建；本批与技能路线共享，冻结入口保持不动。

## 第五十四批：候选应用的下次frame写入早于效果接收

### FG-APPLYENTRY-001：补齐完整函数，区分入口门与后续效果

本批新增完整 [e25d96](feature-gaps/missile-apply-entry-20261108/e25d96.asm)，FDE为[e25d96,e26cbe)，保留旧PHASE3局部证据原样，不把“字节完整”冒称整函数业务语义已恢复。

入口通过对象+30的skill虚槽+10查询selector0x1F，非零直接退出；随后对象+18或+19任一byte为0也直接退出。再以对象+4C调用4bb42e解析owner，空则退出。这四个早退均直接到函数尾，不经过后面的CC写入或F0清零。不能仅凭phase2、B4候选索引或已存在skill指针，就宣称进入效果接收。

通过这些门后，e25e45读取有符号DWORD +C8，只有其大于0才在e25e79写+CC=global frame+C8；加法为32位结果，不是NEW UTC毫秒截止时间。C8非正不在此归零CC。这个写入位于候选遍历和58ba7e/5b4484调用之前，因此不能把CC前推当成伤害成功记录，也不应等到HP变化才替原函数更新它。

### FG-APPLYENTRY-002：尾部清理与早退有不同状态后果

正常尾部e26c8f把对象+F0写0，再返回；前述四个入口早退经e26ca2/e26ca5/e26ca8/e26cab跳过这次清零。完整体还包含条件外部调用与多处分支，本批不为F0或这些callee猜测装备/耐久业务名称，不把尾部清零泛化成所有退出路径的finally。

前批已证明AI通知早于效果接收、接收返回0也可能有写入。本批新增的是更早的应用入口和调度状态边界：现代执行链若需要一个成功结果，必须分别记录入口拒绝、调度写入、候选选择、AI通知及实际效果，不以一个bool或统一回滚覆盖原顺序。

[完整函数来源pin](feature-gaps/missile-apply-entry-20261108/SOURCE_PINS.json) 共3880字节匹配原ELF与完整FDE；原callee语义未全恢复，无GS执行、碰撞运行或构建。本证据已同步技能路线，未变动其实现。

## 第五十五批：五槽身份历史记录接收调用，不等于伤害成功去重

### FG-HITHISTORY-001：只在C8精确为-1时过滤历史身份

完整 [e25d96](feature-gaps/missile-apply-entry-20261108/e25d96.asm) 的e265c6读取+C8，仅等于-1才进入五槽比较。e265e8至e26622按索引0..4，把候选经 [4b9eca](feature-gaps/missile-receiver-history-20261108/4b9eca.asm) 读取的DWORD +8，与飞弹+D0、D4、D8、DC、E0逐个比较。新核实的getter只读+8，不能把它替换成候选pool index或B4。

匹配会在e2662b跳至下一候选路径e26b00，早于e2664c的AI通知及后续receiver；未匹配才继续。C8不等于-1直接跳过这个历史过滤，包括0及其他负数。本批不猜测字段业务名，也不把原始身份数值扩展成现代代次安全引用。

### FG-HITHISTORY-002：接收返回不控制历史写入

四处5b4484调用e267d4、e26882、e269b6、e26a59之后，均没有以callee返回值决定是否进入e26a5e公共尾部。其间个别路径另有E8更新，但不检查接收成功。e26a75重新读取候选+8，按当前有符号E4写入对象+D0+4*E4，再按有符号余数运算更新E4=(E4+1)%5；此段也不要求C8==-1才记历史。

在E4初值为0..4的已知规范域，写槽序列循环覆盖五项。因此它不是终身已命中集合，也不是“扣血成功名单”。若要排除某候选，必须依据当时C8与当前五槽内容，不应从曾经进入receiver推断永久排除；receiver返回0仍可能有副作用的前批证据同样适用。这里不证明任意初始E4都安全，原写入先使用E4、再更新余数，并无入口范围夹紧。

接入顺序应明确保留“已有资格门→条件历史过滤→AI通知→接收调用→历史写入”。原环的初始化、复用与身份生命周期仍需结合对象reset查证；不能用无限HashSet、只记录HP变化或在callee返回0时回滚历史来冒充原行为。NEW安全约束可另记，但本批不改运行代码。

[两函数来源pin](feature-gaps/missile-receiver-history-20261108/SOURCE_PINS.json) 共3897字节匹配原ELF与完整FDE；静态核实五槽规范域的循环为0→1→2→3→4→0。无原GS执行、AI运行或伤害测试，已同步技能路线。

## 第五十六批：候选应用上限的0、负数与正数分支不同

### FG-APPLYBUDGET-001：0跳过遍历，负数不受此计数门限制

完整 [e25d96](feature-gaps/missile-apply-entry-20261108/e25d96.asm) 在e2609d将局部已处理数置0，以对象+28调用 [69ba20](feature-gaps/missile-application-budget-20261108/69ba20.asm)，读取返回记录+58作为本次上限。69ba20使用内部+10查询结果作为索引，在内部+8基址上按0x5C步长取记录；其查询callee仍是独立边界，不能凭这个wrapper为缺失键发明安全默认值。

上限精确等于0时，e260c9直接跳e26b34，连候选遍历都不进入。负数则可以进入遍历，但e26aca跳过计数增加与终止判断。正数才在公共接收尾部完成身份环写入后，把局部已处理数加1，达到上限跳出两层循环。不能套用常见“0代表无限、负数非法”的约定。

这里的计数不是扫描格数，也不是成功扣血人数。前批已验证receiver返回值不控制到达该尾部；在此前资格门、历史重复门被跳过的候选也不走这个增加点。仅说“最多命中N人”会掩盖这两种差别。负数只是不受此计数门限制，仍受区域遍历、对象资格及其他分支约束，不等于无限循环或无条件全图效果。

### FG-APPLYBUDGET-002：结束候选遍历仍不代表统一清零尾部

e26b34先判断对象+F0是否大于0，非正直接退出；仅正数进入条件外部调用链并最终走e26c8f清零。第五十四批描述的清零点因此不是所有“正常完成遍历”的必经点：除了四个入口早退，F0非正同样跳过该写入。这里明确收紧尾部覆盖范围，不改变此前函数字节证据。

未来有限执行链应保留原上限三分支，并将“达到应用调用次数上限”和“实际伤害成功”分开报告。若NEW实现选择限制负数上限或预先验证模板键，需明确是安全域，不声称原版拒绝了这些值。本批仅静态证据，没有替换技能路线的实际数据源或激活运行入口。

[两函数来源pin](feature-gaps/missile-application-budget-20261108/SOURCE_PINS.json) 共3946字节匹配原ELF与完整FDE，无原GS执行或构建，已同步技能路线。

## 第五十七批：AI通知前还有候选属性驱动的技能排除与准入门

### FG-SKILLPOLICY-001：排除先于准入，正键无匹配不能默认通过

新增完整 [cd336a](feature-gaps/skill-candidate-policy-20261108/cd336a.asm)，由 [e25d96](feature-gaps/missile-apply-entry-20261108/e25d96.asm) 在e2656b调用。函数先用传入skill虚槽+10的selector0取得比较值，再读候选+1C0属性0x1E6。该属性为正时，在manager+38经cd9356取得数量、cd937c取得遍历起点；逐项用54afe0返回节点的DWORD +4与技能比较值比较，任何相等立即返回0。

未在这一阶段拒绝，才读取候选属性0x1E7。非正直接返回1；为正时改用manager+8查询。数量非正直接返回0；数量为正则逐项比较，相等返回1，遍历完无匹配返回0。因此两个阶段同时匹配时前者拒绝优先；正的0x1E7键不能按“没读到表就允许”兜底。

这里的排除/准入只是观察到的控制流角色，不为属性赋予免疫、职业或阵营名称。集合查询与迭代callee、实际配置生产仍需进一步恢复；节点+4不能未经证明替换成任意技能标签，未知集合不能伪造为空集合或完整有效配置。

### FG-SKILLPOLICY-002：碰撞候选通过不代表进入AI通知

调用处e26570对返回值xor1并检查低byte，不通过则跳至下一候选路径；通过后仍需69e64c资格门、条件五槽身份历史过滤，才到e2664c的58ba7e。新固定callee的出口值均为0或1，不能把未恢复函数任意非零输出一概归一化套进这个调用点。

因此即使位置/动态占用已生产候选，仍不能直接调用怪物AI或效果接收。有限实现若缺候选属性、manager集合或skill查询，应报告这层缺失；不能以默认true声称已闭合原版碰撞→AI→伤害链。既有NEW临时玩法规则可独立说明，但不替代原门证据。

[两函数来源pin](feature-gaps/skill-candidate-policy-20261108/SOURCE_PINS.json) 共4280字节匹配原ELF与完整FDE。无GS执行、配置臆造、运行代码或冻结入口修改，已共享技能路线。

## 第五十八批：技能目标资格重新解析双方，且关系归一化不是敌我布尔值

### FG-TARGETREL-001：候选存在仍需双方索引与等级门

新增完整 [69e64c](feature-gaps/skill-target-relation-20261108/69e64c.asm)，对应e25d96的e265b4调用。传入的是skill、对象+4C来源索引、对象+38有符号byte扩展后的等级、候选经4d48bc取得的索引。callee重新用4bb42e解析双方，任一为空返回0；等级非正直接拒绝，正等级还需不超过5d71b8(skill+8,1)的查询结果。不能因为外层已拿到候选指针就跳过这次解析，也不能把负的+38无符号化成高等级。

等级通过后读取skill+0x9C+0x160*level的DWORD作为关系允许mask，再以来源和候选索引调用4c8f0a(...,1)。本批不声称5d71b8与其他技能manager最大等级门相同，也不把该内存字段擅自命名成伤害或距离。

### FG-TARGETREL-002：精确值转换与后续分类门必须分开

4c8f0a结果精确等于0x200或0x400时才转换为4，之后AND 0xE203E，再与允许mask相交；交集为0立即拒绝。不能把“包含0x200位”当作同样转换，也不能把任意非零关系视为敌人或有效目标。

相交只是基础门，不是整个函数的最终通过：归一化关系精确为8时还可按允许mask的0x40/0x80/0x100、候选kind及属性0x9B筛选；精确为0x10/0x20走另一组类别查询；0x2000/0x20000/0x40000还可能读取候选+E8并再次查询关系。其他值走默认通过尾部。完整函数字节已保留，但这些类别来源、关联对象及配置生产本批不替它们发明语义或默认值。

这意味着扫描层关系筛选、此处技能目标资格、58ba7e中的精确关系8通知门是不同阶段，不能合并为一个“敌对”判断。后续有限接入需要保持各阶段原参数、重查时序与Unsupported边界；通过此门仍不证明AI已反击或接收已造成伤害。

[两函数来源pin](feature-gaps/skill-target-relation-20261108/SOURCE_PINS.json) 共4855字节匹配原ELF与完整FDE。无原GS执行、运行代码修改或冻结入口调用，已同步技能路线。

## 第五十九批：目标资格等级上限取manager记录+30，不取+2C

### FG-TARGETCAP-001：补齐上一批未展开的等级查询

完整 [5d71b8](feature-gaps/skill-target-cap-source-20261108/5d71b8.asm) 首先调用 [5d7476](feature-gaps/skill-target-cap-source-20261108/5d7476.asm) 将传入skill ID解析为内部索引；索引非正返回-1。正索引在manager+C8指向的记录区以0x4C步长访问：第三参数低byte非零读+30，为零读+2C。不是取两个值的min/max，也不按调用者传入等级夹紧。

上一批69e64c明确以第三参数1调用，因此碰撞目标资格使用+30这一条路径；缺失ID或非正映射产生-1，会使其正等级比较失败。不能用“已加载skill对象”代替manager映射存在，也不能给缺失记录默认20让目标资格通过。

5d7476对manager+108进行查找/终点比较，匹配时取节点+4，否则返回-1。该完整wrapper已保留，但容器helper与内存生命周期仍是独立前提；原wrapper没有本批NEW安全owner的容量校验，不能推断任意正索引可安全访问。

### FG-TARGETCAP-002：可复用同一上限来源，但不要扩大有限701能力

固定基线 [Recovered_Skill701ManagerInputs](../server/GS/NativeSkill701/Recovered_Skill701ManagerInputs.cs) 将MaxLevel记录到+2C、MaxExpandLevel记录到+30，并明确MaxExpand701仅允许701及其已验证映射。其字段区分与本批目标资格读取一致，给后续复用同一真实manager提供依据；这不授权把该有限API改名后声称支持任意技能，也不证明其他技能真实对象或战斗已接入。

第58批保留的“尚不声称与其他manager门相同”现在可以收窄：这里已证明同一5d71b8的非零参数分支、原始记录区与+30读取。具体数据加载有效性、重复ID策略和实际owner仍须沿各实现验证，不能把两份独立快照因字段同名就当成同一权威状态。

[三函数来源pin](feature-gaps/skill-target-cap-source-20261108/SOURCE_PINS.json) 共1240字节匹配原ELF与完整FDE。无原GS执行、任意技能激活或冻结入口修改，已同步技能路线。

## 第六十批：飞弹额外技能对从+70进入接收器，还受独立1..20等级门

### FG-SECONDPAIR-001：发送非零附加参数不保证第二次效果调用

完整 [e25d96](feature-gaps/missile-apply-entry-20261108/e25d96.asm) 的四处5b4484调用按对象+6C与+70分流。无论+6C分支是哪一侧，+70有符号值大于0时，调用点e267d4/e269b6向栈参数写固定0x3B与+70；非正时e26882/e26a59对应两参数均写0。这里0x3B是十进制59，不能因另一个分支使用不同效果系数就改成不同附加ID。

依据SysV调用栈，调用方[rsp+8]/[rsp+10]对应 [5b4484](reverse/gs-ai/phase2/payload/evidence/5b4484.asm) 的[rbp+18]/[rbp+20]。接收器在第一次5b5dfc调用后，分别验证第二ID为1..65535、第二等级为1..20，才在5b53b1再次调用5b5dfc。因此+70=21虽会发送(59,21)，仍被第二等级门跳过，不能夹紧到20再执行，也不能把它解释成两次成功伤害。

### FG-SECONDPAIR-002：两层资格与主效果结果必须分别记录

+70<=0发送(0,0)会在第二ID门停止；1..20只是在已到达该段且其他前置满足时获得第二次调用资格。第一次5b5dfc的返回值未被用作这个分支条件，第二次不依赖“第一次返回成功”，但外层接收器此前的早退仍可能使两者都未发生。

这条固定附加ID路径与主skill selector0及+38等级是不同参数来源，也与上一批manager+30最大扩展等级不是同一门。移植时应保留各自的数据来源和实际门序，不能用一个全局MaxLevel校验替换，或把+70正数直接当已生效附加伤害。额外技能59的内容、5b5dfc后续属性效果及实际HP变化仍需各自证据。

[两函数来源pin](feature-gaps/missile-secondary-pair-20261108/SOURCE_PINS.json) 共8282字节匹配原ELF与完整FDE；边界0、1、20、21仅按上述分支静态核对，不是GS运行测试。已共享技能路线，无运行代码或冻结入口修改。

## 第六十一批：接收参数按候选递增或格偏移计算，不是最终伤害

### FG-RECEIVERSCALAR-001：+6C分支使用不同的状态与参数计算

完整 [e25d96](feature-gaps/missile-apply-entry-20261108/e25d96.asm) 在AI通知后，把对象+E8夹到0..100、+EC负值置0，并把局部步进量夹到0..100。局部量起始来自skill虚槽+18的selector0x45；前段还存在按来源属性0xE5改写它的条件分支，故不能只读配置0x45就声称得到实际参数。

e26705按+6C byte是否非零分流，不是精确等于1。非零路径把当前E8作为5b4484的r9d参数；调用后e26887重新读E8并加局部步进量，写回对象，且不检查receiver返回。写回当时不再夹紧，下一候选到达e26669才重新夹紧。因此该字段临时大于100不等于原实现违反本调用参数范围，也不能在每次写入时擅自改成饱和相加。

+6C为0路径则以两个遍历格偏移的绝对值之和乘局部步进量，加E8，再夹到0..100，作为同一个r9d参数；不经过e26887的递增写回。这里是格偏移的曼哈顿式组合，不是目标到飞弹的浮点欧氏距离。原算术为32位，本批不把极端溢出输入当无限精度计算。

### FG-RECEIVERSCALAR-002：顺序影响后续候选，但不证明HP变化

[5b4484](reverse/gs-ai/phase2/payload/evidence/5b4484.asm) 将r9d保存为局部值，在主/附加5b5dfc调用时都传下去。因此这个候选级参数与第60批的额外技能ID/等级是不同维度，不能把它当第二等级或直接当扣血量。

一个仅用于检查分支算术的有界例子：E8=90、步进20，+6C非零时本次传90，调用后写110，下一候选才夹回100；+6C为0且格偏移(1,-1)时局部计算130后传100，不执行递增尾。该例不表示实际数据必然产生这些状态，也不是GS运行结果。

未来效果接入需要保持实际候选顺序及对象共享E8，不能把每个候选改成读取相同初始快照的并行计算；也不能因接收返回0就回滚递增。最终效果公式仍在接收callee中，本批只闭合参数生产与传递边界。

[两函数来源pin](feature-gaps/missile-receiver-scalar-20261108/SOURCE_PINS.json) 共8282字节匹配原ELF与完整FDE；文档链接和上述有界算术核验通过，无原GS或战斗运行，已同步技能路线。

## 第六十二批：效果尾部按顺序检查接收者与来源，不是首次死亡检测

### FG-POSTPAIR-001：两个属性2检查不是互斥分支

完整 [5b5dfc](reverse/gs-ai/phase2/payload/evidence/5b5dfc.asm) 在效果通道处理后，于5b61a2调用6c2ae6(manager,接收者,来源,skill ID,level)，其返回不作为尾部检查的资格门。随后先查询接收者属性2，非正才在来源+C30调用b17e64，参数为事件4或5、接收者指针、0、0；然后无论前一条件是否触发，再重新查询来源属性2，非正则对接收者+C30调用同一函数，携带来源指针。

因此这不是“只处理一方”的if/else，也不是先拍下双方属性再统一派发。第一个外部调用可能影响后续状态，移植时不得未经证据把两个查询并行或缓存成同一快照。b17e64的具体消费者与最终行为仍未在本批恢复，不能把调用点直接宣布为奖励、掉落或死亡已完成。

### FG-POSTPAIR-002：事件4/5来自被检查对象的原始flag

新保留 [4b9eee](feature-gaps/effect-post-pair-check-20261108/4b9eee.asm) 只返回对象+138与0x200的按位AND。接收者属性非正时读接收者该flag，来源属性非正时读来源该flag；非零选5，零选4。它不检查kind，也不是把任何非零flags当成5。

本尾部没有读取“调用效果前的属性2”，也没有比较正数到非正的跃迁，所以不能凭此认定它只通知一次新发生的死亡。若NEW实现加入一次性生命期事件去重，应另有明确状态与差异说明，不能把重复调用或已有非正状态当作原分支必然拒绝。

末尾5b6267返回1，不取两个b17e64结果，也不证明任何通道真的改变HP。实际伤害、属性2意义及事件生命周期应继续分别核实；本批闭合的是后置读取、指针方向与事件选择顺序。

[两函数来源pin](feature-gaps/effect-post-pair-check-20261108/SOURCE_PINS.json) 共1171字节匹配原ELF与完整FDE，无原GS或事件执行。已同步技能路线，未修改运行入口。

## 第六十三批：效果后事件进入持有监听项，不是直接调用通用死亡处理器

### FG-EVENTLISTENER-001：事件4/5仍受owner与监听列表资格限制

沿上批调用补齐完整 [b17e64](feature-gaps/effect-event-listener-20261108/b17e64.asm)。入口要求自身+10指针非空、事件整数在0..6内，并且 [b1ead6](feature-gaps/effect-event-listener-20261108/b1ead6.asm) 返回0。该叶子精确比较自身第一个QWORD是否等于自身地址，返回相等布尔值；没有事件监听时的环形哨兵结构不能替换成任意null/数组长度猜测。

通过后遍历条目，空对象或条目WORD +22与事件号不符均跳过。因此5b5dfc向来源/接收者+C30发送4/5，并不保证有对应消费者，更不等同已执行怪物AI、掉落或任务奖励。实际监听对象的构造、注册与生命周期仍需接线证据。

### FG-EVENTLISTENER-002：每个匹配条目最多三个槽，返回位控制后续动作

匹配条目在b17f92开始按槽0..2顺序读取+8/+10/+18指针；槽空或槽对象WORD +8为0则跳过。合格槽调用b17630，传入当前owner、对端对象以及事件参数。这里不是直接按事件号选一个全局函数，也不是无条件广播给三槽。

b17630结果含bit4时，调用该槽对象虚槽+18并递减条目WORD +20；只有bit4未设置时才检查bit8并记局部标志。因此两位同时置位时bit4路径优先。虚调用与b17630业务含义未在本批恢复，不把虚槽+18武断命名为析构或技能施放，也不把bit8解释为成功伤害。随后还有条目及汇总处理，完整函数已保留，不能到三槽循环结束就宣称完整事件执行完成。

这补足了“后置属性检查→事件入口→持有监听项→条件槽回调”的原始层次；下一实际接入应证明监听项来源、owner身份与回调契约，而不是在有限飞弹owner上伪造死亡通知闭环。本批没有执行原事件或修改冻结链。

[三函数来源pin](feature-gaps/effect-event-listener-20261108/SOURCE_PINS.json) 共2452字节匹配原ELF与完整FDE，已同步技能路线。

## 第六十四批：监听槽执行结果是位掩码，次数与frame只在0x1位下更新

### FG-EVENTRESULT-001：虚门拒绝返回2，不是成功布尔值

完整 [b17630](feature-gaps/effect-event-result-20261108/b17630.asm) 是上批三槽调用的实际包装层。owner参数为空返回0；否则先调用槽对象虚槽+20，返回0时包装层直接返回2，不调用虚槽+28。虚门通过才调用虚槽+28，保存其原始结果；具体vtable绑定和子类行为仍未证明，不能按附近符号名认定某个实现。

后置状态处理只在该结果包含mask0x1时执行。不能把任意非零结果都解释为成功：2是明确的虚门拒绝返回，0x4/0x8也有自己的外层动作。上批文中bit4/bit8指的是mask0x4/0x8，不是位序号4/8。

### FG-EVENTRESULT-002：初始零次数不直接触发回收标记

在mask0x1路径中，槽byte +0E非零才减1，且只有这次减后为0才OR mask0x4。初始+0E=0跳过减法及这一自动置位，不会下溢到255；也不能把初始0直接解释为已耗尽并回收。随后+0F byte非零会OR mask0x8。

同一后置路径还读取+10有符号WORD，只有正数才把+18 DWORD更新为global frame加该值；非正不清零旧+18。它不是系统毫秒时间，也不是任何事件调用都会刷新。原结果其他位保持，外层b17e64仍先处理0x4，未设置时才处理0x8，因此包装层同时补两位并不意味着两种外层动作都会执行。

有限例子：原结果1、+0E=1、+0F非零会得到13；原结果1、+0E=0、+0F非零会得到9。它们只说明包装层位运算，不证明虚实现造成伤害、技能释放或怪物反应。移植需保留原返回位、状态更新条件与实际时钟来源；不能改成bool再丢失外层所需信息。

[两函数来源pin](feature-gaps/effect-event-result-20261108/SOURCE_PINS.json) 共1559字节匹配原ELF与完整FDE；上述有限位运算已核验，无原GS或回调执行，已同步技能路线。

## 第六十五批：效果后的manager规则处理有独立数据资格

### FG-MANAGERHOOK-001：补齐6c2ae6，不能当作可省略空通知

完整 [6c2ae6](feature-gaps/effect-manager-hook-20261108/6c2ae6.asm) 由5b5dfc在三类效果通道之后、双方属性2检查之前调用。它要求接收者与来源指针均非空，接收者+B84非零，否则直接退出。skill ID与level同时为0是单独模式：还要求来源+B84非零，选择局部模式0；其他参数组合则进入技能验证分支，不能把单个0也视为同一特殊模式。

非零对分支调用 [5d740e](feature-gaps/effect-manager-hook-20261108/5d740e.asm) 检查manager+108中ID存在，要求level>0且不超过5d71b8(...,1)，再以32位(skill ID<<16)+level构造键查询manager+2E8。匹配后选择局部模式1，否则退出。这个键来自原算术，不是字符串拼接或有两个独立字段的现代tuple；本批不把它扩展为无限范围无碰撞编码。

### FG-MANAGERHOOK-002：规则存储与属性处理是新的接入前提

通过入口后，函数从manager+330按0x78步长遍历记录，先比较记录首DWORD与局部模式；还读取manager+320和接收者+B88起的byte数据。后半段含710f22、70f3a4以及对双方属性对象调用60b5cc等分支。完整体证明它不是单纯计数或空回调，但这些记录的加载、字段业务含义与callee副作用尚未全部恢复，本批不据此宣布伤害连锁或状态清除已实现。

因此保留5b5dfc效果通道却跳过此manager调用，并不能自称完成原接收流程；反过来没有+B84/B88及规则存储证据时也不能填造记录让它执行。后续应优先查manager+320/+330与+2E8的真实生产者，再决定有限模式，而不是只接一个事件通知替代该函数。

[三函数来源pin](feature-gaps/effect-manager-hook-20261108/SOURCE_PINS.json) 共3108字节匹配原ELF与完整FDE。无原GS执行、规则数据写入或运行链改动，已同步技能路线。

## 第六十六批：后置规则真实来源是skill_activation表加载器

### FG-RULELOADER-001：定位生产者与原始文件路径

新增完整 [6c1886](feature-gaps/effect-rule-loader-20261108/6c1886.asm)，FDE为[6c1886,6c2789)。它在6c18ba引用ELF地址13c20e0的原始字符串“\settings\skill\skill_activation.txt”并调用文件打开；打开失败走日志与返回0，不是空规则加载成功。路径与以下列名已按ELF段映射逐字节保留在 [字符串pin](feature-gaps/effect-rule-loader-20261108/STRING_PINS.json)，未依赖反汇编附近符号猜测。

成功读取后，表行数减1写入manager+318；+320与+328各分配行数*4字节，+330保存经构造的0x78步长记录区。这与6c2ae6消费的+320/+330字段对应，填补上一批只知道消费者却不知道来源的缺口。行循环从物理行2开始，记录索引为行号减2，不能把标题行作为规则0。

### FG-RULELOADER-002：条件/触发键与记录列不能凭临时玩法补造

函数引用ConditionSkillID_%d、ConditionSkillLevel_%d、ConditionRemove_%d，以及TriggerSkillID_%d、TriggerSkillLevel_%d、TriggerRemove_%d；条件及触发处理中都以32位(ID<<16)+level构造+2E8映射键。6c1e88的新键路径分配局部递增编号，已有键复用编号，不能将这个编号当技能ID直接写进候选字段。

它还读取Initiative、MagicTarget、MagicAttrib_%d、MagicValue_%d、MagicTime_%d等原始列名。列名存在不证明每列的完整业务解释或所有默认值已经恢复；本批只固定来源、分配与可确认的键生产，不把列名翻译成无证据的战斗规则。

本工作树按文件名查找未找到skill_activation表，不能据此断言原仓库或PAK内也不存在。下一步需要从已授权原版来源找到表本体，核对编码、行/列和loader实际接受范围，再接同一manager owner；缺表时不要制造全零记录或声明已闭合效果后规则链。

[两函数来源pin](feature-gaps/effect-rule-loader-20261108/SOURCE_PINS.json) 共5701字节匹配原ELF与完整FDE，12处字符串逐字节固定。无原GS执行、外部文件下载或运行数据修改，已同步技能路线。

## 第六十七批：找回原始skill_activation表，原始键数不等于有效键数

### FG-ACTIVATIONRESOURCE-001：原资源已定位并保留原字节

通过已授权GitHub读取gs固定提交5988037fa7f800370581c30c23d3b12a37655a9c的完整非截断tree，找到settings/skill/skill_activation.txt，blob为f12f10afa9a4b7ce33ade93136216b41dd969422。下载后验证Git blob身份与9496字节长度，保留 [原表](feature-gaps/skill-activation-resource-20261108/skill_activation.original.txt) 和 [来源pin](feature-gaps/skill-activation-resource-20261108/SOURCE_PINS.json)。本次查找解除上批本地缺文件限制，没有运行原GS。

以GB18030解码仅作表格检查，原字节未改。表有23列、113个数据行，无全空数据行；Initiative分布为1共65行、0共48行，MagicTarget分布为0共65行、1共48行。原始条件三槽与触发两槽合计415个非空ID/等级对、42个不同对、12个不同ID；这些是文本统计，不是原loader接受结果。

### FG-ACTIVATIONRESOURCE-002：内部编号进入位图，必须先核实接受条件

6c1886在ConditionSkillID读取失败时结束该槽序列；读取成功但manager无ID或等级不合法时跳过该槽继续后续槽。有效ID/level对才分配或复用+2E8内部编号。随后6c1efa起按编号除8定位byte、余8置位，写入+320的当前行四字节区域；触发侧对应+328。消费者6c2ae6对接收者+B88的四个byte逐个与条件mask相交，并要求各byte包含全部所需位，而不是“任意一个技能匹配就通过”。

原表42个不同文本对不能直接宣称映射产生42个有效编号，更不能据此宣布原版越界：仍需与同提交skill manager数据的ID接受及MaxExpandLevel逐项核对。另一方面，也不能未经验证把全部原始对直接塞进一个32位mask，或用取模32掩盖超域。现代有限owner应先证明有效编号域和来源一致，不将原表存在等同规则已经加载、执行或造成伤害。

本批仅恢复配置资源和明确位图接入要求，未修改任何运行数据加载入口。原表内容、来源与边界已共享技能路线；此前5701字节loader/consumer证据保持不变。

## 第六十八批：规则按表顺序首个匹配，触发模式不能混用

### FG-RULECONSUMPTION-001：Initiative与两种触发条件的真实映射

[加载器6c1886](feature-gaps/effect-rule-loader-20261108/6c1886.asm) 的6c23ba将Initiative读入记录+00，6c2414..6c241c将任意非零规范化为1。MagicTarget在6c2486直接读入+04，不做同样布尔规范化。字段名不能代替这两个不同的处理规则。

[消费者6c2ae6](feature-gaps/effect-manager-hook-20261108/6c2ae6.asm) 先要求记录+00等于入口模式，再要求接收者+B88包含全部条件mask。模式1在6c2cc4..6c2d4e查当前(ID,level)的内部编号，只检查+328触发mask的对应一位；不是要求接收者或来源持有全部触发技能。模式0在6c2d53..6c2dcf逐byte检查来源+B88包含全部触发mask。两种模式都不能简化成“任一条件技能存在”。有效内部编号与同版本manager接受范围仍待核实，沿用第六十七批的42个原始对不等于有效编号结论。

### FG-RULECONSUMPTION-002：首匹配消费，不是匹配列表全部执行

扫描从记录0开始。不匹配经6c2dd4递增；模式1命中直接跳6c2df3，模式0命中经6c2df2到同一后处理。后处理结束在6c3209退出，没有回到行扫描。因此物理表顺序是行为的一部分，只处理首个匹配行；不能排序、并行执行所有匹配项或在效果未产生时自动尝试下一行。

选中记录后，+04恰为0才选择接收者，恰为1才选择来源；其他值保留初始null。原始表只有0/1不代表函数对任意非零都选择来源，也不证明非法配置下null调用安全。现代有限实现应明确拒绝不支持目标值，不虚构原版回退目标。

### FG-RULECONSUMPTION-003：五个效果槽的字段与失败边界

加载器最多扫描MagicAttrib_1..5；名称与ELF内64字节步长名称表比较，匹配索引写record+08+4*i。MagicValue写+1C+4*i，MagicTime写+30+4*i，其中i从0起。消费者6c2e8b..6c305e按0..4顺序读取，属性索引为0跳过当前槽。非零索引把Value/Time复制到两个局部变量，传地址给710f22；只有返回非零才继续调用70f3a4，使用的是调用后的局部值，不能假定配置值始终不变。

710f22返回0仅跳到下一槽，不重新选择规则；五槽结束仍进入记录后面的关联处理。这里不把710f22命名为已验证的伤害计算、不把70f3a4当作已完成伤害落地，也不把MagicTime的单位猜成毫秒。后续移植必须补callee、有效键域与+B88生产者，而非仅导入表格后宣称完整效果链运行。

[本批来源核验](feature-gaps/activation-rule-consumption-20261108/SOURCE_PINS.json) 重新确认两个完整FDE、5701字节与固定原ELF一致；没有运行原GS或修改运行组件。重要分支已共享技能路线。

## 第六十九批：原规则效果名称可精确映射到ELF属性索引

### FG-EFFECTNAMEMAP-001：20个名称全部有唯一原始索引

上一批确认加载器按名称查询属性表。本批直接读取固定原ELF地址13c4040开始、步长64字节的578项表，严格对应6c2544..6c25c9扫描索引0..0x241。对原skill_activation.txt逐个非空MagicAttrib槽做精确名称比较，20个不同名称、153个槽全部得到唯一非零索引，没有用近似名称、现代枚举顺序或翻译结果替代。

[名称映射与原始槽字节](feature-gaps/activation-effect-name-map-20261108/NAME_MAP.json) 包含每个名称的索引、出现次数、ELF地址、文件偏移及完整64字节。例：state_sleep=100、state_confusion=102、state_fetter=103、state_lock=126；state_add_damage_num=81、state_add_damage_percent=82；state_physical_damage_absorb=370、state_magic_damage_absorb=371。这些只是原名称到数值的映射，不表示任一数值对应的效果处理已恢复。

### FG-EFFECTNAMEMAP-002：资源列数与执行能力必须分开

原表113行的第一效果槽均非空，40行还有第二效果槽，合计153；表只提供MagicAttrib/Value/Time的1、2两套列，而原加载器上限是5槽。不能凭代码上限为原表补造第三到第五效果。原表的空Value/Time字段仍应由原表读取器的默认值和返回状态解释，不能以文本空白直接宣称效果数值或持续时间为零。

这项对照解除“效果名是否在同版ELF属性表存在”的限制，但不解除42个原始技能等级对的manager接受条件、位图编号域、接收者+B88生产者及710f22/70f3a4实际执行等限制。它可供后续有限配置加载使用，不可据此宣布伤害、控制或吸收状态已经在游戏中生效。

本批重新核对原资源Git blob身份、固定ELF身份和两完整FDE共5701字节；仅静态取证，无原GS运行、玩法组件改动或额外运行资源占用，映射已同步技能路线。

## 第七十批：规则效果提交按时间和标志分流，不是直接伤害写入

### FG-EFFECTROUTING-001：固定70f3a4完整体与规则调用参数

新增完整 [70f3a4](feature-gaps/effect-application-routing-20261108/70f3a4.asm)，FDE为[70f3a4,70f79f)。入口先用目标索引经4bb42e重新查对象，空则退出。随后有6166da返回0x52、首个效果WORD为0x67、参数ecx有符号<=4三条件同时成立的提前退出；这里只保留精确门，不猜它代表免疫或职业限制。

从6c2ae6的6c2ff2..6c3049核对SysV参数：rsi为选中对象4d48bc返回值，edx=0x10000、ecx=1、r8指向单个效果记录、r9d=1。第7参数为710f22处理后的Time；第8参数为1，第9至13参数为0。不能把这个调用的固定参数套到70f3a4的所有其他调用者。

### FG-EFFECTROUTING-002：临时记录与三个不同后续入口

70f3a4申请0xE0字节并调用7359c0构造；效果数量以无符号比较限制到20，复制每项8字节到新对象+3C，数量写byte+34。一般调用者的负数量会在该无符号门变成20，不能解释成“负数自动归零”；本规则调用明确数量1。

规则调用的第10参数为0，故不会走70f662的另一标志分支。该零标志域按第7参数有符号值分三路：恰为-1在70f6d4调用目标+1C0的60b75c；正数先把原值加4d4a8a返回值并写对象+2C，再在70f71f调用60b4ae；零或其余负数在70f76f调用70f8ae，之后调用临时对象虚槽+8。前两条路径在本函数内没有这段虚调用，不能提前统一释放对象或把三路当成同一瞬时效果。

+2C保存的加和是32位运算，函数没有显式饱和夹紧；本批不推断4d4a8a的时间单位，也不将60b75c命名为永久buff、60b4ae命名为完整定时效果。对象构造、两种登记callee、70f8ae和虚槽绑定尚需进一步恢复。仅发现参数Time=-1分流不等于已经证明永久生命周期。

### FG-EFFECTROUTING-003：迁移应保留分流与所有权边界

上游710f22返回非零只是允许进入该提交函数，不证明目标仍存在、效果一定注册或实际造成伤害。规则首匹配仍不会因这里提前退出而改选下一行。后续应先恢复实际callee与对象归属，再接持有者和时钟，不能把配置行直接转成一次HP扣减，也不能把所有非正Time当作同义值。

[本批来源核验](feature-gaps/effect-application-routing-20261108/SOURCE_PINS.json) 重新确认调用者与新函数两个完整FDE、2877字节匹配固定原ELF。仅静态取证，无原GS执行、运行组件修改或额外编译，重要分流已共享技能路线。

## 第七十一批：三种效果登记使用不同持有容器，正时间仍可能提前丢弃

### FG-EFFECTOWNERS-001：相同登记入口不等于相同容器

补齐 [60b75c](feature-gaps/effect-registration-owners-20261108/60b75c.asm)、[60b6e8](feature-gaps/effect-registration-owners-20261108/60b6e8.asm) 与 [60b4ae](feature-gaps/effect-registration-owners-20261108/60b4ae.asm) 完整FDE。上批70f3a4传入的self是目标对象+1C0，而不是目标对象本身。

60b75c选择self+B58作为第二参数调用60b7d0；60b6e8选择self+AC8；60b4ae通过自身前置处理后选择self+A98。三者都把原效果对象作为第三参数，并转交原两个整数参数。故相对完整目标对象的地址分别为+D18、+C88、+C58，不能把这些相对属性对象偏移误写到NPC根对象，也不能因共享60b7d0就混成一个列表。这里不推断容器具体类型、排序方式或60b7d0是否无条件接受。

### FG-EFFECTOWNERS-002：正时间分支存在登记前虚调用与退出

60b4ae先读取效果对象+18，经6166da获得值；非零取该值、零则回退+18原值形成查询键，对global manager+98经616ef2/616eb2/616f0c操作。若616f0c返回非零且60b252返回非零，函数在60b576调用效果对象虚槽+8并退出，不到达60b7d0。前一条件不满足，或60b252返回零，才继续后续路径。容器辅助函数和60b252尚未固定，本批不把该分支命名为“重复buff覆盖”或免疫判定。

继续路径还检查效果对象byte+DC，非零时先以6166da原返回值调用60b3c6，再走self+A98的60b7d0。注意此处使用的是原返回值，可能为0，不是查询时回退后的键；移植时不能因变量含义看似相近而合并。

因此正时间进入70f3a4不保证对象最终加入持有容器；对象可能在登记前走虚槽+8。上批所述“前两路没有70f3a4内部统一释放段”不表示callee没有释放相关动作。完整所有权闭环仍需虚槽绑定、60b252/60b3c6及60b7d0实际修改和返回语义，不能先接托管容器再假设这些门永远通过。

[本批来源核验](feature-gaps/effect-registration-owners-20261108/SOURCE_PINS.json) 三个完整FDE共423字节与固定原ELF匹配。无原GS执行或运行组件改动，偏移与提前退出边界已共享技能路线。

## 第七十二批：真实效果登记先挂链，再按持有者状态决定是否执行

### FG-REGDISPATCH-001：完整60b7d0与规则调用的有限参数域

新增完整 [60b7d0](feature-gaps/effect-registration-dispatch-20261108/60b7d0.asm)，FDE为[60b7d0,60c60b)，3643字节。前两参数是属性owner及上批选出的容器，第三参数为效果对象。规则路径从6c2ae6经70f3a4转交到登记包装器后，第四参数为1、第五参数为0；本批仅分析这个第五参数为0的主分支，不把其他参数域的更新/比较分支当成已经恢复。

函数入口若效果+28索引为正，查4bb42e得到来源，再把4b9eca返回身份与效果+24比较，不同就只将局部来源指针置空，继续流程，并非立即拒绝整个效果。随后以效果+18与递增序号调用6c3d30，返回正值时按5d7250结果是否恰为0x19选owner+B58或+A98，调用60c60c；直到6c3d30返回非正才结束循环。其具体清理含义及终止依赖尚未恢复，不能在有限实现中默默省略，也不能假定它永远无返回项。

### FG-REGDISPATCH-002：append早于效果执行，持有状态不等于已执行

在60b91e第五参数为0时直接跳60c3e9。60c3fd调用4d4810，将效果对象挂到传入容器；然后才检查属性owner byte+CD4与第四参数。只有两者均非零，才把效果byte+36写1，并在60c4b3调用70f8ae。规则路径第四参数固定1，但+CD4来自真实owner，不能自行补成true。

该分支顺序意味着真实持有容器可以已有该效果，而本次没有执行70f8ae；反之需要执行时也已经先挂链。它不是先执行成功再登记，不能把链表存在直接当作伤害已落地或效果状态已应用。4d4810使用的是原侵入链表入口，不能把新增托管影子列表冒充这一持有者。

随后60c4b8..60c4e2以效果+18为键，经owner+BB8的4f3770取得项并写1，不依赖前面是否调用70f8ae。该键字段不是MagicAttrib索引：规则调用在70f3a4把edx=0x10000写到效果+18。不能误把这个登记标记解释为按每个属性索引存储的已造成伤害记录。

### FG-REGDISPATCH-003：当前仍不可安全拼装完整效果owner

本批固定了原始挂链和条件执行的先后，但未恢复+CD4生产者、效果+36后续撤销、+BB8完整生命周期以及70f8ae真实属性修改。前置6c3d30/60c60c还可能影响已有持有内容。后续应优先补这些所有权与执行依赖，不能只抽append和伤害调用就声明完整登记成立。

[来源核验](feature-gaps/effect-registration-dispatch-20261108/SOURCE_PINS.json) 证明完整3643字节与固定原ELF及FDE一致；未执行原GS，也未修改冻结的NPC/追击/技能入口。实用执行顺序已同步技能路线。

## 第七十三批：技能三通道记录的非零填充生产者已经定位

### FG-RECORDPRODUCER-001：6a7396不是构造清零，而是实际解析写入

与技能路线协同定位现有完整 [6a7396](reverse/gs-ai/phase2/payload/evidence/6a7396.asm)，本批重新核实FDE[6a7396,6a7765)与975字节原ELF。参数为技能对象、类别、可变文本、level；类别3/4/5分别选择三个通道，其他类别退出。三通道count偏移为1D84、93F8、10A6C，各加4*level；记录首地址为1DD8、944C、10AC0，各加5A0*level+48*count。

各通道只检查有符号count>19则退出，本函数没有level范围检查、count负值检查或文本首token的null检查。21层物理布局不等于调用者可随意传level。现代有限实现如要求level 0..20、count 0..19及有效文本，应明确为新增安全前置，而不是声称这些门存在原函数中。

### FG-RECORDPRODUCER-002：名称失败也占一个记录，不能改成原子成功解析

类别3扫描13B5C60的38项32字节名称，类别4扫描13B6120的578项64字节名称，类别5扫描13BF1A0的64项64字节名称。匹配时写record+3C：前两类直接写索引，第三类写0x242+索引。

但三条名称扫描在穷尽未匹配时同样继续count++，不写+3C；随后仍解析数值。也就是说未知名称保留该槽已有+3C，不能把它自动清零、报错回滚，或只在名称命中时递增count。清零构造的新对象可能原值为0，但函数本身没有再次清零，复用记录时必须尊重实际前态。

### FG-RECORDPRODUCER-003：逗号token顺序先写尾部十项，再写开头五项

[导入与分隔串pin](feature-gaps/skill-effect-record-producer-20261108/IMPORT_PINS.json) 由PLT跳转字节及JUMP_SLOT重定位确认44b208为strtok、44b298为atoi、44bc18为strcmp；13B43CC原字节为2C00，即逗号加NUL。不能用保留空字段的split替代strtok，连续逗号会被跳过，也不能把输入当不可变字符串或线程独立token状态。

首token用于名称。count递增后，先取10个后续token经atoi写record+14..38，再取5个写+00..10。token不存在或首字节为零时不写对应位置，保持原值；函数没有先清空整个记录或检查所有15项齐备。这里固定写入顺序和原导入，不替atoi虚构溢出校验规则。

该生产者可支持后续真实记录owner，但尚未证明技能695的实际文本来自何处、上游如何选择类别与level，以及解析结果如何进入真实receiver。因此不能用合成文本测试冒充695伤害接入。[来源核验](feature-gaps/skill-effect-record-producer-20261108/SOURCE_PINS.json) 已共享技能路线，未执行原GS或触及冻结入口。

## 第七十四批：695真实三组效果输入来自原Lua与公共生成函数

### FG-SKILL695INPUT-001：资源链已固定，不再只有合成字符串

本地原skills.txt通过Git blob 965d2b04a914b5aa486dfa7ddb920beb4487b56d复核，ID695行的LvlSetScript指向script/skill/npc技能/万剑归宗.lua。按同一gs提交读取该文件及其Include的script/skill/skillfunctions.lua，分别确认原blob f2a664cae9eed1a7b076724635b706583edb6b9c（1033字节）与2df0ce373692db6a3e2b807351070e50c304bce7（7016字节）。保留 [695原脚本](feature-gaps/skill695-effect-inputs-20261108/skill695.original.lua)、[公共原脚本](feature-gaps/skill695-effect-inputs-20261108/skillfunctions.original.lua) 及 [资源来源](feature-gaps/skill695-effect-inputs-20261108/RESOURCE_PINS.json)，没有改编码或换行。

695的SKILL_MAGIC_DAMAGE_ATTRIB只有一项magic="damage_life"，仅damage_factor_z定义曲线{{1,2000},{20,40000}}；STATE与IMME两组为空。它另有两项飞弹属性：missle_vanish_after_collide常数1、missle_damage_interval常数-1。不能把这些飞弹属性误放进三组伤害记录。

### FG-SKILL695INPUT-002：实际公共函数的默认值与顺序比注释更精确

GetSkillLevelData按类别和从1开始的序号查询；该项不存在时返回数值-1。魔法项实际输出顺序为damage_factor A/B/C/D/E/F/M/X/Y/Z十项，然后probability_factor A/B/C/D/X五项。伤害因子默认均0，概率A/B/C默认0，但D和X默认100；旧注释未完整列出M，不能按注释少生成一项或把所有默认值设0。

定义曲线的项走floor(Link(level,points))，Link默认Line；由这两个实际端点，695在整数level 1..20的Z为2000*level，其他伤害因子0、概率末两项100。这是输入因子的算术结论，不是实际扣除HP，也未证明原引擎已执行该脚本。此处不外推level准入或宣称level0/21可被实际manager接受。

### FG-SKILL695INPUT-003：上游调用固定六类别与字符串生产者

重新核验完整 [6a6200](reverse/gs-ai/phase2/payload/evidence/6a6200.asm)：6a6c61读取LvlSetScript，空字符串直接退出后续脚本段；6a6c8e经6f648c获取对象，空则退出。成功后按类别0..5、序号从1开始调用虚槽+38，传入GetSkillLevelData、格式串sdd、类别名、序号及level。类别名原ELF字节固定于 [字符串pin](feature-gaps/skill695-effect-inputs-20261108/STRING_PINS.json)：3/4/5分别是SKILL_MAGIC_DAMAGE_ATTRIB、SKILL_MAGIC_STATE_ATTRIB、SKILL_MAGIC_IMME_ATTRIB。

字符串分支把返回内容复制到本地缓冲并恢复调用状态；类别<=2交6a7146，类别>2才于6a6f5d调用6a7396，然后递增序号。数值-1结束该类别，不应将其转换为字符串再作为效果解析。虚对象和完整脚本运行环境仍需单独接入核验，不能因为找回Lua就视为原receiver已调用。

[源码pin](feature-gaps/skill695-effect-inputs-20261108/SOURCE_PINS.json) 覆盖6a6200与6a7396共4884字节完整FDE；原资源及关键默认值已立即共享技能路线。未运行原GS、未修改冻结入口；后续可用真实Lua输出验证已有记录owner，再推进实际效果消费。

## 第七十五批：真实伤害通道先原地计算记录，Lua因子不是最终伤害

### FG-DAMAGEENTRY-001：固定首通道5c5d52完整体

新增完整 [5c5d52](feature-gaps/damage-channel-entry-20261108/5c5d52.asm)，FDE为[5c5d52,5cdbf8)。5b5dfc在5b6083将第一组记录count传给它，随后才分别调用第二组5c4904、第三组5c4008。不能因已有5c4008证据而把它当作695的damage_life首通道实现。

在5c5f3f，函数以channel=0、传入level、index=0调用5d6fac获得记录首指针，随后5c5fd4把来源对象、该指针、count及其他参数传给5b5670。它还读取目标对象+D6的有符号WORD，并按目标kind恰为5选择参数20，否则5。进入这里之前已有真实对象属性和虚调用，因此不能仅靠Lua生成字符串替代整个入口。

### FG-DAMAGEENTRY-002：5b5670会写回同一记录的派生字段

重新核验完整 [5b5670](reverse/gs-ai/phase2/payload/evidence/5b5670.asm)。它按0x48步长遍历传入count，读取来源属性及记录因子，在5b5a45写record+44，随后5b5ac5调用cc214e并在5b5aca再写+44；另有条件分支通过5d816b结果再次覆盖该字段。首个算术结果不是无条件最终值。

概率相关因子路径在5b5cc1写record+40，特定kind路径还可能加修正；最后5b5dba检查有符号+40，负数在5b5dd9清零。这里只确认写入位置、调用顺序与末尾下界，不把+40命名为已证明百分比上限，也不假设+44等于实际HP变化。

这些写入作用于5d6fac返回的原记录地址，不是独立临时副本。前面6a7396仅写因子与+3C，而执行阶段补写+40/+44，不能把整个记录owner永久标为不可变、缓存一次结果供所有目标复用，或将2000*level的Z直接当实际伤害。是否需要快照、同步与重新计算必须从真实owner及调用顺序设计，不得悄悄改变原状态语义。

### FG-DAMAGEENTRY-003：完整函数已留存，未把大段未知分支当作完成

本批为后续移植保留完整首通道体，但只明确上述入口及派生字段生产边界，没有声称恢复其中所有抗性、命中、HP修改、通知或怪物反应。下一步需追cc214e等实际计算callee及5c5d52对+3C/+40/+44的分派消费，不能用新包装器替代这些执行段。

[来源核验](feature-gaps/damage-channel-entry-20261108/SOURCE_PINS.json) 两完整FDE共34354字节与固定原ELF逐字节一致；未运行原GS或占用编译窗口。记录可变性和真实首通道位置已同步技能路线。

## 第七十六批：cc214e使用真实两级修正表及32位有符号运算

### FG-FACTORADJUST-001：缺修正项才是原值返回，不能默认全部空

重新核实完整 [cc214e](reverse/gs-ai/phase2/payload/evidence/cc214e.asm) 与 [cc2040](reverse/gs-ai/phase2/payload/evidence/cc2040.asm)。5b5670传入来源对象+1928、skill ID、修正类型、record+3C及先前record+44。其类型选择为第10参数等于0时用2，否则用0；5c5d52此前固定传0，因此这条首通道使用类型2，而不是常见另一调用的类型1。

cc2040首先拒绝不在0..2的有符号类型；有效类型选择self+10+30*type的容器，以skill ID查第一层，再以record+3C查第二层，任一缺失返回null。命中返回第二层值相关地址加4。cc214e只有收到null才直接返回原值。有限owner可以为已经证明空的修正集合实现恒等路径，但不可把尚未读取的真实source+1928当空集合，或借类型1已有实现声称类型2自动可用。

### FG-FACTORADJUST-002：先32位乘法截断，再向零除100，最后相加

若cc2040返回修正指针P，cc214e读取P+4的加数与P+8的比例字段。精确计算为：先按32位加法求100+比例，再按低32位乘法乘原值，将这个结果解释为有符号整数并向零除100，最后按32位加法加P+4。原函数不做饱和夹紧，也不先转换为宽整数乘法。

cc21a7..cc21ba使用0x51EB851F乘高位、算术右移及符号校正实现有符号除100；负数向零截断，不是floor。例：原值-101、比例0、加数0得到-101；原值1、比例-101、加数0得到0；原值2147483647、比例100、加数0因32位乘法截断得到-2，不能用无限精度算出4294967294再夹紧。

[独立算术核验](feature-gaps/damage-factor-adjustment-20261108/ARITHMETIC_CHECKS.json) 比较指令式计算和明确的有符号除法，覆盖15个除法边界与1125个修正组合。它不执行原GS，也不证明真实owner修正项来源或最终HP变化。

### FG-FACTORADJUST-003：修正值仍只是首通道中间结果

5b5670在调用后写回+44，但随后还存在其他条件覆盖。5c5d52继续消费记录并处理目标侧逻辑，因此本批没有把cc214e返回值当作最终扣血。后续需要同时补修正表真实生产者和damage_life分派后的实际属性写入；不得直接拿原Lua Z值、或本修正公式的结果作为完整伤害实现。

[来源pin](feature-gaps/damage-factor-adjustment-20261108/SOURCE_PINS.json) 三个完整FDE共2329字节与原ELF一致，关键类型2与溢出语义已共享技能路线。

## 第七十七批：修正表有真实累加与撤销生产者，输入归属仍待追溯

### FG-MODACCUM-001：定位cc21ce与同类型两级持有项

完整 [cc21ce](feature-gaps/modifier-accumulation-20261108/cc21ce.asm) 不是只读查询：非空输入的+04/+08/+0C最多三个skill ID依序处理，遇第一个有符号<=0就停止后续ID，而非跳过洞。每项以输入+10类型、+14效果键调用 [cc2b2e](feature-gaps/modifier-accumulation-20261108/cc2b2e.asm)。后者拒绝类型不在0..2，使用与cc2040相同的self+10+30*type，再经cc8c9a、cc8e20两级取得项。

取得非空项P时，写P+00=输入+14，按32位算术P+04累加输入+18、P+08累加输入+1C、P+0C加1。这与cc214e读取P+04和P+08的修正公式对应，解除仅知道消费者却不知道实际字段写入的缺口。相同ID若出现多次会重复累计，不能擅自去重；函数没有额外的全批原子预检查或回滚。

### FG-MODACCUM-002：撤销减回数值并按计数清理，不是重算为零

完整 [cc230c](feature-gaps/modifier-accumulation-20261108/cc230c.asm) 先拒绝空输入或无效类型，同样依序读取最多三ID、首个非正终止。查不到对应项则继续下一ID；找到时P+04减输入+18、P+08减输入+1C、P+0C减1。减后计数有符号<=0走第二层移除调用，第二层空时再走第一层移除。它不是把加数和比例直接清零，也没有根据现存贡献重新求和；错误重复撤销不能假设无害。

cc21ce的非空输入即使全部ID不处理，或类型无效导致cc2b2e每次返回空，也在尾部返回1；cc230c无效类型则返回0。两者的返回值不是“恰好修改了一个有效项”的统一布尔语义。输入byte+20非零且self+08有指针时，还可能调用6527e6通知，添加/撤销分别传末参0/1；通知语义与发送对象尚未恢复，不应在纯组件里伪造外部消息。

### FG-MODACCUM-003：可支持有限实际修正owner，但不能伪造上游状态

本批固定三函数共1089字节的真实写入链，可供新增有限持有表实现累加与撤销，并让cc2040/cc214e读同一owner。容器分配/初始化helper的完整实现、输入结构的业务生产入口以及真实来源对象+1928的生命周期仍未全部核验；不能据此声称695在游戏中的修正已经正确接入，更不能将合成修改参数冒充原技能/装备状态。

[来源pin](feature-gaps/modifier-accumulation-20261108/SOURCE_PINS.json) 已逐字节核验完整FDE并立即共享技能路线。最终扣血链尚未恢复，本批未改运行代码、没有执行原GS。

## 第七十八批：修正表缺项初值有原始清零与复制链，已有项不重置

### FG-MODNEW-001：不是仅凭语言默认值假定新修正为零

补齐 [cc8e20](feature-gaps/modifier-new-entry-20261108/cc8e20.asm) 的缺项分支。它先查定位结果与键顺序；只有需要插入时才在cc8ebe调用 [cc8900](feature-gaps/modifier-new-entry-20261108/cc8900.asm)，以memset把局部值的16字节清零。随后 [cc9650](feature-gaps/modifier-new-entry-20261108/cc9650.asm) 把4字节键与这16字节值组成20字节键值对象，不是只清零计数或比例一个字段。

已有键分支直接去cc8ef5取得原值地址，不走清零构造。因此累加修正的缺项零初值现在有原始证据，但已有项的+04/+08/+0C不能因再次查找而重置。该结论仅覆盖此缺项插入路径，不证明任何实际NPC修正owner最初为空。

### FG-MODNEW-002：临时零值被复制到新节点，而非停留在栈上

cc8e20把临时键值交给cc9686→cca2c0插入链，插入分支经 [ccafbe](feature-gaps/modifier-new-entry-20261108/ccafbe.asm) 调用 [ccb822](feature-gaps/modifier-new-entry-20261108/ccb822.asm) 建节点。ccb822取新节点+20为值存储位置，并传入原临时键值给 [ccbaf6](feature-gaps/modifier-new-entry-20261108/ccbaf6.asm)。后者经 [45d136](feature-gaps/modifier-new-entry-20261108/45d136.asm) 返回传入存储地址，复制两个QWORD加一个DWORD，合计20字节。

ccafbe再调用树插入/再平衡入口；成功返回后cc8e20通过cc963a取得节点值区，再+4返回16字节payload地址。故成功新建项的payload确实来自上述零值，而非凭现代Dictionary默认行为推测。这里只核实值传递与成功插入路径，不宣称复刻整个红黑树、分配失败或异常展开行为。

### FG-MODNEW-003：有限托管实现与真实来源接入仍有边界

技能路线可以据此在明确的新建托管修正owner中实现缺项四DWORD零初始化、已有项保留及原cc21ce累计；不再需要为每个缺项编造外部初值。原节点内存结构、上游输入来自哪些实际效果/装备、真实source+1928的初始化与回收仍须另外核实。此证据不放宽未恢复入口，也不把修正完成当最终扣血。

[完整来源pin](feature-gaps/modifier-new-entry-20261108/SOURCE_PINS.json) 固定11个函数及插入路径原字节；关键缺项和已有项区别已立即同步技能路线。未运行原GS或修改运行组件。

## 第七十九批：找到伤害累计量的实际属性写入及血量回写门

### FG-DAMAGEWRITE-001：不是直接把record+44扣到HP

在完整 [5c5d52](feature-gaps/damage-channel-entry-20261108/5c5d52.asm) 中，5c6083..5c609e建立属性ID数组[2,0x0F,0x11]。较后面的5cc9a6循环三项累计量，只有当前量有符号>0才取其32位相反数，在5cca06调用目标+1C0的60abe0，第四参数为1。这里的数值来自此前累计数组，不是直接读取Lua Z或record+44；中间命中、减免、分派仍不能省略。

第0项进入属性2的实际写入，是后续血量处理的关键入口；其他两项不能无证据地统称HP。循环中和循环后仍有其他状态写入、来源侧处理与通知，不能把到达5cca06当整个伤害函数已完成。

### FG-DAMAGEWRITE-002：60abe0先改真实数组，再做属性专用后处理

完整 [60abe0](reverse/gs-ai/phase2/payload/evidence/60abe0.asm) 在第四参数非零时对self+4*属性ID做32位加法，并针对同号加法溢出饱和到INT_MAX或INT_MIN；第四参数为0则直接赋值。伤害调用使用的是加法模式，负amount是真实减量。不能沿用cc214e无饱和乘法的语义替代此写入器，也不能忽略两个函数对溢出处理的不同。

数组写入发生在属性专用分支之前。属性ID=2时还调用其他状态处理：其中self+620或+624非零会先调用609b7e；随后self+46C>0且当前self+08血量<=0时，把血量写为1、+46C减1，减后非正还调用60e794(0x117)。接着若self+470>0且血量仍<=0，会将血量写为+470并调用60e794(0x118)。这两个门是有顺序的，不是两个同时独立生效的“复活次数”假说。

### FG-DAMAGEWRITE-003：不能用HP减量加clamp替代完整原血量机制

上述条件和字段业务生产者尚未全部恢复，本批只固定数值门、写入顺序及调用。特别是原函数没有在这里无条件把负血量夹到0；持有状态可能使其改为1或另一个正值。实际死亡判断还在后续链中，不能提前触发死亡、丢弃原有状态或把这些门全部假定为0。

[来源pin](feature-gaps/damage-attribute-write-20261108/SOURCE_PINS.json) 重新核实两完整FDE共34071字节。证据已同步技能路线；没有运行原GS、修改NPC状态或声称最终扣血/死亡闭环完成。修正参数业务来源仍待另项追溯。

## 80. NPC修正业务入口：SkillAdjust按记录ID查询，再向NPC内嵌owner增删

### FG-MODDISPATCH-001：真实入口绑定NPC+1928，不把传入整数当调整幅度

原ELF精确起址符号 `KSpecialAttribute::SkillAdjust(int, KNpc*, int)` 对应完整 [72f674](feature-gaps/modifier-business-dispatch-20261108/72f674.asm)。NPC指针为空时不调用；非空则把NPC+1928作为owner，将第二参数整数和第四参数整数传给 [cc2a18](feature-gaps/modifier-business-dispatch-20261108/cc2a18.asm)。这闭合了前述cc214e使用的NPC+1928与真实特殊属性入口的归属，但不证明某个NPC已获得该效果，也不证明传入ID等于技能ID。

### FG-MODDISPATCH-002：输入结构来自查询，mode非零执行撤销而非添加

cc2a18读取全局指针槽0x1E8D920所指对象，取其+68，以输入整数调用 [ccc19c](feature-gaps/modifier-business-dispatch-20261108/ccc19c.asm)。查询返回空则返回0，不调用增删。非空时，mode==0调用cc21ce(owner,record)，mode!=0调用cc230c(owner,record)；所选函数返回非零才把外层返回值归一为1。因此不能把该入口做成始终累加，也不能直接拿输入整数充当record+18/+1C的固定量/百分比。

ccc19c先调用cd21b4查询，再调用cd21da取得比较端；[cd21f4](feature-gaps/modifier-business-dispatch-20261108/cd21f4.asm)比较两个迭代器中的指针，等于时返回空。不等时，[cd2216](feature-gaps/modifier-business-dispatch-20261108/cd2216.asm)返回节点+20，随后ccc19c再加4作为record地址。这里只确认查询成功后的地址和失败门；未在本批补齐查询树实现、配置加载器或键的业务命名。

### FG-MODDISPATCH-003：仍不能以合成修正表代替真实激活记录

现有独立修正owner能验证record字段累计与读取算术，但本批未恢复全局表的装载和该特殊属性入口的上游调度。即使仓库已有skill_adjust.txt，仍需核实其加载函数、列到字段映射及实际激活条件，才可将某行配置当作NPC有效修正。不能默认真实NPC修正为空，也不能据该入口直接生成伤害或死亡事件。

[来源pin](feature-gaps/modifier-business-dispatch-20261108/SOURCE_PINS.json)固定5个完整FDE共352字节，逐字节对照既有静态解包ELF。本批只增加证据文档，无原GS执行、NPC注册修改或运行接入。

## 81. 修正配置真实加载器：字段来源及初始化返回值不能混同激活成功

### FG-MODLOAD-001：skill_adjust.txt对应0x24字节输入结构

完整 [ccbcd0](feature-gaps/modifier-config-loader-20261108/ccbcd0.asm) 在栈上逐DWORD构造 `\settings\skill\skill_adjust.txt`，交给f5a0d4；返回空则走失败清理。表接口vslot28取得行上界，循环从行2到该上界（含）；每行先清零0x24字节结构。固定的[列名字节](feature-gaps/modifier-config-loader-20261108/FIELD_STRINGS.json)与目标写入地址证明：ID→+00；SkillID字符串经sscanf格式`%d;%d;%d`→+04/+08/+0C；AttriType→+10；AttriContent经ccc202转换→+14；AdjustValue→+18；AdjustPercent→+1C；NeedSync经非零归一化写byte+20。数字接口调用的默认参数是0，返回结果未被逐字段检查；sscanf返回数量也未检查，所以不能擅加“必须恰好三个ID”的原版约束。

### FG-MODLOAD-002：类型决定名称空间，解析失败不会在当前行直接退出

[ccc202](feature-gaps/modifier-config-loader-20261108/ccc202.asm) 对type0调用70f2d4、type1调用6ab3bc，均只接受正返回值；type2调用6ab4f6，接受非负返回值（包括0）；其他type或不满足条件返回-1。本批只固定调用与准入，未把三个名称空间混为同一属性表。

加载器把该返回值照写+14；若为负只调用日志，之后继续读取AdjustValue、AdjustPercent、NeedSync并尝试插入，不会跳过这行。不能以更严格的NEW配置校验冒称原版，也不能据加载成功推出每个记录都可实际应用。

### FG-MODLOAD-003：配置ID是查询键，初始化忽略局部加载返回值

[cd2120](feature-gaps/modifier-config-loader-20261108/cd2120.asm) 将ID复制为pair键，再复制结构的前32字节与+20标志到pair值，随后经 [cd216c](feature-gaps/modifier-config-loader-20261108/cd216c.asm) 调用插入callee。加载器检查返回的成功byte，失败日志后退出并返回0；本批未完整恢复插入树的重复键及异常语义，不擅称覆盖或回滚。已插入行的事务回滚也没有在该加载器中实现。

完整 [6bed0e](feature-gaps/modifier-config-loader-20261108/6bed0e.asm) 在6c00e9取自身+68调用ccbcd0，与前节SkillAdjust查询的子对象偏移吻合；6c00f5紧接着把成功返回寄存器保存值设为1，不检查ccbcd0的返回值。因此外层初始化成功不证明此表已完整加载，更不证明某NPC已经激活某条修正。

[来源pin](feature-gaps/modifier-config-loader-20261108/SOURCE_PINS.json)固定5个完整FDE共6675字节，并核对8个原始字符串。原配置到输入结构的加载路径已找到；特殊属性的实际调度、NPC有效修正集合及伤害死亡完整链仍待恢复。本批没有执行GS或修改运行代码。

## 82. 原修正表可取得，state_skill_adjust绑定存在但不是NPC激活证明

### FG-MODSOURCE-001：固定原表262行，不能从695缺席推断运行修正为空

已取得原仓库固定commit下的 [skill_adjust.txt原始GBK字节](feature-gaps/modifier-source-binding-20261108/skill_adjust.original.txt)，Git blob为7bcf0f8e340fe4d61ef45ebfdbf21aa517b1f610，10945字节；与此前来源manifest一致。[数据核对](feature-gaps/modifier-source-binding-20261108/DATA_BINDING.json)得到262条数据行、ID无重复；AttriType为0/1/2的行数分别94/90/78。表头附带说明涉及更广类型，不能据该说明扩展已取证ccc202只支持0..2的实现。

按原SkillID列的分号项目精确比较，本快照没有695。这个结果只描述固定表，不排除其他构建、动态调用、既有持有状态或来源差异；不能把独立测试的空modifier当真实NPC已知状态，也不能把262行当全部已经激活。

### FG-MODSOURCE-002：特殊属性546的静态处理器确实是SkillAdjust

完整 [709ed0](feature-gaps/modifier-source-binding-20261108/709ed0.asm) 在70e7c6读取GOT槽1E8B9E8，70e7cd写self+2238，随后把self+2240写0。原ELF重定位明确将该槽指向精确符号`KSpecialAttribute::SkillAdjust(int, KNpc*, int)`，地址72f674；不是按附近无关符号猜测函数。

原名称表13C4040按64字节槽计算，索引546（0x222）的原始名称为state_skill_adjust；处理器布局偏移计算`(546+1)*16+8=0x2238`吻合。原始64字节名称槽与重定位行均保存在上述数据核对中。此证据连接名称与静态安装的处理器，但没有跳过效果应用调度中的状态门，也不证明任何NPC实际执行过该处理器。

### FG-MODSOURCE-003：下一运行缺口仍是实际效果调度和死亡后续

现已具备固定原配置、字段加载和NPC修正owner入口证据。仍需从实际持有效果、参数值与增删模式的生产者追到调用，才能恢复真实有效修正；不能只在组件中手动选一行便声称原版激活闭环。血量桶写入后的死亡、战斗归属及怪物响应也尚未因本批取证而恢复。

[函数来源pin](feature-gaps/modifier-source-binding-20261108/SOURCE_PINS.json)重新核验完整FDE20336字节；原数据blob、名称槽与动态重定位单独核对。本批只提交静态证据和原始配置，不执行原GS或改动NPC运行链。

## 83. SkillAdjust实际效果调用参数：效果值是配置ID，调用模式固定为添加

### FG-MODAPPLY-001：70f8ae不是只读查表，入循环前已有目标状态写入

完整 [70f8ae](feature-gaps/modifier-effect-dispatch-20261108/70f8ae.asm) 将第二参数保存为目标NPC，空指针直接离开。非空时在效果循环之前调用60abe0对目标属性127..12B作赋值模式写入，填入调用上下文和来源信息。因此只抽出尾部handler调用可以作为明确到达地址的切片，不能声称已等价替换整个效果应用函数，更不能省略先前状态副作用。

效果项步长8字节，开头WORD按有符号值要求1..0x281；根据`self+(id+1)*16+8`查处理器，空处理器跳过当前项。其他特殊属性有独立分支。本批不把这些分支的条件泛化为所有属性都满足的运行准入。

### FG-MODAPPLY-002：到达71076e后，原始效果DWORD+4作为SkillAdjust的记录ID

71076e..710781从当前效果项+4读取32位值。7107b6检查处理器低位，区分直接成员函数地址与虚成员函数寻址；71089a读取对应成员指针adjustor，加入self作为调用this。7108a7取目标NPC到rdx，7108ab把效果值放入esi，7108ae把ecx固定为0，7108b6实际间接调用处理器。

结合上节546对应的直接偶地址72f674及零adjustor，可确定该到达尾段的调用是SkillAdjust(self, effectValue, targetNpc, 0)。再接已核实cc2a18，effectValue用于查询修正配置ID，mode0添加记录，并非撤销。不能把effectValue当成AdjustPercent、技能ID或已经计算出的伤害；这些信息仍来自被查询的原配置记录。

### FG-MODAPPLY-003：调用后还有处理，添加、撤销与死亡不能混为一个闭环

handler返回后，7108b8继续检查调用上下文并可能更新目标NPC+AC0的持有记录，之后才推进效果循环；本批没有把这段后处理改为NEW空操作。此证据也只覆盖添加模式的真实调用点，撤销来源、持有效果删除顺序和NPC实际获得效果的上游触发仍待另外恢复。

伤害路线目前的有限HP桶写入也不能直接跳到死亡：已固定5c5d52在5cca0b后继续读取属性F3并进行其它条件处理。这里没有完成整条死亡/怪物反应链，不应在SkillAdjust或HPwriter尾部自行宣告原版死亡事件发生。

[来源pin](feature-gaps/modifier-effect-dispatch-20261108/SOURCE_PINS.json)重新核验完整4819字节FDE；已将实际handler参数传递边界同步技能路线。没有运行原GS、修改NPC注册或把明确到达地址切片标为完整运行接入。

## 84. SkillAdjust撤销来自效果移除分发，先撤销再摘链

### FG-MODREMOVE-001：真实移除分发把模式设为1，不以负ID或负值替代

完整 [710bfe](feature-gaps/modifier-effect-removal-20261108/710bfe.asm) 在目标NPC非空时设置调用上下文，再按8字节效果项循环。项首有符号WORD须在1..0x281内，处理器非空才继续；710d49读取effect+4。710e4e传目标NPC，710e52传上述值，710e55固定ecx=1，710e5d调用成员处理器。结合546的SkillAdjust绑定，该值仍为修正配置ID，mode1使cc2a18走cc230c减量/引用计数路径。不能使用负ID模拟移除，也不能简单删除整项而绕过同ID的其他累计来源。

该函数在有效项调用前还用60abe0写属性12B；handler调用后继续循环并执行尾部逻辑。本批固定移除分发及参数，不把它等同一个无副作用的map.Remove。

### FG-MODREMOVE-002：持有效果+36控制是否反向应用，清标志发生在调用前

完整 [60c60c](feature-gaps/modifier-effect-removal-20261108/60c60c.asm) 遍历指定链表，具有效果ID/技能映射等匹配条件及额外通知处理，不是无条件清空列表。到达被选中项清理尾段时，60c907先调用60eb36；随后检查effect.byte+36，仅非零才先写0，再将effect+3C作为效果数组、signed byte+34作为数量、+18/+38作为上下文，目标取owner+ A90，在60c982调用710bfe。

因此+36为0的项不执行这次反向效果分发；不能凭链表成员身份假定已经应用，也不能为了方便总是撤销。该调用之前还有匹配和状态操作，本批没有将它们省略后冒称完整原函数恢复。

### FG-MODREMOVE-003：撤销在save-next、unlink和虚清理之前

60c982正常返回后，60c98e通过4f230c保存下一节点，60c99e通过4f2344摘链，再调用当前对象vslot8；随后用已保存next继续遍历。+36清零、撤销分发、save-next、unlink、虚清理的次序不可互换。仅将节点从列表移除不证明SkillAdjust累计已经撤销；也不能把虚清理替换为自行猜测的原对象析构实现。

[来源pin](feature-gaps/modifier-effect-removal-20261108/SOURCE_PINS.json)核实两个完整FDE共1814字节。已把真实撤销调用点与顺序同步技能路线。实际效果获得准入、全部清理依赖和死亡/怪物反应仍未闭合，本批无运行接入。

## 85. 扣血后的归属记录不是死亡事件：5e0a46及三槽尾部

### FG-DAMAGEATTR-001：life桶后续向target+1240传入来源与正伤害

已固定完整5c5d52中的5ccb9c..5ccbd3在桶索引0时调用5e0a46，this为目标NPC+1240，参数为局部来源索引、该桶amount及另一来源参数。它在HP写入之后，不能因HPwriter已经返回就省略。本批新增完整 [5e0a46](feature-gaps/damage-attribution-tail-20261108/5e0a46.asm)：先用来源索引调用4bb42e查NPC；查不到或amount<=0返回0。后续根据对象+15C等类型与关联身份走不同归属处理，不是直接宣布死亡、发放奖励或清除NPC。

### FG-DAMAGEATTR-002：明确到达尾部后，三槽记录累计而非替换所有历史

到达5e15ba后先写this+0C=amount，再遍历三个槽（i=0..2）：来源索引在+78+4i，累计量在+84+4i，时间值在+90+4i，附加signed short在+9C+2i。遇索引0只记录空槽候选并继续，所以若多个槽为空，最终选择最后空槽，不是第一个。

遇与输入来源索引相等的非空槽时，累计量作32位加法写回；若已有signed short小于第四参数，则写入该参数的低16位。随后把全局对象+1C的当前DWORD写入时间槽，返回1。本批不将该计时值解释为毫秒，也不将该short擅自命名为等级、仇恨或掉落权重。

### FG-DAMAGEATTR-003：新槽没有同样的short写入，满槽失败也不撤销先前副作用

遍历后若有空槽，写来源索引、amount和当前时间，返回1；这一新槽路径没有给+9C+2i赋值。若无匹配且无空槽则返回0，不自动淘汰任何槽。此前this+0C及上游归属分支已经可能改动，返回0不是事务回滚，也不能用“插入失败所以本次没有任何影响”替代。

[来源pin](feature-gaps/damage-attribution-tail-20261108/SOURCE_PINS.json)核实完整3317字节FDE。已共享技能路线；该函数的归属前段依赖、后续死亡判定及怪物反应仍未闭合。本批仅固定实际扣血后的记录调用与尾部语义，不提供臆造死亡闭环。

## 86. 伤害后的动作请求经过门控与五槽缓冲，入队不等于反应完成

### FG-REACTIONQUEUE-001：5aca52不是直接执行死亡或受击动作

原5c5d52尾部根据状态和概率等条件，多处向目标调用5aca52，包含动作整数0xA、0xB、5等；本批不凭整数命名死亡或动画。完整 [5aca52](feature-gaps/damage-reaction-enqueue-20261108/5aca52.asm) 首先检查NPC+1448的0x100000位，置位则直接离开；随后调用5acce2，返回0也离开。再经NPC的world索引查询对象，若其检查0x40000标志成立且动作不是8/9，则拒绝继续。这里没有无条件“受伤立即执行动作”。

动作8/9会先调用 [5dab2a](feature-gaps/damage-reaction-enqueue-20261108/5dab2a.asm) 将NPC+144C队列的+78/+79两个byte清零；未清除全部记录内容。其他动作还有专门字段或状态处理。本批没有恢复5acce2准入与所有world检查callee，不能将这些门默认通过。

### FG-REACTIONQUEUE-002：队列五槽，分配时先增计数，满槽不覆盖

[5daa0c](feature-gaps/damage-reaction-enqueue-20261108/5daa0c.asm)读取队列byte+78，以有符号比较判断是否>4；成立返回空。规范非负域内，槽号为signed(+79)+signed(+78)对5的余数，先把+78递增，再返回queue+24*槽号。原函数没有额外负值保护；若实现NEW安全域，应单独标注，不能把负计数输入的行为猜成安全环绕。

5aca52取得非空槽后，按顺序写六个DWORD到+00/+04/+08/+0C/+10/+14，包括动作和调用参数。满槽得到空指针则跳过写槽和后续时间更新，不自动丢掉最旧动作。计数已在分配函数中改变，所以后续失败也不能假定可无副作用重试。

### FG-REACTIONQUEUE-003：仅记录请求与时标，消费者及死亡闭环仍缺

成功写槽后还有条件标志清理，随后 [5cdf62](feature-gaps/damage-reaction-enqueue-20261108/5cdf62.asm) 将全局对象+1C的DWORD写NPC+18D8，另用4d4a8a返回值写+18E4。两种时标来源不同，本批不擅自统一单位或用系统毫秒替代。

该路径固定的是请求入队及副作用，不是队列消费者执行、动作完成、死亡归属结算或怪物AI已恢复。下一步须核实消费函数与动作分派，而不是在HP降零时绕过此链直接删除NPC。

[来源pin](feature-gaps/damage-reaction-enqueue-20261108/SOURCE_PINS.json)核验四个完整FDE共842字节，已同步技能路线。未运行原GS、改动冻结追击/回位或新增运行入口。

## 87. 动作消费者先准入再复制与出队，失败不总是保留队首

### FG-ACTIONPOP-001：实际消费者5af3cc连接NPC+144C队列

完整 [5af3cc](feature-gaps/damage-action-consumption-20261108/5af3cc.asm) 先对NPC+144C调用 [5daa8e](feature-gaps/damage-action-consumption-20261108/5daa8e.asm)。该peek在signed count(+78)>0时返回24*head(+79)槽，否则空，不自行改变队列。非空时调用5ae9ee；仅返回非零才把当前槽24字节复制到NPC+12F0，再调用5daacc出队。随后复制+12F0到+1308，再调用5ae43e。

5ae43e返回0时直接结束后续处理，但队列项已被移除，不能为了保证成功而保留队首或自动重放。通过之后还会复制到+1320并进入更多动作/广播分支；本批不把copy或pop解释为完整动作成功。

### FG-ACTIONPOP-002：准入本身可以消费失败项，不是纯predicate

完整 [5ae9ee](feature-gaps/damage-action-consumption-20261108/5ae9ee.asm) 包含多个直接调用5daacc后返回0的分支。一个明确实例是动作3、参数+0C低16位经5d7250返回20、目标属性A8具有bit2时，5aeb93先出队，再返回0。因此外层未进入成功路径并不证明队列没变；将该函数包装为无副作用检查会误保留本来应被丢弃的项。

另有动作8/9和0x12分支先调用5ab1b0再返回1，可见准入也可能调用其他行为。当前未恢复这些callee，不能仅按返回bool重建全部语义或执行次数。

### FG-ACTIONPOP-003：pop只清动作DWORD，并非清空24字节记录

[5daacc](feature-gaps/damage-action-consumption-20261108/5daacc.asm) 在signed count>0时仅把当前head槽首DWORD写0，再调用 [5dab44](feature-gaps/damage-action-consumption-20261108/5dab44.asm) 推进head，最后count减1。规范head0..4域中按5环绕；原始byte算术和signed检查不提供任意损坏输入的安全保证。余下20字节保留，不能声称pop把整个槽清零。

该消费者确实接上前节入队缓冲，但准入依赖、5ae43e及最终动作执行、死亡判定仍待恢复。仅出队不会完成死亡、掉落或怪物AI反应；当前不能将其接成NEW即时销毁替代原链。

[来源pin](feature-gaps/damage-action-consumption-20261108/SOURCE_PINS.json)核实5个完整FDE共4629字节，已同步技能路线。全程静态取证，无原GS执行或冻结运行入口改动。

## 88. 动作真正分派：10/11的处理副作用与返回值不能混淆

### FG-ACTIONDISPATCH-001：原跳表固定整数动作到执行函数

完整 [5ae43e](feature-gaps/damage-action-dispatch-20261108/5ae43e.asm)先清NPC.byte+158，保存当前+12F0的24字节动作快照，再对动作整数作unsigned<=30检查并读取原[跳表](feature-gaps/damage-action-dispatch-20261108/JUMP_TABLE.json)。该表31个signed相对偏移位于1387714：动作10→5ae716→5ba33e，动作11→5ae72e→5ba3ae；动作8→5ae673→5b6bfe。不能仅按动作数值或邻近符号把后者宣布为完整死亡闭环。

### FG-ACTIONDISPATCH-002：10/11清队列并设状态，callee返回0但分派器返回1

[5ba33e](feature-gaps/damage-action-dispatch-20261108/5ba33e.asm)先对目标属性owner调用60fad4(0x20)，清NPC+144C队列计数和head，将当前动作+12F8写到NPC+18AC，+18B0写0，然后调用5aaec6(NPC,9)，最后返回0。这里的持续值来自动作参数，不是本批自行指定的固定时间。

[5ba3ae](feature-gaps/damage-action-dispatch-20261108/5ba3ae.asm)对应60fad4(0x40)，同样清队列，但+18AC固定写0x36，+18B0写0；在4d48e2(NPC,2)非零时额外调用5ab1b0(NPC,0x10,...)，最后调用5aaec6(NPC,10)，返回0。0x36的单位和具体业务名称仍待原消费者确认。

5ae43e调用这两个函数之后都直接把本地返回标志设为1，不采用callee的0返回值。所以“callee返回0”等同执行失败的通用包装会改变真实语义；这些函数已产生清队列与状态写入，不能因此重放。

### FG-ACTIONDISPATCH-003：尾部恢复动作快照，不回滚所有NPC状态

5ae43e末尾重读byte+158，只有其恰好为1才保留callee对当前动作记录的改写；否则恢复进入时的24字节+12F0快照。恢复范围不是整个NPC，不能把清队列、18AC/18B0及其它callee副作用也回滚。该函数最终返回本地分派标志，和当前动作快照是否恢复是两件事。

[来源pin](feature-gaps/damage-action-dispatch-20261108/SOURCE_PINS.json)重新核验三个完整FDE共1379字节，加原跳表124字节。已共享技能路线。持续反应推进、60fad4/5aaec6依赖和动作8的死亡相关候选尚未闭合，本批不声称怪物完整受击/死亡可玩。

## 89. 动作10/11后续共享状态推进，结束条件不等于死亡或立刻回到空闲

### FG-REACTIONSTEP-001：状态写入还安装后续处理指针

完整 [5aaec6](feature-gaps/damage-reaction-progression-20261108/5aaec6.asm) 在通过前置状态检查后将输入state写NPC+140，并从原表1C225C0+16*state复制两QWORD至NPC+148/+150。上节动作10/11分别传state9/10，原[状态表槽](feature-gaps/damage-reaction-progression-20261108/STATE_BINDING.json)两者均为直接指针5bf086、adjustor0。这固定了原二进制静态安装关系，不证明当前托管实现已在世界tick调用该成员。

5aaec6并非只写一个枚举；例如其开头4d4906(NPC,0x1B)成立且5cf304(NPC,0)返回0时直接离开。旧state7的切换还调用609b7e。不能绕过这些依赖，把所有state请求视为总能成功。

### FG-REACTIONSTEP-002：推进器读计数与当前动作参数，不凭固定毫秒定时

完整 [5bf086](feature-gaps/damage-reaction-progression-20261108/5bf086.asm) 在类型+15C!=3且signed +18B0<当前动作+12F8时，根据比较分支调用5bc02c，参数依次涉及7、15或30，并使用动作+12F4的低byte有符号值。原比较顺序先检查+12F8算术右移2，再检查右移1；不能整理成未经证明的对称三段曲线。本批不解释这些数值为速度单位、帧数或毫秒。

然后调用 [5b55b6](feature-gaps/damage-reaction-progression-20261108/5b55b6.asm)，实际结束门是signed +18B0>=+18AC。该callee只比较，不推进计数。本批尚未固定世界更新如何增加该计数，不能自行改为现实时间计时器。

### FG-REACTIONSTEP-003：达到结束门后仍分状态，动作11还有下一阶段

结束门未到则返回。到达后，如果4d4906(NPC,5)非零，仅当类型+15C!=5才调用5ba0e0，类型5保持原路径返回；若该检查为零，则当前动作+12F0==11时调用 [5ba460](feature-gaps/damage-reaction-progression-20261108/5ba460.asm)，否则调用5b6276。

5ba460将+18AC设为0x1B、+18B0清0，再调用5aaec6(NPC,11)，返回0。可见动作11的结束不是直接回空闲，更不是已经死亡；还有state11阶段及其依赖。5ba0e0与完整死亡条件仍需单独追踪，不能用上述分支猜测NPC立即删除或结算。

[来源pin](feature-gaps/damage-reaction-progression-20261108/SOURCE_PINS.json)核验4个完整FDE共1207字节，加两个状态槽32字节。已共享技能路线，本批只补原始状态推进证据，不运行GS、不改冻结AI入口。


## 90. NPC 更新先计数、再以当前血量排动作8，动作11尾段不是死亡判定

原版固定 ELF 的 [5aa094 完整更新体](feature-gaps/npc-update-death-admission-20261108/5aa094.asm)、[5bf056 状态11处理器](feature-gaps/npc-update-death-admission-20261108/5bf056.asm)、[5ba0e0 状态6入口](feature-gaps/npc-update-death-admission-20261108/5ba0e0.asm)已按完整 FDE 和原字节核验：[SOURCE_PINS](feature-gaps/npc-update-death-admission-20261108/SOURCE_PINS.json)，共4286字节。状态表另固定[16字节成员指针](feature-gaps/npc-update-death-admission-20261108/STATE_BINDING.json)。这是原版静态执行顺序，未修改运行实现。

- 5aa094 开头比较 NPC+18E8 与全局+1C，相同即跳过；不同先记录全局值，之后仍存在类型11、类型4/14关联对象、NPC+0C、1448标记等提前退出。不能将一次入口调用等同一次有效状态推进，也不能将全局值臆定为秒。
- 普通路径到达5aa957才做32位18B0加一。随后5aa980读取当前属性2，signed <=0时计算 signed32(1248*100)/(1808+1)，夹到0..100，再按乘8除100生成参数；5aaa32调用5aca52排动作8，首参数来自signed byte95。这里不补造除数零/溢出保护；原排队门、动作准入和后续处理仍适用，不能把排入等同死亡完成。
- 更新体先在5aaa6a调用5af3cc消费动作，再于5aaad8经最新148/150成员指针执行状态处理器。消费动作可重设18B0和处理器，因此不能把开头加一后的旧计数/旧处理器缓存到尾部。
- 状态11的真实绑定为5bf056（adjustor0）。它仅调用5b55b6检查 signed18B0>=18AC，成立再调用5b6276。结合上一节，动作11先进入状态10，完成后进入时长27的状态11，再走此分支；不能把这27次到达计数的尾段误称为死亡或复活。
- 另一路5ba0e0先清动作队列，类型15C==13即返回0。其余存在4b9eee标记与关联对象清理；18AC写为全局+1C加18C0，18B0清零，末尾F82写100并请求状态6。非该标记路径还可能设置关联world+68C0，以及1844>0时减一。这不是只改状态的纯函数；本节不将状态6命名为已恢复死亡，也不省略关联副作用。

差距结论：当前基线 b40e2c8 未因这批取证恢复原版更新调度。已闭合普通路径“到达更新→计数→读当前HP→排动作8→消费→执行最新状态处理器”的源码顺序；world调用者/全局时钟生产、动作8的5b6bfe完整死亡副作用、状态6处理器、掉落/归属/移除仍须单独恢复。不能用受限HP写入直接触发一个自造死亡事件代替这些门与时序。


## 91. 动作8不是不可撤销的死亡事件；world存在区域与额外NPC列表两级更新

固定原版 ELF 的 [5b6bfe 动作8完整体](feature-gaps/npc-death-action-world-order-20261108/5b6bfe.asm)7182字节、[6d9762 world更新完整体](feature-gaps/npc-death-action-world-order-20261108/6d9762.asm)514字节已通过完整 FDE/原字节验证，见[SOURCE_PINS](feature-gaps/npc-death-action-world-order-20261108/SOURCE_PINS.json)。只分析下列已到达分支，不把完整反汇编保存等同所有callee已恢复。

- 动作8入口先检查NPC+7C，signed负值则调用5b6276并返回0；其后才保存旧state140。属性164非零可在进入主体前解析高低16位技能参数，经6c0140和虚槽10 selector4检查，并调用6a2804。这个技能副作用不能因为后续早退而忽略。
- 到达5b6e5a时类型15C==13清1840并返回1，不执行后面普通主体。其他路径先清138C/138E，调用5ffc3e(2,1)、5a9398(80h,1)，请求state5并清若干EFCh起字段。后面仍可失败或恢复旧状态；不能将一次state5写入当不可撤销提交点。
- 明确保护路径：4b9eee分支取得5ffb94关联对象后，1448&8非零时5b73da通过60abe0把属性2赋1，跳5b87ae；该尾段调用5ffc3e(2,0)、5a9398(80h,0)、5aaec6(旧state)，返回0。脚本4b223a返回非零且1110==1的分支也会检查HP，必要时赋1并进入同一恢复尾段。它不是全事务回滚，前面外部调用不能假定已撤销。
- 到达5b8598之后的另一尾段同样把属性2赋1，而非保持HP0；属性C1/C2赋0，调用1240归属对象的5e2022，184C起11个DWORD赋-1，1878起44字节清零，1228调用4f5034，1358/135C清零，18AC=54、18B0=0。非类型4另调用5ce1e2，4b9eee成立还遍历关联68C8列表请求state5。这是精确到达域，不能跳过中段依赖直接实现成通用“死亡清理”。
- world6d9762在+0C或+10为-1时返回1。否则先调用6d8f02，再遍历+18区域数组（步长1F88、上界+28），69b9ec非零才调用6ce6a4。之后遍历world+68侵入列表：读node+18索引，经4bb42e取NPC，6d9864调用5aa094，**返回后**才4f230c取next。不要把其他区域循环的save-next规则强加到这条列表；成员增删安全性须由真实所有权与callee契约证明。
- 区域更新与额外列表都可能到达NPC更新，上一节18E8对全局1C去重因而是必须保留的顺序约束。但这批没有证明每个NPC一定出现两次，也没有恢复外层world调度频率或全局1C生产。

差距结论：基线 b40e2c8 与本批静态证据之间仍缺完整动作8业务依赖、中段归属/脚本/通知处理及状态后续消费。动作入队成功、dispatcher返回1、动作8callee返回值、HP当前值、state5均不能单独替代“死亡闭环已完成”。本批未改运行代码、未运行原GS，已将精确门与顺序交给技能路线。


## 92. 动作8尾部真实减少1170占用，并选择性重置受击归属；world返回0另有回收链

完整原字节/FDE补证：[5ce1e2 占用移除调用](feature-gaps/death-occupancy-attribution-reset-20261108/5ce1e2.asm)、[5e2022 归属重置](feature-gaps/death-occupancy-attribution-reset-20261108/5e2022.asm)、[6e7f4e 外层world遍历](feature-gaps/death-occupancy-attribution-reset-20261108/6e7f4e.asm)，见[SOURCE_PINS](feature-gaps/death-occupancy-attribution-reset-20261108/SOURCE_PINS.json)。三体共2350字节；静态取证，不执行原GS。

- 5ce1e2从NPC+70位置结构读取world索引+74、region索引+7C，用world步长C70、region步长1F88寻址；x/y来自NPC+80/+84。类型15C==4时mode2，否则mode0，最终调用已取证6d048c Remove。该函数自身没有新增world/region有效性保护，不能把托管保护检查冒充原版。
- 上一节动作8的5b86ef仅在类型不等于4时调用它，所以**该调用点实际走mode0，减少region+1170中心格占用**，不是清整个1570足迹。6d048c原有格界限与byte下限语义仍适用。到达此尾部之前有大量动作业务/保护分支，不能将其搬到HP刚变非正处，也不能重复Remove当幂等操作。
- 5e2022以NPC+1240为this：清DWORD+00/+04/+08/+0C、BYTE+10；再清+78/+84/+90各12字节和+9C的6字节。结合受击归属记录器5e0a46，这会清三槽来源索引、伤害、时刻及short附加值，而非只清“最后攻击者”。它没有memset整个对象，+11..77及其他未写区域必须保留；不能补造析构或释放。
- 外层6e7f4e到达6e82dd后，以索引0起遍历this首指针所指world数组，步长C70，上界每轮读取GOT1E8B250所指整数；逐项调用6d9762。返回非零继续下一项。返回0则先用world+0C减10000h作为索引调用this+2D10的f6108e，之后依次调用同world的6dd7ac、6d8bac。不能把world更新返回0只当无事发生，也不能因为已恢复索引容器就宣称两个world清理callee已恢复。
- 同体在global+1C低4位为0时调用44b9d8(0)，截低32位写global+24，再做后续时间相关调用；这证明+24有独立写入路径，**不证明+1C是秒**。本体对+1C的这些读用不足以恢复其增长生产者或外层真实调用频率。

差距结论：已找到动作8与实际碰撞占用生产面的原版联系，和三槽受击归属的确切重置范围；但当前基线 b40e2c8 并未因此接入死亡清理或world回收。下一接入必须保留动作路径准入、同一region占用持有者、精确一次移除及外部业务副作用，不能以孤立清零示例代替完整生命周期。


## 93. world回收先执行EndMission与持有项清理，再释放区域资源

补齐上一节两个world回收callee的完整体：[6dd7ac](feature-gaps/world-endmission-release-20261108/6dd7ac.asm)536字节、[6d8bac](feature-gaps/world-endmission-release-20261108/6d8bac.asm)854字节，[SOURCE_PINS](feature-gaps/world-endmission-release-20261108/SOURCE_PINS.json)核验1390字节及完整FDE；另固定[EndMission与空默认字符串](feature-gaps/world-endmission-release-20261108/STRINGS.json)。只读静态取证，无脚本执行。

- 6dd7ac在world+0C或+10为-1时直接结束。否则处理world+C0容器：循环局部索引保持0，反复读取当前项与当前数量，而非遍历初始快照。6e4ade(1)后先调用7df53c，再检查项指针，不能将本函数擅自改写为“先null-check”的原版等价证明；callee的null契约仍待确认。
- 配置读取虚槽38以7df53c结果+1作行、列2、空默认值及104h缓冲区取得脚本。首字节非零时7de764传入精确字符串EndMission；返回后再调用6e4ade(1)，若当前项已不同则跳过旧项清理。如果没有脚本，或回调后仍是原项，则先7df9fe，再6e4b1a从容器处理该项。保留此身份重读，不能无条件重复销毁回调已移出的对象；完整容器/callback语义未恢复前也不能保证循环进度。
- 持有项循环结束后，按world+28逐项遍历+18区域数组（步长1F88）调用6d1c1e，然后world+38调用6efad4；最后world+08/+0C/+10写-1，+AB8写0。设置失效索引发生在这些处理之后，不应提前写-1绕过后续清理。
- 随后的6d8bac与前者分工不同：+18非空时读取数组指针前8字节的元素数量，从末尾逆序逐个6e4574，再把数组头指针交13543c0并清+18。该数量来源不是world+28，不能在移植中无证据合并两者。
- 此后处理+AC8、+AE0、+AE8；对+AF0和+AF8各自按signed+AD8遍历指针数组，非空元素调用13543c0并置空，再处理外层数组并清指针。末尾仅写+0C/+10=-1、+ABC=0、+AC0=600。没有memset整个world，未写计数字段不能臆断自动归零。13543c0的底层分配器契约与区域6e4574析构副作用本节未恢复。

差距结论：已把外层world更新返回0后的“索引回收→EndMission/区域清理→资源释放”顺序展开，但这不是玩家死亡/掉落/复活事件的替代实现。当前基线 b40e2c8 仍缺上述脚本容器、区域清理与析构的真实持有关系，不能用清表或托管GC冒充完整原版world关闭。


## 94. 区域关闭先清动态占用，再按各列表所有权释放NPC与飞弹

完整原版[6d1c1e 区域关闭](feature-gaps/region-shutdown-owned-release-20261108/6d1c1e.asm)803字节、[6e4574 区域析构调用](feature-gaps/region-shutdown-owned-release-20261108/6e4574.asm)116字节已按FDE及原字节核验，见[SOURCE_PINS](feature-gaps/region-shutdown-owned-release-20261108/SOURCE_PINS.json)。本批仅清除反汇编行尾空格后重新验证全部919字节，不改变机器码证据。

- 6d1c1e入口首先清region+1170/+1370/+1570各200h字节，以及+1770的800h字节，再清1F7C。它先重置动态占用和索引平面，后处理对象列表；不能为了复用单对象Remove而擅自倒置这个顺序，也不是清静态碰撞整张表。
- region+08、+38两NPC列表分别遍历：先保存当前节点并4f230c取next，再以node+18索引经4bb42e查NPC，直接写NPC+7C=-1，最后6cf0d2(region,index)。原体此处没有null分支；不能把未找到对象跳过当原版语义，也不能把该调用未经核验等同NPC池销毁。
- region+98飞弹列表同样先save-next，再以node+18调用全局飞弹pool的695770。这里有真实对象池释放调用，不是只unlink。此前有限ReleaseOwned只覆盖无额外关联域，不能据此宣称所有模板/技能关联均可安全清理；原695770完整关联清理仍适用。
- region+68列表采用不同循环：每轮重新4f23a8取首项，非空则7b3520(global,node18,1)，并非save-next。回调必须推进列表的契约尚待核验。region+C8/+F8则save-next→4f2344 unlink→6d85ac，不能把所有列表归并成一种托管Clear。
- 这些处理之后才将region+04/+00置-1、1F80置0，并以FF填充128/148两段各20h。故1F80清零不是本函数的清理前置，不能只清计数便宣告region关闭完成。
- world随后逆序析构区域时调用6e4574，依次对F8、C8、98、68、38、08调用4be8c0。顺序与业务关闭相反，且此体没有直接695770调用；完整4be8c0契约未核验前，不能把析构当已替代上面的对象释放。

差距结论：已固定world关闭→区域动态层重置→NPC脱离/真实飞弹释放→列表析构的原版关联。当前基线 b40e2c8 尚未恢复完整区域关闭；下一运行接入须在同一真实owner上处理列表和pool，保留每类遍历规则及部分失败边界，不能以新建空region或统一清表冒充。此批无运行代码、无原GS执行，已共享技能路线。


## 95. 列表析构不释放成员；region68对象有单独解绑、占用减少与索引回收

完整体固定：[4be8c0](feature-gaps/region-list-release-contracts-20261108/4be8c0.asm)、[4b9c6a](feature-gaps/region-list-release-contracts-20261108/4b9c6a.asm)、[7b3520](feature-gaps/region-list-release-contracts-20261108/7b3520.asm)、[6cf4fc](feature-gaps/region-list-release-contracts-20261108/6cf4fc.asm)。[SOURCE_PINS](feature-gaps/region-list-release-contracts-20261108/SOURCE_PINS.json)核验四完整FDE共807字节；去除行尾空格后仍逐字节相符。

- 上一节区域析构调用的4be8c0只对this+18、this依次调用4b9c6a。后者写入vptr，随后常量0分支跳过13543c0。两体没有成员遍历、unlink或对象pool释放，明确不能代替6d1c1e业务清理；托管容器Clear不能因此标为原版等价。
- region68关闭循环的7b3520按manager+28数组、步长F4寻址对象，先7ab79a(object,0)，随后重读对象+18。signed非负时用对象+14作为world、+18作为region，调用6cf4fc(region,index)。接着7aa9da(object,原第三参数)，最后manager+18调用f6108e回收索引。此体未验证索引范围；前置7ab79a和后置7aa9da尚未恢复，不能跳过它们只执行pool释放。
- 6cf4fc从region+68首项扫描node+18，首个匹配先4f2344 unlink，再调用节点虚槽8，然后退出扫描。未匹配也继续后面的占用处理，不应把“未找到节点”擅自变成整函数无副作用返回。
- 后续每次经4f2412重取对象表，以同一F4索引读取+1C/+20；两坐标signed非负才调用6d048c(mode1)，减少1370层。再重读对象+88，signed>0时另调用6d1fac(region,x,y)。后者语义本批未复原，不能用模式0/2移除替代，也不能删去这项副作用。
- 结合region关闭先清动态平面的顺序，关闭过程仍会执行上述mode1 Remove；其下限行为属于原叶子。region68重新取首循环依赖对象+18及实际链关系正确，异常不一致时是否推进不能靠本体证明，禁止加一个“总能结束”的无证据补丁并称为原版。

差距结论：基线 b40e2c8 与原版完整关闭仍有7ab79a、7aa9da、节点虚析构及6d1fac等依赖。现已证实列表析构、节点解绑、格占用减少和pool索引回收是不同操作；后续技能/AI持有层应分别满足各自契约，不把任一操作当成完整生命周期结束。本批仅文档和静态证据，未改运行链。


## 96. region68释放前产生六字节消息，释放后按参数清理关联而非整对象清零

完整[7ab79a 通知生产](feature-gaps/region-object-notify-reset-20261108/7ab79a.asm)442字节及[7aa9da 对象重置](feature-gaps/region-object-notify-reset-20261108/7aa9da.asm)395字节已核验原字节/FDE，见[SOURCE_PINS](feature-gaps/region-object-notify-reset-20261108/SOURCE_PINS.json)。此证据展开7b3520前后调用，不执行原版通知或脚本。

- 7ab79a构造恰好6字节：offset0为2Fh，offset1..4取对象DWORD+00，offset5取第二参数低字节。上一节7b3520固定传0，故这里尾字节为0。不能把F4数组索引未经证明替代消息内对象+00标识。
- 先从对象world+14、region+18定位当前区域并调用6d1478(region,packet,6,&local100,0)；然后遍历当前region+128的八个邻区索引，不等于-1才调用同一函数。各次共享同一个初值100的局部变量指针，不是每区重置100；原体未展示邻区去重或索引范围验证，不能臆造“最多9次即必然送达9区”。6d1478内部过滤/实际发送本批未恢复。
- 7aa9da先把+00/+10/+14/+18写-1，清+08/+0C和+1C..3C的指定DWORD，再调用对象+90的7b1ae0。原第二参数非零且对象+68 signed>0时，调用779e18(global+12AA00,旧68,0)，之后无论是否调用都清68/6C。因此region关闭的7b3520(...,1)要求保留这项有条件关联清理，不可提前把68清零使其消失。
- 后续写BYTE+40=0、DWORD+60/+64=0、+70=-1、+74/+8C=0；memset对象+78长度**15字节**，然后对象+B0调用f61a76，最后+88=0。不能改成16字节或全F4清零：未写+87等字段是否另有生命周期需要独立查证。7b1ae0、779e18、f61a76语义仍是依赖边界，不把调用成功或数据释放自行补造。

差距结论：原链“通知生产→region解绑/占用减少→选择性重置及关联清理→索引回收”的顺序已具备精确来源。当前基线 b40e2c8 尚无完整等价接入；这不是怪物死亡掉落已恢复，也不证明消息已送达客户端。后续应以同一真实对象标识与关联持有者衔接，不能只添一个消息结构或空回调就宣称完成生命周期。


## 97. 对象移除通知的100预算按访问节点扣减，不是成功发送数量

完整[6d1478 分发体](feature-gaps/region-notify-dispatch-budget-20261108/6d1478.asm)556字节已核验FDE和原字节，见[SOURCE_PINS](feature-gaps/region-notify-dispatch-budget-20261108/SOURCE_PINS.json)。这是上一节7ab79a当前区/邻区调用的真实下游，尚未运行网络传输。

- 先遍历region+C8，结束后才region+F8；两个循环均要求当前节点非空且第四参数所指signed计数>0。每处理一个节点，无论是否满足发送条件，都将该计数减一，然后调用4f230c取next。C8耗尽预算时F8不会获配新预算；7ab79a跨区域也共享同一计数，因此初始100限制的是被访问节点，不是100个成功接收者。
- C8用node+18查4d4f3c接收对象，再用接收对象+178查4bb42e取得关联NPC。实际准入布尔为“(接收对象+2FC signed>=0 且4d49b8(object,4)==0) 或 (关联NPC指针等于第五参数)”。第五参数为0不代表删除后一项比较；不得擅自将这个条件简化为只检查连接号。
- 准入后，先650380(global+2950,packet首字节,packet,第五参数,关联NPC)，再通过global+130B20函数指针调用(接收对象+2FC,packet,length)。650380返回值未用作额外发送门；同一packet指针重复使用，不能在未核验该callee前认定每个接收者收到的缓冲内容都保持不变。
- F8用node+18经4d53e0取得另一接收对象，只有+150 signed>=0且+198非零才调用同一global+130B20，连接参数来自+150。此分支没有650380调用，也不做C8的关联NPC比较。不能把两类接收者合并成单一过滤规则。
- 两分支均在发送/过滤完成后取next，而非先save-next；原体未展示lookup结果null检查、发送返回值处理、重试或交付确认。调用函数指针仅证明执行到发送入口，不证明客户端收到或成功处理2F消息。

差距结论：原对象释放的通知链已经从六字节生产落到真实接收者过滤和传输调用边界。当前基线 b40e2c8 未因此恢复原版消息同步；下一实际接入仍需650380的消息变换、连接持有者以及global+130B20实现，且必须保留共享访问预算与C8优先顺序。关联对象779e18回收是另一未闭合环节，不以这批分发证据替代。


## 98. 关联回收存在父对象保留分支；消息变换按成员指针表执行

固定完整[779e18 关联清理](feature-gaps/linked-release-message-dispatch-20261108/779e18.asm)922字节和[650380 消息分派](feature-gaps/linked-release-message-dispatch-20261108/650380.asm)215字节，[SOURCE_PINS](feature-gaps/linked-release-message-dispatch-20261108/SOURCE_PINS.json)核验1137字节及两完整FDE。仅静态取证，未执行消息或删除任何游戏数据。

- 779e18先用传入索引经global+12A9F8的4f3e80取得父对象，null直接结束。非空先遍历父对象+5C0关联链：由node+18查子对象，**先取next**再处理子对象；查不到子对象只跳过该项，不中断整个关联链。
- 子对象+588非空时对该关联+3A8调用763654(id,1,1)。+590非空、原第三参数为0且4b9f1c的200h/100h两检查均非零时另6507b6。若74cf50返回0、74cf86 signed在0..14且+A4>0则ab664e；随后74ad5a，再通过4b9edc取得索引交785520。以上callee不在本批冒称已复原。
- 所有子项处理后，父对象+588非空会通过关联+178查NPC；若查到NPC，执行坐标/身份读取及f6029c日志，随后直接结束，**不执行父对象74ad5a/785520尾部**。这不是原子失败：子项可能已经处理。若未走该保留分支，父对象才经过类似+590/标记及74cf50/86条件，执行74ad5a与785520(original index)。因此7aa9da调用779e18后清掉+68，不能被解读为关联父索引必然已回收。
- 650380按消息号signed扩展后乘16，从this表读取一对成员指针与this调整量。slot首QWORD为0则无调用；否则按低位处理虚/非虚成员指针，并以调整后的this、packet、发送方NPC、接收方NPC调用。此体没有消息号范围检查，不会自动证明2F的slot为空或处理器恒等。
- 上节6d1478继续在650380返回后调用发送函数指针，说明消息处理器与传输是两层。只有取得2F槽初始化及实际处理器，才能判断重复使用packet时的内容变化；当前证据仍不能确认传输交付或客户端处理成功。

差距结论：基线 b40e2c8 与原版关联回收仍缺具体子对象/父对象清理callee、持有关系和消息槽生产。此批缩小真实副作用边界，但没有实现完整掉落销毁、死亡奖励或网络同步；后续不能以“调用清理函数即必定删除”或“消息分派返回即恒等”替代实际契约。


## 99. 关联对象先解绑与登记清理，再按分块存活条件回收索引

完整[74ad5a 对象清理](feature-gaps/linked-object-reset-pool-release-20261108/74ad5a.asm)、[785520 分块回收](feature-gaps/linked-object-reset-pool-release-20261108/785520.asm)、[f6132e 存活门](feature-gaps/linked-object-reset-pool-release-20261108/f6132e.asm)、[4a2734 计数读取](feature-gaps/linked-object-reset-pool-release-20261108/4a2734.asm)已按原字节/FDE核验，共1049字节，见[SOURCE_PINS](feature-gaps/linked-object-reset-pool-release-20261108/SOURCE_PINS.json)。这展开779e18到达回收尾段后的依赖，不改变上一节父对象保留分支。

- 74ad5a是选择性写入，并非整对象memset：例如DWORD+7C=-1、WORD+94=FFFF，其他列出的字段归零；对+598及+4F0节点分别调用4d47dc判断，非零才4f2344 unlink，之后清+5F0、+588、+590等指针。不能先清指针而跳过节点脱链。
- 同体还清+1FC长2D0h、+554长6、+55A长6；末尾依次调用c52276取得对象后c5391e(registry,this)，再d3943c取得对象后d3b14c(registry,this)。这些登记清理callee尚未复原，不能把纯字节重置宣称为74ad5a已完整实现；它本身也没有直接对象内存释放调用。
- 785520只接受signed index>0且index<manager+08。按manager+0C作除数求商q、余数r，定位manager+18表中步长16的块。未展示除数0保护，不凭推测补成原版规则。
- 块先用f6132e验证r：0<r<block+08，读取block首指针表的8字节项+4位置p，必须0<p<=block+0C。失败返回0，不调用释放。成功才f6108e(block,r)；随后4a2734读取block+0C，恰等于0则manager+14递增，最后返回1。这个增量是精确字段事实，不在未查构造前命名为完整空闲块维护机制。
- 779e18先74ad5a再785520且未据其返回值恢复对象。因此不能把785520返回0当此前清理未发生，也不能给调用链加“失败自动重试”并声称原版；完整块排列/索引身份必须先由实际owner保证。

差距结论：基线 b40e2c8 未恢复关联对象的完整清理与块分配器，此批仅提供真实顺序和存活门。消息2F实际处理器初始化及global+130B20交付实现依然缺失，不能用关联回收证据宣称网络同步闭合；也不能把索引回收等同奖励/掉落业务完成。


## 100. 74ad5a尾部manager调用实际只重置对象字段，不证明全局注销

补取完整[c5391e](feature-gaps/linked-object-tail-field-reset-20261108/c5391e.asm)188字节和[d3b14c](feature-gaps/linked-object-tail-field-reset-20261108/d3b14c.asm)102字节，两完整FDE/290字节核验见[SOURCE_PINS](feature-gaps/linked-object-tail-field-reset-20261108/SOURCE_PINS.json)。本节收窄上一节“登记清理调用”的临时角色描述：取得manager再调用不等于修改全局登记，实际callee证据如下。

- c5391e仅使用第二参数对象：清[DC,148)、[148,1B4)各6Ch字节；逐项写C4/C8/CC和D0/D4/D8的六个DWORD为0，再写C0=0，返回1。首参数manager虽存入栈中，但本体未读取或写入其状态，也没有注销/容器删除调用。
- d3b14c同样仅使用第二参数对象，依次清[642,652)长10h、[654,6E4)长90h、[63C,642)长6字节。652/653两字节不在这三个区间内，不能扩展为整个63C..6E4清零。此体没有全局表操作、对象释放或网络发送。
- 因而74ad5a末尾的实际直接效果可进一步落实为上述字段重置，不能继续把两个callee当成尚未知的全局注销机制。c52276/d3943c两个manager获取入口自身的初始化或副作用仍需独立核验，不用本节推断它们完全无影响。
- 这些清零与74ad5a之前的节点unlink、779e18其他关联业务及后续785520存活检查/块回收仍是不同层次。字段重置并不保证块回收成功，也不替代父对象保留分支。

差距结论：基线 b40e2c8 尚未接入完整关联对象生命周期，但这两段原字段重置已无额外manager表修改证据，后续可依精确区间恢复并保留未写字节。消息2F处理槽与发送函数实际实现本批仍未定位，不宣称通知交付已恢复。已将语义收窄结果同步技能路线，避免沿用“调用manager即全局注销”的推断。


## 101. 消息变换表构造只安装25与6D处理器，2F在构造返回时为空

完整[6483e4 消息表初始化](feature-gaps/packet-modifier-table-initialization-20261108/6483e4.asm)102字节及[4bf784 上层构造](feature-gaps/packet-modifier-table-initialization-20261108/4bf784.asm)150字节已按原字节/FDE核验，见[SOURCE_PINS](feature-gaps/packet-modifier-table-initialization-20261108/SOURCE_PINS.json)。[RELOCATIONS](feature-gaps/packet-modifier-table-initialization-20261108/RELOCATIONS.txt)固定三个真实ELF符号绑定，不采用objdump最近符号猜名。

- 6483e4先memset(this,0,AD0h)，对应173个16字节成员指针槽。之后只写this+250=64a6a0、+258=0，及+6D0=64ab20、+6D8=0。按650380的message*16寻址，它们分别是消息25h与6Dh，adjustor均0。
- GOT1E8CCA8真实符号为KNetCommand::NpcSyncMinModifier，GOT1E8A338为NpcSyncMinWitoutPosModifier；消息2Fh的槽+2F0..2FF没有后续赋值，故**本构造正常返回时**两QWORD均为0。
- 4bf784在this+2950调用6483e4，与分发方GOT1E8C9E8所指g_GlobalFunction+2950布局一致。该上层构造另有其他子对象构造及异常清理，本批不把读取到构造函数等同真实服务器已成功完成全局初始化。
- 明确条件式结果：若使用正常构造后且2F槽未被其他路径修改的同一表，7ab79a生成的2F消息到650380会走空slot直接返回，不调用变换器。因此这个来源域下无需编造2F专属处理器或改包逻辑。此条件不证明任意时刻的运行表都未被写，也不允许在未建立初始化所有权时默认全表为空。
- 两个已安装处理器的业务语义不在本批恢复；2F空槽仅消除该域的消息变换依赖，不消除接收者过滤、访问预算、global+130B20传输函数及客户端协议处理。

差距结论：基线 b40e2c8 尚未恢复原版网络交付，但现在可为构造域2F通知提供真实“无变换”依据，而非新增虚假回调。下一执行链需要同一全局表初始化状态和真实连接发送入口，不能将空slot返回当消息成功送达。已同步技能路线此限定结论。


## 102. 发送函数由启动输入安装，空输入落到不发送的dummy

完整[67b1c8 回调安装](feature-gaps/transport-callback-installation-20261108/67b1c8.asm)232字节及[67b1b2 dummy](feature-gaps/transport-callback-installation-20261108/67b1b2.asm)21字节已按FDE/原字节核验，见[SOURCE_PINS](feature-gaps/transport-callback-installation-20261108/SOURCE_PINS.json)。[真实重定位](feature-gaps/transport-callback-installation-20261108/RELOCATION.txt)将GOT1E8A780绑定到DummyServerSendMsgToClient(int,const void*,int)。

- 67b1c8第二参数非空时直接存入global+130B20；为空时选择上述dummy。第三参数另写global+130B28，不可与发送函数混淆。安装发生在后续资源查找和初始化调用之前。
- dummy完整体仅接收并保存三个参数，返回0；没有socket、队列、发送callee或其他调用。因此原版也存在“已经调用发送槽但没有实际交付”的明确配置路径，不能将6d1478执行到间接调用作为交付成功判据。
- 安装后的资源查找6f648c若返回null，记录日志后仍到共同尾部返回1；非null则执行f6794e、虚槽38与f6798e后同样返回1。返回1既不证明实际callback非dummy，也不证明资源查找成功，不能据此生成“网络已就绪”的验收结论。
- 对实际提供的非空callback，本函数没有内容验证，也不持有其返回值契约。消息2F在构造域无变换，只证明可到安装好的槽；真实网络调用、缓冲生命周期、失败重试与客户端确认仍取决于上游提供的callback实现。

差距结论：当前基线 b40e2c8 尚未恢复原版交付路径。本批将阻塞定位为启动callback来源与实现，而非继续猜2F消息变换器。后续须找到真实安装参数或明确标注NEW传输协议，不允许用dummy返回或一次间接调用冒充原版死亡/移除同步已完成。已同步技能路线此边界。


## 103. 发送回调安装由命令1转交外部参数，分发成功不证明连接交付

补取完整[676a16 命令分发体](feature-gaps/transport-command-dispatch-20261108/676a16.asm)，FDE为676a16..67b1b2，共18332字节，按原字节核验见[SOURCE_PINS](feature-gaps/transport-command-dispatch-20261108/SOURCE_PINS.json)。同时固定[13AD840 原始分支表](feature-gaps/transport-command-dispatch-20261108/COMMAND_TABLE.json)的264字节、66个signed32相对偏移与目标，避免只根据相邻代码猜测启动命令。

- 入口保存this、第二参数command及第三/第四参数。676a4f以unsigned比较command与41h；超出范围（含负数按unsigned解释）跳67b00d，不索引该表。范围内以command*4读取signed32，再加表基址13AD840跳转。本节只恢复命令1的含义，不把其他65项或越界分支简化为同样处理。
- 原表第1项偏移为-13856138，实际目标676ab6；66项中仅这一项指向该块。此块将保存的第三参数传入67b1c8第二参数rsi、第四参数传入其第三参数rdx，this仍为原第一参数。发送callback没有在此块自行创建，也没有被替换为内建网络发送器。
- 676ad1调用67b1c8，返回eax保存到局部结果；随后直达67b19a共同尾部并原样返回该结果。结合上一节，空callback可安装dummy且返回1，资源查找失败也可返回1。因此命令1返回1不保证真实callback存在，更不证明消息2F已送达客户端。
- 现在可明确所需输入的接入位置：调用此dispatcher的command1时第三参数才是发送函数地址，第四参数是另一全局槽的输入。原始调用方、第三参数的实际函数体、线程/缓冲所有权与发送失败语义仍未查明；不能从参数透传推断网络实现位于本模块或另一个模块。
- 这将死亡/世界移除通知链的阻塞继续前移到真实调用方。7ab79a生成2F、6d1478筛选接收者、650380构造域空slot，以及命令1安装的函数指针是独立条件；其中任何一环可执行都不等价于实际网络交付、客户端移除或掉落奖励完成。

差距结论：基线 b40e2c8 仍未闭合原版死亡/移除网络链。本批提供准确command键与参数契约，不新增伪发送适配器，也不声称完成原版启动。已同步技能路线，下一取证应定位此dispatcher的真实调用方及非空callback实现，而非再次包装空回调。


## 104. KTab连续制表符保留零长度字段，整数默认值来自调用者

技能路线需要判定原模板空字段能否使用调用点默认0。本批补齐[加载入口f5a394](feature-gaps/ktab-empty-cell-production-20261108/f5a394.asm)、[两遍协调f5a8ac](feature-gaps/ktab-empty-cell-production-20261108/f5a8ac.asm)、[字段生产f5a90c](feature-gaps/ktab-empty-cell-production-20261108/f5a90c.asm)、[整数读取f5afd8](feature-gaps/ktab-empty-cell-production-20261108/f5afd8.asm)及[原字段读取f5b6f0](feature-gaps/ktab-empty-cell-production-20261108/f5b6f0.asm)。五个完整FDE共2377字节与原ELF逐字节一致，见[SOURCE_PINS](feature-gaps/ktab-empty-cell-production-20261108/SOURCE_PINS.json)；未执行原GS。

- f5a394先调用this虚槽0；读取输入流尺寸，为非空输入分配size+1，要求读取返回尺寸相等，再补末尾NUL。第三参数为0时跳过条件转换段，最终调用f5a8ac处理缓冲；不能将带转换参数的路径都当原文件直接解析。空输入有直接返回1路径，不意味着已产生任何表项。
- f5a8ac对非空缓冲依次调用f5a90c(mode0)、f5a90c(mode1)，以位与合并结果，**不是第一遍失败便短路**。mode0计算行数与最大列索引+1；mode1用rows*columns*8分配矩形项表并全部清零。每项DWORD偏移、DWORD长度，数据仍在原缓冲中，不以strtok分词。
- f5a90c在f5aa38记下cell起始偏移，将length初始化0；扫描遇TAB(09)、CR(0D)、LF(0A)或尺寸末尾停止。mode1即使length为0仍在f5aabe/f5aac8写(length,offset)。消费一个TAB后列索引加1再进入下一个cell，所以连续TAB之间的空字段不折叠，后续字段不左移。
- CR或LF终止当前行；仅CR后紧接LF时额外吞掉LF。短行未写的矩形项保持初始(0,0)，同样具有零长度。尾TAB恰好耗尽文件时在递增列索引前结束，不额外创建EOF后的最后空cell，不能用通用split保留尾空项行为冒充原版列数。这里也不把CRCR或LFLF折叠为一个换行。
- f5b6f0使用零基行/列：负数或超界返回0；合法项length==0时写输出首字节NUL并返回-1。非空项按容量复制并NUL终止，返回1。f5afd8接收一基行/列，减1后用32字节临时缓冲调用它；仅status==1才atoi，否则写入第四参数的默认整数，最后返回原status。
- 因此已建立“原空字段生产→length0→status -1→caller默认”的执行证据。默认值并非KTab统一固定0；只有另已核验调用点确实传0时才能得出该字段读取0。非空但非数字字段走atoi，不走默认；返回status和输出数值必须分别保留。具体模板列、虚表绑定及实际原资源投影由技能路线另行固定，本批不借其结论声称全部模板或NPC运行注册已恢复。

差距结论：基线 b40e2c8 对原表读取仍须保留空字段位置、短行零项、返回码与调用点默认值。此批关闭连续TAB是否折叠的关键疑问，已同步技能路线用于有来源的模板默认投影；没有新增Host接入，也未把静态解析证据冒充原服务器运行验证。


## 105. KTab加载的两个零参数不能排除按路径启用转换

补核[加载工厂f5a0d4](feature-gaps/ktab-load-path-selection-20261108/f5a0d4.asm)、[配置实例取得f760e6](feature-gaps/ktab-load-path-selection-20261108/f760e6.asm)、[路径选择f76124](feature-gaps/ktab-load-path-selection-20261108/f76124.asm)，三完整FDE共635字节，见[SOURCE_PINS](feature-gaps/ktab-load-path-selection-20261108/SOURCE_PINS.json)与[实际符号重定位](feature-gaps/ktab-load-path-selection-20261108/RELOCATIONS.txt)。技能路线已独立固定加载工厂；本批新增其路径选择依赖，避免把原文件投影扩大为完整运行装载语义。

- f5a0d4(path,flag1,flag2)先将三参数传f55a87取得流。flag2==0才走f5a37e取得KTabFile；此后仍调用f760e6，若返回非空且f76124(instance,path)非零，则传第三参数1到f5a394，否则传0。所以调用f5a0d4(path,0,0)本身不证明原缓冲一定未经转换。
- f760e6根据真实KAes::m_bInited决定是否调用f75e4a初始化，再读该标志；已初始化返回m_KAes地址，否则返回null。本批未展开初始化，不默认其成功、配置缺省或没有副作用。
- f76124先拒绝null路径。必要时调用f75e4a；若m_bDecodeMode为false则返回0，否则遍历m_vDecodePathVec，对每项c_str与传入path调用strcmp，精确相等才返回1，未命中返回0。这里没有大小写折叠、斜杠归一化或子目录前缀匹配；不能以“属于同目录”替代此比较。
- flag2非零走另一个对象取得f5c1b2和读取f5c1c8，不属于前节已经固定的KTab原缓冲两遍扫描。失败且已取得表对象时调用其虚槽8并清返回指针；无论成功与否，只要流非空都会调用流虚槽60。最终返回表指针而非解析status，不能将函数入口与完整成功装载混同。
- 前节空cell默认规则在已产生原始字段项的来源域内仍成立。技能路线提交50d91ab13的4945原行投影明确接受已索引cell bytes与inBounds，不执行文件Load、转换或NPC注册，因此无需把此新门错误地当作其回归失败；应继续保留该有限输入契约。

差距结论：基线 b40e2c8 及当前有限模板投影不能声称完整原文件加载已接入。尚需原初始化配置、具体路径向量及转换实现才能证明某运行路径是否经过转换；本批只定位选择规则，不运行原程序或处理任何用户凭据。已同步技能路线，原文件静态投影与真实装载应分别验收。


## 106. 转换路径来自xx_config.ini，转换结果会重写KTab原缓冲

完整[初始化f75e4a](feature-gaps/ktab-decode-config-writeback-20261108/f75e4a.asm)、[转换包装f73a70](feature-gaps/ktab-decode-config-writeback-20261108/f73a70.asm)及[unsigned最小值4a6f4b](feature-gaps/ktab-decode-config-writeback-20261108/4a6f4b.asm)共1558字节已按FDE/原ELF核验，见[SOURCE_PINS](feature-gaps/ktab-decode-config-writeback-20261108/SOURCE_PINS.json)；配置键原字节见[STRINGS](feature-gaps/ktab-decode-config-writeback-20261108/STRINGS.json)。转换后写回代码仍引用第104节完整f5a394，不重复发布。

- f75e4a在栈上构造路径“\settings\xx_config.ini”，以f56b28(path,0,0)取得配置对象并由包装检查是否可用；失败返回0，不到末尾m_bInited=1。当前云端已有文件树未发现同名配置，这不证明原仓库或实际部署不存在该文件，也不能推定运行值。
- 先通过虚槽50读[Main] Switch，默认参数0；只有该调用返回非零才修改m_bDecodeMode，值恰为1则true，其余false。读取失败不在此分支主动清旧mode。随后读[FilePath_X] Count，默认0，忽略该调用返回值，以输出local作为循环上界。
- 循环signed i=1..Count，sprintf("%s%d","X_",i)生成键，再通过虚槽48读[FilePath_X]，默认空串、输出容量256。读取成功且首字节非零才将字符串追加到m_vDecodePathVec。此完整函数没有先清vector，也没有去重；不能把重新初始化擅自解释为替换全部旧路径。正常尾部设m_bInited=1并返回1，即使Count为0或未添加路径。
- f73a70包装不是原文透传：准备固定长度输入后建立处理对象链，以strlen读取传入缓冲长度，交给f77440并通过f774ba终结，结果写入返回string。此处没有采用KTab的显式文件尺寸作为字符串输入长度，因此不能假设嵌入NUL后的原字节仍会进入转换。内部密码处理依赖仍未逐一核验，本批不宣称已经复现算法、填充或异常语义。
- f5a394在该调用正常返回后，f5a70b起先清零原缓冲的原size字节，再以strncpy复制返回string。复制长度及this+18都取min(low32(string.size),原size)，其unsigned比较由4a6f4b固定。因使用strncpy而非memcpy，转换结果中的NUL也影响写回内容；随后才进入字段扫描。所以转换可以改变TAB、换行、字段长度及数量，不能把转换前cell投影视作转换后的表。
- 对转换关闭或路径未精确命中的输入，前节原缓冲解析域不变。对开启并命中的实际路径，必须取得相应配置和真实转换结果再验证字段；不得用合成开关证明原模板在现场必然开启或关闭。

差距结论：已把路径选择的上游固定到具体配置节/键与有状态追加规则，并证明转换会写回表缓冲。技能路线可据此明确其原始字段投影的适用范围；真实配置资源、完整转换算法及原版运行装载尚未恢复，未执行原GS或接入Host。


## 107. 找回原xx_config.ini：源配置关闭转换，NPC路径仍在38项列表中

已从[原GS固定提交的settings/xx_config.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/xx_config.ini)取得1717字节原文件，保留[原始GBK/CRLF字节](feature-gaps/ktab-original-decode-config-20261108/xx_config.original.ini)。Git blob为1b732fe27f3febfd19621116fbdcd190c7f61bcd，固定提交tree为7857f58738cf8ab9cc1715514162e8eb5d423481；通过该tree重新查询确认未截断及目标blob，见[SOURCE_PINS](feature-gaps/ktab-original-decode-config-20261108/SOURCE_PINS.json)。这更新上一节“本地未找到”的暂时阻塞，并非运行部署配置验证。

- 原文件[Main]明确Switch=0；[FilePath_X]明确Count=38，X_1至X_38均存在。X_1为“\settings\npcs.txt”，X_22为“\settings\skill\skill_res.txt”，X_23为“\settings\skill\skills.txt”。路径列入向量与启用转换是两个独立条件，不因NPC在列表内就选择转换。
- 将此资源与已固定f75e4a/f76124结合：若成功读取该配置且Switch返回成功，m_bDecodeMode被设false；f76124会在遍历路径之前返回0。于是这份配置的正常初始化来源域下，f5a0d4(path,0,0)走f5a394转换标志0的分支，原缓冲直接进入前述两遍字段索引。这个条件式结论不需要猜解码算法，也不应为转换关闭域强行运行转换。
- 技能路线原npcs文件扫描不再只有无来源的conversionRequired=false假设：现在可以显式引用此原配置，构造“成功装载固定源配置”的有限入口，再连接已恢复的cell与默认值行为。但仍需保留实际配置取得失败、运行中重新加载或覆盖、不同部署文件以及其他加载flag的边界，不把仓库源文件当当前服务器内存状态。
- 对Switch=1的其他配置，上一节转换包装、strlen输入、截断写回和路径精确匹配证据仍适用，完整转换内部算法尚未复现。本批未声称支持启用转换的任意文件，也未新增网络访问权限、NPC注册或Host运行。

差距结论：原模板加载的一个关键外部输入已真实找回，后续有限实现可优先完成有来源的关闭转换路径，避免无必要地停留在合成开关或伪造转换器。已立即共享技能路线，原文件blob、固定tree和38项完整性核验通过；运行配置与完整战斗接入仍须分别验证。


## 108. 物理/魔法吸收储备有真实属性生产者，撤销后才做负数清零

按技能路线当前缺口，补取[729644物理吸收](feature-gaps/absorb-reserve-producers-20261108/729644.asm)、[7296fc魔法吸收](feature-gaps/absorb-reserve-producers-20261108/7296fc.asm)及[4d483a属性重读](feature-gaps/absorb-reserve-producers-20261108/4d483a.asm)。三完整FDE共392字节已核验，见[SOURCE_PINS](feature-gaps/absorb-reserve-producers-20261108/SOURCE_PINS.json)；[真实动态符号](feature-gaps/absorb-reserve-producers-20261108/SYMBOLS.txt)分别命名KSpecialAttribute::PhysicalDamageAbsorb与MagicDamageAbsorb，不靠最近符号猜测。

- 两函数接收this、signed32 value、NPC及mode。最先检查value<=0，成立直接返回，不访问NPC或写属性。不能将负值视作反向撤销；撤销由mode选择，且仍要求value>0。
- mode==0时在NPC+1C0属性区调用60abe0，物理索引172h、魔法索引173h，参数value及写入mode1。不是把储备直接覆盖为value，也没有在此分支读取并清理负结果。
- mode非零时先对value执行32位NEG，以负增量调用同一60abe0(mode1)；随后4d483a从同一属性区以index*4读取DWORD。只有读取结果最高位为1才再次调用60abe0(index,0,mode0)。因此真实顺序为扣减→重读→必要时清零，不能把撤销无条件清零，也不能跳过属性writer。
- 4d483a本身只有索引扩展和DWORD读取，没有额外夹限。写入的溢出、饱和或特殊副作用继续以已核验60abe0为准，本批不以简单加减替换它；producer也没有NPC空指针防护，有限托管实现若增加安全检查应标为NEW准入。
- 这补齐既有伤害吸收消费者所读172/173的一种真实生产途径。它不同于receiver内部1250决定选哪一种储备，也不同于9B/94的防御与额外量；不能仅凭两个producer存在就宣称具体NPC出生或某技能一定安装该效果。

差距结论：技能路线可把明确已到达这两个handler的输入作用于同一有限属性owner，再由已恢复吸收链消费，避免继续把储备当永远外供的孤立数值。具体效果登记、value原始字段/脚本来源和运行激活/撤销时机仍待后续证据，本批未接入Host或冻结NPC构造路径。已同步技能路线准确门与顺序。


## 109. 吸收handler注册与原NPC护盾脚本已定位，脚本系数不等于最终储备

原GS固定提交中[吴胖子护盾脚本](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/npc技能/吴胖子技能/吴胖子护盾.lua)已存在于已授权源清单，本批保留[1106字节原文件](feature-gaps/absorb-effect-source-binding-20261108/npc-shield.original.lua)，重新核验Git blob6fdae55d72b4c4e7c7214787e750349b7795370a及原tree路径。另重新逐字节核验已有709ed0完整20336字节，不重复复制；见[SOURCE_PINS](feature-gaps/absorb-effect-source-binding-20261108/SOURCE_PINS.json)与[导出重定位](feature-gaps/absorb-effect-source-binding-20261108/RELOCATIONS.txt)。

- 原脚本SKILL_MAGIC_STATE_ATTRIB含state_physical_damage_absorb及state_magic_damage_absorb两项，均配置damage_factor_z点(1,500000)、(20,500000)。基础属性skill_effect_persist_time点为(1,10)、(20,10)。这是实际NPC技能目录中的原字面数据；文件首行注释另称其他技能，不据注释改写文件身份或推定真实NPC装备了此技能。
- [709ed0完整构造](feature-gaps/modifier-source-binding-20261108/709ed0.asm)在70d74d将PhysicalDamageAbsorb地址写this+1738，+1740写零adjustor；70d76e将MagicDamageAbsorb写this+1748，+1750写零。按已核验分发公式self+(id+1)*16+8，分别对应效果ID172h与173h。结论来自具体槽与导出绑定，不是把字符串表index直接当属性编号。
- [70f8ae](feature-gaps/modifier-effect-dispatch-20261108/70f8ae.asm)明确到达71076e后的普通handler尾调用读取当前8字节效果项DWORD+4，并在7108ae设mode0；[710bfe](feature-gaps/modifier-effect-removal-20261108/710bfe.asm)在对应移除尾部同样读取effect+4，710e55设mode1。因此这两个注册handler可以进入前节已固定的增加/撤销储备行为，但完整分发的前置上下文写入、条件及后处理不能省略。
- 原持有清理[60c60c](feature-gaps/modifier-effect-removal-20261108/60c60c.asm)到达选中效果尾段后先60eb36；effect.byte+36非零才先清标记再调用710bfe。登记链上的存在本身不意味着已应用，也不能无条件调用撤销，更不能在剩余储备已被消耗后假设撤销恢复到最初值。
- **仍缺的关键桥接：** Lua damage_factor_z=500000是计算系数，不是直接证明最终effect+4=500000；persist_time=10也不是已经证明十秒或现场实际持续时间。尚需从该STATE记录计算、成功准入、持有对象+3C效果项写入及实际NPC施放调用逐步闭合。不得把此脚本字面值直接喂producer并宣称真实技能伤害已恢复。

差距结论：已为技能路线补齐真实注册槽与一份原NPC护盾值来源，可为下一段STATE→最终效果值取证提供固定输入。当前有限producer→消耗→撤销组合仍需明确值是合成还是经过原链生成，未接Host、未证明自然AI施放或原持续时间结束。已同步技能路线，避免将独立组件回归升级为完整原技能接入结论。


## 110. STATE缩放结果还要通过可改写准入，护盾不能直接跳到handler

补取完整[5c4904 STATE处理](feature-gaps/state-effect-finalization-boundary-20261108/5c4904.asm)与[710f22准入](feature-gaps/state-effect-finalization-boundary-20261108/710f22.asm)，两个FDE共13098字节已逐字节核验，见[SOURCE_PINS](feature-gaps/state-effect-finalization-boundary-20261108/SOURCE_PINS.json)。本批配合技能路线明确其数值切片的停止边界，不把切片输出称作最终安装效果。

- 明确到达5c52d6后查询skill虚槽10的selector6。值8/9使用this属性4E，10/11使用4F，12/13使用4B：先32位加100、减stack+18，再与record+44作32位乘法，按signed除100写当前临时8字节效果项+4。其他selector使用signextend(record44)与signextend(wrap32(100-stack18))作64位乘法、signed除100后取low32。两种宽度不能合并为统一无限精度算式。
- 到5c54d2后效果ID A0另有修正；之后B、152、A0、16F、176集合另走一段处理。吸收ID172/173不属于这些集合，可跳到5c582d，但这仍不是直接进入原handler。
- 5c582d把临时项value复制到localD8；5c5884调用710f22，传效果ID、目标、&localD8、&localD4及来源等上下文。只有返回非零，5c58a0才把可能变化的localD8写回当前项+4，并acceptedCount++。拒绝时不递增接受数量，下一输入记录可覆盖同一临时位置；不能把先前缩放写入当已接受。
- 710f22首先要求目标、value指针、另一输出指针非空。172/173不匹配前方特殊分派，仍到一般尾712aee查询manager+2838规则，再依据目标+AC0已有记录等处理。不能因为没有专属吸收case就视为恒等。其最后还检查原local84：原值正且处理后非正则返回0；原值非正则恢复原值，随后返回1。这进一步说明接受状态与输出必须独立保留。
- 5c4904在收集后还处理持续字段等条件；仅持续localC0非零才在5c5cde调用70f3a4，传临时数组及acceptedCount。70f3a4后续原持有登记、+36应用标记与撤销仍按既有证据，不可把本函数的局部数组冒充已挂入NPC的实际效果对象。

差距结论：原护盾脚本Z、record44、缩放后的临时value、准入后的value及真正持有/应用是不同阶段。已把最靠近技能路线当前切片的遗漏锁定为710f22规则与持有记录门；本批给出完整体，后续需按实际规则数据继续恢复，不允许默认通过或复用合成callback宣称原技能已落地。已共享技能路线，未运行原GS或修改Host。


## 111. 护盾准入的一般规则来自magic_attenuation，原表没有172/173项

新增完整[70ef04加载器](feature-gaps/absorb-attenuation-source-20261108/70ef04.asm)与[70f2d4名称映射](feature-gaps/absorb-attenuation-source-20261108/70f2d4.asm)，两FDE共1139字节核验见[SOURCE_PINS](feature-gaps/absorb-attenuation-source-20261108/SOURCE_PINS.json)。原GS固定提交的[magic_attenuation.txt](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/skill/magic_attenuation.txt)已取得并保留[455原字节](feature-gaps/absorb-attenuation-source-20261108/magic_attenuation.original.txt)，Git blob为faceac7ae6f7f35213e7c1edc3748ee0b5cb9ee4。

- 70ef04操作this+2838后打开“\settings\skill\magic_attenuation.txt”，非skill_activation.txt。逐行读取magic字符串，空名称或70f2d4返回0则跳过；有效名称以映射ID取得+2838项并填充衰减字段。两种表各有用途，不能拿触发规则表替代准入衰减表。
- 70f2d4先精确strcmp扫描13DB100的578个64字节名称槽，再扫描13E4180的64项，后者返回索引242h..281h。本批按第一表原字节将原文件七行映射为：sleep100、paralysis101、confusion102、fetter103、vertigo104、slow68、attack_speed_dec75（十进制），见[RESOURCE_MAPPING](feature-gaps/absorb-attenuation-source-20261108/RESOURCE_MAPPING.json)。没有172h/173h吸收项，也没有未识别行可被悄悄当吸收规则。
- 与已核验710f22连接的条件结论：若manager规则owner只具有这份表成功产生的七项且没有后续添加172/173，护盾在712b4c走缺项分支到712dc6，不进入目标+AC0读取，也不经过712cf3的value衰减写入。此条件下value保持进入一般尾时的值；最后duration准入仍须保留，不能跳过整个710f22调用契约。
- 有规则时则不同：目标已有记录计数需达到规则+00，下限为0时允许缺记录；选取的计数最多到规则+04。百分比先做signed整数斜率除法再乘计数差，不能改成先乘再除；value按32位乘法/100写回，正duration另衰减并有规则+24下限，最终保留原正/非正duration判定。以上完整体已在第110节固定，不能给护盾套用其他七种效果的数值。
- 加载器行循环之后还调用72d408及this+2898的b1fbba。本批未展开这两个尾调用，不以七行文本独自证明任意现场manager都恰有七项；有限owner可明确只接受这份已核验映射来建立上述缺项域。真实初始化完整副作用、既有目标记录如何增减以及持有应用/撤销仍是独立接入任务。

差距结论：下一有限护盾准入可以建立有原资源依据的缺项路径，而不是臆设整个规则表为空。原七项映射、1139代码字节与455资源字节核验通过，已共享技能路线。此批不改变原效果持续、注册或死亡行为，也不宣称完整STATE/Host闭合。


## 112. 衰减初始化尾另有特殊状态和条件对象加载，不是再次读吸收规则

补核完整[72d408特殊状态加载](feature-gaps/attenuation-initialization-tail-20261108/72d408.asm)、[72dbe6清理](feature-gaps/attenuation-initialization-tail-20261108/72dbe6.asm)及[b1fbba条件对象初始化](feature-gaps/attenuation-initialization-tail-20261108/b1fbba.asm)，三个完整FDE共2612字节，见[SOURCE_PINS](feature-gaps/attenuation-initialization-tail-20261108/SOURCE_PINS.json)。本批展开第111节已明确的尾调用边界，不把其未核实部分伪装成空操作。

- 70ef04行循环后以原this调用72d408，后者先72dbe6，再打开“\settings\skill\special_state_config.txt”。它读取AttributeCount、EventType、TargetType、Time、TimeEnhance及Attribute_%d、Value_%d、Probability_%d、Enhance_%d等字段，建立另外的特殊状态数据；不是再次读取magic_attenuation.txt。
- 72dbe6精确清理this+08指针数组，非空时释放、置null并将+10计数清0；this+00非空也释放并清null。+08本来为空时不会经过+10清零赋值，不能将其改写成无条件整对象重置并称原等价。它不直接清理+2838衰减map。
- 72d408在成功取得表且行数>1的路径才继续分配与读取。此处先清旧数组再尝试新装载，失败不能解释成自动保留旧特殊状态配置。其数组及表项构造不等于某NPC已经具有对应效果。
- 70ef04接着把this+2898传入b1fbba。该函数清子对象+60长20h，处理子对象两个容器，然后登记“if_target_hp_percent_lower”和“if_target_hp_lower_than_me”名称，并写子对象+60/+70两成员处理器及+68/+78零adjustor，最后调用b1fdaa；依据该callee返回非零才使本函数返回1。
- 这些直接访问落在特殊状态数组或2898条件子对象，并非显示向2838新增172/173。完整传递依赖中的文件读取、容器及b1fdaa仍未全部展开，因此本批只收窄职责，不宣称已穷尽所有间接副作用或证明任意运行manager不变。第111节“固定原七项有限owner”仍是独立且明确的可实现来源域。

差距结论：衰减表、特殊状态配置和条件对象是相邻但不同的数据所有者。后续真实NPC激活应连接正确配置及持有状态，不能把初始化返回或加载特殊状态表当护盾已经应用，也不能把未执行的尾调用删成NEW空壳。证据已共享技能路线；未运行原GS、未改运行组件。


## 113. 条件状态原表装载是独立四槽记录，不代表NPC已经激活

第112节的b1fdaa已展开为完整[装载器](feature-gaps/condition-state-loader-20261108/b1fdaa.asm)和[条件名称查找](feature-gaps/condition-state-loader-20261108/b20358.asm)，两个FDE共1644字节，见[SOURCE_PINS](feature-gaps/condition-state-loader-20261108/SOURCE_PINS.json)。已取得固定原GS提交的[505原字节](feature-gaps/condition-state-loader-20261108/condition_state_config.original.txt)，来源与Git blob见[RESOURCE_PIN](feature-gaps/condition-state-loader-20261108/RESOURCE_PIN.json)。不是用同名NEW配置代替原资源。

- b1fdaa读取“\settings\skill\condition_state_config.txt”，以KTab行2到总行数循环；每行先清零44h字节，ID<=0跳过。读取EffectTime、Condition及Condition_Param_1/2。b20358在子对象+30名称容器精确查找，空或未找到返回2；装载器结果>1跳过整行，不把未知条件默认为成功。
- 行布局为ID+00、EffectTime+04、条件编号+08、两个参数+0C/+10；从+14起最多四个12字节槽，各为属性ID、值和Passed字节（后两项分别+18/+1C起）。名称用既有70f2d4映射，值默认0，Passed读取默认1且仅等于1才置true。不得把任何非零都解释为true。
- 遇首个名称映射<=0立即结束属性槽循环，但仍走整行插入b26a00；不是跳过整行，也不是继续后面的非空槽。构造参数为完整44h记录；重复ID的容器结果在本体未检查，本批不据此猜覆盖/合并规则。四槽容量虽大于原文件三组列，原表尾空槽必须保留原读取边界。
- 原表只有三行：ID1为if_target_hp_lower_than_me，EffectTime36，vertigo值1 Passed0、slow值50 Passed1；ID2为if_target_hp_percent_lower参数50，EffectTime180，reduce_damage_percent99、reduce_damage_num999、immune100，均Passed1；ID3为百分比条件参数20，EffectTime180，p_attack_percent_add50与m_attack_percent_add50。前述属性实际名称均带state_前缀。不含physical/magic_damage_absorb，不能用它证明172/173持有或提供护盾最终值。
- 非空表即使没有有效行，循环结束也设置成功返回1；加载失败返回0。成功代表装载流程结束，不是规则命中或NPC已有状态。EffectTime36/180在此仅是原整数，未把它们换算成秒。条件回调实际比较、NPC登记与持有记录激活仍需独立执行证据。

差距结论：现在可按原三行条件状态建立明确来源输入，但它与magic_attenuation及special_state_config各自独立。不能把条件配置初始化、710f22一般准入或STATE数值生成替代真实NPC持有应用；已同步技能路线，本批未执行原GS或修改运行组件。


## 114. NPC的AC0是有准入条件的衰减历史，不是所有已激活效果的清单

继续核对既有完整[70f8ae分发体](feature-gaps/modifier-effect-dispatch-20261108/70f8ae.asm)中7108b8..7109f2，补充[73621c条目访问](feature-gaps/attenuation-counter-production-20261108/73621c.asm)、[735ccc临时构造](feature-gaps/attenuation-counter-production-20261108/735ccc.asm)、[61662e初始化](feature-gaps/attenuation-counter-production-20261108/61662e.asm)和[7371a6键值拷贝](feature-gaps/attenuation-counter-production-20261108/7371a6.asm)。四个新完整FDE共338字节，见[SOURCE_PINS](feature-gaps/attenuation-counter-production-20261108/SOURCE_PINS.json)。

- 先在7108b6执行效果handler，然后才到此后处理。7108b8要求调用上下文栈参数[rbp+28]非零；接着在manager+2838找到当前效果ID，且规则+20必须signed>0。任一条件不成立直接继续效果循环，不能因为handler已返回就无条件增加AC0。
- 通过上述门后，7109b9以目标NPC+AC0及当前效果ID调用73621c。7109c6读取条目+00，7109cf写回32位加1结果，没有饱和或最大次数检查；7109f2覆盖条目+04为root+1C当前值加18倍规则+20，同样为32位计算。这是刷新同一截止字段，不是向旧截止时间追加，也不是用本地墙钟替代世界时间。此批仅固定乘数18，不额外推定调度频率。
- 73621c已有键可直接返回对应value+4地址；需要插入时，先735ccc→61662e将临时value两DWORD清零，再7371a6复制键与完整8字节value，交给7371d4插入流程。已有条目路径不经过清零构造。本文仅证明临时输入为零及调用顺序，尚未固定插入器内部全部分配/复制/异常契约，不能以这几个叶函数冒称完整原map已恢复。
- 与第111节原七项配置相连：在仅由该原表生成且没有额外172/173项的有限manager域中，护盾虽可经过效果handler，却不符合此处“找到衰减规则”门，因而不生成或累加此衰减历史。不能用AC0没有护盾项证明护盾未持有，也不能伪造护盾AC0计数来替代真正持有记录+36/CD4等生命周期。
- 710f22一般准入读取的正是这一类计数；时间到期移除、死亡清理和撤销是否影响它仍是独立依赖。本批没有假设每次效果撤销都减1、没有将计数归零代替过期删除，也没有宣称实际NPC全链已运行。

差距结论：后续实现应把衰减历史与真实持有效果分开，并保留handler之后、规则存在且有效期为正才更新的顺序。此次仅提供可核验的生产边界和构造输入，已同步技能路线；未改Host或执行原GS。


## 115. 真实持有效果启停先改标记再分发，不等于删除再创建

新增完整[60d976停用](feature-gaps/held-effect-enable-disable-20261108/60d976.asm)和[60dbae启用](feature-gaps/held-effect-enable-disable-20261108/60dbae.asm)，两个FDE共1505字节与原ELF逐字节核验，见[SOURCE_PINS](feature-gaps/held-effect-enable-disable-20261108/SOURCE_PINS.json)。这直接补第七十二批登记门的属性owner+CD4来源，但并不把尚未恢复的上游调用时机当成已证明。

- 60d976入口先将属性owner+CD4置0，再依次遍历owner+A98、+AC8、+B58三条持有链。每个效果仅在byte+36非零时先清该标记，再把owner+A90目标、effect+3C数组、signed byte+34数量、+18与+38字段等交给710bfe撤销分发。标记为0的节点直接继续，不重复撤销。
- 本体没有把持有节点统一unlink、虚析构或释放；它改变启用状态并调用撤销行为。不能将“停用”实现成清空容器，更不能因节点仍存在就推定效果还生效。被调用效果本身的副作用不能从本体没有unlink推成完全无修改。
- 60dbae入口先置owner+CD4=1，再按相同A98、AC8、B58顺序遍历。每个节点先处理来源：effect+28 signed>0时查全局NPC集合，找到对象后比较4b9eca返回值与effect+24，失配则丢弃来源指针；没有来源或失配并不直接跳过应用。不能把仅有池索引相同当身份相同，也不能擅加来源必存在的原版门。
- 随后仅当effect+36为0才先写1，再调用70f8ae；已置位节点不重复应用。传递effect+2C原截止字段、+1C、+38和可能为空的来源，未在这个函数中重算截止时间或检查过期。来源查询发生在+36检查之前，不能移到仅未激活节点而声称严格同序。
- 三个70f8ae调用的最后栈参数均写0，对应第114节7108b8的[rbp+28]门。因此这条重新启用路径不进入AC0衰减历史的递增后处理；不能把重新启用当一次新的衰减计数。其余handler与后续分发效果仍须实际执行，不能只改36。
- 两个函数均在回调返回后以当前节点调用4f230c取得下一节点，不是回调前保存next。有限实现如禁止回调修改链，需明确这是新增安全域，而非原函数自带保证；不能用快照遍历声称已保持所有重入语义。

差距结论：节点存在、节点已应用byte36及owner允许新效果应用CD4是三个不同状态，原版有实际批量停用/恢复路径。该证据可支持有限持有生命周期，但上游何时触发、过期删除、来源对象存续与全部handler副作用仍未闭合。已共享技能路线；未执行原GS、未改NPC注册或冻结入口。


## 116. 持有效果启停实际包围基础属性重算，不能抽掉中间调用

固定两处直接上游完整体：[5a94c2](feature-gaps/held-effect-recalculation-callers-20261108/5a94c2.asm)及[5a95d8](feature-gaps/held-effect-recalculation-callers-20261108/5a95d8.asm)，共896字节见[SOURCE_PINS](feature-gaps/held-effect-recalculation-callers-20261108/SOURCE_PINS.json)。selector跳表原20字节及精确目标见[SELECTOR_TABLE](feature-gaps/held-effect-recalculation-callers-20261108/SELECTOR_TABLE.json)。这些是真实执行顺序，不是人为拼接“先减后加”演示。

- 5a94c2读取NPC+D6为signed16，计算加1；若结果>99直接返回0，否则先将低16位加1写回。之后依次以NPC+1C0调用60d976停用、以NPC调用5c3a7e、以NPC+1C0调用60731c、再调用60dbae恢复。基础字段写入发生在停用之前，不能挪到重算以后。
- 恢复之后还以NPC调用7132d0，再用4d483a读取属性1，通过60abe0(mode0)写属性2；读取属性0E，通过同writer写0F，最后返回1。这里固定原索引与真实writer顺序，不把这条路径自行命名成死亡复活或允许跳过writer保护。
- 5a95d8先要求第三参数signed>0，默认上限350；特定4b9eee/玩家对象与+268门成立时，经ae324e取得另一上限。第二参数以unsigned比较限定0..4。原跳表五个目标分别操作NPC+1814(dword)、+1818(signed16)、+181C(dword)、+1820(signed16)、+1822(signed16)，先做32位加法及signed上限比较，通过后按原字段宽度写回。不能一律升级为无溢出64位或把五个字段猜成相同业务属性。
- 该函数成功修改字段后也严格执行60d976→5c3a7e→60731c→60dbae，再调用NPC+14D8的5d7062，最后返回1；不满足增量、selector或上限则在启停序列前返回0。
- 本批不把两条直接调用边当全部触发点：间接调用、内部重算和触发者业务来源仍需继续核验。尤其5c3a7e、60731c不是可以删除的空步骤；直接复用旧储备值撤销后再添加，未必等价于原重算后的重新应用。此序列也不是效果过期删除，不能拿启停函数代替定时容器清理。

差距结论：真实持有启停已找到围绕字段修改和属性重算的调用依据，后续应把重算、效果应用与writer后处理作为独立依赖保留。过期判定、删除及NPC调度触发尚未由此闭合；已共享技能路线，未执行原GS或修改运行链。


## 117. 持有效果过期删除使用严格无符号期限比较，死亡清链另有入口

固定完整[60cfde更新体](feature-gaps/held-effect-expiry-death-removal-20261108/60cfde.asm)和[60df58清链体](feature-gaps/held-effect-expiry-death-removal-20261108/60df58.asm)，共2788字节见[SOURCE_PINS](feature-gaps/held-effect-expiry-death-removal-20261108/SOURCE_PINS.json)。本节仅展开更新体的时间删除分支和清链体，不把更新体其余状态判断、回调及暂存队列当成已恢复。

- 60cfde先取得属性owner+A98链头。每节点读取effect+2C截止值，再调用4d4a8a取得当前值；60d051比较后使用setb，所以仅unsigned截止值<当前值才由时间门进入删除。相等不因这一时间条件删除；不能改成<=、signed比较或自动套用回绕安全计时。未过期路径还有其他条件可以转入删除，故“时间未过”也不保证保留。
- 删除路径先按effect+28查询来源并核对身份+24，部分来源条件还会生成后续暂存工作；随后对owner+BB8做616950，并调用60eb36(owner,effect18)。这些在撤销和unlink之前发生，不能抽出一条简单列表删除替代全部副作用。
- 60d1da检查effect36；只有非零才先清0，再710bfe撤销，传入已经核对的来源及effect1C等上下文。无论是否需要撤销，60d25f都在这之后才取next，随后4f2344 unlink、效果虚槽8调用，最后使用保存的next继续。因此是“撤销之后、unlink之前保存next”，不能写成回调前保存或删除后访问已释放节点。
- 死亡完整体[5b6bfe](feature-gaps/npc-death-action-world-order-20261108/5b6bfe.asm)的5b7352明确以NPC+1C0、mode0调用60df58。仅当死亡流程到达该调用时成立，不抹去前面的存活保护、退出或分支。该callee每轮重新取A98链头：mode0且effect36非零时先清36并710bfe，再unlink、虚槽8，随后重新读head；mode非零跳撤销但仍删除。
- 清链完成后60df58另对owner+BE8、+B88、+BB8、+900、+CD8分别调用容器辅助函数。此处未恢复全部内部契约，也没有宣称其他AC8/B58两条链自动一同清空。不能把它与第115节保留节点的批量停用混用。

差距结论：现在已区分期限删除、死亡调用的清链以及保留节点的启停。实际接入仍需相关记录清理、来源回调、虚槽绑定和调度条件，不能只实现time比较+移除便宣称原生命周期闭合；掉落执行亦未由该清链证明。证据已同步技能路线，未执行原GS或改动冻结运行入口。


## 118. 效果关联清理会递归调用另一删除器，不是单次删除字典项

补齐第117节关联依赖：[60eb36](feature-gaps/held-effect-associated-removal-20261108/60eb36.asm)、[60b5cc](feature-gaps/held-effect-associated-removal-20261108/60b5cc.asm)、[60ca9a](feature-gaps/held-effect-associated-removal-20261108/60ca9a.asm)，三个完整FDE共1446字节，见[SOURCE_PINS](feature-gaps/held-effect-associated-removal-20261108/SOURCE_PINS.json)。以下仅固定关联ID调用与删除次序，未推断关联关系无环或容器不会被回调改变。

- 60eb36先在属性owner+BE8按输入ID查找；未找到直接结束。找到后从条目+08序列按索引逐项读取，值等于输入ID则跳过，否则以该值调用60b5cc。每次循环条件重新读取序列长度；不是预先保存长度，也不是去重后批处理。
- 所有关联项处理后，60ec3c才用原迭代器调用6171c8移除对应BE8项。它没有在递归前先擦掉主键，也未在本体维护visited集合。不能因跳过自身ID就声称跨两个或更多ID的关联环被原版自动处理。
- 60b5cc先通过60ca00在owner+A98按ID取得对象；不存在返回0。找到时先保存对象+1C，然后调用60ca9a(owner,ID,A98)。返回非零才继续按目标类型取得5ffb94或5ce6fc对象，若存在则调用4e03b2，带保存的+1C、mode3和两个-1参数。通知对象不存在仍返回1；删除器返回0则返回0。不能把通知可用性当删除成功的必要条件。
- 60ca9a完整体中的60cd1b再次调用60eb36，故已确认“关联清理→按ID删除→关联清理”的实际调用链。其后才检查effect36、清标记并按需710bfe，再保存next、unlink及虚槽8。本批不替代该函数前方的匹配/来源业务，也不把它概括成只删除单一节点。
- 60eb36不检查每个60b5cc返回值；不能在有限实现中擅自因关联项未找到就保留主BE8项，同时声称与原调用等价。若为了安全拒绝潜在循环/未知回调，应明确新增前置限制并在变更前停下，而不是悄悄改变原删除顺序。

差距结论：恢复过期及相关移除之前，需要真实关联关系生产者与容器生命周期证据。死亡入口第117节使用的整体清链并不等同逐项60eb36递归，不能混成一个通用清空函数；本节亦未证明掉落生成或world重新登记。原始证据已共享技能路线，无原GS执行或运行代码改动。


## 119. 关联效果记录由规则调用生成组合ID，不能假设天然去重或无环

接第118节BE8消费链，固定[60eaf8生产入口](feature-gaps/held-effect-association-producer-20261108/60eaf8.asm)、[4f5058追加器](feature-gaps/held-effect-association-producer-20261108/4f5058.asm)及[868b00完整调用者](feature-gaps/held-effect-association-producer-20261108/868b00.asm)，三个完整FDE共2901字节，见[SOURCE_PINS](feature-gaps/held-effect-association-producer-20261108/SOURCE_PINS.json)。未采用objdump最近符号名称推断业务类名。

- 60eaf8参数为属性owner、key、value。它以key对owner+BE8调用4f50d2，返回sequence后将value地址传给4f5058。这个入口本身没有key/value正数检查、去重、自身ID排除或无环验证，不能凭用途给原函数添加这些保证。
- 4f5058有容量时调用4f7e1a在当前尾构造4字节元素，尾指针加4；容量不足则转4f7e52增长路径。此处固定追加调用与长度推进，不宣称底层分配器、失败或异常契约已经恢复，也不把重复value自动转成集合。
- 直接caller868b00在868de4和86917f有两处生产调用。各自已经经过前置处理且返回判断允许继续后，仅规则记录+10恰等于-1才进入注册；key来自函数第二参数，value按32位运算计算为(rule+14左移10)+65535+(rule+08)。不能用rule08裸值或skillID直接代替这个组合值。
- 两处分别将函数第四参数、第五参数所指NPC的+1C0作为owner。必须保留它们各自的前置分支，不能凭相似代码就向双方无条件同时注册；完整调用者还含筛选、其他效果操作和回调，本批仅解释两条已达到的登记边界。
- 与消费60eb36相连，生产者不先去重，消费又逐项处理且仅跳过value==key，所以不能据这两个函数证明全部输入图无环、一次删除只通知一次或每个关联ID都存在。真实规则记录装载与调用参数约束仍是恢复递归清理前必需的来源证据。

差距结论：关联清理的数据有真实原版生产入口，并非可任选的托管字典；组合ID与对应owner已固定。此证据没有把关联规则等同掉落生产或world对象登记，也未宣称完整死亡/效果生命周期恢复。已同步技能线，未执行原GS或修改运行组件。


## 120. 关联规则生成读取独立380h模板，缺项采用真实fallback而不是零对象

继续固定[8682da规则生成入口](feature-gaps/association-rule-template-boundary-20261108/8682da.asm)、[87730a模板复制](feature-gaps/association-rule-template-boundary-20261108/87730a.asm)及[4e03b2分发前置](feature-gaps/association-rule-template-boundary-20261108/4e03b2.asm)，三个完整FDE共2250字节，见[SOURCE_PINS](feature-gaps/association-rule-template-boundary-20261108/SOURCE_PINS.json)。本批定位实际模板owner和调用门，尚未把它命名成某已取得配置文件。

- 8682da要求this首指针非空，以第二参数ID向global+12DE18调用87730a，得到本地380h字节模板；另通过this首指针调用4e3452取得NPC，失败退出。87730a找到key时复制条目+04的380h字节；未命中则复制manager+30同样长度。缺项不等于无规则或全零，fallback初始化仍须查证。
- 模板+08是初始技能选择值，模板+30 signed>0时替代之，再经5d739c映射。随后NPC+14D8调用4f24e6(selector,1)返回正，或selector与栈参数[rbp+10]相等，才继续；不能只读到模板便无条件写入规则owner。
- 函数还读NPC属性18A；模板+04为1..4时分别把对应调用参数与该属性按32位加法组合，其他情况取0。后续逐槽检查模板字段并通过8708f2向this+08取得规则槽，再执行各类别分支。完整体虽已固定，本节不把这些复杂字段全域解释为已恢复的资源加载器，更不把生成计算替换成原模板直接拷贝。
- 关联执行868b00并非任意事件都调用：4e03b2先在owner+3A8以类型0B调用76997c，结果必须signed>0；再用该值向global+12A9F8调用4f3e80，结果非空才把owner+52D8传入868b00，并转交原上下文。此gate的存在不等于已证明对象的业务类别或某怪物已经注册。
- 这进一步区分全局模板、每owner规则槽与目标NPC的BE8关联表：三个阶段不共用一个裸skillID字典。真实文件装载、模板默认值及槽生成完整约束仍缺，不能因此断言递归关系无环，或把另一路已恢复skill_activation/attenuation表拿来填充这个manager。

差距结论：已将关联源头缩小到global+12DE18模板与明确owner准入，避免伪造空fallback及无条件注册。掉落生产、world对象登记仍是独立缺口，本文不宣称其已闭合。证据已同步技能路线，未执行原GS或修改运行代码。


## 121. 效果通知表原文件多于编译期容量，只装载前164行映射

与技能路线协同，取得固定GS提交的[skill_views原4928字节](feature-gaps/view-state-original-source-20261108/skill_views.original.txt)，blob为6a1cea7b7ea2d0cc0daa4554d35ccbaf8afbb5cb，见[SOURCE_PIN](feature-gaps/view-state-original-source-20261108/SOURCE_PIN.json)。已有[6bed0e完整加载器](feature-gaps/modifier-config-loader-20261108/6bed0e.asm)5169字节重新与固定ELF核对，不重复发布同一函数。

- 6bff1a使用原路径“\settings\skill\skill_views.txt”，加载失败走错误返回，不能回退成成功的全零通知表。成功后两层循环严格为rowIndex0..163、columnIndex0..5，KTab虚槽50实际读取(rowIndex+2,columnIndex+2)，默认0；将结果低16位写入g_ViewStateSkillId的行优先数组。没有按文件行数扩容。
- 原资源共228物理行，含标题即227数据行；当前编译产物只读取其中前164行，后63行不参与此加载。第165物理行“诸法空相/2361”为最后选中行，第166行“荡魔罡气/2369”为第一排除行。不能因原表存在某技能就保证此二进制通知查询能找到它。
- 固定资源的984个槽中336个非零、最大值2733，所有非空选中数字均为十进制非负且不超65535，空字段按已核实KTab默认值0投影。原中文标签、CRLF和尾空tab字节完整保留；没有转码或去掉空列来改变原表。
- [EXPECTED_164x6](feature-gaps/view-state-original-source-20261108/EXPECTED_164x6.json)与[固定源核验脚本](feature-gaps/view-state-original-source-20261108/verify_projection.py)用于交叉核对技能路线真实KTab加载。脚本只处理这份已锁定资源的可验证数字/空字段域，不宣称是任意KTab或转换分支实现。
- 文件列名ID1..ID6不等于运行代码已确认的类型枚举；最终70f7a0还依赖5d7250、查找顺序及7字节通知发送链。表成功加载、BSS初始状态和运行NPC通知应分别验证，不能因源文件已取得就宣称Host已发送或客户端已显示。

差距结论：技能路线可用真实原表替换显式合成通知映射，并以独立984槽投影验证边界；不得把多出来的63行静默加载进原164行owner。真实类型来源、运行绑定与交付仍按各自证据恢复。已同步技能路线，未执行原GS或改动运行代码。


## 122. 通知类型来自技能元数据的归一化Type，不是视图表列号

补齐通知70f7a0所需的[5d7250类型读取](feature-gaps/view-state-type-origin-20261108/5d7250.asm)和[5d7476索引查找](feature-gaps/view-state-type-origin-20261108/5d7476.asm)，两完整FDE共208字节见[SOURCE_PINS](feature-gaps/view-state-type-origin-20261108/SOURCE_PINS.json)。上游字段写入依据已重新核验的[6bed0e加载体](feature-gaps/modifier-config-loader-20261108/6bed0e.asm)，并非从skill_views的六个列标题推断类型。

- 5d7476按请求ID查询manager+108映射；找到读取entry+04索引，否则返回-1。5d7250对负索引返回-1，非负则读取manager+C8+index*4C的DWORD+24。本体没有额外数组上界保护，有限实现若加范围检查须明确其安全前置，不能用缺项默认类型0替代原返回。
- 加载器6befa7读取ID，6beff1读取字符串“Type”（原VA13C1DDB），默认-2。6beff3..6bf019计算有符号整数对100的余数，不是原Type原样存入、不是无符号取模，也不是向下取整的百分位拆解。
- 只有ID signed>0且<=65535、归一化Type处于-1..50的行才到达元数据填充，6bf11b写+24。之后若+24==-1，6bf3a8把它改为0，并进入WeaponLimit读取与另一个表的填充流程；普通行保留归一化值。因此原Type=-1或99、100等不能不经该门直接投射成通知类型。
- 第121节164×6通知映射只提供ID匹配位置，技能Type读取是独立来源。通知调用还要遵守70f7a0自身分支和发送上下文；缺技能、缺视图映射、存在视图但Type不同均不是同一种失败。不能把行名、六列位置或rawType拿来替换5d7250。
- 本节固定getter与装载计算，未证明每个视图ID都已成功进入现场技能manager，也没有恢复客户端接收显示或死亡掉落。技能路线可以使用同一原技能元数据owner接入读取，但需保留原行准入、映射和失败行为。

差距结论：效果通知的类型来源已从合成接口收窄为可核验原字段生产链；仍须将真实manager状态和传输接收分别验证。证据已同步技能路线，未执行原GS或更改运行代码。


## 123. 死亡只在特定标志门下递减world模板计数，不是统一NPC总数

补齐[5d78e4取计数](feature-gaps/death-world-template-counter-20261108/5d78e4.asm)、[5d79d0写计数](feature-gaps/death-world-template-counter-20261108/5d79d0.asm)、[9061b6生产调用者](feature-gaps/death-world-template-counter-20261108/9061b6.asm)及[模板键读取](feature-gaps/death-world-template-counter-20261108/4d48ce.asm)、[标志检查](feature-gaps/death-world-template-counter-20261108/4d48e2.asm)，五完整FDE共2163字节，见[SOURCE_PINS](feature-gaps/death-world-template-counter-20261108/SOURCE_PINS.json)。

- 5d78e4按键访问world+B08。找到返回entry+04；未找到构造零值键值对交给插入器并返回0。它不是纯只读查找，缺项可能产生条目。5d79d0只在键已存在时写entry+04为传入计数，并把entry+08更新为global+1C当前值；缺项不插入，不额外夹零。
- 已有[5b6bfe死亡体](feature-gaps/npc-death-action-world-order-20261108/5b6bfe.asm)到5b84c8后，仅4b9eee返回0且4d48e2(NPC,200000h)非零才进计数段。4d48e2真实读取NPC+1448与mask按位与判非零，不能把这条条件应用于全部死亡对象。
- 死亡段以NPC+74选world，NPC+1380为模板键，调用5d78e4；结果signed>0才减1并5d79d0写回。无论旧计数是否正，都在5b8593调用5a9398清200000h标志。读、减、写与清标志有精确次序；不应对已清标志对象再重复扣数，也不能将非正计数擅自写0冒充原行为。
- 对应生产边出现在9061b6：先用输入索引取得NPC，读取signed16的+D6交给9060e8；返回-1则退出，其他结果才设置200000h标志。随后4d48ce取得同一+1380模板键，按NPC+74取得world，读旧值、32位加1并写回。其后还有大量其他行为，不能把这段前缀当完整创建或成功world登记。
- 9061b6在NPC查找后本体直接解引用，没有本批新增的空指针保护；代码恢复应明确有效NPC前置，不能调用未知池索引。该生产器也不在此处检查标志原来是否已置位，因此不能据死亡清标志一侧推断任何重复生产调用都天然幂等。

差距结论：死亡涉及一个有真实生产来源的world按模板记录，计数与更新时间一起维护，而不是自由选择的NPC总数。上游配置9060e8、完整对象准入和掉落生成仍需独立恢复；本批不宣称掉落或Host怪物生命周期闭合。证据已共享技能路线，无原GS执行或运行代码修改。

## 124. 死亡掉落的配置持有、生成尝试、场景对象与归属写入（静态取证）

本批从第123节的死亡计数继续追到真正掉落路径，而非把计数减少当成掉落生成。固定原ELF的9个完整FDE、10733字节逐字核验；[来源及字节边界](feature-gaps/death-drop-generation-registration-20261108/SOURCE_PINS.json)。原GS未执行，基线仍为 b40e2c8。

- 配置生产：[5ad3f6](feature-gaps/death-drop-generation-registration-20261108/5ad3f6.asm)在5ad47f以模板ID调用5f816a，5adbb0把模板+E4写到NPC+1220；仅模板+94首字节非零时，5adbdc调用[5f6c76](feature-gaps/death-drop-generation-registration-20261108/5f6c76.asm)，把返回指针写到NPC+1218。空路径分支在这里没有写零，不能据此伪造重载清空。5f6c76拒绝空指针/空串，对复制后的路径调用f64d1c，再按 g_ItemDropRateBinTree 查询，已有项返回缓存指针；缺项调用[5f682c](feature-gaps/death-drop-generation-registration-20261108/5f682c.asm)，成功才插入，失败返回0。路径转换、INI虚方法和缓存容器仍需各自完整契约。
- 死亡入口5b6bfe中的5b80b8确实调用[4cbe3a](feature-gaps/death-drop-generation-registration-20261108/4cbe3a.asm)；这仍处于原死亡业务分支内，不是所有死亡无条件调用。到达4cc7ab后取NPC坐标，初始归属候选取函数第四参数；对应角色+178为正时经角色+5F28的53b5bc改选，返回0才回退原候选。再以所选ID解析角色。这里尚不能将53b5bc命名为已恢复的完整队伍分配算法。
- 4cc855从NPC+1220读低16位作为下界，高16位用算术右移作为signed上界；上界大于下界才调用f628c6(差值)并加下界，否则使用下界。仅NPC+1218非空才循环。每次都重新检查角色非空且[aaa0e8](feature-gaps/death-drop-generation-registration-20261108/aaa0e8.asm)(角色+6838)==0。该叶子返回1的精确条件是对象首DWORD非零且第二DWORD按unsigned大于0x2A30；本批不把该值擅自换算成现实秒数或任意防沉迷策略。
- 通过门才在4cc932调用[77a4dc](feature-gaps/death-drop-generation-registration-20261108/77a4dc.asm)，传同一NPC world索引+74、坐标、配置指针及所选归属ID。其先调用[77a1fc](feature-gaps/death-drop-generation-registration-20261108/77a1fc.asm)(归属ID,配置,0)。配置为空或角色查找失败返回-1；从配置+8取得随机范围，按配置+28的16字节条目遍历累计+0C权重，候选条件为signed随机值落在累计半开区间。遍历无命中也返回-1，不保证每次尝试生成一个物品。其后779c3a及物品属性处理是实质依赖，不能用一个自增ID替代。
- 只有77a1fc返回signed正数，77a4dc才调用[77aa3e](feature-gaps/death-drop-generation-registration-20261108/77aa3e.asm)。该函数依次调用world的6ddc12调整坐标、6d9ade产生位置结构、7b36fa产生物品描述，再查询真实物品；非空时以物品+560和这些结构调用 g_ObjSet 的7b1ef6。局部对象索引初值为-1，最终仍为-1则返回0。成功路径按对象步长F4定位，并调用[7ab980](feature-gaps/death-drop-generation-registration-20261108/7ab980.asm)写归属后返回对象索引。7b1ef6内真正区域登记、通知及池分配未由这个调用点单独证明。
- 7ab980精确写对象+70=传入归属ID；ID非负则+74=0x10E，否则+74=0。本批不将0x10E解释成秒，也不将ID=0等同无主。77a4dc仅在77aa3e返回0时调用779e18(新物品索引,0)尝试清理，非零才走日志。77aa3e允许返回对象索引0与外层把0当失败这一原始边界必须保留，不能预先“修正”为统一bool。779e18的既有证据包含可能保留的条件，故不能把失败清理调用说成物品必定已删除。

差距结论：已找到可复核的“模板配置→死亡分支→有条件随机生成→对象创建调用→归属字段→失败清理调用”真实链，区别于第十三批的客户端拾取结构。完整掉落仍缺前置分支、真实资源装载、779c3a物品生成、7b1ef6区域登记与实际客户端通知等依赖；不宣称Host已恢复原版掉落，也不触碰冻结NPC注册/追击入口。此批只提交来源证据与差距说明，并同步技能路线。

## 125. 掉落内部物品池、对象提交、通知与区域占用顺序（静态取证）

继续展开第124节的779c3a与7b1ef6，固定9个完整FDE、3955字节：[来源边界](feature-gaps/drop-pool-region-internals-20261108/SOURCE_PINS.json)。这不是新增玩法实现；仅核实真实原版先后关系，未运行原GS。

- [779c3a](feature-gaps/drop-pool-region-internals-20261108/779c3a.asm)先调用[785470](feature-gaps/drop-pool-region-internals-20261108/785470.asm)取得物品索引与指针，索引0直接返回0。785470内部通过78623e取得索引，非零时从manager首指针的指针数组按index×8取对象，零时将输出指针置空。它不是按F4步长取场景对象，两个池不可混同。
- 779c3a成功路径先构造临时记录74ab04，再77aea6填充；仅第二参数为0时覆盖临时记录+70，第四参数signed正值才写+74低WORD。随后先备份实际物品+5C0，经7842d4复制临时记录到物品，再784290恢复该成员；之后74f288写关联索引、77ae74及74c886更新，4b9f1c(value1)非零还调用74c96e。正常路径最后销毁临时记录并返回索引。77aea6真实属性生成、复制及相关子对象仍未完整展开，不能用清零结构体或模板浅拷贝代替。
- [7b2102](feature-gaps/drop-pool-region-internals-20261108/7b2102.asm)在真正对象分配前验证world索引signed非负且小于g_GlobalValue首DWORD，region索引signed非负；7b9cb0取得模板后首DWORD为0则返回-1。再[7b333a](feature-gaps/drop-pool-region-internals-20261108/7b333a.asm)调用对象manager+18的f61386(0)，这里只取候选索引，返回signed<=0仍失败。成功后按F4步长填对象，并在末尾7b2442之后才调用f611be提交索引。不能把候选分配视为已经完成登记。
- 因上述signed正索引门，第124节仅在外层看到的“索引0可能与失败标识冲突”现在已收窄：这条经过7b2102的成功路径不会返回0，无需对原代码自行补一个不同失败规范。对象+70在构造时为-1、+74为0，归属写入要等外层77aa3e的7ab980；该时点晚于以下构造通知和区域追加。
- [7b1ef6](feature-gaps/drop-pool-region-internals-20261108/7b1ef6.asm)在7b2102成功后，以[7b34fa](feature-gaps/drop-pool-region-internals-20261108/7b34fa.asm)取得递增前manager+10的DWORD（先wrap32递增再返回旧值），交给7aab90；再设置字段和可选名字。明确先在7b20b9调用[7b2544](feature-gaps/drop-pool-region-internals-20261108/7b2544.asm)，然后在7b20f3调用[6cf32a](feature-gaps/drop-pool-region-internals-20261108/6cf32a.asm)。不能把通知与区域追加倒置为自定事务，也不能因通知未实际送达就推断区域不会追加。
- 7b2544从对象+68找真实物品，缺项立即返回；有物品则构造首字节0x2C的消息，在7b2987交给当前region的6d1478，然后遍历该region+128的8个相邻索引，跳过-1，逐个再次6d1478。这里只证明生产和分派调用，既有实际发送回调、接收者筛选仍适用，未证明客户端显示成功。
- 6cf32a先分配28字节节点、4f24a4构造、节点+18写对象索引，然后4d4810追加region+68链表。接着才检查对象+1C/+20两个格坐标signed非负；满足时6cfab6(region,x,y,mode1,value0)。依据既有[占用叶函数](feature-gaps/region-occupancy-producers-20261108/6cfab6.asm)，这是1370平面中心占用，不是NPC1170或飞弹相关1570平面。这里没有重复登记检查，负坐标也已追加链表而只跳过后续占用更新。
- 对象+88signed正时，再调用[6d1f42](feature-gaps/drop-pool-region-internals-20261108/6d1f42.asm)(region,x,y,value)。该叶子仅接受x=0..15、y=0..31、value=0..5，成功写DWORD到region+170+4×(x×32+y)，值为value+16；否则返回0。上层没有因该返回0回滚节点或1370占用。这里不能套用NPC运动的全局原子回滚假设。

差距结论：物品对象与场景对象使用不同池/生命周期，当前已核实“物品生成依赖→对象模板/索引提交→2C通知分派→区域节点→1370及可选170更新→外层归属写入”的顺序。原实际模板/属性生成、对象重置与区域移除的配套更新仍待恢复；基线 b40e2c8 未因此获得完整掉落，未改动冻结注册、追击或任何运行代码。证据已共享技能路线。

## 126. 掉落属性生成的双模板、公共字段与局部随机状态（静态取证）

第125节779c3a的77aea6不是单次模板拷贝。本批固定[完整77aea6](feature-gaps/drop-property-template-rng-20261108/77aea6.asm)及两个模板查询、局部属性生成和RNG存取的7个完整FDE，共5474字节：[逐字核验](feature-gaps/drop-property-template-rng-20261108/SOURCE_PINS.json)。下述只解释已核实片段，不将未展开的类别分支当作实现完成。

- [78c5c2](feature-gaps/drop-property-template-rng-20261108/78c5c2.asm)以两个低8位和一个低16位组键。低8位组合(2,14)或(1,6)强制第三段为1，否则保留输入低16位。查询manager首map，找到返回entry+4；缺项返回manager+60的真实fallback，不是null，也不能擅自把该fallback假设为零表。
- [78c678](feature-gaps/drop-property-template-rng-20261108/78c678.asm)使用相同键规则，但查manager+30的另一map，缺项确实返回null。基表与附表不能合并成“找不到就统一拒绝/统一空表”。77aea6先复制基表0x114字节到局部，再取得附表指针，之后才74ad5a重置目标记录。查询参数截断与后续按完整signed参数分支是不同步骤，不能全程提前把输入截成同一种类型。
- 公共部分按低8/8/16位调用74cf32、74cf68、74cf9e；74cfd6接收局部基表；time(NULL)低DWORD传74d12c。基表+20交给4b306a后，其返回值写目标+560，正是第124节用于场景对象模板选择的来源。因此该字段并非直接取Genre/Detail或任意固定掉落外观ID。
- 77b1c2检测第五参数：非零直接写目标+570，零则调用f628c6(0xFFFFFFFF)取值写入+570。第125节779c3a调用这里时第五参数为0，故实际生成会消耗该全局RNG状态。之后77b237按原始第二参数分别进入0/1/2三类分支，其他值直接退出，不等于每类共用相同属性生成。
- [77c10e](feature-gaps/drop-property-template-rng-20261108/77c10e.asm)是部分分支的后续调用，例如77bfdf传目标+570及目标指针；不能把它说成每个物品必经。空目标直接返回；非空先保存全局状态，再检查74d2f2，失败也走正常尾恢复。通过时重新查询并复制基表0x114字节，设置RNG状态为输入seed。基表+B4、+B8分别拆低16/高16无符号界值，上界不大于下界就归到下界；分别以f628c6(上界-下界)+下界写目标+78、+80，最后恢复先前保存的状态。此为普通返回路径的明确恢复，不额外推断异常安全或跨线程隔离。
- [f62943](feature-gaps/drop-property-template-rng-20261108/f62943.asm)读取地址1E9CDA0的DWORD，[f628b4](feature-gaps/drop-property-template-rng-20261108/f628b4.asm)写同一DWORD。[f628c6](feature-gaps/drop-property-template-rng-20261108/f628c6.asm)输入0直接返回0且不推进状态；非零按32位更新state=state×0xF25+0x7385，再以unsigned除法返回state%range。因此上述相等界值不消耗临时序列，range=0xFFFFFFFF亦不是signed负范围错误。局部生成正常结束恢复原状态，但77aea6此前获取+570种子的消耗仍然存在。

差距结论：掉落属性恢复需要双模板真实持有者、fallback初值、模板名称到对象模板的查询、原时间/随机状态以及按类别的后续生成，不能用静态基础属性预览或一个随机数壳替代。此次把真实+560外观来源和+570种子/局部恢复边界定位出来；其余77c27e/77c9da等类别callee及表装载仍待核实，基线 b40e2c8 未新增可玩掉落。未执行原GS或修改冻结入口，证据已共享技能路线。

## 127. 掉落类别属性的准入、分支与不可省略随机调用（静态取证）

继续第126节，固定[77c27e](feature-gaps/drop-category-generation-gates-20261108/77c27e.asm)、其[77c6ee](feature-gaps/drop-category-generation-gates-20261108/77c6ee.asm)数值依赖、特殊类别[77c9da](feature-gaps/drop-category-generation-gates-20261108/77c9da.asm)以及6个读取/准入叶函数的完整FDE，共3747字节：[核验清单](feature-gaps/drop-category-generation-gates-20261108/SOURCE_PINS.json)。完整函数体已保存供后续实现，本文不将未逐项解释的数值分支称为已恢复。

- [74cf50](feature-gaps/drop-category-generation-gates-20261108/74cf50.asm)和[74cf86](feature-gaps/drop-category-generation-gates-20261108/74cf86.asm)分别读取物品+62C、+62D无符号BYTE，即这里的Genre/Detail。77c27e空对象直接返回，非空先保存全局RNG状态；Genre=0才进入普通类别处理，否则走74d2f2门，通过后调用第126节77c10e，再恢复外层状态。
- Genre0、Detail107或112首先交给77c9da并直接到恢复尾，不走下面普通分支。其余依次检查[74d1fe](feature-gaps/drop-category-generation-gates-20261108/74d1fe.asm)（Genre0且Detail113..117）、[74d250](feature-gaps/drop-category-generation-gates-20261108/74d250.asm)（Genre0且Detail119..121）、[7552b2](feature-gaps/drop-category-generation-gates-20261108/7552b2.asm)（Genre0且Detail122）；任一为真直接到恢复尾。这些物品不能套用普通装备随机属性公式。非Genre0后置的[74d2f2](feature-gaps/drop-category-generation-gates-20261108/74d2f2.asm)还依赖74d2a2及Particular0..99，不等于无条件成功。
- 普通分支重新查询0x114字节基表并设置输入seed。基表+B0写目标+70，仅当该值为-1才改为Rand(5)+1。基表+B4经signed除20得到q，77c450调用Rand(wrap32(2q+1))；但其返回EAX在77c455立即被原基表+B4覆盖，最终只把原值低WORD写目标+8A。该调用确实存在且推进临时RNG，不能为了“优化未使用结果”删除，否则后面随机属性序列改变。
- Detail<=14时，从基表+BC、+C0分别拆算术右移的高16位和掩码低16位。每个非零半段才传77c6ee做变换；低半结果signed大于高半结果时下调到高半，最后以32位左移加法组合，依次写目标+7C、+80。这里既非直接复制原packed范围，也不是简单取两个均匀随机端点；77c6ee完整体已固定，但它的时点/类别门和细分算法须继续保留，不能用泛化rand(min,max)代替。
- 随后只有Detail100..122或152..154范围继续另一段；之前被准入挡住的类别不会因这个范围检查重新进入。该段以基表+B8低16位及signed高16位分别求q=截零除20，再算wrap32(base-q+Rand(2q+1))写目标+7C、+80。这里与<=14分支的packed写入是不同结构语义，不得因为字段偏移相同便合并公式。
- 77c9da自身也验证非空、Genre0、Detail107/112；通过后查基表、保存RNG、设置seed，正常尾77cfb2恢复状态。其1513字节完整体可用于下一批特殊类别实现，尚不能将其内分组字段与普通分支等同。77c27e所有已到达的正常退出均经77c6d8恢复原状态，空对象路径除外；此证据不推断异常安全或现场并发所有权。

差距结论：原类别门、字段解释和随机消耗顺序是落地属性生成的必要契约，当前基础属性展示与静态表引用不足以替代。世界登记的实际先后关系仍按第125节执行，不因本批字段取证变成可玩掉落；物品类别数据及77c6ee/77c9da详细业务语义仍待验证接入。基线 b40e2c8 未改动运行代码，已向技能线共享关键随机调用和准入边界。

## 128. 属性浮动由物品生成时间选择，五档权重并非统一百分比（静态取证）

第127节77c6ee的数值分支已进一步固定：复核既有完整747字节函数，新增两个完整时间字段叶子46字节，并从同一ELF的PT_LOAD映射提取84字节数据。[来源、解码值和100个显式票号检查](feature-gaps/drop-property-time-bands-20261108/SOURCE_PINS.json)；未执行原GS或其RNG，也不把票号枚举说成现场统计。

- [74d12c](feature-gaps/drop-property-time-bands-20261108/74d12c.asm)写物品+628的DWORD，[74d146](feature-gaps/drop-property-time-bands-20261108/74d146.asm)读同字段。结合第126节77aea6中的time(NULL)低DWORD写入，77c6ee的0x52221300比较是生成时间条件，而不是等级/品质阈值；对应Unix时间为2013-08-31 16:00:00 UTC。比较为unsigned：严格大于走新分支，等于及以下走旧分支。不得把当前电脑时间拿来重算已有物品应走哪一路。
- 空物品或Detail>14直接返回输入经double转换后的整数，不抽随机。其余新分支使用[原始60字节表](feature-gaps/drop-property-time-bands-20261108/weighted-bands.bin)，5行依次为(weight,low,high)：(50,-10,0)、(35,0,4)、(10,4,7)、(4,7,9)、(1,9,10)。累加权重100后取Rand(100)+1，按累计量<票号<=累计量+权重选择。枚举1..100的票号分别落50/35/10/4/1次；仅证明这个固定表与选择边界，不证明真实抽样频率或全部输入有效性。
- [原始24字节浮点常量](feature-gaps/drop-property-time-bands-20261108/double-constants.bin)按little-endian binary64为2.0、100.0、-100.0。选定区间后按原顺序算mid=(low+high)/2、half=(high-low)/2；输入x先更新为y=x+x×mid/100。然后用截零整数转换(2×y×half/100)+1作为随机范围，结果按“Rand值+y×half/(-100)+y”的浮点顺序计算，最后cvttsd2si返回。随机宽度依据调整后的y，不是原x，亦不能把此顺序改写成任意等价实数公式后忽略binary64舍入。
- 旧时间分支是x-trunc(x/20)+Rand(trunc(wrap32(2×x)/20)+1)，含32位运算和unsigned RNG范围。加法结果还经32位零扩展转double再cvttsd2si；负值/越界转换不能直接等同一般语言的signed cast，NEW有限实现若限制域必须说明。该旧公式亦不能写成2×trunc(x/20)后再加1，整数截断位置不同。
- 77c6ee本身不保存恢复RNG，恢复属于第127节77c27e外层；其正常调用顺序、此前那个结果未使用的随机调用仍必须保留。新分支包含选档与档内抽值两次调用，旧分支为一次，直接返回路径为零次。

差距结论：真实掉落属性依赖物品自身时间与原常量表，不能统一替换成当前时间的随机百分比。此批提供可直接用于受限恢复的精确数据与边界，但未实现类别属性持有者、完整掉落生成或世界登记。后续应保留同一RNG owner和原始字段，世界通知/登记顺序仍遵守第125节，证据已同步技能路线。

## 129. 场景对象迁移消息与掉落区域链不能套用飞弹规则（静态取证）

本批聚焦第125节区域登记后可用于生命周期集成的消息消费边界，新增两个完整FDE、370字节；另重新逐字核验既有分派/追加/移除3个完整FDE、1317字节：[核验清单](feature-gaps/object-region-migration-message-20261108/SOURCE_PINS.json)。未运行原GS。

- 既有[6dcf58](feature-gaps/missile-release-20261108/6dcf58.asm)的消息+18值0x7D2分支，在6dd097..6dd0b5依次将+1C、+20、+24作为旧region、新region、场景对象索引传给[6dd280](feature-gaps/object-region-migration-message-20261108/6dd280.asm)。该分支没有类似NPC删除3E9的身份序号比较；不能把另一个消息的GUID检查平移进来冒充原行为。7D1走对象删除、FA1走飞弹释放，与7D2不同。
- 6dd280优先判断新region是否精确等于-1：若是，按对象+14的world索引查原world，再按输入旧region调用6cf4fc删除。它不是用当前this world；也没有先验证旧region不是-1，所以双-1输入不能被当作原版保证安全的无操作。
- 新region非-1、旧region恰为-1时，才按当前this world的region数组调用6cf32a追加。这里沿用第125节完整追加副作用：新链节点、1370占用及条件170写入。函数没有将新region的其他负值自动规范成-1，也不在这里做索引上界校验。
- 两端均非-1时，先在当前world的旧region调用[6d1bc0](feature-gaps/object-region-migration-message-20261108/6d1bc0.asm)。该函数遍历region+68链，按节点+18对象索引返回第一个匹配节点；不存在返回null，不创建节点，不检查重复项。找到才4f2344 unlink原节点，随后4d4810追加同一个节点到新region+68尾部；找不到直接返回。
- 双有效分支没有调用6cf4fc/6cf32a，因此不会顺便执行1370/170占用变化，也不重建节点或调用析构。旧新region相同时仍然执行unlink和尾追加，没有same-region提前返回。6dd280自身不修改对象+14/+18或格坐标，亦无2C/2F通知构造、物品池释放或归属写入；相关字段生产/更新需要上游实际消息生产证据。
- 这与飞弹6dd394的成员计数和FA1异常处理契约不同。若NEW有限owner为安全而要求规范索引、唯一成员或同world，这属于明确新增前置，不能说原函数自带了这些防护；也不能用“remove+add必定等价迁移”替换双有效分支，因为这会额外触发原路径没有执行的占用更新。

差距结论：已查明场景对象区域迁移真实消费者及独立于飞弹的副作用边界，适合约束后续掉落/world持有者设计。7D2实际生产者、坐标字段写入时点和上游合法输入保证尚未证明；不将消费者可解释当作原迁移已经发生或完整拾取/掉落生命周期已闭合。基线 b40e2c8 未改运行代码，关键差异已同步技能路线。

## 130. 掉落场景对象的期限更新与真实7D1消息生产（静态取证）

第129节7D2生产者仍未知，本批不重复猜测，转而固定已找到的7D1实际生产链。新增两个完整FDE564字节及40字节switch表，重核既有region更新/消息分派两个完整FDE2781字节：[来源核验](feature-gaps/drop-expiry-message-production-20261108/SOURCE_PINS.json)。无原GS执行。

- 在既有6ce6a4到达对象链遍历后，6cec4e以当前节点+18索引定位F4步长对象，调用[7aae08](feature-gaps/drop-expiry-message-production-20261108/7aae08.asm)，然后沿此前保存的next继续。此前选定对象的7ab584调用是另一项操作，不能把7aae08误写成只更新那个被选对象；外层region准入仍适用，不推断每个对象固定每秒调用一次。
- 7aae08首先要求对象+0C signed>0，再以+08 kind选择分支。unsigned kind>9直接返回。原[10项switch数据](feature-gaps/drop-expiry-message-production-20261108/kind-switch.bin)明确kind2到7AAEA2、kind3到7AAF15；kind1/9各自处理+30/+38并调用7aabd8，不走以下删除消息；kind0/4/5/6/7/8在此无操作。因此不能把所有场景对象都装上同一掉落过期规则。
- kind2仅当归属+70 signed>0才以wrap32减1更新+74；新值signed<=0时将+74设0、+70设-1。kind3则+70 signed>=0即进入同样递减，ID0的行为与kind2不同。该区别与第124节7ab980接受非负归属ID的写入契约相连，不能统一把owner0解释成无主。
- 两个分支随后独立将+34以wrap32减1；新值signed<=0时调用[7ab9fa](feature-gaps/drop-expiry-message-production-20261108/7ab9fa.asm)(object,0)，而非就地删除对象、解绑region或回收物品池。+74归属期限与+34对象寿命是两个计数，不是同一倒计时，更没有在此以真实秒数进行比较。
- 7ab9fa先调用既有7ab79a，转交传入参数构造移除通知；之后才读取对象+0C索引及+14所属world，通过world数组步长C70定位其+38消息队列，调用6d85f4(command=7D1,arg1=对象索引,arg2=0,arg3=0)。这是真实生产入口，不是看到consumer后自造消息。此函数不直接改变+0C/+34，也无“已排队”标记检查；正常重复进入是否发生由外部调度/消费决定，不能凭本函数保证去重。
- 消费端沿既有队列取出与6dcf58分派：7D1根据索引取得对象，只有首DWORD==-1时跳过，否则调用7b3520(index,1)。后者仍先7ab79a再区域删除/重置/池回收，因此源码上生产通知与消费通知是两处调用；不能未经进一步证明就把一处优化掉，也不能把两次调用等同客户端必定收到两包。原发送回调与接收过滤仍是独立边界。

差距结论：已将“实际region对象更新→按kind更新归属/寿命→7D1排队→原消费者移除”连到可复核的生产点，避免用NEW即时删除替代原时序。真实模板到kind/初始寿命映射、完整物品关联回收与接收显示尚未因此全部恢复，7D2上游亦仍待查证。基线 b40e2c8 未改运行代码，证据已共享技能路线。

## 131. 掉落模板到对象kind及初始寿命的真实映射（静态取证）

为衔接第125节创建与第130节过期消费，本批固定[7b9cb0](feature-gaps/drop-template-kind-lifetime-20261108/7b9cb0.asm)及两个迭代器叶子，共3个完整FDE、481字节；重核既有7b2102/7aae08共1287字节，并提取原44字节kind表：[来源核验](feature-gaps/drop-template-kind-lifetime-20261108/SOURCE_PINS.json)。无原GS执行，无运行代码修改。

- 7b9cb0的返回是调用者提供的0x78字节结构，不是返回原记录指针。其查找结果与end迭代器通过[7bfdee](feature-gaps/drop-template-kind-lifetime-20261108/7bfdee.asm)比较；不相等时由[7bfe10](feature-gaps/drop-template-kind-lifetime-20261108/7bfe10.asm)取得节点+20的键值对地址，再从键值对+4连续复制0x78字节。相等分支先memset临时0x78字节为0，再完整复制到输出。此处缺项返回零结构，不是其他NPC/物品模板manager的fallback记录；不要跨manager套用缺项策略。树查找/构建及原配置加载不在本批恢复范围。
- 既有7b2102在7b2174读取这个输出首DWORD，只检查是否为0。0返回-1，不分配场景对象索引；非零才继续。随后7b224a将同一DWORD原样写对象+34，正是第130节按kind2/3递减的寿命字段。这里不是signed>0校验，负数也通过此处的非零门；不能擅自解释为所有模板都提供正寿命。
- 对象+08的kind不是模板+04的直接数值复制。7b21d3起把模板+04与g_dwObjKindNum逐项DWORD相等比较，索引0..10含两端；首次相等取其索引，全部不等则强制索引0，7b222d才写入对象+08。因此模板中的编码与运行kind是两层表示，未知编码也不是构造失败。
- 符号表将g_dwObjKindNum定位到VA 1E966C0，大小2C，GOT 1E8A538与调用点相符；[原44字节](feature-gaps/drop-template-kind-lifetime-20261108/kind-values.bin)按little-endian DWORD读取。第2项（索引2）原字节为ASCII Item，第3项为Mone，分别映射运行kind2和3，与第130节两种归属倒计时门相连。这里仅记录四字节编码，不把截断名称扩展成未经取证的完整配置枚举。
- 表中确有索引10，构造查找接受它，但7aae08的unsigned kind>9门会直接返回。因此不能把“kind表包含11项”当作期限更新switch也有11种分支。未知编码回0亦进入该更新函数的无操作分支，不能给所有新构造对象统一套用寿命递减。
- 同一构造还从模板+24写对象+88，后续第125节6cf32a仅当对象+88>0才尝试170平面写入。归属+70/+74仍先初始化为-1/0；第124节77aa3e的7ab980归属赋值发生在外层世界通知/区域登记之后，不能把模板寿命+34拿来替代归属期限+74。

差距结论：模板返回记录、编码查表、初始寿命与真实过期消息链已有可复核连接，可据此设计显式原记录输入的有限世界对象owner。真实对象模板文件的字段装载、实际某个掉落的模板选取及完整拾取/物品回收仍未全部闭合；静态编码Item/Mone也不证明当前Host已生成或消费了这些原对象。基线 b40e2c8 未改运行行为，证据已同步技能路线。

## 132. 场景掉落移除不保证关联物品已经归池（静态取证）

承接第130节7D1消息消费，本批固定4个完整FDE、1647字节：[来源核验](feature-gaps/drop-item-release-boundary-20261108/SOURCE_PINS.json)。重点区分场景对象索引与关联物品索引的生命周期，不运行原GS。

- 既有7b3520在通知、条件region移除之后，将第二参数传给[7aa9da](feature-gaps/drop-item-release-boundary-20261108/7aa9da.asm)，然后才回收场景对象索引。7D1传入1。7aa9da先把对象首DWORD设-1、kind设0、对象索引+0C设0、world/region设-1并清坐标/寿命等字段，再调用[7b1ae0](feature-gaps/drop-item-release-boundary-20261108/7b1ae0.asm)重置+90处8个DWORD，其中第二个为5，其余为0。不能将其替换为整个对象无差别memset。
- 只有调用参数非0且对象+68 signed>0时，7aa9da才调用[779e18](feature-gaps/drop-item-release-boundary-20261108/779e18.asm)(关联物品索引,0)。调用后不检查返回结果，继续将+68/+6C清0、归属+70设-1/+74清0，并执行其他字段与容器重置。参数0只是跳过这次物品处理，不是跳过全部场景对象重置；+68为0或负数亦不调用。
- 779e18先按物品索引查global+12A9F8，缺失直接返回。存在时先遍历主物品+5C0关联链：以节点+18查关联物品，并在处理关联物品之前读取next。缺失关联项跳过；存在项按+588、+590及标记门执行外部调用，然后条件ab664e、74ad5a重置、785520索引回收。主物品的判定在该遍历之后，不能先检查主物品就假设关联处理从未发生。
- 主物品+588非空时，用该对象+178查global+12A9E8。若查得NPC，77a05f读取其坐标，随后77a0aa写日志，77a0af直接跳函数尾返回。此分支不进入后续主物品74ad5a和785520；若+588为空或NPC查找失败，才继续。因而“调用779e18”不能等同“主物品已经回收”，更不能从场景对象随后清+68推断主物品仍被它拥有。此批仅固定条件和控制流，不臆测这个外部关联为何存在。
- 继续路径中，+590非空、传入mode精确为0且4b9f1c对0x200/0x100均非0时，调用6507b6。随后Genre==0、Detail在0..14且物品+A4 signed>0才调用ab664e；再74ad5a、785520。关联项也有这些条件，但其+588路径调用763654，与主物品的日志后返回路径不同，不能统一成同一回调。外部调用内部副作用尚未因此恢复。
- [785520](feature-gaps/drop-item-release-boundary-20261108/785520.asm)也不是任意索引直接free：要求signed索引>0且小于manager+08；按manager+0C做除法/余数定位+18分块结构，再要求f6132e返回非0才调用f6108e。随后4a2734返回0才使manager+14加1，成功路径返回1，其他门返回0。这里未检查分块除数为0，安全有限实现必须显式限制有效manager状态；亦不能把场景对象F4数组直接当作这个物品池。

差距结论：已证明世界对象删除、关联物品业务清理、物品索引归池是不同阶段，且存在主物品未回收而场景对象继续重置的真实路径。可落地的有限实现必须保持这些顺序并明确限制外部关联域，不能无条件宣称“过期删除清理所有物品”。关联链生产者、库存回调和完整拾取转移仍待查证；基线 b40e2c8 未改运行行为，关键边界已共享技能线。

## 133. 效果等级规则的原始skill_mutex配置已取得（原资源取证）

配合技能路线对695效果登记manager+98生产者6c3228的调查，本批固定原始[skill_mutex.ini字节](feature-gaps/skill-mutex-original-source-20261108/skill_mutex.original.ini)及[来源与分组清单](feature-gaps/skill-mutex-original-source-20261108/SOURCE_PINS.json)。来源为balbalbal-tech/gs固定提交5988037fa7f800370581c30c23d3b12a37655a9c的settings/skill/skill_mutex.ini，1495字节，Git blob 8177452fc02c62eae236d09651d10861a7eb377c；按Git blob封装重新计算SHA1吻合，另固定SHA256。原字节与行结束符保持不变，未替换为NEW示例配置。

- 原文件有三个不同section：SkillStateMutex共32组，SkillCDShare共24组，BuffLevelRules仅1组。各section的SkillSet编号分别从0连续开始；合计57个键，不能把不同section同名SkillSet键合并为同一map。
- BuffLevelRules唯一条目精确为SkillSet0=80,81,83,85,86,87。这是六个配置ID组成的一组，不是六组规则，也不是效果属性编号172/173。原文件本身没有声明这六项在运行manager中已经成功加载或通过技能存在性检查。
- SkillStateMutex的SkillSet19和SkillSet27均为357,359,362，是两个不同键下的重复内容。原资源审计保留两组，不在取证时自行去重；加载后怎样覆盖或累积需要真实生产者控制流，不能由文本列表推断。
- SkillStateMutex与SkillCDShare的组内容并不等同。例如两者SkillSet4分别为401,975及401,975,1426；第9组分别为407,992及428,992,1438。不得将互斥规则复制作为冷却共享规则，亦不能因文件名含mutex就把整个文件都当互斥表。
- 此批清单仅对明确的ASCII分组和十进制列表做静态检查，不模拟原INI读取器、manager+98插入或receiver执行。技能路线正独立核验6c3228的逐组准入和终止条件；真正加载必须保持该条件，不能仅因文件存在就把这些组视为已生效。特别不能用现有技能查询函数的猜测性名称替代其实际返回语义。

差距结论：真实历史配置已经取得，可用于下一步“原配置→准入→持有规则比较”的来源回归，避免继续使用合成BuffLevelRules输入。但完整原GS启动、NPC持有效果登记和最终伤害并未由这份源资源恢复。基线 b40e2c8 未改运行行为，原文件路径、blob及准确列表已交给技能路线，避免重复下载和提取。

## 134. 效果登记查询键来自SubSkill映射，不能假定695返回0（静态取证）

针对技能路线下一接入缺口，本批固定[6166da](feature-gaps/skill-subskill-key-producer-20261108/6166da.asm)与[6cabd4](feature-gaps/skill-subskill-key-producer-20261108/6cabd4.asm)两个完整FDE共206字节，重核既有6bed0e完整5169字节，并核对本地原skills.txt与固定gs树的Git blob：[来源及695行投影](feature-gaps/skill-subskill-key-producer-20261108/SOURCE_PINS.json)。仅静态取证，不执行原GS。

- 6166da查技能manager+168，以传入ID为键；查到返回键值对+4的DWORD，缺项返回0。它不是直接读技能Type，也不是固定family编号计算。第71批60b4ae以该返回值非零则采用、零则回退效果+18原ID进行规则查询；两条来源必须区分。
- 真正写入点在既有6bed0e。6bf505对当前主ID查+168，缺项时6bf543取得项并写主ID自身，已有项不在这一步覆盖。6bf550起读取SubSkill1ID与SubSkill2ID，默认0。对应原字符串地址13C1E45、13C1E51已从PT_LOAD映射固定，不能把列号凭当前文件布局猜入原代码。
- 对每个非零子ID，6bf686/6bf7a6分别检查+168：缺项，或当前映射值等于该子ID自身，才改写为当前主ID；已有不同于自身的映射保留。两个子字段按1后2处理。这不是递归寻找最终祖先，也不是无条件最后一行覆盖，因此顺序与此前manager状态都影响结果。子ID在此仅检查非0，不能把主行ID范围校验擅自套到子ID写入门。
- NextSkillID与FollowingSkillID虽也从同一行读取，但6bf8b8以后操作的是manager+198，不是+168。不能把后续技能696因为出现在695的NextSkillID就自动当作6166da映射的父/子关系。
- 原skills.txt为470245字节，Git blob 965d2b04a914b5aa486dfa7ddb920beb4487b56d，与gs固定提交5988037的settings/skill/skills.txt一致。唯一695行Name为万剑归宗、Type为1、两个SubSkill字段为空、NextSkillID为696；对该原文件全部行检查，没有SubSkill1ID或SubSkill2ID等于695的记录。这是原文件字段事实，不是当前Host技能对象状态。
- 因此，在加载已到达695行、开始时不存在外部预置的不同映射、且仅采用上述原文件生产者的限定条件下，+168的695项为695，而不是0。这个条件性结论不证明整份文件已成功装载、全部行均准入或没有其他运行写入者。结合第133节，695也不在BuffLevelRules的六个原配置键中；仍必须按真实wrapper使用最终查询键，不能用猜测的family0简化完整登记流程。

差距结论：真实字段生产者与查询消费者已有可复核对应，技能路线可据此恢复明确原来源域的映射，再接等级规则。完整manager初始化、其他写入路径、实际持有效果及receiver伤害不因此闭合。基线 b40e2c8 未改运行行为，关键地址、原blob和695限定结论已共享技能线。

## 135. DC标记效果的登记前容量门不是直接删除队首（静态取证）

本批固定[60b3c6](feature-gaps/effect-dc-capacity-removal-20261108/60b3c6.asm)及[60ca00](feature-gaps/effect-dc-capacity-removal-20261108/60ca00.asm)两个完整FDE、386字节：[来源核验](feature-gaps/effect-dc-capacity-removal-20261108/SOURCE_PINS.json)。用于补第71批60b4ae前置和第118批关联删除的衔接，不修改运行代码，不执行原GS。

- 60b4ae已通过等级规则拒绝门后，只有新效果byte+DC非零才调用60b3c6。传入的是6166da的原返回值，不是为manager+98查询而形成的“非零映射否则原ID”回退键。缺映射时这个参数可以为0，不能自动补成原ID。
- 60b3c6第一遍遍历owner+A98，仅对byte+DC非零项调用6166da(existing+18)。只要返回值等于传入值，函数立即结束，不执行任何容量删除；比较允许0相等，因此两个缺映射的结果也可触发提前返回。这里没有比较期限、level或效果+36是否已执行。
- 没有遇到相等映射才统计全部DC非零项。计数signed<=3直接结束；大于3时重新从链头遍历，找到第一个DC非零项，以其+18 ID调用60b5cc一次，随后立即结束。阈值针对登记前已有内容，而非新效果已加入后的总数；本函数不排序期限，也不循环删到剩余3项，不检查60b5cc是否成功。
- 这一次调用不是把已选节点直接unlink。既有60b5cc先在同一+A98容器调用60ca00按ID查找；后者先调用5ffb94(owner+A90)，再遍历，跳过ID==0或byte+37非零项，返回第一个ID匹配项，找不到返回null。即使5ffb94返回值在该函数后续未使用，原调用也不能未经证明就删掉。
- 因而60b3c6选到的第一个DC项若ID为0，60ca00不会返回它；若该项+37非零，可能改为找到后面相同ID、+37为0的项。60b3c6的计数与选项不检查+37，而删除入口的初查检查它，两者谓词不同，不能在NEW实现中合成一个“选中就必删”的操作。
- 60b5cc查到后先保存该项+1C，再调用既有60ca9a(owner,ID,A98)执行实际关联清理/撤销/移除，并根据结果继续NPC及规则回调；不是单纯删除这一个指针。第118批已经固定这些外部边界，本批不把它们省略成普通列表remove。容量处理返回后，60b4ae仍继续60b7d0登记，不以容量删除失败为统一拒绝门。

差距结论：有限效果owner若接入此路径，必须区分计数、同映射提前退出、一次按ID删除请求和随后登记四个阶段，并保留关联回调依赖。只能在明确安全域内恢复，不应把原版描述为“最多四个buff、满了必删最老一个”。695是否经过DC门仍取决于实际效果字段生产，不能由该函数存在就判定它会淘汰已有效果。证据已与技能路线共享，基线 b40e2c8 的实际运行接入未因此完成。

## 136. DC容量标记依赖独立技能白名单，不等于等级规则（原资源与静态取证）

配合技能路线接入第135节容量门，本批固定[6c3b52装载函数](feature-gaps/effect-dc-whitelist-source-20261108/6c3b52.asm)与[6c3cc8查询函数](feature-gaps/effect-dc-whitelist-source-20261108/6c3cc8.asm)，两个完整FDE共477字节；重新逐字核验70f3a4完整1019字节，并取得原[skill_theive_white_list.txt](feature-gaps/effect-dc-whitelist-source-20261108/skill_theive_white_list.original.txt)。[来源清单](feature-gaps/effect-dc-whitelist-source-20261108/SOURCE_PINS.json)固定gs提交5988037、blob 55716cb1b8f63470cf2f4771c231c9441ec1f7a6及5795原字节。原文件名中的theive拼写保持不变。

- 70f3a4先要求stack+30来源索引为正且4bb42e查到来源NPC，再于70f511读取该来源NPC的byte+D2，必须精确等于0x0C，才以原skill ID调用6166da，再把其原返回值交6c3cc8。查询为非0时70f55d将新效果byte+DC写1；不满足时此段跳过该写入，而不是在此显式写0。效果构造默认值仍是另一个前置，不能把本段判定当无条件赋值表达式。
- 6c3cc8查的是manager+1348中的键存在性，不是第133节BuffLevelRules的+98，也不是第134节SubSkill映射的+168。调用链先用+168映射，再用+1348查询，不能直接拿原skill ID套白名单，也不能把等级规则六键当容量标记白名单。
- 生产函数6c3b52通过f5a0d4(path,0,0)打开原路径\settings\skill\skill_theive_white_list.txt。打开失败时记录日志并返回0，未到达随后+1348容器操作；成功后调用6cad96处理该容器，再从第2行遍历至读取器返回行数。每行读取名为SkillID的整数列、默认0，随后调用6cad12插入。不依据读取返回值跳过该行，也没有此处的正数/技能存在性检查。容器内部具体实现与完整KTab路径转换仍须按既有证据恢复，不能用任意文本split替代原加载全域。
- 固定原资源只有SkillID单列；1070个物理行中含1行表头与1069个非空十进制数据行，数据ID互不重复。静态检查明确不含695。该检查只是原文件内容，不证明当前运行中的+1348已成功加载，更不证明旧容器状态或其他写入者不存在。
- 结合第134节明确限定的695→695映射投影，如果采用这份原白名单且相应装载和来源NPC前置都成立，695不命中此查询，不会由70f55d这一次写入设置DC。不能把这个限定结果扩展为“695永远DC=0”或“所有技能都不需要容量处理”，也不能省略其他技能的真实标记路径。

差距结论：容量标记的来源NPC字段、两级查询和独立原数据源已找到，可支持技能路线验证真实来源下是否进入容量门。仍未声称原GS启动、完整效果构造或当前Host登记链已闭合。此批不改运行代码，原表及关键证据已共享技能路线，避免把合成DC输入误报为真实695行为。

## 137. DC门使用来源NPC字段，且新效果构造有明确零初值（静态取证与更正）

本批新增[7359c0完整构造](feature-gaps/effect-source-npc-construction-20261108/7359c0.asm)222字节，并沿已逐字核验的70f3a4追踪局部指针来源：[来源核验](feature-gaps/effect-source-npc-construction-20261108/SOURCE_PINS.json)。同时修正第136节早先将+D2称为“输入规则字段”的错误：该字段属于实际查到的来源NPC。第136节已原位更正，避免继续引用错误归属；白名单原资源和函数地址不变。

- 70f4bc先把local e0设null；只有stack+30来源索引signed>0才通过global+12A9E8调用4bb42e。返回null直接跳70f564，完全不读+D2、不查询白名单。查到时先将该索引写新效果+28，再调用4b9eca取得身份值写效果+24；70f511使用同一local e0读取+D2。因此这不是规则对象、效果本身或目标NPC+D2，不能借用其他对象同偏移字段代替。
- 此来源查询与70f3d8最初按esi查到的目标NPC是两次不同查询；目标缺失会在分配前返回，来源缺失则跳过来源标记路径但继续后面的效果处理。不能合并成“任意NPC为空就拒绝整个效果”，也不能因目标存在就保证来源身份有效。
- 70f42c分配E0字节，紧接7359c0构造。构造先调用4b9cc6并设置KStateNode虚表，再清DWORD+18/+1C/+20/+24/+28/+2C/+38，清byte+30/+31/+34/+35/+36/+37/+DC；+32明确设0x14、+33设8，最后对+3C开始A0字节memset0。DC在735a7b独立清0，因此新构造对象不需要假设分配器返回零内存；也不能把整个构造简化成E0字节memset而丢掉虚表与非零字段。
- 70f3a4随后显式重置来源+28/+24，再按上述查找结果赋值。对于这个已构造的新对象，来源索引非正、来源缺失、来源NPC+D2不等于12或白名单不命中，都会使该段不执行DC=1写入而保留构造零值。这是这个具体创建路径的结论，不是任意既有/复用效果对象的通用默认。
- 第134/136节限定原表条件下695映射到695且不在白名单，可据此说明这个创建片段不会设置DC；但仍不能将来源NPC+D2==12解释成某个职业或怪物类别，亦不因此跳过后续注册、等级比较和持有效果副作用。实际来源NPC字段生产者和完整receiver调用参数还需各自证据。

差距结论：已修正字段所有者，补齐效果DC的真实构造初值与来源身份设置顺序，避免将合成规则字段喂入登记组件。已向技能路线明确发送更正及原始地址；未修改运行代码、冻结入口或原资源，完整695伤害/Host接入仍未宣称完成。

## 138. KStateNode虚槽8是析构释放，不包含效果撤销或持有链解绑（静态取证）

为支持技能路线组合60b4ae拒绝路径，本批固定3个完整FDE共156字节与32字节原虚表：[来源核验](feature-gaps/effect-state-node-deletion-20261108/SOURCE_PINS.json)。仅静态读取，未执行原GS或内存释放器。

- 动态符号_ZTV10KStateNode定位到VA 1C22DC0、大小20，GOT为1E8B168。原[虚表32字节](feature-gaps/effect-state-node-deletion-20261108/KStateNode-vtable.bin)四个QWORD依次为0、1C22DE0、735DCA、735E0C。第137节7359c0构造将“虚表地址+10”写入对象首指针，因此对象虚槽+0对应735dca，虚槽+8对应735e0c，不能把整个符号起点当对象的address point。
- [735e0c](feature-gaps/effect-state-node-deletion-20261108/735e0c.asm)先调用[735dca](feature-gaps/effect-state-node-deletion-20261108/735dca.asm)，再将同一对象指针传13543c0。该目标动态符号同时绑定free、operator delete及operator delete[]等别名，不应仅依据反汇编恰好显示_ZdaPv就推断原对象是数组分配。
- 735dca先重设KStateNode虚表，再调用[4b9c6a](feature-gaps/effect-state-node-deletion-20261108/4b9c6a.asm)。后者仅将首指针重设为KNode虚表；两者各有明确常数0分支跳过其内部释放调用。因此通过735e0c这条正常路径最终只执行外层那次13543c0，不是三次释放。
- 这两个析构体不遍历效果属性、不调用710bfe撤销、不更新+36、也不调用4f2344解绑侵入链表。已经挂入owner的节点若只执行槽8，会遗漏原业务清理与持有链操作；不能用析构替代第118/135节的删除入口。
- 第71节60b4ae在等级规则拒绝分支对输入效果调用虚槽+8。若输入确为70f3a4按7359c0新构造的KStateNode，绑定现已确定为上述析构释放，不再需要将其说成任意未知行为回调。该结论依赖实际动态类型，不能推广到所有拥有虚槽8的对象。第70批瞬时效果尾的同槽释放亦须保持原来“调用效果处理之后再释放”的顺序。

差距结论：新效果拒绝路径的原生所有权终点已有精确绑定，技能路线可以显式建模销毁/失效而不伪造撤销或链表解绑。托管实现仍应标明其内存管理差异，不能模拟原地址后冒充原GS运行；完整已登记效果删除、receiver伤害和Host接入没有因此自动闭合。证据已共享技能路线。

## 139. 登记前互斥枚举按技能Type选映射，非正返回立即终止（静态取证）

为补第72批60b7d0挂链之前的实际前置，本批固定4个完整FDE、513字节：[核验清单](feature-gaps/effect-mutex-enumeration-20261108/SOURCE_PINS.json)。未运行原GS，不将互斥容器当作默认空。

- [6c3d30](feature-gaps/effect-mutex-enumeration-20261108/6c3d30.asm)接受skill ID与signed ordinal。先用5d740e检查技能存在；不存在或ordinal<0返回0。这里5d740e不是family/type查询，存在性与后续映射是两步。
- 存在时调用5d7250：Type精确为10则用[5d739c](feature-gaps/effect-mutex-enumeration-20261108/5d739c.asm)读取manager+198映射，其他Type用6166da读取+168。两者缺项均返回0，6c3d30没有“缺项就回退原ID”的分支。不能照搬60b4ae对等级规则查询的fallback，也不能一律用SubSkill映射替代Type10路径。
- 随后以映射结果查manager+288，而非+98等级规则或+1348白名单。缺项返回0；存在时[4d4db8](feature-gaps/effect-mutex-enumeration-20261108/4d4db8.asm)以两个指针差算DWORD数量，调用点使用EAX低32位做signed比较，ordinal>=数量返回0。范围通过后[4d4de2](feature-gaps/effect-mutex-enumeration-20261108/4d4de2.asm)返回begin+4×ordinal地址，6c3d30直接读取该DWORD，不在这里检查元素正数或再验技能存在性。
- 既有60b7d0从ordinal0开始，每次以新效果+18调用该查询，返回signed>0才继续。对返回ID再次查5d7250，Type25选择owner+B58，否则选择+A98，然后调用60c60c；ordinal加1再查。第一次返回0或负数就结束整个枚举，不是跳过该元素继续，也不一次性缓存所有结果后执行删除。后续可能更改状态的调用顺序不能用静态列表推送替换。
- 第133节原SkillStateMutex文本32组均不含695；结合第134节，原695的Type1走+168而非Type10的+198。这只能约束原资源下的预期键，不能证明当前+288中不存在695、初始化成功或没有其他写入。6c3228的实际构建/合并规则以及60c60c删除副作用仍需分别恢复，未因枚举读取完成就闭合。

差距结论：已固定真实前置查询的类型分流、缺项和序号边界，可为技能路线持有效果登记提供精确读取器契约。不得把“原配置未列695”直接替代运行容器观察，也不得越过清理就声称已append成功。基线 b40e2c8 未改运行行为，关键证据已共享技能线。

## 140. 互斥规则先校验原ID再映射，构建有序去重邻接而非直接保存分组（静态取证）

本批固定[6c3228完整装载函数](feature-gaps/effect-mutex-rule-build-20261108/6c3228.asm)及搜索/比较辅助体共4个完整FDE、2934字节：[来源核验](feature-gaps/effect-mutex-rule-build-20261108/SOURCE_PINS.json)。分析重点为SkillStateMutex第一段对manager+288的构建，原INI已在第133节固定；不重复下载，不将整个启动过程声明已执行。

- 文件成功打开后先对+288和+2B8调用容器清理辅助函数，然后从SkillSet0连续读取SkillStateMutex，每组输出缓存40字节、最大16个整数。返回数量signed<=0终止本section；没有跳过缺失键继续读后续编号的分支。
- 6c336f先逐个对原输入ID调用5d740e。任何一个不存在，就记录日志并在6c33e3跳到本section尾，不写这个组，也不处理后续SkillStateMutex组；此前成功写入的组不会在此回滚。代码随后进入SkillCDShare段，而不是在这个错误点直接返回整个函数失败。不能把“整组预验证”误写成“整个配置原子成功”。
- 全员存在后才逐个转换缓存：Type==10用5d739c读+198，其他Type用6166da读+168，直接覆盖原数组项。转换结果没有再次做存在性、正值或非零校验；缺映射得到0会进入后面的比较/构建。此处与第139节枚举消费者采用同样类型分流，但构建保存的是转换后的ID。
- 对转换后数组做按原顺序的双循环。两个值相等直接跳过；不等则取得+288中第一个值的vector，调用[6bb95b](feature-gaps/effect-mutex-rule-build-20261108/6bb95b.asm)经[6bc11a](feature-gaps/effect-mutex-rule-build-20261108/6bc11a.asm)查第二值，只有搜索结果与end经[4f5389](feature-gaps/effect-mutex-rule-build-20261108/4f5389.asm)比较相等才追加第二值。搜索体逐DWORD相等比较，正常未命中返回end。故同组形成双向邻接，不加自边，已有邻居不重复追加，顺序保留首次出现，而非每组覆盖旧vector。
- 不同组共享一个键时会向其现有vector补新邻居，但没有计算传递闭包：若原组只有A/B与B/C，不意味着A/C也自动互斥。若不同原ID映射成相同值，原本不同输入也因转换后相等而跳过；若映射包含0且另一个值不同，当前代码没有拒绝0边。后者与第139节调用者遇非正值即停止枚举的行为必须一起保留，不能静默过滤后把后续清理说成源等价。
- 第133节原SkillSet19和27内容重复并不要求最终重复邻居，因为构建会做已有项搜索。但这不是删除原资源重复键的许可；应保留原读取顺序与全部准入检查。真实695是否在最终+288中无项，需要完整成功加载及实际映射状态，不仅是原文本中没有695这个字面值。

差距结论：规则构建与第139节读取的真实契约已经对齐，可支持有限持有manager的来源回归。原INI读取器全域、manager清理内部实现、运行时其他写入和60c60c实际删除副作用仍需相应证据，不在本批冒称完成。基线 b40e2c8 未改运行行为，构建顺序与0映射边界已共享技能路线。

## 141. 互斥删除匹配多个持有效果，先关联清理/撤销再解绑析构（静态取证）

承接第139/140节，本批固定[60c60c完整FDE](feature-gaps/effect-mutex-held-removal-20261108/60c60c.asm)1011字节：[来源核验](feature-gaps/effect-mutex-held-removal-20261108/SOURCE_PINS.json)。这是60b7d0对每个互斥返回ID调用的实际删除入口，不是第135节容量门使用的60b5cc。

- 函数接收owner、查询ID和具体持有链；取得链头后调用5ffb94(owner+A90)，再遍历。节点+18为0直接跳过；否则原ID与查询ID直接相等即匹配，不要求先通过5d740e。原ID不相等时才要求5d740e存在，然后先比较6166da映射；若仍不等且Type==10，再比较5d739c映射。因此Type10节点这里也会先尝试+168，与第139节枚举时二选一的规则不同。
- 此匹配段没有检查byte+37、+DC或+36；不能套用60ca00跳过+37的查询条件，也不能只删当前已激活的效果。命中后不会立即返回，处理完会继续沿链，可能删除多个原ID不同但映射相同的节点。返回值表示是否有完成删除路径，不是删除数量。
- 删除前存在真实附加工作：Type25且5ffb94结果非空时尝试61664e与64e25a通知；只要该结果非空，还扫描owner+B28开始的10个DWORD，与当前节点+18相等时调用64c560后清槽，再以当前ID对owner+AF8调用616f2e。具体通知载荷/容器内部仍属独立依赖，不能因为有限组件不关心显示而直接宣称这些调用等价无操作。
- 之后必先按当前节点+18调用60eb36关联清理，再重新读byte+36。非零时先清+36为0，再调用710bfe撤销；参数包括当前+3C属性数组、signed byte+34数量、+18 ID和+38字段。若+36为0，跳过撤销但仍继续节点移除。关联清理在前，不能在调用前缓存+36并当作调用后的值。
- 特别注意next读取时点：60c98e在关联清理和条件撤销全部完成后才读取next，然后4f2344解绑当前节点，再调用当前动态对象虚槽+8，最后使用保存的next继续。原路径不是在进入节点时预先保存next，也不在析构后再解引用当前节点。对确为KStateNode的节点，槽8绑定见第138节；其他动态类型不能擅自同化。
- 正常处理完一项后设置结果1并继续扫描，未匹配仅取next。已有60b7d0随后继续互斥序号枚举，最后才到其余登记流程；因此“对一个互斥ID发出一次删除调用”不等于“只删除一个节点”，更不等于完整清理已经无副作用地成功。

差距结论：互斥登记前的实际删除谓词、多个匹配、回调后重读与析构顺序已有精确证据。有限托管实现必须保留外部关联与通知依赖或明确拒绝未支持域，不能用列表RemoveAll替代并标为原版闭环。未执行原GS、未改运行代码，已同步技能路线。

## 142. 互斥删除的十槽通知实际走7字节4D清除包（静态取证）

本批补第141节64c560依赖，固定[完整wrapper](feature-gaps/effect-mutex-view-clear-20261108/64c560.asm)177字节、原40字节十槽表，并重核60c60c及技能路线已有64c4f2共1121字节：[来源与十个静态包](feature-gaps/effect-mutex-view-clear-20261108/SOURCE_PINS.json)。不重复技能路线已发布的4D序列化实现，不执行原GS或网络发送。

- 第141节60c60c只有在5ffb94(owner+A90)返回非空时扫描owner+B28开始的10个DWORD。每个等于当前效果+18的槽，取[原表](feature-gaps/effect-mutex-view-clear-20261108/view-slot-ids.bin)对应DWORD作为64c560参数。VA 139E1C0的十个值精确为154..163，不是技能ID、序号0..9或当前效果属性索引。
- 此调用将mode、两个WORD参数及栈上DWORD参数全部传0。64c560测试mode==0时，直接转64c4f2(viewID,0,0)，不走自身的11字节0x81包构造。不能因为wrapper含0x81常量就把互斥删除的通知描述成0x81协议。
- 既有64c4f2构造7字节：byte0为4D，byte1..2为little-endian低WORD(viewID+(mode<<15))，byte3..6为DWORD value。本删除路径mode/value均0，所以十种包依次从4d9a0000000000到4da30000000000。清单逐项按原表生成并检查长度，仅静态字节投影，不声称真实发送成功。
- wrapper的非零mode路径则构造11字节81，使用同样低WORD编码、栈DWORD和两个WORD；这是另一调用域，不能拿来替换本路径。原算术为32位移位/加法再截低WORD，不是强制将任意非零mode规范成布尔1。
- 64c4f2将接收对象+2FC作为发送参数，经global+130B20回调传递7字节缓冲区。该回调安装来源已在第102/103节分析，函数没有在这里确认网络交付。60c60c在每次通知调用返回后才清对应B28槽，继续扫描其他槽，不因一次命中提前终止；有重复槽命中时会有多次调用，不能去重成只清一次。

差距结论：这一具体删除分支可复用技能路线已恢复的4D包逻辑，但必须保留十槽ID映射、模式0路由与回调后清槽顺序。不能把包构造当客户端显示已更新，也不能据此省略同一函数剩余的AF8清理、关联撤销与节点移除。基线 b40e2c8 未改运行代码，新增证据已共享技能线。

## 143. 互斥删除Type25目标通知为带终止符的51文本包，非4D清槽包（静态取证）

补第141/142节独立分支，固定[61664e](feature-gaps/effect-mutex-target-notification-20261108/61664e.asm)、[64e25a](feature-gaps/effect-mutex-target-notification-20261108/64e25a.asm)、[616f2e](feature-gaps/effect-mutex-target-notification-20261108/616f2e.asm)与[618180](feature-gaps/effect-mutex-target-notification-20261108/618180.asm)，四个完整FDE共495字节：[来源及静态协议检查](feature-gaps/effect-mutex-target-notification-20261108/SOURCE_PINS.json)。不执行原GS，不发送数据。

- 60c60c在当前效果Type==25且5ffb94返回对象非空时，先清空两个32字节局部缓冲区，再以当前效果+18调用61664e。该函数输出指针为空即返回0；否则先写首字节0，再经5d7476查询索引，索引signed<0返回0。成功时从manager+C8的索引×0x4C记录+4以strcpy复制名称并返回1，不是6166da映射，也不是输出数值ID。
- 只有61664e返回非零才继续：60c7e8以全局配置对象+23900为格式串，用当前效果+1C及名称调用sprintf，再把目标对象+2FC、消息类型0x3B和格式化字符串交64e25a。格式串实际运行内容与初始化来源尚未固定，不能据此杜撰用户可见文案；名称存在也不证明缓冲区对任意输入安全。原strcpy/sprintf没有在此携带容量，安全托管实现需把新增长度限制明确标为NEW边界，而非源语义。
- 64e25a固定byte0=0x51，byte1..4是little-endian DWORD(strlen(text)+7)，byte5..6为低WORD消息类型，byte7起strcpy文本及其终止0。若global+130B20回调非空，以目标+2FC为recipient、长度字段再加1为实际回调长度。因此该路径消息类型3B，实际长度strlen(text)+8，终止符也传递；不能复用第142节7字节4D清槽序列化。长度按原字节串strlen计算，不是Unicode字符数。
- 此函数没有确认接收端已显示。回调为空时只构造局部包并返回；回调返回后60c60c继续十槽清理、AF8操作及关联撤销。三组静态输入仅检查协议布局和长度，不冒称真实格式串、实际网络或客户端回执。
- AF8调用616f2e仅转618180。后者调用619ee6取得两值边界，再61a0ea读取计数、61a0fc处理该范围、重读计数并返回前后差值。底层查找、范围删除与节点析构尚未在本批完整证明，不能仅凭这层wrapper宣称AF8等价于托管字典Remove，或擅自把返回值当成功布尔。该AF8操作与60eb36的BE8关联向量清理不是同一个容器。

差距结论：删除的目标文本通知、十槽显示清除和关联撤销具有不同数据源与调用时点，应分别保留。新增证据已共享技能路线；真实格式配置、AF8内部树操作和关联递归行为仍是显式依赖，未声称695的真实STATE登记、receiver或Host接入完成。基线b40e2c8运行代码未改。

## 144. AF8范围删除先推进树迭代器，整树清空另走递归与头结点复位（静态取证）

承接第143节，固定19个完整FDE共1031字节：[来源清单](feature-gaps/effect-af8-tree-removal-20261108/SOURCE_PINS.json)。本批只继续AF8容器内部，不改效果持有运行代码，也不把树节点删除当成710bfe效果撤销。

- 618180在取得范围后，通过[61a0ea](feature-gaps/effect-af8-tree-removal-20261108/61a0ea.asm)读取container+28的QWORD计数，调用[61a0fc](feature-gaps/effect-af8-tree-removal-20261108/61a0fc.asm)删除范围，重读计数并返回差值。这个返回值是数量差，不应规范化成布尔，也不证明范围只含一个对象。619ee6的完整查找/比较依赖仍需另批闭合。
- 61a0fc先比较first与begin、last与end是否都相等。begin由61bf82取container+18，end由618926取container+8地址，两者经61a612构造单指针迭代器；6189a8作指针相等比较。整个范围覆盖容器时调用61bfae，不逐项调用rebalance。否则当first!=last时执行逐项路径，空的非整树范围不删任何项。
- 逐项路径先调用[61c03c](feature-gaps/effect-af8-tree-removal-20261108/61c03c.asm)：保存当前节点，通过原导入_Rb_tree_increment求后继并更新first，返回旧节点。之后才交[61c072](feature-gaps/effect-af8-tree-removal-20261108/61c072.asm)，以container+8作为树头调用_Rb_tree_rebalance_for_erase，随后把返回节点交61999a处理，正常返回后QWORD count减1。因此这里确实是先推进、再删除，与第141节60c60c先业务回调后才读效果链next的时序不同。
- 整树路径[61bfae](feature-gaps/effect-af8-tree-removal-20261108/61bfae.asm)先由617c94取container+10根节点，再交[617c2a](feature-gaps/effect-af8-tree-removal-20261108/617c2a.asm)。它递归处理当前节点+18子树，保存+10子树，调用61999a处理当前节点，随后沿已保存子树继续；空节点直接结束。该递归是红黑树存储清理，不是BE8业务关联递归，不应混同或加效果撤销回调。
- 递归正常返回后，61bfae依次将container+18设为container+8，将+10设0，将+20设为container+8，再清+28计数为0。相应字段地址叶子完整保存在本目录；不能只count=0而保留悬空根/边界节点。
- [61999a](feature-gaps/effect-af8-tree-removal-20261108/61999a.asm)完整体先向61bbb8传节点+20的值区域，处理局部allocator后向61bbd6传整个节点，另有异常清理路径。其更深层值析构/分配器callee尚未在本批逐一闭合，因此不宣称已证明值区域无业务副作用或已可直接替换为任意托管字典。原生红黑树重平衡导入身份已核实，不执行原函数。

差距结论：AF8删除的范围/计数、逐项推进顺序及整树头复位已可供后续持有实现对照。Type25运行格式配置、AF8键类型和查找规则、值析构依赖、BE8关联回调仍分别保留证据边界；未把局部树清理宣称成完整695登记删除闭环。基线b40e2c8未改运行行为，证据已共享技能线。

## 145. AF8值析构为内嵌KCustomStateNode清理，不额外撤销效果（静态取证）

本批补第144节值处理依赖，固定11个完整FDE共350字节和32字节[原虚表](feature-gaps/effect-af8-value-destruction-20261108/custom-state-vtable.bin)：[来源清单](feature-gaps/effect-af8-value-destruction-20261108/SOURCE_PINS.json)。未运行原GS或调用原分配器。

- 61999a把树节点+20值区域交[61bbb8](feature-gaps/effect-af8-value-destruction-20261108/61bbb8.asm)，再由[617310](feature-gaps/effect-af8-value-destruction-20261108/617310.asm)给该值+8调用6172a8。因此被析构的内嵌对象位于树节点+28，不是整个树节点，也不是60c60c遍历的KStateNode。名称/类型依据真实虚表符号，不采用objdump最近符号偏移显示的无关BinSTree标签。
- [6172a8](feature-gaps/effect-af8-value-destruction-20261108/6172a8.asm)先把vptr设为KCustomStateNode虚表+10，再直接调用已固定的4b9c6a基类析构。GOT 1E8CD80的原始字节为0，必须通过R_X86_64_GLOB_DAT重定位识别1C227E0，不能把未重定位零字节当运行时空指针。虚表两个函数入口为6172a8/6172ea；此路径直接调用前者，不调用deleting版本6172ea。
- 6172a8与4b9c6a内部的释放分支均在EAX写常量0后跳过。基类只重置其vptr；这些函数中没有710bfe、60eb36、侵入链表解绑、网络通知或属性扣回。因此AF8值析构不是“再撤销一次激活效果”，也不会自动完成BE8关联删除。
- allocator局部构造61bb62经61ce60取得原地址、61ce6e调用无操作叶子61d364；局部析构61bb9e转无操作61ce8c。正常路径最后由[61bbd6](feature-gaps/effect-af8-value-destruction-20261108/61bbd6.asm)把整个原树节点和count1交[61ce96](feature-gaps/effect-af8-value-destruction-20261108/61ce96.asm)，后者忽略count直接调用13543c0。该地址具有free/_ZdlPv/_ZdaPv等符号别名，不应依据某个显示名推断另有数组析构循环。这里只证明调用边界，不重复审计通用内存分配器。
- 61999a含异常清理出口，正常返回才由上层61c072减计数。有限托管组件若保留内嵌值/节点所有权，必须区分值生命周期、树节点释放与外层效果撤销；不能因为正常析构不改属性就把整个AF8处理直接忽略。

差距结论：AF8值析构的业务副作用边界已收紧，未见原效果撤销重入；但AF8键范围查找全域、Type25文案配置与BE8业务关联递归仍未由本批关闭。基线b40e2c8运行代码未改，新增证据已同步技能路线。

## 146. AF8按无符号DWORD寻找等值范围，不能推断唯一键或有符号排序（静态取证）

为技能路线补齐第143–145节查找前置，固定八个完整FDE共967字节：[来源与边界见证](feature-gaps/effect-af8-key-range-20261108/SOURCE_PINS.json)。这是当前AF8删除入口使用的键范围查询，不是BE8关联vector的查找器。

- [45d3a8](feature-gaps/effect-af8-key-range-20261108/45d3a8.asm)对两个参数地址各读取DWORD，cmp之后使用setb，明确是uint32小于比较，不是signed int32小于。0x80000000位于0x7fffffff之后，0xffffffff位于0之后。不能因为效果ID通常为正就忽略高位域或用有符号排序构造原等价容器。
- [61be96](feature-gaps/effect-af8-key-range-20261108/61be96.asm)经61cf8e取树节点+20，再61c23a原样返回该值首地址；所以比较键是节点+20的DWORD。内嵌KCustomStateNode位于节点+28，不能把其字段当key。查询参数也是指向DWORD的地址，并非指针数值本身参与比较。
- [619ee6](feature-gaps/effect-af8-key-range-20261108/619ee6.asm)从container+10根及container+8头开始。若nodeKey<query，走节点+18右子树；否则若query<nodeKey，记当前为候选并走+10左子树；两次比较均false才找到等值。无匹配时返回两个相同候选迭代器，因此上层删除是空范围，不会误删下一个较大的key。
- 命中后，它从命中节点左子树与当前节点候选调用[61a554](feature-gaps/effect-af8-key-range-20261108/61a554.asm)求第一个不小于query的边界，同时从右子树及原上界候选调用[61bec2](feature-gaps/effect-af8-key-range-20261108/61bec2.asm)求第一个大于query的边界。61bf52按lower、upper顺序复制两个迭代器，返回半开区间[lower,upper)。不是只返回某个命中节点与其next。
- 61a554遇nodeKey>=query保存候选后向左，否则向右；61bec2遇query<nodeKey保存候选后向左，否则向右。结合第144节范围删除与前后计数差，查询会覆盖合法树中所有等值节点。此实现可用于unique或multi容器，仅凭equal_range不能证明AF8插入允许重复，也不能证明只可能一个节点。本批未核验实际插入入口，有限实现须显式保留这一证据边界。

差距结论：删除键的字节宽度、无符号顺序、节点位置及上下边界均已确认，已立即提醒技能路线避免signed排序。实际AF8构造/插入唯一性、Type25文案配置、BE8关联递归仍单列未解；未将这一静态查找恢复说成真实NPC持有登记已接入。基线b40e2c8运行代码未改。

## 147. AF8实际写入入口复用已有等值键，不重新清空旧值（静态取证）

为第146节补生产侧证据，固定八个完整FDE共1512字节：[来源清单](feature-gaps/effect-af8-get-or-create-20261108/SOURCE_PINS.json)。本批确认实际调用及已存在键的行为，不将未完成的hint插入内部推断为全局唯一性证明。

- [60f24a](feature-gaps/effect-af8-get-or-create-20261108/60f24a.asm)确实对owner+AF8调用61732e，不是只读扫描。该函数前置有5ffb94目标查询、60ef30/60efbc等业务门；只有到达60f3fa后的路径才执行本节写入，不能在任意NPC上无条件调用并称原业务已接入。
- 60f40f、60f431、60f44f连续三次以同一DWORD参数key调用[61732e](feature-gaps/effect-af8-get-or-create-20261108/61732e.asm)，分别写返回值+18的WORD、+1A的byte100、+1B起两字节。返回值是内嵌KCustomStateNode地址，不是树节点；不能把这些偏移直接加到AF8容器或树节点。前面还存在B28槽位写入，后面还有通知路径，本批不把这三写单独包装为全函数完成。
- 61732e先经[618952](feature-gaps/effect-af8-get-or-create-20261108/618952.asm)→[61a62c](feature-gaps/effect-af8-get-or-create-20261108/61a62c.asm)从root/head调用既有61a554 lower_bound。若结果不为end，使用原45d3a8判断query<候选key。lower_bound已保证候选key>=query，因此此判断为false就是已有等值键；该分支直接返回当前pair+8，不创建临时对象、不插入、不清零，也不覆盖此前其他字段。
- 仅end或query<候选key时进入缺项路径：局部对象先以七个QWORD、一个WORD及一个BYTE清零，共59字节，再调用[61727c](feature-gaps/effect-af8-get-or-create-20261108/61727c.asm)基类构造及KCustomStateNode vptr设置。这里“先清零59字节”不是最终对象全部字节仍为0，构造会写vptr和基类字段。
- [618a80](feature-gaps/effect-af8-get-or-create-20261108/618a80.asm)将key DWORD写入临时pair首部，再调用618a0a复制内嵌值到pair+8；[618aba](feature-gaps/effect-af8-get-or-create-20261108/618aba.asm)以lower_bound候选为hint转61a6a6插入。正常返回后析构临时pair及临时KCustomStateNode，最终经618992取实际返回节点+20，再加8返回内嵌值。真实复制/分配/平衡插入的更深层依赖未在本批闭合，不宣称内存分配失败时可回退空值。
- 对已有等值key，这个真实入口不会主动追加第二项，连续取值保留同一旧对象内容。这比仅凭equal_range推断unique更强，但仍不证明所有AF8写入路径都唯一，也不授权将显式观察到的重复键静默合并。后续应核实61a6a6和其fallback插入器，再判断容器全域契约。

差距结论：技能路线可依据已存在键域恢复同对象字段写入/读取，并明确隔离缺项分配与业务准入；不可把默认新对象覆盖已有值。Type25真实文案、BE8关联递归及AF8插入内部仍分别保留未闭合项。本批未改运行代码、未执行原GS，来源已同步技能线。

## 148. AF8实际hint与fallback插入均拒绝重复键，保留旧节点和值（静态取证）

补第147节剩余插入判定，固定九个完整FDE共2296字节：[来源清单](feature-gaps/effect-af8-unique-insertion-20261108/SOURCE_PINS.json)。结论限定为合法有序树上这一实际入口的唯一插入规则，不假设任意外部损坏状态会被自动修复。

- [61a6a6](feature-gaps/effect-af8-unique-insertion-20261108/61a6a6.asm)是618aba的实际hint入口。hint等于end时，仅在树非空且最大键严格小于新键时走尾部快捷插入，否则进入61c342完整搜索，空树也由fallback处理。hint非end时分别比较新键<hint键、hint键<新键；两者均false则61ab3d直接返回原hint，不调用新节点构造或覆盖旧值。
- hint左右邻域仅在满足严格大小边界时快捷插入，端点采用最小/最大节点特例；非端点以原_Rb_tree_decrement/increment取邻居。不能确认合适邻域时调用[61c342](feature-gaps/effect-af8-unique-insertion-20261108/61c342.asm)重新查找。全部关键比较使用第146节的无符号DWORD 45d3a8，不是小于等于，也不是以hint作为无条件插入位置。
- 61c342从root向下搜索，新键<当前键走左，否则走右。落到空位置后，必要时取候选前驱，再检验前驱键严格小于新键；只有合适新位置才调用61c25e并构造iterator+true。相等键路径61c569构造既有iterator+false，未调用61c25e，因此不会产生第二节点或把传入新值覆盖旧值。61d10a完整体确认结果第二字段是单byte布尔，不能将整EDX未定义高位当独立业务状态。
- [61c25e](feature-gaps/effect-af8-unique-insertion-20261108/61c25e.asm)是实际插入原语：先确定左右链接方向，调用61d04c构造节点，再调用原_Rb_tree_insert_and_rebalance，正常返回后container+28的QWORD计数加1并返回新iterator。重复键拒绝不经过这条计数路径；更深层61d04c分配/复制异常契约未在本批完整恢复，不把失败转成成功或空节点。
- 因此，从已合法唯一的AF8状态经61732e及这一插入器操作，会保留已有键对象、只为缺项新增。第146节equal_range用于删除仍应保留原范围语义，它并不与unique插入矛盾；但不能利用本批结论把外部观察到的重复键去重后声称保持原数据。

差距结论：AF8生产入口的重复键行为已由真实hint/fallback控制流确认，可支持有限持有层以uint键维护稳定对象身份。值复制/构造深层、业务准入及Type25真实文案、BE8关联递归仍未整体恢复。未执行原GS、未改基线b40e2c8运行代码，证据已共享技能线。

## 149. Type25真实文本来自StringTable第570物理行，原表高度与二进制一致（静态取证）

关闭第143节格式来源缺口：固定GS提交5988037的[原StringTable](feature-gaps/effect-type25-original-text-20261108/StringTable.original.txt)，blob ffd0f036573cb6561005b301d4463553f74d9b2b，108915字节；另固定[fa0143装载器](feature-gaps/effect-type25-original-text-20261108/fa0143.asm)与[fa004c转义器](feature-gaps/effect-type25-original-text-20261108/fa004c.asm)，两个完整FDE共685字节，见[来源与精确文本字节](feature-gaps/effect-type25-original-text-20261108/SOURCE_PINS.json)。原字节未转码，显示文本仅作说明。

- 60c60c使用的GOT1E8D1C0通过原重定位指向g_strTable，符号大小0xB5A00。fa0143读取settings/StringTable.txt，经f5a0d4(path,0,0)取得表，空指针返回0。首行首列为enum_core则期望height=0xB5A，为enum_war则期望0x1E0；未知标签或高度不等均返回0，不能偷偷截断或补空使配置成功。
- 此原资源首行确为enum_core，物理行2906即0xB5A，与该二进制core高度要求一致。装载循环从row2至height，读取第二列、默认空字串、缓冲上限256，经fa004c写g_strTable+(row-1)*256。因此+0x23900是索引569，对应物理行570，不是第569行，也不是按第一列名称动态索引。
- 第570行第一列LOC_G_Skills_107，第二列原GBK文本显示为“%d级 “%s””。此文本无反斜杠，fa004c不改变其字节。60c60c的sprintf参数是当前效果+1C与61664e取得的名称，因此这里是带数值和名称的格式片段，而非额外拼接的“移除成功”提示。不臆断+1C含义超出其已证调用字段。
- fa004c逐字节处理，识别反斜杠n/r/t/反斜杠为换行、回车、tab与单反斜杠；未知转义保留反斜杠和随后的字节。正常结束补NUL。本批目标文本不触及末尾孤立反斜杠等未安全界定域，不把简单Python通用转义解码当全函数等价，也不把GBK字节长度替换成Unicode字符数。
- 第143节51包的类型3B与长度strlen+8仍适用。取得这份匹配配置只证明可复现源格式；尚未证明当前Host执行fa0143、原全局表已在运行时安装或客户端已显示。sprintf名称长度的原32字节局部缓冲风险仍须由有限实现显式限定，不能因为格式本身短就保证任意名称安全。

差距结论：Type25删除通知真实格式来源、表高度和槽位映射已有可验证原资源支持，已共享技能路线。未执行原GS或发送网络数据，BE8业务递归及当前运行接入仍独立未闭合。

## 150. 伤害末段百分比修正受独立概率门控制，失败仍进入千分比缩放（静态取证）

回到695 DAMAGE实际receiver，新增[5cf79c](feature-gaps/damage-terminal-probability-gate-20261108/5cf79c.asm)和[4d4a00](feature-gaps/damage-terminal-probability-gate-20261108/4d4a00.asm)完整FDE577字节，并完整重核既有5c5d52的32422字节：[来源清单](feature-gaps/damage-terminal-probability-gate-20261108/SOURCE_PINS.json)。这不是已恢复+40命中概率字段的同一门，不能共用一次随机结果代替。

- 5c5d52在5cb7c1调用5cf79c，再5cb7d4把其返回值送4d4a00。结果0时直接跳5cb86b，不调用5cf9be，也不经过5cb819的百分比修正；结果非0才读取5cf9be并完成该段。两路随后都从5cb86b调用5cfc74并进入千分比缩放。因此先前有限组件声明的“已到达5cb819”前置不可被省略，不能把百分比修正视为每次伤害必经步骤。
- 5cf79c分别通过三个独立guard懒缓存d28e44配置索引0/1/2到24817C4/C8/CC。初始化发生在空指针检查前，不能因为参与NPC为空就跳过配置初始化并返回硬编码0。初始化异常有guard_abort/unwind；该缓存也不同于5cf9be的配置3/4/5，不可混用。
- 配置0作为base。若第二或第三参数任一为空，直接返回base而不夹限。双方非空则依次读取第二参数NPC属性1CC、1CA，再第三参数1CB，按32位wrap加减得到base+source1CC+(source1CA-target1CB)，再以signed比较先取与配置1的max、再与配置2的min。未验证配置min<=max时不得擅自交换界限。
- 4d4a00无条件先调用f628c6(100)，之后用signed比较判断返回EAX<传入概率。该wrapper本身既不夹概率到0..100，也不因概率<=0或>=100跳过随机调用；有限实现必须保留随机序列消耗，不能仅以数学上必成/必败提前返回。真实RNG的持有状态及参与者属性生产仍须独立接入。
- 概率成功的百分比缩放完成后，5cb861额外把local34C写1。失败路径没有执行该写入，也不在这里主动清零；不能只返回金额而丢失此控制状态，亦不能未经上游初始化证据假定失败时local34C恒0。

差距结论：终端缩放前的真实概率计算、分支与随机消耗已有精确依据，已共享技能路线。早期raw factor如何一路变成local270金额仍未整体闭合；本批不把显式processedAmount接成最终695伤害，也未启动原GS、Host或怪物运行。

## 151. 原factor进入伤害前仍有一次性属性消耗与32位归一化，不能直连金额桶（静态取证）

本批完整重核既有5c5d52全部32422字节，仅新增执行链分析与[明确范围清单](feature-gaps/damage-raw-normalization-20261108/SOURCE_PINS.json)，不重复提交同一反汇编。目标是把技能路线的record+44与后续processedAmount之间未闭合之处缩小，不创造无依据捷径。

- 5c6353..5c636b从已选记录+44读DWORD写local308；该local在后续多个分支仍会修改，并非不可变原factor。比如5c8902的布尔上下文与5d72ae结果共同允许wrap32(3×raw)后向零除2；5c8952又按source属性138非零、5d739c映射后Type20决定百分比修正。不能单读+44就认定到达5cb819的金额。
- 5c89f0首先读source属性C1，仅掩码0x2非零才读169；169非零才进入实际修正。5c8a54再次读取169，按wrap32(raw×wrap32(100+169))再signed向零除100写回local308。第二次读取不能在任意可变属性模型里被无条件缓存成第一次值，非零也不等于正值。
- 更新raw后，5c8aa1调用60abe0(source属性owner,169,0,mode0)。这是实际清除一次性输入的业务调用，不是只读查询或可省略通知。必须保留“计算写raw→属性清零调用返回→后续修正”的顺序；若有限writer不支持该属性域，应在变更前显式拒绝，不可先写raw再假装清零成功。
- 其后5c8aa6准备两个键0和5d739c(rawSkillID)，逐键依次查看source+9C0、条件+9F0及+A20容器并对当前raw继续修改。两键可能相同，原循环没有跳过重复键。不同容器还有target+15C类别门，完整lookup与规则生产未在本批闭合，因此不得把缺资料当所有容器为空，也不能把这些修正合成一次百分比乘法。
- 明确到达5c8da9后，effectID11把local324改为0，其他ID保留此前值。接着计算local274 = wrap32(truncSigned(wrap32(raw×wrap32(100+local324-stack18))/100)-stack30)，结果signed<=0时设1。这里乘法、加减均是32位wrap，除法朝0截断；不能提升到无限精度后再只截一次，也不能把最后减项放到乘法前。
- 5c8e0e与5c8e19随后分别把64位local270和local268清0，之后才按source13A、selector8上下文等进入防御拆分路径。local274的正数下限并不意味着local270立即等于它。已知后面5c939e或5c9bee等分支才产生local270，且仍有更多修改；本批未把防御与后续概率门整体关闭。

差距结论：后续可验证实现应先保留raw、归一化基数和实际金额三个不同持有字段，并把169消耗作为真实副作用处理。以上只针对明确到达地址的执行语义，不是695整体伤害/AI恢复完成；真实NPC属性生产与完整receiver入口仍需独立核验。已共享技能路线，未执行原GS或更改运行代码。

## 152. 双分量防御才首次生成local270金额，分量限幅不能合并（静态取证）

本批重核[完整5c5d52的FDE及32422字节](feature-gaps/damage-split-defense-20261108/SOURCE_PINS.json)，聚焦5c8e24..5c93c5。复用既有原始反汇编，不重复导出、不执行原GS。以下属性均为十六进制索引，local数字为栈偏移；所有未特别标明的加减乘均按32位wrap，除法按signed向零截断。

- 5c8e39先读source属性13A，signed>0且local314为0或1才走本段；否则跳5c97fc的另一条路径。本批不把另一条路径模拟为同一公式。local314来自技能selector8上下文，并非NPC类别。
- 进入后再次读取source13A，不能无条件复用准入时的读值。令基数B=local274，P=truncSigned(wrap32(第二次13A×B)/100)。local314==0时part248=P、part24C=wrap32(B-P)；local314==1时两者反过来。原码不把13A夹到0..100，因此不能假定两分量非负。
- 5c8f23..5c8f55将防御244/240及修正23C/238/234各清0。先后调用4b9eee(source)、条件调用4b9eee(target)；双方结果非零且signed WORD source+D6>target+D6、source+D6的值>79、target的值>74时，23C=min_signed(25,wrap32(3×(sourceLevel-targetLevel)+7))。这里读取的是signed WORD，不是unsigned等级比较。
- 5c902c重新查询双方4b9eee，不能借用上一组结果。双方非零时依次读source1D6→234、source1D7→238，否则保持这两个初始0。不能把两组4b9eee合并成一次缓存判定。
- 5c90a2..5c917a依次读target1B、sourceD1，生成def244=truncSigned(wrap32(target1B×wrap32(100-sourceD1-23C-234))/100)；再读target1A、重新读sourceD1，生成def240=truncSigned(wrap32(target1A×wrap32(100-sourceD1-23C-238))/100)。两个sourceD1查询也有原始顺序。
- 5c9180..5c922c再读target9E，将truncSigned(wrap32(wrap32(target9E×part24C)×wrap32(100-23C-234))/10000)累加进def244；然后读target9D，以part248和238计算对应项累加进def240。这里分母10000且两次乘法各wrap，不能写成浮点百分比，不能用D1替换后两项中本来不存在的D1。
- 5c922c先检查target+15C==5，再检查source+15C==5。双方均5时，各防御先min_signed(def,truncSigned(wrap32(part×85)/100))，再max_signed(0,结果)。其余类别则先max_signed(0,def)，再min_signed(结果,part)。这两个顺序在负分量/溢出下不同，不能统一成通常的clamp函数；亦不能把4b9eee的结果视为此处+15C类别检查。
- 5c939e..5c93be按DWORD顺序计算wrap32(part24C-def244+part248-def240)，最终一次sign-extend至64位写local270。不能先把四项提升为64位；该写入没有额外max(1)或max(0)。它随后继续进入1250选择及其他修正，不是最终HP损失，更不能直接跳到5cb819或life bucket。

差距结论：原+44、local308、local274、分量与local270是不同阶段。此段已能支持有明确到达前置、真实读取顺序的有限实现，但13A/D1/1D6/1D7与目标防御等实际生产、另一金额分支和后续变换仍未全部闭合。已同步技能路线，不新增运行代码、NPC注册或Host执行。

## 153. 防御拆分的13A与穿透D1/1D6/1D7存在真实效果写入器，撤销并非统一clamp（静态取证）

本批按原ELF动态符号定位业务入口，再独立核验[五个完整FDE、760字节](feature-gaps/damage-defense-input-producers-20261108/SOURCE_PINS.json)。符号只用于定位，以下字段/条件均以指令为准；不把属性编号当效果ID，也不把找到handler等同已完成NPC激活。

- [724d66 AttackTrans](feature-gaps/damage-defense-input-producers-20261108/724d66.asm)直接写NPC+1C0属性owner的13A。模式0调用60abe0(index13A,value,mode1)，模式非0先32位neg输入再以mode1写入。该体没有value正数门、没有0..100限幅，也没有读取后归零。此前receiver的13A>0准入和进入后再次读取因此必须保留；不能因为名称含Trans就自行限定百分比。
- [72050c IgnorePointDefencePercent](feature-gaps/damage-defense-input-producers-20261108/72050c.asm)先检查输入signed>0，否则完全不写、不读D1。模式0先60abe0(D1,value,mode1)，再4d483a(D1)，只有读回signed>100才60abe0(D1,100,mode0)。模式非0先加32位负输入，再读取D1，只有读回负数才设置0。加法分支不会修复负初值，撤销分支也不会修复高于100的初值；不能把两者替换为统一clamp(current±value,0,100)。
- [72fb50](feature-gaps/damage-defense-input-producers-20261108/72fb50.asm)和[72fb92](feature-gaps/damage-defense-input-producers-20261108/72fb92.asm)动态符号分别为FUNC_INGORE_PHYSICAL_PARMOR_PER、FUNC_INGORE_MAGIC_PARMOR_PER（保留原拼写）。两者将属性1D6/1D7、原value/NPC/mode和上限100传给[72efd2](feature-gaps/damage-defense-input-producers-20261108/72efd2.asm)，不是直接设置比例，也不是概率随机判断。
- 72efd2先value>0门。非零mode：60abe0(index,-value,mode1)返回后读属性，负则mode0设置0；零mode：先加value，只有cap>0才读取并判断是否超过cap，超过才设置cap。此处两个真实wrapper固定cap100。所有读取都发生在写入返回后，必须保留真实writer的饱和及副作用，不能预先对旧值算一个最终设置值来替代调用。
- 这些入口只证明“已有属性owner如何收到一次效果输入”。实际效果ID→函数注册、最终value生产、NPC初值、启停调用及其他写入者尚需单独闭合。尤其13A无本地夹限与D1等单边夹限是不同合同，不支持从正常测试值反推全部属性始终处在0..100。

差距结论：技能线可以用这些真实生产者驱动同一有限属性owner，再让receiver按原顺序读取，避免把整个防御阶段永远建立在外供合成属性上。但仍不能宣布695/怪物实际持有效果或最终伤害链已接通。本批只提交证据与差距说明，无运行代码或GS执行。

## 154. 非拆分金额路径按selector8选择防御，其他值不等于物理分支（静态取证）

本批复核[5c5d52完整32422字节](feature-gaps/damage-single-defense-20261108/SOURCE_PINS.json)，补充5c97fc..5c9c09与后续独立金额门。复用已有反汇编，未运行原程序。以下属性索引为十六进制；加减乘均32位wrap，signed除法向零截断。

- 本段从前述13A/selector8双分量准入失败到达5c97fc，并非只在13A==0时到达。先清local20C/208/204/200。两组4b9eee查询和signed WORD+D6等级条件与第152节对应：第一组决定等级修正L=local208，第二组重新查询，双方非零才依次source1D6→local200、source1D7→local204。不能省略第二组查询，不能从原模板直接填此刻属性值。
- 5c9971判local314。值0依次读取target1B、sourceD1、target9E；值1则依次target1A、sourceD1、target9D。令B=local274，K分别为local200或204，T为所选1B/1A，R为9E/9D。local20C先得到truncSigned(wrap32(T×wrap32(100-D1-L-K))/100)，再累加truncSigned(wrap32(wrap32(R×B)×wrap32(100-L-K))/10000)。比例项不减D1，两个部分的分母不同。
- local314既非0也非1时5c9b1c将local20C明确设0；不读取上述T/D1/R，也不擅自回退到某类防御。前面等级和1D6/1D7查询已经发生，不应反过来把整个分支提前返回。
- 5c9b26先检查target+15C，再条件检查source+15C。双方5时def=max_signed(0,min_signed(def,truncSigned(wrap32(85×B)/100)))；否则def=min_signed(max_signed(0,def),B)。这里的顺序来自实际比较/写回，不能因正常B为正就删除溢出语义。
- 5c9bee先DWORD减B-def，再sign-extend写64位local270。此段没有最后max(1)。随后5c9c09对target1250的选择是另一副作用，已由技能路线独立恢复，不应在计算函数中自动重置或跳过随机消耗。
- 5c9c5c之后还存在独立local268计算资格，并非无条件与local270合并。仅local314为0/1才读target属性EF；EF==0免随机进入下一检查，EF>0必须调用4d4a00(EF)成功，EF<0直接不进入。接着按顺序调用skill虚槽10(selector6)，signed返回<=7才调用虚槽20(selector3,原stack10,target)，其signed返回<=1999才进入5c9d26。不是把所有这些结果先读出再做布尔合并；负返回也没有本段额外下界拒绝。
- 后续5c9d26开始读取target48/47和46/45，并可能用source防御生产local268。本批没有把local268叫作最终反伤或未经消费者证据直接扣任一NPC血量，也没有把上述资格成功当整个receiver成功。

差距结论：现已区分双分量/单分量金额生产、未知selector值和独立local268资格。可按明确到达地址及真实查询接口实现有限切片；尚缺的实时属性来源、虚槽真实返回与后续变换仍须继续闭合。已同步技能路线，不修改运行代码，不声称695最终伤害完成。

## 155. 已算防御金额仍可被双概率门覆盖，DA与8C有真实效果生产者（静态取证）

本批核验[四个完整FDE、32668字节](feature-gaps/damage-defense-bypass-20261108/SOURCE_PINS.json)，其中新导出两个生产者214字节，复核既有receiver32422字节及随机门32字节。以下数值为原十六进制属性索引，静态取证不执行原GS。

- 5c9fad首先检查local314==2；相等直接跳过本次概率业务，不读sourceDA，也不消耗其随机。其他值（包括不是0/1的值）读取sourceDA并立即调用4d4a00，不先检查属性是否正数。只有此次成功才读取target8C并再次调用4d4a00；第二次失败才进入覆盖路径。因此一次判定消耗0、1或2次随机，与两概率独立预抽样并不等价。
- 4d4a00始终调用f628c6(100)，随后signed比较返回值<输入概率。概率0、负值或>=100没有本函数提前返回；即便在常见随机域中结果已确定，也不能省略原随机消耗。f628c6真实全局状态与种子不是本批恢复范围，不能用测试见证冒称实际服务器RNG。
- 5ca010..5ca018在上述第一成功、第二失败时，以sign-extend(local274)直接覆盖64位local270，不是加值、取max或撤销某个分量，也不同时清除local268。随后5ca01f仅在local270<0时改1，零保留。不能把这里实现成max(1,amount)。
- [71eccc IgnoreAllDefend](feature-gaps/damage-defense-bypass-20261108/71eccc.asm)是属性DA的真实业务写入入口；[71f02c IgnoreIgnoreDefence](feature-gaps/damage-defense-bypass-20261108/71f02c.asm)对应8C。两者mode0向NPC+1C0属性owner调用60abe0(index,value,mode1)，非零mode先32位neg(value)再同样加写。完整函数均无value>0前置、无0..100夹限、无写后读回修正；不能套用D1生产者的不同规则。
- 5ca034还有独立local268缩放：仅它signed>1且local328非零时，计算wrap32(100-local328)并sign-extend，乘local268按64位wrap，再signed向零除100；结果<=0设1。其他路径保持原值。5ca0a6将该64位值低32位写local310，不是修改local270，也不是最终HP写入。
- 5ca0b3检查effectID11并跳过接下来项；其他effect读取source+D6的signed WORD及source属性B1，按32位wrap乘、signed除100、sign-extend后加进64位local270。其后仍有targetAA/43等路径，所以本批覆盖结果仍不等于终端概率门输入。

差距结论：两个真实效果写入器可连接到有限持有属性模型，再按原门的读取和随机顺序消费；真实effect注册/激活、随机owner和后续金额变换仍未闭合。不得把“忽略防御”简化成永久布尔值、固定概率成功或直接满额扣血。已同步技能线，无运行代码修改。

## 156. 次数型增减伤先改金额再消耗，真实效果生产是覆盖而非累加（静态取证）

本批核验[四个完整FDE、32737字节](feature-gaps/damage-counted-scaling-20261108/SOURCE_PINS.json)，新增三个真实属性生产者315字节，复核完整receiver32422字节。聚焦5ca10c..5ca2e9；属性编号均十六进制，未运行原GS。

- 第一段5ca10c先读target属性AA，仅signed>0才读43。计算wrap32(100+43)，sign-extend为64位，与当前local270作64位wrap乘，再signed向零除100并写回local270。只有写回之后才调用60abe0(target属性owner,AA,-1,mode1)。无论缩放后的金额是否为0/负数，只要此前门成功仍消耗一次；不能因为没有有效伤害而跳过扣次数。
- 第二段5ca1b3读取target1DD，仅signed>0才再次读取1DD。以第二次值计算wrap32(100-value)，sign-extend后与当时金额作64位wrap乘、signed除100写回。此段没有消耗1DD，没有限定百分比<=100，也没有事后max0/1。第一次读用于门，第二次用于数值，两次不能在任意可变模型里直接合并。
- 第三段5ca23a才读targetA9，signed>0时读取42，按wrap32(100-42)的sign-extended64位因子乘当前金额、signed除100。写回之后调用60abe0(A9,-1,mode1)。因此真实次序是AA门/43/金额写回/AA消费→1DD门/重读/金额写回→A9门/42/金额写回/A9消费。三次分别截断，不能合成一个百分比再只除一次，不能先缓存所有输入，更不能先扣次数后判断是否应用。
- [71a808 AddDamageNum](feature-gaps/damage-counted-scaling-20261108/71a808.asm)写AA，[71a6ca ReduceDamageNum](feature-gaps/damage-counted-scaling-20261108/71a6ca.asm)写A9，[71a79e ReduceDamagePercentWithoutNumberLimit](feature-gaps/damage-counted-scaling-20261108/71a79e.asm)写1DD。三者模式0均调用60abe0(index,value,mode0)直接覆盖；模式非0调用60abe0(index,0,mode0)清除。它们不是mode1累加/减回输入，撤销也不是恢复旧值。
- 三个生产者均无value正数门、无本地限幅或写后读取。因此次数的非负性不是这些handler提供的全域保证；receiver仍需保留signed>0判断。调用真实writer可能另有饱和/副作用，应复用其受支持语义，不把这三个handler误套到已恢复的13A/DA增量模型。
- 5ca2e9后才按effectID10/12/13选择下一属性差值业务；本批不越过该分支，不把此时local270视为终端概率门或最终扣血金额。生产者的真实效果注册和值来源、43/42来源与live NPC状态仍需独立核验。

差距结论：这是有实际次数消耗的连续状态变化，不是三个只读缩放函数。有限恢复应持有同一目标属性owner与金额，保留每个写回及消费顺序；未知writer域必须在执行前显式停止，不能部分写金额后假装消耗成功。已同步技能线，无Host/AI实际运行接入声明。

## 157. 三类效果的五组差值按32位求和，比例除法存在真实故障边界（静态取证）

本批核验[完整receiver32422字节](feature-gaps/damage-five-differences-20261108/SOURCE_PINS.json)，补5ca2e9..5ca5fe可直接支持有限算术恢复的分支。复用原反汇编，不执行原GS，也不把虚构属性初值视为现场状态。

- 5ca2e9依次判断effectID是否10、12、13（十进制）；仅这三者进入，其他直接5ca5fe，不读取以下十个属性。进入后严格按source191→target192、source193→target194、source195→target196、source197→target198、source199→target19A顺序读取。属性编号均十六进制，与同编号技能manager偏移/规则键无关。
- 每组先做DWORD减法并保存local1E8/1E4/1E0/1DC/1D8。十个读取完成后才依次把每组signed负差值改0；随后32位逐项相加到local1D4。各组非负不代表最后和非负或不会溢出；不能用64位sum再夹限，也不能先把每个原属性夹成非负后再相减。
- 5ca4f6先判断target+15C==5，再条件判断source+15C==5。双方5时令N=wrap32(S×300)，否则N=wrap32(S×2000)，其中S为上述32位和。两条路径均令D=wrap32(S+100)，将N符号扩展为EDX:EAX，再执行真正的signed idiv D，商Q写回local1D4。这里不是除100或固定百分比。
- D在S==-100时为0，原idiv会触发除法异常。常见的INT32_MIN/-1溢出在这两组相连公式中则不可达：D==-1要求S==-101，其N分别为-30300或-202000。指令没有检查、回退或自动夹限。有限托管实现若拒绝除零域，应在修改持有金额前明确报告其新增安全边界，不可返回0或按无限精度算出一个看似合理的结果。
- 5ca54a或5ca5bb计算wrap32(Q+1000)，sign-extend为64位，与当前local270按64位wrap相乘，再signed向零除1000写回local270。两路径没有最终正数/上下限修正，不能把它解释成总是增伤的正比例系数。两次除法分属32位变分母与64位固定1000，必须保持各自的截断时点。
- 当场已读到的191..19A属性生产者仍未闭合：本批仅对动态导出的KSpecialAttribute函数体做相应立即数入口检索，未命中不等于全ELF无写入；通用属性索引参数、寄存器构造、其他类或初始化路径均可能生产这些值。不得据此把十个值当0，更不能宣布任意NPC永远没有此修正。

差距结论：这段允许实现以显式真实读取接口为输入、保留源顺序与异常边界的有限金额切片，但不能直接把合成十属性接成实时NPC伤害。已共享技能路线，下一仍需5ca5fe之后的特殊修正与这些属性的实际业务来源。

## 158. 减半和加倍是连续两次随机，奇数金额不能互相抵消（静态取证）

本批核验[四个完整FDE、32743字节](feature-gaps/damage-half-double-20261108/SOURCE_PINS.json)，新增三个实际属性生产者321字节，复核receiver32422字节。重点5ca7e6..5ca8d1；属性索引均十六进制，未执行原GS。

- 5ca7e6先读取targetDF，再读sourceE0，DWORD减法后仅将signed负值改0，得到概率P。随后无条件调用4d4a00(P)，即使P==0也不省略随机。成功则将当时64位local270按signed向零除2写回；原序列是取符号bit加至原值再sar1，不是对负奇数直接算术右移。
- 5ca873在第一门之后读取target18B，直接调用4d4a00，既不max0也不cap100。第二门与第一门是否成功无关，明确到达此处每次都会调用。成功则64位local270左移1、保留低64位；不能用checked乘2异常或无限精度结果替代原wrap。
- 两门都成功时操作仍是“先截断减半→再wrap加倍”。原金额5得到4，-5得到-4，不会因两个倍率相消就回到5/-5；第一门失败、第二成功的大正数还可能左移成负。不可合成单次随机、一个净倍率或把第二门移到第一门前。
- 5ca8a4是在两门都执行完之后才检查local270 signed>0；若不满足直接5cb2f0。若为正，effectID10/11/9才进入5ca8d1的B4/B3等后续业务，其他同样5cb2f0。不能因为初始金额<=0就提前跳过这两次随机或后续可能改变符号的运算；也不能在双门后强行最少1。
- [71ef54 ReceiveHalfDamagePercent](feature-gaps/damage-half-double-20261108/71ef54.asm)生产DF，[71efc0 IgnoreEnemyHalfDamage](feature-gaps/damage-half-double-20261108/71efc0.asm)生产E0，[72b784 ReceiveDoubleDamagePercent](feature-gaps/damage-half-double-20261108/72b784.asm)生产18B。三者mode0均60abe0(NPC+1C0,index,value,mode1)，非零mode先32位neg(value)再加写。完整函数没有正数门、没有0..100限幅、没有写后修正。它们与第156节的SET/clear次数属性不是同一合同。
- 到达5ca7e6之前，5ca5fe..5ca7e6还有实际装备/对象依赖门：非effect11读取sourceE2/90，任一非零后才经5ffb94、76997c(owner+3A8,2)、4f3e80查找，再按74cf86等修改金额。此链本批未整体恢复，不能以本段清楚就从第157节金额直接跳接两次随机。真实属性生产者存在也不代表其效果ID注册、配置value和实时NPC初值已查明。

差距结论：技能路线可恢复明确到达5ca7e6的有序随机与算术片段，并让三个真实生产者写同一有限属性owner；仍须保留上游装备依赖与下游B4/B3等真实调用边界。证据已同步，未新增Host/AI运行接入或最终伤害完成声明。

## 159. 装备对象门决定额外伤害是否可读，类型取值与属性掩码不能混为NPC类别（静态取证）

本批核验[七个完整FDE、33011字节](feature-gaps/damage-equipped-object-20261108/SOURCE_PINS.json)，补足5ca5fe..5ca7e6及其属性生产者；复用已固定的74cf86，不重复提交。属性编号均十六进制，未执行原GS。

- 先把local260/25C清0。effectID11跳过sourceE2和90读取，因此这两个local保持0，直接离开本段。其他effect先读sourceE2再读90；仅两者都等于0才跳过对象查找，负值仍可进入，不是要求任一正值。
- 进入后依次5ffb94(source)非空、76997c(返回owner+3A8,2)返回signed>0、global+12A9F8经4f3e80(index)返回非空，才继续。缺任一前置跳5ca7e6，不能自动构造装备对象或默认某个类型。查找callee未整体恢复时，应作为明确依赖，不可把一个任意装备快照冒称真实返回。
- [76997c](feature-gaps/damage-equipped-object-20261108/76997c.asm)先调用74401a(this+68,0,传入selector)。返回index<=0则0；否则读this+2A0+20×index+8的DWORD，signed<=0仍返回0，正值时重新读同字段作为返回值。原体没有额外容量检查，也不是直接把selector当数组index。74401a真实容器规则及对象生命周期仍未闭合。
- 74cf86的完整24字节证明它返回对象+62D的**unsigned byte**，不是NPC+15C，也不是装备模板ID。5ca6ff第一次读取该类型==1时，先将saved sourceE2 sign-extend加到local270，再读取targetE1并sign-extend减去，均64位wrap。即便saved E2为0，只要此前由source90开启门且类型1，也会读取/扣减targetE1。
- 接下来无论第一次类型是否1，都读取source属性33，再第二次调用74cf86。执行32位算术右移source33，移位数取第二次类型的低5位，再与1判断。原CPU将32、64等类型的移位数折回0；不能以类型>=32就直接认为掩码不匹配，也不能缓存第一次类型覆盖第二次读取。
- 掩码命中后才读source91。仅91==0替换为100，负值不替换；计算wrap32(saved source90×该比例)，signed向零除100后sign-extend，加进当前64位local270。这里没有额外max0，source90也不重读。注意sourceE2/90是早先保存值，而E1/33/91是后到达时读取。
- [71f098 RangeDamageReduce](feature-gaps/damage-equipped-object-20261108/71f098.asm)生产E1，[71f104 RangeDamageIncrease](feature-gaps/damage-equipped-object-20261108/71f104.asm)生产E2，[720150 AddWeaponDamageV](feature-gaps/damage-equipped-object-20261108/720150.asm)生产90，[7201bc ExertDamagePointP](feature-gaps/damage-equipped-object-20261108/7201bc.asm)生产91。四者mode0均调用60abe0(index,value,mode1)，非零mode先32位neg(value)再加写，无正数门、百分比夹限或写后修正。它们证明业务写入方式，不证明效果注册和值装载已接入NPC。

差距结论：这一段不能用“有武器就加伤害”的临时规则冒充原版。有限恢复可明确分离保存的两个属性、实时对象查询、两次类型读取及后续属性读取；未知容器或实际owner前置仍须停止，不能假定无装备来跳过全部调用。已同步技能路线，尚未宣布装备链或695最终伤害闭合。

## 160. 装备格查询会拒绝相邻重复ID，不能以二维数组直接取值替代（静态取证）

本批核验[74401a与76997c两个完整FDE、358字节](feature-gaps/equipment-grid-anchor-20261108/SOURCE_PINS.json)。新导出[74401a全部221字节](feature-gaps/equipment-grid-anchor-20261108/74401a.asm)，复核第159节137字节调用者，补上技能装备金额门的实际容器读取语义。未执行原GS。

- 74401a(this,x,y)首先检查this+0的格数据指针，空返回-1。然后依次signed验证x>=0、x<this+C、y>=0、y<this+10；失败返回-1。不是缺项一律0，也没有读取目标格后再检查坐标。
- 有效坐标计算DWORD线性索引i=wrap32(width×y+x)，将i sign-extend后乘4定位数据。先读cell，signed<=0返回0；正数时重新读同cell存为ID。两次读在可变容器模型里不能无条件合成一次。原算式没有分配长度或整数溢出校验，有限恢复若新增安全域须明示，不得伪称原代码已有。
- 保存ID后，若i>0就读线性前一格data[i-1]；等于ID立即返回-1。这里仅检查i>0，**没有x>0门**，因此x==0且不是首行时也会读上一行末格。不能按通常二维左邻居逻辑擅自加x>0条件。
- 前一格不相等（或i<=0）后，再判断i>=width；满足才读data[i-width]，等于ID亦返回-1。不相等才返回保存ID。这是先前一线性格、再上一行同列的重复占格排除，不是搜索后续格、取最小ID或去重后随便返回一个值。
- 76997c在receiver实际调用中传this=owner+3A8，内部以this+68为网格调用74401a(grid,0,2)。因此正常非溢出width>0,height>2时i=2×width；仍会检查前一行末格与前一行首格是否同ID。不能用“武器槽2”直接映射到固定item数组下标来替代这个真实查找。
- 返回的格ID只有signed>0才用于this+2A0+20×ID+8查询，并且该DWORD必须signed>0，重新读回后才成为上游item manager查询的键。74401a返回-1与0在此调用者都变成0，然而它们在格读取器本身是不同结果；有限组件应保留边界而非全局合并。

差距结论：目前可恢复显式已持有有效网格→锚点ID→条目值的只读组合，但真实网格填充、20字节条目生产、生命周期与item manager有效性仍未闭合。新增安全域不得把错误网格默认当空，正常失败也不能自动创建物品。已共享技能路线，无背包功能修改或Host运行。

## 161. 内力代伤涉及double→float舍入与真实属性扣减，不能写成纯整数比例（静态取证）

本批核验[四个完整FDE32752字节及两个double常量](feature-gaps/damage-mana-replacement-20261108/SOURCE_PINS.json)，聚焦5ca8d1..5caa7b，新增三生产者330字节。原ELF映射确认13939B0字节00000000000059c0是-100.0，13939B8字节000000000000f03f是1.0；未执行原GS。

- 到达前置为前述local270 signed>0且effectID10/11/9。随后先targetB4→local1B0，再targetB3→local1AC；只有B3>0且B4>0才进入5ca92b，不读取1E5/0F也不扣减的失败门须保留。
- 成功后读target1E5，转换成double，除-100.0再加1.0，随后cvtpd2ps收窄至float保存。float小于0则改正0；再将原B4以cvtsi2ss转float，与该因子作mulss，最后cvttss2si向零转int32，覆盖local1B0。不是全程double，也不是wrap32(B4×(100-1E5))/100。实际SSE舍入环境与越界/异常语义不能用不受控宿主强转冒充；有限恢复应明确其支持域和舍入条件。
- 接着才读取target属性0F保存当前资源。分子为signextend(新B4)×local270的64位wrap结果，分母为signextend(wrap32(10×原B3))，执行signed64除法后只取商低DWORD存local1A0。因为原B3为正int32，10×B3的wrap结果不会为0或-1，但可能为负；不要擅自改成64位正分母10×B3。
- local1A0只与刚读取的0F作signed比较，若商低DWORD>0F才截到0F，并没有额外max0。然后按wrap32(local1A0×原B3) signed除10，sign-extend结果，从64位local270减去。之后才32位neg(local1A0)，调用60abe0(target属性owner,0F,负量,mode1)。这是真实资源写入，不是返回“应扣内力”就算执行完成；也不能在特殊输入域自行保证它一定减少资源。
- [715ae6 ManaReplaceDamagePercent](feature-gaps/damage-mana-replacement-20261108/715ae6.asm)对应B3，[715b52 ManaReplacePercentDamage](feature-gaps/damage-mana-replacement-20261108/715b52.asm)对应B4，均mode0加value，非零mode先32位neg再加，底层60abe0 mode1，无本地百分比限幅。
- [7257f0 NerfManaReplacePercentDamage](feature-gaps/damage-mana-replacement-20261108/7257f0.asm)对应1E5，但它额外要求value signed>0，否则连写入都跳过。符合门后才按模式加value或其32位负数。不能把三者套为完全相同的生产规则，也不能把非正撤销输入解释为清零。

差距结论：这段有浮点舍入、混合位宽、先算金额后调用资源writer的连续语义。可在明确有限输入和真实属性owner上恢复，但0F真实资源生命周期、生产者注册/配置及后续player关联业务仍未闭合。未把简化比例或合成资源演示宣称为原版695实战，证据已同步技能线。

## 162. 终端概率前的五行矩阵缩放有不同窄化点，不能统一乘系数（静态取证）

本批核验[完整receiver32422字节、49字节原矩阵与三个double常量](feature-gaps/damage-series-terminal-20261108/SOURCE_PINS.json)，范围5cb2f0..5cb7a6，终点接已核验终端概率门。GOT1E8D708的GLOB_DAT实际指向g_SeriesArrib@1E958C0，符号大小49；[原文件初始矩阵](feature-gaps/damage-series-terminal-20261108/g_SeriesArrib.initial.bin)按7×7字节存储。此为文件初值，未证明live进程未改表，不默认任意输入索引有效。

- 先读target9B。等于6才读source143，signed>0则再次读取143，以sign-extend因子乘64位金额（wrap）后signed除100，直接到5cb7a6，不再查矩阵。第二次值可能不同，不能把第一次缓存为倍率。
- 未走上述覆盖时重新读target9B；若仍6且effectID==9，或仍6且effectID!=9且source102非零，则跳过全部矩阵缩放。target9B!=6不读source102。其余进入5cb3f5。不要把属性9B读值一次缓存覆盖全部后续查询。
- local318非零时直接读矩阵[row=local31C,col=新读target9B]，unsigned byte作为64位因子乘金额、signed除100后保存完整64位结果。local318为0但local31C非零且它等于新读target9B时，重新读9B查表，同样保存64位商。两路径均不把系数>100特殊处理。
- local318为0且local31C非零、与目标9B不同时，另一次读取9B查表判断unsigned byte>100。成功时金额先转double保存，再次读取9B并查表，以“((此次系数-100)×0.4+100)×保存金额/100”按原顺序double运算，cvttsd2si转**int32**再sign-extend保存。失败时再次读取9B查表，64位wrap乘、signed除100，但最终5cb69e的cdqe把商低32位重新sign-extend。此路径与前两条完整64位商明显不同。
- local318==0且local31C==0时读取source9C作为row，再读target9B作为col，保存一个unsigned byte。系数>100则按“((系数-100)×0.6+100)×double(金额)/100”，最后同样int32转换再sign-extend；系数<=100则64位乘除后在5cb79d窄化至signed低32位。此处使用保存系数，不像上一分支再次查表。
- 原常量13939C0=100.0、13939D0=0.4、13939D8=0.6已按ELF段映射核验。不能把0.4/0.6改成整数百分比、把double中间运算重排，或把cvttsd2si当64位转换；SSE转换越界与舍入环境需有限实现明确支持边界。
- 矩阵寻址为signextend(row)×7+signextend(col)，指令未做0..6范围检查；原文件49字节不授权读取越界。安全恢复应在访问前拒绝不支持索引，而不是取模、clamp或默认100。local318/31C实际来源、143/102/9C生产与live矩阵装载仍需独立闭合。

差距结论：已经把一个直达终端概率门的重要前段拆成精确路径，但不表示上游所有player资源/关联分支已闭合。技能路线可恢复明确到达5cb2f0的有限组合，保留真实读取次数、浮点/整数宽度及表身份；不能将任意processedAmount直接接HP。证据已共享，无原GS执行。

## 163. 矩阵行选择使用libc rand而非百分比随机门，特殊行7另取NPC属性（静态取证）

本批核验[三个完整FDE32703字节及16字节PLT](feature-gaps/damage-series-inputs-20261108/SOURCE_PINS.json)，补足local318/31C来源以及143/102的真实生产入口，不执行原GS。

- 5c5e37先调用skill虚槽10(selector3)保存local31C。随后读取source139，仅signed>0才调用44bee8，再重新读139，执行signed32除法，以余数+1覆盖local31C。实际PLT44bee8经JUMP_SLOT1E8EE18绑定rand@GLIBC_2.2.5，不能替换成已恢复的4d4a00/f628c6百分比随机接口，亦不证明其历史种子或当前全局状态。
- 139的第一次读取只提供门，第二次值才作除数；若第二次变为0仍会触发原idiv异常。有限模型若要求稳定快照或拒绝该状态须明示。不应因第一次正数就省略第二次读取，也不能先rand再判门。139<=0时不消费这个rand，保留skill selector3结果。
- 5c5ec1先将local318设1；如果此时local31C==7，则读取source9C替换local31C并保留318=1。否则318改0。**318不是“使用随机”标记**：无随机但skill返回7也设1；发生随机但结果不是7也设0。替换后的9C即便仍等于7，原代码也不再递归替换或清标志。后面的矩阵边界仍须安全验证。
- [7212f8 GhostKiller](feature-gaps/damage-series-inputs-20261108/7212f8.asm)写source102的业务入口：mode0调用60abe0(index102,1,mode0)，其他模式直接设0。它完全忽略传入value，不按value>0准入，也不是引用计数增减。多个重叠效果撤销是否应恢复其他状态不在此函数实现，不能擅自改为累计。
- [72687c YinDamagePer](feature-gaps/damage-series-inputs-20261108/72687c.asm)对应143，先要求value signed>0，否则不读不写。mode0直接60abe0(143,value,mode1)，无100上限；非零mode加32位负value，然后读取143，负值才用mode0清0。激活不做相同归零或上限检查，不能实现为无条件clamp。
- 结合第162节，这两个属性分别控制目标9B==6时的143重读倍率覆盖与102矩阵跳过。生产者已证不等于真实NPC当前值已知；139/9C实际业务写入、skill selector3的原对象来源与矩阵运行时装载仍需独立证据。

差距结论：可将local318/31C建立为有真实前置和随机接口身份的有限状态，而不是任意两个参数。未经真实源状态闭合，不能用默认9C或自造seed把矩阵证明成实战执行。已共享技能路线，无Host或AI运行修改。

## 164. 伤害转内力先写资源再读上限，不减少本段伤害金额（静态取证）

本批核验[三个完整FDE32634字节](feature-gaps/damage-to-mana-return-20261108/SOURCE_PINS.json)，新增B5/139业务生产者212字节，重点5cb1bb..5cb2f0资源顺序。未执行原GS或接入实际玩家资源。

- 明确到达5cb1bb后先读targetB5，仅非零才继续，负数也会进入。随后重新读取B5，与当前64位local270作sign-extended因子的64位wrap乘，signed向零除100，再只取商低DWORD为local13C。不能用第一次值替代第二次读，不能保持无限宽商。
- local13C恰好0才改1；负数保持，不是max(1,值)。接着调用60abe0(target属性owner,0F,local13C,mode1)。本段没有减local270，因此不是把部分伤害转移掉，也不是与前述B4/B3代伤共用同一算式。
- 写资源返回之后，依次读取target0F和0E，signed比较0F>0E；满足才再次读0E，再用60abe0(0F,第二次0E,mode0)覆盖。不能预先拿一个上限做min再只写一次：原代码先执行加写和副作用，判断后才可能第二次设置，而且两次上限读取可不同。
- 此段无显式资源下限归零，也没有假设0E非负。60abe0自身的实际饱和/保护域应复用已恢复的writer；如果有限writer尚不支持0F，不可先修改金额或造资源结果后宣称执行完成。未进入前置玩家业务的路径可能直接跳5cb2f0，因此不能把这段当每次命中无条件回内力。
- [71ae6c DamageToMana](feature-gaps/damage-to-mana-return-20261108/71ae6c.asm)生产B5：mode0以60abe0 mode1加value，其他模式32位neg后加写，无value>0门、百分比夹限或写后修正。这解释了receiver保留非零而非正数门的必要性，但不证明任意NPC实际持有该效果。
- 同批补齐第163节139来源：[724cfc RandomSeriesAttack](feature-gaps/damage-to-mana-return-20261108/724cfc.asm)在mode0直接60abe0(139,value,mode0)，非零mode直接设置0。没有value正数门，也不是叠加计数；receiver自行用139>0决定是否调用libc rand。不得将其改为重叠效果引用计数或预先夹到7。

差距结论：资源返回、内力代伤与伤害金额是不同持有状态，必须按原顺序处理。当前补上可实现的B5资源写入/重读上限和139生产者，真实0F/0E生命周期、效果注册以及5caa7b后的玩家关联路径仍未闭合。证据已共享技能路线，不宣称原版695实战完成。

## 165. 关联对象分摊先分类再逐个扣血，失效目标不重算分母（静态取证）

本批核验[五个完整FDE32856字节](feature-gaps/damage-associated-share-20261108/SOURCE_PINS.json)，补内力代伤之后5caa7b..5cae3c的关联对象路径。新增四个依赖/生产者434字节，复核完整receiver；不执行原GS。

- local340为空直接跳5cb1bb，不能构造空玩家对象继续。非空时仅当local270>0且52cf82(local340+68C8)非零才继续；再读target16C，非零才进入，负值并未在receiver门排除。失败转5cae3c的另一关联业务，不等于整个receiver返回。
- [52cf82](feature-gaps/damage-associated-share-20261108/52cf82.asm)用容器begin/end指针差作对应84字节元素计数运算；[52cfbc](feature-gaps/damage-associated-share-20261108/52cfbc.asm)返回begin+84×index，不自带bounds检查。循环每轮重新查询size，比较使用返回低DWORD与int32下标的signed关系，不能默认为固定不可变数组快照。
- 第一遍读取每条entry+8作为key，经[5d716e](feature-gaps/damage-associated-share-20261108/5d716e.asm)分类，调用者对AL作signed byte扩展。5d716e先52c6da存在判断，存在才52cb32取value+20字节，否则返回-1。0、1各记一组，其他值（包括缺项-1）都记第三组；不能把缺项直接丢弃。原manager两依赖未在本批闭合。
- 计数结束优先选择有成员的组0，其次组1，否则组2，不是最多数量或随机一组。以signextend(此前16C)×local270的64位wrap乘/signed100，取商低DWORD为剩余分摊预算local190。即使预算0，后续也不提前停止。
- 第二遍重新读entry+8并重新分类，匹配所选组才再取同index条目的DWORD+0，用global+12A9E8经4bb42e解析接收伤害的NPC。对象空则只继续下一个index，**不减少所选组计数、不减少预算，也不重新分组**。不能先过滤所有失效对象再平均分配。
- 对象非空时，以当前signed32预算/当前组计数做idiv得到本次份额。先32位neg份额，再60abe0(该NPC属性owner,2,负份额,mode1)实际写血量。调用返回后才依次预算减份额、组计数减1、原target的local270减signextend(份额)。这是顺序可见的副作用，不能先扣总金额或当作只读分配清单。
- 随后构造10字节消息：byte35、DWORD=4b9eca(该NPC)、DWORD=本次份额、末byte2，经64844a(global+2950,该NPC,packet,10,100)调用后才递增index。这里只证明生产/调用，不证明实际网络交付。该回调与writer可能影响后续读取，因此不得默默缓存第二遍对象或下标列表。
- [728e30 DamageApportionmentRateForRevivals](feature-gaps/damage-associated-share-20261108/728e30.asm)是16C真实生产者：value>0才执行；mode0加value后读回，>100才设100；其他模式加负value后读回，负才设0。不是统一clamp任意初值，尤其receiver的非零门不能据此删除负输入路径。

差距结论：有限恢复需要同一持有容器、真实对象解析、属性2写入与通知依赖，不能仅实现一个平均伤害公式。未知live关联生产、可变容器/重复对象、完整HPwriter及下一5cae3c业务均保留边界；本批未把无对象或回调桩当作实际扣血闭环。已同步技能路线。

## 166. 队友分摊16D打包范围与比例，预算扣除不等于实际分发总和（静态取证）

本批核验[三个完整FDE32624字节](feature-gaps/damage-team-share-20261108/SOURCE_PINS.json)，补5cae3c..5cb1bb队友分摊和真实16D生产者，不执行原GS。

- 在local340非空的既有调用域内，5cae3c要求当前local270>0，读target16D非零才继续。取16D低16位作为无符号比例，sign-extend后与金额作64位wrap乘/signed100，取商低DWORD为预算；预算signed<=0跳过。高16位用逻辑右移取得无符号范围，不是signed short，也不是把整个16D当百分比。
- [53b546](feature-gaps/damage-team-share-20261108/53b546.asm)查询local340+5F28：其byte+8必须恰1，DWORD+0必须signed>0，重新读该ID经global+12A9F0→5414aa查队伍，空则返回0。不是只判断任意非零队伍状态，真实manager存储与装载仍未闭合。
- 队伍非空后，按index0..7读取team+166+2×index的signed WORD成员ID。ID>0且不等于4dcef4(local340)才继续；成员字段会再次读取用于玩家manager global+12A9E0的4d4f3c查找，再经4e3452取NPC。NPC非空且其16D非零，再用双方NPC+0C经4ca0a4取得距离，signed距离>=0且<=前述高16位范围才保存NPC指针。原码没有额外去重成员或指针。
- 此处先扫描全部8个槽并缓存合格NPC指针，与第165节一边查找一边扣血不同。若人数0跳过；否则份额=预算/人数的signed32商，仅商==0时改1。之后各成员固定用同一个份额，不逐人重算剩余预算，不补齐最后余数，也不在扣血前重新查成员资格。
- 每人先60abe0(缓存NPC属性owner,2,32位负份额,mode1)，返回后构造10字节35消息：该NPC的4b9eca身份、DWORD份额、末byte0，经64844a(global+2950,NPC,packet,10,100)调用。所有成员调用结束后才从原local270减signextend(原预算)，不是减“份额×人数”。例如预算1、两成员各得1，原金额只减1；预算5、两成员各得2，原金额减5。不能用守恒分摊算法偷偷修正原行为。
- [71a4b2 DamageApportionmentRateForTeammate](feature-gaps/damage-team-share-20261108/71a4b2.asm)是真实16D生产者：仅输入value signed>0才执行；mode0以60abe0 mode0覆盖整个打包值，非零mode以mode0清0。它没有分别校验低16位比例或高16位范围，value<=0时连撤销也不执行。不能把它替换成两个独立叠加属性。

差距结论：同一receiver里关联对象分摊与队友分摊是不同生命周期和舍入合同。有限实现须明确缓存指针有效性、实际HPwriter和通知依赖，不能自行去重、补余数或把stub消息视为交付。真实队伍生产及NPC生命周期仍未恢复，证据已共享技能路线。

## 167. 队友距离检查重查NPC池，扣血仍用此前缓存对象（静态集成核验）

本批复核[两个完整FDE32878字节](feature-gaps/damage-team-distance-binding-20261108/SOURCE_PINS.json)，复用现有[Distance companion](reverse/gs-ai/distance-companion/README.md)，不重复声称恢复新距离函数。重点是第166节队友筛选与已有距离组件之间尚未闭合的真实对象绑定。

- 5cb02c先读取此前candidate NPC+0C，再读receiver target+0C，作为4ca0a4的第二/第一索引参数；并不直接传两个已持有NPC对象。4ca0a4依次两次读取全局root及root+12A9E8，各自调用4bb42e解析索引，即使索引相同也不合并查询。
- 两次解析皆非空才比较两个新对象+74；不同返回-1。任一解析为空则跳过world比较，但接下来仍解引用+7C，**没有空对象返回-1的保护分支**。有限实现应明示有效对象域或Unsupported，不能把故障路径伪装成原版正常“不在范围”。先前candidate非空也不能证明两次新解析永远非空。
- 同+7C区域路径按原顺序读取格坐标与分数，轴差为wrap32((cellA-cellB)<<5)+SAR10(wrap32(fracA-fracB))，不是先分别截断两边分数再相减。平方和仍32位wrap，之后signed int转float，再转double送外部sqrt，最后cvttsd2si转int。不能用无限精度平方或普通双精度欧氏距离替换全部语义。
- 不同+7C区域调用5ffc8a两次取得世界位置，其字段/区域数据另行读取，不能复用前面world与region比较的快照。既有companion已经保留这些读取依赖；44b538仅已证明导入sqrt@GLIBC_2.2.5，并未恢复历史libm实现、运行浮点状态或异常行为。
- 5cb058对返回值signed<0直接拒绝，再signed比较高16位范围；合格后5cb077存入待扣血数组的仍是进入距离函数之前保存的candidate指针。**距离函数重新解析对象，不返回对象供替换缓存。** 如果对象池发生变化，不能擅自把被测量的对象与最后扣血对象强制合为同一快照，也不能宣称生命周期已证明稳定。
- 同一个receiver里5c783c、5c7aba及5c80dd的距离调用随后仅用signed `>200` 排除，没有本段的负值检查。这些前置效果门不能被统一成“0<=距离<=200”的通用辅助函数；已证跨world返回-1在该单独比较上会通过，但不代表后续效果一定执行，其他准入仍要按各路径核实。

差距结论：可复用已有原距离组件，但真实NPC池重查、缓存指针寿命与外部sqrt仍须明确绑定。此处补的是receiver调用域和对象身份差异，不是新造第二套距离算法，更不是队友分摊已接入Host。已同步技能路线；没有编译或执行原GS。

## 168. 关联分摊分类以无符号键查存在，再进入可构造缺项的读取器（静态取证）

本批核验[25个完整FDE1546字节](feature-gaps/damage-association-class-lookup-20261108/SOURCE_PINS.json)，补第165节5d716e的真实容器读取依赖；不把字段读取恢复当作业务配置已加载。

- 52c6da先取得end，再52ca72→52d0c4查找，最后52cab2比较iterator节点指针是否不同。底层52dca2从容器+10的根开始，以容器+8为end候选；节点键位于node+20，左右子指针分别+10/+18。45d3a8用DWORD读取和setb，故键排序是**unsigned32**，不能将大于INT_MAX的键改成负数排序。
- 52dca2沿树找第一个不小于查询键的节点；52d0c4再检查end或“查询键小于候选键”，不相等返回end。没有只看lower_bound非空就认定键存在，也没有将缺项映射成key0。
- 5d716e存在判断失败直接返回-1，不调用52cb32、不生成默认条目。存在才把原key地址传给52cb32，后者重新执行lower_bound/end/比较，不能直接复用先前找到的iterator。
- 52cb32在本次缺项分支先清零0x1B4字节临时value，再调用52cad4初始化其中+178成员，构造键值对并通过52d536尝试插入，清理临时对象后返回iterator的value地址。已有相等键路径不清零、不重新初始化。此处证明它具有构造/插入分支，而非纯只读find；插入及内嵌容器的完整分配、异常和复制语义仍未在本批闭合。
- 52d1e6返回node+20，52cb32再加8，所以映射value从node+28开始；5d716e读取value+20字节，即node+48。函数内部movzx不代表业务分类为无符号：第165节receiver把返回AL作signed扩展，因此0xFF仍归“其他”组，与缺项返回-1在分类上相同。

差距结论：稳定且已存在的真实映射可以支持有限分类读取；缺项应保留原存在门的-1，不能为方便用GetOrAdd把它变成组0。前后两次查找不是原子事务，若允许可变容器必须保留第二次读取的边界，不自行承诺线程安全或补项成功。真实value+20生产者、装载与关联列表生命周期仍待证实，当前不以零初始化临时值冒充真实NPC分类。已共享技能路线，无Host或原GS执行。

## 169. 关联分摊分类来自尸体复活表CorpseType，不是NPC kind（静态取证）

本批核验[两个完整FDE3626字节](feature-gaps/damage-association-class-producer-20261108/SOURCE_PINS.json)，并固定[原始配置与字符串来源](feature-gaps/damage-association-class-producer-20261108/SOURCE_RESOURCE.json)。原gs提交的settings/skill/corpse_revival.txt为19477字节、blob81fa1b4784d39b491213bea3c47a21a3a383cda2；保留原始GBK/制表符字节，不执行原GS。

- 94ca38通过f5a0d4加载原字符串路径 `\settings\skill\corpse_revival.txt`，保存文件对象至manager+60；返回空时记录失败并返回0，不能把空表当加载成功。后续从row2开始遍历文件接口提供的行范围，完整循环门见94d55b。
- 每行临时记录从rbp-1F0开始。按列名NpcTemplateName读取最多0x20字节至记录+0；再以虚槽48按列名CorpseType、默认参数0读取整数至临时DWORD，94cbad仅把AL写入记录+20。不是NPC kind、AIType、技能family或从模板ID高位推导的分类。
- 94d4b9把记录起始名称传给4b306a(...,0)，返回DWORD作为映射键；再52cb32(manager,&key)取目标value，95599e复制记录。9559d4..9559e0明确从源+20读BYTE并写目标+20，闭合至第168节5d716e读取同一字段。名称到key的完整4b306a算法仍未在本批恢复，不能用自选hash或表行号代替。
- 原始表共有175个数据行，CorpseType文本计数为0共53行、1共120行、2共2行。这只是固定原文件内容，不证明运行时所有行成功读取、键无碰撞或每个对象已注册。数据统计不绕过KTab转换、名称编码/截断及map赋值语义。
- 52cb32已有键返回原value，紧接95599e赋值，因此加载遇相同实际key时会执行覆盖路径，不能套用其他模板manager的first-wins规则。此处未证明完整value内嵌容器赋值、异常处理与实时装载时序全部可移植。

差距结论：现在可将关联分摊的0/1/其他组与真实CorpseType列对应，避免使用NPC本体kind或默认组0。真实名称键算法、玩家68C8条目生产/回收与NPC对象绑定仍须继续闭合；只加载这张表不能宣称关联伤害已经在Host运行。已把原表路径、字段写入链及边界共享技能路线。

## 170. 复活分类名称键按原GBK signed byte累计，原表存在重复名称（静态取证）

本批核验[4b306a与f64d1c两个完整FDE430字节](feature-gaps/damage-association-name-key-20261108/SOURCE_PINS.json)，提供[可复现原表名称投影](feature-gaps/damage-association-name-key-20261108/project_names.py)及[结果](feature-gaps/damage-association-name-key-20261108/raw-name-projection.json)。这是读取原始数据后的高层公式核对，不运行或模拟原GS二进制。

- 4b306a输入为空指针或首字节NUL时直接返回0，不执行末尾xor。非空时计数、累计值从0开始；调用者mode0先strcpy至局部缓冲，再f64d1c只把ASCII A-Z加0x20。其他字节不变，不是Unicode casefold，也不是把GBK解码后重新编码UTF-8计算。
- 循环到首个NUL为止，位置从1起。每个byte按signed int8扩展，与位置作32位乘，加当前累计值后wrap32；若该结果按unsigned32比较>=0x8000000B，减该常数一次。再乘-17并wrap32，继续下一字节。最终xor0x12345678。非零mode使用原输入字节而不复制/小写；原表加载调用的是mode0。
- 原始175行名称均无内嵌NUL，最长12字节，均能容纳于加载器0x20字节名称缓冲含终止符。因此此固定数据投影无需猜测长名称截断，但仍不证明实际KTab转换配置或原strcpy越界域安全。
- 对固定GBK原始名称投影得到174个不同键。原文件第40、41行均为“大黄蜂”，名称字节完全相同、key96c53d2a、CorpseType均0。这是重复名称而非发现不同名称的hash碰撞；结合第169节赋值路径，不能将175行直接视为175个唯一映射对象，也不能擅自改为first-wins。
- 脚本检查固定源blob、空/NUL输入、ASCII大小写一致和高位signed byte示例，并输出全部行号、名称原字节、key及CorpseType。先前手写ASCII预期值录入错误已在本次验证中发现并修正；最终脚本通过，未把失败断言当作已完成验证。

差距结论：名称到分类键的原字节公式已可供技能路线独立实现。原KTab读取与转换、加载成功时序、玩家68C8条目创建/删除以及NPC身份生命周期仍需真实衔接，不能只凭这份投影宣称695关联分摊在游戏中可用。

## 171. 复活关联条目持有索引与身份，追加先于NPC反向归属写入（静态取证）

本批核验[七个完整FDE9816字节](feature-gaps/damage-association-list-create-20261108/SOURCE_PINS.json)，固定94d6c2创建业务、84字节追加及94f662撤销入口。只分析原始代码，不调用创建或冻结NPC注册链。

- 94d6c2前置要求分类key存在、玩家非空、玩家NPC可解析、技能对象查询成功；玩家68C8数量以unsigned64比较>4时走失败路径。此门允许已有4项继续，但不能因此声称全局最多5项，其他入口和回调尚未闭合。94d952调用4cb242并传kind参数13；返回空退出，非空才继续大量属性/技能初始化。本批不把该调用当已安全恢复的构造器。
- 明确到达94f49e后，临时84字节条目+0由4d48bc读取新NPC+0C索引，+4由4b9eca读取新NPC+08身份，+8为传入的分类名称key，+C为技能WORD、+E为等级byte，+10..53复制此前本地数据。不是直接保存NPC指针，也不把+4误当模板key。
- 94f580把条目交给955efc(player+68C8)。有剩余容量时9562f6复制0x54字节到当前end，返回后end加0x54；容量满则经955fb2和95637e走扩容路径。没有按索引/key去重检查。完整扩容体已固定，但其分配和异常子依赖未全部闭合，不声称当前有限托管列表与native分配失败等价。
- 追加返回后，才分别重新读取owner NPC索引和身份，写入新NPC+E8/+EC，再调用64a1ae通知、扣player68E0、调用94fa1a和4e03b2。不能先把双向关系当原子建立再追加；任一未知后继不能被静默替换为成功。HP初始化和1840期限写入在追加之前，期限存在负值常量-1、帧数加显式值和skill selector20×18加帧数三路，非统一墙钟秒数。
- 94f662接收空玩家返回0；非空按实时size和index遍历68C8。每项先用entry+0解析NPC，要求非空且NPC+15C恰13，再读取NPC+08身份，并重新取同index entry+4比较。只有身份相等才将NPC+1840设置0。索引复用到另一身份不会在此被置零，也不是仅看kind13就撤销。
- 遍历后94f662调用4f4736(player+68C8)，再设置68E0=68E4并调用94fa1a后返回1；4f4736完整语义和之后world清理仍待证实。本段未直接执行NPC析构、区域unlink或索引归还，因此不能把1840=0或列表处理当成即时销毁。

差距结论：现在能把真实条目布局与伤害分摊读取对应。第165节伤害路径用entry+0查NPC，没有复用这里的entry+4身份核验；不得为了“更安全”暗改原伤害规则，也不得因此假定原池永不复用。实际迁移应明确新安全域和生命周期协议，当前仍不宣称真实关联创建/撤销/伤害已在Host闭环。已同步技能路线。

## 172. 复活关联撤销先返还并通知再删列表，清空不释放NPC池（静态取证）

本批核验[17个完整FDE1627字节](feature-gaps/damage-association-retire-20261108/SOURCE_PINS.json)，补第171节清空依赖与单项94f796撤销顺序。未执行原GS或进入冻结注册/追击链。

- 4f4736取vector begin后调用4f6f50，经过4f67a8、4f9e9e至4fcfae的元素销毁链最终无操作，返回后把end写成begin。不会释放backing capacity，不调用NPC析构，不归还NPC池索引。因此94f662的列表清空可以与仍待world处理的NPC并存，不应改成逐项即时销毁。
- 94f796按传入索引解析NPC，要求非空、kind13、E8 signed>0且EC非零；再按E8查owner NPC并比较其08身份与当前NPC的EC。owner缺失或身份不匹配直接离开，不先清E8/EC、不强行修正列表。owner存在后5ffb94取玩家，空也退出。
- 按begin到实时end迭代玩家68C8，比较entry+0与传入索引，遇首个相等项即停止；未找到则不修改。该搜索没有第171节批量撤销时的entry+4身份检查，也没有删除全部重复项。不能把三个不同调用者的身份规则合成同一过滤器。
- 找到后先将目标NPC+1840置0，再读取条目+E作为signed byte等级、+C作为unsigned WORD技能ID，经6c0140查询技能。技能为空仍继续后续通知/删除；非空时先保存player68E0，重读entry等级调用skill虚槽18 selector26，把返回值与此前68E0作32位加写。不是固定退回1，也不是读创建时的缓存费用。
- 接着调用94fa1a，最后才956068删除该iterator。94fa1a只在玩家NPC存在且D2恰0x14时生产资源文案，经64e25a发送请求；其他域返回但仍继续删除。它不是world对象注销函数，也没有证明网络实际交付。回调先于删除，不能将其提前挪到删除后以隐藏仍可见条目。
- 956068在非末尾时交给956861搬移后续区间，然后end减0x54，调用9568b2→9568a8处理旧尾，后者无操作。完整入口已固定；区间搬移子依赖仍未闭合，不把未知实现冒充swap-last，也不声称所有异常/迭代器失效行为已恢复。

差距结论：关联列表删除、NPC期限置零、world回收是不同阶段。当前已证明空列表不意味着NPC已销毁；伤害分摊看见何种列表/对象取决于真实调度顺序。后续需追1840消费与world消息，不能用托管字典remove替代原NPC生命周期。已共享技能路线，本批没有实战闭环声明。

## 173. NPC期限由region遍历消费，关联撤销先于OnRemove与池索引释放（静态取证）

本批核验[四个完整FDE3322字节](feature-gaps/npc-expiry-region-removal-20261108/SOURCE_PINS.json)，将1840置零接到实际region消费和删除入口；不执行原GS、不修改当前AI/注册入口。

- 6ce6a4的region+8侵入链每轮先保存next，再以node+18索引解析NPC。4b9eee返回非零则不走此到期门；否则先读1840判是否-1，再重新读1840与全局root+1C比较。只有signed期限<当前帧才到期，相等不删，-1保留。故置0不意味着当前调用立即删除，frame0时也不满足；不能改成<=或墙钟计时。
- 到期且kind13，先94f796处理关联列表及资源，返回后5cf376，再经4ca324(index,1)处理实际删除，之后沿此前保存的next继续。94f796未找到匹配关系也不会令该调用者停止后续删除。真实region活动准入仍由外层world调度控制，不保证每帧访问每个NPC。
- region+38另一侵入链也在1840!=-1且signed<帧时调用5cf376和4ca324，但没有第一条链的4b9eee排除和kind13→94f796分支。不能仅凭相同期限字段把两条链合并，或无条件在所有到期删除前补关联撤销。
- 5cf376检查NPC+1100，非零时调用7edc15脚本入口；失败记录日志返回0，成功返回1110是否非零，无1100则返回1。**这两个region到期调用点都未检查其返回值**，正常返回后继续4ca324。不能把回调返回0解释为取消删除；异常或未返回也不能当作正常通过。
- 4ca324先验证正索引且小于全局容量，重新解析NPC，空则退出。world74、region7C非负且参数非零才先生产29移除通知并调用region6cf0d2，随后还有类别/占用处理。无论跳过该条件块还是正常走完，尾部仍读取NPC身份，处理this+12A880的UID映射，调用5a998c，然后4d5000(global NPC pool,index)。消息生产不等于客户端已接收。
- 4d5000再次检查索引范围，以池+0C分块参数计算块号/余数，调用f6132e验证槽；有效才调用已固定的[f6108e索引释放](feature-gaps/missile-release-20261108/f6108e.asm)。之后查询块计数，为零时池+14递增，再返回1。该调用发生在5a998c之后；不能先释放再调用对象清理，不能把它当作仅排一个将来回收消息。

差距结论：已经找到期限→关联撤销→回调→区域移除/对象清理→索引释放的真实调用顺序，而不是以列表remove猜测销毁。5a998c全部业务副作用、区域占用及可变对象池的完整安全域仍需继续核验；当前证据不构成可直接启用的Host生命周期实现。已共享技能路线。

## 174. NPC池释放前先撤销持有效果，再清索引、身份与反向归属（静态取证）

本批核验[三个完整FDE3067字节](feature-gaps/npc-reset-before-pool-release-20261108/SOURCE_PINS.json)，固定5a998c及首段606ee2、5ffada，补第173节真实池释放前的副作用边界。

- 5a998c最先调用606ee2(this+1C0)，返回后才调用5ffada(this)。5ffada清NPC+0C索引、+E8/+EC反向owner关系、+D8/+E0以及+70起0x3C字节位置域，随后+94写0x20，并清名称等其他字段。不能在持有效果撤销之前把NPC身份/归属先置空。
- 606ee2进入时先60df58(attrOwner,1)，其完整业务仍需另证；之后分别处理attrOwner+AC8和+B58两个侵入链，每次从当前head重取，不是save-next遍历。active36非零则先清36，再将节点+3C记录、signed byte34、DWORD18/38及owner+A90传给710bfe撤销调用，保留显式参数与调用顺序。
- 每个节点的撤销正常返回后才4f2344解除链接，再调用该节点vtable+8释放；没有active也仍unlink/释放。完成第一链才处理第二链。回调能改变head，不能先缓存整个列表或先批量unlink再补撤销，也不能仅调用之前恢复的单项60c60c就宣称等价完成此清理。
- 两链处理结束后606ee2才清属性owner前0x7CC字节并恢复+2F8为10，继续多个容器清理/字段重设；包括+B54写-10、+CD4写1、+A60写-1等非零默认值。它不是整属性对象memset0，也不以两条链为空证明所有后续依赖无副作用。
- 返回5a998c后还要处理144C、EF8、14D8、1228、1058等内部对象；NPC+08身份在5a9ae3清0，kind15C也有单独写入。1840/1844恢复-1，1848设100，1340设18。清理过程多个callee发生在这些写入之间，不是一次原子状态重置。
- 尾部1A28指针非空则先5d7bde，再13543c0，返回后才把1A28置空。两个callee具体资源所有权尚未在本批证明，不能省略或仅清指针。只有5a998c正常返回，第173节4ca324才继续4d5000释放池索引；不能在未恢复清理时先归还槽位供其他NPC复用。

差距结论：持有效果撤销、容器释放、NPC字段重置与池索引归还是有序的多阶段过程。现阶段能为有限组件明确停止边界，但60df58、其他容器和1A28资源依赖仍未全部闭合，不以空回调冒充真实NPC销毁。已共享技能路线，无原GS执行或冻结入口改动。

## 175. NPC重置的主效果链使用跳过撤销模式，不能统一套用其他链清理（静态取证）

本批核验[十个完整FDE](feature-gaps/npc-primary-effect-list-clear-20261108/SOURCE_PINS.json)，补第174节606ee2首个60df58调用及尾资源依赖。没有运行原GS或替代未知资源释放。

- 60df58反复取attrOwner+A98当前head。参数mode非零直接跳至unlink/虚析构，连节点active36也不读取；只有mode==0且active36非零，才先清36、调用710bfe撤销，再unlink/虚析构。606ee2明确传1，因此NPC重置的A98链**不走逐项撤销**。第174节AC8/B58链的撤销行为不能扩展成所有效果链的统一规则。
- 每次4f2344解除链接后调用vtable+8，然后重新取head；不缓存next，也不按ID调用60c60c。这条路径没有逐节点60eb36业务关联递归，不应为了复用既有组件擅自加上原本未调用的通知或关联撤销。
- A98空后按固定顺序处理BE8→617172→618700，B88→4f3a26，BB8→4f3a26，900→616e64→617ed8，CD8→61718c→61878e。前三个已固定容器入口涉及子树处理、头节点链接重置及+28计数清零，不只是把一个计数设0；底层分配/值析构子依赖仍有未解，不把此批入口证据当作整个容器等价恢复。
- 5a998c末尾NPC+1A28非空时，5d7bde→5d76fc→5d7c12确实进入资源内部清理，再返回调用13543c0，最后才清NPC指针。5d7c12完整体已固定，仍调用更深容器子函数，不能视为无操作析构或将顺序变为先free再清理。

差距结论：能够明确A98跳过撤销与AC8/B58撤销的真实差别，避免有限持有实现重复减属性或产生原本没有的通知。剩余资源子函数和真实运行绑定尚待验证；不以托管垃圾回收代替native业务清理，不提前释放NPC池槽。已共享技能路线。

## 176. NPC尾资源先释放分块存储，再释放外层对象，元素范围处理本身为空（静态取证）

本批核验[21个完整FDE、923字节](feature-gaps/npc-tail-resource-destruction-20261108/SOURCE_PINS.json)，继续第175节NPC+1A28的5d7c12内部依赖。全部为原ELF静态字节/FDE对照，没有执行原GS。

- 5d7c12先以5a8c7c和5d8328分别复制this+10、this+30的四个QWORD迭代器字段，再调用5d836a。**5d836a仅保存参数后返回，没有遍历、业务回调或元素析构**。不能因外层是资源析构就自动给每个八字节元素补虚析构、关联撤销或NPC删除。
- 随后的5d8296先检查this+0；非空才进入实际存储释放。5d8e78以this+28为起始块地址槽，以this+48再加8为排他终点，按无符号地址比较逐槽前进8字节。每次读取槽内地址，调用5a8f38，而不是以元素值调用业务对象删除。
- 5a8f38先经591bf9(8)计算块容量64，再将该容量及块地址传给5a8f7a；5a8f7a实际把块地址传13543c0，未使用容量做逐元素遍历。此处64是分块容量计算，不是NPC数量上限。
- 所有块释放正常返回后，5d8296才把this+0和this+8交给5d8ec2，经5d9e4a将this+0传13543c0释放块地址表。分配器适配构造/析构叶子5da640、5da330和5d9ce2均为空；异常清理分支存在，不把正常返回顺序扩展成异常也保证完成所有释放。
- 之后返回第174节外层5a998c，才对原NPC+1A28对象调用13543c0，最后将NPC字段置空。因此块存储、块地址表与外层对象是不同层次，不能只清字段或先释放外层再读取内部。此批也没有证明存储元素所指对象的业务所有权，不能据此递归释放它们。

差距结论：已消除“所有容器析构都要逐元素执行效果撤销”的错误实现风险，并固定深层存储释放顺序。仍未恢复整个NPC重置、分配失败域或真实Host对象生命周期；技能运行绑定和world池归还仍须遵守第173至175节边界。已共享技能路线。

## 177. NPC属性CD8树清理释放节点，但其值析构不执行效果撤销（静态取证）

本批核验[19个完整FDE、630字节](feature-gaps/npc-secondary-tree-release-20261108/SOURCE_PINS.json)，补第175节60df58最后的attrOwner+CD8→61718c→61878e清理，不外推BE8或其他容器。

- 已固定61878e通过617d44读取容器+10根，调用617cda。后者每轮先以619ab6读取当前节点+18并递归清理这侧子树，返回后以619ac8保存节点+10，再619ada释放当前节点，最后沿保存的+10继续。它不是先释放父节点再读取孩子，也不是逐键业务删除或红黑树重平衡。
- 619ada把node+20传给61bcbc→61bcb2；61bcb2完整体为空。因此此容器值析构没有710bfe效果撤销、60eb36关联递归或目标通知，不能套用其他持有效果容器的清理策略。分配器适配叶子61d36e/61ceee也为空。
- 值处理正常返回后，619ada经61bcda传单节点数量1给61cef8，最终将节点自身地址交13543c0释放。这里是节点内存释放，不是对node+20所含信息另行解析并删除某个NPC。异常路径保留分配器清理及展开，不将其宣称为无条件完成释放。
- 全部子树处理正常返回后，61878e依次令容器+18指向嵌入头地址this+8、+10置空、+20指向this+8、+28计数置0。此路径不释放嵌入头或容器本身；空根仍执行这些头部重置。不能以计数归零替代节点释放，也不能将头部设为全零。

差距结论：进一步明确NPC重置中CD8树的真实存储行为和没有业务撤销的边界，避免把不同容器统一为“逐项效果删除”。容器键值的运行时生产者、整个NPC重置及Host绑定仍未闭合；未改冻结入口或执行原GS，已共享技能路线。

## 178. NPC状态消息的清标志可能刷新属性，区域状态来自独立网格（静态取证）

本批按技能路线当前64a1ae消息恢复需求，核验[9个完整FDE、2196字节](feature-gaps/npc-status-packet-inputs-20261108/SOURCE_PINS.json)。固定4d48e2、5a9398、5cdbf8、5d0d24及主要直接读取依赖，不以显式回调空实现冒充真实状态。

- 4d48e2直接返回(NPC+1448 & mask)!=0，5cdbf8直接返回NPC+170的DWORD。这两个字段不是同一个状态，也不能以NPC类别或HP推断它们。
- 5a9398通用路径先读attrOwner[182]，以旧flags与mask是否无交集产生0/1，并与传入mode的原整数比较；attr182非零且比较相等才记刷新要求。随后mode非零则OR mask，零则AND ~mask，完成写入后才按刷新要求调用609580。不能把任意非零mode先规范成1再作此前的相等比较。
- 对技能线当前明确调用mask=16、mode=0，两个特殊前置均不适用，刷新条件精确为attr182非零且旧1448含bit16。清bit之后仍可能刷新，不能只更新本地flags并宣称整个callee已执行。重复清已为零的bit不会触发这个刷新条件。
- 通用5a9398还有独立例外：mask恰等于8且mode0时，4b9f08及4ccfba结果可使其提前退出；kind13且mask恰等于80000也直接退出。按位包含8或80000不是该相等门，此批不补造这些其他调用域的世界查询。
- 609580完整1401字节已固定，不是无操作通知。它有owner类别/反向归属查询、属性计算和尾部attr+A8/+B4/+27C写入，以及条件b101da调用。此批仅确认清bit后的真实依赖，未恢复其所有公式、数据来源或异常域；不能抹掉该依赖来扩大可执行域。
- 5d0d24先通过4b9eee检查NPC+138的200位；未置位返回0。随后5ffbe0要求world74、region7C非负，按world步长C70和region步长1F88取得区域；负值返回空，原体没有完整上界/空池防护，不能把此证明为任意索引安全。
- 有区域时以NPC+80/+84作为x/y交6cf6ca。x不在0..15或y不在0..31返回0；有效则读取region+970+4*(32*x+y)的DWORD。它不是飞弹1170/1570动态占用层，也不是640600打包后的坐标。
- 5d0d24只把A18EAD86、6CD626FF、6EAD2F84、6864D509、6A33DA9E、678AC023依次映射为1至6，其他码返回0。不凭这些常量猜测地形名称、效果含义或原地图当前值；真实网格生产者仍需独立来源证据。

差距结论：这批可直接替换部分状态消息输入的假定读取，并指出清标志必须保留的属性刷新边界。没有证明消息已网络交付、客户端已显示，也未将显式观测NPC/区域包装成Host真实运行绑定。已向技能线提供完整证据和字段偏移。

## 179. NPC区域状态网格来自Region_S数据段，解析失败会先清层（静态取证）

本批核验[4个完整FDE、1381字节](feature-gaps/npc-region-status-grid-producer-20261108/SOURCE_PINS.json)及[路径格式原字节](feature-gaps/npc-region-status-grid-producer-20261108/STRINGS.json)，回应第178节5d0d24读取的region+970真实生产者缺口。

- 6cdf44将f560be提供的基础字符串和调用参数组合成路径，格式为反斜杠、基础字符串、v_及三位数字目录，再接三位数字前缀和Region_S.dat。固定字符串只能证明原路径模板，不证明当前Host目录或任何现有地图包就是这一输入。
- 正常文件路径中，6cdf44从段描述区第二组offset/length取位置，以流虚槽18定位到offset加头长度，再把该流和length交6ce362；这个调用正常返回后不检查其返回值，继续其他区域段。文件不可用路径则以空流/长度0调用6ce362。文件长度<=33h的另一早退分支只清170层，不经过970解析器，不能泛称所有文件失败都清970。
- 6ce362**入口先memset(region+970,0,800h)**，然后才检查流非空和unsigned长度>11。失败返回0时旧层已经丢失，不是保留上一个有效网格的事务式加载。随后读12字节头，要求长度严格等于12+uint32头首字段乘8；不匹配返回0，头的另8字节在此体中未参与规则。
- 每条8字节记录按unsigned byte0=x、byte1=y、byte2=run、DWORD4=code读取，byte3未用于本体写入。若y>31或signed(x+run-1)>15则跳过该记录，继续后续记录；其余沿x递增run格写region+970+4*(32*(x+i)+y)。run0不写，重叠记录后写覆盖先写，不是OR或累计。没有从记录含义推测地形名称或效果等级。
- 解析器没有检查每次流读取返回值；本体结构合法并不保证短读安全。任何托管恢复若要求精确可用字节数，应标明新增安全域，不声称原体已有该防护。外层忽略返回值也不等于一个受损文件已成功恢复完整区域。
- 6d2230另提供整970层800h清零；6d225a提供单格写入，严格检查signed x在0..15、y在0..31，越界不写，有效则覆盖同一DWORD地址。说明970既有加载生产，也有单格更新入口，不应永久冻结为不可变副本；这些入口的全部业务调用者仍待核验。

差距结论：已固定状态码的实际文件段布局、覆盖顺序和破坏式失败语义，可供技能线把显式状态接口推进为来源约束的网格持有者。尚未取到本批对应的真实Region_S.dat内容或闭合流/文件适配器，不能宣称某NPC当前返回1至6，也没有接入Host或执行原GS。已共享技能路线。

## 180. 原Region_S资源已取到，非零区域码不保证产生状态消息的非零分类（原文件验证）

已从固定gs提交取得[原文件及来源](feature-gaps/npc-region-status-source-20261108/SOURCE_RESOURCE.json)：maps/世界地图/栈道战场/v_090/147_Region_S.dat，Git blob为3f07617e63854c5c7225511ccb5471bcd7c8e4cb，共2152字节。原字节保留，不把仓库相对路径误当当前Host运行目录。

- 复用第179节已证实的段布局，本文件首DWORD为6，段头长度52；第二段offset2048、length52，因此绝对字节位置2100。该段12字节头首DWORD为5，恰满足12+5×8=52，五条记录都满足原坐标/run门。
- [可重跑静态验证](feature-gaps/npc-region-status-source-20261108/verify_source.py)复核源blob及SHA256，再按原run写入规则构造512格网格。结果13格非零：04B1F882一格，EF114D73十二格，另外499格为零。[完整报告](feature-gaps/npc-region-status-source-20261108/DECODE_REPORT.json)记录每条run、位置及值。
- 这两个非零码都不属于第178节5d0d24六个显式匹配常量。因此即使NPC处于该样本网格非零格，单就该映射也返回0，不能把“有原区域码”当作“状态nibble必非零”，更不能凭字节猜测特定地形或技能效果。
- 样本证明原资源确有可用的970层输入，而非仅有人工构造流。它没有证明当前NPC绑定此地图、world/region索引与该文件一致、文件流在实际GS正常加载，或状态消息已发送/接收。验证器显式检查可读字节边界属于安全的样本解码域，不反向声称原函数检查短读。

差距结论：可将原文件直接用于技能线来源约束的区域网格验证，避免继续以合成非零状态冒充原数据；仍须另证真实地图选择与运行绑定。未执行原GS、未更改Host或冻结入口，已向技能路线共享文件和报告。

## 181. 原区域文件按world二维数组装入，NPC索引不等于文件名坐标（静态取证）

本批核验[5个完整FDE、4488字节](feature-gaps/npc-region-status-binding-20261108/SOURCE_PINS.json)及[配置/路径串](feature-gaps/npc-region-status-binding-20261108/STRINGS.json)，补第179至180节Region_S文件与运行区域数组之间的绑定。

- 6da5a6前段以传入整数格式化%d，从配置接口[List]节读取地图名，默认空串、目标容量80；随后拼接\\maps\\%s.wor并打开。这里只证明配置接口的读取键及调用顺序，未把任一当前Host配置文件等同于该接口实例。
- 6da5a6尾部先以地图名拼接\\maps\\%s，再双循环遍历行、列。列界为world+20，行界为world+24；对应region地址为world+18数组基址加(row*world+20+col)*1F88。6dad9c另一完整入口在尾部使用同样映射，但本批不把两入口前置条件和所有副作用视为相同。
- 每次调用6cdf44时，this为该region，esi为world+08，edx为world+2C+col，ecx为world+30+row。结合第179节路径构造，v_%03d使用后者行坐标，%03d_Region_S.dat使用前者列坐标。因此region线性索引不是文件名前缀，NPC局部格80/84也不是区域文件名中的坐标。
- 每个区域加载前都会先调用f55fa3设置全局路径缓冲1E9CC40，6cdf44中的f560be再将此缓冲复制到本地。路径前缀是可变共享状态，不是从NPC字段直接计算的不可变常量；不得用错误地图的先前前缀绑定本次region。
- f55fa3去除至多一个开头斜杠，将非空且末尾无斜杠的输入补上斜杠，并经f55e84调用f55cd4/f55dc7，再遍历把反斜杠改成正斜杠。本批固定f55e84但未完整核验这两个更深转换，不能宣布任意GBK路径字节均原样保留或以普通字符串清洗替代全部语义。
- 第178节5ffbe0以NPC+74选world，再以NPC+7C选该world的region数组；此次生产端证明二者需要共享同一数组布局与生命周期。仅取得第180节文件、或知道区域文件x/y，仍不能证明当前NPC的74/7C已指向它。

差距结论：已给出真实加载端到状态读取端的地址对应关系，可避免把地图编号、线性region索引、文件坐标和局部格坐标混用。当前仍缺具体运行配置实例、world创建/登记及NPC位置绑定的完整生产链，不将此静态对照表述为已恢复Host地图绑定。已共享技能路线，未执行原GS。

## 182. 原地图名配置确实指向样本，但worldset启用门不能省略（原文件与静态取证）

本批核验[6e7430完整FDE2090字节](feature-gaps/npc-world-config-binding-20261108/SOURCE_PINS.json)、[原路径字符串](feature-gaps/npc-world-config-binding-20261108/STRINGS.json)，并取得[三个固定源文件](feature-gaps/npc-world-config-binding-20261108/SOURCE_RESOURCES.json)。所有原字节保留，以[验证脚本](feature-gaps/npc-world-config-binding-20261108/verify_resources.py)复核来源和条件索引。

- 原maps/map_list.ini的[List]中8013值为GBK路径“世界地图\\栈道战场”，确实对应第180节样本目录。该映射不是由文件名相似或客户端地图编号推断。
- 同源maps/世界地图/栈道战场.wor的MAIN rect为92,83,158,122。结合第181节6da5a6的inclusive宽高公式，若原接口成功提供这些边界，width=67、height=40；147_Region_S.dat所在v_090对应col55、row7，线性region索引为524。此条件算术不证明任何现场NPC+7C已经等于524。
- 原maps/worldset_1.ini并无World_8013键。验证按原ASCII键字节查找，未强行把该文件全部解码为GBK，其注释中有非GBK内容。这是“本固定文件未列入”的证据，不是“该地图永远无法加载”或“所有server都未启用”的结论。
- 6e7430入口持有map_list接口，无现有接口时打开原\\maps\\map_list.ini；另读取servercfg.ini，并以ServerIndex参与选择\\maps\\worldset_%d.ini。随后从WorldList枚举、处理World_键，再将取得的地图标识传给6da5a6。因此目录文件存在与map_list有键，并不能取代worldset及服务端选择条件。
- 调用6da5a6之前，6e7430用循环world槽索引定位根数组、步长C70，并将该槽索引写world+08；传给6da5a6的地图标识则来自World_键。地图标识8013与运行world槽索引不是天然相等。之后还检查6da5a6返回值，失败有独立日志/流程，不能仅记录尝试就宣称world已激活。

差距结论：原资源路径和条件region索引已闭合到配置样本，但实际启用配置、world槽登记及NPC+74/+7C生产仍缺运行证据。技能组件应接受明确绑定来源，不能默认为world8013或把未启用的样本当现场NPC地图。已共享技能线，未改配置、未执行原GS。

## 183. 三组伤害增幅map真实效果生产者使用高低16位，零key准入并不一致（静态取证）

本批针对技能线5c89f0至5c8e24真实金额恢复，核验[28个完整FDE、2085字节](feature-gaps/damage-three-map-producers-20261108/SOURCE_PINS.json)及[原动态符号](feature-gaps/damage-three-map-producers-20261108/SYMBOLS.txt)。未将人工map或未恢复的效果激活替代真实数据源。

- 729364为SkillDamageAddPSpec，写传入NPC+9C0；729448为SkillDamageNpcAddPSpec，写NPC+9F0；729546为SkillDamagePlayerAddPSpec，写NPC+A20。这里是NPC基址，不是attrOwner基址，不能因消费端涉及属性而额外加1C0。
- 三者都把原value逻辑右移16取得key，范围0..65535；低16位作为无符号增减量0..65535。不是有符号短整数，不是整个DWORD百分数，也不是将value当作技能ID。mode0将量累加；mode非零先找key，存在才相减。DWORD写回按32位算术，不夹零、不删零值条目，撤销缺项不创建新项。
- 9C0生产者无条件调用5d7250(key)，返回负值便退出，包括key0。另两者对key0直接允许，只有正key才调用5d7250且负值拒绝；源码保留key<0门，但逻辑高16位产生的key不会为负。不能把三者统一为“key0总是有效”或“key0必须查表”。
- 5d7250先5d7476解析索引，负索引返回-1，否则读manager+C8数组中索引乘4C的记录+24。它的返回值仅在上述生产者作为非负准入，不可将该返回值代替实际map key。原技能表的加载/注册与此次效果调用是否发生，仍须另证。
- 4f3858→4f596a做精确查找，底层4f940a为lower-bound遍历，464aa0对DWORD作signed less；最终再比较key，缺项返回end，不执行插入。节点key位于+20，值位于+24；容器root为+10，end为this+8。存在性与后续取值是两次操作，不能凭先前快照省去后续重读。
- 4f3770先lower-bound，命中时返回现有值地址；缺项时明确构造(key,0)对再交4f592a插入适配，返回其值地址。此批固定零初值及调用链到插入边界，但尚未完整展开4f8e7e分配/平衡/异常路径，不宣称实现了原native容器全域。
- producer更新顺序保留：mode非零先find与end比较，命中后再经4f3770取得值作减法；mode0直接4f3770再加。零增量仍可能走原准入及取/建项流程，不能以value低16为0提前退出而改变缺项行为。

差距结论：技能线已有金额消费组件可据此恢复来源准确的三map持有生产语义，尤其要保留零key准入差异和撤销缺项行为。尚未证明真实NPC曾接受这些效果值、原激活绑定或695自然施法已接通；不默认三map为空，也不将局部存储测试称为Host伤害闭环。已同步技能路线。

## 184. 三map效果已有真实名称与分发表绑定，NPC重置统一清除容器但不能替代撤销（静态与源文件取证）

本批复核[4个完整FDE21585字节](feature-gaps/damage-map-activation-binding-20261108/SOURCE_PINS.json)，含此前709ed0构造体和606ee2重置体；新增[名称/分发表绑定](feature-gaps/damage-map-activation-binding-20261108/HANDLER_BINDINGS.json)、[ELF重定位](feature-gaps/damage-map-activation-binding-20261108/RELOCATIONS.txt)以及[原STATE脚本](feature-gaps/damage-map-activation-binding-20261108/SOURCE_RESOURCE.json)。

- 原category4名称表的369、445、446分别为state_attack_add_spec、state_attack_npc_add_spec、state_attack_player_add_spec。709ed0安装地址this+1728、+1BE8、+1BF8，通过已验证GOT重定位分别绑定729364、729448、729546，紧随的成员函数adjustor均为0。名称索引与真实handler安装相互印证，不再仅凭符号名猜用途。
- 固定gs原script/skill/少林俗家/诸法空相.lua的STATE条目确实使用state_attack_add_spec，并将damage_factor_z设为154665060。这是原脚本字面值；若最终效果值恰等于它，高16为2360、低16为100。**此条件分解不能证明最终effect+4等于Z**，仍须经过已知STATE系数计算、登记及激活门，也不能将它当作695自身STATE已有此效果。
- 三map物理地址可从两种基址对应：NPC+9C0/9F0/A20等于attrOwner+800/830/860，因为属性owner位于NPC+1C0。606ee2在607109、60711B、60712D按此顺序调用4f3a26，故这些存储确实属于NPC属性重置生命周期，而不是独立永存配置map。
- 4f3a26→4f5c86取得树根并先调用4f6242处理子树，正常返回后恢复头部链接、根置空、+28计数归零。这是容器清空路径，不是逐个调用第183节producer的mode非零撤销；不能以逐值减法替代reset，或在reset后重复补撤销导致新状态偏移。4f6242更深节点释放仍为明确依赖，本批不宣布native清理全域恢复。
- 第183节普通效果撤销保留key、减值且不夹零，与这里重置清空整树不同。真实持有恢复需要区分“撤销一个效果”和“NPC生命周期重置”，并保留其发生时序；分发表已安装只证明可分发，不证明某NPC曾正常通过实际持有/启用门。

差距结论：真实STATE名称→handler→NPC容器→重置入口已有来源链，可直接支持技能线有限存储生产与生命周期边界。尚未闭合原脚本Z到最终效果值、现场NPC激活和695自然调用，不以synthetic初始map或手动设置掩盖这些缺口。已共享技能路线，未执行原GS。

## 185. 三map的STATE值并非统一packed直通，369与445/446走不同缩放分支（静态取证）

本批重新核验[5c4904完整FDE5197字节](feature-gaps/damage-map-state-value-gates-20261108/SOURCE_PINS.json)，记录[明确到达分支见证](feature-gaps/damage-map-state-value-gates-20261108/BRANCH_WITNESSES.json)，直接约束第183至184节producer的输入，不把前置未知门当作已通过。

- 5c5103比较临时effect的WORD ID与171h，即369；命中跳5c52A3，直接读取相应record+44写临时effect+4，再跳5c54D2。因此369在这一层免于通用属性/百分比缩放，但复制的是已计算record44，不是Lua原Z。
- 445、446分别为1BDh、1BEh，不在这段免缩放清单或范围内；最后一项1BFh是447，不能误读为覆盖两者。它们到5c52D6查询技能虚槽10的selector6：8/9用属性4E，10/11用4F，12/13用4B，以32位乘法再signed除100形成值；其他selector采用record44乘signed扩展的wrap32(100-[rbp+18])，64位乘法后signed除100取低32位。
- 所以对445/446，缩放可能同时改变高16位key和低16位增量，而不只是缩放低16位。明确合成见证：record44=154665060、selector在8..13之外且栈参数18=50，进入准入前的值变77332530，高低16由2360/100变1180/50。此算术见证不是原NPC观测，也不是原脚本已正常激活。
- 三者均不等于后续A0修正项，也不属于B、152h、A0h、16Fh、176h特殊集合，因此从各自值处理路径到达5c582D。更早仍有概率/属性/持有等门，例如5c4e8a所读NPC类别为3时仅A0可继续；不能从局部缩放路径推导任意NPC准入。
- 到5c582D，值先复制到可变局部，再以该值及期限地址调用710f22。只有其非零返回，才将可能被改写的值复制回临时effect数组并递增有效项数；返回0不加入有效项。369免于前述缩放不等于免于710f22，也不能跳过期限/规则门直接向三map写入。

差距结论：三map持有producer可以接明确已到达的packed值，但来源恢复必须保留369和445/446的不同值通路，以及710f22的可变值/准入边界。尚未证明原诸法空相的Z原样成为最终值，更未证明695自身STATE或Host自然激活。已共享技能路线，未执行原GS或新增运行包装。

## 186. 三map效果在710f22的完整一般路径与有来源缺项域（静态取证）

本批重新核验[710f22完整FDE7901字节](feature-gaps/damage-map-admission-path-20261108/SOURCE_PINS.json)，并用[静态分支检查](feature-gaps/damage-map-admission-path-20261108/verify_paths.py)生成[三ID路由见证](feature-gaps/damage-map-admission-path-20261108/BRANCH_WITNESSES.json)。这补第185节可变准入，不执行原GS，也不跳到效果激活。

- 入口710f64..710f87先要求target、value地址和duration地址均非空；缺任一直接返回0。manager本身仍须是有效对象。369/445/446均不在578..641期限归零区间，初始duration原样保存。
- 即使source非空、不同于target且末字节参数为0，三ID也不在前置反制名单68、103、102、104、293、100、372、76、126、282中，因此在711060跳7113ee，再到711413。source为空、同target或该字节非零也到711413；这些三ID不触发该段反制属性读取或随机调用。
- 主switch中369沿711615、711654、71166a跳712aee；445/446沿711615、71166f、71168c跳712aee。没有进入特殊效果分支，也没有在此期间改value或duration。静态检查直接读取已固定asm的cmp/有符号条件跳转，非手写返回值代替代码验证。
- 一般尾仍查询manager+2838的真实规则键。第111节固定原magic_attenuation.txt成功映射的七项为100/101/102/103/104/68/75，不含这三ID。**仅限由这七项形成、没有额外规则的明确owner域**，712b4c缺项跳712dc6，既不访问target+AC0计数，也不衰减value和duration。不能从原表推导任意现场manager从未被后续改变。
- 在此缺项域，初始duration为正时仍为正，末门返回1；初始duration非正时写回原duration并返回1。故对有效指针的三ID，此有限路径value不变、duration不变，不需要凭空造NPC属性或随机值。若manager另有对应规则，须进入既有一般尾规则计算，不能硬编码所有现场三ID恒成功。
- 该结果只证明710f22自身的有限完整准入路径。其调用者5c4904更早的目标、概率和数值计算门仍须真实到达，之后仍有持有对象登记、启用和handler分发；不能把返回1直接当作已写9C0/9F0/A20，更不能把原695的空STATE填成此三效果。

差距结论：技能线可将第185节已到达的三ID值与有原配置依据的完整准入域组合，避免仅把710f22当未知回调或默认空表；实际持有激活和现场manager生命周期仍是独立待恢复链。已共享技能路线。

## 187. STATE逐项准入之后仍有共享期限重算及实际登记调用门（静态取证）

本批核验[5c4904与70f3a4两个完整FDE6216字节](feature-gaps/state-duration-registration-handoff-20261108/SOURCE_PINS.json)，连接第185至186节与第七十批的真实提交函数。这里的技能selector、属性编号均按原调用立即数，不给未知字段擅自赋予玩法名称。

- 5c4cc2以技能虚槽20h、selector14h及调用上下文求期限，返回值以32位运算乘18存localD4；该赋值在效果循环之前。每次710f22收到同一localD4地址，不为每条记录重建期限。即使某次返回0而不接受该条记录，调用后也没有恢复先前localD4。因此一般效果混合列表不能逐条独立准入后只取第一条期限；第186节三ID缺规则域只是恰好不改期限的有限情况。
- 循环结束acceptedCount==0跳5c5ce3；非零时先看技能虚槽10h的selector4保存值，等于3或25直接选期限-1。不等时查询5d739c(skillID)，以返回key访问来源NPC+990的4f3770。此为可创建缺项的访问，不是只读Contains；signed值>65534时直接选wrap32(INT_MAX-global+1C)，不是普通期限百分比路径。
- 普通路径从当前localD4取基值。技能selector18h为0时累计目标属性3F；为1时累计目标3E减115；其他值不加这部分。接着按顺序加来源10C、减来源10D、减目标11A，再重新调用5d739c并重新读取来源990的值加入，不缓存首次查询替代第二次。
- 再读技能selector6：8加来源DC，10加DD，signed16..19加170，其余不加；若先前selector4为10，再加来源7D。所有累计按32位运算。读selector22h后，以wrap32(累计值*selector22)/1000截向零得到增幅，再以wrap32(期限*wrap32(100+增幅))/100截向零重算期限。
- 仅重算结果为正才读selector23h，wrap32乘18得到上限；上限>0且期限更大才夹到上限。重算结果负则置0，零保持0。该夹零不适用于前面的特殊-1和INT_MAX-global+1C直接分支。
- 到5c5c1f仍先读selector7，把“返回值==0”转为布尔；随后期限恰为0才跳过70f3a4。非零包括-1或其他可能负值，不能统一要求正数。调用时重新读selector0作技能ID，目标索引来自目标NPC+0C，效果数组为已接受的8字节项和acceptedCount；ecx为原调用栈参数10。第7..13参数依次是最终期限、1、1、0、先前来源4d48bc返回值、selector7==0、0。
- 这与第七十批规则触发调用不同，特别第9参数由0变1；不可复用那组常量冒称STATE调用相同。第10参数仍为0，所以70f3a4中期限-1、正数、其他非正数三路分流仍适用；目标重查、对象构造、实际持有登记及启用仍要分别完成，acceptedCount非零不是成功登记回执。
- acceptedCount非零但期限为0只跳过提交，不走5c5ce3的零接受数量通知；只有acceptedCount==0才按4b9eee选择8/9并调用5ab1b0。两种失败不能合并成同一提示，也不能把70f3a4未调用理解为全部记录准入失败。

差距结论：可以从明确已完成的值准入继续恢复来源支持的期限计算和参数构造，但仍需真实来源/目标属性、990容器、技能查询和时钟，而非把所有回调填0。原695空STATE不能借此变成持有效果；本批未改运行代码，已同步技能路线。

## 188. 期限990容器的真实生产者与三伤害map撤销规则不同（静态取证）

第187节期限计算读取的来源NPC+990现已定位到[7292ce完整体](feature-gaps/state-duration-map-producer-20261108/7292ce.asm)。本批[五个完整FDE21786字节核验](feature-gaps/state-duration-map-producer-20261108/SOURCE_PINS.json)覆盖生产者、存在门、消费键查找、真实分发绑定和重置入口；不以手动填充期限map代替来源。

- 7292ce导出符号为SkillPersistTimeAddPSpec。原名称表ID368是state_persist_time_add_spec，[原64字节槽及绑定](feature-gaps/state-duration-map-producer-20261108/HANDLER_BINDING.json)与[ELF relocation](feature-gaps/state-duration-map-producer-20261108/RELOCATION.txt)对应：709ed0在70d704读GOT1e8e348，在this+1718安装7292ce并把相邻adjustor设0；1718h=24+368*16。不是把相邻ID369的处理器套过来。
- 输入DWORD logical右移16取key，先调用5d740e(key)。该函数只检查技能manager+108是否含该key，缺则生产者退出；不调用三伤害map的5d7250类型非负门，也没有key0免检。低16位作为0..65535增量，不能按signed short解释。
- mode==0以4f3770取得或创建NPC+990[key]后wrap32相加；mode!=0也直接调用同一get/create，再wrap32相减。**撤销没有Contains前置**，因此有效技能key但map缺项时会新建0并减出负值；不能复用第183节三伤害map“缺key撤销无事发生”的语义。零增量仍可创建条目，减到0也不删除，负值不夹零。
- 消费者第187节使用5d739c(rawSkillID)作为key。5d739c读取manager+198映射value，缺映射返回0；它不返回调用参数本身。故producer高16位需与该映射结果对齐，不能因为原技能ID是695就把990[695]当必然命中，也不能把manager+108存在性误当作+198映射已生产。
- 生命周期方面，属性owner在NPC+1C0，606ee2的6070ee访问attrOwner+7D0即NPC+990，并于6070f7调用4f3a26整树清空。该调用发生在随后三伤害map清空之前。reset不等于每条效果mode非零撤销，不能在清空后补做撤销而重新制造负值条目。
- 368是效果名称/分发索引，不是技能ID或期限map key。当前证据固定的是已到达producer的packed值；其STATE记录计算、710f22、实际持有启用仍须各自证明。原695空STATE及当前NPC是否拥有此效果没有因此改变，未推断现场990为空或某具体增量已生效。

差距结论：技能线可恢复独立但语义精确的期限map持有者，并接第187节真实消费，必须保留存在门、撤销可创建、消费键映射与重置时序。与伤害map相邻不代表可共享所有业务规则；已同步此差异，未执行原GS或改冻结入口。

## 189. 期限查询的198映射有四字段写入和独立后处理，不能简化为NextSkill单遍表（静态取证）

本批核验[四个完整FDE5435字节](feature-gaps/skill-duration-key-normalization-20261108/SOURCE_PINS.json)，连接5d739c消费者与6bed0e装载体；新增三个后处理入口完整体，明确保留未展开的深层容器算法。[原文件选行](feature-gaps/skill-duration-key-normalization-20261108/SOURCE_ROWS.json)重新按Git blob965d2b04核验，不是现场manager快照。

- 6bf4ac..6bf4fc先在manager+198查询当前主ID，缺项才get/create并写自身。与随后+168自映射分开，不能漏掉198这一步。
- SubSkill1ID与SubSkill2ID不仅写+168，还分别在6bf70f..6bf798、6bf82f..6bf8b8参与+198写入。NextSkillID与FollowingSkillID分别在6bf8b8..6bf94b、6bf94b..6bf9de写+198。各字段先非0门，缺项或已有值等于字段ID自身时才写当前主ID，已有不同值则保留；不是任意后来行覆盖。
- 因而原695行NextSkillID=696会在相应前置满足时让198[696]指向695；696行又含NextSkillID=697。原文件没有四字段任一精确引用695的行，见选行核验。然而这仍不足以宣布完整加载后的所有最终key，因为行循环之后还有独立阶段。
- 6bfb5e开始遍历+198，每次建立临时容器，将当前键加入，6bfc03再以临时尾元素查询同一个+198 map并读取下一值。6bfc3e调用6bb95b进行查找，比较返回迭代器后决定是否再追加和继续；该查找包装内部转6bc11a，完整比较叶子尚未在本批展开。
- 退出该追链循环后比较临时尾与刚读取值；不相等时调用6cac93。其完整体进一步调用6cb2a8、6cb410处理临时范围，然后6bfcd5取得当前原键的map值地址，6bfce7经6cac4a取临时尾并回写。6cac4a通过end减一取得元素地址。这些是实际代码中的后处理，不能忽略，也不能仅凭包装形状把循环环的最终代表猜成最大/最小ID。
- 本批只固定上述阶段和调用顺序，未声称完整STL查找/排序/迭代器实现已恢复，未把原文件投影当作任意预置manager的最终映射。后续有限990组件可以先要求明确已观测的5d739c返回值；若实现完整源映射，应继续展开6bc11a、6cb2a8和6cb410并核对循环/自环/缺项写入行为。

差距结论：已找出单遍映射恢复会漏掉的真实阶段，并把SubSkill同样影响198的事实交给技能路线。原695最终运行key、manager完整装载与NPC激活仍未由此宣布完成；本批仅文档与静态证据，无原GS执行。

## 190. 198追链的相等查找已明确，原695自环可在限定来源域绕过排序（静态取证）

本批[十二个完整FDE1638字节](feature-gaps/skill-duration-key-algorithms-20261108/SOURCE_PINS.json)补充第189节查找与排序包装依赖；另以[可重跑来源检查](feature-gaps/skill-duration-key-algorithms-20261108/verify_695.py)记录[695条件性自环见证](feature-gaps/skill-duration-key-algorithms-20261108/CONDITIONAL_695.json)。这不是运行原ELF或实际装载manager。

- 6bc11a是按DWORD相等比较的线性find：先按剩余元素数每4个展开扫描，遇等值即返回当前迭代器；尾部按剩余1/2/3项继续，全部不等返回end。4fb912将两数据指针差signed右移2得到元素数，4fbff0推进4字节，4fb836取当前元素地址。不是排序后才能用的二分查找。
- 6cac4a所用6cb262明确按元素数乘4，从end指针减去后构造迭代器；参数1即取最后DWORD。结合第189节，追链时读取的是当前临时列表尾对应的map值，检测该值是否已经出现在列表中。
- 6cac93调用的6cb2a8是带深度限制的范围处理，6cb410按长度是否超过16分成两条收尾路径，继续依赖6cc4e2和6cc5ef。本批固定这些完整体及其直接比较叶6ccffa：后者DWORD比较用signed setg，即greater而不是less。不得把它猜成默认升序后取最大；更深分区、堆和移动callee尚未全部展开，不宣布任意循环代表规则完整恢复。
- 对695无需先执行排序才能得到有条件结论。原文件唯一695行且四个关联字段全文件都没有数值等于695的引用（检查按整数比较，不仅字符串相同）。因此在没有外部预置不同值、没有其他写入且695行到达原自映射写入阶段的域内，行阶段留下198[695]=695。
- 到695自身的后处理，临时列表先为[695]，随后读取198[695]得到695，find立即命中首元素。临时尾也等于读取值，6bfc80跳过6cac93，最终6bfcee把尾695写回当前键。故该域内5d739c(695)=695，可供期限990消费者有限组合，不必继续猜0或696。
- 这个条件结论不授权把所有技能映射硬编码为自身，也不证明整份原文件已经正常加载。其他键可能有多节点循环、缺项get/create和先前写入影响；如果实际初始化有不同预置项或其他writer，需重新核对。原695自身STATE为空、真实990值及NPC是否持有期限效果也仍是独立事实。

差距结论：技能线现在可采用明确原来源条件下的695→695映射见证替代纯合成family输入，同时保留装载准入与现场状态边界。全域排序/循环归一化仍未恢复，已同步精确限制，未执行原GS。

## 191. 期限map效果368保留record44 packed值，但仍必须经过准入和共享期限登记（静态取证）

为接第188节990持有者，本批核验[两个完整FDE13098字节](feature-gaps/duration-effect-value-admission-20261108/SOURCE_PINS.json)，提供[368静态路由检查](feature-gaps/duration-effect-value-admission-20261108/verify_path.py)及[见证](feature-gaps/duration-effect-value-admission-20261108/BRANCH_WITNESS.json)。此处ID368是state_persist_time_add_spec效果，不是技能695。

- 5c50e9比较临时效果WORD与170h，即368；命中5c52a3直接把对应record+44复制到临时效果+4，再到5c54d2。它不走selector6和通用百分比缩放，也不等于把Lua Z直接当最终值：record44本身仍需前序真实计算来源。
- 368既非A0，也不在后续B/152h/A0/16Fh/176h集合，从此路径进入5c582d可变准入。710f22中368不在578..641期限归零范围，不在前置反制名单，主switch经71166a到一般尾712aee。与第186节相同，在固定原七项衰减owner且无额外368规则、有效指针的域内，value和duration均不变且返回1。
- 因而在这些明确前置下，最终接受的368临时项保留record44的高16key/低16增量，不会被这一层拆包重组。但若规则owner新增368，或前序record44来自其他算法结果，则不能沿用该缺项结论；仍以真正传到7292ce的DWORD为准。
- 接受项随后受第187节共享期限重算及70f3a4调用门约束，不能在准入成功后立即修改990。即便进入持有容器，也须经过实际启用/分发才能调用第188节7292ce；未知CD4不得默认启用。撤销可创建负值这一规则不会因本段值直通而改变。
- 本地已导入27份Lua未找到此名称，连接器单次代码搜索也未返回匹配；这些只记录本次搜索范围，**不证明原仓库没有使用该效果**。目前未取得能把某份原Lua输出直接关联到368记录的源字节，因此不填写合成Z冒充配置值，也不因已有7292ce就声称695原STATE非空。

差距结论：技能线可将已证明的record44→368准入→接受项与990真实持有组件按明确阶段衔接，但原脚本值来源、共享期限、持有激活和现场NPC仍必须分别满足。该证据补具体ID368的路径，未新增运行包装、未执行原GS。

## 192. 已取得期限效果368真实Lua源，但其packed目标是1022而非695（原资源取证）

第191节有限搜索未找到的原值来源现已通过既有压缩字面量目录定位，再从固定原GS Git blob取得并核验[1509原字节](feature-gaps/duration-effect-original-source-20261108/state-source.original.lua)。[SOURCE_PIN](feature-gaps/duration-effect-original-source-20261108/SOURCE_PIN.json)记录固定提交、精确路径、blob20f811d38d8fc76abfebc55e4473672f68ff04d9、SHA256及原skills.txt对应行；保留GBK/CRLF，不以派生目录内容替代原Lua。

- 原路径script/skill/秘籍武功/惊风瞬雷诀.lua由原技能1034的LvlSetScript直接引用，Type2、MaxLevel10、SubSkill1ID1047。该源STATE依次含state_special_weather_state、state_attack_add_spec、state_skill_cast_interval_dec_spec_1、state_persist_time_add_spec；不是695的STATE。
- 368项damage_factor_z原字面端点为{{1,66977801},{10,66977882}}。按第188节producer拆包方法，高16均为1022，低16分别9、90。它说明一份真实源确实为368提供packed形状的Z，但尚不是最终record44或已经进入990的观测，不把脚本端点直接声称最终生效增幅。
- 原skills.txt中1022为御风诀，Type2、MaxLevel6、SubSkill1ID1037；来源技能1034与目标key1022不同。尤其不能因本路线关注695，就把这份原效果改写为目标695或把990[1022]当成990[695]。第190节695映射条件见证与此源配置是两件独立事实。
- 该脚本Include原skillfunctions.lua，期限基本属性skill_effect_persist_time及skill_display_persist_time端点为{{1,6},{10,15}}。真实helper求值、记录计算、368准入和第187节最终期限必须继续按实际顺序恢复，不能把原Lua数字直接换成新毫秒时长。
- 此次目录线索还包含九天风雷诀及对应招、惊风瞬雷诀(招)、无双九天风雷诀(招)等脚本；本批只认证上述一份原blob，不宣称这些候选全部已下载或运行。原脚本混合STATE列表的其他三项与相应准入/handler可能影响实际激活，不能只挑368就声称完整1034技能已恢复。

差距结论：期限map现在有可重现原源输入，已交技能线用于真实Lua→记录链核验；它不证明695受到该增益，不证明原技能准入或现场NPC持有。未执行原GS，未修改任何原技能或Host运行规则。

## 193. 伤害早段169来自状态进入时补充，不是每次激活都重填（静态取证）

为补第151节169消费的真实上游，本批核验[三个完整FDE656字节](feature-gaps/damage-illusion-reserve-producers-20261108/SOURCE_PINS.json)，固定168/16A基础值与169/16B待消耗值之间的转换。以下属性编号为十六进制，不等于效果名称表ID。

- [728ad2 IllusionDamageEnhance](feature-gaps/damage-illusion-reserve-producers-20261108/728ad2.asm)在mode0时以60abe0(168,input,mode0)覆盖基础值，mode非0时覆盖0。[728b3c IllusionMoveEnhance](feature-gaps/damage-illusion-reserve-producers-20261108/728b3c.asm)对16A采用相同规则。两者没有value>0门、没有叠加、没有直接写169/16B，不能把基本属性调整解释为立即补充剩余增益。
- [728ba6 IllusionLatent](feature-gaps/damage-illusion-reserve-producers-20261108/728ba6.asm)先读取属性C1保存旧值。mode0仅在旧C1的0x2位未设时，依次读168→以mode0写169，再读16A→以mode0写16B。旧bit已设则跳过四步，即使169早已被一次伤害消费为0，也不补充。
- mode0之后总以旧C1 OR 2写回C1，再构造29消息并调用64844a(global+2950,NPC,packet,9,100)。原体只明确写了首byte29和随后4字节身份，剩余传输字节不可凭空填零宣称原等价；完整通知依赖应保留，不把属性写完当全部执行完成。
- mode非0时，只有旧C1 bit2设立才依次写169=0、16B=0；随后不论旧bit是否设立，都以旧C1 AND FFFFFFF9h写回，即同时清0x2与0x4，其他位保留，再调用64a1ae(global+2950,NPC,-1)。因此重复撤销不必清除已经脱离该标志域的169，但仍有标志写入和通知。
- 两条mode分支最后均调用60a824(属性owner)刷新。该刷新及两种网络/状态通知不是本批恢复的空操作，有限实现若不能执行应明确停止或保留依赖，不能悄悄略过后声称原效果完整激活。
- 与5c89f0..5c8aa1连接：receiver只有C1 bit2非零才查询169，非零169用于raw百分比修正后被实际写0；这里的mode0重复进入因bit仍在不会重填。可验证顺序是“基础值写入→首次状态进入复制→一次消费→重复进入仍0→撤销清位→重新进入才按当前基础值复制”，而不是每次调用latent都刷新一次性伤害。

差距结论：695 receiver已有169消耗现在有原版生产与补充边界，可支持同一持有属性owner的真实顺序恢复。输入值、实际状态触发与刷新通知仍未闭合，不把这些生产者当原695自然具有该增益，也不进入冻结NPC注册或追击链。已共享技能路线。

## 194. 幻影状态尾刷新实际计算99/9A，并有归属校验和条件事件（静态取证）

第193节尾调用[60a824完整体](feature-gaps/illusion-refresh-notification-20261108/60a824.asm)现已固定，FDE956字节与原ELF核验，见[SOURCE_PINS](feature-gaps/illusion-refresh-notification-20261108/SOURCE_PINS.json)。以下算术均按原32位wrap、signed除100向零截断，不能用浮点或无限精度替代。

- 按序读属性84，读C1，仅其bit0x2设立才读16B并加到84形成增量P；再读17A为Q、178为上限C，读85为R，若A8 bit0x1设立则读87加R，随后读86减R，R负则置0。这解释16B确实被该刷新消费为参数，而非169伤害储备的别名。
- 通过attrOwner+A90取得NPC，kind(+15C)==5时，输出9A以global+639F4作为基数乘wrap32(100+P+Q-R)/100；仅Q>0且结果>C才限到C，再把非正结果改1。输出99另以global+639F0乘wrap32(100+P-R)/100并改非正为1，第二式不包含Q，也不经过C上限。
- 其他NPC先测试kind==7、NPC+E8 signed>0及+1348 signed>0，全部满足才进入关联对象分支。先把两个输出清0，再按E8查询全局NPC池，以4b9eca身份核对当前NPC+EC。池缺项或身份失配直接保留0/0进入最终写入，不回普通公式、不改成至少1。
- 关联对象有效时，9A仍0，99=wrap32(关联对象属性9A+truncSigned(wrap32(global+639F4×关联对象属性18E)/100))，非正改1。这不是读取当前NPC的同名属性，也不能只校验池索引而忽略EC身份。
- 未进入上述kind7关联域的普通路径，9A=0，99以NPC+D5的signed byte为基数乘wrap32(100+P+Q-R)/100；仅Q>0且结果>C时限C，再改非正为1。D5是signed而非unsigned，不能把负字节扩成大正数。kind7但E8或1348不满足时也走此路径，与“进入后关联失配”保留0/0不同。
- 最终严格先60abe0(9A,resultA,mode0)，再60abe0(99,resultB,mode0)。其后5ffb94(NPC)返回非空才取返回对象4b9edc并调用b101da(global对象,1,该值,0)。这仍是具体事件依赖，不是完整网络交付已完成的证明；空结果则不调用事件。
- 第193节728ba6的先前通知仍位于刷新之前：mode0走64844a的29消息，撤销走64a1ae(-1)，返回后才60a824。因此不能把刷新提前后构造通知，不能把二者合并成一个无副作用callback，也不能用不完整29尾部字节生成所谓精确原包。

差距结论：可在明确NPC类别、属性和归属输入域内恢复刷新计算并连接真实writer顺序，不能默认99/9A不变。实际全局基数加载、事件消费者及网络交付仍是外部依赖；本批没有执行原GS、没有修改注册或追击链，已共享技能路线。

## 195. 刷新尾事件是实时观察者遍历，不能把空回调当原消费完成（静态取证）

本批固定[b101da及三个叶子完整FDE236字节](feature-gaps/attribute-refresh-event-dispatch-20261108/SOURCE_PINS.json)，并核验[GOT1e8b248指向g_PlayerEventObserveable](feature-gaps/attribute-refresh-event-dispatch-20261108/RELOCATION.txt)。这是第194节60a824最后的实际调用目标，不是网络包发送成功回执。

- 60a824在写9A、99之后调用5ffb94；非空返回对象再交[4b9edc](feature-gaps/attribute-refresh-event-dispatch-20261108/4b9edc.asm)，后者只读对象+0C DWORD。它不是4b9eca的身份/GUID读取；本调用的事件参数是返回对象索引，不能与原NPC身份或其他归属字段混用。
- b101da参数为observable、signed事件type、arg2、arg3。对事件1，按type*24选择this+18h的vector。事件编号没有在本体内做范围检查，有限实现不能据此接受任意索引并越界；本调用固定type1、arg2为上述对象索引、arg3为0。
- [b16368](feature-gaps/attribute-refresh-event-dispatch-20261108/b16368.asm)读取vector end(+8)减begin(+0)，signed右移3得到指针元素数；主循环以返回eax与signed index比较。每次回调后index++并重新读取size，不是进入函数时捕获size的快照循环。
- [b16392](feature-gaps/attribute-refresh-event-dispatch-20261108/b16392.asm)返回begin+8*index槽地址，主函数读handler指针，再读其vtable槽0并同步调用，参数按(handler,type,arg2,arg3)传递。没有预先复制handler列表、没有去重、没有把空指针跳过的分支，也未检查handler返回值。
- 因此观察者可能在回调期间改变列表时，后续size和index取值必须按原位置重新读取；移除、追加和重复订阅不能被托管实现默默改成快照/集合语义。这里没有证明回调可以安全任意销毁当前对象，也没有证明实际事件1订阅者为空。
- 本次全局639F0/639F4位移的原代码交叉引用只确认60a824与5ad3f6读取，尚未找到确切初始化写入。未从静态数据初零或常见移动速度推定基数，也未将读取者当作生产者。下一实际接入仍需这两个基数的来源和事件1注册/虚槽消费者。

差距结论：刷新计算、索引解析、实时事件分发是三个不同步骤，有限owner可恢复分发合同但不得用空订阅模拟真实NPC完成。已共享技能路线；原GS未执行，未触碰冻结注册或追击入口。


## 196. 属性刷新事件1的实际宠物观察者与关联NPC再刷新

证据：[六个完整函数1212字节核验](feature-gaps/attribute-refresh-pet-observer-20261108/SOURCE_PINS.json)、[实际事件表与虚槽](feature-gaps/attribute-refresh-pet-observer-20261108/TABLE_PINS.json)。沿用固定原GS ELF，不执行原程序。

- b2e50c构造通过GOT1e89908绑定KPetObserver vtable+10h，槽0实际为b2e684。b2e57c将this+8设为原表1e97e20，this+10设3，按24字节步长逐项调用b1026c；后者把this作为observer交给全局g_PlayerEventObserveable的b0ff4e。原表三项分别是事件1→b2e9fe、2→b2e906、3→b2eb06，成员函数this调整量均0。不是把表内函数直接当observer对象。
- b0ff4e拒绝空observer、空事件数组、非正count；逐个读取事件编号，只处理signed 0..3，搜索已有同一observer再决定追加。这里记录调用边界，不把尚未逐体恢复的vector find/append库函数当新增安全行为。它与195节运行时分发“不做去重”不矛盾，注册阶段另有查找门。
- b2e684收到事件后遍历当前三项，对相同type且非空成员函数进行调用；本固定表使用非虚成员地址、调整量0，将事件arg2、arg3传给b2e9fe。不提前break，不能一般化成只执行第一匹配项。
- 事件1的b2e9fe先以arg2作为索引，通过global+12A9E0调用4d4f3c取得玩家，空则直接返回。它并不把arg2当GUID或原刷新NPC对象。
- 玩家非空后，局部游标置0，每轮重新读玩家UID(4b9eca)，向实际m_sPetSet调用b36710取得下一正NPC索引。再通过global+12A9E8/4bb42e解析NPC，要求非空、kind(+15C)==7、NPC+EC等于该玩家当前UID，才调用该NPC+1C0的60a824。NPC缺失/种类或UID不匹配只跳过本项，继续取下一项。
- 因此普通玩家属性刷新确有宠物属性再刷新路径，不能把事件1简单替为空通知或无条件对所有NPC递归。这里未证明实际运行时注册已经成功、集合成员生产/生命周期、lookup/index准入或重入安全，亦未实现这些依赖。原订阅表证明的是真实绑定来源而非当前进程观测。
- 全局639F0/639F4初始化仍未闭合，本次没有猜速度常量，也没有把派生属性更新误报为完整695伤害或Host接入。

差距结论：技能路线可用此证据保留实际玩家索引→宠物集合→身份过滤→子NPC刷新顺序，但真实集合和对象生命周期仍须独立恢复。未改运行代码或冻结入口。

## 197. 宠物刷新集合的四槽成员生产、撤销与替换边界

证据：[六个完整函数1414字节核验](feature-gaps/pet-observer-member-lifecycle-20261108/SOURCE_PINS.json)。本节继续196事件1真实消费者，不创建模拟NPC、不给尚未恢复的map缺项构造指定默认值。

- b364fc(this,ownerUID,npcIndex)先用实际NPC池4bb42e解析index，空则返回0。取owner键的值后，signed count(+20)>3则失败。扫描四个8字节槽：记下首个index<=0空槽，但仍扫描全部槽检查是否已有同index，重复立即失败。成功依次写空槽index、4b9eca读取的NPC UID到槽+4、count加1，然后返回1。无空槽返回0。键的get/create库函数b3c654及其缺项构造尚未完整恢复，不推断异常负count会被修复。
- b36616先find owner键，缺项返回，不制造新键。count>0时扫描四槽，首个匹配index先清保存UID再清index，再count减1并停止扫描；随后count恰为0才调用b35b2c删除owner键。没有删除NPC、没有召回或世界解绑动作，不能把集合删除等同对象销毁。
- b36710(this,ownerUID,cursor*)先检查owner键存在；缺项返回0且不推进游标。游标signed不在0..3返回0。对四槽逐项读取index，非正跳过并游标加1；正值返回该index并把游标推进到下一槽。该读取不检查count，也不读取每槽保存的UID。196的消费者另作NPC存在、kind7、EC==玩家UID校验，不能擅自增加“保存UID一致”条件并称原版等价。
- b2f7f6实际调用顺序为：nonnull玩家→m_sPetSummon/b3d9b0→返回正index→以玩家UID调用b364fc。集合添加失败会记录日志并调用b3defe处理原请求，再返回0；成功调用b2fb7c(player,request,0)，最后返回index。尚未恢复b3d9b0/b3defe内部世界与资源操作，不能把它们替成任意生成/销毁回调后称完整召唤。
- b2f8de在玩家及b2f6ac解析对象非空后，先读取4d48bc结果，以玩家UID交b36616移除集合成员，再调用b3defe，最后b2fb7c(...,1)。此顺序与“先销毁再删集合”不同；对象索引读取器的适用对象类型仍须按上游合同恢复。
- b2f974保留旧对象4d48bc结果，调用b3e1b8后重新b2f6ac解析，新对象非空才读取4b9edc索引。旧新数值不同且旧值正则先删旧；新值正则调用b364fc添加，但不检查其返回值就返回1。不能把此路径改成事务性替换、失败回滚，或复用b2f7f6添加失败召回规则。

差距结论：原事件1消费的四槽集合已有明确业务增删来源，但map缺项构造、召唤/召回内部及世界对象生命周期仍未闭合。全局639F0/639F4基数初始化仍未知；本节不提供猜测常量或完整运行恢复结论。证据已共享技能路线，未执行原GS或修改冻结入口。

## 198. 60a824两项全局基数的真实初始化：Main Walk/Run与+28子对象

证据：[两个完整FDE9275字节](feature-gaps/attribute-refresh-base-settings-20261108/SOURCE_PINS.json)、[原配置来源](feature-gaps/attribute-refresh-base-settings-20261108/RESOURCE_PIN.json)、[原ELF字符串](feature-gaps/attribute-refresh-base-settings-20261108/STRINGS.json)。本节解决194至197标记未知的基数来源，但不宣称当前Host已经运行原加载器。

- 启动调用者4affe1内4b0b77从GOT1e8e4c8取得g_GlobalVariable，4b0b7e明确把global+28h传给4c77e8。后者保存this，不能把this相对位移直接当全局位移。
- 4c78d4使用原字符串`\settings\player\player_setting.ini`调用f56b28；智能句柄检查为假时4c7900直接跳4c7e5b，跳过Walk/Run读取。加载失败不是“把两项写8”的证据。
- 句柄有效时4c7923取this+639C8作为输出地址，读取[Main] Walk，default参数8；4c7962取this+639CC，读取[Main] Run，同样default8。两者通过INI对象vslot50完成，调用本身返回值未在这里检查。28h+639C8=639F0、28h+639CC=639F4，恰与60a824及5ad3f6实际读取对应。
- 固定gs提交中的原配置977字节，blob ca6cc4d142ec05e42b1287c4857b6dca71f17cc0，经Git blob和SHA256核验，原GBK/CRLF保存。[Main]明确Walk=5、Run=14。因此在该固定配置实际成功读取条件下，global639F0为5、639F4为14；不能使用default8替代真实源值。
- 此处仅闭合实际调用者、偏移、路径、节/键与原配置值。INI通用解析器的全部失败/转换行为、当前进程是否装载此版本及之后是否重载，不能由文本投影证明。对尚未执行加载链的有限组件，应明确“固定源配置绑定”而非声称live global状态。
- 相邻this+639E8是另一组数组，按global+28映射到不同地址；其reputationlevellimit.txt加载不能误作Walk/Run初始化。此前仅扫描绝对639F0/F4位移会漏掉本子对象写入，现以实际caller的this调整闭合，不以字段邻近或名称猜测。

差距结论：技能线现在可从固定原资源获得5/14并按60a824原公式验证，保留配置成功与运行时生命周期边界。实际宠物集合与事件依赖仍按196/197逐项恢复，不把基数来源闭合当成完整战斗或Host接入。

## 199. 宠物四槽集合缺项值的真实零构造与节点复制

证据：[十一完整函数2257字节核验](feature-gaps/pet-membership-zero-construction-20261108/SOURCE_PINS.json)。本节补197的缺项初始化边界，使有限持有集合无需猜测新键四槽及count初值；不声称完整STL、分配失败或NPC生成已恢复。

- b3c654先查候选iterator并与end比较；非end时用45d3a8比较请求键与候选键。该比较读取DWORD并使用unsigned setb，不应把ownerUID树排序改成signed排序。只有缺项分支才构造新值；已有项直接返回其value，不清空槽或重置count。
- b3c564明确memset(this,0,24h)：36字节恰为四个8字节(index,UID)槽与末DWORD count。不是依据BSS或C#默认值推定零。
- b3c83e把DWORD key放pair+0，再把36字节值复制到pair+4..27h。b3c88a调用b3ca90执行带hint插入；新节点路径b3cfd8调用b3d3ac创建，再连接平衡树并增加树节点数。本文不将该树节点数与四槽value+20的成员count混同。
- b3d3ac在成功取得新node后，把node+20h交给b3d4e4；后者经45d136（placement位置原样返回）把整个40字节pair分五个QWORD复制到目的地址。因此成功新节点中value四槽及count确为零，而非仅临时局部变量清零后未实际安装。
- b3c828读取iterator中的node并返回node+20h；b3c654最后再加4，返回真实value地址。物理node+24h才是slot0，而不是node+20h。
- b3d3ac的异常支路包含节点释放及重抛；不能把分配失败默默转为可用空成员集合。树比较、分配及重平衡尚未作为完整运行组件恢复；此证据支持在明确成功创建的有限managed map上使用原零初值，不授权忽略容器失败、并发、对象池或原业务准入。

差距结论：四槽值初始化与成功复制已查实，可接197增删与196事件消费者；实际宠物生成、召回和当前Host订阅仍是独立未恢复链。已共享技能路线，未执行原GS或修改冻结代码。

## 200. NPC+D5移动基数字节的模板生产、kind门与后续更新

证据：[三个完整FDE9591字节核验](feature-gaps/npc-speed-template-producer-20261108/SOURCE_PINS.json)。另引用已固定[关联创建体94d6c2](feature-gaps/damage-association-list-create-20261108/94d6c2.asm)，不把模板字段名称单独当作赋值证据。

- 原5f6eec加载器以rbp-5C0为模板局部结构起点。5f71f6..5f7218通过KTab vslot50读取当前行第6列、default0，整数结果仅取low byte写rbp-572，即模板+4E。第2列同样取low byte写模板+44（5f711c），不是signed扩展后保存kind。原npcs表第6列标题“移动速度”仅作辅助对应，真正绑定由上述地址证明。
- 5ad3f6先受模板准入及其他上游步骤控制，5ad47f通过5f816a取得模板。5ad57d读取模板+44并zero-extend到NPC+15C kind。随后kind==5跳往5ad665，不执行D5模板赋值；其属性99/9A改用198节global Walk/Run。不能把所有kind的D5都无条件初始化为该列。
- 非kind5路径先执行5a9398等原步骤，再5ad5fb读取模板+4E，5ad603按原byte写NPC+D5。随后读取D5并sign-extend为int，依次60abe0(99,value,0)、60abe0(9A,value,0)。存储截断与消费有符号解释是两步，不能将128..255直接当正速度，也不能将这次属性双写改成调用60a824。
- 60a824普通分支之后读取的是当前NPC+D5，不是每次重查模板+4E。已证实更新者9061b6在到达其更新段时zero-extend旧D5，加该函数选中配置结构+0A的unsigned WORD，截断low byte写回D5，再signed读取写99/9A。这里不增加饱和或负值归零规则；完整函数的前置与配置选择保留，不能任意直接调用片段。
- 另有94d6c2：94dc12从其配置+150读取byte并覆盖D5；94eb3e之后对当前D5进行比例计算，94eb86再截断写回。两处均随后signed读取更新属性。它们是关联对象创建的条件执行片段，本节未把配置+150冒称NPC模板+4E，亦不宣称所有对象都会走这些片段。
- 5ad3f6本体有更多模板、所属、状态与业务步骤。只恢复“已到达模板赋值片段”的有限owner不等于恢复NPC完整初始化或注册；尤其不得触碰冻结构造入口。本节列出已核验生产者，不声称全二进制所有D5写入已穷尽或生命周期不可再变。

差距结论：技能线可以把已成功加载的原模板第6列经low-byte语义绑定到非kind5的明确已到达D5写入，再让后续60a824读取同一可变字节。kind5基数、kind7关联门和后续覆盖必须分别保持，不能用静态模板速度替代真实NPC状态。证据已共享，未执行原GS。

## 201. 蓝怪D5增量的真实配置、等级选择与零增量边界

证据：[90555c加载器与9060e8选择器完整2490字节](feature-gaps/blue-boss-speed-source-20261108/SOURCE_PINS.json)、[固定原表5660字节](feature-gaps/blue-boss-speed-source-20261108/RESOURCE_PIN.json)。消费端沿用200节9061b6完整体。本节不是新增蓝怪运行接入。

- 90555c原路径为`\settings\npc\blue_boss_settings.txt`，经f5a0d4加载；加载失败输出错误后结束此加载流程，不证明有可用默认全表。成功读取vslot28返回值保存到WORD this+1808，并从文件row2起循环至该返回值。不能擅自将所存count减一来“修正”原行为。
- 每行记录步长30h，起点this+8。named Level字段按default0读整数、截断WORD存记录+0；named MoveSpeed按default0读整数、截断WORD存记录+0A（905825字段字符串、90585b写入）。字段名称与目标偏移同时由原指令证明，不是按列名猜测。
- 9061b6从NPC+D6读取signed WORD作为9060e8输入；非正输入立即返回-1。选择器扫描signed WORD this+1808控制的行数，候选等级以unsigned WORD读取。仅当Level-input>=0且严格小于当前最优差值才更新候选，初始最优500、候选-1。因此差值恰500不选、并列保留更早行；不是随机选择、向下取最近等级或末行优先。
- 返回-1时9061b6在设置200000h标志及world模板计数增加之前退出。其他结果才到记录+0A的WORD增量与D5低字节更新；重复调用本体并没有在此处检查已有标志以保证幂等。
- 固定原blob d056f52b0b8a79fe211ca2b82b1a920d3f224545含99数据行，所有MoveSpeed字段都是0。这只说明这些实际来源记录的速度增量为0，不能删去原运行时D5写回及属性99/9A更新，也不证明整段蓝怪处理无作用（生命、经验、AI、计数等仍有实际行为）。
- 加载器保存原返回行数、从row2写入记录，与选择器扫描count之间的边界需原KTab行数合同和manager初始存储一并核实；本节不将99行文本直接包装成已恢复完整manager，不以未证额外槽默认0弥补。当前源投影仅限确切99条记录。

差距结论：D5累加源已从显式未知WORD收敛到原蓝怪MoveSpeed字段，固定源值为0；实际蓝怪准入、初始化尾部及世界调度仍独立未恢复。已同步技能线，未执行原GS或修改冻结构造/追击。

## 202. 蓝怪属性更新的实际准入顺序、world限制与最后概率门

证据：[905e4a、4d4a00及两world读取完整997字节](feature-gaps/blue-boss-admission-chain-20261108/SOURCE_PINS.json)，配合200节完整5ad3f6和201节配置/选择器。只证明原准入链，不在冻结构造中安装执行器。

- 5ad3f6到5ae264时先5a9398清200000h标志；第5个函数参数非0直接跳过蓝怪准入。参数0才以NPC+0C索引调用g_BlueBoss/905e4a；结果非0才调用9061b6，然后继续原模板脚本等后续。不能把“清标志”或“模板加载成功”等同蓝怪激活成功。
- 905e4a按顺序检查：NPC池解析非空、kind(+15C)==0、4d48e2检查4000h标志结果为0、signed D6经9060e8选出记录而非-1。任一步失败立即return0，没有提前消耗概率随机数。
- 后续读取NPC+74的world、global+1C及模板键。90c6d4查询world+B08的模板记录，缺项返回0，存在取value+8。准入把选中记录+22h的unsigned WORD乘1080，若global+1C>0且wrap32(global值-上次值)按signed比较小于这个积则失败。这里只固定原单位乘数与整数行为，不擅自把该global值视墙钟秒或补负值保护。
- 接着5d78e4读取world模板计数；90c752以NPC+AC字符串查询world+AE0表，逐条strcmp，匹配返回记录+28的DWORD，缺项返回0。该表步长2Ch（44字节）、读取循环上界来自world+AD8，未恢复其生产者，因此不能凭NPC模板数量代替返回值。
- 按原32位乘法/有符号除法计算limit=record+1Eh的unsigned WORD乘90c752返回值再除100，加1；随后以record+20h的unsigned WORD作signed上限裁剪。当前模板计数>=limit立即失败。这里不加入最小1修复，不把world查询或记录值假定为零。
- 仅通过所有前置后，读取record+1Ch的unsigned WORD调用4d4a00。该函数每次实际调用f628c6(100)，再signed比较结果<输入，返回0/1；不对输入0或>=100做跳过随机调用的优化，也不在此证明原RNG分布。905e4a将其非零结果转为成功。
- 准入成功与9061b6执行是分开的，后者重新解析NPC与等级记录并执行标志、world计数和属性修改。不能以准入时快照替代后续读取，也不能把消费/写入事务化、重复调用幂等化。

差距结论：蓝怪并非只由等级或固定配置决定。有限实现需按实际顺序保留world历史值、名称查表、计数与随机来源，当前来源未齐的地方继续显式依赖；未声明蓝怪、死亡计数闭环或Host已接入。证据已共享技能路线。

## 203. 蓝怪world名称表实际INI生产及历史值写入，更正步长

证据：[两个完整函数2943字节](feature-gaps/blue-boss-world-input-producers-20261108/SOURCE_PINS.json)、[原路径与字段字符串](feature-gaps/blue-boss-world-input-producers-20261108/STRINGS.json)。本节更正202文字解释的步长错误：90c752的实际乘法是((4i+i)*2+i)*4=44i，即2Ch，原反汇编证据未变；已通知技能路线，其尚未采用错误布局实现。

- 6db5c2使用解析后的地图名称组合`\maps\%s.ini`。INI成功后读[Main] NpcSorts、default0到world+AD4；0时直接成功退出该路径，不分配类型表。非零时按AD4*44字节分配并写world+AE0。
- 按i=0..AD4-1生成[NpcSort%d]节，Name以32字节限制写记录+0，再交4ce422做原名称转换；因此不能未经该callee就把INI字符串当运行时NPC+AC可比对名称。Level通过INI另一个读取接口写记录+20/+24，Number以default0写DWORD记录+28，正是90c752匹配后读取的值，不是运行时统计累加器。
- 之后加载`\maps\%sNpc_S.dat`，从二进制头取值写world+AD8并分配实例数据到AE8等。AD4类型数与AD8实例数是不同字段。原90c752实际用AD8作扫描上界，而AE0按AD4分配；这里如实保留不一致，不能静默改上界，也不能以未证内存内容支撑越界扫描。安全有限实现应把可访问长度作为明确限制并报告不支持域。
- 原模板历史值不是独立“上次出生时间”写入器：5d79d0仅在world+B08中已找到模板条目时，先写value+4计数，再取global+1C写value+8。缺条目无写入，不自动创建。90c6d4读出的正是此value+8。
- 因而任一实际执行5d79d0的计数更新都更新时间值，包括已查明的9061b6加计数及死亡链减计数；不能只在蓝怪生成时更新时间，或把它改成每world一个总时间戳。具体调用时的global值必须现场读取，不能用先前准入快照替代。
- 本次仅固定路径模板和字段来源，尚未选择具体world真实地图INI/Npc_S.dat并验证名称转换、类型/实例数合同；不声称该world输入已装载到Host。world+B08新条目生产及真实world生命周期仍是后续依赖。

差距结论：蓝怪数量上限输入来自地图类型配置Number，历史值来自模板计数setter的伴随写入。类型表/实例数上界不一致必须保留证据边界，不能用“合理修正”冒充原版等价。未执行原GS、未触碰冻结入口。

## 204. world NPC名称替换的真实规则资源与原模板历史条目首次生产

证据：[4cde90/4ce422完整1257字节](feature-gaps/world-npc-name-replacement-20261108/SOURCE_PINS.json)、[原名称资源](feature-gaps/world-npc-name-replacement-20261108/RESOURCE_PIN.json)。历史首次创建引用已固定[5d78e4](feature-gaps/death-world-template-counter-20261108/5d78e4.asm)。

- 4cde90先清this+639C0的规则数，分别加载`\settings\npc\npc_replace_name_old.txt`及`npc_replace_name_new.txt`；任一不可用返回失败，不能据此声称实际运行已安装规则。两表按较短行数逐行取对应数据，记录步长88h，旧name在+8、旧temp在+28h、新name在+48h、新temp在+68h，并保存两个相关整数派生字段。不是按key跨行join，也不依据新表重新排序。
- 4ce422拒绝空指针或长度0，遍历规则，要求记录+0的DWORD非零且strcmp输入与旧name(+8)相等，首个匹配才把新name(+48h)按调用长度strncpy覆盖，并强制buffer[length-1]=0。无匹配保留输入。不能将初始f5680b调用推断成后续哈希直接命中，实际循环使用字符串比较；也不把负长度当安全可用输入。
- 固定原gs树的old/new路径都指向同一个blob 99cb3bf35cc0aa4940f6c5656689205aef2df708，21510字节已核验，保存一份原GBK/CRLF资源。1218数据行的name最长16原字节。因此在这对固定资源成功按原路径加载、调用长度32的world名称域，命中时新旧名称相同且不触发长度截断；未命中本来也保留。该结论来自真实相同规则，不是把规则表假设为空，亦不代表其他配置版本或其他长度调用不改名。
- world+B08的首次模板条目由5d78e4在查询count缺项时生产：局部count和历史值分别置0，构造模板key及双DWORD值并调用插入；已有项直接返回value+4。缺项插入调用后本体返回0，不把当前global帧写到新条目。容器分配/插入成功域及异常行为仍须单独实现，不能从局部初值跳称整个world已恢复。
- 随后203的5d79d0只对已存在条目写计数及现场global+1C时间。202准入先调用只读90c6d4查历史（缺项0），再调用有插入副作用的5d78e4查count；故准入即使最终概率失败，也可能已创建count0/time0条目。不得将整个准入当纯查询或失败自动回滚。

差距结论：固定原名称配置可解除world名称“是否必然改名”的不确定性，但具体world地图文件与实际加载仍未证；模板计数读取具有首次插入副作用，需与时间setter顺序保留。已共享技能线，未执行原GS或触碰冻结代码。

## 205. 蓝怪9061b6速度之后的实际属性更新与AI对象切换副作用

证据：[完整函数及四个callee共1921字节](feature-gaps/blue-boss-runtime-effects-20261108/SOURCE_PINS.json)、[八项相对跳转表](feature-gaps/blue-boss-runtime-effects-20261108/TABLE_PIN.json)。9061b6复用200节完整原体，本次重新逐字节核验；未重复声称准入或速度片段已等于完整蓝怪。

- 90632a之后以NPC+1C0为属性对象。下列比例计算均先把record中的WORD零扩展，加100，与属性读取返回值做32位乘法，取有符号低32位后向零除100；不是宽整数无溢出计算。它不先统一快照全部属性。
- 顺序为：读属性1、使用record+02计算，先直接写NPC+1808，再依次60abe0(mode0)写属性1、2。然后读属性1B、使用record+10计算，先写属性1B，再将计算结果低WORD写NPC+1820；读属性1A、用record+12，先写属性1A，再写NPC+181C DWORD。属性writer的真实保护/副作用仍必须保留，不能以这些直接字段代替writer。
- 随后读1F再读1E，两者各用record+0C计算；先写1E再写1F；随后重新读1F写NPC+1814，重新读1E写NPC+1810。再读21后读20，各用record+0E；先写20后写21；重新读21写NPC+180C，重新读20写NPC+1824。后写入的NPC缓存取的是writer之后的现场读值，不是之前算术局部变量。
- 90663a把NPC+1240传给801316，实际读取this+A4 DWORD（即NPC+12E4）；按record+04同样比例计算后，5e173c只写this+A4。它不经属性writer，也不在本callee内通知或夹紧。record+14非零才直接覆盖NPC+1220 DWORD；零保留原值。
- AI切换读取record+06 unsigned WORD。0及大于7直接跳至906849，不替换当前AI。1..7经143CFB0相对跳转表分别使用global+1308E8数组的索引1、5、6、4、3、7、10。4f2eee仅在this非空时按signed index读取QWORD数组元素，否则返回0；它没有证明数组初始化、元素生命周期或索引容量。
- 对上述七个分支，58b1bc(this=NPC+EF8,newPointer,0)先读取旧this+A8；非空则调用旧对象vtable+30h，返回后才把新指针写到this+A8。第三参数0使this+B0保持原值。既不先检查新指针非空，也不跳过“新旧同指针”的旧回调。本次未确定旧vslot30实现，不能称其为析构、free或可省略的通知，也不能把该调用简化为无副作用赋值。
- 最后record+08非零才写NPC+F18 DWORD；零保留。函数并未在本尾部调用60a824。固定蓝怪表字段名提供配置含义，但不替代真实数组装载、旧AI回调及原属性writer依赖。

差距结论：下一可恢复的是有序持有属性计算和现场重读，不是只改D5的完整蓝怪。AI切换具有先调用旧对象再替换的生命周期边界；未固定其具体虚函数前必须保留真实依赖或停止，不能悄悄清空/释放对象。静态核验通过，未执行原GS、未修改冻结入口。

## 206. 蓝怪AI切换旧对象vslot30的实际空体与限定类型域

证据：[55adb6及两个构造完整155字节](feature-gaps/blue-boss-ai-release-slot-20261108/SOURCE_PINS.json)、[26个导出AI表项208字节及构造GOT重定位](feature-gaps/blue-boss-ai-release-slot-20261108/VTABLE_PINS.json)。

- 205的58b1bc通过旧对象vptr+30h调用。原ELF导出的26个IAI、KAIBase、K*AI及KSMAi系列主vtable，在符号地址+10h作为地址点时，该slot都指向55adb6。这里逐项固定了符号、虚表地址、实际slot文件偏移和原八字节，不依据临近函数反汇编标签猜归属。
- 地址点不是任意假设：55adc6经GOT1E8CA88（R_X86_64_GLOB_DAT→_ZTV3IAI）取表，加10h写this首指针；e08b78先调用55adc6，再经GOT1E8A968（→_ZTV7KAIBase）同样加10h覆盖vptr。随后清this+10起C0h字节，并把this+8 DWORD置-1。该构造不是实际global+1308E8各索引实例已安装的证明。
- 完整55adb6只有保存this、EAX=0、返回，不解引用对象、不修改对象状态，也不调用其他函数。对已确认上述地址点的旧对象，58b1bc调用此slot后才写新指针的行为可恢复为真实return-zero调用；它不是析构/free，不应凭“切换AI”臆造释放。
- 这补足了205的具体callee条件域，但不取消现场类型与生命周期边界。未知vptr、修改过的虚表、其他类或未初始化对象不能自动按该空体处理；26个导出表也不证明整个程序没有其他间接目标。仍需查global+1308E8数组实例构建、NPC当前AI绑定及真正Update/施法虚槽，才能声称蓝怪AI实际执行闭合。函数返回0亦不表示新指针已成功初始化或具备有效技能。

差距结论：可替换明确类型域内的旧AI空回调依赖，不能借此把全部AI替换当无条件无副作用操作。表与构造只做静态读取，未运行原GS，未触碰冻结追击/注册入口。

## 207. 蓝怪新AI实际全局数组构造、七类映射及初始化虚槽

证据：[554718、七个派生构造、e0b932共九个完整FDE4026字节](feature-gaps/blue-boss-ai-array-install-20261108/SOURCE_PINS.json)、[数组store、构造GOT与两虚槽](feature-gaps/blue-boss-ai-array-install-20261108/INSTALL_PINS.json)。上游引用198已固定4affe1：4b0b29将global+1308E8传给554718。

- 数组并非蓝怪切换时新建，也不是把配置AI字段直接当技能ID。554718在全局初始化中依次分配、构造对象，把指针存入数组对应槽，再对选中的这些对象调用vslot18(this,0,index)。蓝怪9061b6随后读取此共享数组元素并交给58b1bc；其切换函数没有为该NPC另外分配新AI实例。全局初始化到达/分配成功仍是运行前置，不能仅凭静态源宣称Host已初始化。
- 蓝怪配置AI 1..7对应数组索引1、5、6、4、3、7、10；各索引实际构造分别为e02d1c(KActiveAttackAI)、57f260(KPassivityAttackAI)、5735c0(KGroupAttackAI)、5850a4(KPickCorpseAI)、dfcec0(KActiveAttack2AI)、579404(KHostility)、822904(KAreaActiveAttackAI)。七类对象均在这条路径申请D0h字节。原初始化执行顺序并非配置序号顺序，不应以排序后的映射表替换初始化程序。
- 这些派生构造先调用e08b78基类初始化，再经各自GOT导出vtable地址+10h写vptr，并写各自后续字段；不是只有一个标签字段的空壳。具体完整字段写入保存在每个asm，未将其整数常量擅自当技能ID。
- 七个构造绑定的实际vslot18全部是e0b932：参数esi必须恰为0，否则返回0且不写；接受时将edx写到this+8 DWORD，返回1。554718给esi=0、edx=数组index，故这是实际初始化索引字段，而非执行技能、装载NPC或执行脚本。存槽发生在这个调用之前，返回值没有用来撤销已存指针。
- 七类的vslot30也都指向206固定的55adb6空返回体。特别补核KHostility：其类名不含AI，未列入206按名称选择的26表样本，本次独立核验其构造、vtable及slot，避免把先前样本误当程序全部AI类。
- 554718包含分配及构造异常清理路径，不能把“某对象构造失败”擅自转换为整数组成功、清空所有已安装槽或自动回滚。这里固定完整体但未移植分配器、异常展开或所有其他数组项。当前代码恢复仍需真实共享对象owner及Update/技能分发，不得用新索引字段代表攻击已经发生。

差距结论：已从蓝怪配置跨到真实全局对象类和初始化索引，补足新指针来源；经验字段读写已有205独立证据，但经验奖励交付及AI Update到技能执行不因构造完成而自动闭合。未运行原GS或改动冻结入口。

## 208. 蓝怪共享AI的真实定时分发、NPC上下文及公共Update入口

证据：[六个完整FDE3432字节](feature-gaps/blue-boss-ai-update-dispatch-20261108/SOURCE_PINS.json)、[七类Update虚槽56字节](feature-gaps/blue-boss-ai-update-dispatch-20261108/UPDATE_PINS.json)。上游引用已有5aa094完整体：5aaa43调用5d6ebe(NPC,2)，仅返回0才在5aaa5e调用58b392(NPC+EF8)。这只是已到达该处的局部门，不能跳过此前NPC更新条件。

- 5d6ebe直接返回NPC+138 DWORD与参数的位与，故这里是bit2门，不是猜测的HP/死亡检查。
- 58b392首先通过4d4a8a读取global+1C，做32位减this+0，按无符号严格大于this+1C判断到期。相等不执行；回绕按原32位处理，不可改成有符号时间或毫秒。未到期返回0且不更新this+0。
- 到期后先检查this+A8共享AI指针，再检查this+B8上下文，二者非空才再次读取A8的vptr+10h，现场重读B8和A8后调用(A8,B8)。不是把NPC嵌入控制器当AI实例，也不是用AI指针代替NPC上下文。任一为空时跳过虚调用，但仍重新读取global帧写this+0并返回1；回调返回值不影响该结果。回调若异常未返回，不能伪造后续更新时间成功。
- 58b22a只把第二参数写到控制器+B8。58b040在多字段初始化及591c22调用之后，才通过58b22a绑定传入参数。控制器+A8/B0置零和上下文绑定是不同操作；本次未固定58b040所有上游实际NPC实参和591c22依赖，不把显式测试上下文当真实构造已经完成。
- 207七个具体类的vslot10实际全部指向e09052，而非各类直接施法函数。完整体已提取：首先调用传入上下文vslot10，返回0直接到公共返回1；随后含目标、时间、距离、NPC池查找和成员函数指针分发。构造中的奇数函数字段需按成员函数指针虚槽规则解释，不可把例如41h当技能65或裸代码地址。
- 这固定了共享对象到真实更新函数的入口，未逐项恢复e09052的全部目标/动作分支。尤其原蓝怪AI5映射到数组3的KActiveAttack2AI，只能据此确认其Update入口相同，不能声称七类行为相同或已连接技能receiver。后续需结合各派生构造的成员函数字段与各虚槽实际实现；不改冻结追击或NPC注册路径。

差距结论：可先恢复真实时间门和共享AI/上下文分发合同，保留到期但无对象也推进时间的细节。Update成功返回不等于施法成功，经验字段缩放不等于奖励交付。静态取证，无原GS执行。

## 209. 原蓝怪AI5的成员方法解析及真实技能动作3生产边界

证据：[e09c58/e09e1c完整1530字节](feature-gaps/blue-boss-ai-attack-methods-20261108/SOURCE_PINS.json)、[ActiveAttack2七项成员方法虚槽](feature-gaps/blue-boss-ai-attack-methods-20261108/PMF_PINS.json)，构造dfcec0及公共Update e09052沿用207/208已核验原体。

- AI5映射数组3，实际KActiveAttack2AI构造字段20/30/50/A0/80/B0/C0分别为49h/59h/79h/C1h/C9h/A1h/E1h，配对this调整值皆0。原Update按奇数标记取vptr+(字段-1)，不是把这些值当技能ID或直接call地址。对应目标依次e09c58/e09e1c/e0a656/e0b0fa/e0b1e8/e0aa56/e0b4d0；本批完整核验前两体，其余仅固定表项，不宣称全部已恢复。
- e09c58不是简单无副作用目标判断：第三实参非空才继续，读取该对象+1240的5e1f5c结果，正值经NPC池解析成功可替代用于后续记录的第二实参；然后对第三实参的F60/F68/F24/EFC/F00/F20等现场字段更新。缺目标返回0。完整体保留精确顺序；不将这个通知/记录方法冒充候选生成器。
- 公共Update在已到达e09503时，经对象+30成员方法调用e09e1c(this,当前NPC,目标NPC)。返回非零后清当前NPC+F68，并分别读取现场global帧写F20/F1C/F60；返回0转向另一个成员方法。Update此前目标准入/时间门仍未实现，不能从此段直接绕到动作生产。
- e09e1c先调用58b442(NPC+EF8,&skill,&level)，之后仍保留flag4000特殊分支：读取生命值/上限、935066规则以及可能改变技能容器/提示的流程。本次不假设flag4000一定为0，也不把初始选择器输出当后续不可变。普通汇合点e0a0a2要求skill>0；若当前skill/level不同则5c115e更新。
- 接着用双方4d48bc值调用4ca0a4，并要求结果严格小于56d66a(NPC)；不满足保持返回值0。通过后6c0140(manager,skill,level,0,-1)查询真实技能对象。技能对象非空时，以其vslot10(selector4)取得类型：3、25排除，0且4d4906(NPC,7)非零也排除。其他才继续vslot18(selector1,level)取bit2。
- bit2非零取当前NPC的4b9eca标识，零取目标NPC标识；以32位wrap的(level<<16)+skill打包，调用5aca52(NPC,3,-1,标识,打包值,0,0,0,0)。这里确实生产动作3，但不直接调用伤害receiver，也未证明动作消费/技能成功。没有把GUID与slot/index互换。
- 关键返回语义：通过距离门后，即使6c0140返回空，或类型门排除，也跳到e0a2c9令返回值1；实际5aca52返回值同样不用于本函数判定。因此Update记录时间的“非零返回”不是成功施法证据，也不能改成只有成功动作才更新时间。

差距结论：已固定AI5到真实动作3请求的来源路径与失败返回区别。尚需选择器、特殊规则、动作消费和实际技能对象/receiver运行依赖；本批未执行原GS、未触碰冻结追击入口，不声称经验奖励已交付。

## 210. 动作3实际消费者、state7及技能脚本回调尾的边界

证据：[6c124a完整1596字节](feature-gaps/blue-boss-action3-consumer-20261108/SOURCE_PINS.json)、[原路径/事件名/state7表项](feature-gaps/blue-boss-action3-consumer-20261108/DATA_PINS.json)。动作分发引用既有damage-action-dispatch/5ae43e.asm和1387714跳表；5b880c引用既有reverse/gs-ai/phase2/payload/evidence/5b880c.asm，不重复发布原701函数，也不改冻结入口。

- 原动作3跳到5ae4e0；kind13且当前state5跳过。其余先调用5b880c，再读取当前12FC低16位经5d7250查询类型，随后仍有失败清1388/138A、5b6276或168效果撤销等后处理。不能以排队等同消费者已完成。
- 5b880c入口解包skill=12FC&FFFFh、level=(12FC>>16)&FFh，level不是完整高16位。先关联对象4ec042门，再5bfcb6；后续仍有属性、技能、目标及随机条件。该完整体此前已固定，本次只串明实际调用，未重新实现或绕过701限制。
- 已到达5b9f13尾部时，先60fad4(200h)、5a9398(mask400h,1)、5aaec6(state7)，然后从当前1388 signed WORD及138A signed BYTE读取参数调用6c124a(manager,NPC,skill,level,-1,-1.0f,0)。末尾强制返回1，并不使用6c124a结果证明命中。state7原表1C22630为直接成员5bea98、adjustor0；不能把“请求state7”当5bea98已经运行。
- 6c124a不是直接扣血或经验发奖函数。它从运行对象虚槽解析NPC/关联玩家，取原脚本`\script\global\skill_process_callback_s.lua`；脚本对象缺失直接离开。准备PlayerIndex后，按manager内映射和事件位图决定调用。此caller的参数-1使需要非负该参数及正浮点值的前段分支跳过，不应补造触发。
- 对manager+1F8，按skill找项并测试事件位；命中时以该事件函数名和格式ddd传skill、-1、level。随后按5d7250类型查manager+228，检查事件位并遍历后续排除skill列表，未被排除才以-1、type、level调用。两类规则是顺序独立检查，不是第一命中后直接返回。规则映射来源及脚本本体尚待单独固定，不能假设为空或必命中。
- 本次事件0通过GOT1E8C620所指原固定32字节名称表项精确为do_skill_burst。每次回调前后还存在f6794e/f6798e保存恢复调用；不绕开这些依赖直接调用同名Lua。事件名并不证明飞弹、伤害或经验已经产生。

差距结论：蓝怪动作3能够落到通用消费者，但真正持续施法state7、脚本事件规则及伤害执行仍是不同阶段。下步应查5bea98与回调资源/映射，而不是把6c124a当最终伤害或奖励出口。仅静态取证，未运行GS或改冻结代码。

## 211. state7持续技能的真实结束门、逐帧调用与后续技能重入

证据：[5bea98、5d74f8、5b55b6、5b9fb8、69c818五个完整FDE7035字节](feature-gaps/blue-boss-cast-state7-20261108/SOURCE_PINS.json)。这是210的state7消费者证据，不是直接将AI动作请求视为完成攻击。

- 5d74f8仅NPC+140为7/8/F/E/10时，通过signed WORD1388及signed BYTE138A调用6c0140(manager,id,level,0,-1)；其余返回空。5bea98每次先调用它，空则清1388/138A并调用5b6276后退出，不继续虚槽读取。
- 技能对象存在时，先vslot10(selector4)读取类型，再5b55b6判断signed32(18B0)>=signed32(18AC)。此比较不读取全局时钟，也不是18B0>=0即可结束。下面结束和未结束两分支不可互相替代。
- 未结束路径把技能对象、NPC+0C索引、当前signed level、12F4、12F8、18B0和13C4地址传69c818。该函数再次查NPC池，检查level>0且不超过5d71b8(manager,skillObject+8,1)返回值；否则直接离开。完整体还有按18取余的分支、其他技能查询与后继调用，不能用一个“已执行”callback代替全部伤害生产。
- 69c818返回后重新读取state；state仍7且类型11h时，18B0为0先清18C8，再5bce04。随后读取属性12D；18B0为0且其正值才609b7e。接着调用技能vslot20(selector10h,signedlevel,NPC)，若NPC1398>0则对返回值做wrap32乘100后signed除1398，否则阈值0；仅当前18B0恰等于该阈值才调用5b9fb8。不是“大于等于后补触发”，也没有一次性成功标志替代这些现场读值。
- 5b9fb8再次调用5d74f8，不复用外层技能对象；空直接返回0。非空时有6b421e、C2相关属性调整、5aaec6及6c124a调用，完整原体已固定，尚不把其分支当无副作用结束。此重查是实际生命周期边界，回调改变state/skill会改变结果。
- 结束路径先5b6276；类型Ah还有6b3c14，关联对象存在则6b4dd0。当前1388写13A2；13A4由现场帧加上技能vslot18(selector13h,level)、属性110、关联返回signed byte的和乘global12EF08生成（32位运算）。之后仍可能通过关联/5ce6fc对象调用4e03b2和4e0456，并以6c124a事件3通知，不能略过当成纯冷却值写入。
- 结束后的技能vslot10(selector13h)给出正值且selector14h为0或1时，才进入后续技能路径；selector15h为0时5ffc8a更新12F4/12F8。再把新技能与当前signed level打包12FC，1440/1441打包1300，直接调用5b880c，返回后现场18B0做减1。该重入不经过AI重新选择，也不保证新技能消费者成功；其他路径清1388/138A。

差距结论：已固定持续技能与结束、后续技能重入的真实分叉，最重要下一缺口是69c818具体效果/飞弹分支及5b9fb8结束副作用。奖励交付仍未从这些调用得到证明。未运行原GS、未修改冻结代码，已共享技能路线。

## 212. 持续施法每18tick资源门：替代技能、实际扣费与失败后继续

证据：[69ea1c及两字段getter完整FDE共5645字节](feature-gaps/skill-frame-periodic-gate-20261108/SOURCE_PINS.json)，[逐分支边界](feature-gaps/skill-frame-periodic-gate-20261108/README.md)。调用者69c818沿用211的完整证据。

- 69c818仅signed tick对18余数为0时进入该门，包括tick0；不是新增时钟读数或已证实秒间隔。6b15c8读取NPC1394 signed WORD，6b15de读取1396 unsigned BYTE，不能套用当前138A的signed语义。ID正且6c0140非空才将两者替代本次查询对象/等级，查询失败保留原值。
- 实际调用69ea1c(selectedSkill,index,level,0,1)，第四参0启用扣费而非只读检查，第五参1选择持续成本。callee重查NPC与等级范围，再依赖真实关联对象、技能数值虚槽及属性。保存完整体不代表这些数据已接入。
- 已明确HP成本正值经过属性35及可能的B4/B3转换后，先比较属性2；不足时第四参0写HP=1并记失败继续，足够则mode1减成本。随后关联对象非空且内力成本正值才处理属性F，不足写0并记失败继续。不能把“失败”处理为无副作用原子回滚。
- 第五参1跳过初始HP百分比而用selector23，关联内力固定成本用selector1B或原等级记录；两个库存项循环均被此第五参门跳过，不能从完整callee含库存调用推断持续技能必扣道具。
- callee返回0时，caller请求action8，参数仍取**原技能对象**+8，不是替代技能ID；随后仍落到69ca0c读取原技能+2C并处理后续分支，没有当场return。action请求不能等同死亡已经交付或本帧已停止。

差距结论：每帧调用的早门本身有真实资源副作用，必须先于后续效果/飞弹分支恢复；当前仍未证明完整69c818、实际伤害及死亡经验交付。未运行原GS，未触碰冻结代码，已与技能线共享。

## 213. 技能帧目标转换与实际类型分发不能等同命中

证据：[三个完整FDE4315字节](feature-gaps/skill-frame-target-normalization-20261108/SOURCE_PINS.json)、[原51项类型跳表204字节](feature-gaps/skill-frame-target-normalization-20261108/TYPE_TABLE.json)、[完整转换分支说明](feature-gaps/skill-frame-target-normalization-20261108/README.md)。复用已有69c222/6a2804原体，不重复堆放。

- 69c818的十个12byte槽按精确tick触发；旧tick才清active，初始化只写slot0相关字段，不清整个数组。普通路径选中skill ID与原ID相同跳过69c222，否则成功转换才进6a2804；其返回值不作为该循环的成功门。
- 69c222处理非负坐标、A=-1及A=-2三种输入。mode是skill30，flags在skill9C+160h*level。mode0有位测试，mode2有精确相等，且A=-1时两者也用精确相等；不能统一成一个“flags包含self位”的通用条件。原目标查找可能先发生再被self重写，顺序不能省略。
- A=-2、mode2没有成功self/关联重写而resolvedIndex>0时，两次调用5d78d2和5d7ab4；mode1一次。5d7ab4由object3C世界索引及90..A0字段调用6d99d0，不直接把原字段当像素。这里保留实际重复读取，不用缓存快照消去。
- 6a2804还会重新查NPC及目标，实际类型由skill18选51项跳表，不是上述mode30。类型0/1/5/10/50走6a3714的末栈参0，19走末栈参1，其余类别另有分支；不能把该调用统一当飞弹已创建或伤害命中。

差距结论：已补目标编码转换及类型选择的关键可执行边界；下一6a3714实际生成、完整命中与死亡经验仍待证明。仅静态核验，已共享技能线。

## 214. state7发射布局到池槽创建：返回1不等于生成成功

证据：[三个完整FDE5346字节](feature-gaps/skill-frame-emission-dispatch-20261108/SOURCE_PINS.json)、[五类原跳表20字节](feature-gaps/skill-frame-emission-dispatch-20261108/SHAPE_TABLE.json)、[分支说明](feature-gaps/skill-frame-emission-dispatch-20261108/README.md)。本轮衔接213的6a3714，不把派发视为伤害。

- 6a3714入口vslot18(selector3F,level)<=0或skill84==1时直接返回1，不创建对象。位置来源、方向与skill7C基础点确定后，skill78五类分别进入6a3ef4/6a40fa/6a4252/6a45dc/6a4798。其返回均不检查，仍可能执行道具尾并最终返回1。
- 6a3ef4重新调用vslot20(selector3F,level,NPC)读count，不能复用入口另一个虚槽结果。间距来自末byte非零时32，否则等级字段1A0；1A4为0时方向+16并仅在signed>63时减64一次。起点偏移为wrap32(-spacing*trunc(count/2))。
- 每次三角查表乘偏移采用wrap32和算术右移10；坐标负则只增loop index，不增offset。有效点才调用普通6a4a92或特殊6a5590，返回<=0立即停止；成功才增offset。不能把布局改成跳过坏点后继续移动，或虚构成功数量。
- 普通6a4a92验证skill74模板号、重查NPC，调用6b1606(manager,world,x,y,template20==1)；正索引才取stride120实际槽。之后仍有大量模板/虚字段写入与关联回调，slot60=0/5C=-1后调用e23b26；正常返回为现场slot2C重读，不是早先索引缓存。

差距结论：已将state7路径追到实际池索引及槽初始化边界，下一应恢复6b1606与e23b26的完整契约，再连接现有有限owner。仍未宣称原技能成功生成、碰撞伤害或死亡经验已闭合。已同步技能线，未执行GS或修改冻结入口。

## 215. 飞弹分配包装的失败增号与8C清零真实边界

证据：[6b1606、e23b26及既有6954a6完整FDE884字节](feature-gaps/missile-allocation-wrapper-reset-20261108/SOURCE_PINS.json)，[顺序及边界](feature-gaps/missile-allocation-wrapper-reset-20261108/README.md)。纠正214留下的“状态转换”待查概念：e23b26完整24字节仅写slot8C=0，不是实际激活入口。

- 6b1606末byte为0时调用6954a6第五参0，不读写manager70。末byte非零时将现场70作为第五参；callee返回后仍重读70，-1写1，否则再读70做wrap32+1，然后返回保存的callee结果。**失败也增号**，不以正索引为条件。
- manager70=0的非零flag路径会把0传下去，因此6954a6成功时跳过两关联map写，wrapper再把70改1。-1则是非零关联key，不能自行当保留空值过滤；INT_MAX递增会溢为INT_MIN。尚未证明初始化和键冲突行为，不能改成保证正值唯一的生成器并称原版。
- 6954a6坐标转换已先写预览槽90..A0，后续region/1F80失败不等于槽内存无改动；成功才写2C/3C、region成员、活动索引，最后按非零关联key写两map。其和包装增号是不同提交阶段，不能合并成全有或全无事务。
- e23b26唯一对象写是DWORD8C=0，既不发消息也不登记世界。6a4a92在此之前写60=0/5C=-1，之后仍有类型/模板回调；不能把这个短函数称完整状态激活或飞弹已能命中。

差距结论：已明确原包装、分配提交及单字段重置的全部直接行为，真实模板、world生命周期、关联map初始化及后续碰撞伤害仍须连接。静态核验完成并共享技能线，未改冻结代码。

## 216. 飞弹创建后通知并非激活，另有两类NPC关联登记

证据：[64ae3e/64b370/6b5190/6b5524四完整FDE1509字节](feature-gaps/missile-post-create-links-20261108/SOURCE_PINS.json)，[顺序与字段](feature-gaps/missile-post-create-links-20261108/README.md)。继续215的e23b26之后，避免把通信叫作world登记。

- template20==1时64ae3e仅接受slot8C为1/2/3。刚由e23b26写0的同槽若未变，立即调用会直接退出，不发2B包。后续区域update调用仍须读取真实phase，不能永久跳过。完整体的21byte2B广播需技能、关联ID、位置及邻区接收者过滤，不写8C也不插region链。
- 64b370是另一个4byte76包：lowWORD输入slot28及lowBYTE(695b54(manager,玩家NPC的GUID,slot28))；前置为4e3452非空、connection非负、send callback非空，发送时再读callback/connection。不能用常量替代695b54或把callback调用等同送达。
- 6b5190在caster14D8+2E0按slot30.vslot10(selector0)索引子容器，再插入飞弹index。6b5524则是另一个type1C分支：selector0→5d739c映射正值→(mappedKey,index)插入14D8+310。不是同一张表，也不是世界激活；底层重复键、释放和映射来源仍需真实callee。
- 世界成员/活动索引已在更早6954a6提交，这些创建尾副作用不得合并成“通知成功才注册”事务。两关联后续清理与实际phase生产是下步集成边界，成本/碰撞/伤害/经验均未从此得证。

差距结论：创建后实际通知门与两种NPC关联入口已固定并同步技能线，尚未恢复完整原版创建/回收闭环。未运行原GS或修改冻结入口。

## 217. 飞弹phase0实际准入与phase1生产，失败也可能已修改对象

证据：[三个完整FDE3597字节](feature-gaps/missile-phase-zero-activation-20261108/SOURCE_PINS.json)，[逐段门及依赖](feature-gaps/missile-phase-zero-activation-20261108/README.md)。继续216的真实phase生产，不把分配成功当激活。

- e23b3e先查caster，负slot64另受模板2/3、caster15C及当前技能限制。当前技能selector0与本skill.selector13相等会走强制退役，不是匹配准入。signed88>=68才调用e23cf4，true才到e24486；等待分支不在本函数递增88。
- e23cf4会先按位置差改slot40/44，再6d9ade写90..A0，随后才可能因目标身份/world失配返回false。不得把它变成纯检查或自行回滚；完整方向/虚字段后段仍须恢复。
- e24486重查caster空不写phase；普通模板路径到尾写8C=1。template20==4且735d6c(slot5C)为false则必须先创建关联NPC，失败调用e275c4(1,0)并退出，不写1。成功还涉及记录属性、1840期限、1344/1348与E8/EC身份绑定、slot5C/60回写和64acea通知，最后才写1。

差距结论：原phase生产已定位到实际写入及有副作用的前置，不可用无条件phase1替代。关联创建、state7非空关联成本及初次库存分支仍未闭合；已共享技能路线，未运行原GS。

## 218. state7非空关联的HP/mana转换及非原子库存成本

证据：[69ea1c完整5599字节复核](feature-gaps/skill-associated-cost-conversion-20261108/SOURCE_PINS.json)、[原double常量](feature-gaps/skill-associated-cost-conversion-20261108/CONSTANTS.json)、[公式与边界](feature-gaps/skill-associated-cost-conversion-20261108/README.md)。补212之后未闭合的成本中段。

- HPcost>0且关联指针非空只是入口；F/B4/B3/1E5均读取caster，不是关联对象。currentMana必须严格大于既有manaCost，之后按B4、B3读取，两个正值才读1E5。
- 原浮点常量为-100和1，因此先float32(1-1E5/100)，负归0，再与float32(B4)相乘并cvttss2si。transfer使用wrap32乘积除wrap32(B3*10)，受剩余mana上限约束；增加manaCost，再以wrap32(transfer*B3)/10减少HPcost。不能用纯整数百分比或64位无溢出重写；异常除法须明确有限域边界。
- 先HP后mana不足路径会部分写入并累计false，不是事务。第五byte1跳过库存，但此前69f338等额外资源段仍在，不能把已恢复HP片段称完整周期成本。
- 第五byte0库存第一循环为五对2B..2F/30..34字段，经766042查询、76a31e消费；不足时变更路径可消费剩余量后继续，检查路径才立即失败。第二循环及具体库存callee仍未恢复，不声称真实扣物已完成。

差距结论：可供技能路线实现非空关联的精确数值/调用顺序，实际属性生产和全成本链仍待连接。已共享，静态核验未运行原GS。

## 219. 周期成本尾部的零门证明与初次库存类别差异

证据：[完整FDE5639字节](feature-gaps/skill-cost-tail-periodic-20261108/SOURCE_PINS.json)、[原脚本字串](feature-gaps/skill-cost-tail-periodic-20261108/SCRIPT_STRINGS.json)、[分支说明](feature-gaps/skill-cost-tail-periodic-20261108/README.md)。明确收窄218节保留边界。

- 第五byte恰1且已到69f338，四额外资源local各初始化0，来源分支均跳过，正值门均失败；7DF检查及两库存循环也跳过，69ffeb直接返回已有累计结果。该域可以恢复尾部，不需假造资源回调；此前非空关联成本仍不能跳过。
- 初次额外资源包含caster11、BD及关联871A8/91158，BD足够扣减后还要5d769c与5ce1d8；91158不足直接返回false，不是所有资源统一清零继续。
- 第二库存类别以signed packed>65535才取高16，否则3。B/F真实槽校验后查询实际子ID，原尾明确不执行76a31e消费；类别11走guding.lua两个具名函数及caster1110数量，普通类别才走2/2查询和消费。不能复用第一循环而抹平差异。

差距结论：周期尾部已得有限可达闭合，初次资源及第二库存调用边界已定位。脚本/库存callee与phase1完整执行仍未恢复，已同步技能路线。

## 220. phase1期限与技能后继节拍，蛊虫实际库存脚本

证据：[e2494c完整1902字节](feature-gaps/missile-phase-one-cost-script-20261108/SOURCE_PINS.json)、[固定guding.lua原blob](feature-gaps/missile-phase-one-cost-script-20261108/RESOURCE_PIN.json)、[精确规则](feature-gaps/missile-phase-one-cost-script-20261108/README.md)。

- phase1期限到达或速度耗尽时，模板50非零先e27224，再无条件e275c4(force0)，不是二选一。特定技能20/9门还检查caster移动；BYTE14以signed值改变0C，再byte回绕衰减，不能换unsigned速度公式。
- 尾selector49/4A正值门后重新调用4A作除数，不能缓存第一次结果。type4另一节拍没有88>0限制，以slot20拆技能/等级、slot5C为source调用6a2804。两套触发顺序及实际可达性必须保留，返回不证明发射成功。
- 原guding.lua已取7818字节并验证blob：可用蛊虫=背包(2,17,id)+任务2201+id-1；删除优先任务计数，不足再从背包扣差额，DelItem恰1后才清任务/同步。其与外层不足时消费现存量是不同层次，不可合并为单个普通物品扣减。

差距结论：phase1首尾与类别11真实脚本已有来源依据；中段完整运动、6a3260及引擎脚本返回桥接/同步仍未闭合。已共享技能路线，未执行原GS或脚本。

## 221. 原飞弹关联容器与当前 NEW 退休凭据是两份不同契约

证据：[源码对照与精确行号](feature-gaps/missile-owner-association-boundary-20261109/README.md)、[可复核静态校验](feature-gaps/missile-owner-association-boundary-20261109/verify.py)。复用216节6b5190/6b5524及既有4f5058原体，核对三函数连续字节、长度和已存哈希共468字节；未重新取得ELF或重新证明FDE，没有运行原GS或实际玩家路径。

- 原6b5190向caster owner+2E0按skill selector0取得的子容器写入池索引；6b5524先5d739c映射、仅正值才向owner+310插(mappedKey,index)。这两类关联不能合并为一个cast完成标记。4f5058包装按容量分支，空余路径在构造调用后把end增加4；包装没有去重比较，不能据名称自行改为HashSet。更深构造/扩容和释放契约仍须各自证明。
- 当前StationaryMissileLifecycle明确只对NEW accepted-Core时序作纯决策，不接收native池索引或caster关联容器。MobileOrdinaryRootCastPolicy中的RetiredFrame/RetiredMs及Complete属于有限凭据验证；不能用它们证明原2E0/310登记已经解除或池槽可安全复用。这不是否认已有普通攻击可用，而是限制本次对照的方法和记录能证明什么。
- 后续原版接入须先补两种容器的真实生产/消费、重复索引与复用、正常及异常释放顺序，再在实际普通玩家owner验证caster/world先退休、旧索引重用和重复退休。当前NEW规则继续保留，不能添加空清理回调后声称原版闭环。

差距结论：补齐“原版已取证”到“当前实际实现”之间的明确边界及下一步验收要求，不以静态文档或组件通过冒充上线。旧npc-linked-tree-release草稿缺少本轮可验证的来源/调用关系，已原样保留且未收入提交。

## 222. 新玩家/怪物技能的到期效果须单独准入，不能只复用 Retire 时序

对照：[当前普通攻击与大须弥辅助器的范围及验收清单](feature-gaps/missile-expiry-admission-20261109/README.md)、[静态校验](feature-gaps/missile-expiry-admission-20261109/validation.json)。本节不重复220的原期限/节拍重建，而是明确新增技能接入时缺少什么证明。

BasicAttackMissileSource固定prototype74、delay5/life11；DaxumiMissileSource限定静止、单stage/单missile、NEW速度100及无Next。两者的时序返回不能代表任意模板到期行为。原e2494c到期时template50非零会在同次正常路径依次调用e27224和e275c4；前者还可能调用效果入口及后继分发，不能因为helper返回Retire就跳过，也不能把两个调用拆成“下一帧二选一”。反过来，调用了效果入口也不证明伤害或实际释放完成。

差距结论：新增玩家/怪物技能必须以真实模板/技能值证明这些分支不可达，或另外恢复有序owner路径；不能把“无Next”注释当作所有模板到期无效果的证明。给出6项待做验收，包括期限边界、效果旗标、内部门/后继门、首回调改状态、越域拒绝和真实owner接入。仅复核2065字节既有原体及当前代码边界，不改玩法、不执行上述验收、不宣称上线。

## 原AI组件到Host的接入边界补核（710af630）

[固定提交调用链核查](feature-gaps/ai-host-call-boundary-20261109/README.md)确认：Table5有限pair已有实际筛选与四字段写入，但两工厂的显式调用仍只来自tests；实际Host条件field路径走NEW毫秒控制器、permit及cue/可选health。首个缺口是认证会话到原pair/上下文的显式构造绑定，不是缺一条筛选函数或伤害调用。来源组件、测试调用与Host接入分别计证；不据此开启701或旧追击/回位。下一步可先补无写入模式合同回归，原伤害接入仍需完整owner/帧源/池/身份适配证据。

## NEW显式V4受击打断：新增玩法不关闭原版受击差距

已发布技能分支提交 [ff9cb58defe6715dafcc8ad3f86873bf86f8749c](https://github.com/balbalbal-tech/xinWuLin/commit/ff9cb58defe6715dafcc8ad3f86873bf86f8749c) 增加可选 `NEW-source-policy-windup-hit-interrupt-protect-next`。这不是main b40e2c878已集成，也不改变上节固定710af630原AI/Host接入核查。详见该提交的 [规则及验证记录](https://github.com/balbalbal-tech/xinWuLin/blob/ff9cb58defe6715dafcc8ad3f86873bf86f8749c/docs/field-windup-hit-interrupt-20261109/README.md)。

- **新增有限规则：** 实际Core提交正伤害后，只对存活、同generation/identity且前后HP差等于该伤害的目标检查当前windup；提交后现场时钟严格 `now<Due`、同玩家life且未受保护才取消该精确intent。保留原攻击冷却，不撤销已提交伤害，不追回已到期命中。下一次成功安装的windup免于此类打断，但仍受伤、可死亡/超时/失去接触；保护仅在Add成功后消费，不因失败permit消耗。仇恨清理、死亡、换代、退休清未用保护，transfer不迁移旧intent/保护。
- **入口与隔离：** 必须经既有显式V4和独立启用的map-owned health配置；Parse→health authority共同构造（包括AdoptTransfer）→controller真实传参，session仍使用既有windup调度。默认JSON和启动脚本不改；旧instant/旧windup不读新增提交后时钟。FieldProactive启动器仍拒新timing，真实服务器BindBundle也新增拒绝，不能绕过脚本组合。提交后clock/life异常只退役AI并返回原已提交结果，不恢复追击或重做伤害。
- **实际证据分阶段：** 114份真实ConfiguredWorld/bridge源码闭合集引用86个核哈希依赖。30项覆盖配置、真实Core/持久journal/controller/health、取消/保护/冷却及Due；294项覆盖故障、保护、死亡重生与实际transfer；随后379项验证最终选项隔离及clock/life退役；最后3项验证服务器组合门旧windup允许、instant/interrupt拒绝。它们是源码演进中的独立阶段，不是最终源码一次706项全量回归。首次导航夹具失败记录保留，修正不涉及生产绕过；成功零伤害在该固定25伤害域不可达，未伪造成功Core零伤害试验。
- **未证明项：** 这是实际源码闭合集/组件集成，不是完整Host进程、TCP、Main/Godot输入或视觉同步。既有起手动画可能在服务端取消后继续；未新增网络取消cue。FG-STAGE-002的Injured=2、FG-AIHIT及86–90节原队列/状态证据仍不能推出本规则或免疫时长。原701、原Table5与旧被拒追击/回位不接通，原版受击映射未关闭。

本轮仅对固定提交做[静态来源/已发布guard记录及阶段核验](feature-gaps/new-windup-interrupt-scope-20261109/validation.json)，[校验脚本](feature-gaps/new-windup-interrupt-scope-20261109/verify.py)不执行构建或重跑历史测试。

上述提交发布了results摘要及guard JSON；原始.log留在运行工作区，未包含于该Git提交。本轮不将摘要中的原始日志哈希当作远端原始日志逐字复核。

**ff9后续验收：保护蓄力的显示与结算仍需同实例核对。** 同一ff9提交的 `NewConfiguredMapScopedFieldCombatSession.cs:179–184` 按TargetRevision变化清理起手cue；客户端 `New_ConfiguredWorldMain.FieldAiV4.cs:73–78` 将health revision送入 `ActorView.NewFieldAiV4.cs:36–39`，后者在revision变化时取消V4展示；该ActorView的`:25–32` 又让当前hurt/death收据或training播放优先，消费并丢弃冲突起手cue。相比之下，服务端 `NewMapScopedFieldAiController.WindupImpact.cs` 对ProtectedFromHit的intent保留后续到期结算。这些展示门并不区分“本次受击真正取消intent”与“受保护intent继续”，因此可能出现受保护蓄力仍结算但起手显示已停的脱节。这里仅是[固定版本静态调用链风险](feature-gaps/protected-windup-visual-boundary-20261109/validation.json)，不是在线复现或原版行为证明，也不声称必须采用某种新协议。

后续接入须让同一intent的服务端事实与客户端owner/life/cue生命周期对齐，不能用HP变化、缺少新cue或播放动画推断结算状态。待验收：保护蓄力挨打仍恰好结算且展示说明不误导；真正打断不再结算；Due同刻不追回；hurt/death优先后不重播旧cue；乱序/重复包、旧scope/generation/revision、换图/死亡/重生不能恢复退休展示或影响新intent。上述均为待验收项，本轮未运行。

**后续进展d943：同次受击文字回执，不是动画同步修复。** 已发布 [d943c4d212e232150720ee5fe2d7991fe6e2e98c](https://github.com/balbalbal-tech/xinWuLin/commit/d943c4d212e232150720ee5fe2d7991fe6e2e98c) 在显式V4新interrupt规则下新增可选 `-WindupFeedback`，经Join精确请求/echo双向协商才发送Interrupted/Protected扩展；Host唯一结果发送点对未协商连接清字段。默认省略字段保持旧形状，旧严格Disallow端不支持显式新能力，失败不自动降级，不能以可选字段宣称后向兼容。

反馈由同Core正伤害、同intent产生，不公开Due/原始时钟。客户端先核请求、scope、目标generation及玩家LifeSequence，再由完整HP证明同一存活目标生命正下降后单次显示“本次”结果；受保护不保证未来命中。死亡、复活、transfer、连接退休只撤销显示资格，保留必要权威HP对账；合法中间同revision快照不清未完成关联。原起手cue不重播，上述视觉/结算同步风险仍未关闭。

[该提交验收说明](https://github.com/balbalbal-tech/xinWuLin/blob/d943c4d212e232150720ee5fe2d7991fe6e2e98c/docs/field-windup-feedback-20261109/README.md)分域记录947客户端状态、4旧Shared真实解析、5启动参数解析、14真实Core/controller/health、41实际RunAsync TCP协商/拒绝回包、9真实HeaderStatusLabel尺寸测量、8静态接线契约；不是合计一次全量。TCP未覆盖正伤害反馈，旧DLL解析不是旧服务器进程，Label不是完整Main；完整Client、动画同步、PowerShell执行仍未验收。首次360宽截行及配置/编译失败保留为独立阶段，缩短文案后9测量通过，未放宽原2行限制。本轮[静态校验](feature-gaps/windup-feedback-receipt-scope-20261109/validation.json)只核固定已发布生产哈希、guard记录和分域摘要，不重跑测试或将未发布原始日志当远端证据。

**正反馈TCP缺口已在有限实测域关闭（c878427a）。** [c878427aec185fb908e21c7e3956e9b82b001cc9](https://github.com/balbalbal-tech/xinWuLin/commit/c878427aec185fb908e21c7e3956e9b82b001cc9) 不改生产代码，新增64项实际Loopback TCP验证，覆盖上条d943尚未执行的正伤害反馈链；因此“正反馈TCP未验”现在只描述d943当时的证据范围，不再代表本后续提交。认证token Join、真实逐页roster ACK后，夹具经原生寻路逐段确认，从map9入口发MoveRequest并等待实际State到达100020882附近；位置/时钟/冷却未伪改，攻击的generation/target/pose revision来自实际完整V4帧。

启用与未协商两侧各用独立fresh save及health策略，均经真实RunAsync→session→Core→wire→生产客户端状态和完整HP闭合，目标HP100→75→50→25。首个500ms蓄力只观察，待既有冷却允许的后续cue才攻击；启用侧第二/三击分别收到Interrupted Intent2、Protected Intent3，并在对应完整HP后消费一次，未协商侧同样三次正伤害但JSON无扩展、无提示。首次策略Bind_once失败及旧测试保存保留，未放松认证/位置/准入门。详见固定提交的[后续说明](https://github.com/balbalbal-tech/xinWuLin/blob/c878427aec185fb908e21c7e3956e9b82b001cc9/docs/field-windup-feedback-20261109/README.md)。

关闭范围仅是上述正反馈TCP与客户端状态闭合，不等于完整Client/Main、动画同步、TLS、旧服务器进程或PowerShell运行验收；前述保护蓄力的视觉风险仍保留。64项不是把此前各域计数相加的新全量结果。本轮仅做[已发布固定来源/guard/六条伤害结果静态核查](feature-gaps/windup-positive-tcp-scope-20261109/validation.json)，不加入或宣称发布rawlog、token、journal、DLL。


**后续显式NEW组合（95faaca3），不是原AI恢复。** [95faaca32cfc71dbc6ab4458315bcac1393d1797](https://github.com/balbalbal-tech/xinWuLin/commit/95faaca32cfc71dbc6ab4458315bcac1393d1797) 将既有map93/prototype2009主动感知与受击打断/下一蓄力保护组合为独立 `NEW-map93-owner-proactive-interrupt-fresh-v1`。新配置默认关闭，只接受interrupt health timing与独立fresh root；旧profile仍只接受旧windup，旧根不迁移。Parse/Canonical/Bind/marker/Preflight及启动器按profile精确隔离，不改变感知范围、追击回位、伤害或冷却算法，也不接701/原Table5。

[固定验收说明](https://github.com/balbalbal-tech/xinWuLin/blob/95faaca32cfc71dbc6ab4458315bcac1393d1797/docs/proactive-hit-interrupt-20261109/README.md)分列53项真实Loopback TCP、12项Bind/Preflight、8项身份/默认检查；先前28项与53项重叠，不合计为81项。实际认证/roster ACK及合法移动后，未首击即触发主动cue，真实两击得到Interrupted/Protected且完整HP闭合；保护攻击仍造成玩家伤害。后续实际死亡nonce复活Life1→2、guide转图93→9保持生命/HP，map9只观察三次无主动cue/移动。无旧反馈是生产客户端状态退休/重绑检查，不是迟到跨生命包注入。PowerShell仅静态，Main/Godot输入、动画同步、TLS仍未验；原版对应规则仍缺证据。本次文档只核已发布固定来源，不重跑测试。

**任务关闭入口归属修复（40284c7e）。** [40284c7ef40abac477f6079e608001d2096bb5d2](https://github.com/balbalbal-tech/xinWuLin/commit/40284c7ef40abac477f6079e608001d2096bb5d2) 复现旧对白A排队关闭误取消同quest新对白B，并在视图捕获display、session拿锁后核Owner+Conversation。每成功Begin新建身份，Waiting/翻页/Accept页保留，不能以页revision或quest替代；旧无expected API保持原语义。17项真实DialogueForm＋受控exchange检查覆盖旧新序列及空/旧/跨session拒绝，不是TLS、存档操作或正式Main入口集成；不把原控件复用当原版完整任务恢复。详见该提交的[验收范围](https://github.com/balbalbal-tech/xinWuLin/blob/40284c7ef40abac477f6079e608001d2096bb5d2/docs/qa/dialogue-dismiss-owner-native-20261109/README.md)。两项均仅分支发布，未据此宣称main集成。


**后续接入前置已验证，仍非完整入口/动画闭环。** [551cfcf54a88b536a2fa2f6a7b2dd35be9e2f1d6](https://github.com/balbalbal-tech/xinWuLin/commit/551cfcf54a88b536a2fa2f6a7b2dd35be9e2f1d6) 将真实TLS lobby的原Listing/row、Select私有凭据与部署identity接到唯一queued Godot协调根，Ready双回执后才开放只读Tasks；单一_Process Pump，退出统一退休展示/receiver，Changed或active异常也清理。6个真实TLS场景的73检查覆盖Ready前后实际离树、重挂不复活、重复选择/receiver拒绝及Inspect不改Join后Store。此为生产协调根第一切片，解除“已有queued组件还缺统一场景生命周期owner”的前置；固定character/map/epoch仍须认证scope的active及外部地图owner可靠退场。默认Host尚无对应selection/unified dispatch，后续需真实部署TLS、持久schema18 directory/factory与匹配identity；不能跨接MobileBootstrap协议或沿用测试凭证，正式Main/三任务selector尚未接。见[固定验收说明](https://github.com/balbalbal-tech/xinWuLin/blob/551cfcf54a88b536a2fa2f6a7b2dd35be9e2f1d6/docs/qa/queued-session-coordinator-20261109/README.md)。提交包含无凭据的构建/guard/PASS测试文本，不是认证报文记录；没有TLS私钥、save或DLL。

[93227dc698a219fe022f92ebae79b807e60afba5](https://github.com/balbalbal-tech/xinWuLin/commit/93227dc698a219fe022f92ebae79b807e60afba5) 则建立249份真实源码、含46个ActorView partial的独立Godot thin基线，无旧Client DLL或stub。真实SourceModelLoader挂载monster_10001，AnimationPlayer播放idle/run/attack/hurt/death（130/130/126/126/126轨）；PE/MVID/PDB和8供体哈希核验。仅解除真实Actor可编译/装载/播放的集成前置，无生产玩法变化，不验证V4准入、同intent保护蓄力动画、Main/TCP或渲染画面；前述视觉脱节风险保持开放。三次装载/身份probe失败保留，最终PASS独立确认，不以进程exit0替代探针成功。详见[基线范围](https://github.com/balbalbal-tech/xinWuLin/blob/93227dc698a219fe022f92ebae79b807e60afba5/tests/ActorViewThinBaseline/README.md)。两项均为分支成果，非main合并；本轮文档仅静态核固定来源。


**同intent展示的分域闭合（22cfdbe8）。** [22cfdbe84c4be2570eda8427f77fd3d0c9387437](https://github.com/balbalbal-tech/xinWuLin/commit/22cfdbe84c4be2570eda8427f77fd3d0c9387437) 新增默认关闭、独立Join精确协商的 `NEW-field-windup-presentation-v1`，不借历史受击反馈授权。真实TryBegin将intent引用绑定cue序号，成功完整分片发布同owner/life当前集合；失败/缺片不当取消，未协商省字段，完整空集合才表示无有效蓄力。客户端扣除整个poll RTT；Actor仅由实际接纳的起手和匹配事实建立lease，hurt优先，之后须新同intent事实才按已过相位恢复，不从HP推断或回执复播。旧连接不记录新增intent绑定。

[固定说明及分域证据](https://github.com/balbalbal-tech/xinWuLin/blob/22cfdbe84c4be2570eda8427f77fd3d0c9387437/tests/WindupPresentationIntegration/README.md)：15真实Core投影、最终22 codec/完整assembler、33真实Actor、1067正TCP检查及171 Join检查分别验证；后两者包含逐分片重复检查，不是独立场景数。实际authority转图/新owner空/旧owner失败与生命回调异常另验，不是新能力TCP转图；新Launch5/旧Shared严格Join4不等于PowerShell或旧server进程。Actor恢复刻意使用合法2000ms DTO，500ms另验到期，**不保证默认500ms蓄力能在hurt结束后恢复**。TCP和Actor未组成同进程可视端到端，Main/PS仍静态，完整Client、TLS、玩家键盘及原版时序未验；正TCP后新增拒绝/退休分支，未按最终指纹重跑正TCP。故前述视觉风险只在明确的分域契约与Actor范围内推进，不能标为完整Main动画同步已完成。失败日志/资源布局差异与历史基线范围保留，未发布资源/key/token/journal/DLL。

**任务真实opt-in监听入口（47b515f5）。** [47b515f50fc869b32b0ec0669bb0b3b376456571](https://github.com/balbalbal-tech/xinWuLin/commit/47b515f50fc869b32b0ec0669bb0b3b376456571) 接续1f3f588f生产dispatcher，以显式JSON重建真实factory/catalog/population/binding和部署identity，Open既有schema18目录、读取操作者现有证书/key，单会话IPv4 loopback TLS后进入原selection/unified单reader。navigationUse必须显式提供；不自动建账号/存档/证书，不跨接默认MobileBootstrap协议。43项实际RunAsync监听→TLS→Godot queued root→只读task1269及失败/取消清理验证通过，BusinessEntry一行分派仅静态，未重建/执行完整BusinessEntry二进制。Inspect只证明aggregate顶层JSON名称/hash不变，Open仍有lease/元数据活动。详见[固定入口验收](https://github.com/balbalbal-tech/xinWuLin/blob/47b515f50fc869b32b0ec0669bb0b3b376456571/docs/qa/rebind-unified-host-listener-20261109/README.md)。

该入口不是已部署真实服务或持续多会话listener；证书信任/真实凭据仍由操作者配置，Main/三任务selector尚未接线。queued source只有实际Inspect/Read，后续selector可抽窄只读presentation接口；不能伪造完整guide exchange来声称对白/接取/提交已接通。两项已独立核远端发布，但仍不是main集成；本轮文档只核固定来源。

### 已发布接入增量：同意图相位收紧与专用任务选择器

- 技能固定提交 `efa0cccad634397b213a565ccd3a94133a728cbc`（`tests/WindupPhaseCorrection/README.md`）：新完整同intent事实严格缩短deadline时，实际Actor可在同scope/generation、存活完整HP与当前动画归属成立后向前Seek；普通Tick/同deadline不Seek、不倒退、不延寿、不抢hurt。41条真实Actor检查为原33加8，不是TCP/Main组合验收。2000ms DTO验证恢复，500ms只验证到期，仍不保证默认短蓄力必然恢复；Main/TCP/PowerShell本批未重跑。这是NEW表现策略，不补写原版GS时序。
- 任务固定提交 `3ac034f4d248ee5833c0547f0658f62999000976`（`docs/qa/rebind-queued-task-selector-20261109/README.md`）：现有认证queued root通过默认false的显式showTaskSelector，在真实Ready后唯一挂载原三任务选择器。窄接口仅Tasks/ShowTasksAsync；旧lifetime转发原对白关闭方法，queued owner使用同一实际只读source串行Inspect，不伪造guide exchange或另建reader。真实CLI监听/TLS/Godot鼠标26检查与独立生命周期5/5/7检查分域；1280×720、aggregate顶层JSON哈希不变不等于全部目录无活动。Ready前退出、owner丢失和默认关闭均实测；完整对白回归未重跑。
- 以上解除的是同intent更早截止相位偏移和专用root到只读selector的具体缺口；普通Main登录/装备协议未接，完整guide写能力未接，独立显式客户端启动场景仍待实现。固定map/epoch外部owner仍须在身份/地图更换时退休root。测试失败/历史版本保留，不将分域计数累加为一次全量。

### 后续验收与阻碍：默认蓄力合法躲避、独立客户端场景

- 已发布 `5cc66a66ecd411fbef6e98c1f87b35c73e9ae663`，固定来源 `tests/WindupDodgeTcp/README.md`：无生产规则变更，真实loopback TCP/访问token/Join/rosterACK/合法Move及State后完整帧，验证默认500ms蓄力的一条map9躲避路线。281条含逐分片检查，不是281场景；到达407.9228ms小于保守剩余469ms，观察至788.6633ms同life保持HP100/revision1、完整集合退休intent1；合法返近观察同generation新intent2后HP90/revision2。伤害包没有intentId，归因仅基于有序时间线，不是显式intent-ID命中回执。首轮fixture提前poll触stale-scope失败保留，后两轮通过且未放松scope；非TLS/Main/Actor联合验收，不保证任意延迟或所有地图可躲避，也不证明原版AI规则。
- **独立任务客户端启动scene仍未完成且未发布。** 当前任务已发布边界仍是`3ac034f4d`专用root/selector。后续候选首轮编译通过，真实场景仅10项部分检查后，原768MiB进程guard因789168KiB峰值停止（group791092KiB，16.57s）；任务表单成功未确认，错hostname/系统不信任/错凭据三负例未执行。停止后的归属门、逐项资源清理及退场提示修正仅静态，未重验。不得以部分检查称登录到任务完整接通；未重跑、拆suite、换stage或调guard。
- 内存来源尚未实证归因。静态字体缓存按路径，同字节不同路径可能产生独立FontFile，是待核的真实资源复用问题而非已证明的峰值成因；不得通过移除实际UI依赖或替换假表单把失败目标改为更窄验收。完整默认Main、正式部署证书/信任、完整guide仍不由这轮关闭。

### queued对白传输第一切片：已发布但未自动接UI

固定提交 `3e1ce9292e5de767375fa6d1d7452e934b45aef5`，来源 `docs/qa/rebind-queued-guide-20261109/README.md`。原认证handoff在同一GameConnection/receive lease/Pump中增加显式Begin1267/1268/1269、ACK及Cancel；Pending精确标记动作，当前snapshot/owner与私有复制页限制ACK，Inspect/Movement.Read/Cancel使旧页失效。页text SHA只证明服务端返回字节一致，不是额外原版内容溯源；Cancel拒绝和OutcomeUnknown退休连接、不自动重试。

独立console夹具60检查/7真实TLS会话：真实任务1207前置、升3及合法移动后，1267 Begin持久化Genesis，四页ACK、Cancel、再Begin及读操作失效实际通过。**Begin不是只读**，Genesis也不是接取或奖励；1268/1269本轮只验证实际前置拒绝。另六会话为认证选角后的受控回包篡改或owner失效负例，不冒充六个成功任务流程。37.12s，group769620/process587288KiB，原guard无失败；66直接Compile输入不代表全部传递依赖身份，Dispose抛异常分支仅静态保证。原编译失败、r2异常分类失败及r3历史成功均保留。

本次只关闭queued传输缺少Begin/ACK/Cancel的有限缺口，未新增Accept/Visit/Submit/Restore接入，未让scene或默认Main自动调用。此前独立启动scene的进程内存guard阻碍仍未关闭；本次是不同的既有console协议目标，不是场景重试、降格替代或原生UI成功。scene/config/tscn及其root accessor候选未混入此提交。

### 后续实际能力：NEW低血狂暴与queued单次接取

- 技能固定提交 `1aef0c94d5a739922d645e5007dd5d75cd51263b`，来源 `tests/EnrageWindup/README.md`：默认关闭、独立fresh-root profile `NEW-map93-owner-proactive-interrupt-enrage25-fresh-v1`，仅map93/prototype2009/model4343。实际攻击permit消费时，权威HP≤25将后续周期锁为1000ms，否则1500ms；降血不提前缩短已欠的旧周期，打断不退冷却。500ms蓄力、伤害/范围/导航/保护不变，内部context/cue同锁值，wire没有新增冷却字段。旧profile/canonical不变，跨root拒绝，无旧存档迁移。此为NEW临时玩法，**不是原版GS狂暴恢复**。
- 狂暴验证分域：43条真实Core/authority/controller受控时钟边界；67条真实loopback TCP，合法移动/三击后观测周期约1513/1528/1527→1009ms（非精确服务器时钟），死亡nonce复活Life2、guide93→9；配置21+10检查。monster死亡/换代清锁实测，Host复活/transfer创建新controller及旧对象释放由实际调用链和生命周期结果共同限定；未注入晚包，也未验证新life重新感知。Main/完整Client/PS执行/TLS/Actor动画未验，不把分域数累加为一次全量。
- 任务固定提交 `6d74fb701dcf4fd8f0ca6790cdd1692b3c694d49`，来源 `docs/qa/rebind-queued-accept-20261109/README.md`：显式Accept只允许当前owner/当前snapshot/同quest最近Begin全部顺序ACK后发送，发送前消费能力。Applied必须对应实际root+1与新hash；未知或坏回执退休、不自动重试。这是防重复提交能力，不是通用事务幂等恢复。
- 接取验证三个独立真实TLS事务案例52/50/50检查，含重复前置检查，不是152独立行为。实际1267 Active一次持久提交且不发奖励；另外两例均在真实commit后篡改成OutcomeUnknown或坏Applied，客户端退休而服务端事务仍在。1268/1269成功接取、UI/默认Main、Submit/Visit/Restore及未知结果自动对账未接。既有scene进程guard阻碍未关闭，失败候选未混入这两项发布。

### 后续有限闭合：显式OwnerBinding Restore与同intent剩余条

- 任务固定提交 `d0614abf6e0c14f928bcb4923ffdd65e38098ebc`，来源 `docs/qa/rebind-queued-restore-20261109/README.md`：同一queued接收者增加显式RestoreBoundAsync，当前snapshot/root、既有Genesis、真实map owner和服务未attached仍由服务端检查；Restored必须root+1且hash变化，发送前清页，未知结果退休不重试。追加的是持久OwnerBinding，保留任务业务/奖励，**不是只读或未知Accept自动恢复**。
- Restore最终39/37检查分别为生产Directory关闭并Open同持久根后真实TLS重选、正常一次恢复和实际commit后篡改Unknown；核业务/位置/life不变、旧owner退休及已attached拒绝。旧同Directory实例35/38仅为重选结果；首次真冷开39检查后fixture重复Dispose退出134，不算成功，后续修正夹具后退出0。66直接编译源身份不等于所有依赖全量证明；未验64绑定耗尽、自动恢复、exchange适配器或UI/Main。此前“Restore未接”为历史提交边界，此次仅关闭显式传输与真实冷开缺口。
- 技能固定提交 `f10627e1541555d95cacb5d5ad5ec6de0f1cfbf7`，来源 `tests/WindupRemainingBar/README.md`：NEW蓝色头顶剩余条仅依既有已协商、成功起手的同intent lease出现，复用真实HP Control的相机投影/位置/缩放。默认未协商不创建条；hurt/缺新事实/完整空集/到期/生命或归属失效隐藏，Control另核同帧HP revision/generation/pose。隐藏不证明服务器已取消，条不表示保护、攻击范围或必中，不改协议/伤害/动画时序。
- 剩余条最终60条实际Actor对象/Camera3D投影/Control几何检查（既有41加19）；旧50为历史同生产源码初验。headless中手动推进回调，非像素或_Draw渲染验收，非完整Main/TCP联测；2000ms DTO恢复与500ms仅到期边界保留。两项均不解决独立启动scene原进程guard失败，未重试或混入该候选。

### queued唯一展示归属：显式guide组合而非原生入口完成

固定提交 `b8207ce622b0bea52b917bf1abd450831668a902`，来源 `docs/qa/rebind-queued-exchange-20261109/README.md`。readonly source与guide exchange改为共享handoff内永久单向claim，失败构造不关闭合法owner，不释放重领，不另建reader。coordinator新增默认false的enableGuide：旧路径仍唯一readonly Tasks；显式guide路径创建一个真实NewRebindTaskSessionLifetime并复用其Tasks，切面板仍走原取消对白/串行流程。exchange转发已发布Begin/ACK/Accept/Cancel/Restore，不伪造完整guide或自动动作；该能力可写Genesis/接取/绑定，不能统称只读。

四个独立console真实TLS模式为direct exchange46、guide coordinator41（最终r2实查Pump后退休）、readonly22、readonly coordinator22，含重复前置，不相加作独立功能数。双向claim拒绝后合法owner继续工作，Tasks引用同一对象，退休不可重领；默认模式夹具显式传false，默认值由源码声明核对。68直接Compile源前后一致；初始coordinator退休弱断言及补验均保留。Restore本轮未重测，仍引用d0614abf真实冷开证据。

本次关闭独占exchange/lifetime组合缺口，未给Godot root接原生guide、未接默认Main或受限登录scene；纯业务/展示数据契约测试不是渲染UI验收。原scene资源guard失败仍在，不因console组合通过而解除。

### 专用queued root的原生接取对白：已验证的入口范围

固定提交 `6e286c6dbe626c1fe0b02987183fd4c6de48c4e2`，来源 `docs/qa/rebind-queued-root-guide-20261109/README.md`。默认false的显式guide root从已认证lobby开始，调用者提供所选quest/NPC entity，真实服务端继续校验来源/接触/等级/任务。唯一root/coordinator/lifetime挂载原DialogueForm，异步开始前后校验root generation/在树/未退休；退场关闭自己拥有的展示和连接。未新增普通Main或Actor NPC鼠标选择入口。

本轮揭示并修正真实兼容缺陷：ACK等待时DialogueController读取exchange.Current，原queued getter拒pending导致错误退休。新增只供展示的ConfirmedObservation允许读取最后已确认事实，仍校owner/active/连接代次；发送仍走原CurrentObservation和精确snapshot/pending门，不授予并发操作权限。原生首轮27检查后失败保留，不算成功。

最终原生42检查通过真实TLS/源NPC接触、Close后重开、四次原对白鼠标ACK和单独Accept、持久Active无奖励及RemoveChild退休，1280×720。独立console30检查覆盖pending可读但Begin/Accept/Inspect不能发送、完成后旧snapshot失效及owner失效；不是42+30独立行为全量。88/68实际编译源前后hash一致，console初始unused helper编译失败亦保留。原guard未改。

此项只关闭专用root原生接取对白组合缺口；未验同时任务selector面板、窄屏、完整1268/1269进程、默认Main或登录scene。受限登录scene/config/tscn及其遗留IsRetired属性未编入或发布，原内存阻碍没有解除。另NEW同类援助仍只读评估，尚无通过现有路线保护且运行位置可区分的实证场景，生产未改，不列为已实现AI能力。

### NPC实体来源前置：协商的三publisher，不是Actor点击

固定提交 `40b7bdf368e079448c64441edf62501561e7bbeb`，来源 `docs/qa/rebind-queued-npc-candidates-20261109/README.md`。真实Host部署显式NpcIdentity、Join精确请求后增加第三Ready；默认null省略保持旧四字段canonical及TaskReady/MovementReady两帧。服务端在当前map owner gate内，将真实population与1267–1269 publisher的实体/source/prototype/hash/name/XYZ交叉核对，返回至多3条、60KiB以内的完整来源元数据与character/connection/map/epoch/root/selection身份。客户端等待精确第三Ready才发布私有owner/ref只读快照；不是完整roster、运行generation或事务授权。

8个独立console模式：enabled17、legacy-shape4、disabled/wrong identity/bad epoch/missing/duplicate/unsolicited各1，72实际编译源前后hash一致，原guard均过。旧兼容仅当前client发送历史字节形状，不是旧DLL互操作；负例使用真实TLS后受控帧变化。重复帧若在有效Ready完成之后到达，不能回滚已完成Task，但退休后候选访问被封锁。旧会话无候选、pending暂时不可选择、同owner已确认读后静态来源仍有效。首次重复using编译失败保留。

此项仅解除handoff来源供给前置，coordinator/root/Actor消费与真实NPC点击尚未接，不接受任意客户端manifest，不跨普通Main协议或借旧地图owner。来源候选存在也不表示NPC接触、任务等级或接取权限已获准。受限登录scene未编译或重跑，既有阻碍保持。

### 同owner NPC候选消费：coordinator闭合、root仅静态

固定提交 `28db3581af31793a21b1b4999eb3360918359413`，来源 `docs/qa/rebind-npc-candidate-selection-20261109/README.md`。显式NpcIdentity透传，默认null不变；coordinator只接受原handoff快照及其中原row引用，并核当前character/connection/map/epoch与pending门。候选Begin复用唯一guide lifetime，在原transition锁内及等待后再核展示有效性；复制值、排队失效或外部owner退休不得发送新Begin或关闭无关对白。null快照/row直接false，不退休合法readonly owner。Begin仍可能持久化Genesis，非只读或自动动作。

真实Host.Open/Serve/TLS的enabled29、queued-invalid29、legacy23对应补null门之前的源码；最终仅null防御变化后legacy-r2实际24检查通过，核null拒绝后合法owner仍可只读请求。旧源/结果保留，最终72直接编译源前后hash一致，原guard均过；不把各阶段合计作一次全量或最终全套重跑。

Root两个文件本批仅静态薄转发，未编译或执行原生目标；既有原生root验收不自动覆盖新候选入口。尚无真实NPC Actor/model/camera点击、默认Main或登录scene接通；3个NPC模型资源目前仅只读核查，未运行加载/拾取，不能借monster Actor基线外推。旧“coordinator/root未消费”为前一提交边界，此次只关闭coordinator真实消费及有限root源码接线；受限scene及遗留IsRetired属性未发布、未重跑，资源阻碍保持。

### 实际NPC模型与拾取闭合：独立原生域，非TLS整链

固定提交 `6bd4ee5272d86e8678cbca52c8ac1b119889c00c`，来源 `docs/qa/rebind-npc-actor-selection-20261109/README.md`、`tests/RebindNpcActorSelection/README.md`。唯一生产适配器实际加载三publisher模型4024/4066/4067，用Camera3D射线与当前CPU蒙皮mesh AABB选最近原row引用；真实SubViewport.PushInput分派左键，非只调用模拟选择函数。原生最终68检查涵盖三模型两idle相位、同ray两真实命中最近选择、pose/heading、失效/隐藏/死亡/屏外/背后、pending重复和退休拒绝。48/64/66为重叠历史阶段，不累加。8.55s、group653948/process494668KiB，原guard通过。

该域从固定技能供体f10627e的251真实源/47 Actor partial闭包source-link任务唯一adapter，实际PDB核身份，无旧Client DLL或stub；供体资源未改、未发布资源。fixture原row/current/select为受控输入，不是认证TLS快照。退休后pending完成仅释放清理，未单独断言continuation返回。小夹具归档须在原供体位置重放，不是任务树新目录可独立构建项目。

Root显式Mount及同snapshot→OpenNpcGuideAsync的guide接线本批只静态核查，默认不自动挂载；没有TLS→root→Actor→对白联合执行。显示使用来源XYZ翻Z与heading，未用sourceGround，场景负责visual transform，非正式地图地面对齐。AABB不是三角形/碰撞器等价或像素验收；未验普通Main、登录scene或完整Client。此项解除真实三NPC模型/相机拾取前置，既有scene资源阻碍及整链接入缺口仍在。

### 联合接入前置修复：保留四参Split二进制契约

固定提交 `98cbf1f160312572bf860141424e4ed1436c3fa4`，来源 `tests/FieldPresentationAbi/README.md`。只读联合闭包核查发现真实ABI缺陷：新增optional第五参数只兼容重新编译的源码，旧Host PE调用的四参CLR方法已不存在；旧Shared又缺新Actor所需windup类型，不能靠回退替代。现恢复精确public static四参Split，转调五参null；五参改为显式参数，未改编码、校验或玩法。

最终固定caller仅针对旧Shared编译一次，三个独立进程分别验证旧依赖成功、未修新版MissingMethodException、修后新版成功；执行前复核同一caller DLL hash并输出实际依赖Location/MVID/SHA。旧/修后四参wire摘要相同且无windups。SDK ApiCompat旧→修后通过，独立新caller四项检查覆盖四参/显式null等字节、非空五参保留、编解码及非法remaining拒绝。前两夹具装载/引用解析失败完整保留，最终abi-03退出0；非把历史失败计作成功。

该修复关闭实测二进制方法缺失，不是实际旧Host业务会话、联合TLS→root→NPC点击、登录scene或完整Client验收。新Shared输出独立，未覆盖既有Actor供体。联合目标的源闭包和进程内存余量仍未通过，原guard/scene阻碍不因ApiCompat或小caller通过而解除。

### NEW定向蓄力候选：缺的是权威方向事实，不是再调数值

固定已发布源码98cbf1f的 `shared/New_FieldWindupPresentation.cs` 只有同intent/cue、life/revision及elapsed/remaining，无起手origin或瞄准向量；`client/World/ActorView.NewFieldAiV4.cs` 的起手仍 `FacePoint(target)`。因此现协议不能证明客户端收到的朝向就是服务器起手锁定方向。普通当前位置/当前pose也不能倒推出历史瞄准事实。

拟实施的是默认隔离的NEW定向攻击，不称原版锥形技能恢复。必须先证明：成功起手同intent冻结权威origin/方向，Actor起手及hurt后恢复与命中使用同一事实；零向量语义、半角边界与原距离/导航/life门一致；新profile精确协商新模式并要求方向，旧profile/旧wire不受扩字段影响；同intent方向不可漂移、过期/换life不能复活或延寿。现有四参ABI修复须保持。上述为候选验收清单，尚无新规则实现/运行结果；不可先把ContactEligible加角度门而让展示继续朝当前玩家。

NPC在线组合当前证据断点与唯一Shared要求见已发布分支索引的“当前联合验收断点”；历史段落的未接/已验范围按各自固定提交读取，不将前置成果相加为联合成功。

### main增量核对：对白展示失效与1267到访、交付（2026-11-09）

以下更新当前集成状态；前文各固定提交的“尚未接入”保留为历史验收边界，不代表这些能力在当前main仍全部缺失。

- **对白展示与动作失效保护已入main。** `cfb1b5ea81f9e5806445785d2bae72bec9ad0391` 保留已确认事实，但让失效展示永久解绑，防止晚到Pages重新打开旧面板；`14b7dcb3cb0ca857a4e9ef53684185fb37567ea6` 在按钮发送前和串行锁后复核展示代际，并隔离旧await异常对新Bind的影响。依据 [LatePages](../tests/MainLatePagesDisplay/README.md) 的30项与 [ActionGuard](../tests/MainDialogueActionGuard/README.md) 的31项真实View/controller组件证据及各自main输入等价核验；不是本次main重新运行。Root传入展示guard仍属静态接线，不把两组件结果相加为TLS或完整客户端验收。
- **显式到访协议已入main。** `6155a50bad659f207d93d88c0f51ed00cb321b57` 增加queued Visit1267；服务器核当前owner、已接取Active0和真实目标接触，单次提交GuideVisit使任务Ready1，零奖励。[新main复验](../tests/MainQueuedVisitIntegration/README.md) 使用包含ActionGuard Lifetime的完整78源、新构建Store/Core，normal36与提交后Unknown32分别通过。Unknown退休且不自动重试；冷核是Store关闭重开，不是Directory或进程重启。
- **显式交付协议已入main。** `98f184f5abf544c91b1e08961ba7cba8f5596f61` 在Visit基础上加入BeginSubmit1267与单次Submit。必须由真实Verifier准备，并持有原snapshot引用的一次性能力；复制、Inspect后旧能力及重复提交被拒。[新main复验](../tests/MainQueuedSubmitIntegration/README.md) 的78源normal46/Unknown45证明Completed、单次原奖励650及持久receipt；Unknown测试只篡改真实提交后的回包，不能扩为所有断网恢复或通用幂等恢复。该批不是UI或Host.Open部署验收。

**角色协议、动作选择与Completion已入main；后续UI增量见下节。** `e101a93e3f2e16d79aadb0226d4c004607fa481a` 的 [roles新main复验](../tests/MainNpcRolesIntegration/README.md) 使用真实Shared角色类型、80编译输入和七模式68项，证明六角色/四实体来源及协商、原引用与owner边界；不是四模型或UI验收。`6d3fc75ac851b9898cde4f2d4235063056c88e64` 的 [动作选择复验](../tests/MainNpcActionsIntegration/README.md) 以81输入通过43项，保留原group/row引用，选择本身不发送Begin或Submit。`6a9688ab5806b82cd1f58d5e22f6d69ddf9efe0a` 的 [Completion复验](../tests/MainQueuedCompletionIntegration/README.md) 以82输入通过57/57/56项，真实编译保留ActionGuard的合成Lifetime；Verifier准备与确认提交分离，取消展示不撤销已提交奖励，未知回包退休不重试。三批均为组件/真实TLS范围，不是界面入口完成。

本段记录至 `670ac58d1` 时，Coordinator、Root角色接线、菜单、角色Actor、Publisher对白与NEW手动到访按钮仍为独立本地候选；Coordinator、Root和菜单后续已合入，见下节，不再笼统列为当前未合入。本地Publisher目标81项包含真实原对白四次ACK及明确Accept；手动到访UI目标74项的Accept由实际API预置，移动为协议夹具，不能拼成一次“接取→移动→到访→领奖”的完整UI验收。普通Main登录入口、受限独立登录scene及原版自动到访触发均未由这些结果补齐。

**来源工具缺失输入已恢复，不等于运行地图验收。** `386000dad5e5a8747025ba9e5dc68896dc0c6bbe` 恢复固定公开输入，原默认compiler可再生成43个与当前canonical逐字一致的文件，沿用 [恢复验证证据](../tests/MainCatalogDefaultRecovery/publication-scope.json)，不是本次文档更新重新运行。`4a8e89597db1f303b9be3ac9a211500f305524cf` 恢复三个原始地图定义见证文件；[当前契约说明](../tools/gs-map-source-catalog/DEFINITION-WITNESSES-RECOVERY.md) 的22检查含9结构拒绝，旧拒绝所有字节变化的断言失败仍保留，不声称旧5231/46套件或Host启动、地图激活通过。

**NEW定向蓄力仍未通过当前main整合验收。** 前述设计清单之后已有本地实现与分域证据，但不得标为当前main完成。最近一次独立48MiB批准尝试因Godot无法加载场景引用的 `res://Probe.cs`，实际Actor Probe未执行且无PASS标记；守卫进程exit0不等于通过，后续TCP未运行。该目标保持停止，不借历史Actor/TCP结果替代，也未改变原版规则恢复结论。

### main增量核对：唯一角色Root与显式Verifier菜单（2026-11-09）

本节静态核对固定main `4a1f63de1bbb595b00e15c6e988c172aaf42cfbd` 的已提交源码、提交祖先与以下证据说明；没有重新运行测试，也不纳入同工作树中未提交的RoleActors/SourceAlive候选。文首b40e2c8以及各早期段落仍是各自历史基线，不是本节当前集成状态。

- **唯一Coordinator已合入。** `abed9b3234bc509849d38949c79dfac446323abd` 接入显式roles，RoleActions、Guide、Tasks属于同一会话。依据 [Coordinator当前源复验](../tests/MainRolesCoordinatorIntegration/README.md)，83实际编译输入的lifecycle12、early7、legacy10、normal63均通过；92包含重复前置/身份断言，不是92个独立场景。正常路径使用真实selection+route及持久650奖励，短路径使用Host包装；不外推生产listener、PKI或普通Main。legacy为默认null，不是publisher-v1显式协商重测。
- **显式Root生命周期已合入。** `fa22bba332f87079801ed615b8ccc10fa809585b` 的 [Root当前源复验](../tests/MainRolesRootIntegration/README.md) 使用350实际编译输入，normal29/early24。真实Godot树只由Root._Process泵会话，核Ready前/后移除、退休和不可复活；未创建Actor、菜单、selector或字体实例。47 Actor partial被编译不等于47种Actor行为验收。历史PDB辅助脚本路径错误及修正记录保留，不计作额外运行。
- **角色菜单组件已合入。** `c81699e26214208941256764cada1cb436f294e0` 的 [菜单当前源复验](../tests/MainNpcRoleMenuIntegration/README.md) 使用86实际编译输入、真实Control/Button/Label、SimHei字体和1280×720 PushInput，normal/cancelled/unknown各70检查。独立Verifier确认后才提交；取消晚到显示不撤销实际receipt，Unknown是实际提交后受控修改回包，不是所有断网情况。组件Publisher点击传递原row但被服务器因1267尚Ready而拒绝，不是成功接取1268。该域未实例化Root或Actor。
- **Root菜单接线已合入，但复用的是原实测证据。** `4a1f63de1` 的 [Root菜单说明](../tests/MainRootVerifierMenu/README.md) 与 [当前源等价映射](../tests/MainRootVerifierMenu/current-main-equivalence/README.md) 区分原352输入normal95/cancelled94与本次静态合入：351生产编译源、659原manifest路径及既有输出均映射吻合；原Store77bf/Corefa41没有换成后续cf47/Core1448供体，也没有新跑main。Root只接受自身原EntityGroup引用、共享唯一GuideSession/Tasks，拒绝外来或复制group；菜单替换/关闭/Root退出分别受代际和拥有者约束。

**剩余缺口。** 已提交Root.RoleMenu显式传入 `openPublisher:null`，Publisher以及Verifier1268/1269仍禁用；Verifier1267才可分步准备和确认交付。Root菜单实测通过直接调用OpenRoleMenu，不是Actor射线点击，也没有证明自动接近、原版自动到访或普通Main登录入口。独立组件的Publisher分支不能替Root补上未提供的回调。角色Actor、Publisher对白与手动到访的其他历史/本地结果须分别合入和证明来源，不拼成一次完整UI流程；NEW协议/显式确认安全规则仍不等于原版GS任务全链恢复。

### FG-GUIDE-001：1267–1269是PlayExplorer条件，不能把Guide泛称自动完成

固定原客户端仍为 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。[QuestConditionType](../tools/WorldQuestExecutionSource/source-chain-review/sources/QuestConditionType.cs) 的数值8为PlayExplorer，[QuestObjType](../tools/WorldQuestExecutionSource/source-chain-review/sources/QuestObjType.cs) 的数值1为Guide。[当前保留原行](../config/reviewed-task-candidates/guide1267-1269-admission.v1.json) 的三个任务均为conditionType8、conditionArgs[1]，conditionIds分别为8/7/6；isAutoAccept与isAutoSubmit均false。这些字段描述条件、接取与交付，不证明进度事件是自动或手动，也不证明GS运行该条件。

原 [QuestLog.RunExecuteQuest](../tools/WorldQuestExecutionSource/source-chain-review/sources/QuestLog.cs) 在PlayExplorer+Guide分支调用SendPlayExplorer(ObjGUID_NULL)；CanShowTooltipButton4Condition先用Hero.GetInGuideArea(conditionIds)决定该条件按钮可用。[GameSession](../tools/WorldQuestExecutionSource/source-chain-review/sources/GameSession.cs) 的SendPlayExplorer发送363并只写targetGuid；另SendEnterQuestGuide发送122并写objGuid和questTypeID。**363、122与NEW Visit1267不是同一请求**，不能仅凭Guide名称、位置接近或到访按钮就互换，仅此局部方法不能证明触发方式；后续已补到客户端自动轮询调用边，见FG-GUIDE-004。它仍未证明服务端363处理、广播或进度落盘。

此前本页“原版自动到访触发未恢复”应读为未恢复原触发链，而不是断言原版必定自动完成；本次发现的确切依据是上述原客户端按钮资格和363发送路径。调用RunExecuteQuest的上游已由FG-GUIDE-004补证；后续移植仍需追363服务端解码/当前角色与区域校验及任务条件进度生产者，再决定如何恢复交互。不要把发送122或任何客户端完成布尔当成权威凭据。

### FG-GUIDE-002：原客户端3D范围是有据的，NEW权威事务仍需单列

[原Hero.GetInGuideArea/IsInGuideArea](mobile-world-protocol-20261014/source-contract/source/Hero.cs) 遍历landmark，核MAPID与TID，对Controller.PositionReal与原XYZ作三维距离平方比较；range未指定时为1.5，距离恰好等于阈值可通过。这补足客户端区域资格的直接来源，但不证明原GS使用同一阈值或相同回执机制，不能改述为无来源的数值，也不能外推原服务端实现已经恢复。

当前 [GuideRootProof](../server-business/GenericQuestCore/core/GuideRootProof.cs) 明确标NEW：读取真实Store当前owner/root/pose，校Active实例、任务与目标source、直接前根和生命，3D平方距离不超过2.25，产生同owner/原引用/单次且10000ms到期的能力；消费前后重读并在提交前复核到期。[GuideVisitEngine](../server-business/GenericQuestCore/core/GuideVisitEngine.cs) 只将Active0改为Ready1并写GuideVisit回执，不发XP。[Visit1267服务](../server-business/Online/ReviewedGuide1267/NewRebindGuideContactService.cs) 在当前map gate下接显式请求并准备/确认事务。三维1.5来自原客户端资格，但把它放进这套NEW权威Store能力与事务链是重建决定，不是原363处理器移植；后续显式Submit的650须与Visit零奖励分开验收。

**本批静态身份核验。** 三条sourceJson的SHA256逐条匹配保留sourceSha256。QuestLog、GameSession、QuestConditionType、QuestDef、QuestObjType按既有[source-pins](../tools/WorldQuestExecutionSource/source-chain-review/source-pins.json)验证：前四个当前checkout为LF，首次原字节直比未匹配，随后仅在内存重建原CRLF，五文件长度/SHA256/Git blob均匹配；未改来源文件，也不声称checkout字节原样匹配。Hero原文件SHA256与[来源索引](mobile-world-protocol-20261014/source-contract/source-index.json)及manifest一致。以上仅重新检查本地保留证据，未重新抓远端、运行原客户端/GS、构建或执行main测试；原奖励概率、取消费用与全任务解释器等仍未由此恢复。

### FG-GUIDE-003：取消对白不是放弃任务，650原数值不是已恢复概率公式

仍对照固定原客户端28a9d045与保留1267–1269三条sourceJson。[GameSession.SendCancelQuest](../tools/WorldQuestExecutionSource/source-chain-review/sources/GameSession.cs) 发送125、写objGuid及questId，再走RPC；[QuestPrototype](../tools/WorldQuestExecutionSource/source-chain-review/sources/QuestPrototype.cs) 读取questCancelCostID/questCancelCost，三条原行分别为0/10且isCantCancel=false。这里只能确认客户端发送接口和字段，不能据此把10解释为已证实的扣费、货币单位或ID0禁用语义，也未证明原取消回包或持久状态变化。

当前 [NewRebindGuideContactService.Cancel](../server-business/Online/ReviewedGuide1267/NewRebindGuideContactService.cs) 在map gate校当前请求后只调用world.Cancel；[NewCombinedRebindContactWorld.Cancel](../server-business/Online/ReviewedGuide1267/NewCombinedRebindContactWorld.cs) 清除contactRoot/contact/task/page/deadline，不提交任务删除或费用事务。NEW Cancel关闭的是当前接触/对白能力，不等于恢复原125放弃任务；UI Close、取消确认和Root退休也不能当作任务放弃或奖励撤销。后续要恢复放弃，应先找原服务端125的资格、任务状态与费用处理，再单列授权/持久化接口，不能悄悄改用现有Cancel扣费。

原 [ChequeType](../tools/WorldQuestExecutionSource/source-chain-review/sources/ChequeType.cs) 的1是Exp；三条原行reward均为type1/value650/isExtra=false/chance0。[QuestChequeReward](../tools/WorldQuestExecutionSource/source-chain-review/sources/QuestChequeReward.cs) 只是读写float chance，不给出概率判定。[当前Deployment](../server-business/GenericQuestCore/core/Deployment.cs) 拒绝非单项、非Exp、非正值、chance非0或isExtra；[QuestEngine.Confirm](../server-business/GenericQuestCore/core/QuestEngine.cs) 对Ready且无旧receipt的任务确定性加入q.Experience奖励并置Completed。因此“650原奖励”只指来源数值，不能解释为恢复原随机/默认概率含义、奖励倍率或经济全链。现有单次receipt及同root提交是NEW权威规则；原chance0不应擅改成0%或100%的通用解释。

本批只读核查新增ChequeType、QuestChequeReward、QuestPrototype三份来源，当前LF在内存还原CRLF后SHA256/Git blob均匹配既有source-pins；三条任务源SHA核验沿用上一小项。未改运行规则、取消任务、扣费或运行原GS/客户端。

### 五路增量验收范围：角色Actor、技能时窗、地图提示与装备门控

以下记录各已合入提交自己的证据，不拼成一次最新main全量实测，也不覆盖后续未提交候选。

- `8c40ba3ceb5c29e4ea386ced359a67ef816d020b` 的 [角色Actor恢复审计](qa/role-actor-source-recovery-20261109/README.md)：三个生产文件与原候选逐字一致，352生产输入与历史353输入构建/单Actor场景映射吻合；历史单模型111项包含真实Camera/PushInput到Root菜单再单独Verifier1267确认。六模式103项console仅81/82生产源匹配，Lifetime不同，不能称当前main六模式通过。另未完新目标throw-01只有编译日志、无运行终态，原因未知且未重试，不充当成功。角色点击桥现在已合入，但只有原支持模型/显式挂载范围，没有自动接近、Publisher回调、第四模型或普通Main登录。
- `3539d7cec44b349db0f0ebbd6c7d1303da9ae34b` 的 [蓄力命中窗口](combat-review/field-windup-impact-window.md)：既有NEW Due至Due+250ms（含端点）窗口抽成单一叶函数，保持早轮询留intent、到期尝试单次消费及接触门。68项为实际叶函数执行与静态两处controller接线核查；不是新跑Host/controller生命周期、TCP或Godot，也不是原GS帧调度恢复，不能解除定向蓄力/独立scene冻结边界。
- `9ca750e40` 的 [首段入口距离提示](map-route-distance-label-20261109/README.md)：实际完整WorldMapCatalog的纯控制台34项，验证当前地图至首段入口的坐标直线约数、非有限/溢出与数值格式。不是导航路径长度、米制证明、跨图总长或到达/传送权限；没有启动Godot、Host或网络，旧悬停消费接线不变不等于本轮像素验收。
- `f7bb4d7e1` 的 [装备快照门控](../tests/CombatTestItemGate/README.md)：客户端拒绝装备位非genre0或非单件数量的整个快照，不修补快照、不增加服务器权限。更正源catalog固定SHA后的纯门控317项由36基线/121来源/160形状断言构成；第一次运行过36后旧SHA失败保留，新断言未执行。复用Shared DLL且两个相关协议源与当前一致，但未重建Shared；不是Host/传输/存档/Godot/UI或原GS执行。此项与既有Host不允许药品穿戴、穿戴数量1的约束对齐，不表示原背包全语义恢复。

### FG-GUIDE-004：已找到自动轮询发送边，不等于服务端自动完成

同一原客户端28a9d045的 [HeroController.Start](mobile-world-protocol-20261014/source-contract/source/HeroController.cs) 第69行启动QuestStorage.CheckQuestTooltipButton协程；[QuestStorage](mobile-world-protocol-20261014/source-contract/source/QuestStorage.cs) 第606–624行每次WaitForSeconds(1f)后，在AutoQuest.Instance.IsAuto()为false时遍历任务，对QuestTooltipButton==-1且CanShowTooltipButton通过者直接调用RunExecuteQuest。结合001/002中PlayExplorer+Guide及Hero区域资格，可确认**原客户端存在不要求用户再点一次按钮的区域轮询→363发送源码路径**。方法名带TooltipButton不能据此解释成只有鼠标点击才触发。

QuestLog构造将QuestTooltipButton置-1，CanShowTooltipButton拒绝已完成任务；所读PlayExplorer分支发送后没有单独设置一次性已发送标志。因此不能把该原路径当作NEW单次能力、确认交付或自动重试授权，也不从静态循环推定真实服务器收包频率。WaitForSeconds是Unity调度，AutoQuest自动状态明确跳过这条协程分支，不证明其他自动寻路路径行为。

本项补齐001的上游调用缺口，不改当前NEW显式Visit交互，不宣称原363权威校验、进度更新/持久化或现场运行成功。两份原文件直接字节SHA256及Git blob均与既有[source-index](mobile-world-protocol-20261014/source-contract/source-index.json)匹配，未转换或改写文件；仅静态审计。下一真正缺口在363的服务端条件生产者，而非再把客户端区域函数当完成凭据。

**服务端继续取证的版本约束。** 同源 [NetPacket.WritePacketHeader](mobile-world-protocol-20261014/source-contract/source/NetPacket.cs) 写ushort长度+ushort opcode，363是该移动客户端协议号；本轮直接字节SHA/blob核对通过。仓库 [GS有限应用帧适配器](../server/GS/Network/Recovered_ApplicationFrameValidator.cs) 则取packet[0]的byte opcode且限定0x20–0x73，明确不是Unity/Godot协议或TCP分帧。不能把363截为byte、减偏移或选近似名称塞进这张GS目录。要继续关闭差距，需要同版本363处理器，或具独立来源依据的明确映射；当前未找到此证据，不从GS目录没有PlayExplorer符号推断所有原服务端都不存在该功能。

### 2026-11-10发布边界补记：远端main与本地候选分开

截至本次发布核验，远端main为`babcf829ae8bc6a77adb97607e380a7c8883df6e`。已发布的分项为：地图精确ID36（5b8f5ed）；装备WorldSync生命周期60（21285dd）、补齐资格121（0dfbfbe）、袋内数量3551/组合3672（1abc2a2）、WorldSyncBag20（6d2cab1）、领取提示12（13ca0bc）、伤害展示26（6dd5ceb）、剩余三处四字符串说明/原生12（9029a46）、确认反馈66（bdf4225）；战斗expiry451（9fd9560）、retirement135（9953a9b）、单visit尾61（3da2377）、NEW前摇脱战32（4b043ac）。既有97ac的[RoleMenu来源准入115项](qa/role-menu-source-admission-20261109/PLAN.md)仍包含在内。发布只表示这些限定成果已进入main，不扩大各专项验证范围。后续地图来源22（c37987b）、坐标bounds纯10908/原生272（cf4ac75）、未知入口52+5/原生97（c15d1b8）、hash104（fc8eaf1）及Compact149（294e25a）亦已发布。任务Publisher4源/85及模块内Actor93（72dc57a）、奖励Reason198（f85564b）、Journal纯26/原生77（9f3fb72）、导航停止原因139（1856eaf）、普通对白等待反馈64（5a447c6）也已发布。focus32（7bec08067）、库存接收deadline160（380e8cc）及差距/入口审计（651e90d）已另经发布确认；背包分片48（21752cc0956a89d7f86ec192c3b866a7db61a75d）也已发布，但View仅静态核查；hidden64（a25b63e）、默认T只选目标7源/40项（a3ccbdd）及真实TaskWaiting74（babcf829）也已发布；以下三项补充来源核查；发布roles-v2组件不代表普通两BAT已挂载该owner。

以下只是各自固定输入/适配边界下的新局部证据：[Publisher85](../tests/MainRolePublisherCurrentIntegration/README.md)、[expiry451](combat-review/missile-expiry-dispatch.md)、[retirement135](combat-review/missile-retirement-dispatch.md)、[WorldSync60](../tests/CombatTestWorldSyncClient/EQUIPMENT_LIFECYCLE.md)、[FillEmpty121](../tests/CombatTestFillEmptyGate/README.md)、[袋内数量组合3672](../tests/CombatTestWorldSyncBagQuantity/README.md)、[地图来源绑定22项/37图](world-map-ui/source-path-binding-20261109/README.md)及[173地图bounds纯组件10908/原生272](world-map-ui/coordinate-bounds-roundtrip-20261109/README.md)。这些不是同一次构建、完整Host/网络验收或最新main全量通过；准确源码、依赖与失败保留范围以各专项为准，尚未恢复的原版行为不会因计数相加而完成。

**原bit8接入仍有真实owner缺口。** 保留原汇编在[6745d6](gs-network-first-world-sync-20261013/asm/6745d6.asm)的674817和[5bf1e6](reverse/gs-ai/phase3/payload/evidence/5bf1e6.asm)的5bf4c7确有设置flags1448位8的调用；[心跳尾](gs-heartbeat-tail/asm/outer-tail.asm)的5aacbe仅在400000分支、字段70等于13A8、frame严格等于13BC且当前位4未置位时尝试清除。真正[setter5a9398](feature-gaps/npc-status-packet-inputs-20261108/5a9398.asm)对清除8另有4ccfba判定，非零会拒绝清除，不能省成无条件AND。当前[有限心跳](../server/GS/WalkStep/FiniteHeartbeatOuterTail.cs)明确排除400000分支；原玩家/世界状态、4ccfba及生产者门控语义仍未接入普通Root。setter、6745d6、5bf1e6、心跳尾的汇编字节分别298/1648/2768/1003，与对应保留pins匹配，但没有运行原GS。已有原ActiveAttack2Core消费者不等于原位生命周期已恢复，也不能据这些调用为该位命名“隐身”或“无敌”。

### 本地历史分支去重：提交未合入不等于功能未恢复

以main97ac及本机已有refs作只读集合比较，35个本地branch可达提交不在main，其中17个还不被本地缓存remote refs覆盖。这是本地refs快照，不是刚联网取得的远端全集，也不是17项缺失玩法。635cb89f5的目的地筛选与5785ca85e的编辑焦点resize延迟，核心生产partial已在main逐字等价，不应重复开发。a226bf1d6的“来源待核验”与“已确认阻断”区分仍有真实小缺口：当时main缺WorldMapAvailability及AvailabilityKnown展示传递（现已由c15d1b8接续）；应只恢复对应反馈/调用小段，不能整文件回退后续地图改进。其历史组合fc851只验反馈/筛选组件、静态接线及独立ViewCompile，未验引擎输入、Main或实际传送。

ba3b6b4da的领取按钮误导文案及9b4edb63e的WorldSync生命周期测试已由本轮已发布装备成果接续，后者是证据资产而非新玩法，旧两次缺引用编译失败仍须保留。18ab9ce9e的AcceptedTransfer令牌只处于9/39/93实验健康链，未接普通玩家生命或Actor；f2bffe57f门户身份绑定与f061e9f2b来源lease仍分别为Python原型和测试模型，且含冻结历史，不能直接当可发布功能。后续真实缺口是已验receipt、来源快照及当前owner的消费链，不是先设置到达朝向。此处未合并分支、修改运行规则或重跑历史测试。

### FG-BAG-SPLIT-001：原分堆请求不等于已恢复分堆事务

同源原客户端28a9d045的[GameSession](mobile-world-protocol-20261014/source-contract/source/GameSession.cs)第1752行SendSplitItem发送96，依次写type(int)、slot(uint)、num(uint，默认1)，不携目标槽。[GameSessionHandler](mobile-world-protocol-20261014/source-contract/source/GameSessionHandler.cs)第3068行与4449行绑定的响应97仅通知OnItemHandler，不读取新数量或目标槽；真正客户端物品数组变化另由[ItemStorage](mobile-world-protocol-20261014/source-contract/source/ItemStorage.cs)第724/732/742行处理create/remove/update包。不能把97当作数量变化证明或据其默认值推定服务端自动选槽、堆叠上限、身份分配、事务顺序。三文件直接字节SHA256及Git blob与既有source-index匹配；未找到同版96服务端分堆算法，本轮没有运行原客户端/GS。

当前[Root药品契约](../shared/MobileRootMedicineProtocol.cs)第97/110/123行固定每种100份、99+1、四个instance4–7；[实际库存校验](../server-business/Online/BusinessStore.MobileRootMedicine.cs)第81–110行以初始数量减使用回执重建余量，并要求原grant槽及唯一实例。它是NEW固定发放/消耗账本，不是任意分堆。仅把一个99改成98并新增1，会违反现有身份、余量、槽位和回执闭包；显示筛选或按数量排序也不产生分堆权限。

下一小切片宜先以真实普通Root的已验库存建立只读分堆资格/阻断说明，明确固定药品账本尚不支持，不发送96或本地模拟成功。实际开放分堆前，需要独立的NEW库存转移回执及分配器/余量守恒/存档重放设计，或补得同版服务端算法后再恢复；不得放宽现有库存校验来通过。响应通知与权威库存变更的分离，可先作为后续客户端接线的验收边界。

### FG-GUIDE-005：原日志放弃实际走脚本调用，奖励展示忽略chance

补充003的接口边界：原[QuestListForm](TaskJournal/source/QuestListForm.cs.txt)第255行只以questCancelCost非0决定放弃按钮显示，第284–289行确认后调用SendCallScript("CancelQuest.lua", questTypeID字符串)；[GameSession](mobile-world-protocol-20261014/source-contract/source/GameSession.cs)第1403行将脚本名/参数装入250发送。这不是003中125接口的已证实调用者。10在此确有“按钮可见”的客户端用途，但没有费用单位、扣减公式或取消成功证明；保留材料未找到CancelQuest.lua执行体，不能以客户端脚本名填补服务端事务。QuestListForm直接字节SHA/blob与[manifest](TaskJournal/SOURCE_MANIFEST.json)核验匹配。

同表第258–279行的奖励显示只读取chequeType/chequeValue及itemTypeID/itemCount，不消费chance/isExtra；因此原UI显示650不能证明chance0的概率含义。同源[QuestStorage](mobile-world-protocol-20261014/source-contract/source/QuestStorage.cs)第131–160行还允许服务器携带的状态标志40000替换奖励列表，进一步说明静态表预览不等于结算。概率执行公式仍缺同版本服务端来源。

**去重与下一可见小切片。** 当前普通1204–1209的[NewRecordedQuestJournalView](../client/UI/NewRecordedQuestJournalView.cs)第28/35行已隐藏原奖励区，将原放弃按钮改为“刷新记录”并明确只读；无需再做同义按钮修复。当前[NewRecordedQuestLogProjection](../server-business/Online/New_RecordedQuestLogSession.cs)第38–43行已核Completed唯一奖励receipt的任务/实例/source/Experience/ReceiptId，但输出只携RewardReceiptVerified，不展示已核金额。本轮已发布修正（f85564b）在该成功分支的只读Reason中加入“本次已核奖励经验”并使用已验证receipt.Experience，复用现有详情显示，不从静态650或chance推算，也不给未完成任务展示到账。旧[TaskJournalModel](../client/Business/TaskJournalModel.cs)虽已有另一261–282链的实际奖励展示，不是当前1204–1209协议的等价实现；不能混用两条owner/来源。这是NEW回执展示修正，不开放放弃、扣费、脚本执行或改变奖励事务；新局部验证范围见下方本轮状态收束。

### 本轮补充证据：Actor→Publisher与单飞弹visit

[roles-v2模块内Actor→Publisher专项](../tests/MainRoleActorPublisherIntegration/README.md)的normal-02通过93项：真实1067 Actor的Camera/PushInput选中当前组，再经Publisher菜单、原对白四次ACK与独立Accept令1267为Active且不发奖。normal-01前51项后因角色叶子资源symlink不符合加载器要求失败，原证据保留；仅四份同SHA输入改为普通文件后normal-02从头执行，不借用第一次断言。不是普通Main登录、像素/三角碰撞、Visit/交付或全任务链通过。[reached单visit](../tests/MissileReachedVisitTail/first.log)通过61项，只验证已到e23a5f边界的expiry/retirement/真实队列及尾组合；phase一次采样、不在写3后同visit执行3，仍无原e236ae前置准入、普通owner或物理release验收。

### FG-AI-WINDUP-001：前摇暂停返位判断，原脱战计数不是回血或到家

原[脱战来源](reverse/gs-chase-disengage-boundaries-20261029/README.md)的5B0931..5B0A26在F24==1时递增F5C并重读，仅等于global126F84的32位双倍才继续；属性5/6非0清F24，否则调用子对象1240的5E2022后写F24=2。无出生点/到家判断，外层调用频率未恢复，不能改成墙钟计时、>=或目标失效立即满血。[EscapeDisengageControl](reverse/gs-ai/escape-disengage-controls/EscapeDisengageControl.cs)已有可执行局部实现，不宜重复恢复；同文件E0A4C2是远离对方的command2，不是返位。当前[Root返位](../server-business/Online/BusinessServer.MobileRootEnemyReturnHome.cs)从配置出生坐标构建同creation的NEW移动owner，死亡/替换与控制暂停独立核验，没有上述原F24/心跳reset映射。

须区分普通玩家技能与另一NEW地图怪物前摇owner：[MobileTumoDemo](../server-business/Online/BusinessServer.MobileTumoDemo.cs)第352–365行已在chant/channel后发195前核当前目标；[MobileBladeRootCombat](../server-business/Online/BusinessServer.MobileBladeRootCombat.cs)第8–22行保留同entry/creation/known及当前距离，已提交自身致死命中只允许原root收尾，不能重绑同UID新生命。因此“前摇目标失效取消”不能再笼统列为未做。

修复前审计基线中的[NewMapScopedFieldAiController.Tick](../server-business/Online/FieldAi/NewMapScopedFieldAiController.cs)第151行对已有windup的slot直接continue，尚未进入当前追击/返位判断；不是已经Returning却继续施法。[TryImpact](../server-business/Online/FieldAi/NewMapScopedFieldAiController.WindupImpact.cs)第60–75行到Due单次消费后重验Chasing/仇恨/leash/距离/导航与生命，死亡、代际替换及owner退休也另有清除。因此该基线中前摇期间离开leash但尚存活的目标，是等Due重新判定，不是已证明伤害漏洞。已发布NEW修复（4b043ac）把原追击资格检查移到windup跳过之前，仍合格就保留原意图，失去资格才删除并走原ClearAggro/返位；单纯离开接触范围不取消、不退冷却。fixed04已通过32项真实Core/Journal/controller/health局部检查，范围与旧失败保留见下方状态收束。这不是原技能取消公式恢复，不自动开启Field policy，也不证明默认普通服或完整Host已验。

### 未知入口展示新增局部证据

[未知入口状态专项](world-map-ui/portal-evidence-recovery-20261109/README.md)新纯目标52项加5类静态检查、原生97项均通过；原生编译33源，覆盖实际控件文字、scope/owner更替与合法/失效回调，不是Main、服务器转图或像素验收。两份生产override与所依赖的坐标bounds现已分别发布于c15d1b8、cf4ac75；实际发布并不扩大上述局部验证范围。前摇修复状态见FG-AI-WINDUP-001。

### FG-EQUIP-DISPLAY-001：普通NEW已验攻击区间被旧文案当成固定27

本项不是Legacy CombatTest或ClaimLabel修复。[普通NEW入口](../client/Business/New_ConfiguredWorldMain.TrainingEquipment.cs)第15行在OrdinaryLobby/ManualLevel/All31Combat且非FieldAi域协商训练装备，第58/77行实例化View并传入当前ClientState已验Display。[协议](../shared/New_TrainingEquipmentProtocol.cs)Version1、SchemaVersion14、Mode=NEW-ordinary-instance-damage-v3；[生产投影](../server-business/Online/TrainingEquipment/NewTrainingEquipmentSession.cs)第29行把CurrentTrainingBaseDamage及CurrentTrainingAttackRange.Minimum/Maximum装入旧名BaseDamage/SourceWeaponMinimum/SourceWeaponMaximum。字段名不意味着原静态模板值。[Store](../server-business/All31ManualLevelAggregate/store/TrainingDamage.cs)第17–27行确认BaseDamage为该输入区间下限，空手为25/25。

[OwnedTrainingWeapon](../server-business/All31Combat/core/OwnedTrainingWeapon.cs)固定原weapon.txt第68行tuple0/5/29，file SHA256为6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e，row为ba3a42206e39e71b9a50a011695b880ff07ba00c934bc6d824f14916364bc624；原模板18;36经原构造/武器贡献后再加NEW25，不是18–36中值27替换整次攻击。原贡献算法与完整原角色重算的区别见[来源契约](gs-foundation/equipment-attack-source/CONTRACT.md)，本轮未重新运行或重验原ELF。

本项发现时的[View](../client/UI/NewTrainingEquipmentView.cs)硬写“装备基础27、18–36中值整次、非加27”，并将服务端实际输入区间标为“原物品资料外功”，与上述producer冲突。可直接展示已经验证的字段并修正解释，不新增权威事务：非退化区间写“服务端确认攻击输入区间（上端不含）”；[实际采样器](../server-business/All31Combat/core/SourceAligned.PhysicalDamageResolver.cs)第82–87行的相等端点直接取minimum，因此空手25/25应写“攻击输入固定25，仍可能未命中”，不能显示空区间或固定最终伤害。对应View修正已发布于6dd5ceb，[新schema14展示夹具](../tests/TrainingEquipmentDamagePresentation/README.md)已通过26项实际协议/控件及正常、窄窗几何检查；不是Main或像素验收，旧ClaimLabel12证据仍单列。

只读背包目前已显示已确认数量、来源名称/图标、分类、源叠加字段：[投影](../client/Business/Inventory/NewConfiguredInventoryItemProjection.cs)与[详情](../client/UI/NewConfiguredSourceInventoryView.Details.cs)已有这些字段，不重复列新功能。目录metadata只有Name/Stack/Class/SubClass/ThirdClass，不能直接添耐久、售价、最终属性或同名另一GS物品数据。优先修训练装备的真实误导，暂不为凑字段扩大身份/事务范围。

### FG-EQUIP-DISPLAY-002：默认NEW剩余文字入口完整性

对当前客户端普通NEW可达文案再核，排除历史文档、源码hash数字及Legacy CombatTest。装备View修正及独立26项证据已发布（见001）。以下是修复前确认的三处文字生产点，均与001所述schema14 producer不符；三源四字符串修正现已应用并发布于9029a46：

- [Main](../client/Business/New_ConfiguredWorldMain.cs)第341行，实际地图Mount完成后的status.Text在trainingEquipmentNegotiated分支仍写“水火棍基础27（非加27）”和“基础25或27”；不是隔离测试说明。应只改该分支，不把非训练profile的固定战斗说明一并替换。
- [普通选角标题](../client/UI/New_SourceRoleSelectionView.cs)第41行硬写“基础25/27”。[Lobby](../client/Business/New_ConfiguredWorldMain.Lobby.cs)实际创建并持有该View；选角目录不是当前已验装备快照，不能在此承诺已装备区间或固定27。
- [TrainingCareerExplanation](../client/UI/NewConfiguredCharacterReadSnapshot.cs)第22行硬写“武器位已装备水火棍27”，由[创建页](../client/UI/New_SourceCareerCreationView.cs)第38/48/64行、选角tooltip及[角色属性页](../client/UI/NewConfiguredSourceCharacterView.cs)第62行复用。角色属性正文第64行已正确显示服务端区间、原实例贡献加NEW25、非相等上端不含及可能未命中，应保留；问题是共享tooltip与正文矛盾，不是实际字段缺失。

本次有限源码扫描未确认普通schema14另有字面“必中”承诺。NewQuest1202ViewModel的固定25明确属于独立1202权威说明，Main仍保留该隔离入口；未核其生产事务等价前不将其混作schema14装备错误。以上三处已完成文字修复，不改变伤害事务。[定向说明展示](../tests/TrainingDamageCopyPresentation/README.md)验证三源四字符串以token反转后其余字节等价，三实际View在补齐唯一真实字体后fixed02通过12项；first-01先过10项后missing-font及退出泄漏诊断保留。Main状态字符串仅静态核验，没有运行Mount；本次已独立确认生产应用和发布，但定向展示不等于整链验证。


### 本轮状态收束：新增通过与仍未执行分列

[奖励Reason198项](../tests/RecordedQuestRewardReason/README.md)是3个显式编译源（2生产+Probe）加86个引用DLL的局部验证，不是95个当前源或完整Host；验证实际projection→codec→ClientState，没有打开真实Store、发奖、TLS或原生UI。[装备26项](../tests/TrainingEquipmentDamagePresentation/README.md)使用当前协议及5份UI/资产源，包含正常/窄窗实际几何，未替代旧ClaimLabel12，也不声称Main/像素全验。[地图hash查询104项](world-map-ui/hash-id-recovery-20261109/README.md)为同目标修正夹具后的纯逻辑通过；首轮98项后构造失败仍保留，不是原生控件验收。上述计数互不相加为全量结论。

[FieldWindupDisengage](combat-review/field-windup-disengage.md)的fixed04已通过32项：20生产源+3夹具的实际Compile集合与23份SHA一致，四种真实Core/Journal/controller/health场景覆盖两组时序下仅失接触保留、出leash取消、完整presentation缺席取消、回范围不复活旧意图及冷却不退款/重permit拒绝。79类型/1346签名与3个Shared类型同夹具来源核查通过，但既有CS0436抑制与86个历史SHA引用DLL边界仍在；位置/clock为确定性夹具，仅显式启用V4 field/player-health windup的既有owner可达，未改普通BAT默认设置，不能称全Host、TCP、Godot或两BAT默认服验收。首次缺引用、输入pin拒绝、依赖API不齐及保全.cs被误编译四次失败均保留；只计fixed04的32项，不累加失败组。三个剩余伤害说明已发布，定向展示证据见FG-EQUIP-DISPLAY-002，Main仅静态。当前发布边界以本页发布补记及后续确认项为准；其他待发布补丁不因局部结果自动成为远端main。


### 玩家入口与双owner边界

[入口审计](qa/rebind-player-entry-audit-20261109/README.md)确认client.bat经Start-ConfiguredWorld.ps1显式启动Business.tscn→BusinessMain→NewConfiguredWorldMain，并非依据project.godot的默认Main场景推定入口。普通Lobby已有GameConnection/lease及具名角色handoff，按正常Join验证后才接入世界；[SourceHud](../client/Business/New_ConfiguredWorldMain.SourceHud.cs)已经连接当前TaskJournal，已发布198项奖励Reason修正沿这个普通只读链展示，不借roles身份，也不代表本轮运行了Main。

roles-v2的Root/Coordinator与另一个显式loopback TLS服务模式相配，当前没有已发布的玩家启动owner调用SelectRolesAsync并挂载完整角色/移动链。不能把普通Lobby角色ID交给它充当认证、复用同stream再加reader或将74 VisitUI、85 Publisher、93 Actor-Publisher拼成两BAT默认完整流程。旧TaskClientScene是另一v1只读候选且原生目标仍冻结。后续普通可见任务改进应先沿现有SourceHud/TaskJournal或当前NPC权威；新增roles玩家入口需独立解决认证/单reader/相机输入/移动与退出退休，不能由本页局部结果推定完成。


### 组合地图布局与默认焦点边界补记

未知入口原独立97项证据仍有效，但后续组合native首次及诊断两次均未通过，不能把局部完成141项写成整组通过。[布局诊断与候选](world-map-ui/portal-compact-layout-20261109/README.md)在560×800、无focus/pending resize时测得Panel最小567，未知入口label宽1高1845；这是空间分配问题，非已证实焦点延迟。独立Compact VBox整行/HFlow按钮候选现已通过最终149项原生组合检查：560宽窗口下Panel520、label384，原按钮/未知入口/owner回调及hash查询同场核验；Compact生产修正已应用并发布于294e25a，旧两次组合失败保留，不改写成首次全过。

[默认Main焦点处理](../client/Business/New_ConfiguredWorldMain.SourceMotion.cs)第53–55行原基线仅匹配WMWindowFocusOut/WMCloseRequest；本地候选已追加ApplicationFocusOut并通过[32项路由检查](../tests/ConfiguredApplicationFocusRetirement/README.md)。各模态View的ApplicationFocusOut关闭不能证明全局连续攻击/自动接近已取消。现有CancelClickAttack清本地意图与已发请求关联，CancelNpcApproach退休GuideDestination/TaskTracker后续动作，CancelSourceMotion退休动作展示owner；这些不撤销服务器已接受路径或已提交伤害，不退款、断连或保证立即停步。TaskTracker取消还更新本地ReadRetired/展示状态，不等于重新执行任务。候选复用这条既有取消链；只编译真实完整partial，其他Node/输入/取消owner为明确doubles，Godot4.6.3常量来自真实API。正常桌面通常已有WM通知，因此是防御性application-only分支覆盖，不证明实际OS失焦攻击、完整Main、服务器对账或真实切出窗口。


### 本轮普通日志与装备反馈增量

[JournalPhase](../tests/RecordedQuestJournalPhase/README.md)纯26及native77通过（22身份、55实际View业务）；normal-01在3项身份后因诊断Assembly.Location为空失败，未进入View，normal-02修正诊断后通过，旧失败保留。详情显示“上次确认状态”，导航按钮权限不变；真实默认SourceHud可达性仅源码核查，不升级为Main/Host联测。[装备确认反馈](../tests/TrainingEquipmentReceiptFeedback/README.md)66项为实际State、当前Protocol及Appearance的纯组件执行，按已匹配Confirm回执区分领取/装备/卸下；确认反馈修正已应用并发布于bdf4225，仍非真实Host、存档或原生View验收。

[普通任务导航停止原因](../tests/RecordedTaskNavigationStopReason/README.md)首次纯组件139项通过（原38项回归及新增101项），执行实际Intent并核14项输入pin及3份编译源PDB身份；只区分60秒到期、时钟未确认及scope变化的NEW反馈，保留原判定优先级、Cancel次数、旧bool Tick签名与准入，不撤回已发移动。Intent与Main.TaskNavigation两文件修正已发布于1856eaf；Main调用与文字仅静态核查，未编译执行，不属于Godot、Host或普通玩法整链验收。

[普通对白等待反馈](../tests/OrdinaryDialogueWaitingFeedback/README.md)64项通过（24身份、40业务，其中原37项及新增3项），已发布于5a447c6；未执行Main或Host。后续任务HUD键盘仍是NEW候选：初版通过41项后在真实CanvasLayer兄弟Control间Tab焦点跳转失败，诊断确认直接子Control的焦点root边界，尚未成功或发布；不以更换夹具父节点替代默认owner验证。

### FG-TARGET-CYCLE-001：目标循环来源与默认UI按键边界

保留原[GameSession](mobile-world-protocol-20261014/source-contract/source/GameSession.cs)第608行SendChangeTarget只发168/GUID；[Handler](mobile-world-protocol-20261014/source-contract/source/GameSessionHandler.cs)第1071/4485行的169处理直接返回成功，未证明Tab绑定、排序、视野或循环算法。现有[MobilePracticeTargetCycle](../client/Business/MobilePracticeTargetCycle.cs)按UID升序、同Creation/Life引用定位下一项，是明确NEW；[Mobile调用者](../client/Business/BusinessMain.MobileTargetCycle.cs)另需MobileBootstrap/OrdinaryScope及真实可见性，不能把其owner移作默认Configured。client/Main.cs的Tab最近目标也不属于两BAT实际入口。

默认Configured的[Q快捷键](../client/Business/New_ConfiguredWorldMain.NearestAttack.cs)直接发起近身攻击，1攻击当前选择，不等价“只选目标”。后续NEW实现已采用T而非Tab，七源修正发布于a3ccbdd并接入默认入口；[组合验证](combat-review/configured-target-cycle-plan.md)fixed02通过40项且无退出告警，A41、B15、geometry14是独立阶段，不相加为完整客户端通过。first场景类型失败及fixed01退出泄漏保留；最终完整Main仅静态，外围transport/owner仍为夹具，不是OS或整服验收。T只退休既有本地攻击/攻击接近意图，不撤回已接受移动、不取消无关NPC/任务导航，不构造攻击请求来选择。Tab仍交给GUI：[地图Input](../client/UI/ConfiguredWorldMapView.cs)跟踪Tab以处理延迟resize但不吞事件；Button/OptionButton焦点遍历不能仅用LineEdit/TextEdit门替代。M仍是地图键，此NEW选择规则没有原版按键或排序来源证明。


### FG-BAG-SYNC-001：原物品计数与NEW分片进度不能混作分页确认

同源原[Hero](mobile-world-protocol-20261014/source-contract/source/Hero.cs)第748行调用[ItemStorage](mobile-world-protocol-20261014/source-contract/source/ItemStorage.cs)第156–180行：读取五种容量，再依次装载七类物品数组；每类先清数组，读取ushort物品数量并按slot放入，最后发ITEMSTORAGE_UPGRADE。这里的数量不是网络页数。[Handler](mobile-world-protocol-20261014/source-contract/source/GameSessionHandler.cs)第4447/4457行分别绑定93整理响应与107整理内容；前者只发OnItemHandler，后者经ItemStorage第778行读取类别、重新LoadItems后才发事件。该保留调用链未提供收到页数、分页完整确认或对应UI进度依据，不据此断言原客户端所有路径均无分页。

当前[只读库存State](../client/Business/Inventory/NewConfiguredInventoryReadClientState.cs)的ReceivedPages只是当前请求已接受的唯一分片数；完整组装后ClearPending会清零，随后还可能AwaitingWorld，并非零页失败或已与当前世界确认。[View](../client/UI/NewConfiguredSourceInventoryView.cs)的page/PageSize则是已确认快照的显示分页。当前只读进度提示属于NEW诊断：可以显示已接收分片数，但不能提前确认库存、显示部分组装物品或把本地显示页数当协议总页数。本轮仅静态核查，没有执行原客户端或新增分页事务。


### FG-AI-RECOVERY-001：F24==2缺的是可变读取的有序组合，不是重复算术叶子

保留[原汇编](reverse/gs-chase-disengage-boundaries-20261029/original.asm)第633–724行及[来源记录](reverse/gs-chase-disengage-boundaries-20261029/original-evidence.json)覆盖5b0a26..5b0bad：F24等于2才继续；第一次属性1读取决定signed>200000分支，再次读取属性1及config126F80用于计算。大分支先有符号除10000再wrap32乘，小分支先wrap32乘再除10000。5b0b1f以mode1写属性2后，按属性2、属性1顺序重新读取比较；仅严格大于时再次读取属性1，以mode0写属性2，最后清F24。相等不会清标志，不能简化成min封顶后无条件清除。

[既有叶子](reverse/gs-ai/compiled-active-attack2/src/RecoveredAiCategoryLeaves.cs)第32行及[历史算术测试](reverse/gs-ai/phase3/payload/tests/Program.cs)第244–254行已有12000生成向量覆盖固定输入算术，不能把它称为新恢复，也不能拿第二次读取值重新选择分支。[现有控制](reverse/gs-ai/escape-disengage-controls/EscapeDisengageControl.cs)明确仅实现F24==1；本轮全仓C#检索并补查忽略目录，未发现上述完整有序组合。最小后续切片应保留每次读取和mode1/mode0回调及清标志顺序，覆盖跨阈值读变化、写后变化及相等不清；原外层14D0/flags准入、60abe0具体属性效果、实际调用频率仍独立，不等于普通怪物回血或到家恢复。本轮未执行旧测试、原GS或修改生产。


### FG-COMBAT-FEEDBACK-001：原伤害事件字段不等于NEW快照净扣血

原[GameSessionHandler](mobile-world-protocol-20261014/source-contract/source/GameSessionHandler.cs)第1288–1324行的176依次读取受击者GUID、攻击者GUID、int结果、long伤害、long最终HP及uint技能ID，构建CombatLog；取得受击者controller后，先查技能等级sciInfo的hurtSfx，再以tblSpellCast后备，交给HealthComponent.OnNetDamage。177在第1330行没有技能字段并传空Sfx；178把收到值装成result13，174则把另一个ulong值取负后装入damage。不能混用这些包的符号或把最终HP差值当原事件金额。此前“未找到HealthComponent显示实现”的结论现更正：实际保留[HealthComponent.cs](../client/SkillVisual/OriginalCode/HealthComponent.cs.txt)，7940字节，现场SHA256为`f6433a3c3d5e114e33559549de9e37eee4a561dc854724ca661051995ba23947`、Git blob为`0cc33c42a9bad6f498bb74c7e5c49265f55f2c94`，均与[原代码manifest](../client/SkillVisual/OriginalCode/manifest.json)吻合。其OnNetDamage第184–195行把原attackResult映射为BattleTipType，包含2普通、4Fatal、7Bounce、1Dodge、3CriticalStrike、13Recover、14Resist、15FunnySport，并按本地角色是否为受击者区分若干类型；第208–214行把damage转为int，与当前HP比较限幅后调用PopBattleTip。这是原消费代码证据，不是当前NEW协议已经携带原result或当前UI已移植。随后只读取得同一原commit的[MessageManager、BattleTipForm与BattleTip](feature-gaps/battle-tip-source-review-20261110/README.md)，三份Git blob分别为`864799415bbcdb4d2c04b5bee1d9401ec8212058`、`733724014fc098645eb02d7b9b90c250796fcf4a`、`6b3377e964c95c47d2862a65eded9af8e2cb2a91`，完整SHA及路径见各identity.json，均现场吻合。现已可查文本色码、UILabel底色、字号43/48、描边2、基础寿命0.5秒与延迟消费源码，不能再笼统称下游字体颜色缺失；仍未执行原UI或完成当前Main整链验证。[当前队列](../client/SkillVisual/MobileCombatNumberQueue.cs)已有result1/2的有限样式适配，不将它重新算作新增恢复。

当前[Configured飘字](../client/Business/New_ConfiguredWorldMain.CombatNumbers.cs)第28–53行在request/result关联和完整权威快照准入后取攻击前HP减确认HP，是NEW关联净扣血展示，不是原176解码。玩家受击则分别使用ordinary proof.Damage及field cause.Damage，并检查当前world/life展示归属。后续可独立验证这些明确证明与展示的关系，但不得为任意HP变动生成伤害事件，也不能在缺少原result的NEW协议上猜暴击/致命，或把已有飘字重新标作原版恢复。本轮只读静态核查，未执行Main或原客户端。


### 普通任务等待反馈发布补记

[真实TaskWaiting74](../tests/OrdinaryTaskPendingFeedback/README.md)已发布于babcf829：25身份及49业务检查，实际state.Execute消费Capability后coordinator给出Waiting=true/Action=null，原动作按钮隐藏，真实View条件区显示等待且不自动重试；1280/960宽度的字体与scroll几何通过。准入上下文和回复为夹具，不能称Host持久化或完整Main运行。后续JournalRead目标曾在准备检查因256KiB预算遇286720字节停止，该首次失败保留；随后经用户明确批准仅将准备预算提高到384KiB，原准备步骤重验通过，正式48MiB/120s/RSS/disk保护不变。normal01已实际通过前84项后在物理刷新断言失败，并非资源触限；该阶段后续诊断尚未运行、候选未发布，不能将前84项称为完整目标通过；随后阶段见下方本轮状态补记。


### FG-QUEST-FAILED-001：原132失败事件与NEW三阶段状态分开

原[Handler](mobile-world-protocol-20261014/source-contract/source/GameSessionHandler.cs)第3623/4474行将132交给[QuestStorage](mobile-world-protocol-20261014/source-contract/source/QuestStorage.cs)第268–277行：读uint任务标识，任务存在才按位OR失败位2、发QUEST_FAILED，再触发AutoQuest的Failed步骤；[QuestLog](../tools/WorldQuestExecutionSource/source-chain-review/sources/QuestLog.cs)第251–255行先以失败状态阻止IsFinished，第1100行选择失败文案。这证明明确失败消息的客户端迁移，不证明失败由时间到期、放弃或哪项服务端规则产生。当前[QuestPhase](../server-business/GenericQuestCore/core/Contracts.cs)仅Active/Ready/Completed，没有失败迁移；Talk/Kill/Guide恢复校验拒绝未定义枚举。[普通日志投影](../server-business/Online/New_RecordedQuestLogSession.cs)对不匹配阶段/进度/回执直接抛错，Session返回Accepted=false、unsupported_or_unknown及空rows，不伪造Failed行；虽然[协议](../shared/New_RecordedQuestLogProtocol.cs)允许Progress=-1且无奖励回执的UnsupportedOrUnknown形状，该投影没有以它承接原失败位。后续若新增失败支持，须独立明确触发、持久记录与UI消费，不能用10秒日志快照或60秒导航超时代替原132来源。本轮只读核查，未实施或重跑。


### FG-ITEM-DESC-001：原物品说明来源与后续25项详情接线

保留的[原文字源码](../tools/PopulationTaskAcceptance/runtime-source-v1/evidence/text-stage-sources.json)中，TextMgr.GetItemDesc第176–179行调用DBMgr.GetText(itemTypeID, STRING_TEXT_TYPE.ITEM_DESC)，枚举ITEM_DESC为24；本轮按Git blob格式重算TextMgr.cs为`2256e4fcea9b972b06941f97a19c2974b80f598c`、STRING_TEXT_TYPE.cs为`bce16437a6dff653e0a08054c87d4d1fc2112027`，均与保留标识吻合。[25条目录来源](../components/ConfiguredMobileItemDirectory/source-records.json)均有非空中文descriptionText，全部stringID等于`(24UL << 32) + itemTypeID`；[导出器](../tools/export_unity_native_data.py)第166行也使用ITEM_DESC而非ITEM_NAME。[解码来源记录](../components/ConfiguredMobileItemDirectory/source-decode-provenance.json)保留worlddb与string_text_list身份，此次未重新解码原表，不能将键关系检查称为原客户端显示验收。

真实默认[InventoryOwner链](../client/Business/New_ConfiguredWorldMain.Inventory.cs)要求普通角色存活、库存协商、连接/receive lease、当前角色与map epoch等条件，OpenInventory经state.Activate与只读刷新交给[详情View](../client/UI/NewConfiguredSourceInventoryView.Details.cs)；OpenDetail已校验Confirmed快照、当前owner、页及行代际。本节首次静态审计时的[目录Metadata](../components/ConfiguredMobileItemDirectory/New_MobileItemDirectory.cs)仅携带名称、叠加和三类编号，[Projection](../client/Business/Inventory/NewConfiguredInventoryItemProjection.cs)因此只生成来源分类说明，详情仍明确写“未接入原物品描述/耐久/售价/装备属性”。这里是已有原文未接入当前详情，不是缺少默认拥有者；不是提出新增物品授予或原物品交易恢复。

当时交装备路线的最小切片为：只为精确25个既有目录成员带入原中文说明，并显示在已确认详情；未知库存键、缺说明和未确认状态继续明确回退，不根据原文推导使用/装备/出售权限。最小验收需核25条键与文字身份、Confirmed及owner退休/刷新/换页隔离、长中文可滚动和缺失回退，以及打开/关闭详情不发送物品操作。原说明里的玩法叙述不证明当前规则已实现，应标为原版资料；耐久、售价、当前装备属性仍未接入。以上保留首次静态差距及当时验收建议。随后25项原说明已接入默认背包详情并提交main于2c58686e1，纯投影138项与原生详情56项通过；这关闭的是精确25项说明显示缺口，不是耐久、售价、装备属性、使用/装备权限或完整客户端验收。


### FG-FIELD-CUE-OWNER-001：当前技能呈现拥有者不能用旧fallback报告替代

[本轮独立静态审计](feature-gaps/field-cue-owner-review-20261110/README.md)及[12份输入SHA](feature-gaps/field-cue-owner-review-20261110/source-pins.json)对照实际显式opt-in的NewConfiguredMapScopedFieldCombatSession→NewMapScopedFieldAiController→SkillDispatch/PlayerHealthAuthority链。SkillDispatch消费当前controller permit并校验source/policy身份，再从Source.Attack产生DisplaySpellId、SourceLevelRecordId和AnimationKey；当前ActorView.NewFieldAiV4另核scope、life、revision、pose、sequence和显示来源，再选实际owned retained attack role或获准的Wulai fallback。它不是把OriginalConvertedAttack作为任意加载路径，也不从显示技能号获得伤害权限。

保留原表11971/等级记录11989/act与2009 cover的[0,433,566,0]时序有来源，但不能替代NEW调度时长、真实技能等级或GS701归属。旧map93/2009验收报告的“其余25个fallback”只描述当时范围：当前2006/2007/2008已有专用owned绑定，attack分别act_123/act_122/act_244，2009为act_183；map3的1186/4061及1187/4101也已有五角色manifest和通用catalog契约，attack为act_271/act_266。因此不能把这些再列为尚未接线的新移植成果。此处只核静态链与资源记录，没有新跑场景，不宣称每个运行实例均无fallback或完整客户端通过。

音效/FX仍未闭合：原Spell_Cast的soundGo、missileSoundGo与spellSoundCatalog是独立字段，不能由act、11989或某个effect编号推断。现有473条unity_skills选择导出未含11971，本轮的原表摘要也未含完整cast行；后续需精确cast/effect行、资源及原消费时点/位置证据，再接当前owned消费者。不猜Sfx一定表示声音，不以没有新功能候选为由改现有AI策略。


### 本轮针对性验证与真实入口状态补记（截至2026-11-10本次协调核验）

普通受伤飘字/死亡退役组合已由协调器核实提交main：38项通过，生产仅将既有死亡退役方法原样移至partial，保留两次夹具失败，不改变行为或顺序；前述差距文档已提交于dd246。普通任务真实View.Send异步生命周期89项提交已由协调器核实远端bdc9，仍是针对性组合范围，不是完整客户端验收。

JournalRead后续fixed01通过92项真实View+state原生组件检查；normal01及diagnostic均在前84项后物理刷新失败并保留，失败定位为actualRoot仅64×64及遗留Other面板遮挡，修复夹具尺寸为1280×720并在最后对应断言后退休Other，实际鼠标点击通过。但普通Main在Unavailable/TimedOut时先关闭日志再return，不会显示该候选View文案，不能把组件92称为普通入口已可达的原地超时刷新功能。该View候选已按SHA保全并恢复HEAD，不发布；后续保持关闭/显式重开的Main提示改进已通过37项（18身份、19真实Refresh/Close+state/HEAD View），仅窄外围owner夹具，非完整Main/TCP；随后已核实提交main于32ed5584b，仍不扩大为完整Main/TCP验收。

装备[隐藏翻页回调42项](../tests/InventoryFragmentNative/evidence/hidden-page-20261110/README.md)已在局部验证通过：corrected-baseline36复现隐藏previous/next旧信号重新显示背包并翻页，候选仅给两回调补外层/source可见及当前owner显示门禁；42为原34加8项，覆盖隐藏/可见/source隐藏/owner退休/未确认。初次新增rev6构成非法SHA的夹具失败也保留，修为合法rev1后才复现；该42候选曾在本地d604推送时被拒，保留该历史；随后经用户批准已核实d604在远端main，不再处于待确认状态。FG-ITEM-DESC-001的原说明纯投影已在原8MiB guard下用2.76秒通过138项，覆盖25条原文键身份、未知/畸形键、[FFFF00]及长度边界；随后Details原生56项亦通过，连同25原说明接线已提交main于2c58686e1；138与56分别标明各自范围，不相加为完整客户端通过。

地图鼠标/触摸补证59项已通过，仅扩四场景的组件输入与注入通知，不是操作系统窗口验收；既有65项补丁未因该补证改变。此后远端核验确认65项失焦修复83a921及59项补证9d79608b0均已在main，不再处于待发布状态。

本节截至2026-11-10本次发布前远端复核补记：显式opt-in怪物接触停步62项为992982fcd（不自动启用、不改伤害/冷却/前摇/协议/存档）；任务日志本地隐藏已完成60项为c63ea22e6（不发请求）；背包首末页旧回调保护64项为6b556a724；地图缩放保留最新实体查询127项为e608e4839（不改寻路）。上述与25说明2c58686e1、Main提示32ed5584b、地图补证9d79608b0均已分别提交main。仍保留各目标首次失败、夹具/注入及完整Main/在线/OS未验边界；不把未来待做事项列作这些提交的成果。

### 当前发布截点补记：main 9cb360820（2026-11-10）

本次以协调器已逐项核验的远端 main `9cb360820a02abfdb9a6b74ae8c898927a0aed13` 为截止；另只读检查下列提交均为该提交祖先（含本身）。以下是已发布状态补记，不覆盖上述历史失败、当时候选状态或原版缺口依据；未重跑测试，也不把相邻测试计数相加成完整客户端验收。

- 背包分片进度原生20项（`bc4b7dbcab9728866a673163da9384fffad31468`）与窄屏补证34项（`e92bbd3958d480ee5bdb714ea9be76bba89d789b`）均已发布。[20项](../tests/InventoryFragmentNative/README.md)执行真实View/state与原资源，但外围身份/数据为夹具；[34项](../tests/InventoryFragmentNative/evidence/narrow-20261110/README.md)为原20加14，实际960×540鼠标输入覆盖刷新/翻页/关闭及上次确认数据保留，仅补测试。不能将原20当作窄屏实测，也不声称OS/GPU/Main/联机验收。
- 精确25条原物品说明接线已发布于 `2c58686e1859a519fc202c04b56f1fce4c19b1ab`（[纯138](../tests/InventoryOriginalDescription/README.md)、[原生56](../tests/InventoryOriginalDescription/evidence/native-20261110/README.md)）；后续[复用NGUI去码75](../tests/InventoryDescriptionNgui/README.md)已发布于 `9fe92f009f2d164863d2637dd586c35127c1dd88`。75包含此前64及11项补证，使用既有PlainSourceText显示适配而保留原文；34925图集在该夹具中明确缺失，不能声称验证了其图标，更不新增物品权限、耐久或售价。
- [本地筛选重置85](../tests/InventoryResetFilter/README.md)已发布于 `199ce040234d0b5b3aa33918443474745a1e5e65`。此前推送被拒的历史保留，随后批准后发布成功；首次75项后失败来自夹具漏发TextChanged，修正后85项通过，失败输入和日志仍保留。重置清查询/类别/排序并回第一页，不刷新服务器或变更物品。960×540真实重置点击不等于系统窗口或完整Main验收。
- [地图25精选来源](world-map-ui/curated-map25-source-20261110/)及[原生界面](world-map-ui/curated-map25-ui-20261110/RESULTS.md)已发布于 `67f35ccc0b8e7ee024e05b738af8b792bcd70c68`：51个已验证来源成员、纯481项与原生204项分别成立，不相加为685项整客户端检查。只为地图25提供部分原版精选，其他地图不猜隐藏标志；默认仍全部目录。按spawn.entry连接MapNpcshow.Id，不按表mapid误连接，不用表name覆盖角色名称，同序采用明确NEW稳定排序。精选模式左右点击只定位，不走路、不授权传送；原生测试包含物理行点击但选择器/查询通过实际信号驱动，未验OS/完整Main/Host/在线。
- [任务列表上次确认进度74](../tests/RecordedJournalListProgress/README.md)已发布于 `67cd049416ff4d80f2844ce8e7740bf688b15c07`，包含既有60项和14项补证；显示已接取/待提交的记录进度，未知不显示-1，不能当实时进度或可领奖依据。[导航不可用原因](../tests/RecordedNavigationUnavailableReason/README.md)已发布于本截点 `9cb360820a02abfdb9a6b74ae8c898927a0aed13`：329个来源门控场景产生679项纯断言，另60项原生检查。理由与原布尔准入共享同一Readiness且点击时重核；保持原短路顺序、跨图唯一入口和权限，不新增自动等待或请求。它是NEW解释，不是原版文案恢复；两处完整Main接线仅静态审查，实际View/门控夹具不等于完整Main/TCP/Host运行。

截至该截点，装备返回改动本地`7804`尚未推送，不列入已发布成果。NEW玩家准备单槽仍为未接Host/UI、未默认启用的独立实验候选；first只完成原session baseline3，候选因固定旧Shared缺WindupFeedback而编译失败，尚无候选运行通过结论。后续修正/验证须另记，不能用这些发布项补足其证据。原技能学习、资源消耗、技能栏授权与原技能效果也不因普通攻击或准备状态机而自动恢复。

### 后续发布补记：训练装备返回（main 7804a47c4，2026-11-10）

上述9cb360820截点原文保留。协调器随后核实 `7804a47c4c61c01e720e287779c5b9c089218b50` 已成功发布；此前具体push被拒，经新批准原操作一次重试成功，不再处于待发布状态。[返回只读背包31项](../tests/TrainingInventoryReturn/README.md)验证真实state/native View的明确返回入口，仅在当前owner且已确认、无pending/未知/fault/准备ticket时可用；[窄Main路由86项](../tests/TrainingInventoryReturn/evidence/main-route-20261110/README.md)为原31加55，逐字节提取并执行真实CanReturn/Return/Close/Open方法，保持Cancel→打开背包→一次重新读取的顺序，反复调用及过期回调不额外动作。上下文getter、网络发送、背包View和完整异步刷新外围是明确标注的spy，不是完整Main场景/编译、网络或持久化验收。返回不确认穿戴、不清未知锁、不自动重试，不改原关闭/失焦语义；原31、86及全部早期失败证据均保留。
- **技能学习、费用与39/42来源补充**：已核[419/418回执与费用消费者](feature-gaps/learning-ack-cost-20261112/README.md)、[worlddb的2,053条费用原行](feature-gaps/learning-ack-cost-20261112/worlddb-spellcost-rows-20261112.md)及[39/42映射与费用角色差异](feature-gaps/learning-ack-cost-20261112/skill39-42-cost-mapping-20261112.md)。39→11073、42→11076有原脚本路径/学习配置佐证；费用字段与GS经验/铜钱参数仍须分开，实际标签和419/418服务端扣费未核，不改变39/L1和42未授权边界。


补充[费用确认模板与标签边界](feature-gaps/learning-ack-cost-20261112/client-cost-text-template-20261112.md)：原资源CLIENT_TEXT309已取得，确认框{0}取costMoney货币格式、{1}取costExp经验；旁标签9501/9502另有显隐与预制体引用未验。代码/资源固定ref分开，不由客户端显示反推GS实际借记或交换字段。


### 2026-11-12 状态增量（已发布截至5fb1c470）

以下只补后续状态，旧固定来源与失败记录原样保留；各组件计数不相加为完整玩家验收。

- **Map8**：[真实无界面MapLoader组件29项已通过](qa/map8-headless-actual-20261112/README.md)，不再仅是素材/编译。范围是137份旧生产组件；默认Map25、All31、Main/Host及玩家25↔8切图仍未验。Map25后续素材恢复不等于已发布转换或运行通过。
- **装备UI**：[7场景/196断言已发布](../tests/qa/inventory-ui-return-20261112/README.md)，实际View/state与原资源运行，owner/world/reply/route等为替身，不是完整Main/Host/Store。
- **装备回执**：ea13已发布两生产修正及[基线/候选各10场景、88断言](../tests/qa/inventory-commit-refresh-20261112/README.md)；5fb1另发布[真实owned-stream reader与dispatcher的8场景、44断言](../tests/qa/inventory-dispatcher-receipt-20261112/README.md)。后者仍用脚本输入流和窄Main方法，未验真实TCP、完整Main/发送链或新owner正常消费；刷新次数是调度调用数，不是网络请求数。旧编译失败仍保留。
- **NPC1267**：[e31已发布独立View及13源完整编译记录](qa/npc1267-view-full-type-20261112.md)，没有Main接线或UI运行。已发View仍提示四页共享10秒。另一本地120秒阅读＋最终ACK后10秒确认候选，其37源业务闭包与13源新View仅完成编译/静态身份核验，尚未发布、未执行Store行为或真实UI，不覆盖旧规则与旧验证。
- **技能**：[registry backing 55项已发布](qa/mobile-practice-registry-20261112.md)，不认证Peer或持久学习。本地B62已在显式合成DTO上执行真实39回执读取，但相关可用性生产候选尚未发布，不能称main已接可用性投影；39仍只限既有L1规则；42仍未获学习/写入授权。


### 2026-11-12 学习恢复与1267规则补证（源码对照，基线8cf18236）

以下专题补充已核源码与限制，不新增运行通过数；旧固定截点、历史证明与失败保持原文。文档发布不等于生产功能或完整玩家验收。

- [学习确认与关页边界](feature-gaps/learning-dismissal-20261112/README.md)已由[3c9dc685](https://github.com/balbalbal-tech/xinWuLin/commit/3c9dc685d58a7180b37df7090786d58156acaffc)发布：关闭NEW学习页不撤销已发Learn，pending期间早重开不会因迟回自动续发Open。
- [重开、NPC对象变化与地图退休](feature-gaps/learning-owner-transition-20261112/README.md)：同会话关页保留pending；当前scope/creation/death和旧view检查继续有效；合法43/44退休学习关联，新入场仅以只读State恢复权威技能事实，不自动Open/Learn。原GS相应引擎生命周期未闭合，不把NEW身份门称为原协议恢复。
- [1267原版与临时规则](feature-gaps/guide1267-policy-boundary-20261112/README.md)：NEW120秒阅读/10秒确认、四页ACK后独立确认、服务端已提交位置到访和确定性唯一650分开记录。原客户端自动轮询发送363已由FG-GUIDE-004补证，本次再次核正式上游，不退回“原版必须手动点击探索”的说法；原363服务端消费与chance执行语义仍未知。
- [GetLearningSkill设置者的有限检索](feature-gaps/learning-skill-setter-20261112/README.md)：8份GS脚本与3份原客户端文件未定位原生设置者，不等于不存在；官方搜索结果不完整。原客户端首次学习捕获参数ID、普通升级使用可变mCurId是两条不同结构，未证明换选竞态可达，也不能拼成GS yeslearn协议桥。当前确认应继续绑定明确技能、token与owner。

对“已发布截至5fb1c470”旧段落追加后续状态：

- [eb71e02e](https://github.com/balbalbal-tech/xinWuLin/commit/eb71e02e872504dd5dc1e81c03781e3396f65dec)已发布NPC1267的四份120/10生产修正及[有限组件验证说明](qa/npc1267-reading-confirmation-20261112.md)。旧“尚未发布/仅编译”只代表当时截点；不由组件验证推导完整Main/Host网络与真实UI旅程通过。
- [54085aff](https://github.com/balbalbal-tech/xinWuLin/commit/54085aff83d9aa72bfe2c3741ef82f02e653e469)已在非35教学回调构建和复核排除装备模式，保留35与只读入口。[57断言说明](qa/menu-equipment-teaching-gates-20261112.md)限真实摘录与替身菜单，不增加学习权限、不恢复原玄苦技能树，也不覆盖本批学习生命周期的完整玩家过程。

- **技能可用性服务端接线已发布**：[1e347e7c](https://github.com/balbalbal-tech/xinWuLin/commit/1e347e7c40ce0cd39d14dcc5769e5f63b2c697cf)已发布3份生产源及[范围说明](qa/mobile-practice-server-availability-20261112.md)，旧5fb截点的“可用性生产候选尚未发布”不再代表当前状态。199项纯检查不是完整Host验收；服务端adapter未实跑，不能由发布或静态接线推出真实玩家收发和持久学习已验证。
- **NPC1267首屏等待谓词已修正**：[8cf18236](https://github.com/balbalbal-tech/xinWuLin/commit/8cf18236af3007d0a0f0ab0814754507a7d7b767)已发布View首屏阅读等待谓词及[13源编译说明](qa/npc1267-first-page-reading-wait-20261112.md)。完整源编译与实际IL核验不等于Godot场景、真实按钮输入、完整Main/Host或四页玩家旅程通过；不改120/10规则或授权。

## 后续发布与原版表单边界（2026-11-12，固定基线 `3b2f6b636b1c777647e20998bdfbad60791ee07f`）

本段仅追加后续事实，以上历史固定点、失败及未验边界原字节保留，不以本批文档发布推导全量CI或完整玩家旅程通过。

- **地图43项已发布**：[4256c44c](https://github.com/balbalbal-tech/xinWuLin/commit/4256c44cde9a1362c7ef8eff44a35b943c1f94e2)的[正式记录](qa/map25-all31-synthetic43-20261112.md)确认独立运行43项合成catalog/helper检查通过，零生产修改。原编译窗口因reference PE检查假设错误而exit1仍保留；后续独立证明与获准运行没有抹去该失败。真实原地图/road素材、完整Entry/WorldSave、Store、默认启动、Godot及网络均不在此43项证明内，portable项目打包也未另跑。
- **学习生命周期19项已发布**：[856d211e](https://github.com/balbalbal-tech/xinWuLin/commit/856d211e9e9e5c41767812c37510d636fa9016de)的[正式记录](qa/mobile-combat-lesson-lifecycle-20261112.md)包含7项关闭/迟回、5项过早重开、7项退休/旧包，真实方法与明确doubles执行通过。保留pending、迟回不重开、过早重开不自动Open/Learn及直接退休边界已覆盖；完整43/44 dispatcher、原生UI、认证socket、Host/Store与持久学习仍未验证。不借旧199/未完整74或另12未跑扩展扩大范围。
- **原普通升级两专题已发布**：[e3fa5d68](https://github.com/balbalbal-tech/xinWuLin/commit/e3fa5d681e92d7a7c24ebd8d7431ef2f99bb5491)的[确认后换入口可达性](feature-gaps/upgrade-selection-reachability-20261112/README.md)与[3b2f6b63](https://github.com/balbalbal-tech/xinWuLin/commit/3b2f6b636b1c777647e20998bdfbad60791ee07f)的[关闭重开缓存边界](feature-gaps/upgrade-reopen-lifecycle-20261112/README.md)都是静态原源调查。同页字段两次读取与缓存复用路径分开；仅换选已学技能或仅重开不等于改mCurId。X0协程宿主/取消边仍缺，不能据此声称实测漏洞或修改NEW协议。
- **原622与NEW显示语义窄补充**：[本批Manual622表单对照](feature-gaps/manual622-form-boundary-20261112/README.md)及[官方源证据](feature-gaps/manual622-form-boundary-20261112/evidence.json)区分原直接622/事件刷新与NEW一次性capability、累计获得减花费账本、当前回复收据。下一独立表单扩展应检查已花费后原槽位90/20而非100/20，以及无currentReceipt时不显示“本次服务器已持久化”；这些是待测输入与期望，不是新增运行结果。当前冻结Form4/20不变，未跑通Form/八场景不得写成通过；不推断原GS扣费、退款或整个经验系统已恢复。


### FG-NPC1267-CLIENT-READINESS-20261112：接线编译与启用边界

[客户端接线证据表](../tests/Default1267BridgeReadiness/README.md)：独立72项方法、22项认证转发及4项取消合同测试已通过；旧r3真实Main仅4标签/28断言的detached模态与负向生命周期验证。新r4完整实际Main类型及已审项目闭包offline restore/build均0，0警告，未运行游戏。新r4程序集已独立完成detached Main4标签/28断言/9模块；另有限背包View组件完成3场/16断言/29鼠标阶段/60事件，使用受控供应者和关联回复，不是完整Main认证流程。该View前两次fixture失败（0场/0断言及1场/8断言）原样保留，不计整体通过。正向认证、WorldState/63076接纳与Store链未执行，桥接仍由关闭门阻止启用；不表示原版1267完整恢复，也不变更120秒阅读/10秒确认等NEW临时规则。历史固定点和失败证据保留。


### Manual622 原表单运行状态增量（2026-11-12，核至 `55eea0b9`）

本增量更新本索引旧 Manual622 截点的运行状态，不改写其固定原版证据或旧失败记录。

- [真实 Form4/20](../tests/qa/inventory-manual-form-20261112/README.md)已经实际通过：原表单、真实 Control/View/鼠标、显式确认、待回包禁用、关闭及旧入口/新会话隔离。不能继续概括为“Form 尚未跑通”。
- 后续独立[显示回归3/8](../tests/qa/inventory-manual-display-projection-20261112/README.md)也已实际通过：已花费后原 `$Manuallevelupcur/$ManuallevelupNeed` 显示90/20而非100/20，完整100/10/90账本；无 currentReceipt 的公开 View.Show 不显示“本次服务器已持久化”，且真实禁用点击不发请求；另经真实 Close→匹配Cancel4→当前Read5→新Open6仍显示90/20且无旧成功措辞。View.Show 投影检查与 Control 读取/重开检查分别记录，未用前者冒充后者。
- 已按当前 main 逐项核验两套发布目录共28文件的 Git blob/长度与现存证据一致。3/8保留首次编译窗口0/0/1失败，随后仅修 metadata verifier 的0/0窗口和独立 native exit0，不倒改旧失败。原6资源、实际双日志与组件身份继续各自绑定；便携重建配方未执行。
- 这些是显式 sender/context/权限/回包 doubles 下的真实表单验收，不证明完整 Main/auth、Host/TCP、真实服务端持久化或原GS扣费/退款。当前 View/ViewModel/Assets 与已测源相同；`55eea0b9` 的 Control/State schema22 selectedCharacter 门变更不冒称已重新跑过这两套 Form。原GS规则及完整经验系统边界保持开放。


### 地图有限验证状态增量（2026-11-12，索引基线 `df7a8dfe`）

本段只补充后续状态，保留以上全部历史固定点与失败。旧 `4256c44c` 的43项合成 catalog/helper通过仍不是完整地图、全31图或玩家进入验证。

- **道路168/170已有有限真实Loader证据**：[168正式QA](qa/map168-finite-loader-20261112.md)（`fd8d9fff6819e768f8517cb76f607e9453f476f8`）和[170正式QA](qa/map170-finite-loader-20261112.md)（`0ad8041212b47be86391a5d25cbbe23f4ccb293f`）分别记录13项真实Loader检查与六模块身份。168原engine0/guard1/outer1的报告路径错误仍保留；后续只读验收确认同一次引擎结果，没有重跑引擎或改成原窗口全绿。170原engine/guard/outer均0。两者均为有限dummy-renderer场景，不是完整Catalog、Entry、Host/Store或GPU栅格化证明。
- **混合导航与生命周期已有有限CPU证据**：[混合导航](qa/mixed-configured-travel-cpu-20261112.md)（`4ebfb0947c8226674f49b836e39b38cae71da152`）验证真实8/168/170导航和三行配置投影的23项检查/9拒绝；[生命周期](qa/configured-travel-lifecycle-cpu-20261112.md)（`4ba8e1b989fbddbc17577a1ac76b955ede09d6b7`）验证18标签/8负例。ValidateCommit只校验，重复校验不消费令牌；后状态是测试显式提供的值，Owner是Travel对象而非玩家认证身份。不能据此声称真实跨图持久提交、取消API或全189行Catalog通过。
- **Map25四核心CPU已完成**：[正式QA](qa/map25-real-four-core-cpu-20261112.md)（`7f91238e2078c72c12cea82029a4207e5f668f8e`）记录9标签（含2身份拒绝，九个地面采样合算一标签）、配置入口和真实ground sampler。复用了已转换的原四核心，不是重新转换；该次没有PNG解码、Loader或runtime loadedSharedMVID观察。
- **Map25纹理恢复与后续解码单独记账**：887目标/873独立内容已从现存ZIP恢复并逐字核hash，不是新增转换；官方目录元数据查询当时仅覆盖20目标，另867受列表截断未覆盖，不能称缺失或已核当前main全部blob。之后一次官方Godot Image解码实际873/887通过（engine/guard/outer均0），本段证据核表绑定原始结果和独立验收hash；其正式专页尚未发布，不使用待建链接。仅证明这些已恢复PNG的解码及尺寸，不等于ImageTexture、材质、Map25 Loader、Entry或GPU通过。Map25 Loader仍未运行。

来源核表见[本次证据索引](qa/map-status-evidence-20261112.json)。这些结果不替代原版GS入口/配对规则，也不将恢复字节、解码、CPU准入、Loader和玩家进入合并成“全图可玩”。


### Map25 Loader 与原技能读条专题后续索引（2026-11-12，核至 `e7a9475a`）

本段仅追加后续发布状态，不改写上文固定截点或失败。

- **Map25 已有有限真实 Loader 证据**：[正式 QA](qa/map25-finite-loader-20261112.md)随 [e7a9475a](https://github.com/balbalbal-tech/xinWuLin/commit/e7a9475a1b10b719c7ea79ffc24822232307cd98)发布：一次调用16标签（不是16独立场景）、6模块身份，887纹理/材质、6965 draw实例、2322 mesh-cache条目及3067碰撞三角形。模块报告为受控部署身份，不是内存PE逐字hash或实际映射后备路径证明；排序仅验唯一rank覆盖，卸载仅验每个loader跟踪资源。无完整Catalog、Main/Ready/Auth、玩家Entry、Store、网络或GPU栅格化证明。
- **分层证据保留**：原168的95独立PNG/98引用、Map25的873独立PNG/887引用、四核心CPU与此次Loader各自独立。Map25 [PNG专页](qa/map25-png873-decode-20261112.md)已随 `cc5f8847721401aaf5ae32776537dfd4b0134672` 发布；上段“专页尚未发布/Loader未运行”和该PNG页的旧候选状态仅代表当时截点。既有ZIP恢复不是重新转换；官方目录元数据仍只核20目标、867未覆盖而非缺失。Loader不能补作这867项官方元数据查询，也不能把旧CPU或Image解码的范围扩大。
- **原版技能读条专题已发布**：`cbd293c9` 的[阶段选择与本地计时结束边界](feature-gaps/skill-castbar-boundary-20261112/README.md)和[原46/11046 L1关联行缺口](feature-gaps/fuhu-original-cast-row-20261112/README.md)分别记录真实193/194/195显示消费者及缺少ProgressStage/UiSpecial原行的精确关联键。普通空方法不代表全部原UI无读条，动画曲线和当前常量不等于原表行；NEW等待提示只是未实现建议，不扩大39/L1、42或服务端权限。未发布逐槽HUD修复及装备关闭文案不计完成。

精确正式文件身份见[证据索引的后续补记](qa/map-status-evidence-20261112.json)；没有新增运行或全量CI结论。

### 显式移动练习 HUD、有限排序与数字反馈后续状态（核至 `bc30c09d`）

- **HUD 逐技能提示已分阶段发布**：`6cea450c` 的[正式状态 QA](qa/mobile-combat-hud-projection-20261112.md)记录3个生产文件的文字投影修正，现有逐技能 enabled/点击权限不变；[完整 Client 编译](qa/mobile-hud-client-compile-20261112/README.md)与方法16分别实际通过。适用显式 BusinessMain 移动练习模式，不是默认全部主界面。上述 QA 的 native 未运行是发布截点；后续 GameUi 补测目前仍未通过，不将准备或失败写成 UI 端到端完成。
- **Map25 排序器已有有限真实检查**：`1ffb816d` 的[正式 QA](qa/map25-sorter-boundaries-20261112.md)记录12项局部实例检查、0生产修改，复用实际排序器程序集并观察其运行时 MVID；observer 自身身份仅静态。合成冲突与两个真实 sourceZ 值不是全6965 draw顺序、Loader重跑、Entry或GPU证明。原 r1 guard 未运行的静态阻断与 r2实际编译/后续native分别保留。

- **数字反馈消费者已有有限方法证据**：`bc30c09d` 的[正式 QA](qa/mobile-combat-number-consumer-2026-11-12/README.md)随27个 tests/docs 新文件发布，0生产修改；实际编译/运行22组 CHECK 通过，保留1条 CS0414 警告及 a1 编译失败。真实有界消费者/完整 NumberAdmission 与 Queue、Creature85/87 分支的受控前提验证，不等于 Auth/Store、完整 Main/Pump、Actor/FX 或 native 验收；恢复配方未执行。

以上不改写旧专题与 Map168/170、Map25 CPU/PNG/Loader、43 helper 的历史边界；未发布 NPC 后继或装备关闭文案不计完成。


### 2026-11-12 后续证据索引（核至cb66560c，保留以上历史截点）

- **坐标叶层**：[1939041c 的有限组件证据](qa/configured-actor-coordinate-leaf-20261112.md)已通过6标签；仅2个生产模块MVID为运行观察，其余身份为静态。退出时节点2→2、孤儿0→0、observer失效；`resource_release_proven=false`，不是地图Loader/Entry或GPU资源释放证明。
- **道路表现运动**：[c0ccbe01 的CPU证据](qa/road-presentation-motion-cpu-20261112.md)已通过14标签，包含10个精确异常，两图短路径的绝对进展、终点和Reset断言。没有Godot、复杂转角、Main或权威移动链实跑。
- **1267阅读布局**：[4e90df9e 的生产修正与QA](qa/npc1267-layout-20261112/README.md)：唯一View改为中心相对offset、阅读区滚动和展示周期复位；两尺寸有限组件真实8序列/104断言通过，另有完整Client restore/build 0/0、零警告。resize已核布局与pending/request/deadline，不证明精确保留scroll offset，范围缩小可合法clamp；同页倒计时保offset及新页回顶已核。两层不同程序集证据不能互换；没有MainReady/Auth/Directory/Store正链。下面独立新增证据仅补非零scroll下的退休请求、重复回包及外来owner拒绝；此前确实已admit的旧owner切换与非零scroll组合仍未证。
- **普通移动迟回前门**：[708fee99 的CPU证据](qa/ordinary-receive-fence-cpu-20261112.md)为14新增tests/QA、0生产改动；10标签含5精确异常，plain object身份与本地mode echo控制输入。未覆盖合法frame、StaleScope、revision、ack/alive、认证或网络，不是实际Entry准入。
- **同owner revision交接**：[048c2bd4 的独立CPU证据](qa/ordinary-revision-handoff-cpu-20261112.md)为14新增tests/QA、0生产修改，7标签含1精确异常。真实解码的同一revision20字节在BindEntry21后返回StaleScope/null，21返回完整Frame；拒绝回退19后仍保持21有效。object身份及ack/alive为受控前提，不补真实认证、网络或Entry链；不与前项10标签混算。
- **NEW伏虎按需等待说明已发布**：[9e6ccd9d 的正式QA](qa/mobile-fuhu-waiting-feedback-2026-11-12/README.md)记录2生产文件及28新增tests/QA：本地正时长读条归零后，在既有条件满足时为tooltip、技能页及灰槽解释附加等待服务器阶段确认的文字，不是持续可见读条。20项受控方法实际通过；另有完整Client restore_exit=0、build_exit=0、warnings=0、errors=0，Client runtime未执行。原a1 CS1537/0run保留，实际Tick、RootChant getter、完整197/2435分发或UI未据此验证。此为NEW显示说明，原11046L1表行仍未知，不改变39/42或施放权限。
- **1267滚动迟回新增有限证据**：[cb66560c 的正式QA](qa/npc1267-scroll-late-20261112/README.md)为21新增tests/QA、0生产修改；独立2CHECK/44Need，另4次精确codec拒绝，不混入旧8/104。真实View/State/Codec与原短页、wheel/hover/PushInput验证非零滚动时退休迟回/外来owner及重复回包的隔离、当前请求/期限保留与合法新页可用。未覆盖非零滚动时ACK在途关闭，也不证明真实Main/Auth/Store或全部资源释放；便携配方未执行。
- **HUD后续边界**：6cea450c已发布的逐槽文字、method16与完整Client编译证据保持有效；后续GameUi a4有限native仍未通过。当前仅3显示断言、1诊断，0点击、0完成场景；hover owner命中但viewport指针及提示显示未闭合，不能写成3场/16断言完成或由此认定生产缺陷。该未发布诊断不替换原QA。a5局部SubViewport后继虽执行了3场/16CHECK/3mouse，engine退出0，但额外屏幕变换WARNING导致严格验收失败，整体仍未通过/未发布，不用于把rootWindow失败翻绿。

以上不覆盖旧Map168/170/25各自PNG、CPU、有限Loader分层，不扩展43 helpers为全地图可玩。原11046L1的ProgressStage/UiSpecial行仍未证；Main/Auth/Store正向链仍未测，1267桥仍关闭。装备关闭文案仍未发布；有限补测在首960×540 Ordinary场景因关闭按钮25.873291px小于28px失败，仅1CHECK、0点击/0完成场景，其余复合布局子项不能推定通过。空CI statuses不代表CI通过。


### 已发布后续：遗漏帧 CPU 与 HUD 公开输入（核至 3b0db0e2）

- 父链为 `76899b6d → 603e3171 → 3b0db0e2`，两次分别新增14、61个 tests/QA 文件，均无生产变更；以下补记不改写此前失败及历史截点。
- [遗漏帧 CPU 正式 QA](qa/motion-frame-omission-cpu-20261112.md)随 `603e3171d95f457d62532aa18b441642ba91e5b9` 发布：真实 State/Shared 的4标签通过，含1个精确 RejectedTransition 枚举拒绝、0预期异常，编译/CPU均0。固定 revision20、受控帧顺序，不调用 ObservePosition，不证明真实 Host 新Move、旅行交错或 Main/Ensure/ActorView。early-return 生产候选仍撤回；其编译成功不证明恢复语义安全。首轮缺全局导入的编译失败/未run保留，后继仅补两处global using。
- [HUD 公开输入正式 QA](qa/mobile-combat-hud-public-input-20261112/README.md)随 `3b0db0e241599e2ebbb8e8e93cfefef857444a00` 发布：旧HUD donor上实际3场/16业务CHECK/3鼠标对，11个选定字段输入事件及5诊断，9模块/20资源，完整双日志及最终验收通过。仅headless根Window1440×900的公开人工Input.ParseInputEvent，不是OS输入、完整生产根配置、Main/Auth/Store或新NEW Fuhu等待UI；a4根窗口失败、a5局部完成但警告致整体失败及其它前序失败均保留。
- 两包恢复配方均未执行。装备滚动/关闭候选仍未发布为修复，键盘焦点验收失败未转绿；HUD缩放与地图loader/sorter退休组合仍待验证。既有Map168/25恢复、PNG、CPU、有限Loader及原11046L1未知边界保持，不累加为全地图/主链通过。空CI状态或零Actions运行不表示CI通过。


### 已发布后续：退休清理、装备滚动焦点与 HUD resize（核至 52233f91）

- 父链 `1fc60ca2 → 174ca71c → a65082fa → 0f681336 → 07dc07bd → 52233f91`：依次为地图20新增tests/QA、装备1生产View修改+19新增、HUD49新增tests/QA、Fuhu46新增tests/QA、Stop1生产修改+18新增。下述补记不改写以上历史失败截点。
- [地图Loader/sorter退休QA](qa/loader-sorter-retirement-20261112.md)：6检查通过，仅四个空Mesh节点的真实Unload、受控直接Process和owned节点释放。不是完整地图Load、贴图/资源归零、GPU或正常多帧证明；r1 csc0但实际ScriptPath注册被拒绝、r2修正实际analyzerconfig绑定后编译的历史保留。
- [装备滚动及焦点QA](qa/equipment-close-scroll-focus/README.md)：实际两尺寸8场/138事件，分别58业务CHECK、28焦点、18策略检查，18鼠标对及256键盘对；真实滚动、正文可达、关闭/禁用按钮焦点与有限resize已验。唯一生产View已发布，State/请求权限未改。此前布局/焦点失败及90秒timeout仍保留。完整Client restore_exit=0、build_exit=0、warnings=0、errors=0；原post-build guard仍FAILED/tool exit1，后续精确只读reader v2核全产物接受，未重编且Client runtime未执行。任意外部焦点回调竞态与Main/Auth/Host/Store仍未测。
- [HUD resize QA](qa/mobile-combat-hud-resize-20261112/README.md)：旧HUD donor真实根Window1440×900→960×540→恢复，独立2场/14CHECK/4鼠标对、16选定字段输入事件、8观察及330个BMP字形矩形。原engine0但supervisor1/overall_success=false不改；仅单独精确历史只读reader0接受完整证据，未重跑engine。与旧3/16/3分列，不扩为NEW Fuhu UI、OS输入、GPU像素、所有Unicode或Main/Auth/Store。
- 下述各项便携恢复配方均未执行；空CI状态/零Actions不是CI通过。原Map168/170/25分层、11046L1 ProgressStage/UiSpecial未知与主链未测边界保持。未正式发布的后续结果不纳入本段。

- [NEW Fuhu等待说明组件QA](qa/mobile-fuhu-waiting-gameui-20261112/README.md)随07dc07bd发布46新增、0生产：真实3组/12CHECK、1次灰点击、9个受控投影8显1藏、6公开事件及4hover证明。新Probe与复用Bootstrap分列；source-a2首次native六CHECK后失败保留。显式重新hover不证明静止指针自动恢复；受控ready/learned/阶段/RootChant输入不是实际Tick197或服务器推进，不含Main/Auth/Store/K页/OS输入。原始3源仅checksum、16生成源embedded口径不变。
- [ExplorerStop待确认提示QA](qa/explorer-stop-pending-20261112.md)随52233f91发布1生产Stop partial修改及18新增：仅ExplorerStopProfile的本地pending提示及退休恢复；实际11检查为9受控逻辑/生命周期及2默认主题局部宽度。权限、发送、ACK行为未改，非真实Main/ACK/断线/服务端流程或完整生产主题字形遮挡验证。完整Client restore_exit=0、build_exit=0、warnings=0、errors=0；原guard/outer失败保留，精确只读后继核4PE/PDB、388登记及6Stop方法PDB接受；Client runtime未执行。窄compile原outer1亦保留，不使用已撤回普通移动early-return方案。


### 已发布后续：取消传送受控回归与 NPC 读取超时提示（核至 a22d00ec）

- `94030fd7 → 52ef80dd → a22d00ec`：先发布13新增 tests/QA、0生产，再发布NPC两生产文件（1修改Main、1新增helper）及18其它新增；以下仅追加新证据，不改写历史截点。
- [取消传送受控CPU QA](qa/portal-cancel-controlled-20261112.md)：真实TickPortalTravel与Escape取消body切片、真实Shared DTO，6 CHECK/PASS及csc/CPU/guard/outer均0、编译日志空。sender/contact/health/position completion是受控输入，不是实际键盘路由、ACK/网络或Main/Auth/Store。清场中间2空扫描pending记录保留，最终独立3扫/原身份消失/flock另有证据。
- [NPC读取超时提示及兼容说明](../tests/NpcReadTimeoutNotice/README.md)：实际18 CHECK/PASS含2个selector-only及1个计数；真实catalog/JSON/State接纳菜单、受控时钟的严格30000/30001ms边界通过。周期入口Main接线+helper只改NEW提示，Close、严格>30秒与权限协议不变。原CLI的1个CS2023警告保留，未为消警告重跑；完整Client另有restore_exit=0、build_exit=0、warnings=0、errors=0，1865输入/1532源+2480生成/4PE-PDB/388登记，Client runtime未执行。
- NPC新增当前切片兼容检查确认portal两body及Escape条件逐字不变，仅offset+51；旧Portal整Main历史SHA/validator不改，新检查不是重跑CPU6。两包便携配方未执行，空CI/零Actions不代表CI通过。新ReadNpc入口候选与K页面/其它未发布结果不计为本段完成；原版11046L1及主链未测边界保持。
