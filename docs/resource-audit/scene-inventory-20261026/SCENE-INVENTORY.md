# 43种场景包的只读验收模型

**已实现并运行，不只是清单：`scene_inventory.py` + `test_scene_inventory.py`。当前固定分母43，分组29保留／10待恢复／4 catalog-only；33项测试通过，新增准入0。**

这里的43是固定仓库里去重后的scene包名称，证明目录引用存在，不表示本轮下载或验证了43个真实场景payload。原29的既有原生导航及headless遍历证据保留；本工具不替换它们，不把新的bundle对象证明与旧成果混为一谈。

## 可直接复验

在工作区根目录运行：

```sh
python jx2res-map-dependencies-20261026/scene_inventory.py build
python jx2res-map-dependencies-20261026/scene_inventory.py validate jx2res-map-dependencies-20261026/scene-inventory.v1.json
python jx2res-map-dependencies-20261026/test_scene_inventory.py
```

`build`仅向stdout输出；`validate`只读现有JSON。没有输出路径参数、runtime导出、准入函数或存档接口。生成的 `scene-inventory.v1.json` 是审计快照，不是配置注册表。

每次重新核验worlddb、解码器、5份C#声明schema和派生索引的固定hash；重新解码 `map_info`、`scene_info`、`auto_resource_model` 并与留存结果逐项比较。读取C#文本，不执行C#、原Lua、APK或游戏。

## 模型边界

- 稳定身份为 **catalog SHA256 + SceneInstance entryIndex**；精确key、InternalId、provider、别名键和bundle依赖另列。
- `originalMapReference` 可为null；`originalSceneId`、`originalResourceModelId`、`originalDisplayName`、`sourceSceneInfo`分别nullable，**不使用0或文件名前缀填空**。
- `sourceBuildConfiguration`只记录固定Unity工程构建列表的精确路径匹配；不把它当原玩法调用链或场景发布证明。其GUID也不强行等同catalog中的32位字符串别名。
- 每行各有 `resources`、`navigation`、`movement`、`teleport` 验收状态、证据和剩余检查，目录/catalog命中不提升导航或准入。
- `retainedBaseline`仅29项有值。43项的 `newRuntimeAdmission=false`、`testAlias=null`、`defaultNpcInjection=false`、`saveMutation=false`。
- 严格validator与当前pin模型做完整规范JSON比较，拒绝未知字段、伪造ID、额外行、修改证据、提前通过验收及布尔/整数混淆。

| 分组 | 数量 | 本轮状态 |
|---|---:|---|
| ExistingVerified29 | 29 | 保留既有导航和NEW-guide headless遍历；未声称GPU验收或新bundle对象解析已完成 |
| ConfiguredAwaitingRecovery10 | 10 | 168–171、513–518有原map_info引用；等待payload、导航、移动和出入规则验证 |
| CatalogOnly4 | 4 | 只有catalog/仓库/构建列表场景身份；原地图引用为空，不能默认注册为地图 |

## 四个额外场景到底有什么身份？

| 精确catalog key | Scene entry | scene bundle entry | scene包声明字节数 |
|---|---:|---:|---:|
| `10519_yanzhixiaozhujiehun` | 9447 | 4959 | 999,767 |
| `10520_tianyahaijiaojiehun` | 9448 | 4960 | 3,908,415 |
| `10521_dongfanghuazhujiehun` | 9449 | 4961 | 1,350,095 |
| `10522_yunshanzhidianjiehun` | 9450 | 4962 | 10,000,476 |

四者的静态依赖均为各自scene包＋builtin shaders entry0。字节数只是catalog声明，不是本轮下载验真结果。

已重新解码当前pin worlddb：map_info189行、scene_info189行、auto_resource_model1679行。**519–522以及10519–10522在三表均无对应ID；精确key/path也没有对应resource/scene记录。** 因此它们没有从这些源表证明的SceneId、ResourceModelId、原mapId或本地化Name。`jiehun`只允许称命名层婚礼候选，不能把168–171的名称、坐标、NPC或pop_map规则借给它们。

特别注意：catalog数字键`519`、`520`、`521`、`522`存在，但实际解析到 `Assets/OtherAssets/Texture/mapbound/<数字>.png` 的 **Texture2D**，不是SceneInstance、MapInfo或NavMesh。

另有明确构建配置证据：固定 `EditorBuildSettings.asset` 的129、132、135、138行列出这四条`.unity`路径，全部enabled=1；Git blob为 `0865104034db96d8857cb70a5fc075261731188e`。这不能解释map_info缺项，更不能证明当前包已发布、能进入或婚礼玩法已启用。

## 原调用链查到哪里，没查到哪里

证据见 `catalog-only-call-chain.json`，包含原内容hash、行号和范围。只扫描当前留存的56处源码位置／55份按换行规范化去重的C#内容，没有扩展到全仓不存在的结论。

1. `GameSessionHandler.HandlePlayerLoadMap:603` 用packet中的`MAPID`查map_info，交给 `GameState.SetMapInfo`。
2. `AppGame.LoadScene:1469` 要求MapInfo非空才启动LoadingForm。
3. `AppState.SceneId:31–36` 缺ResourceModel时报告错误并return；不会因为数字像519就生成身份。
4. `SetSceneModelFile:51–57`允许直接字符串，但同时设置SceneId=0、清空SceneInfo和MapInfo，而且自身不启动加载。
5. `LoadingForm:306–325`能把已设置的SceneModelFile传给Addressables；这是通用能力，不是四个场景的具体调用证据。
6. 有限扫描未发现四个精确key的具体调用；所见 `.SetSceneModelFile(...)` 调用只有登录清理的`string.Empty`。

**为何四者不在map_info：当前pin输入无法判定，记录Unknown。** 不推断旧残留、未发布、隐藏玩法或特定活动的动态映射。

## 可游玩前必须补齐的验收

1. **资源**：真实payload身份与依赖闭包；SerializedFile对象引用；材质/纹理和实际渲染，不用目录/LFS pointer大小充数。
2. **导航**：场景指向实际NavMeshData，或单独标记NEW的road几何；验证边界、非空可走区域及安全出生点。
3. **移动**：实际角色出生、可达路径、阻挡和场景归属测试；仅图片或纹理存在不算通过。
4. **传送/退出**：有授权的入口、安全退出、断线重进和归属校验。catalog-only场景不继承原地图NPC、任务或回城坐标。

## 后续NEW隔离测试方案（仅提案，未启用）

- 在payload和导航证据齐备后，可另行评估非数字审计alias，如 `NEW-SCENE-AUDIT/<catalog-entry>`，明确不是原mapId；当前模型中alias仍全部null。
- 只在隔离测试profile/独立进程中使用；不得写入生产角色存档或把它加入正常地图目录。
- 进入前必须有一个已验证旧地图的安全checkpoint；没有则拒绝进入，而不是默认回某座城。
- 离开、断线或失败时恢复该隔离checkpoint并验证场景归属；不得借用168–171的pop_map或默认NPC。
- 直到四层验收与显式NEW入口/退出契约全部通过，保持runtime准入关闭。

## 测试覆盖

33项包括：43分母与29/10/4分组、三表重新解码、四场景nullable身份、构建列表边界、数字key为Texture2D、双路径去重、原29保留、篡改pin/worlddb拒绝、伪造mapId/SceneId/Name拒绝、默认NPC/存档/alias注入拒绝、提前导航/资源/准入拒绝、重复行与未知字段拒绝、0与false混淆拒绝，以及输入文件hash不变。完整输出见 `scene-inventory-tests.log`。

独立审阅曾发现公开验证API允许调用者传入expected快照；现已删除该参数，始终重建固定来源真值。第33项回归测试确认不能通过伪造expected把新准入改成PASS，CLI及Python入口一致。
