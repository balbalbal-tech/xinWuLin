# NEW 六任务组件：未接入游戏

本目录记录2026-10-29环境恢复后重新实现的独立组件。现有四任务客户端、服务器默认模式与存档不变。新Core/Store采用独立命名空间和程序集；没有注册Host/客户端入口，没有迁移旧存档。**不是六任务已经可玩。**

## 新规则与来源边界
1206/1209要求本角色真实1205/1208完成回执。NEW Guide2采用已发布1203实现派生的map1坐标(-34.79999923706055,0,-10.699999809265137)、服务端完整3D距离≤1.5m、单用显式确认和10秒能力有效期；不是等待10秒自动完成。Guide访问为0XP，提交650仅由同根唯一奖励事务产生。独立原worlddb地标重新解码和原GS363完成生产者尚未得到证明。当前载入的owned NPC源显示conditionType8/Guide2、对应前置及650奖励，不能称原GS服务端逻辑已恢复。

## 已实际验证的窄边界
纯Guide proof helper 34检查通过（原32加2个Contracts能力字段检查），FakeAuthority不是实际Store。首次三源切片编译因未使用的cap字段CS0649失败，修正测试而不抑制warning。新Core10源和Store15源完整编译均0警告0错误；Store嵌入level-table.bin与已发布源逐字一致。新来源绑定器24检查通过，真实新Core.Load解析完整六任务canonical 87d3d638…（BOM/CRLF/根属性顺序等价及语义负例）；实际Store两职业fresh Create/Read/Dispose/Open共24检查通过，marker/aggregate/commit均schema9且重开原根字节不变。仅genesis，尚无本代Guide访问/650完整生命周期、故障/重hash历史恢复验证。过去丢失环境的104×2等结果不属于本代。

## 可复现项目
- `dotnet run --project tests/GuideSixProof.Tests/GuideSixProof.Tests.csproj -c Release`（无资产或包需求，期望34；repo-relative项目已实际通过34检查）
- `dotnet build server-business/GuideSixQuestCore/core/GuideSixQuestCore.csproj -c Release`
- `dotnet build server-business/GuideSixManualLevelAggregate/store/GuideSixManualLevelAggregate.csproj -c Release`

Helper项目显式链接真实GuideRootProof源和测试专用已发布Contracts切片，不引用产品Core程序集、不制造Store假结果。新Store引用实际现有依赖，level-table.bin复用旧组件已发布资源；不会覆盖旧Store。最终repo-relative布局已在独立私有目录实际完成Store依赖图及helper项目编译，均0警告0错误；helper34实跑通过（22.93秒，约4.46MB私有产物）。level-table.bin实际嵌入5281字节，SHA256为7966e93cca571e0a9601e0bf4e669813dd67a7eb2e27c0eb5bec4a2eaef415b9。

后续门禁：保持当前已验证完整六任务canonical及disabled fresh创建配置；真实两职业Talk/Kill前置→Guide访问→650提交、完整根故障/重开/重hash篡改负例。之后才考虑显式新的Host/UI模式。不要修改现有server.bat/client.bat或默认泉州出生设置。

## disabled配置
`config/new-configured-world/guide-six-fresh-career2.new.v3.json`及career3均`enabled:false`，且没有Host入口读取它们。部署identity为`87d3d638fb9aac589473a10f2864d74e7ce5eb0c634d2bdc6caa6580958658cd`。实际Store测试只在内存开启独立测试副本。真实profile：career2=`85079071dabe058bda11dc45786647ec3b65313cfb522c48bcc5c87642b37f76`，career3=`105e430e159d23e111cbc00e55f7637ecfd96f755814492df4f0c8e3fc81e678`。来源绑定器四任务投影只供既有校验与展示，绝不能用其identity创建六任务Store。

## 产物边界
早先实际来源解码/Store genesis smoke使用隔离Core `47000b80…` /Store `8ab9a88a…`；后续repo-relative完整编译生成Core `6b69d58e…` /Store `1fb0d05c…`。源逐字一致，但不把早先运行重新冠名为后续DLL已运行。来源绑定器先在独立组件内引用实际已有Shared验证；随后包含该文件的完整Shared209（原208+1，另3生成源）真实默认glob编译通过，0警告0错误，163SDK引用及9嵌入资源精确保持（5.29秒）。新Shared DLL SHA256为891914335264c566e39dbace05262bb20ba778a3fb11420c28f009a7f61299f5。尚未进行新增Guide六任务的完整Host/UI组合验收。Helper34、binder24和Store genesis24是三个不同范围，不合并声称82个游戏验收。Windows终端/游戏UI未实测。
