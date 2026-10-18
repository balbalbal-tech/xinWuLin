# 无常 28 / Next1910 原配置只读与主根 typed factor

本批只读取固定官方 GS 原 Lua，经现 Lua5.5 私有桥调用原 GetSkillLevelData。未接当前可玩技能，不运行旧GS程序、damage dispatch、击退或后继。新入口仅两原ID、L1；旧 Tumo/Wubu/24/27/25 入口逐字保留。

## 来源与边界
- GS28 → mobile11041 无常刀法；原 Lua 文件名无常棍法保持。原MP6、主damage_life X140/PB20/PX100，原Series7/DamageType0/Weapon8。
- 28精确7条：BASE概率0/子factor0，COST6，MISSLE vanish1/interval-1，damage_life和damage_knockback Z1。后者只记数据。
- 原Next1910/wait11独立于SubSkill168概率。1910原Lua精确2条damage_life X140（PB默认0）与damage_knockback Z1，空COST保null，不当MP0或可施放记录。验证器只核源，不提供1910因子执行入口。
- 原UseAR0/TargetType1、range96、cooldown144、missile58/wait12、child168均如实记录。未推时间/距离单位。若后继沿当前单目标命中政策须明确NEW，不能称恢复原全技能。
- 当前可见64/215通用移动解码不是damage_knockback生产链；现FiniteOrdinaryDeath非零knockback拒门不变。没有把Z1解释为一米、一格或一帧。

## 主根算术适配
WuchangRootFactor只接受28/L1精确7条及15因素。调用者必须提供Known真实攻击值、武器值和有效等级差；未知退出。复用现TrainingArithmetic.Factor/Probability及原整数截断。例如已知attack25/51得到raw35/71，不是固定140。此处不抽样、不扣MP、不改HP；后继真刀Type0抽样、双seed和事务需独立接入。

## 实际有限验证
2026-10-18：独立tiny首次自然完成。实际MSBuild求值1项目、16个source/project输入；首build 0错误/0警告，2.53秒，exit0。原16项27/25断言原样保留，追加8组28/1910边界，合计24项真实运行全部通过，pure exit0。

私有Lua桥实读28七条和1910两条，1910无成本保持null；Known攻击25/51得到raw35/71。已验未知输入、原15项/成本/全部数据行篡改、两个原脚本及helper字节身份、技能/等级域隔离及可重复只读结果。没有运行damage/击退/Next/任何HP写，也没有抽RNG或消耗MP。

实际16输入、8候选、native与外部配置共28项后核零漂移，生产/测试零运行修订。原受测README和首次日志保持不动；最终仅此doc后像供整合者封存。BUILD_INPUTS SHA256 42f3cad8e90ff6f1ae01cb949066530a259003c424e240dd0033e3496da6343e；日志与完整逐输入收据在作者FINAL_VALIDATION_RECEIPT。

两个原Lua为本批源payload，不需新增显示资源；本次没有Host/TCP/Godot测试。所有原脚本字节/OID/SHA在SOURCE_PINS，不能把服务端规则来源校验与已移除的客户端外观摘要闸混同。
