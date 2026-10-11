# GS38 韦陀拳：独立动作、ready 与 hit 组件

本批交付 22 个已编译、执行的源码/场景/资源/纯测试文件，基于 `9448a216`。既有角色模型、公共曲线读取器与其他技能代码不重复复制。

## 实际验证

同一轮新构建的组件结果（两个独立纯测试程序集，以及同一新 Client DLL 的两项原生测试）：

- ready 纯测试：642 项。
- hit 纯测试：138 项，包含真实生产解析器、14 个原始七列曲线关键帧、曲线取样及拒绝反例。
- ready 原生测试：197 项，显式推进 source clock。
- hit 原生测试：151 项，包含 154 个原始法线的 Godot 4.6.3 uint16 八面体存储回读、9 个既有模型资源、13 组固定 source-time 观察。
- 独立自然 `_Process` 观察共 199 帧样本；动作结束时实际 age 为 1.002204 秒，两个效果根最终 age 为 1.5 秒，清理后等待 3 帧并验证释放。这不是硬实时保证。
- 三次编译均为 0 warning / 0 error；523 个实际手写编译源、4 对 PE/PDB 与 20 个运行输入前后身份一致。七个进程阶段均自然 exit 0。

原总结果仍是 `success=false`，原因是结果消费器把合法 JSON token `-0` 解析成整数 0，误拒四条原始法线。保留该结果，另用只读审计纠正：仅十进制零的正负号可等价，权威 `sourceBits`、packed uint16 和实际/期望回读位保持逐位严格。原 profile 直接重算的 154 条 source bits、全部帧/资源/自然寿命与产物身份均通过复核。详见 `RESULT.json`。没有重编或重跑来替换这份证据。

第一轮 hit 在 2 项后因派生 profile 少了三个曲线字段而失败，也保留为历史。修复恢复原 YAML 的 weightedMode / inWeight / outWeight，未填默认权重；共享严格读取器未改。新增纯测试在进入 Client build 前实际调用完整生产解析器。

## 范围

恢复来源为原 1011 动作/ready 与原 10025 `$hit/0` 的七层 hit 预览。`go` 资源仍未闭合。本批是独立组件测试，尚未接入真实地图施放、Host、receipt 或 AdventureView；没有恢复怒气/连击玩法，也没有渲染像素一致性结论。粒子随机、shape、旋转与 mipmap 使用已注明的 NEW 兼容实现，不能推导 Unity 粒子随机序列完全相同。

本批不会增加已在真实地图施放过的技能数量。

## 复现

需要 .NET 8 SDK 和 Godot 4.6.3 .NET。从仓库根目录执行。下面的纯项目 NuGet 配置是仓库既有 `tests/CombatTestFeedbackNuGet.Config`，112 字节，SHA 与本次执行配置完全相同。

```sh
dotnet build tests/CombatTestWeituoSource/CombatTestWeituoSource.csproj -c Debug -t:Rebuild --configfile tests/CombatTestFeedbackNuGet.Config
dotnet tests/CombatTestWeituoSource/bin/Debug/net8.0/CombatTestWeituoSource.dll

dotnet build tests/CombatTestWeituoHit/CombatTestWeituoHit.csproj -c Debug -t:Rebuild --configfile tests/CombatTestFeedbackNuGet.Config
dotnet tests/CombatTestWeituoHit/bin/Debug/net8.0/CombatTestWeituoHit.dll
```

两个纯项目都直接链接仓库内的真实生产源，输出目录包括各自 profile 与 golden 文件，不需要额外 NuGet 包。hit 项目链接 `WeituoHitTimeline.cs`、`WeituoHitSourceData.cs`、既有 `UnitySourceCurve.cs`；ready 项目的依赖已列在实际 csproj 中。

Client 需先完整编译。本次用本机 Godot 4.6.3 官方 `GodotSharp/Tools/nupkgs` 作为包源；将其配置为你本机的 NuGet 配置路径，再执行：

```sh
dotnet build client/Jianxia2.Client.csproj -c Debug -t:Rebuild --configfile "$GODOT_OFFLINE_CONFIG"
mkdir -p artifacts/weituo
JIANXIA_WEITUO_SOURCE_RESULT="$PWD/artifacts/weituo/ready.json" godot --headless --audio-driver Dummy --path client res://QA/WeituoReadySourceProbe.tscn
JIANXIA_WEITUO_HIT_RESULT="$PWD/artifacts/weituo/hit.json" godot --headless --audio-driver Dummy --path client res://QA/WeituoHitSourceProbe.tscn
```

`GODOT_OFFLINE_CONFIG` 应指向包含上述官方本机包源的配置文件，`godot` 应为该版本的 .NET 可执行程序。输出环境变量接受完整文件名，父目录应预先存在。纯结果在 stdout 的唯一 `WEITUO_PURE_RESULT` / `WEITUO_HIT_PURE_RESULT` 行；原生同时输出 `WEITUO_NATIVE_RESULT` / `WEITUO_HIT_NATIVE_RESULT` 及 JSON 文件。

四个 profile/golden 文本需保持原字节。两个生产 profile 与 hit golden 内嵌 SHA 校验；ready golden 使用 615 个语义样本校验，本次执行器另校验其原字节 SHA。四个文本的 checkout 保护由 `.gitattributes` 明确列出。

`SOURCE_IDENTITY.json` 列出 22 件交付物、原始来源、既有依赖、523 个实际编译源及全部产物身份；不含账号、私有存档或本机绝对路径。
