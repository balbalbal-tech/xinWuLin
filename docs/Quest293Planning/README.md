# 293 少林入门：冻结283依赖后的独立整合候选v3

独立目录。仅新增 `overlay/server-business/Online/Quest293Planning/` 两份源码，不修改283、GS36、LiveRabbitPolicy、地图、客户端或BusinessServer。没有请求opcode、保存schema、任务服务实例或生产注册。

## 当前交付

- 六份固定GS文件逐字节检查长度、SHA256、Git blob，再校验293/305/257/246原表行。
- 用真实 `BusinessStore.Validate` 及已存在的283接受/完成收据与282制作消费链校验输入。不能传入一个“完成283=true”布尔值或任意奖励/库存事实来生成可用计划。
- 从当前合法存档读取库存空格和余重，拒绝不足3格或50重量。没有假设客户端提供的库存有效。
- 生成两段不可提交的immutable任务变量/经验投影：接取293、3360增加1；交付293、设置完成位并请求20EXP。整个计划绑定当前完整存档摘要、真实283完成收据、来源摘要、generation与双revision。
- 接取与交付各预览一次revision增量。计划重复生成不会保存、加经验、变门派或发收据。冷重验只承认相同合法存档。
- 所有实际293写盘及线上入口仍关闭。`RequireProductionAdmission` 无条件拒绝。

这不是“293任务已完成”，也不是已提交的293事务。完成预览建立在接取后没有任何其他状态变化的假设上，未来真实交付必须重新从已持久化293接取态构建；不得直接把这个预览序列化回OnlineState。

## 为什么是293

固定GS commit：`5988037fa7f800370581c30c23d3b12a37655a9c`。

`gtask_main.txt:248` 的293明确以305为前置，而 `gtask_condition.txt:256` 的305是 `TaskID(283,1)`。284–292是其他门派加入分支，不是少林283之后的编号连续链。293从玄慈到玄明，完成条件为空，接取/交付均要求3格/50重量。

`gtask_prize.txt:188` 的257是 `Tv(3360,1,空)`；`gtask_head.lua:1713–1722` 明确第三参数为空时累加。`gtask_prize.txt:177` 的246是 `Exp(20)`；`gtask_head.lua:1668–1674` → `globalfunctions.lua:333–342` 将20原样传到 `ModifyExp(20)`，已核Lua路径没有倍率。未运行或证明旧原生 `ModifyExp` 更深行为。

31bit打包使283对应3017的8、293对应3017的8192。接取清293位，占用第一个空任务槽，再执行257；交付清对应四组槽，置293位，再执行246。来源行和引用保存在catalog；完整六文件证据见 `verification/SOURCE_CHECK.json`。

## 运行和验收

SDK并发由主协调任务排期，获得时段后执行：

    source ../shared-game-dev-tools-20261009/env.sh
    dotnet build tests/Quest293Planning/Quest293Planning.Tests.csproj -c Release -m:1 /p:UseSharedCompilation=false
    dotnet tests/Quest293Planning/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll \
      server-business/Online/StarterStory/Resources/original \
      PRIVATE_EARNED282_CHECKPOINT_DIRECTORY \
      PRIVATE_AWAY204_CHECKPOINT_DIRECTORY MAPS_S_PAK verification/FRESH_REPORT.json

私有测试来源是已跑真实链的earned282 L1/L9/L10 checkpoint。测试将每个checkpoint复制到独立临时目录，通过实际283事务形成完成后态，使用显式测试authority/contact回调，再构造293只读计划；原fixture不修改。私有存档内容、凭据和临时副本不得进入发布包、证据包或备份。

测试区分：

- 真正通过BusinessStore全验证及冷读的283后态
- 只读293计划与重复生成/冷重验，实际库存读取
- 单独的3格/50重量和NEW EXP上限算术边界
- 篡改283/282收据、完成位、门派、经验、辅助槽和计数器均拒绝
- 任何原文件字节损坏/截断/缺失均拒绝
- 故障store、未完成whole hold、存在aggregate host callback均拒绝；planner不执行该callback

专项增加两份由真实Host操作产生的完成283/Away204私有checkpoint，一份尚未学35/36、一份已实际学35/36；仅检验此合法存档能冷读并生成293只读计划。实际玄明接触、客户端显示、293持久化事务和293之后的技能/LiveRabbit交错仍未测试。本候选不恢复暂停的GS39工作。

## 文件与依赖

只交付overlay、tests、这份说明与差异/来源报告。`tree/`是固定依赖测试副本，不是发布范围。当前从作者最后冻结的 `quest283-travel-compat-v2-20261009/tree` 重新复制到独立tree，7生产及423项来源闭包逐字节hash全核。该compat仍未发布，依赖须按序或同次提交，不允许把本候选当成可直接叠d922独立提交。来源原文件通过既有StarterStory资源加载，没有复制、改写或运行旧GS。


## 整合前像与来源

- 已发布根：d922f310b4164b2a8e97ba84bfe9db4936822ae1
- 283未发布冻结manifest：0271a1caa4a03d64c6d4e855b45a766ea0c2e9f65fd6e2da3ac181ce51988dc1
- 本tree是重新复制的最终依赖，7生产与423条输入检查见verification/DEPENDENCY_CLOSURE_CHECK.json；不是只替换旧BASE_INPUT标签
- 293两份生产源码逐字节复用独立静态复审过的返程容量修版，见verification/REUSED_QUEST293_CODE.json
- 旧296结果在旧独立candidate保留，不作为本轮运行证明

## 真实Away验收设计

测试强制读两份私有真实204/Away完成283快照：源流程包含实际TCP接引人、Ready、导航至玄慈、Host门内内部283完成。输入保持只读，仅复制到权限0700/0600临时目录，使用实际AdventureMapCatalog和完整Default worlds∪204冷读。无35/36和已学35/36分支均检查计划与冷重验、当前返程reserve，以及不改磁盘/历史。

极值测试在真实历史的临时副本中仅布置actor/player revision计数器，先通过BusinessStore验证，测试最大值边缘拒绝与恰好自身2次+返程预留通过。原任务/283/旅行收据、经验、地图、坐标不改；这不是已赚到亿万revision的证明。

恢复原计数器并确认完整前像一致后，使用真实FactionTravelTransaction执行返回，提供明确隔离测试authority回调。它证明只读预览不破坏现有283完成态的真实返回；不声称293已提交后返回，也不声称此返回测试有真实净圆接触。

当前整合状态：2026-10-09 16:41 UTC，Release构建0警告/0错误，342项专项通过，见verification/suite-01.json。全部SDK测试进程正常退出，临时私有副本清理。生产两源仍逐hash等于已审返程修版。

发布测试采用canonical tests/Quest293Planning/目录；Program.cs与342所跑源码逐字节相同，csproj仅把引用从候选../tree路径改为仓库../../server-business路径。canonical布局待发布者短构建/342重跑确认，不能把候选布局运行声称为canonical项目已执行。独立终审与已发布283v2精确前像核对仍是发布门槛。

本v3不沿用旧71依赖或其旧Away导出：来自修复283↔purebasic时间/双revision关系后的97项v2冻结包，新Away快照来源最终721实际Host组。旧293 v2树保持原样可审。
