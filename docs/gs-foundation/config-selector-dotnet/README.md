# C# table selector: plain / unsupported classification

本小片将已验证的 GS 只读表选择状态机移植为独立 C# 模块，为以后表 catalog 提供分类。它不叫 KAes，也不实现 cipher、文件加载、包挂载或服务入口。输入是明确观察的原 bytes、可信预期 hash 和查询路径 bytes；没有磁盘、网络或原 GS/原库调用。

## 结果与来源

- Debug / Release 独立构建均 0 warnings / 0 errors，实际原包参与的测试各通过 **285 checks**
- 两份 SHA 固定 Python 参考生成 36 案例 / 39 步，覆盖前阶段全部 20 项 control-case 的已证行为与安全边界
- 实际 `settings_s.pak` 成员与原 loose Git blob 独立一致性验证；Switch、Count 和 38 个允许路径均与已冻结原字段投影一致
- 未知状态/来源、观察不足、失败重试、成功缓存、工厂 flag 固定、空表/短读、预算、防御复制与无自动重载均有测试
- oracle 两次生成字节完全一致；C# 测试不启动 Python 子进程

原审计：[KTab selector](../../gs-server-authority/config-selector/README.md)，参考提交 `dbdf1043f79fb050ec18a28dabc86796e448d967`；原 GS pin `5988037fa7f800370581c30c23d3b12a37655a9c`。

固定原 `xx_config.ini` 的 loose 文件与 PAK 成员同 blob `1b732fe27f3febfd19621116fbdcd190c7f61bcd`，1717 bytes，SHA256 `56c8078171fb3578f5d9aeae90b8382eaf51428d16a9a6414fa007ee27a495e5`。其中 Switch=0，因此已证冷态走 plain；模块不把“文件名是 txt”当作明文证据。

本项目保留的 oracle **只有合成配置**，没有原 xx_config 正文副本。实际原包测试从已固定包读取成员到内存，核验后仅让模块保留允许字段投影和 hash；没有导出正文、注释、密钥或无关字段。

## 使用边界

命名空间 `Recovered.GS.ConfigurationSelector`。全部公开类/方法是 `Recovered_` 语义别名，不声称恢复了原方法名或实现了 KAes。

1. 创建 selector 时必须显式选择 `ProvenColdStart` 或 `UnknownWarmState`
2. 已证配置 open 成功：用 `Recovered_SelectorObservation.Recovered_FromOpenedBytes(rawBytes, expectedSha256)` 取得 immutable 字段投影；它复用已提交 KIniFile，只调用 `[Main]/Switch`、`[FilePath_X]/Count`、`X_i` 原 getter
3. 已证 open 失败使用 `Recovered_KnownOpenFailure()`；未知来源使用 `Recovered_Unknown()`，不能把未知值伪装成“缺文件”
4. `Recovered_EvaluateLoad` 消费最多两个显式观察，模拟 factory 与 stream 两次 lazy init。缺少观察返回 UnsupportedObservationBudget，不暗自补 missing
5. 成功后缓存，不消费后来多余的观察、不自动重读配置、不公开 reset/reload。factory 选定 flag 后，stream 重试不能反改当前 flag
6. 已证需要转换返回 UnsupportedTransform；writable 返回 UnsupportedWritable。未知暖状态或未知观察也明确 Unsupported。空表和短读保留原提前返回次序，详见 API.md

`expectedSha256` 必须由调用方从可信原文件/包或明确批准的新配置证据取得；与调用方提交的 hash 相等只证明 bytes 一致，不能自行证明任意文件属于原 GS。不要向该 API 提交部署 servercfg 或其他无关配置。字段读取仍遵循原 KIniFile hash identity；它不是另一个通用安全过滤器或新 INI parser。

## 构建与测试

合入 repo 后，使用已有官方 .NET SDK / NuGet 配置，从 repo 根执行：

```sh
export DOTNET_PROCESSOR_COUNT=2 DOTNET_GCHeapHardLimit=0x20000000
"$DOTNET" build tests/GsFoundation.ConfigurationSelector/Recovered.GsConfigurationSelector.Tests.csproj \
  --configuration Release --disable-build-servers -m:1 \
  -p:UseSharedCompilation=false --configfile "$NUGET_CONFIG"
"$DOTNET" runtime/gs-foundation/config-selector/bin/tests/Release/net8.0/Recovered.GsConfigurationSelector.Tests.dll \
  tests/GsFoundation.ConfigurationSelector/oracle.json \
  docs/gs-server-authority/config-selector/evidence/selector-source.json \
  ../inputs/gs-packages/settings_s.pak
sha256sum -c docs/gs-foundation/config-selector-dotnet/FROZEN.sha256
```

省略最后一个包参数可以运行合成/状态测试，但程序会明确报告实际原包测试 NOT RUN。不得将那种运行宣称为完整 285-check 原包验证。

SDK props 导入前已设置 `runtime/gs-foundation/config-selector/{obj,bin}/{module,tests}`。模块仅依赖已有 Configuration 项目；Pak 仅为测试的实际成员验证依赖。staging 验证使用 runtime 下的原项目字节副本，并通过 `GsConfigurationProjectPath` / `GsPakProjectPath` 指定，因此没有写 target 或更改已冻结依赖。运行时副本、obj、bin 均排除在冻结名单外。

独立重生成 oracle：

```sh
python -B tests/GsFoundation.ConfigurationSelector/generate_oracle.py \
  --authority-root docs/gs-server-authority \
  --output runtime/gs-foundation/config-selector/regenerated-oracle.json
cmp tests/GsFoundation.ConfigurationSelector/oracle.json \
  runtime/gs-foundation/config-selector/regenerated-oracle.json
```

生成器 import 前验证两个参考 SHA；C# 启动时验证 oracle SHA。完整记录见 `validation.txt`。本小片只新增 11 个白名单文件（manifest 的 10 项加其自身），未修改其他模块或启动任何服务。
