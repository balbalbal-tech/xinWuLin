# 封魔25/L1原配置与typed主根因素

状态：原source-only小链已真实通过。固定前序为燃木121；本批未接入live目录。

## 原来源与有限范围

- 原GS25显示“封魔刀法”，mobile11040同名；原GS文件仍名“封魔棍法.lua”，原icon30033/key feng_mo_gun_fa。文件名差异没有被改写成另一技能。
- 固定GS提交5988037fa7f800370581c30c23d3b12a37655a9c，原script/skill/少林俗家/封魔棍法.lua，1357B，Git blob45ce0442f2a58da2cd6d231650eecb540b65e2bb，SHA20c032d633f9c00f843bc8f60a9f09c0a6fd3290b207b7874975631b3e64920e。连接器UTF-8显示文本按GB18030恢复后，逐Git blob原身份验证。
- 原L1：MP3，子技能概率0、子factor0；damage_life X180/PB20/PX100；damage_add_enmity_p Z100；missle_vanish_after_collide=1、missle_damage_interval=-1。合计七条配置记录。
- 原表Series7、DamageType0、WeaponLimit8、UseAR1、TargetType2、range144、cooldown36、missile57/wait12、child162，均只记录来源。range/cooldown/wait不推单位。此源批不执行Series分派、子弹、范围、子链或仇恨。

## 实现

在既有TumoSourceConfig加具名ReadFengmo，封闭25/L1；沿现Lua5.5私有配置桥读取原字符串。旧Tumo/Wubu/Zhanmo/Ranmu入口与桥原字节保持，server规则来源身份校验继续保留。

FengmoRootFactor要求七条记录逐值相等，包括非伤害记录，解析唯一damage_life十五项；已知attack/weapon/有效等级差才可调用现TrainingArithmetic.Factor/Probability。未知输入退出。这里的attack由调用者提供，本模块不采样、无RNG、不调用health/MP/ledger、不发176。

X180作用于真实已知输入，不能当固定180伤害；例如attack25/51仅typed raw分别45/91，实际战斗仍有抽样/结算等步骤。本批并未把封魔加入可玩目录。

## 实际有限验证

复用tests/MobileRanmuSourceConfig原项目与原八组真实27/24检查；追加八组25检查，共16。生产文件通过Compile Link直接进入小项目，新增原25.lua作为Content/None实际拷贝，原24/27/helper继续保留。实际MSBuild求值为1项目、13项源码/项目/配置输入，原native另锁。

追加检查包括七条原串与MP3、typed原截断与概率、未知输入拒绝、精确向量/成本/七行结构、子概率与missile/enmity记录完整、原script/helper篡改拒绝、25/L1入口隔离、重复私有读取/输入不可变。

2026-10-18首轮build自然exit0，0 warning/0 error，用时2.48s；原八组与新增封魔八组共16检查全部自然exit0。实际隔离Lua只读返回七条记录；未执行任何damage/enmity/missile/child/state行为。编前锁SHA955989dd2bb322f971a02547b2b994c936960faaff58d71c905996a38e2f8268，编后24项（13实际输入、7候选、native及存在的外部构建输入）逐SHA零漂移。

本批没有Host/TCP/Godot或动画/粒子验收。Ready/fmgf/GoHit实际资源闭合另由客户端只读审计，不能用旧profile存在替代当前mobile可用性。原受测README仍保留，最终说明只作为独立doc后像。
