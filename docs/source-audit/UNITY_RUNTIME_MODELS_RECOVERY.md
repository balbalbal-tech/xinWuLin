# Unity 原人物与 NPC 模型恢复切片

固定来源：`10997606fbcb870f23762487239e6a5fa9f7db72`；运行数据库SHA-256：`53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`。只解析源Prefab/Animation/Mesh/Material与已经解码的原数据，不执行Unity、GS、Lua或第三方插件。

## 精确选择与最小改动

- 新增 `player_unity_1011.gltf/.bin`：按原Role1011的 `modHr[1]/modHd[1]/modBd[1]/modLe[1]`，组合模型1135/1136/1137/1138，即 `mod_m1_1010_0..3`，共4个skin，使用原 `skeleton_m1`
- 原代码证据是PlayerController.ReloadPrototype选择未装备的默认外观。四条ResourceModel.defaultScale=0作为原字段保留，没有把人物缩成0。Resources/Model与AssetUse/Role同名Prefab字节一致
- 角色12个原动作：idle/s_stand1_m1、run/s_move_m1、attack/act_j1_m1、hurt/k_hit_m1、death/die_m1、ride_idle/zq_ma_ss_stand_m1、ride_run/zq_ma_ss_walk_m1，以及精确名act_d1_m1、act_j2_m1、skill_sl_1005_m1、skill_sl_01_m1、skill_sl_1004_m1。每个123条原骨轨，0 unmatched，无动画事件
- 只给 `npc_10094` 增量补 `relax_82`、`npc_10167` 补 `relax_38` 为idle。两者由Prefab精确GUID/defaultAnimation证明；各自原mesh/skin/nodes/旧bin前缀完全不变
- 68个NPC（泉州65 + 新手任务3）共43个模型、14种左右手道具均已验证引用并复用，没有重导1530份资源。npc10109本来是静态模型，不编造idle
- 原NPC运行代码使用stand，不把保存时的Prefab default clip（可能是walk或die）一律当idle。default字段与转换后的idle绑定分别记录
- 原物品1001戒刀的 `itemModeId=3009 → wea_knife_5`，装备时挂 `$youshou`；Role.modWeapon里的3001不是该物品模型。原数据仅给予初始物品，未规定初始已装备，未擅自改变装备状态
- 保留 `$hit/1`、`$youshou`、`$zuoshou` 原层级和骨运动；没有猜测手骨、躯干位置或替换武器模型

机器可读来源和绑定：`client/assets/characters/source-runtime-models.json`，含68条原spawn、原模型scale、左右资源ID/socket、源Prefab哈希、源clip哈希、变化资源与172个复用依赖哈希。既有monster10001的stand532/walk336/act290/hit196/die283也按确切来源验证。

## 本轮实际验证

2026-10-03 05:53 UTC独立Godot4.6.3 .NET小项目：**构建0警告/0错误；628条断言、19个clip通过；无引擎错误、干净退出**。

- GltfDocument直接加载8个代表模型/道具；buffer和PNG原字节嵌入临时输入，避免整个项目扫描或依赖旧导入缓存
- player12个动作都在0/.2/.5/.8秒采样原骨骼，验证姿态确实变化、4部件CPU蒙皮包围盒均变化、权重和结果有限
- 原戒刀wea_knife_5以identity挂精确右手，验证每个动作的武器位置与旋转跟随原手骨
- 两个修复NPC idle、怪物5个原动作，包括hurt/death，均实际产生骨骼/蒙皮变化
- 渔父左右道具分别挂精确 `$zuoshou/$youshou`，无左右混用
- 输入哈希前后不变；模型导出再次运行 `--check` 逐字节一致

证据：`tests/UnityRuntimeModelProbe/verified-result.json`、`verified-build.log`、`verified-runtime.log`；冻结资源清单为同目录 `frozen-slice-sha256.json`。

这不是屏幕像素、材质/地图遮挡、主客户端状态转换、实战录像或联网战斗验收。此探针只证明原资源在Godot可导入并实际播放/变形，源Unity没有运行。

## 重现

```sh
python3 tools/restore_unity_runtime_models.py
python3 tools/restore_unity_runtime_models.py --check
DOTNET=/path/to/dotnet GODOT_BIN=/path/to/Godot_mono \
NUGET_PACKAGES=/path/to/installed/packages \
python3 tests/UnityRuntimeModelProbe/run.py
```

探针无下载、无安装、无GUI、无服务器，临时输出留在被忽略的 `.runs/`。改变源JSON或模型后必须重新复验，不能沿用本次通过结论。

## 下一切片边界

本阶段不恢复战斗特效组件，待本切片备份后另行恢复。已知边界继续保留：1038与1001原VFX为空；11027空Sprite引用与未支持stretched/random分布需fail-closed；11033仅组件展示，不能宣称缺失光环逻辑已恢复；11254仅源NPC箭弹探针；11036缺XftWeapon脚本/确切资源绑定不能近名代换。
