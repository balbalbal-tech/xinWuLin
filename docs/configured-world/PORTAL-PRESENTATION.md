# NEW 临时世界：传送点与实体呈现

## 已查明的原客户端逻辑

- 逻辑源固定为 `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。
- `StaticObject.ReadFromCreatePacket` 读取原型、spawnId、triggerRadius，原型取自 sobj_prototype。
- `StaticObjectController.ConfigComponent` 将 carrier 标记为 NPC/NpcLayer；`LoadModle` 对 modelId=0 **不创建人物模型**。
- 原点击路径只在 triggerSpellID 非零且角色能同步位置时执行。`GameSession.SendObjectInteractive` 先 flush 移动片段，再发送 opcode156、对象 Guid、speedSync、角色位置/方向。不能把任意目的地图 ID 当作直接传送能力。
- `MiniMapForm.CreateStaticObject` 对 teleportPointID 非零的对象创建 MapTeleportPoint，消费 minimapIconId、minimapFontSize 和 SObjMiniMapName。固定 Unity 资源 `Assets/Resources/MapTeleportPoint.prefab` blob `74ea210dcf5ad0e8e7e72bd965cae5d6ea21992e` 使用 icon_chuansong，18×18；文字字号25、Y偏移21、金黄色。
- `EffectObject` 从服务器创建包读取 effectArgs；`EffectObjectController` 用 Parse_SfxCfg 创建 SpellEffect，并在销毁时释放。**尚无证据将传送点 playScript16/373 连接到具体 effectArgs 或资源名。**

## 数据边界与差异

用户已授权 cached worlddb SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7` 用作独立临时 NEW 世界输入；这不是原版 GS 配置、生成规则、自动触发实现或脚本执行的证明。无旧存档迁移。

严格读取436个静态对象原型、327个静态spawn、652个落点，得到295条传送声明；全部 modelId=0、modelSfx=null、triggerSpellID=0。283条 playScript16，12条 playScript373；4条缺失目标落点，必须保留 unavailable 诊断，不推测补齐。

NEW 点击只发起靠近/选择流程，是否准许传送仍由服务器校验当前epoch、源portal身份、源/目标地图及距离/导航。原版自动触发、脚本限制尚未恢复。补充的“四海传送使”属于单独 NEW guide 网络，同spawn多目的地只显示一个NPC，用户明确选择目的地，不能默认传送到首项。

## 客户端实现

`NewConfiguredWorldPresentation` 拥有当前epoch的实体和portal节点；`Clear`、owner失效及退出树会同步隐藏、移除、排队释放旧节点。`TryPickPortal` 仅返回当前carrier的键，不发网络包、不修改位置。

原portal保持空carrier并挂可见的 **NEW-provisional-portal-pulse-v1** 动态环形效果；此效果是临时实现，**不是原版FX复刻**。确切原FX资源和参数待找到后替换。NEW guide 使用无赖模型，并保持“四海传送使”的身份名称；不会给原空portal强制套人形。

真实实体渲染参数分别保留 EntityId、SourceId、PrototypeId、ModelId、Name、Role、CombatEnabled、Generation、Alive。已确认的现有六组prototype/model/资源绑定可保留；错误、未核实或缺失模型统一转为当前耐久目标实际使用的 `monster_10019.gltf`。其链为 **UID28732 → prototype1183 → model4058 → monster_10019**；28732不是modelId。回退只换mesh，不换真实姓名、角色、HP或交互/战斗能力。Portal角色禁止进入普通人物回退路径。

## 集成接口

命名空间：`Jianxia2.Client.Business.ConfiguredWorld`。

1. 使用 `NewConfiguredPresentationPolicy.KnownResource(prototype, model)` 查询已知精确资源绑定；返回null的模型仍不可标记为verified。把当前 roster 非Portal行投影为 `NewConfiguredEntityPresentation(EntityId, ClientMapId, PrototypeId, ModelId, Name, Role, X,Y,Z,Heading, ResourceName, ModelBindingVerified, CombatEnabled, SourceId, Generation, Alive)`。
2. 把服务器已发布portal状态投影为 `NewConfiguredPortalPresentation`，blocked目标也保留；不得由渲染层自行置Available。
3. 当前map节点加入树后调用 `Mount(map, clientMapId, epoch, entities, portals, ownerCurrent)`。
4. 点击先 `TryPickPortal`，再取 `CurrentPortal`。同SpawnId有多个目标时打开选择面板；单个目标走服务器验证的靠近/请求流程。
5. 退出、重连、切图、被新epoch替代时调用 `Clear`。无此调用也有每帧owner校验，但不得依赖显示层代替网络层的epoch拒绝。

## 验证

- 26项可执行C# policy检查通过：错误/未知/缺失模型回退、身份不变、map/NaN/generation拒绝、伪造guide拒绝、Portal不进入人形回退、NEW FX标识。
- 已缓存无赖gltf/bin/texture闭包、buffer长度、skin及idle/run/attack/hurt/death五动画结构检查通过。
- 原表读取zero unread/duplicate keys，295声明统计及4缺失目标已核验。
- 未运行Godot/UI；完整客户端编译与实际画面验收由集成阶段执行，不把上述检查称为画面通过。
