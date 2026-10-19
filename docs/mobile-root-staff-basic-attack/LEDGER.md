# 真锡杖 GS6 普通攻击账（161 实测终稿）

## 范围与状态

基于已封160真护手普通攻击。联合首链 Host 编译 0 警告 / 0 错误，双 TCP 自然 exit 0；111 总检查已包含 28 同 Gate 检查和 8 私有组。作者六个代码/测试叶均为首锁原字节，无运行修。真1010锡杖 GS(0,8,86)/Detail8/instance3/generation1，独立GS6/display11277能力、NEW1011角色使用原1021默认11277桥。沿现序号/pending/双seed/wholecommit，不增加K技能、目录版本或profile；GS1/2/3与13技能原定义保持。

## 原来源与区别

原GS6/L1：DamageType0、Series7、UseAR1、WeaponLimit256；原common Lua damage_life X100/PB0/PD100/PX100，COST/STATE/IMME空，无Next或子链。range144/Burst17/wait6/order2/count1；原missile1名字为棍攻击，Type0/Life2/Speed0/MoveKind0。特别是CollidRange和DamageRange都是5×5，不能套74/71的1×1。作者SOURCE_PINS.json逐字段记录原1/2/3/6与missile1/71/74来源身份；不运行原GS。

原恢复C# MobileWenshuWorld及PracticeWenshuLedger给出native>>5中心、X外/Y内遍历、各轴[-2,+2]共25格。本批复用这个矩形形状，但明确NEW仅检查本次已选的一个current-known目标，不枚举actors、不选择其他目标、不增加selection RNG、不冒全范围群伤。仍要求同loaded region与准确target UID/creation/epoch，原Host的源空间/world/current health lease保持。

独立 StaffBasicAttackMissileSource.Allocation(6,1)给prototype1/W5H5。原wait6/order2/Life2相同，经已有具名NEW speed100/lifeModifier0/accepted-Core单visit适配，delay5/life11；每visit一状态，激活当帧不得碰撞，碰撞下一visit退役，到期无碰撞正常0impact/0抽样，不伪miss176。正常或取消cold均不重发。

原11277阶段0/500/433，原动作尾933.3334ms而serialized包络1000ms；NEWstop与频率1000ms。原range144经现NEW32空间适配给外层4.5m，与上述真实current target矩形判定分离，不保证距离内一定命中。

## 物攻、冻结及兼容

从实际1010读取seed/time/packed pairs/series/durability，使用已还原RebuildOrdinaryWeapon(StaffTemplate)验证。模板物理13..27、魔法22..44只供真实质量重建，不能当最终端点。实际物攻为当前NEW五基值10的物攻5加重建物理对，kind5/Type0采样；不是伏虎Type1或其Z90。

named ResolveOrdinaryStaff封闭source6/Detail8/instance3，其余已有source2仍Detail0/instance2，其余刀物攻仍Detail3/instance1。原Type0抽样顺序：actor物攻、两P0覆盖、raw物理武器、X100因子、critical。自然hit为5概率/2外抽，hitroll miss为1概率/0外抽，实际seed/端点/样本/definition digest全部在accepted与impact/cold核。沿原NEW测试命中120/dodge0且95cap、fixed4/percent3/penetration10、Series7索引0/0等，不宣称原完整平衡。

0MP/0Gas仍有一次接受receipt、独立频率、防重、pending互斥和owner revisions。历史snapshot在后续合法换装备后仍可核，但不能改变source instance/seed/time/质量对。新接受仅真1010，1001/1005/空槽均拒。原1/2/3 recipe及值、旧source74/71代码体不修改。

## 有界验证计划

沿原MobileBladeCooldown双TCP项目，2次接受/0MPGas：当前错误装备拒11277→真实换1010→正常一次→sameoperation重放→第二接受后Leave于源激活前→真实同save冷开。自然hit/miss照实，不增加真实击杀/重生矩阵。

helper8使用Gate内不可变快照：实际两零成本账与冷核；真实quality投影/换装拒绝/重放；25格X外Y内完整顺序、各±2包含/±3排除/跨region拒、delay5/life11和无碰撞正常0抽样；实际StageImpact私有角点(+2,-2)、重复碰撞/退役拒；hit/miss及旧GS1/2/3/24独立对照；identity/时钟/digest篡改；取消cold；普通事件revision与后续Gas消耗/显式补给穿插。私有几何/抽样不计真实TCP证据。
## 161 联合 first 实测（2026-10-19）

证据根为 `mobile-root-staff-basic-attack-host/validation/first`。真实递归求值 69 项目 / 1331 输入；36 联合候选、13 运行输入、3 外部配置、44 前置、25 外部配置探针。Host build.exit=0、tcp.exit=0，POST 无差异；作者独立逐项重新读回同样零差异。111 为总数，28 同 Gate 和 8 私有组已计入，不重复加总。

- 真实 1001 装备下请求 11277 被拒，账与 RNG 不变；随后通过原 98→106/99/417 换装确认真实 1010，再发普通攻击。
- 两次 accepted，均 0 MP / 0 Gas。正常一根 source6 / display11277：source1 Core 1270 dispatch→1275 activate→1276 collision→1277 retire；激活当帧无碰撞，碰撞后下一 visit 退役。正常占用 1044ms，实际原生176先于195；两客户端公共 v7 双 creation 见证与176字节一致，旁观者私态保持。
- 实际锡杖 instance3 / generation1 / Detail8，seed3192742291、creationTime1792448861。physicalPacked1835019 重建物理11..28，当前角色投影16..33；magicPacked2555926 重建22..39，投影32..49。完整原seed/time快照冻结并冷核，不使用模板固定端点。
- 实际物攻样本28、武器样本27、X100 raw28，概率5抽 / 外部2抽。概率seed1076377322→1151599539；外部seed2521242438→1264472680。自然 hit，伤25，目标1440→1415。本轮没有真实 miss、击杀或重生。
- 同 operation 重放不新增阶段、扣费或抽样。第二根在68ms真实 Leave，source dispatch1289后尚未激活即 cancelled/accepted_departure，没有 impact 或新抽样。两根 MP103→103；Gas10 / revision1不变。
- 真 Host 关闭后同 save 冷启动、重新协商并登录，保留两账、频率截止、双 RNG、当前1010及Gas10，没有旧导弹/阶段/伤害重放。
- 实际碰撞为已选目标位于矩形中心；25格完整 X外/Y内顺序、全部±2包含、±3及跨region排除、私有角点(+2,-2)一次结算、无碰撞正常0impact/0抽样与合成 miss 都仅属于 8 个不可变私有组。没有用这些私有断言宣称真实多目标或范围伤害。

首链无生产或作者 helper 运行修。Host 在编译前仅具名修正过 Program 的旧来源诊断文字，历史首稿保留；客户端验证由其独立收据记录，本账文档不代替客户端渲染验收。

## 实测身份

- 原作者7清单：SHA256 `4a9ceb8bedab1685aac8763e7cea2ad61caeecd3e76be9c9abe64667cf1893c5`。
- 原来源pins：SHA256 `0e8de1d452cdfcc106ba75e574f4794d487afef6e5082322671fbc27c3467101`。
- Host实际输入锁：SHA256 `b1ce0dec581ad7fc538cc210a48c1e83f6ed063763928eb9c4c8b026b403b00a`。
- Host POST：SHA256 `0b22669c38d7269abcd9323102c9ed43629be3db8bc5a8ede1d17f50d850536d`。
- 作者独立读回：SHA256 `7705e73f0e8b25b955fbaf34637ec77f4253485591879c7c1ab03928f8070cb2`。
- Host build.log：SHA256 `305d697e155438cca6262e202ff67dcb2d3e04e751b72696811ae48cec7bcffc`。
- Host tcp.log：SHA256 `324b0d3ca4a081d132701eb6e203befc0b1d55957c243af77140445c4494801d`。

最终交付仅此 LEDGER 文档后像；原受测 overlay 文档与其余六叶保留，不修改活动 checkout。
