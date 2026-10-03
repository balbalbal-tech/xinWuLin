# CSV 字段和映射

所有表的原始 ID 全量必备、不可增加/删除/改号。下列数值上限是 **NEW 作者工具的防误填边界**，不是从 GS 恢复的商业规则。来源文件均为 `server/data/` 内锁定的原 Unity 导出。

## 通用列

| 列 | 规则 |
| --- | --- |
| `origin` | 原值 `Unity`；确有字段差异的行 `NEW`。本阶段拒绝 `GS` |
| `reason` | NEW 行必须有 1–512 字符理由，无控制字符；Unity 行留空 |
| 原始 ID | 规范十进制 uint32、范围 1–4294967295、且必须匹配来源 ID |
| `name` | 1–256 Unicode 字符；更新运行显示名字和中文本地化别名；不改英文/越文 |

## npcs.csv：61 个原型

同一个 `charTypeId` 可能有多个出生点。这里只编辑一行，编译器更新所有对应 NPC 的原型和名字副本，并检查它们原来一致。

| 列 | 可编辑 | 类型/范围 | 原字段 |
| --- | --- | --- | --- |
| `charTypeId` | 否 | 原 ID | `unity_npcs.npcs[].prototype.charTypeId` |
| `modelId` | 否 | 原 ID | `prototype.modelId`，模型联结保持不变 |
| `name` | 是 | 通用名字 | `name` 与 `nameText.stringCN` |
| `interactiveBestDist` | 是 | 有限 float，0.01–32，Unity 单位 | `prototype.interactiveBestDist`；实际服务端交互距离 |
| `modelScale` | 是 | 有限 float，0.01–8 | `prototype.modelScale`；原生 NPC 状态比例 |

## spawns.csv：278 个出生点

68 个 NPC 出生点来自 `unity_npcs.npcs[].spawn`；210 个 monster1087 出生点来自 `unity_monsters.monsters[].spawns[]`。它们使用同一个原 `creature_spawn.spawnId` 名空间，不能重复。

| 列 | 可编辑 | 类型/范围/含义 |
| --- | --- | --- |
| `spawnId` | 否 | 原出生点 ID |
| `kind` | 否 | 原 `npc` / `monster` 分类；不能把怪物变成任务 NPC |
| `entry` | 否 | 原 `charTypeId` 联结；必须存在于对应类别 |
| `map_id` | 否 | 原 Unity 地图 ID，当前 1/25；不是客户端 10001/10025 |
| `x`,`z` | 是 | 有限 float；先限 ±1,000,000，再要求落在该原地图 scene 的 `world_min/max_x/z` 内 |
| `y` | 否 | 原 Unity Y，不做坐标修正或投影 |
| `o` | 是 | 有限 float，0–360 度，原 heading |

不开放 `flags.isRespawn`、AI、路径、复活时间或怪物属性。当前 CSV 编辑怪物出生点仅改变编译数据；本阶段冻结的 Stage B 没有怪物运行宿主。位置检查不等于导航可达验证。

## quests.csv：1201–1203

来自 `unity_quests.quests[]`；所有未列出字段和对话保持原值。

| 列 | 可编辑 | 类型/范围 | 原字段 |
| --- | --- | --- | --- |
| `questTypeID` | 否 | 原 ID | `native.questTypeID` |
| `name` | 是 | 通用名字 | `name`、`texts.QUEST_NAME.stringCN` |
| `questPublisher`,`questVerifier` | 是 | 存在的 NPC **出生点 ID**，不是原型 ID或怪物 ID | `native.questPublisher/Verifier.objID`；原 `objType=2` 保持 |
| `questReqMinLv`,`questReqMaxLv` | 是 | uint，0–999；max=0 表示保留原无限制约定，非零 max 必须 ≥ min | `native` 同名字段 |
| `conditionType` | 否 | 原 1/2/8 | `native.questConditions[0].conditionType` |
| `conditionTargetId` | 否 | 原目标；type1/2 是原型 ID，type8 的语义仍未知 | `native.questConditions[0].conditionIds[0]` |
| `conditionNum` | 否 | 原 1/3/1 | `native.questConditions[0].conditionNum` |
| `rewardExp` | 是 | uint，0–2147483647；原 70/200/650 | 唯一 `questRewardCheques[0].chequeValue`，类型必须仍为 Exp/1 |

发布/提交对象的新配置不改变原谈话目标或脚本；作者需要自己保证任务仍有意义。条件类型/目标/数量、前置任务、脚本、职业位掩码、对话和奖励类型都不开放。已阻断的任务不因改名字或奖励而获得完成捷径。

## items.csv：23 个初始物品

来自 `unity_items.items[]`。不包括 `unity_skills.medicineItems`；没有伪造药品效果、商店经济或装备伤害公式。

| 列 | 可编辑 | 类型/范围 | 原字段 |
| --- | --- | --- | --- |
| `itemTypeID` | 否 | 原 ID | `native.itemTypeID` |
| `name` | 是 | 通用名字 | `name`、`nameText.stringCN` |
| `itemReqLevel` | 是 | uint，0–999 | `native.itemReqLevel`；创建的新物品实例采用该需求，服务端装备检查生效 |
| `itemStack` | 是，保留原零值例外 | uint，0–1,000,000；新修改值必须能容纳每个原角色初始库存，不能改成 0 | `native.itemStack` |

34901/34925 的原 stack=0 原样保留，其零值语义未知。堆叠编辑不会制造自动合并系统，也不会迁移已存档物品。名称和要求改变对新建实例的生效经 TCP 验证；其他物品宿主仍按原有边界工作。

## skills.csv：473 个技能显示记录

来自 `unity_skills.skills[]`。

| 列 | 可编辑 | 类型/范围 | 原字段 |
| --- | --- | --- | --- |
| `spellID` | 否 | 原技能 ID | `native.spellID` |
| `name` | 是 | 通用名字 | `name`、`nameText.stringCN` |
| `description` | 是 | 1–8192 Unicode 字符或 `\N` 为 null；支持引号包裹的逗号/换行 | `descriptionText.stringCN` |

只改显示资料，不代表技能已能释放。此阶段 TCP 宿主返回空技能列表；技能显示修改只有编译级证据。

## skill_levels_reference.csv：482 个等级记录，只读

`spellLevelID`、`spellID`、`spellCDTime`、`spellCostMP`、`spellCastDistMin`、`spellCastDistMax` 全部只读，来自 `unity_skills.skills[].levels[]` 的同名字段。`spellLevelID` 不是等级序号；它是源表的实际 ID。`spellID` 必须关联到技能表。

这些是原表里的数值，不是已经解决 Lua 优先级的最终参数。保持全量参考值是为了让原值可见；任何修改都拒绝，包括把 `origin` 改为 NEW。需要开放新语义时应先补齐证据、运行消费和独立测试，再升级本工具的 schema。
