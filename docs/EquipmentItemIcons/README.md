# 原装备图标恢复

客户端展示层改动。原背包、装备槽、详情页此前主动隐藏图标并只写名称，现在三处共用 `CombatTestItemIconCatalog` / `CombatTestItemIcons`，按原字段取图。不改服务器物品、属性、配装、技能或角色模型。

当前实际覆盖：14种装备可显示；3种已有精确映射但缺原 UI_Item_5 纹理；4种装备尚未接入。另3种测试药品未恢复图标。缺图不会阻止原有物品操作。

## 来源与范围

- 原 `Item.GetIconId()` 读取 `ItemPrototype.itemIconId`；`IconSet.FindAtlasBySpriteId()` 查询 `ResourceTexture.strFile`，再按精灵名查原 atlas。证据详见 `source-contract.json`。
- 重新解码并核对完整 worlddb：14,802 物品、1,484 武器、5,194 防具、3,476 图标资源行。不是旧23项导出。
- 17种装备图标身份闭合：15种普通装备和追加外观测试武器戒刀、锡杖。部分 GS 测试物品无完全相同客户端编号，采用原 GS 显示字段完全相等、所有客户端见证图标一致的显式展示桥；不声称原物品身份相同。
- UI_Item、UI_Item_4 对应14种已有原贴图。斗气手、隐秘针、蓝鲸皮甲需要原 UI_Item_5.png（GUID `2ee6cda85bc23554d9447b2653fac493`，Git blob `8b4455f4646175dc381bdcf6dbc39f2d64ee7687`）。官方原页已确认2048×2048、5.78MB；当前未取得PNG原字节，因此这3种仍保留缺图提示。
- 悬虹、销魂、匕首11及三种测试药品暂未闭合原客户端物品/图标关系，显示名称与“缺图”提示，操作仍可用。不套用相似图标。
- 墨玉玉佩没有原客户端物品ID对应。后续已查明 GS 原大图字段 `ring_010a0` 与原 ResourceTexture 32796 / UI_Item_5 精灵精确一致，可使用单独的 NEW 图标字段桥；本次已测版本尚未加入，且仍缺同一原纹理。不能将其称作原物品ID已恢复。
- 原 NGUI 矩形是左上像素坐标；保留原 padding。未修改、缩放或重新绘制原图。

## 简短验证

1. 运行 `dotnet run --project tests/EquipmentItemIconLookup/EquipmentItemIconLookup.csproj`。仅测试图标解析，不启动服务器、Godot或TCP。
2. 客户端进入测试背包，查看戒刀/锡杖及已闭合普通装备；装备、卸下后确认同一物品在背包、装备槽、详情图标一致。
3. 切页、关闭重开、换装后确认无上一物品残留；缺图物品仍能按服务器规则装备/卸下/使用。

验证：独立源码/图谱57项通过；客户端编译0警告0错误；C# lookup 194项通过。未做全套UI/TCP回归。视觉由本地客户端验收，不宣称已通过。
