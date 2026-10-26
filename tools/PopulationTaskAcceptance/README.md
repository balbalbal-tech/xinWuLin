# 逐图人口 → NPC任务静态验收准备（v1）

**已交付可消费的版本化数据及严格验证器，不只是清单；没有接入NPC opcode、执行任务、发奖或改地图链。**
数据快照来源context为`561a84f4f59c36fcabc4d3a54ef41080042a53d5`；后续168/170实验场景运行属于另一证据阶段，不能把它们倒填成这份NPC任务实测。

## 可执行入口

```sh
AUDIT=/workspace/scratch/82170c2f696a
python3 -B acceptance_catalog.py --audit-workspace "$AUDIT" validate config/population-task-acceptance.v1.json.gz
python3 -B test_acceptance_catalog.py
python3 -B map_plan.py --audit-workspace "$AUDIT" 25
```

`build`仅向stdout输出新JSON；`validate`每次重新核验50份输入pin、解码10张原表并比较完整规范JSON，拒绝伪造ID、额外字段、跳过准入、布尔/整数混淆和调用者提供expected真值。验证器只执行已固定hash的自编Python解码器；C#仅为字段/调用关系文本，不执行原C#、Lua、GS或引擎。

- `config/population-task-acceptance.v1.json.gz`：319,268 B，解压8,299,520 B。
- SHA256：`4672be1e3ae007fc0204d841a3896c2204b6163bb1a203ebf10bc3aa089e0515`。
- `maps[189]`：每图各角色预期实体ID全集、身份digest、source条件计数、分阶段验收状态。
- `npcs[1152]`：每个NPC的map/sourceSpawn/prototype/entity ID、名称、位置、原始gate/flags、任务publisher/verifier列表、功能行ID及未接入状态。
- `questRoleBindings[1581]`：可直接使用的精确任务角色边；`quests[844].sourceFields`保留原条件、前置、奖励、脚本ID与对话引用等数据，但全部执行开关false。
- `npcFunctionRows[193]`：原始功能声明。命令URL只是数据，不访问、不执行。
- `input-pins.json`：外部审计输入与本地schema/source证据的精确身份。工具不是自包含worlddb资源包；缺输入fail closed。

原`worlddb.bin`、20.8 MB展开人口配置、8.3 MB可读JSON均不必随工具发布；压缩版本是同一完整JSON，不丢字段。现有population.packed.v1.json必须按其pin作为身份/位置来源，不能靠NPC名称重建身份。每图怪物ID全集在本数据中；详细坐标和raw-row hash由现有已pin人口配置提供。

## 真实来源分母

| 来源/阶段 | 已核验 |
|---|---:|
| map_info | 189行；不是43种资源包的分母 |
| creature_spawn | 29,896行 |
| NEW投影NPC / 怪物 / portal | 1,152 / 28,730 / 295 |
| 有保留人口行 / 无保留人口行地图 | 149 / 40 |
| 明确排除源行 | 14：10条map999无map_info，4条entry0无模板 |
| quest_prototype / quest_dialogue / auto_npc_function | 844 / 3,194 / 193 |
| publisher/verifier精确边 | 1,581条，涉及791任务、185 NPC |
| 非零角色引用无法命中 | 0 |
| 没有非零publisher/verifier引用的任务 | 53；不能称全部任务缺件 |
| 没有publisher/verifier边的NPC | 967；不表示应给它们虚构任务 |
| NEW Host任务接入实现 / 真实互动实测 | 0 / 0 |

原GS人口数保持null。NEW预览策略仍显示可解析的保留行，但没有执行原stage/trait/活动门槛或恢复动态生成。源无人口的168、170等地图不能为“看起来热闹”而注入NPC/monster；其零配置不证明原版空图。

## 绑定规则，不按名称猜

固定`jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`的`Locatable.GetQuestConditionId`与`QuestObjType`明确：

- objType **2 / NPC → creature_spawn.spawnId**；
- objType **4 / NPCPt → char_prototype.charTypeId（spawn.entry）**；
- NPC名称不参与关联；NEW EntityId另外保留，不能拿100000000+spawnId当原任务ID。

例如任务1的publisher source ID15549匹配成都spawn15549/prototype1156，而不是查prototype15549。
`NpcFunctionTools`按原`isHeadless`等状态过滤选项，9个已有角色绑定任务为headless（18边）；本表保留边，不擅自变成可见按钮。53个无直接角色引用任务可能是自动/上下文触发，当前不猜入口。

当前193条功能声明的spawnIDs全空，原`jx_NpcFuncMgr`按protoIDs建立功能表；本工具精确按prototype列关联，不猜funcType执行语义。

## 缺项与能力严格分开

1. **Source present**：844任务字段、角色引用与193功能原表真实解码；不等于任务可接。
2. **Source absent/gap**：14人口投影例外逐ID留存；另任务1284、1305的`questBeforeDialogues[4]`、`questAfterDialogues[4]`均引用group1，但固定3194行对话表无group1。见`evidence/dialogue-reference-gaps.json`。两任务无直接NPC角色边，不能据此说185个NPC对话全坏；当前也不推断缺组的真实运行行为。
3. **Runtime unbound**：NEW world的合同/Host仅Join、Move、Travel、Roster（含Ack）；点击分支只分portal或地面移动，无NPC任务路由。旧BusinessServer里两个NEW语义contact身份虽可对应，属于另一profile，能力不能直接转移。
4. **Implemented/tested**：本轮两者均0。仅将配置/名字/模型显示出来，不算领取、条件判断、完成或发奖成功。

`QuestDialogue.title`也不能直接冒充最终UI正文：原`DialogueForm`按groupId取行后调用`TextMgr.GetDialogue(dialogueId)`，实际读取string_text_list的DIALOGUE分类。独立后续只读子包`runtime-source-v1/`已核验原enum与文本链：QUEST_NAME=15、DIALOGUE=32，五阶段Accept/Finish/Failed/Cancel/Submit=0..4；它提供真实来源正文但不判可接、不执行。静态母表保持原冻结hash，不把子包接入或测试倒填母表。TalkNPC、PlayExplorer、SubmitItem的conditionArgs语义不同，原调用文本在`evidence/quest-storage-source.json`，不把所有conditionIds都当NPC ID。

## 历史渲染证据与后续顺序

保留原29图703/8a headless证据：748 NPC、6,097怪物节点计数与本次真实源投影一致。它既不是GPU像素验收，也不是当前561/fa96任务交互实测。报告与数据保留该旧pin，新增地图绝不因此自动PASS。

后续应按用户顺序：

1. 场景及来源资源/移动验收。
2. 按完整实体ID集合、源记录hash、地图epoch归属检查实际roster与节点；同时核名称、模型/占位来源及交互点可达性，不能只比数量。
3. 接入NEW隔离的NPC任务服务路由；服务端校验map、epoch、entity/generation、距离和源身份，再按原任务状态/前置/条件给选项。
4. 分别验可接/不可接、进行中/完成、背包容量、奖励一次性、跨图/断线/重入旧回调拒绝及隔离存档。没有原规则证据的能力显示unsupported，不成功发奖。

`map_plan.py`输出每图未来执行依据，不进入地图、不生成别名；519不在189源map_info中，因此明确拒绝，没有默认NPC注入。

## 本轮验证

28项测试通过（真实源重建、精确spawn/prototype关系、历史29计数边界、无源地图、14例外、2处对话缺组、legacy不转移、篡改拒绝和输入未变）。压缩配置严格validate PASS；map168计划为0/0/0，无source地图519请求exit2。

完整逐图行表见`MAP-MATRIX.md`，过程证据见`verification/`。未改生产或已发表manifest、未运行engine/监听器、未修改存档或Git。
