# 全地图源配置编译及生产加载

来源固定为 `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`，复用已发布的 `tools/gs-map-source-catalog`（提交 `2dfd68d3f3bca035baff9d801ee1ea66f6d53f3a`），不是从 worlddb 猜补服务端字段。

## 本批范围

- 一个通用编译器生成 693 个 GS 地图配置，保留 318 个 server1 选中候选的区别。
- 547 个 INI 动态分类、461 个 DAT 类别、32933 个候选锚点；88 个 Name 未匹配和20个 INI/DAT 索引差异均保留，不丢弃、不补造。
- 399 个模板键保留原始54列及重复候选行。3个重复原键不合并成任意一行；GS key/hash 不充当移动端 model/prototype ID。
- 当前实际输入包含 GS100/105 的48条固定记录。源目录报告3814条已解记录为下界，另有8692条region未闭合；这些数字与本批实际载入数量分开。
- 42个纯文本 JSON 分片，每片至多128KiB，另有一个索引。运行时直接消费文本，不能只保存无法再次下载的gzip。

## 生产边界

原有 New_GsSpawnCatalogReader 已按 GS 原文件通用加载配置，本批没有用新副本取代它。`SourceWorldStartup.Load` 在存在 `populationCatalog` 引用时读取文本分片，核对源事实，并将当前地图的 `runtimePolicy` 传入实际 SourceWorldPlanner；不存在引用则保持原 GS 配置路径，不强制旧启动文件增加重复依赖。

源事实与 NEW 运行规则分开：dynamicDeclarations / dynamicRecords / fixedRecords 保持原始证据；runtimePolicy.initialAttemptOverrides 可按 iniSort 配置 requestedAttempts 和 reason。planner 的容量预算、分类 RequestedAttempts、实际 Attempts 都消费覆盖值，未覆盖则读取原 GS InitialCreationAttempts。默认全部为空，不擅自增加任何地图数量。未知分类、重复项、负数/超限会拒绝，仍受当前 Host 总计400次尝试上限及地图、投影、显示绑定和碰撞校验约束。修改数量不需要修改 C#。

生产加载对象提供 `RequireMap(gsMapId)`、原分类/点/固定记录、源模板注册表和每图 `ActivationBlockers`。未知 map ID 明确报错。未配置移动地图、未知投影、缺模型或未知脚本不回退到map8，不克隆泉州府西的怪物清单。

这一步是“配置批量生成并接入生产启动读取”，不是“693个地图已在线生成NPC”。当前世界创建仍由已有 SourceWorldPlanner / SourceWorldPopulation 和权限、容量、碰撞、地图绑定控制。本批不新增UID规则、不调用Lua、不修改原始坐标、不改碰撞规则；修改显式运行数量会改变实际生产计划，但不会解除原有激活限制。固定NPC原模型、地图投影、动态调度、未闭合源文件等须由后续通用机制消化，不能把加载成功当作实机可用。

## 生成

在源代码仓库根目录执行（输出目录必须不存在）：

    python3 tools/source-population-config/compile.py --source-catalog tools/gs-map-source-catalog --runtime-bindings config/new-source-runtime-map-bindings-v1.json --output <新的配置输出目录>

源目录每个输入先按固定 Git blob 校验。已有完整 `region-catalog.json.gz` 时追加 `--full-regions`，即可批量导入所有已解固定记录；仍保留原目录中未解析region，不会把UNKNOWN当零。当前交付数据使用48条优先地图记录，未运行完整region输入分支。

把生成的全部 JSON 一并部署到 `config/source-populations-v1`。Host项目已声明复制该目录。不能只复制manifest或随手修改分片而不重新生成manifest。

## 更新启动配置

若还是旧未迁移启动配置，先使用已有 `tools/source-map-runtime-bindings/prepare_launch.py` 生成原有 schema-2 配置；本批不覆盖该历史配方。

然后执行：

    python3 tools/source-population-config/prepare_launch.py --original <schema-2启动配置> --catalog <绝对路径>/config/source-populations-v1/source-populations-v1.manifest.json --output <新的启动配置>

该工具验证分片及原runtime binding摘要，再添加 `populationCatalog.configurationPath` / `configurationSha256`。不会覆盖输入、不会运行游戏。使用新配置的绝对路径启动。已有原配置/存档不删除。未提供新引用时明确沿用原 GS 配置通路，添加引用后缺文件、摘要错误或源事实不符则失败。

## 可调整的 NEW 数量规则

可给 compile.py 追加 --runtime-policies <策略JSON>。结构为：

    {"policyId":"NEW-source-population-attempt-overrides-v1","maps":[{"gsMapId":105,"initialAttemptOverrides":[{"iniSort":0,"requestedAttempts":0,"reason":"NEW 临时规则：暂时关闭这一分类供开发排查"}]}]}

这只是结构示例，本批未应用该覆盖。生成器不会改写任何原 GS 行，reason 必须说明与原版差异。原有计划摘要继续校验，非默认数量通常改变计划摘要；启动若因 source_world_plan_pin 退出会同时报告 expected / actual，确认期望变更后可用 prepare_launch.py 的 --expected-plan-sha256 写入新配置，不需要改 C#，也不放开完整性检查。准备工具的 original 应选尚未添加 populationCatalog 的 schema-2 配置，输出到新文件，避免隐式覆盖已钉住配置。

## 开发验证和待验收

Python单测只验证配置生成、缺项保留、来源身份、重复JSON拒绝、分片完整性和新启动配置生成。不会启动服务器、Godot或游戏。

    python3 tools/source-population-config/test_compile.py <已恢复源目录>

本轮C#未编译、未进行云端实机功能验收。用户验收时需先编译Host，并按上面生成新启动配置。不能把此前其他提交的Host编译通过沿用到本批。

本批生产变更基于地图绑定提交 `78f340e793175628d1a0b2868c65accebc508030`。如果合入其他checkpoint，Host.csproj中其他新增资源引用必须保留，不得用本文件整块覆盖丢失装备资源。
