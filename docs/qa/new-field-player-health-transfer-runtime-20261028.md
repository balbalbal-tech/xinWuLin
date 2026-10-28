# NEW V4 配置地图：会话生命跨图验收

当前功能不是原 GS 伤害/AI/跨图生命恢复。继续使用同一 V4 mode/profile；显式玩家生命能力需双端 true。默认关闭。使用新人物/新目录，不迁移或删除已有存档。

## 实际程序集与小组件

- Host765：`c553037e…`，Shared202：`a1345390…`，Client：`6fcdc00d…`；root 完整编译通过，本文不把编译当运行。
- Shared source组件222项、Client真实a134 held-state118项、Host真实a134/Coref378/Store774a/native177项；Host小组件的时钟/owner移动/roster回调受控，不称真实socket ACK。
- 原型伤害表严格覆盖选定bundle所有可攻击prototype/model；发布三图示例15组默认10。范围/CD仍源policy单一权威，静态无攻击木桩不配置接触伤害。

## 实际 raw TCP / Host（已完成）

`field-v4-player-health-transfer-tcp-r2-20261028/run-once/result.json`：27唯一检查、82.546秒、9,625,600B峰值、7个Host exit0、983外部输入及冻结准备件postpins不变，无monitor故障。不是actual Client或Main/terrain/GPU验收。

- 双端 capability null/false、缺healthmode、member代bundle、坏token和Generic混用均拒。
- 真实map93普通攻击与接触后90HP；经真实导游93→9→39→93，三次证明均保持90HP/life1/revision2。
- 三图完整55/181/254来源与2/6/8片闭包；实际目标末ACK延后时无提前生命证明。迟到旧NPC只读/ManualRead/Poll有限丢弃，旧攻击/旧poll在新图不能执行或回血。
- 再去39自然受伤至死亡；专属Travel-dead拒绝及真实State后，显式本图deathNonce复活，完整254健康与末ACK、同图安全入口及正证明后life2/100HP。随后第5次转交回93，序列不因复活重置。
- 一条主连接17个玩家生命事件：1 Snapshot、10 ContactDamage、5 Transferred、1 Revived；56 roster/56 ACK、46 monster-health页、7次完整入场。事件数不是不同功能数。
- 同一fresh根13次commit、9个map mutation；只有预期map93实体100035706和map39实体100027154各一次Damage25。全部source identity/各图policy/subset/global ordered combatTransactions逐字验证；无XP/物品收益或durable玩家HP账。
- 六个独立fresh根的非法Open/Confirm/current/future/foreignField/wrongACK导致该连接失败关闭，无操作/奖励或正健康证明。

## 实际 Main、原地形和真实指针（已完成）

本轮固定使用 Client `6fcdc00d3ae299d6e166d80a52ba9ed471eba58dccfe8af677f397c33489e9c9`、Shared `a1345390b5c04556da8fc4e6d133f06fba71cc6d143359162990e77d00b65385`、Host `c553037ebf1043fad4756b435bc7431958df8ad728c46ab95208228f194786cf`。不自动覆盖后续源码变更。

`field-v4-player-health-transfer-main-preparation-r2-20261028/run-once/runner-result.json`：**162 个唯一 Main 检查 + 9 个唯一外层检查通过**，34.075秒；Host/engine均exit0，无原生日志错误或observer故障。独审 `field-v4-player-health-transfer-main-review-r2-20261028/receipt.json` 核对原始162行、精确预期集合、6,160个唯一文件pin、118个运行程序集、1,225个生产Client源、1,758个原资源硬链和4个独立应用DLL副本。

这里没有反射执行移动/攻击/传送/复活，没有注入HP、位置、pose字段或ACK。夹具使用真实Main视口地面、当前蒙皮模型拾取、M界面导游按钮和可见复活按钮。服务器来源坐标未改。

### 分开的三个阶段

1. **正常UI跨图与保血。** 93→9保持100HP；map9真实地面接近与一次实际玩家攻击后，收到自然接触伤害至75HP，再9→39保持75HP/life1/revision2。最后复活后的39→93仍保持受伤后的75HP/life2/revision2。三次成功转交的Sequence严格为1、2、3，没有因复活归零。
2. **明确的在途死亡负例。** map39自然伤害至50、25HP后，真实UI发出第三个Travel请求。观察代理保留该帧约225ms，严格保持后续C→S顺序，不旁路Poll；实际服务器50ms运行循环继续产生自然伤害至0。随后原字节Travel转发，收到专属 `configured_world_travel_player_dead` 和后续同图State。Main仍在39、死亡且不可行动，只能显式点本图复活。实际正 `Revived`、完整254怪物健康和目的末roster ACK后才恢复life2/100HP；随后再次自然受伤75才返回93。
3. **主链之后的旧帧负例。** 仅在上述主链证明写出后，重放一条先前真实map9攻击cue的63040帧，完整8,281B原字节、一次、零字段改写；原帧与重放摘要同为 `0d8f4cb9333a23699aecfa9277b9cad9db2d1f94ef1b29060323f4652f07e40d`。当前93的HP、scope和pose/cue归属不变。不能由此声称覆盖任意乱序或所有旧分片重放。

测试专用配置把已验证的15组原型接触伤害设为25，仅为在有限时间内自然到达死亡边界；**发布资源仍默认10**。玩家攻击实际造成的怪物Damage25是另一个现有NEW规则，不能与玩家接触扣血混为一项。实际一连接有3次地面Move、3次已提交玩家Attack、4次Travel请求（3成功、1死亡拒绝）和1次Revive。

5次真实末roster帧、4次正转交/复活证明各受控延后200ms；9个窗口均观察到当前Main行动门关闭，证明仍需真实末ACK、完整健康和正生命证明。正常转发内容不改，但时序经过这些记录过的延迟，**不是直连或完全透明时序测试**。本轮没有另称覆盖所有Manual后台Read交错。

### 同一根、原生模型与停步观测

- 新建存档同一root共12个commit，三图map hash链闭合。只有map9实体100020882的一次及map39实体100027154的两次Damage25；无任务奖励、XP或物品改变。玩家HP仍是当前连接会话状态，不另建持久XP/HP账，也不承诺重连保血。
- 初始93与返回93均实际核55个怪物（原型2006/2007/2008/2009分别1/13/11/30），保持source identity/native body、当前拥有的骨骼/道具及完整实际pose对应。50个NPC不算入55。只证明真实SceneTree/CPU所有权和位置，不证明GPU画面或全怪物自然追击。
- 三次真实移动的首次原idle clip观测分别在权威终点后99.178ms/11帧、105.508ms/10帧、200.974ms/23帧；随后以3个不同自然ProcessFrame确认非移动、render已追上和原idle clip。没有Stop/Advance或强制状态；不是零延迟，也不据headless帧数推断Windows FPS，且该指标不保证所有技能/训练计时都为零。
- 另按实际 SceneTree 的 rendered XZ 距目的点来定义“画面角色到点”：距≤0.08（与≤0.05取到同一采样）至首次原idle为17.649 / 19.656 / 20.086ms，均2个自然ProcessFrame；距≤0.01（与≤0.001同采样）为6.101 / 7.872 / 12.420ms，均1帧。因此上项authority终点→idle的99–201ms不能表述为“画面已经到点仍跑这么久”。来源是 `field-v4-player-health-transfer-main-native-arrival-postreview-r1-20261028/receipt.json` 的真实场景树采样，不是GPU/Windows/FPS证明。
- 峰值私有分配29,356,032B（预算64MiB）；Host/engine RSS峰值1,313,128,448 / 1,917,763,584B（各预算2GiB），合计峰值2,697,056,256B（预算4GiB）。465次独立采样，最大间隔102.0ms，观察线程正常结束；无ptrace或process RLIMIT_FSIZE。

### 保留的失败与限制

旧r1实际53项后，原地形移动和hero自然idle已过，但第一次怪物点击被当前pose准入拒绝、未发送Attack。wire持续新Poll/完整帧，旧revision Poll待500ms超时形成已知短缺口；缺少原点击绝对时间，因此只能说与该窗口相符，不能倒推精确时刻。r2仅在首次按下前只读核当前scope/life/revision/完整pose时间戳（≤250ms余量，生产门限仍500ms），按下后不重试已发Attack；三次实际按下的pose age为149.265、186.598、126.174ms。产品源码没有为此放宽守卫。旧r1及早期方法体失败记录保留，不回标通过。

上述测试未覆盖Windows/OS鼠标、GPU效果、原GS公式/AI，或自然NPC approach正pending时传送；不做旧存档兼容或迁移验收。当前已发布默认开关、普通泉州出生与已有角色数据不因夹具改动。

## 当前时间语义与入口范围

当前发布配置仍明确采用 NEW 即时接触扣血；cue 中的 windup/recovery 是展示时序，不表示服务器延后命中。后续独立 windup-impact 实验不在本批源码和验收中。Windows/PowerShell 未运行，现有启动脚本仅16项静态检查；默认关闭，需显式配置及双端能力协商。
