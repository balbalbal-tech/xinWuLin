# 1206普通入口配对：最终41源验收通过

## 精确源码组合

基线为已发布selection＋修正GoTo＋世界地图最终产品3c18；父线程报告当前4612411仅文档增量。原五份冻结包提供40个生产文件；最终有序融合阅读租期2源、Open内memo3源及紧凑提示1源，明确覆盖5个原路径、增加1个新改动路径，总计41个生产文件。全部字节与实际paired stage及PRODUCT_INPUTS_FINAL41一致；相对最终union为27个修改、14个新增，其他3288个基线非测试／文档输入保持。

按依赖顺序：共享与配置3→Generic Core9→Store5→Host基础9→客户端adapter2→原UI2→普通Main／入口／launcher11。必须原子配对，不单独发布全局新根marker或默认五任务入口。

既有GoTo TaskTracker与世界地图Main接线是在最终union底上修改，未覆盖回旧版本；selection5文件保持原字节。精确Arrived／终点、严格CAS与未知操作阻断继续保留。具名Selector Join与普通Join均使用完整五任务binding，四任务投影仅供既有1204／1205协议展示使用。原Guide文案候选64ce不在本包；最终24d3紧凑提示明确追踪行仅回访上次Inspect的NPC，不是地点自动导航，来源地点坐标保留于可滚动任务正文。

## 默认入口、新根与旧数据

默认具名目录改为 `runtime/characters-ordinary-guide1206-named-v2`，通过现有原界面创建新人物。旧v1目录、令牌和角色不迁移、不重置、不删除。全局Generic根标记 `NEW-generic-root-guide1206-fresh-v2-20261030` 要求fresh；旧根即便仅完成1204／1205也会拒绝。显式SaveDirectory语义与本地token创建、路径派生保持原样。没有新BAT、外部账号或新权限。PowerShell修改仅静态核查，未进行Windows执行验收。

## 文档时间顺序

foundation文档记录显式LoadGuide1206及默认Load四任务；adapter／UI文档记录默认禁用组件。这些历史边界真实保留，不可误读为配对候选未接Main，也不可把组件测试当成最终Main通过。配对入口才调用LoadGuide1206并配合认证owner启用原UI。

## 实际证明与范围边界

- 历史40源完整Host170.14秒、Client98.45秒，8195eeee／53faacf7；其快速Main及慢读失败、09入场超时均按原字节保留，不算最终版本验收。
- 最终41源完整Host33.92秒、Client102.40秒，均零警告零错误；精确Client9fb3d85b／Hostefc4814f，两端Shared63f5682f。最终memo程序集 All31ManualLevelAggregate 0c80ee18（基础QuestStore为af8b）与独立性能测试 f017 的编译路径不同；memo三份源完全一致，不声称DLL相同。
- 基础Host、Store、实际adapter TCP、原UI合成回复证据各在所属包中，测试范围不可互换。
- 最终slow07／实际提交08／冷启动09分别102／162／28项通过，同一9fb3／efc4二进制；冷启动实际入场21.420秒，小于未修改的30秒要求。独立Store统一审计通过，旧失败尝试完整保留。
- 01–06是原8195／53fa fresh普通目录链；最终07–09承接原06未改的542份JSON。并非九段全在新DLL重跑。最终08来源650仅一次、直达旧Guide无奖励；09保留626份前缀，仅新增Entry／Resume，XP920、visit1、三个Completed及receipt均与08一致。
- Guide只读页面采用绝对300秒租期，不续租、不自动ACK；最后显式ACK获准后重新生成原10秒mutation capability，并保持完整原Before/root/scope。
- Store仅在普通Guide配置的一次Open内复用成功内容验证的snapshot（上限512）；所有后续Open重新读盘。同一次Open的重复依赖不会二次读取，不声称同Open并发外部篡改覆盖不变。旧/新同fixture双Open均值下降约43%，跨Open负测11和Store74通过；最终实际入场另有21.420秒真实Main证明；最终实际闭包0c80另跑Store74通过19.05秒。
- Windows BAT／PowerShell、GPU像素表现尚未在云端实际验证。
