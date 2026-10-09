# 泉州静态传送对象：第一片目录与显示契约

## 边界

本片补上遗漏的 `staticobject_spawn` 类别，不把它伪装成普通 `creature_spawn` NPC。只在既有 NEW GS100 / client10025 显示配置下加载泉州三处原静态出口。模型 ID 0 是有效源值，加载/选择不需要人物 glTF。

当前展示为明确 NEW 的原位置文字标记；选择只显示“目的地暂未开放”。不会走路、发送交互包、执行脚本、自动触发、改变地图或写角色位置。没有使用相似传送特效。Script16 → 原 FX、原点击/入圈逻辑尚未证实；本片不是完整恢复传送。

## 固定来源

- schema：`balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8` 的 `StaticObjectSpawn.cs`、`SObjPrototype.cs`、`TeleportPoint.cs`。
- 原资源提交另为 `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`，不与 schema 提交混称。
- worlddb：3,607,550 字节；SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`；197 块、完整 EOF。
- 本片独立静态重解三表，分别为 staticobject_spawn 327 行、sobj_prototype 436 行、teleport_point 652 行；零重复 key、零未读字节，逐行等于既有 schema 解码结果。未运行原 C#、原 GS 或 Lua。

已导出的原始关系：

| 出口 | spawn / prototype | 原 Unity XYZ | teleportPointID | 目的 worlddb map/type |
| --- | --- | --- | --- | --- |
| 罗浮山 | 281 / 1167 | 123.61000061035156, 0, 22.51569938659668 | 221 | 46 / 1 |
| 泉州府北 | 282 / 1166 | 117.9229965209961, 0, 77.54789733886719 | 119 | 9 / 1 |
| 泉州府西 | 283 / 1165 | 30.767099380493164, 0, 79.61900329589844 | 115 | 8 / 1 |

府北目的 Unity XYZ 为 16.059999465942383, 0, 10.289999961853027。目的原 map9 不是 GS9 或 client9；本片不推导目的 GS/client 映射，也不开放 GS108。它与“门派接引人 → 少林”无关。

三条源数据均 modelId=0、modelSfx=null、playScriptIds=[16]、triggerSpellID=0。spawn.triggerRadius=0 与 prototype.triggerRadius=2 原样独立保存，不选一个充当触发半径。`StaticObjectController.CanTouch` 要求 triggerSpellID 非零，所以不能据此给这三条添加 opcode156 点击交互。`MapTeleportPoint` 是小地图 UI，不能充当场景 FX 来源。

## 导出

输入为已有 `decode_unity_worlddb.py` 按上述 C# schema 静态解出的三个 JSON 数组，不执行原程序。

```
python tools/export_static_transfers.py --tables /path/to/decoded-tables --out client/assets/data/quanzhou_static_transfers.json
python -m unittest discover -s tests -p test_static_transfer_export.py -v
```

`quanzhou_static_transfers.json` 的 `objects` 保留完整的 source spawn/prototype/destination；关联 key 为 `static:25:1:<spawnId>:<prototypeId>`。`provenance.inputTables` 是实际导入文件字节的溯源记录；`declaredSchema*` 表示输入的 schema 声明，并不伪称 exporter 独立核验过远端源码。历史 hash 只用于溯源，客户端不按历史 hash 拒绝本地原文件。重复 key、缺关联、字段不完整、NaN/Infinity、超长文本/数组等均拒绝。

## 客户端接口

- `StaticTransferAssets.Load(project, gsMap, clientMap, stop)`：只在 100/10025 读固定相对路径，最大 1 MiB，沿用 `AssetFile` 的路径/符号链接/结构限制；其他地图返回 null 且不读泉州文件。
- `StaticTransferCatalog`：有界、完整形状校验；原始数字/空模型是 inert 数据，不解析成资源路径，也不执行任何 script ID/args。加载不依赖 `world.Npcs`。
- `StaticTransferLayer.Mount/Clear/TryHit/TrySelect`：场景文字独立挂载；坐标经既有 `Map.RenderActorPosition` 投影；NEW 点选区域与原两个 triggerRadius 无关。
- `AdventureView.StaticTransfers`：按 View LoadEpoch、gs/client 对绑定；未 ready/地图不匹配/离场后不可选。清理先隐藏，再移除/释放，避免少林残留泉州入口。
- `BusinessMain.StaticTransfers`：NEW 同键按下/释放选择，沿用 `SourceClickGesture` 的拖拽/UI保护。处理后消费输入，不落入地面移动。选中提示无发送或移动副作用。

## 待合并的最小接线

待旅行作者冻结其 View 生命周期后，将以下调用合到其当前文件；不要整文件覆盖。

1. `AdventureView.Load` 的后台地图验证中 `StaticTransferAssets.Load(project,key.GsMap,key.ClientMap,stop)`，把该只读 catalog 同 map path 一并带回。无需在线 NPC 到达。
2. 当前加载的 `_held/_map` 赋值后、ready发布之前调用 `MountStaticTransfers(catalog,key.GsMap,key.ClientMap)`。它不提前宣布 ready，不绕过旅行的 World/NPC 完成条件。
3. `DropHeld` 开始调用 `ClearStaticTransfers()`。
4. `BusinessMain._Input` 调用 `ObserveStaticTransferInput(e)`；`_UnhandledInput` 在 `AdventureInput(e)` 前加入 `StaticTransferInput(e, AdventureGameplayReady)`（当前固定单地图基线则传其现有游戏输入就绪条件）。
5. `RetireAdventureMovement` 和 `AdventurePresentationChanged` 的非 ready 分支调用 `CancelStaticTransferSelection()`，避免中断按下态跨地图。

## 验证与剩余工作

- Python exporter：24 项通过，包括原点/源目标精确值、model0保留、半径分开、脚本惰性保留、缺关联/重复/错类型/尺寸边界。
- 纯 C# 测试入口：`dotnet run --project tests/StaticTransferClient/StaticTransferClient.Tests.csproj -- client`。应验证选择不可传送、重复点选、旧 epoch拒绝、少林切图/未知 map隐藏、取消、结构篡改、原资源本地变动不被历史 hash拒绝。
- 固定 main29ae + 本片 12 项纯新增：纯 C# 45 项通过，完整客户端编译 0 warning / 0 error。此轮未接生产 View 调用、未运行 Godot/Host，不能记作实际场景或切图验收。
- 后续真实场景验收必须看到府北原点文字；验证点击不改变角色位置/地图、不发交互包；按下后切图、离场、重入、未知地图拒绝；少林没有泉州出口残留。
- 原 FX 与真实 transport 恢复仍未完成。目的地合法 profile、服务端触发/事务/存档校验闭合前不得开放传送。
