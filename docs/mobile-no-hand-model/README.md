# 飞鱼手与柳叶刀：原无手持模型装备

## 范围与身份

本批在现有限Practice补给目录一次加入两个缺少类别：ordinal5/mobile1005飞鱼手/GS(0,0,3)，ordinal6/mobile1007柳叶刀暗器/GS(0,1,42)。已有ordinal1–4与独立铁枪身份不变。wire目录版本5，持久grant版本1、实例版本1不变；0x75/0x76分区沿既有有界owner与全GUID碰撞检查。旧wire4明确拒绝，不静默发送未知装备。现有一次领取、实际库存、保存事务、实例重建和冷账规则复用，无第二套grant逻辑。

男1011测试武器覆盖从8/15类增至10/15：GS类别0–9齐；仍缺10琴、11爪、12笛、13灵枝、14匕首。当前13件装备为12件武器与1件衣服，并非全类型。此为NEW有限测试准入；未恢复全原门派装备规则，也未扩大普通非测试入口。

## 原值与显示

飞鱼手原物理20..40/内功17..33，柳叶刀原物理16..32/内功空项按现已闭实例字段0，均series0/durability70。原行身份精确取3及42，未误用同名10001/10004。完整原行与mobile行列于SOURCE_ROWS；没有新增伤害公式或动作技能。

两者原handType0/model0是合法无手持模型。已装备状态保持nonnull武器身份与真实slot10，清掉原左右手模型；不会生成虚构模型，也不把模型缺省当作没装备。Basic测试仍依据客户端HasEquippedWeapon与Host真实slot10空手门，不因外观无模型开放攻击。

原第三类分别1/2；男1011的10100/10102/10103及10200/10202/10203为k_stand2_m1、z_move_m1、k_walk_m1。站/跑复用原男模型内嵌曲线，Walk2复用已有原z_move包，保原循环与技能动画lease。未为无模型类别导入新曲线。

图标10005→wea_han_003a0与10007→wea_dar_003a0均在既有UI_Item_d6c2b728b1原图集，逐原prefab核rect与padding，PNG逐chunk CRC及裁剪非透明像素已核。11个官方既有运行资源（包含实际z_move运行bundle）仅列LOCAL_PREREQUISITES_REVISION，不入本批新增payload。

## 验证状态

本批首次Host/focused构建0警告/0错误、自然exit0，有限真实TCP47项自然exit0；完整Godot客户端首次构建0警告/0错误、自然exit0；真实headless节点24项自然exit0。运行期生产与fixture零修订。70项目、1853个实际源码/项目/资源输入在编前锁定并结束后逐SHA重核；29候选、11个既有原资源与17个节点运行输入亦复核相同。

TCP覆盖wire5/storage1、两新源元组/原字段/图标/动作映射、旧wire4拒绝、飞鱼手先领、原一次协调器补齐其它旧/新武器并跳过已领、13件装备和药品保留格、全部7个真实武器实例/GUID、原六件及资源/seed/time保持、重复不新增102/重抽、两件真实98→106/99/417换装与冷账。真实slot10、HasEquippedWeapon与Host CurrentWeapon证明现Basic门所读的权威装备事实；没有声称测试Basic拒绝回包或新伤害。

节点覆盖双刀两手清退、两件合法无模型保持nonnull武器身份、六原动作行与循环、重复快照不重置相位、技能动画lease不被换装夺取、真实卸下及角色退役。此为真实原节点/曲线检查，用户画面观感验收仍独立。历史fixture只更新当前目录/数量预期，未重复旧矩阵。

编前两项修订明确留档：恢复本地遗漏的既有z_move运行bundle（其OID0eb35ac3与原Unity anim975275e3不同）；修正补给魔攻说明，避免双刀/飞鱼手沿用“罗汉拳不因此增伤”的过时文案。此时尚未首build，原候选/首次输入评估均保留；没有修改伤害公式或权限。

证据见FILES_FINAL_CANDIDATE、PRE_BUILD_FINAL_INPUTS、LOCAL_PREREQUISITES_REVISION、PRE_NODE_RUNTIME_INPUTS、四组首次log/.exit及FINAL_VALIDATION_RECEIPT。原bundle另登记ORIGINAL_WALK_BUNDLE_RESOURCE_SUPPLEMENT，不入29叶新增payload。
