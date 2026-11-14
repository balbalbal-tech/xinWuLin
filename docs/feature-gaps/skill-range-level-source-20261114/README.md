# 原版逐等级距离字段与当前 NEW 范围查询

2026-11-14 静态核对，补充既有 `skill-range-units-20261114`。来源客户端固定于 `jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`，当前实现固定于 `xinWuLin@ca57f9022fd29cebfbf48f2f81d83c2e7cf3c62e`；5 份源码的精确 Git blob 和 SHA256 见同目录 `source-pins.json`。没有执行 Unity、原版 GS 或当前联机施放。

## 原版已核的字段和调用

- `Data/SpellLevelInfo.cs` 的 `spell_level_info` 行独立保存并读取 `spellCastDistMin`、`spellCastDistMax` 两个 float，以及该等级行的 `spellCastID`。本序列化函数不作 `*0.01` 换算；这不证明上游数据的物理单位。
- `Combat/SpellMgr.cs` 先按技能建立原型，再收集对应等级行，按 `spellLevelID` 排序。施放/弹道关联表取各等级行的 `spellCastID`，不能直接用技能 ID 代替。
- `Combat/XSpellPrototype.cs` 的 `GetCastDistMax` 按 `sliList[spellLevel-1]` 读取最大距离，遇 0 返回 `float.MaxValue`；`GetCastDist` 则只读第一行。`GetCastDistBest` 用该等级最小/最大距离和 `GlobalValue 30156 / 100` 做插值。存在这些访问器不等于每条真实施放路径都已核验，也不能无数据证明列表索引与所有缺失等级的完整对应。

## 当前查询返回什么

当前 `BusinessServer.CombatTestSkillRange` 会核实角色、已保存技能流、技能与请求等级，但返回的距离由同一已装载规则对象 `TargetRangeLimit(skill.UseRange)` 计算。这个公式不以请求等级为输入。因此，请求等级在此用于资格与缓存身份绑定，不是读取原版该等级 `spellCastDistMax` 的证明；同技能不同已学等级可能返回同一 NEW 规则范围。

`CombatTestCombatRules.TargetRangeLimit` 的来源数值比例、下限和 12 上限属于当前 NEW 规则。它与原版访问器的“最大距离 0 表示 float 最大值”分支不同。查询结果仍是当前投影坐标单位的只读范围，不是米、路线可达、视线通过或施放许可。此对照不修改已发布公式或放宽施放条件。

## 不作等价声明

尚未核对每个原版技能、每个等级的实际表值、脚本改写、全施放调用链及真实服务端裁决。不得用本查询宣称全技能逐级距离还原，也不得从技能 ID 推定其等级行施放表 ID。后续若恢复原版逐级距离，必须绑定实际等级数据与单位依据，并独立验证有效调用链；不能把新增显示或一次受控检查当作原版全量验收。
