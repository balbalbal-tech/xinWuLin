# 因陀罗雷印破 Ready：独立第二批增量

本批仅补 GS51 / Unity11058 的原 `sfx_sl_skr2008_sf|true|self` Ready。不得覆盖上一批普通服务器、装备、MP65、冷却、伤害、声音或动作契约；不新增网络消息、不触发本地伤害。交付是专属 partial、源资产、可重跑导出/测试，以及单独的 `INTEGRATION_HOOKS.patch`。当前普通链的集成负责人负责公共 hook，不能直接覆盖公共控制器整文件。

## 恢复范围

原 prefab 共 6 个 ParticleSystem。本次恢复 guangdai1..4 四组，每组 burst 2，总计 8 个原网格粒子，不是四个静态替代圆环。两组 builtin 材质系统未实现；原文件两组的 maxNumParticles 均为 0，因此本次不为它们臆造可见粒子。完整 Go `sfx_sl_skr2003_hit|false|targetpos`、原 missile/sub201 仍未实现，不能把 Ready 的成功算作 Go 已恢复。

源仓库固定 [balbalbal-tech/jianxia2 @ 10997606](https://github.com/balbalbal-tech/jianxia2/tree/10997606fbcb870f23762487239e6a5fa9f7db72)。九份原文件及 SHA256/Git blob 保存在外层 evidence/source/MANIFEST.json；导出工具先逐个校验原 Git blob，再解码，不执行原客户端或原 GS。

- Prefab：`Assets/AssetUse/Effect/sfx_sl_skr2008_sf.prefab`，317408 字节，Git a78032184d2c8311f5cc8a381f9f895da4aa7d32。
- Mesh：`Assets/Mesh/sl_skr2002_huxing_0.asset`，4750 字节，Git 97bc95424c71c09c37dfab1e674d426ba973c344。15 顶点、24 索引、8 三角形；保全原 720 字节 vertex buffer 与 48 字节 index buffer 哈希。仅进行现有 Unity→Godot Z 反射和三角形绕序变换，无重采样或替代图元。
- 材质 `因陀罗雷印破B.mat` GUID 6462fa0fb0ce0554eb0d51c8a13fcd9c → `因陀罗雷印破B.png` GUID a62bf01c29ef8b84c8631ab30bb62b19 → 原 `UnlitTransparent.shader` GUID 90273b91ae034497a243136ba05af062。原 PNG 5987 字节 SHA256 657ba633b8136def938b49fc98c73e6a62a6a0481d970f631aa68aa4c95e54f6，运行时严格校验。
- 原 Shader 为透明混合、双面、不写深度，不接收顶点 COLOR。因此虽然粒子源配置含 startColor 和 ColorModule，本实现不擅自乘入它们或添加淡出；采用原白色材质默认 tint、UV ST=(1,1,0,0)。八个实例共享一个源 Mesh/ShaderMaterial/Texture，结束统一释放。

## 已审计源参数

四组均为无循环、无预热、延迟 0、burst time 0/count 2/cycle 1/probability 1、rate over time/distance 0、capacity 2、生命周期 1 秒、初速度 -0.5、初尺寸 2.5/2.5/1.8。原根 EffectInstance 时长 1.5 秒。形状 Cone4，角度 13.36°，半径 0.0001，厚度 0.9，arc 360°/BurstSpread3，源 shape Euler(-90,-90,0)。每组原父链四元数、各自三轴 startRotation 全量保留。

Force=(0,0,2) 且 inWorldSpace=1；三轴 RotationModule 角速度=(0,-6.283185,0)。SizeModule 单轴曲线乘三轴初尺寸，倍率 1.5386134，两个源 Hermite key 全保留，不换成线性缩放。原 Renderer Mesh4、Local alignment2；原 prefab sorting order8 由原 SpellEffect.OnSfxLoadFinish 的 modle/0 覆盖，本实现沿现有 SourceRenderOrder 路线。

特别注意：`moveWithTransform=0` 表示 Local simulation，而非 World。Unity 官方编辑器把此序列化属性绑定到 simulationSpace；枚举 Local=0、World=1。因此粒子随 self 根的平移，世界力仍按世界轴施加，二者不能混为一谈。依据：[Unity 官方字段绑定](https://raw.githubusercontent.com/Unity-Technologies/UnityCsReference/master/Modules/ParticleSystemEditor/ParticleSystemModules/InitialModuleUI.cs)、[官方粒子枚举](https://raw.githubusercontent.com/Unity-Technologies/UnityCsReference/master/Modules/ParticleSystem/Managed/ParticleSystemEnums.cs)、[2019.4 Shape Module](https://docs.unity3d.com/2019.4/Documentation/Manual/PartSysShapeModule.html)。

源解析 `self` 没有附带骨骼名，NoRotation 默认为 true：挂接现有 male1011 的真实 model origin，跟随当前位置但不随角色朝向，不新建角色/代理骨骼、不争第二个动作 lease。Godot TopLevel 仅用于显式施加计算后的世界姿态，并不等同于把源 local simulation 改成 world simulation。

## 明确的 NEW 兼容边界

原 autoRandomSeed=1 没有可恢复的逐次 native seed。使用具名 `NEW-indra-ready-hash-annulus-burstspread-cone-v1`，固定展示 seed51002008，圆环面积采样和相对两条 BurstSpread 射线；不读取时间、角色/目标 ID 或战斗随机账。源半径、厚度、锥角与负速度全部参与计算。不能宣称与 Unity native PRNG 的逐粒子位置逐位相同。

位移采用按绝对 age 的解析式 start+velocity*t+force*t²/2；三轴旋转/尺寸按源参数采样。它是显式 NEW 粒子积分兼容实现，不声称重建了 Unity 引擎内部积分器。贴图 mip 生成/采样沿当前 Godot 兼容路径，非原 importer 像素级同一性。未提供人工视觉截图或 GPU 像素等价证明；headless native 测试验证实际 Actor/ArrayMesh/Material/姿态/生命周期。

## 入口与生命周期

- 188 仅准入，不预测特效。实际匹配 193 才启动一次；错误 owner、旧回执、重复 193 无效。
- 重用现有 Tumo 控制器 Advance 时钟。粒子 1 秒不可见、根 1.5 秒释放，不制造 195/197，不提前退休施法序列。
- 匹配取消 197、作用域退出、角色/模型树退出、无效原点立即撤销本 owner 资源；无关取消不能删当前特效。正常 197 保留已确认尾效语义。
- 源哈希/资源失败时 VFX 单独 fail-closed，不用替代网格，不阻断已经准入的动作/声音/伤害。
- 本批没有改最终普通 TCP 基线；旧第一批 32 项探针的两条 Ready 预期在本批专属 QA 中更新为“8 个原 Ready mesh、195 不新增未闭合 Go”。

## 复现

在包含第一批 GS51 普通链的工程根目录，复制 overlay 专属文件，然后由公共入口维护者审阅并应用外层 hook patch。不要复制本组用于验证的公共整文件。

```sh
python3 tools/export_indra_ready.py /path/to/evidence/source client/SkillVisual/Indra/Source/indra-ready.json --check
dotnet run --project tests/IndraReadySource -- client/SkillVisual/Indra/Source
dotnet build client/Jianxia2.Client.csproj --no-restore -m:1
# 使用当前已安装 Godot Mono，指向同一 client 工程。
godot --headless --path client res://QA/IndraReadyPresentationProbe.tscn
godot --headless --path client res://QA/IndraPresentationProbe.tscn
```

验证日志与最终 DLL 哈希由外层 evidence 记录。原始导出逐字节复现、31 项纯源/时间线测试已通过；原生测试最终状态以该批 VALIDATION.json 为准，不把探针测试等同于真实 TCP 或用户手动游玩。
