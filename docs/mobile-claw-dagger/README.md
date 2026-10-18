# 黑铁爪与新手匕首：两个原武器类别

## 有限目录和真实实例

本批复用现Practice补给目录一次增加ordinal7/mobile1013黑铁爪/GS(0,11,1)，ordinal8/mobile1015新手匕首/GS(0,14,10016)。原ordinal1–6和独立铁枪不变；wire版本6，保存grant版本1、实例版本1。旧wire5明确拒绝，现全GUID碰撞、一次领取、真实库存与保存/冷账仍走已有实现。没有另造每类领取框架或普通角色准入。

黑铁爪原物理13..27、内功17..33、series0、耐久70。新手匕首原物理60..120、内功空项按已闭实例字段0、series0、耐久50。匕首mobile原行durable70与GS50不是同一来源，实际实例使用GS50；原行都保留在SOURCE_ROWS。新mobile属性表的其它字段没有借展示投影擅自加入服务端计算。没有新伤害公式或新增技能攻击动作。

两个新增类别后，本测试覆盖GS武器detail 0–9、11、14，共12/15类。15件实际装备包含14件武器与1件衣服，并非所有武器。余10琴、12笛、13灵枝的男1011 Stand/Walk/Run原行确为null，需要另闭合可准入角色路线，当前不替换动画或伪造动作。

## 原外观与动作

两者mobile handType均3：爪model4218/wea_claw_3，匕首model4542/wea_sword_23。原PlayerController把同一模型分别交两个PartInfo，沿既有双手独立实例挂$youshou/$zuoshou，替换/卸下都清退两份。GS表“拿在手上类型2”与mobile handType3分域，不能把GS列2当作mobile单右手。原匕首模型defaultScale0也不代替原PartInfo实际单位挂载缩放。

男1011爪第三类12，11200/11202/11203对应z_stand2_m1/z_move_m1/z_walk_m1。匕首第三类15，11500/11502/11503对应renxia_stand2_m1/z_move_m1/renxia_walk_m1。两类Walk2复用已恢复的原z_move包，其它四个原片段由独立客户端曲线闭包提供；精确来源/循环/轨迹绑定与节点核验见CLIENT及客户端source pins。

图标30663→UI_Item_1:wea_zhua_001a0，30672→UI_Item:wea_dagger_01aa0。原prefab的rect/padding逐字段核，两个既有PNG逐chunk CRC及裁剪非透明像素分别1488/2980。模型、纹理与图集的官方既有blob仅作为本地prerequisite，不重复当新增payload。

## 测试规则差异

当前仅男1011有限测试准入，黑铁爪原GS“新手禁用”没有伪称全原门派限制已恢复。装备无模型/双手模型数量不决定攻击资格，Basic原空手门仍读真实slot10。原有EquipmentCombat profile按真实实例投影物攻/魔攻，罗汉拳读魔攻；没有承诺所有新增武器都不增伤，实际数值以服务器已有查询为准。

## 验证状态

本批首次Host/focused构建0警告/0错误、自然exit0，有限真实TCP47项自然exit0；完整Godot首编自然exit0但有1条QA空性CS8620警告（原日志保留）；只修fixture一叶后第二编0警告/0错误、自然exit0；真实headless节点35项自然exit0。生产零修订，节点fixture仅上述空性表达式一处修订；原null挂点仍明确失败。70项目、1854个实际源码/项目/资源输入编前锁定，单QA修订另有前后SHA与第二输入清单，结束后逐SHA重核；37候选、15个既有原资源与21个节点运行输入亦复核相同。

TCP覆盖wire6/storage1、两新源元组/原字段/图标/动作映射、旧wire5拒绝、爪先领、原一次协调器补齐其它旧/新武器并跳过已领、15件装备与药品保留格、全部9个真实武器实例/GUID、原六件及资源/seed/time保持、重复不新增102/重抽、两件真实98→106/99/417换装与冷账。新手匕首冷账MaximumDurability明确仍为GS50。真实slot10/HasEquippedWeapon/Host CurrentWeapon是现Basic门的权威装备输入；没有测试新攻击或伤害规则。

节点实际核原男1011两手独立、两类互换/无模型/卸下/退役、六原动作行/循环、重复快照相位与当前动画owner。原四片501轨静态唯一可达绑定及确定性导出另有证据；节点成功不等同用户画面观感验收。历史fixture仅更新当前目录/数量预期，未重跑旧矩阵。

证据见PRE_BUILD_INPUTS与PRE_BUILD_SECOND_INPUTS、LOCAL_PREREQUISITES、PRE_NODE_RUNTIME_INPUTS、五组log/.exit（含Godot首warning与第二编）及FINAL_VALIDATION_RECEIPT。原模型/纹理/图集均已存在官方仓库，只作本地恢复物化，不入37叶新增payload。
