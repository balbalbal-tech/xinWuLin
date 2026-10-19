# 达摩31→172：一次额外伤害试验账

本新增链已首Host编译0错误/0警告及真实TCP68自然exit0。其8组private clone计入68；独立shape191另列，未混作TCP。账4生产与helper零运行修。

## 原来源与明确NEW边界
- 原31/L1 MP14、X120；独立Next172/wait18。原172/L1完整5BASE＋damage_life X140/PB20/PD100/PX100＋15%眩晕，共7记录，cost缺失保null。172不是独立免费可施放技能；不因为173/174子概率0就忽略Next172。
- GS172实际Type1/DamageType0/Series7/UseAR1/TargetType2/WeaponLimit40/ValidObject456。复用当前真戒刀唯一实例、已接受31的攻击投影，NEW同knownEnemy/UID+epoch+creation、95%命中和既有测试防御/Series7索引0,0；不是完整原目标/范围/学技恢复。
- 新增仅172 damage_life。原眩晕15%、173/174、missile59及范围行为保持未执行。第2次重新使用已证Type0 Project/Sample抽样体，两个RNG继续同owner顺序，X140参与公式而非固定140伤害。
- 原wait18没有已证明单位。此功能明示NEW首impact提交后18个实际accepted Core帧才准第二次，Core拒绝/轮询不计。原NPC完成Frame仍独立用于当前HP源写入观察；新增AcceptedCoreFrame记录每次实际执行计数。

## 事务、生命周期与版本
- 现runtime/cap/菜单不加框架。catalog9，single21/Field22/Endurance23；原22两项无伤害演示不变。旧18/19/20按原132 LegacyDamo recipe完整hash识别，给blade_root_catalog9_requires_new_fresh_save；3–17保持精确旧识别，无迁移。
- 接受仍一次MP14/一个cast serial与instance，一把刀的单ledger。父source31/display11038/config digest冻结；descriptor中的exact172/L1/Core18计划与source172第二trace互相约束。
- RootImpact保首，FollowupImpact唯一第二。首记录FirstImpactAcceptedCoreFrame与due=+18；两impact各存真实HP/healthRevision/sourceFrame/acceptedCoreFrame/双RNG。首致死必须显式first-impact-lethal skip，无第二次尸体伤害；首非致死不能伪skip。
- 两次分别新healthlease＋wholecommit，失败不发布HP或RNG；第二次只同UID/epoch/creation、活体当前HP。两次HP不强制相邻相等，原source idle回血仍可能发生。首miss无HP写，healthRevision可以不递增；首真实damage后第二revision必须递增。
- 正常完成要求两impact或首致死skip。离场/冷开取消保已发生的首/第二，不重新执行伤害；冷读只确定性核双seed/总抽数/顺序/字段，不发送176或重新扣MP。

## 有限计划
一个tests/MobileDamoNext链：最多3次达摩取得真实Ordinal2 hit，另一次首impact后CharacterLeave且due前取消；最多56MP，不补MP、不改seed、不重全40/540矩阵。每次真实176/witness按Ordinal关联。
同链8组private clone：v23单刀/MP14/冷读、172X140双RNG、due-1拒绝与exactdue提交、不同creation/重复、篡改source/seed/frame、真实leave与冷取消、合成首致死skip、132旧三hash新档提示和合成172miss。合成边界不得冒本轮自然结果。以下实际结果分列，不把计划的最大尝试数当已运行次数。

## 实际有限结果
- 实际69项目/1273输入、联合44叶、13运行输入、3外部build输入、43既有prerequisite及25配置探针全部重新逐SHA同；本7逐叶同冻结候选。首Host build0/0，27.03s；TCP68自然0含8clone，独立shape191首0。
- 只1次正常达摩：MP100→86，首31 sampleAttack37/raw44/真实伤40，HP1440→1400，acceptedCore648；第二172 sampleAttack32/raw44/真实伤40，HP1400→1360，due666且实际Core666，恰18个实际accepted帧。两次分别新的health revision1/2与真实witness Ordinal1/2→176。
- 第2次达摩MP86→72，首伤40后真实CharacterLeave。首Core679、due697；离场发生在due前，账cancelled/accepted_departure，已发生首HP1360→1320保留，过due未发第二176、未改账。
- 真实共3impact均hit，每次概率5抽/外部2抽；冷账合计概率15/外部6、RNG revision4，cast revision8。当前没有自然miss、首致死或重生链；172miss和首致死skip仅private clone精确覆盖。clone还验early due、exact due、跨creation/重复、篡改、旧132完整hash新档提示与冷取消。
- 冷重登一刀/双seed/已提交首与第二账精确保留；真实82新目标HP1440，无历史188/193/194/195/197/176重放。本轮source帧观察无非零回血写，仍保原精确观察机制。
- 证据：/workspace/shared/mobile-damo-next-host/validation/first/{BUILD_INPUTS.json,build.log,build.exit,tcp.log,tcp.exit,POST_READBACK.json}；本路FINAL_READBACK.json逐输入复核。没有新增SDK矩阵或额外游戏源执行。
