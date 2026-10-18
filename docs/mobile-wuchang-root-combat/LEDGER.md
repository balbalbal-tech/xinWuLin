# 无常 GS28 / mobile11041 单主根试验账与物攻适配

本批已完成一条有限真实链。源只读127的24项、命名MP6模块128的32项和本live实测分别计数；本页记录本账受测后像。

## 精确原数据与 NEW 差异
- 原28/L1 MP6、damage_life X140/PB20/PX100、Series7/DamageType0/WeaponLimit8；原无常棍法.lua的中文文件名保持。真戒刀来源(0,3,53)，原实例值沿现receipt，不用旧type1001展示物品替代。
- 原UseAR0、TargetType1与此测试knownEnemy单目标/现有效95%命中抽样不同。本批明确使用NEW试验规则；不称原单体准入、原必中/原命中机制恢复。五属性10、hit100/dodge0、等级差0、defense4/3/penetration10与Series7表NEW索引0/0均沿已注明测试来源。
- 原X140按真实Type0 Project/Sample的当前戒刀/角色投影计算，整数截断；不是固定140伤害。采样顺序仍命中roll→实际actor攻击→两个P0概率override→真实武器贡献→factor概率→settlement/critical。
- 原damage_knockback Z1只保来源不执行；独立Next1910/wait11自身仍有X140与Z1，不能由Sub168概率0消去。本live仅28一次主根，不发第二伤害，不执行1910/168/missile58。range96/cooldown144/wait11/12单位未知，不换算。
- 阶段0/600/266与NEW正常197≥1000ms同服务器目录合同。原Ready700ms、空scale字段、动画末键0.86666673s/serialized1s与serverstop分别记录；服务端197不是渲染进度证明。

## 存档/事务
- 现菜单23–25/cap/runtime保持，目录7；单目标world/cast/RNG v15，Field v16，Endurance v17；22演示仍两项。
- 旧3–14 marker按对应完整精确hash识别，Open先抛具名blade_root_catalog7_requires_new_fresh_save。不能让新增All名单悄改旧hash成泛损坏，也不迁移旧刀/账户/账。
- CATALOG6_HASH_PROOF离线从126原五recipe与wrapper计算三个旧hash，并对等真实封魔cold v14；helper内固化期望核验。旧五definition值不变，新增28有自身规则digest。
- StageAccept/Impact API与单ledger不变。接收时冻结真刀身份/投影与全部source/display/level/cost/config；MP按descriptor6与实际before/after；wholecommit、healthlease、目标UID/epoch/creation/healthpolicy均沿原路径。
- 新封闭28 spec加入现共享物攻体，原24/27/25体剥离新增分支后逐字相同。原2359/2360不持PhysicalAttack。
- 冷核重演双seed/抽样计数/每个trace字段以验证账；没有重新发176或改活体HP。完成账允许以后合法卸刀，源实例不能伪换。

## 约定有限链
统一tests/MobileWuchangRootCombat一次fresh混合链：28自然非致死至少两次、旧五各一次accepted，余MP1根自然致死/540新creation/冷账，最多40accepted。命中、未命中均据实际记录；不补MP、不改seed、不以等待声称生效。

同一TCP嵌入8组clone：v17真实六根roundtrip/单刀；来源投影篡改；X140和双seed重演；seed/计数篡改；各cost与world digest；旧3–14精确提示；私有clone miss与旧物攻体复验；合法卸装/重复impact拒绝。合成miss不冒实际live miss覆盖。上述8组已嵌入下列实际TCP172；没有另开运行矩阵。

## 实际联合结果（2026-10-18）
- Host首次自然build0/0，26.54秒；TCP首次172项自然exit0，其中本账8组clone全部通过。实际69项目、1265个source/project输入；联合41叶、13运行依赖、3存在外部配置及25探针逐SHA后核无漂移。本账4生产/1helper运行零修。
- 12个正常根全部实际hit，11次非致死、1次自然致死。本轮没有观察到真实miss；helper的私有clone miss另列，不冒live覆盖。
- 两个28非致死：sample attack29 / weapon28 / raw40 → damage36，HP1440→1404，MP100→94；attack30 / weapon21 / raw42 → damage38，HP1404→1366，MP94→88。两次均外抽2/概率抽5，按X140实际截断，不是固定140伤害。
- 原五项各accepted且本轮均hit：2359首次191、2360为153、24为55、27为56、25为65；随后既有MP1根自然收尾，最后83→0。仍依据实际source逐帧HP写观察，期间回血与回蓝不与每次接受时成本/impact混算。
- 真实176/85、正常197、171、source540与83→新82 full1440已过；两次28 request→197实际1039.7275 / 1010.9129ms≥NEW1000，只证明服务端可观察下界，不证明客户端逐帧渲染。
- cold v17保一刀/12账/双RNG精确：概率抽46、外抽10、RNG revision13。冷重登不发历史176/阶段，也不把历史伤害再作用于新NPC。
- 本次同窗shared shape纯151自然0独立记账。客户端渲染/Godot/UI结果由其作者收据记录，本页不代称。
- 首链日志：mobile-wuchang-root-host/validation/first/{build,tcp}.log及对应exit。原候选和受测文档保持，最终仅本LEDGER后像交整合；FINAL_VALIDATION_RECEIPT含实际输入锁及逐文件证据。
