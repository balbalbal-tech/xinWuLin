# GS configuration foundation: standalone C# plaintext reader

本小片把已冻结的 KIniFile / KTabFile 明文字节语义移植为自写 C# 模块。它接收原 bytes，提供只读 getter，不做整文件转码，不选择文件后端，不挂载包，不启动服务。原 GS / Lua 未运行。

## 结果

- Debug 和 Release 独立构建均为 0 warnings / 0 errors；各通过 **953 checks**
- 65 个 SHA 固定 Python 参考案例、605 个操作、72 个 hash 向量
- 6810 个 table cell / status / capacity 组合与 Python 输出的逐字节摘要一致；这些组合由摘要整体核对，不冒充 6810 次独立断言
- 4 份共 1094 字节的原非秘密配置均再次验证原 GS commit、Git blob 与 SHA256
- 固定 seed 的 40 个额外字节表边界案例、输入/输出防御复制、溢出和资源限制、100 次并行只读访问
- 两次生成 golden vectors 的字节完全一致

这些是我们自己写的 C# 与静态转写之间的交叉核验，不能替代原 GS 动态等价证明。没有读取或保存部署账号、密码、地址、连接值或 KAes 密钥。

## 原证据和命名

原 GS pin：`5988037fa7f800370581c30c23d3b12a37655a9c`。

依据已合入的 [配置字节契约](../../gs-server-authority/config-loading/CONTRACT.md)，参考提交 `bf6cf753d59ce984304571603775bbe483988991`。Python `config_reference.py` SHA256：`b07c8b768615f6d22ed45d273975fd0d91ab8e716cf0472998f13a5d1909a9c1`。

KIniFile / KTabFile 是动态符号确认的原类名。公开方法、结果类型与数量属性均有 `Recovered_` 前缀，表示语义别名；不伪称已恢复原 C++ 方法或成员名。C# 命名空间为 `Recovered.GS.Configuration`，独立项目为 `Recovered.GsConfiguration.csproj`。

## 构建与运行测试

从合入后的项目根目录执行，使用既有官方 .NET SDK 和离线 NuGet 配置：

```sh
export DOTNET_PROCESSOR_COUNT=2 DOTNET_GCHeapHardLimit=0x20000000
"$DOTNET" build tests/GsFoundation.Configuration/Recovered.GsConfiguration.Tests.csproj \
  --configuration Release --disable-build-servers -m:1 \
  -p:UseSharedCompilation=false --configfile "$NUGET_CONFIG"
"$DOTNET" runtime/gs-foundation/config/bin/tests/Release/net8.0/Recovered.GsConfiguration.Tests.dll \
  tests/GsFoundation.Configuration/reference-vectors.json
sha256sum -c docs/gs-foundation/config-dotnet/FROZEN.sha256
```

SDK props 导入之前已经设置产物路径。模块与测试的 `obj` 分别位于 `runtime/gs-foundation/config/obj/module`、`obj/tests`；`bin` 同理。没有依赖外部 NuGet 包，也不生成 `server/**/obj` 或 `tests/**/obj`。

C# 测试只运行自身 DLL 并读取固定 JSON，**不启动 Python 子进程**。需要重新核对 Python oracle 时，单独执行我们自己的生成器，再比较输出；不要覆盖原参考代码：

```sh
python -B tests/GsFoundation.Configuration/generate_reference_vectors.py \
  --reference-dir docs/gs-server-authority/config-loading \
  --output runtime/gs-foundation/config/regenerated-vectors.json
cmp tests/GsFoundation.Configuration/reference-vectors.json \
  runtime/gs-foundation/config/regenerated-vectors.json
```

生成器在 import 之前校验参考 Python 与四文件 fixture manifest 的 SHA256。所有随机边界由固定 seed 产生。JSON 的 SHA256 为 `cf25330df45306f8d3c6313797194bb8a56a3f0075066f5ab5be141503ce7dec`，C# 测试启动时也固定校验。

## 明文范围与接线边界

`KTabFile` 构造要求调用者显式提供 `Recovered_TableInputForm.ConfirmedPlainBytes`。`Unknown`、`RequiresOriginalPreTransformation` 及未定义枚举值立即抛出 `NotSupportedException`，即使输入表面看似明文也不放行。此枚举是 NEW 调用契约，并不能自动证明任意传入字节的来源；后续调用者须根据可验证的原加载选择器决定。

原 KTabFile Load 的条件性前置转换仍未实现。后续独立静态补证已定位 `0xf5a159 -> 0xf76124`，该 selector 引用 `KAes::m_bInited`、`m_bDecodeMode`、`m_vDecodePathVec`，并在 `0xf761af` 用 strcmp 精确匹配路径；这只是需继续验证的选择依据，不是完整解密/Load 算法。本模块不读取转换密钥，不调用或猜测该算法。

文件定位、root 约束、loose/PAK 选择和包间优先级归独立 filesystem 模块。当前构造函数不接受文件路径、流或 archive 对象。自写服务器尚未接入本模块，现有历史 runtime 和 CSV 未修改。

详细接口与 NEW 安全边界见 [API.md](API.md)。冻结名单为本目录 `FROZEN.sha256` 列出的 11 个文件加该 manifest 本身，共 12 个文件；`runtime/` 全部排除。
