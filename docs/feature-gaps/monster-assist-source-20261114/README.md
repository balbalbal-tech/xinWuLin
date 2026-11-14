# 原版字段与 NEW 受击援助的边界

本记录针对后续怪物受击招援实现，避免把数据字段名称当成原版 AI 算法。固定参考为 `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72` 的移植客户端源码，四份源码的 Git blob、字节数及 SHA-256 见 `source-pins.json`。这不是原版 GS 运行结果；源码内存在明确的 M4 未移植部分。

## 源码能确认什么

- `CharPrototype.Flags` 分别序列化 `isJoinCombat`、`isSenseCreature`、`isSensePlayer`、`isTeamLoot` 与 `isNoLootExp`。这些是不同布尔字段；文件没有把 `isTeamLoot` 解释为同伴招援，也没有据此挑选攻击对象。
- `CharPrototype` 另有 `patrolRange`、`senseRadius`、`combatRadius`、`combatBestDist`、`combatRangeMin/Max`、`min/maxPatrolTime` 和 `aiScriptId`。这里仅定义及读写字段，不能从字段本身推出其单位、脚本事件、受击传播、仇恨优先级、援助人数或同伴距离。
- `CreatureSpawn` 定义出生实例的 `spawnId`、`entry`、地图、位置、`idleType`、`wayPointId`、`stageIndex` 和 `trait` 等字段。出生位置与原型身份可以分别记录；该文件没有“同源即同队”的分组规则。
- `Creature.IsFollowMasterHostile()` 只读取属性 22 的位 256。它未实现对主人的解析或招援广播，不能凭此布尔 getter 复原宠物、阵营共享或周围怪物援助。
- 所核 `CreatureController` 主要是客户端显示与交互适配，包括模型、朝向、任务图标及碰撞体；相关任务/特效部分有未移植注释。此文件不提供本轮所需的服务器招援状态机。这仅描述已读文件，不宣称整个原版没有该能力。

## 对当前实现的约束

任何“真正扣血成功后，同源同图近邻加入追击”的机制都必须标为 NEW 规则。不能用 `isTeamLoot` 代替 AI 准入，也不能用 `aiScriptId` 的存在推定某条脚本已恢复。具体近邻半径、最多援助数量、Idle 限制、按距离和实例排序、玩家生命周期绑定及导航/出生点约束，均属于当前设计选择，而非以上源码证明的原版参数。

本记录不扩大技能六家族或怪物来源准入，不改变掉落、经验、伤害、冷却或持久化规则。若要声称原版一致，仍需对应 GS handler/脚本、实际配置行和事件分发链的证据；本轮没有获取被暂停的资源或运行原版脚本。现有已发布巡逻/受击配置与后续 NEW 组合配置应保留不同的明确身份，旧配置不能被静默重新解释。

## 核验

四份固定输入已逐字计算 Git blob 与 SHA-256，并对照固定仓库树。仅进行源码检查与文档核对；未编译或执行 Unity/GS，也未进行游戏或联机验收。本次只新增两份说明文件，不修改生产代码或功能索引。
