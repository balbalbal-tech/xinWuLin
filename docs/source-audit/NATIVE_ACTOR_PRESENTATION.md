# 原运行数据 → 实际角色与 NPC 显示

本切片只接模型显示、姿态、附件和生命周期，不新增技能宿主、伤害、光环或特效规则。

## 生产路径

- `Main` 的 `unity-source` 模式用 `SourceActorBindings.PlayerPath` 验证NativeRoleId1011、BodyType1及1135–1138四部件，再加载 `player_unity_1011`。不再以职业/Role选择任意演示NPC
- NPC按原ModelId/ModelResource/ModelPath、spawn来源、HeadingDegrees和ModelScale显示。地图ID与源地图ID继续分开，没有互相代换
- 玩家/怪物/NPC实体ID在变更场景节点之前验证，重复或0 ID拒绝。已存在ID若模型/展示模式改变，旧Actor移除后重建，不把旧模型错套给新实体
- `SourceModelLoader`统一加载身体、武器、道具和旧demo坐骑，完全不依赖1530个模型的`.godot`预导入缓存
- 原物品1001仅在Equipped=true时使用Model3009/wea_knife_5并挂精确 `$youshou`，无物品时移除。其他未恢复的native装备绑定拒绝，不使用demo定义猜图
- NPC左右道具使用NativeModelState的精确资源与 `$zuoshou/$youshou`，idempotent重复快照不重复叠加，道具移除同时注销排序和材质引用
- 公共 `ActorView.ResolveSourceSocket` 查原节点或同名joint，需要时创建BoneAttachment3D；`$hit/1`按精确层级查找，不猜胸骨或世界坐标
- 原heading转为反射后的Godot yaw，保留父级-60°原投影；ModelScale保留，非法/非有限数据拒绝
- idle继续使用已按原stand（或唯一relax）转换的精确绑定。Prefab保存时defaultAnimation有walk/die的个例，不将它们当站立动作

## 视觉与状态边界

native模式不创建旧自画Label3D名字、Torus选中圈、掉落Label或HP差值驱动的generic hurt/火花。原UnitIcon/BattleTip/选中圈未在本切片恢复，不能把隐藏缺口写成已完成。

原hurt/death等动作可由ActorView播放；本切片不从HP变化臆测权威命中事件。当前native宿主新战斗事件和原特效随后单独接入。死亡状态可播放原death并保持，复活状态回原idle。

保留SourceMaterials透明材质恢复和SourceRenderOrder统一feet-root排序。释放actor/道具前解除surface override再释放材质，避免持有已销毁材质。缓存于换图、退出会话、断线、退出程序清理；模板清理不删除存活实例。

Main已使用导航切片的 `MapLoader.RenderActorPosition` 处理角色GroundLayer射线与命中后+.29；effect/loot仍使用普通Z反射。本文测试不验证地图射线，另见ground切片证据。

## 实际测试

2026-10-03 06:47 UTC，`tests/NativeActorProbe/run.py`链接实际ActorView、SourceActorBindings、SourceModelLoader、SourceMaterials、SourceRenderOrder和当前共享DTO：

- 独立Godot4.6.3 mono构建0警告/0错误
- **45条断言通过、无引擎错误、干净退出**
- 精确1011/4部件、$hit/1、真实戒刀手骨随动、source heading270/scale/-60°投影
- 原act_d1、三个主动clip及hurt真实产生骨骼变化；death保持/复活idle
- 反复装备/道具快照不增加节点，左右分别增删正确
- 相同实体不同模型需要替换、重复跨类别ID/重复NPC ID拒绝、未知Role/缺body binding/错误武器拒绝
- 身体和两个道具始终按同一feet-root前后排序，刻意改变道具几何Z不能篡改排序
- native没有自画名字或选中圈；清理缓存后存活actor仍有效

证据：`tests/NativeActorProbe/verified-result.json`、`verified-build.log`、`verified-runtime.log`，含生产输入SHA；`frozen-slice-sha256.json`为变更清单。

独立探针不编译Main/UI，也不启动服务器或主地图。主client整体构建、真实TCP、原控件操作和图形截图仍须主任务继续验收，不沿用组件通过结果冒充。
