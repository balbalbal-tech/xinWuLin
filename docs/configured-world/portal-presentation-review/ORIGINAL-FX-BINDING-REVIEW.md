# 原版传送 FX 绑定：定点追踪结果（2026-10-26）

## 结论

**尚未找到 295 个 retained portal → 原 FX 地址的准确绑定；不替换现有 NEW pulse。**
本次不是重复“modelSfx 为空”：已追出另一条真实的原客户端 FX 创建通道，定位缺失的上游数据，并排除一条容易误套的消息路径。没有运行原 Lua、GS、原 C# 客户端、Godot 或 listener；没有修改已发布 main/shared/Git。

20 项**静态证据断言**通过，不是运行时/GPU测试。29 份读取的源码快照都能在恢复原 LF/CRLF 后重算出 pinned Git blob（28 份 jian2Code + 1 份 Unity FakeServer）。完整来源、revision、blob、快照哈希见 `original-fx-binding-evidence.json`。

## 已确认的创建链，不再把 modelSfx 当唯一入口

1. `GameSessionHandler.HandleCreateObject` 读取 ObjGUID，再调用 `AppGame.SpawnGameObject`；消息登记为 **82**。见 [GameSessionHandler.cs L964–969、L4439](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L964)。
2. `AppGame` 按 TID 分别创建 `StaticObjectController` 或 **独立 `EffectObjectController`**。`Real_CreateGameObject` 新建空 GameObject，读 create packet，然后 ConfigComponent/PostInit；不是给每个 static object 加一个预制传送效果。见 [AppGame.cs L975–1031、L1425–1435](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/AppGame.cs#L975)。
3. 独立 `EffectObject.ReadFromCreatePacket` 在通用 Locatable 字段后直接读 **字符串 `effectArgs`**。[EffectObject.cs L10–14](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/EffectObject.cs#L10)
4. `EffectObjectController.Start` 把该字符串交给 `ParserCache.Parse_SfxCfg`，取 `array[0]`、combo index 0 建 `SpellEffect` 并 Init。[EffectObjectController.cs L14–26](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/EffectObjectController.cs#L14)
5. Parser 按 `;` 分组、`|` 分字段，首字段再按 `&` 分 sfxNames；后续字段包含 follow、targetName、attachName、duration、scale、rotation、delay、offset。**不是把 16/373 当 FX 编号。** [ParserCache.cs L90–162](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ParserCache.cs#L90)
6. `SpellEffect.SetEffect` 取 `sfxNames[m_comboIndex]`，以 targetName/挂点定位，最终调用 `AddressableManager.Instantiate(sfxName, ...)`；管理器直接把名字传给 `Addressables.LoadAssetAsync<T>(name)`。[SpellEffect.cs L340–470](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellEffect.cs#L340)、[AddressableManager.cs L18–45、L75–126](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/AddressableManager.cs#L18)

因此：**modelId=0/modelSfx=null 并不能排除服务器另发 EffectObject 的原 FX。** 但尚无证据把这个通道中的某个 effectArgs 与 script16/373 或任一 portal spawn 联系起来，不能宣称它就是传送 FX 的已恢复实现。

## 静态物自身与外观事件检查

- [StaticObject.cs L75–94](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/StaticObject.cs#L75)：创建包选择 sobj prototype、读 spawnId/triggerRadius/掉落外观；没有读取 effectArgs。
- [StaticObjectController.cs L16–49](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/StaticObjectController.cs#L16)：仅在 modelId 非零时 LoadResPathId。整份当前源码没有消费 modelSfx/playScriptIds/playScriptArgs。playerEffectId 只有三个置零赋值及 RemoveEffect，没有非零赋值/PlayEffect；这说明**所供源码缺少该创建分支**，不能反推原游戏没有效果。
- [LocatableController.cs L193–195、L242–267、L334–378](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/LocatableController.cs#L242)：基类 Start/PostInit 为空，ConfigComponent 仅定位/NoRotation，非零资源路径从 ResourceModel.strFile 取名字，无隐含 portal FX。
- `HandleSobjChangePrototype` 只换 prototype 后 LoadModle（GameSessionHandler L707–718），没有 FX 绑定。
- **消息369不能直接套给传送静态物**：`HandlePlaySfx` 虽读取 GUID + float + string，但只取 `UnitController`，再 `SfxMgr.PlaySfx`。StaticObjectController 派生自 LocatableController，不是 UnitController。[GameSessionHandler.cs L3757–3768、L4617](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L3757)
- `EffectEventDelegate.PraseSfx`（L190–220）在所供源码只解析/找节点，没有创建效果调用；不能据 `playsfx` 事件名臆造原资源。

## 现在精确缺在哪里

### A. script ID → 文件/函数 已在 retained 数据端断开

严格读取 SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7` 的 worlddb 索引：**197 个完整块，没有 `scriptable` 表**。相关块只有 scene_info、spell_level_effect_info、auto_missile_dis_sfx。

原 [Scriptable.cs](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/Scriptable.cs) 明确定义 scriptId/scriptType/scriptFile；但当前 DBMgr 无 tblScriptable 加载。原 ScriptType 的 **SObjPlay=12 是类型值，不是“第12条 script373”或效果编号**。

295 个 retained portal 中：

- 283 个：playScriptIds=[16]，playScriptArgs=[null]。
- 12 个：playScriptIds=[373]，参数仅三种，各四次：`1|2|;21:14:30,1535`、`2|2|;21:14:30,1535`、`3|2|;21:14:30,1535`。
- 全部 modelId=0、modelSfx=null、triggerSpellID=0；无 spawnScript/triggerScript 绑定。

这些 373 参数语法没有对应处理器证据，**不能套进 SfxCfg 或解释尾数1535为FX ID**。单独检查 auto_resource_model 中键1535恰是 monster_10185，这也不证明该参数使用 ResourceModel 命名空间。

### B. 资源索引不等于 source→FX 绑定

已读取 pinned jian2Code 路径树2037项，以及缓存的 Resources 10568项、OtherAssets 1854项、AssetUse 4002项（其中 Effect prefab **691项**）、Assets 根46项、FakeServer 10项、MonoBehaviour 1182项。相关递归树均未 truncated；Assets 根是单层目录列表，不能当全仓递归扫描。这些索引没有 `main.lua` / `script.bin` / Script16或Script373实现路径；路径搜索不是每个文件的全文搜索。

另查 SceneInfo、SceneLoader、SceneProxyManager：它们加载场景/子场景，并不按 retained portal spawn/script 建 FX。现有场景资源索引以及25/8两图的组件摘要**没有提供“这个 portal 坐标 → 这个 scene GameObject/prefab GUID”的归属证据**。场景内预放效果仍可能存在，不能仅凭没有 modelSfx 或效果文件名来排除，也不能任选一个看起来像传送门的 prefab。

Unity@109976… 的 FakeServer.cs 仅作为另一份原源码核对，未见 static portal/effect-object 构造；不能作为原服务器 SObjPlay 实现。没有运行它。

## 下一件最小可用证据（任选一种上游入口）

1. **同版本原 `scriptable` 表的 scriptId 16、373 两行**，以及这两行实际指向的原 SObjPlay 文件/处理函数；只读静态检查它们如何创建效果、传入什么完整 effectArgs。不是先猜文件名或执行脚本。
2. 或者：**原消息82的 TYPE_EFFECTOBJECT 创建包**，能通过 map/portal spawn、master/attach GUID 或原创建关系与某一个 portal 明确关联；需要完整 effectArgs 与定位/生命周期字段，不只是一个疑似 sfx 名字。Locatable 原创建包确有 master/attach GUID 字段，故该关系可验证，而非只靠坐标相近猜。
3. 若效果确为场景预放：**对应原 scene 的 GameObject/transform → prefab/resource GUID 引用链**，与已知 portal 坐标/identity 对应，再闭合地址名/GUID到原资源依赖。

`LuaMgr` 明确命名 `main.lua` 与 `ResPathBase.GetHotFileURI("script.bin")`（L153、L168），并展示脚本包索引格式；这是一个可追踪输入候选，**不保证客户端 script.bin 含服务器 SObjPlay16/373**。本次缓存索引未提供它们，未取热更新地址、未执行 Lua。

准确原 FX 名字/参数来源与实际原资源闭环之前，**没有生产代码 patch 可安全合入**。继续保留现有 NEW pulse；本报告只收窄下一次恢复所需输入。

## 重核范围

独立审计脚本 `analyze_evidence.py` 读取本 lane 源码快照与既有缓存，验证原 blob、worlddb 容器索引、295条来源字段、具体调用链和索引范围，输出 `evidence/review-result.log` 与 `evidence/binding-review.json`。它使用 pinned 的纯 Python 数据解码器；没有编译/执行原游戏代码。其输入路径依赖当前研究工作区，**不是用户电脑一键恢复脚本**。
