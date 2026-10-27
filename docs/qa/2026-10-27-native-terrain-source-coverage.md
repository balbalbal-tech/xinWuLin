# 原始地形与源角色抽样验证（2026-10-27）

状态：**23 个 native 分批全部通过**。只更新验证记录，不修改运行时源码。

## 基线与覆盖

- 审阅时后继主线先后为 `9668219c3be05da7519467aca06b2c460ef1dbf8`、`0742a55bd6811445f365664bb756e22ca327e631`（resource12于2026-10-27 19:32 UTC发布）；本报告**不是这些后继代码的重新整体验证**。
- 本轮 C# 基线：`60811ff1fa20641ab068d473035416667b6dc7cb`；`797fc30` 仅后继启动脚本/文档。Client `92ebc9eb…` + Shared `a7d7425e…`。
- 上述已测历史组合实际覆盖 **27 个 native 地图、85 个源角色样本、1611 项断言**。这是抽样，不是所有 NPC/怪物验证。
- 已准入31图 =29 native +2 NEW point-road（168/170）。本套 native 断言不包含后两图；189配置记录/150未转换项不是可玩地图数量。

|组|地图|NPC/怪物样本|断言|状态|
|---|---|---:|---:|---|
|成都|2|16 /0|217|实际通过|
|串行三图|25,134,12|18 /4|329|实际通过|
|A|4,7|2 /5|130|实际通过|
|B|14,9,105|3 /4|149|实际通过|
|C|36,71,67|3 /2|125|实际通过|
|D|41,86,107|3 /2|125|实际通过|
|E|39,93,22|3 /3|137|实际通过|
|F|37,8,33|4 /2|137|实际通过|
|G|34,27,38|3 /2|125|实际通过|
|H|3,1,29|3 /3|137|实际通过|

### 较早的两图证据不冒充本次92eb组合

|地图|源角色样本|断言|实际 DLL 基线|
|---|---:|---:|---|
|35|10 NPC +6怪物（总601中16个）|146|Client `932425af…` /Shared `9eb0d070…`|
|5|2 NPC +10怪物（总828中12个）|126|同上|

合并历史与本轮可记录 29 个不同 native 地图有实际地形+角色抽样证据、113 个样本；**不能写成这些地图全部由同一DLL或最新main复验**。

## 实测的内容与剩余问题

- 本次92eb的27图验证实际 MapLoader 原地形/凹网格碰撞体、draw/sprite数；源ID/名称/角色/原始XYZ/朝向；实际 ground/nav；模型结构和显式fallback；清理、重挂、epoch失效与节点/资源集合退场。本次92eb组合还检查实际 viewport 下的程序化NPC选取；怪物不能被NPC picker误归类。
- map5/35较早证据仅保留各自receipt的实际地形、源坐标/身份、ground、Wulai结构及清理范围；不能补称当时做过新增选取/epoch/朝向断言。
- 23图47个实际通过样本含4个已有证据的真实Wulai绑定、42个unknown fallback、1个已知绑定缺资源fallback。Wulai替代不等于恢复原NPC/怪物外观。
- 本次92eb组合已实测 map4两怪、map7一怪、map12卫兵共4个 ground miss/native-nav外点；源Y=0原样保留。较早map5另有8怪同类实测。没有移点、伪造地板、放宽Contains或宣称已可攻击。
- map4铁甲虫100013760/女剑客100014014、map7老虎100015025到nav边界约1.205/0.513/0.258m；这是源几何诊断，不能证明短外段无墙，也不是CombatCore/TCP攻击实测。

## 运行约束与证据边界

- 只stage一套四个独立appDLL副本；14,615个原始不可变资源采用hardlink，不复制约981MB逻辑资源。B..H复用同一harness和资源，每批新进程、新HOME/DOTNET/XDG；每批120s、RSS2GiB、总private64MiB、日志1MiB。
- A保留r1正常路径130项证据；B..H使用独立r2异常清理监控。r2纯测试覆盖observer异常、Thread.start失败、selector失败，均回收自有child。RSS25ms为目标间隔，报告实际max-gap，非内核配额。
- 节点/资源集合已退场不等于WorkingSet立即归还；不外推无限串图或长期无内存保留。
- 不覆盖GPU像素/屋顶遮挡、OS点击、Windows帧率、全体人口、网络/战斗或全31可玩性。旧不载真实地形的6845源角色验证不能替代这些实际地形验证。
- 原场景169、171、513–518仍缺render/nav资源闭包；地图518仅有已列明的受控提取计划，未凭空补地形/怪物。没有绕过LFS401或下载任意UUID归档。

## 云端审计定位

- `admitted-map2-source-terrain-r7-review-20261027/independent-acceptance.json`
- `admitted-serial-source-terrain-r7-review-20261027/independent-acceptance.json`
- `admitted-native23-source-terrain-r7-review-20261027/independent-A.json`
- `admitted-native23-monitor-r2-20261027/evidence/final-result-{B..H}.json`（仅已存在且PASS者）
- 仓内机器可核覆盖/证据SHA：[同名JSON](2026-10-27-native-terrain-source-coverage.json)

上述路径为云端审计工作区位置，不承诺全部日志已入仓。
