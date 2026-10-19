# 真飞鱼手 GS2 普通攻击账（首链已验）

## 状态与前驱

作者源码基于已封157，随后158复用修与159阶段提示插批均无账源码交叉；实际联合基159，本批160。首Host编译0警告/0错误，原双TCP链自然0，110检查包含28同Gate实际检查与8组私有检查。五生产与helper均零运行修。客户端结果由其独立收据记载，本账仅声明下述Host实测。

## 原来源与明确 NEW 政策

- GS2/L1 原普通攻击 Type0、Series7、UseAR1、WeaponLimit1，common Lua damage_life X100；PB0、PD/PX100，COST/STATE/IMME 空，无 Next/子链。真实使用1005飞鱼手 GS(0,0,3)/Detail0/instance2/generation1，仍沿已标 NEW 的位资格与唯一实例规则。
- 原 skills 表 GS1 与 GS2 的60列逐一比较，仅 ID、Name、WeaponLimit 三项不同。GS2 原 range96、Burst17、missile74/wait6/count1/order2；原74 Type0/Life2/W1/H1/Speed0/MoveKind0。具体原表、Lua、missile身份和差异在作者 SOURCE_PINS.json。没有重新运行原 GS。
- 当前男1011穿1005采用11001，是具名 NEW 跨职业默认攻击桥。它不会变成原1031职业；普通攻击独立能力与定义，不加入 K13 项或修改catalog18/world48–50。
- 原mobile11001阶段0/667/400、原动作尾1.0666667秒；NEW normal197与独立频率1067ms。原range96仅经当前具名 NEW32 空间适配做外层3m接受；实际碰撞必须满足独立source74当前区域/原生32格条件。
- 原74时钟算法复用已封 BasicAttackMissileSource，独立 GS2 入口核同原74字段；NEW speed100/lifeModifier0/accepted-Core单visit适配给delay5/life11。激活当帧不能碰撞；真实碰撞后下一visit退役；无碰撞到期正常结束，0抽样且无176。正常0或1 impact，取消保存接受账，cold不补发。

## 真实物攻与冻结账

从实际1005读取 ItemSeed/CreationTime/PhysicalPacked/MagicPacked/Series/Durability，再用已还原 RebuildOrdinaryWeapon 对真实质量重建逐值核对，SourceAttack.Project(kind5)使用当前L1/route0与既有明确NEW五基值10。模板20..40不能当实际端点；投影为物攻基值5加真实重建物理对。MagicPacked仅参与同实例完整核对，不作为本入口伤害输入。

新增命名 ResolveOrdinaryGlove 封闭 source2/Detail0/instance2；其余已有物攻路径仍Detail3/instance1。使用现 Type0 source采样：actor物攻、两次P0 override、raw物理武器、X100 factor、critical。命中分支5概率抽/2外抽；hit-roll miss为1概率抽/0外抽。两seed、实际端点、样本、完整definition/config identity和目标epoch/UID/creation全部随同原cast/impact冻结与cold复算。

NEW命中输入沿Dacheng120、dodge0和原95cap；现fixed4/percent3/penetration10、Series7索引0/0、critical0等测试政策不变。不是借用罗汉Type1或固定刀端点。

0MP/0Gas仍有同owner序号、operation防重、频率、pending互斥、wholecommit与真实health lease。重放先于当前装备门；历史snapshot允许后续合法换装，但实例/seed/time/packed及其投影不得改变。空槽、1001、1010均不能新接受GS2。原GS1空槽、GS3真刀与13技能recipe/hash不变。

## 有界验证计划

原双TCP两次接受：1001当前装备raw11001拒绝→真实98换1005→GS2 normal→同operation replay→GS2接受后离开取消→同save真实冷启。自然hit/miss如实，不强RNG、不重放历史176，无额外成本。

8组私有检查使用同Gate不可变快照：真实零成本两账；真实seed/time物攻投影与换装拒绝/重放；source74早激活/同帧碰撞/异格/到期无碰撞；重复碰撞与退役；GS2命中/未命中与旧GS1/3/24/35独立；snapshot/source时钟/digest篡改；取消cold；频率、普通生命周期revision与后续Gas消耗/显式补给穿插。私有确定样本不称真实TCP miss/无碰撞。

## 首链实际结果（160）

- 实际递归求值69项目/1328输入，31联合候选、13运行输入、3外部构建输入、43原前置、25外部配置probe。Host终态POST逐项SHA/size全同。作者稍后独立复核1328实际输入、runtime/external/prerequisites/probes及本账7仍全同；唯当前C的client测试Program已出现后继后像，原Host冻结source仍同，见独立读回记录，此处不宣称当前31候选仍全部同。Host首build exit0、TCP exit0，无编译或运行修；原shape538首过由Host收据另列，不重跑。
- 真实当前1001时raw11001被拒；经原98/106/99/417换成1005，owner与observer均确认真实instance2，之后只接受两个GS2根，catalog18/K13及普通GS1/3定义保持。
- 正常根source74 Core1269 dispatch→1274 activation→1275真实同格collision→1276retire；接受到正常结束1109ms。原176实际早于195，双方公共见证及176 payload相同。此次自然hit，物攻raw38，伤34，目标1440→1406。
- 实例ItemSeed1784272414/CreationTime1792447617，PhysicalPacked2424851解19..37，实际Project物攻24..42；MagicPacked1966097解17..30，Project魔攻27..40保完整身份但不用于此击。actor物攻样本38、raw物理武器33；不存在固定25..45端点。
- 概率seed209342739→2106901712，5次；external3997114026→959479660，2次。第二根53ms真实CharacterLeave，源74尚未激活，没有impact/195/176/197；保accepted_departure与独立1067ms截止，无额外RNG。
- 两根MP都103→103，Gas10/rev1不变。MP103来自原producer的合法此前恢复，非fixture注入。sameGate28检查覆盖实际事务中资源与装备不变，observer私有账/RNG不动；sameoperation重放不产生新阶段或账。
- 真实关闭Host并以同save冷重启/登录，保两账、真实1005、冷却与双seed，未重放任何历史阶段/176。此轮未观测live miss、无碰撞、击杀、死亡或重生；相应已闭私有miss/无碰撞结果不得冒称live覆盖。
- 八组私有账检查全部通过，均输入Gate内序列化不可变快照；包含老GS1空槽、老GS3/24物攻及GS35魔攻独立对照和普通生命周期后显式Gas补给。

原始证据：`/workspace/shared/mobile-root-glove-basic-attack-host/validation/first/{BUILD_INPUTS.json,build.log,build.exit,tcp.log,tcp.exit,POST_READBACK.json}`。

输入锁SHA `fbce32c7734d132f32d93350f503fe69aceadde152e44d22d7c02080903a3c0b`；Host后核SHA `5ec4db62211c87a724ebb473f7083b04ca45885a79d84c32d1309d51a0a7f84b`；作者独立读回SHA `adf1fa2eb45ba0b16d3c9385edac7267cc1d0ccf0a69eff9c2b157aa17eedd33`。
