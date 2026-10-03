> 来源范围纠正（2026-10-03）：最新要求不依赖 worlddb.bin 及其导出JSON/CSV/缓存映射。本文涉及角色、NPC、物品、技能、任务数值/规则的结果仅为历史 client-ref 重建 fixture，不是 GS 权威或 GS 玩法恢复；相关复现命令现暂停。原 Unity UI/美术及独立交互框架可保留。详见 [UI_DATA_AUTHORITY_CORRECTION.md](UI_DATA_AUTHORITY_CORRECTION.md)。

# 原技能窗与图标静态索引

固定来源为 Unity commit `10997606fbcb870f23762487239e6a5fa9f7db72`。此阶段只有资源保留和静态索引，不代表技能业务/画面已经验收；实时学习、持有、可执行状态只由服务器确定。

## 完整原窗

- `Assets/Resources/SkillForm.prefab`：3,903 个 GameObject，全序列化字段保存在 `LegacySkillForm.json`
- `Assets/Resources/MainWindow.prefab`：1,085 个 GameObject，全序列化字段保存在 `LegacyMainWindow.json`；用于后续保留原 NGUI 技能快捷槽层级，当前 UGUI 主 HUD 不被整窗替换
- 转换器写入改为内容相同不触碰文件、内容变化原子替换，避免运行中的主窗口读取到转换一半的 JSON
- 全部16窗合计26,653项来源/布局/组件/依赖字节静态校验通过；这不等于3903节点窗已经运行或截图通过

## 图标和473条技能静态数据

`tools/export_unity_skill_icons.py` 将 `server/data/unity_skills.json` 与原 worlddb 的 `auto_resource_texture`、原 `UI_*.prefab` atlas、GUID引用 material/PNG 精确关联。得到473条技能、414个唯一图标、5张原图集，图标缺失/歧义为0。原PNG不改像素，裁切矩形、border和padding保留。`runtime-skill-ui.json` 还保存原 study、studyCosts、levels、原文与来源哈希。

原图标核验：

| 原技能ID | 原名称 | 图标ID | 原sprite | 原rect（左上） |
| --- | --- | --- | --- | --- |
| 1038 | 屠魔刀法 | 30039 | tu_mo_dao_fa | 860,1702,48,48 |
| 11027 | 无怖刀法 | 10024 | wu_bu_dao_fa | 460,1476,48,48 |
| 11033 | 诸法空相 | 30095 | zhu_fa_kong_xiang | 1896,52,48,48 |
| 11036 | 斩魔刀法 | 30045 | zhan_mo_dao_fa | 1846,152,48,48 |
| 11017 | 刀普攻（castName） | 10008 | dan_dao_pu_gong | 1588,2,256,256 |

以上五项来自 `UI_Skill.png`，SHA-256 `2d6a19a9b3f1b89d90ab7de5e0afc18fb0ade7580db0b0b13d5dea9ad0eae947`。

## 原树和初始技能的区别

少林俗家原路径：`SkillForm/$Center/$jinJiePage?/PlayerCareer/shaoLin/$shaolin_s/$shaolin_s_grid?`。原12节点逐个对应 `auto_spell_study.genreId=1/fence=1..12`，不重排列成自创列表。

11036固定 `WuGong4`，源位置 `(-184,-31,0)`，原学习要求角色12级且11034达到1级。11034要求11039达到1级；11034和11039的 rank1费用行均不存在。不存在的行不视为0/免费。11036原rank1费用为 `costMoney=1500, costExp=750`，不能未经证据把 costMoney 命名为演示 Gold/银两。

1038/11027/11033在原study表的fence分别97/98/99，不在12节点进阶树中。其基本列表只会使用原 `NormalSpellSlot` 模板（487.5×130格、原100×100图标），不会把11036挪进去。11017来自角色 actionId5，不是 InitialSkills 授予。静态 `declaredInitialSkill` 只是原数据事实，不能据此创建已学状态或发出施法。

当前服务端契约仍在独立实现中。缺失技能状态应显示“服务器未提供状态”，不能自行断言未学或已学；学习费/货币宿主未恢复时必须禁用原 `$LearnBtn` / `$UpgradBtn`。1038/11027主效果、11033缺失Aura等执行覆盖以之后服务器字段为准。

## 明确未完成

本静态阶段未改 OpenSkills 路由，旧技能面板仍待业务切片替换，不能将本提交宣称为用户已经看到原技能窗。没有新开Godot窗口，没有运行技能、战斗或完整地图。原窗内缺名装饰、未知动态 UIItemTexture 默认 sizing/pivot 继续列在manifest，图标关联的“0缺失”不掩盖这些其他UI资源问题。

复现：

```sh
python3 tools/export_unity_skill_icons.py --source-root ../source/jianxia2 --worlddb ../inputs/runtime-db/db/worlddb.bin --check
python3 tools/convert_source_ui.py --source ../source/jianxia2 --check
python3 tools/verify_source_ui.py --source ../source/jianxia2
```
