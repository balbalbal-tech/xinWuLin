# 燃木27/L1原配置与typed输入

本批只读GS27/mobile11037/L1原等级Lua，提取五个精确记录：子概率0、子factor0、MP5、damage_life X200及damage_add_enmity_p Z200。只执行既有隔离Lua5.5配置查询适配，没有伤害、仇恨、missile、子链、状态或世界写入入口。首个最小项目实际build为0警告/0错误（2.42s），8组配置/typed检查自然exit0。

## 与斩魔24的精确差异

- 原damageType0、WeaponLimit8、UseAR1、ValidObject456相同；这些静态值本批只记录，不冒当前准入恢复。
- 燃木Series1，斩魔Series7。将来若复用试验主根，Series须明确NEW中性试验策略，不能称沿原Series7派发。
- 燃木原UseRange300、skill_cast_interval54，斩魔分别144和18。原单位没有在本批证明，不换算米或毫秒。
- 燃木missile49/等待原值12/子166，与斩魔56/12/160不同。L1子概率/子factor为0只是本级数据；不证明子链已恢复，也不授其它等级。
- 燃木MP5、X200、enmity Z200；斩魔MP2、X180、enmity Z100。表MaxLevel7、后级插值不在本L1读取门内。
- mobile静态MP字段0不能覆盖服务端等级Lua5。原动作与Ready刀光是另一资源域；Channel声空、rmdf是missile来源，不在本批挪用。

## Reader和typed边界

ReadRanmu独立exact27/L1入口复用现PrivateReader，原Read/ReadWubu/ReadZhanmo域保持。1293B原脚本与7016B helper按服务端规则来源校验；这不是可替换客户端显示图集的运行摘要闸。原字节未改，GB18030原编码及固定Git blob已核。

RanmuRootFactor严格匹配5记录/15个damage_life参数再建立已知Attack、Weapon、EffectiveLevelDifference输入。复用TrainingArithmetic.Factor/Probability；A..F/Y/Z/M/PA为原精确零，X200/PB20/PD100/PX100。未知或域外立即退出。返回RawFactor/FactorProbability，不采样RNG、不结算HP、不发176；来自动作或全局的实际Attack仍须后继真实Project/Sample提供，不固定伤害200。仇恨第二记录仅严格读为数据，不执行。

实际8项：原5记录/MP5；X200已知输入；未知/范围/原概率上下界；结构/系数/成本拒绝；原文件与helper身份；精确27/L1及旧入口隔离；已封24/L1/MP2/X180最小回归；重复读取和只读输出/原字节不变。只一tiny项目，预期11实际源码/项目/原Lua输入，原native复用，不启Host/Godot或旧技能矩阵。

后续同23–25第四definition需另锁descriptor/config identity、命名MP5准备、账版本和精确旧档提示，复用当前真刀/双RNG/Type0结算。原22仍两条无伤害演示。当前未添加该第四项，未修改118受测后像。

## 实际验证与输入

实际求值1项目/11输入，BUILD_INPUTS d9df7e4119e9e13bd370a365e765894491ec29397f338f554adc7dc4fad3dea7。编前7候选及原native逐SHA锁，运行后22份记录零漂移；构建与pure均自然exit0，无运行修订。原受测README保留，只此最终说明更新。原24/L1/MP2/X180最小回归通过。未执行伤害、抽样、仇恨、missile/子链或世界写入，未启动Host/Godot。
