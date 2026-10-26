# NEW168 源道路点角色：完整隔离接入，等待 root 实际引擎验收

## 范围与真实性

- 原 29 图仍执行原 `NavigationMesh` / `unity-native-navmesh-v16` 和原四 sidecar 校验；这两个旧类没有修改。
- 仅 clientMapId=168 / sceneId=168 / resourceId=10168 可选 `NEW-source-road-point-navigation-v1`，规则 `NEW-point-agent-on-source-road-v1`。它不是原 NavMesh；缺失的原 native GUID 不被隐藏。
- 输入为原唯一 active Layer28/RoadCol mesh 的 252 顶点、250 三角和真实共享索引边；不造矩形、不补洞、不焊接、不把 road 伪装成 native。
- 明确 NEW radius=0 点角色。正半径、高度净空请求拒绝；原 `.5/2/45/.4` 仍只是场景声明，不是恢复的 bake 参数。动态障碍没有恢复。本测试场景不增加怪物、NPC碰撞或伪原版通行保证。
- Entry 唯一采用 `(17.777938801303524, 0, 8.04623803528476)`，是 NEW 最大三角内切圆候选，不是原出生点。实际 ground 中心及 ±0.05 九点均有原表面，Y=0。

## 双显式准入

新配置 `config/configured-world/maps.NEW168.v1.json` 只在168行增加 `experimentalNavigation`，保留其原 native 不可用状态。原 `maps.v1.json` 字节不变，SHA256 `f2a6be522439eaef47282942b33af9a60fbde7a88bd8d4f85780c803835bbe52`。

两端同时传：

```
--configured-world-profile new-configured-world-v1
--configured-world-navigation NEW-map168-point-agent-isolated-test-v1
--configured-world-config <ABS>/config/configured-world/maps.NEW168.v1.json
```

省略 navigation 选择仍为 native-only。仅改配置不能开放168。测试选择没有168 metadata、缺四sidecar pins、未知选择、其他地图、native替换或profile混用均拒绝。

Server另传：

```
--configured-world-assets <ABS client project root>
--configured-world-population <ABS>/config/new-configured-world/population.packed.v1.json
--configured-world-start-map 168
--data-dir <ABS>/runtime/new-configured-world-road168-v1-save
--port 9007
```

Client另传 population、`--configured-world-token-file <ABS新save>/new-configured-world.access-token` 和同port。根进程统一更新原入口26的launcher；本overlay没有修改launcher/BAT/菜单或启动正式9007。

真正导航文件位置：

`client/assets/maps/10168_yanzhixiaozhu/NEW-navigation168.json`

不是 `navigation.json.gz`。另三个文件及98PNG来自冻结的 `map168-render-source-recovery-20261026/manifest.json`（manifest SHA256 `2ec886a218423ccfe01d28b17c7a847c41bd3cee878d57e3afe72c18d2e98eb7`）。

## 服务器 / 客户端闭环

- Catalog分别存native与NEW道路adapter；默认后者只可评估。显式隔离选择才允许168进入待资源验证的集合，随后四sidecar/纹理审计仅能限制集合，不能添加地图。
- map / NEW-navigation / ground / rendering分别锁hash；map的源scene与mesh hash固定，ground/rendering同scene+commit。PNG路径在调用读取器前验证，PNG字节/尺寸/hash全部检查。候选hash还绑定其完整源证据，不只坐标。
- Server权威路径新增double点类型；每个实际步调用`TryResolveMovementStep`→原三角段检查和原Y重采样。协议仍传double XZ，旧native查询行为不改；旧float查询只能拒绝量化出界，不能扩大容差。
- Client只有独立`LoadConfiguredWorldRoad168Map`入口接受本策略。原MapLoader普通/native入口不回退。读取同一快照，验证四文件/98纹理后，按原road XYZ构建明确NEW的拾取面；无假地形。
- Client NEW168使用`NewConfiguredPointRoadPresentationMotion`：权威State只设double目标，逐帧沿已验证真实道路路径推进、逐步采样原Y，然后才转float显示并加原有`.29`模型显示偏移。原ActorView弦线Lerp在168不再二次执行；原29平滑方式保持原样。
- NEW视觉速度6、帧间dt最大0.1；到真实路径拐点时该帧停在拐点，不跨第二leg消耗余dt，保证相邻显示帧弦不穿凹角。这是独立NEW保守平滑策略，不等同原移动。实际帧节奏/视觉舒适度仍待root engine观察，未声称原体验等同。
- UI/HUD明确`NEW168`、radius0、非原NavMesh、未恢复半径/高度/动态障碍。跨图通过已有NEW guide：`NEW-guide:25:168` / `NEW-guide:168:25`。

## 最小安全存档方案

`New_ConfiguredWorldSave.cs` 未改。raw config hash仍精确绑定marker+state，新资源配置使用独立新目录。旧NEW29存档原样保存，以原f2a配置和原save作为native-only回退；普通/Blade存档不能读入。没有自动迁移、删档、静默重置或宽松hash白名单。旧目录误配新配置会明确失败。

## 已实测与边界

- 全Shared 181 / Server 695 / Client 1126显式源码完整编译，0警告0错误。PDB对全部显式源码及输出assembly匹配核验，无缺源码；IronSpear 75b已保留：client 8cca1380/4c76caba，原server3b465354/b56a5078与原审计一致。
- 60纯测试：原29、默认关闭、错误profile/map/rule/hash、四sidecar/纹理/路径拒绝、old-save无损、guide往返、250真实三角路径、57,021权威步、252边界目标44,595视觉帧通过。
- 独立审阅额外对502真实目标、60/10Hz共1004路线、106,062帧与1000次Retarget验证通过。71边界点float量化严格出界、53旧ground-ray miss被复现；新double呈现不再走该失败分支。
- 实际完整host在独立19168端口：坏token拒绝、30图roster、168移动、越界拒绝、168↔25、旧epoch拒绝、重连新save，共7项通过，进程正常退出0；未启动Godot引擎、未修改9007。
- **未完成root实际引擎渲染/交互验收；此交付不等于地图已在正式入口开放。** 运行配置新增文件待root验收后选择，原正式配置未替换。

复现入口：本overlay `tests/ExperimentalRoadProfile/prepare.py`、`Program.cs`、`stage_runtime.py`、`tcp_smoke.py`。它们只写独立任务build目录；PDB与输入集合见任务根 `*-pdb-proof.json` 和 `source-authority.json`。测试目录中的save/token为临时本地输入，不纳入发布manifest。
