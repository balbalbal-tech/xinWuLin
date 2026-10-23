# 显式源 NPC 视觉能力与证据 pin

本批修改生产 SourceVisualCatalog、服务器 SourceWorldStartup 和客户端 MobileSourceWorldLaunchOptions，不是独立诊断替代运行代码。

## 版本与能力

- 原 schemaVersion=1、固定 evidence hash、monster_、idle/run/attack/hurt/death 五动画及原9项资源闭包保持不变。原2参数 Load 只允许这一旧证据。
- 新 schemaVersion=2 的 config 与 evidence 必须同版本。每个 clientDescriptor 明确写 presentationKind，严格为 MonsterFiveAnimations 或 FixedIdleOnly。
- MonsterFiveAnimations 仍要求 monster_、五动画、prefab/material/mesh/texture及对应动画原资源。
- FixedIdleOnly 要求 npc_、仅idle、prefab/material/mesh/texture/animation:idle。不是因为某个NPC ID命中分支；不凭文件名自动授予能力。
- prototype/model行摘要、资源路径/blob、映射精确身份、来源pin、全映射覆盖、缺项拒绝等校验均保留。未知能力、混版本和缺字段拒绝。

## 真实加载入口

共享新重载为 SourceVisualCatalog.Load(configBytes, evidenceBytes, expectedEvidenceSha256)。expectedEvidenceSha256 必须来自显式部署输入，不能从待验证 evidence 或 config 自行取值来完成自证。

服务器启动 JSON 可增加 visualEvidenceSha256。省略时走旧2参数加载，仍只信原v1证据。

客户端可在原有隔离profile参数上增加 --mobile-source-visual-pin <64位小写SHA256>。原 --mobile-source-visual-evidence 仍是证据文件路径。两者名称没有前缀重叠，避免现有严格参数解析把正常输入误判为重复。

双端必须使用同一配置及同一证据pin。现有 SourceWorldIdentity.VisualCatalogSha256 钉住config，而config.evidenceSha256等于显式pin；因此能力无需另加wire字段，协议身份/epoch/generation/actual roster约束继续生效。

## 不包含的内容

本批不提供新NPC mapping、不发布合成模型、不新增运行UID、不开放任何新地图。原 SourceNpcRoster 的map8门控未放宽。旧npc_10070诊断仍标记originalWorldDbReverified=false，不提升为正式来源绑定。

后续固定创建必须有真正typed fixed plan与固定来源身份。目前 SourceWorldPopulation 只迭代动态Attempts，Startup模板名取动态Sorts，wire实例来源字段仍是AttemptIdentity；这些不通过把固定NPC假装动态来绕过。

客户端资源/actor消费由配套独立候选提供，必须与本共享enum/property一起合入。旧客户端没有此能力消费时，不应只发布新配置宣称可显示。能力不等于战斗/任务行为授权。

## 测试状态

新增 tests/SourceVisualCapabilities，12个直接调用生产parser的C#测试，全部使用明确合成的身份/资源数据，不可部署为真实mapping。覆盖两个显式能力、无新pin、错pin、缺/未知能力、错误资源前缀、额外动画、缺原资源、缺映射、混版本、v1不可替换证据。

本轮没有运行 dotnet 编译或这些C#测试，也没有启动游戏；只能报告已编写和静态审查，不能报告12项执行通过。用户或后续获授权构建可运行：

    dotnet run --project tests/SourceVisualCapabilities/SourceVisualCapabilities.Tests.csproj

原地图配置、现有43分片、已有v1证据与wire格式均未改动。

## 客户端 v3 闭环边界

联合候选包含上游 New_OrdinaryRenderProjection 的显式能力分支，必须与 actor 单 creation 隔离一起发布。仅完整82和删除83链路：通过身份、静态属性和合法移动路径检查的 FixedIdleOnly Moving/Dead 状态可到达隔离，不能在上游提前变成整场景失败。未扩展动态 observer 序列能力。Source模板、证据、hash或资源错误仍走原严格校验。不得发布先前仅两客户端文件的v1/v2候选。
