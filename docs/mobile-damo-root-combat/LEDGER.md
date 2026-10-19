# 达摩 GS31 / mobile11038 第一主根试验账

本批已完成一条有限真实链。源130只读32项、命名MP14模块131与本live实测分别计数；本页仅记录本账受测结果。

## 原数据和测试政策
- 原31/L1 MP14、damage_life X120/PB20/PX100，GS SkillType1/DamageType0/Series7。真实戒刀GS(0,3,53)/Detail3与原WeaponLimit40在既有NEW位规则40&(1<<3)=8下相容；仅当前唯一真实receipt刀，不借旧展示type1001，不宣称原门派/新手/学技或native全资格恢复，不开放另一武器位。
- 原mobile weaponMask80是不同编码域，不把它和GS40直接等同。主根Type0投影/攻击抽样依真实实例值和现NEW五属性10等测试输入，非固定120伤害。source-player Project/Sample、两个P0 override、原武器贡献、因子概率及settlement沿旧已证体。
- 本测试仍是knownEnemy单目标/有效95%命中，NEW五属性10、Hit100/Dodge0/等级差0、防御4/3/穿透10、Series7表NEW索引0/0与既有policy一致。当前未知原范围/冷却单位不换算；原range200/cooldown108单独保来源。
- 31原根只有成本和damage_life两行，未提供子概率。独立Next172/wait18含5BASE、X140及15%眩晕，173/174概率0不能消除Next172。仅读取来源，不执行172、多段、眩晕、173/174、missile59或范围效果。
- 原mobile阶段[0,466,400,433]，descriptor仍Chant0/Channel466/Cast400；NEW正常197≥1301ms覆盖原末键1.3000001s。原Ready1300/.8和serializedStop1s分列；服务器时钟不等于客户端渲染验收。可见层按客户端独立原资源证明，未知Go不拼造，Hit原空。

## 账和兼容
- 沿现23–25入口/cap/runtime，目录8；single18/Field19/Endurance20的world/cast/RNG版本严格一致；22两项无伤害演示不变。
- 旧3–17精确完整marker/hash先识别并提示blade_root_catalog8_requires_new_fresh_save，不迁旧档、不自动删档。CATALOG7_HASH_PROOF从129六recipe及原wrapper离线计算旧15/16/17，和实际无常cold17逐值对等。
- 原六definition recipe与值保持；新31自有source/cost/config identity。四物攻旧源24/27/25/28的整个算术叶剥离新增31分支后逐字相同，抽样顺序/RNG/概率/防御体未修改。
- accepted冻结真实刀与攻击投影、source/display/L1/cost14/config；MP依真实before/after和descriptor，healthlease/wholecommit/targetUID+epoch+creation+healthpolicy及单库存账沿现API。cold严格重验双seed/计数/trace，不重新发176或回放活体伤害。

## 有限验证计划
同一tests/MobileDamoRootCombat fresh链：31自然非致死至少两次，旧六每项一次accepted，余MP1根自然致死/540新creation/冷账，总40accepted上限。原MP100，不注入MP、不改seed、不靠回蓝保证预算。两31消耗28，旧六1+1+2+5+3+6=18，共46；若总量跑满40且31尝试n次，上界52+13n，n=2/3分别78/91，n≥4可能不足，须按实际MP停止或明确报告，不把40当必发次数。

同链8组private clone：v20七源与单刀roundtrip、真实来源篡改、X120/双seed回放、seed/计数篡改、七种cost/world digest、旧3–17具名新档提示、合成miss与旧四物攻回放、完成账卸刀/重复impact拒绝。合成miss与实际live结果分列。上述8组已计入下列实际TCP；没有另开运行矩阵。


## 实际联合结果（2026-10-18）
- Host首次自然build0/0，28.04秒；TCP首次182项自然exit0，含本账8组private clone。实际69项目/1269输入、联合41叶、13运行依赖、25外部探针后核零漂移。本账4生产/1helper运行零修。
- 13个正常根，12个实际hit、1个实际miss、11次非致死、1次自然死亡及540重生。
- 第1次31：hit，sampleAttack=25 / weapon=30 / raw=30，damage=27，HP1440→1413，MP100→86；概率抽5、外抽2。按原X120实际抽样，不是固定120伤害。
- 第2次31：hit，sampleAttack=42 / weapon=31 / raw=50，damage=46，HP1413→1367，MP86→72；概率抽5、外抽2。按原X120实际抽样，不是固定120伤害。
- 31自身本轮两次均hit，未观测真实31 miss；其private clone miss独立记。原六项均实际accepted；其逐源hit/miss及成本见FINAL_VALIDATION_RECEIPT。本轮真实miss：source27/miss、概率抽1、外抽0。
- 本次无常11041 impactFrame793提交HP869，实际idleFrame801/PC0x5bc94f写869→870，当前85随真实870；逐Completed回放闭合，不给数值误差容忍。最后Tumo106→0。
- 每次MP按accepted前后值严格扣原成本；实际source逐帧HP写与其后回血独立核，不把197时血量硬等历史impact。测试预算门在Gate内读取活handle的真实NewMobileMetricSnapshot.Resources.Mp，预算不足即停，无补MP/强制种子。
- 真实176/85、正常197、171、source540、83→新82 full1440和冷重登已过。31 request→197实际1331.7487 / 1318.7191ms，均≥NEW1301；这是服务器可观察下界，不是客户端逐帧渲染声明。
- cold v20保单刀/13账/双RNG精确，概率抽47、外抽10、RNG revision14；冷读不发历史176/阶段，也不重新作用历史NPC伤害。
- 编前Host预算fixture首稿与revision2存在类型访问错误，均未SDK；最终revision3通过真实snapshot读取，静审历史保留。该修不涉及本账7或生产算术。
- 同窗shared shape纯173自然0独立记账；客户端/Godot/actor/UI结果按各作者收据分别记账。本页不代称GUI或Next172、多段、眩晕、未知Go/Hit恢复。
- 原日志 mobile-damo-root-host/validation/first/{build,tcp}.log及exit、BUILD_INPUTS/POST_READBACK已固定；原受测文档不改，最终仅本LEDGER后像交整合。
