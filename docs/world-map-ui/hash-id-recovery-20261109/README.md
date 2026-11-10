# 恢复历史精确出生点查询候选

首次运行失败，详情见下文。旧 map-zoom-center 的未提交候选提供 #25 地图别名、实体:#123 全局出生点精确查询、本图 #123 精确查询。前者与当前 map:/地图:语义重复，后两者当前缺失；直接回退旧文件会丢失原型查询及现代View行为，因此仅提供窄patch。

当前Catalog增加#分支，WorldMapEntityQuery增加严格1–10 ASCII数字、非零uint解析和spawn分支；现有map:/地图:、原型查询、裸数字/名称规则保持。现有EntitySearch无需改动，继续保留地图/角色过滤及原行身份。View仅两行tooltip变化，不触事件、owner、权限或请求。unknown入口候选保持冻结，本候选View基线尚未包含unknown patch，整合必须按窄hunk合并，不能复制整文件。

准备新的轻量纯目标，移植旧62个行为断言，再运行现代36断言。仅当前Catalog override和当前EntitySearch，不编译旧Client，也不执行旧fullClient目标。历史fullClient OOM失败保持不变，历史结果不作为本候选通过证据。待授独占窗口后拟使用原guard 60s/group384MiB/process320MiB、preflight2415919104B/stop2281701376B、32MiB和原runtime.lock。

## 首次执行（保留失败，不自动重跑）

旧62断言和现代36断言通过；新增6断言前的fixture构造触发ArgumentException world_map_npcs，未达到104通过。exit134，bounded_failure=null，3.01秒，group314324KiB/process163416KiB，无资源触限。源码和生产基线前后pins一致，runtime.lock已释放。原始日志见first-01.log.txt及result/disk记录。该结果不代表候选整体验证通过，不影响旧完整Client冻结状态。

## 两字段夹具修正

first-01.Program.cs.txt保留首测完整Program，与candidate-pre-run-sha256.json对应。fixed-02仅在新增prototypeRow补EntityId=1及64个ASCII十六进制a组成的synthetic来源hash；这是受控测试数据，不声称原版来源证明。没有更改生产override或旧98断言、未减少新6断言。精确差异见fixed-02-fixture-only.patch。

静态核对Catalog全部构造门：revision非空；单图ID25/名称非空且唯一；portal集合空；两实体MapId25存在，SpawnId555/123非零且二元键不同，名称非空、坐标均有限；SourceNpc行Monster默认false、EntityId1/PrototypeId123均非零、来源hash64位ASCII hex。Monster行SourceNpc默认false，不触发SourceNpc附加约束。预算不变；修正版执行结果如下。

## fixed-02结果

同一轻量纯目标的两字段夹具修正版通过104项：旧62 + 现代36 + 新增6。0 warning / 0 error，exit0、bounded_failure=null，2.76秒，group315744KiB/process167944KiB，无资源触限。原60s/group384/process320、磁盘阈值和32MiB cap未变，输出峰值569344B。生产基线、非Program候选与修正版Program前后pins均一致，首测原Program匹配原hash，runtime.lock结束后实际获取/释放确认空闲。

证据为fixed-02.log.txt、fixed-02.log.result.json、fixed-02.disk.json。首测失败保持原样；本结果仅当前纯查询逻辑，不是原生View文字/指针、完整Client或服务器验收；生产patch尚未应用。
