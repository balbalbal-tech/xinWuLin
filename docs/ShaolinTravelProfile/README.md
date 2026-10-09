# 少林坐标与恢复位置 profile v1（未启用传送）

## 本片结果

基线：`449d0fea7514b53de08d8546026c188625fe3614`。新增生产可编译的 `FactionTravel/ShaolinTravelProfile.cs`、精确原生导航与离线来源证据；唯一已有文件修改是 Host 项目增加资源复制项。当前 BusinessStore 的普通玩家 map100 校验、Host dispatch、路径/HUD、任务283注册和事务代码均不改。

最终独立套件356项通过；离线来源29项通过；实际 `core.autocrlf=true` checkout 中1个gzip和5个原GS文件均逐字不变。最终Host重新编译0警告/0错误，使用先前fresh全依赖构建的相同依赖。导航来自实际10007资源，NEW进图点至玄慈共享NavigationMesh运行时寻路3段、39.675697m，量化后逐段校验通过。不是TCP转图或实际角色行走验收。

## 原依据与 NEW 差异

- GS固定commit `5988037fa7f800370581c30c23d3b12a37655a9c`：泉州门派接引人调用 `list_content(1)`；`faction_head.lua` 少林目标为 `NewWorld(204,1501,3328)`，之后战斗状态1。当前 `moneygo()` 的可执行内容仅 `return 1`；500钱分支已注释。本片不执行Lua、不收费用。
- `map_list.ini` GS204为少林；`npc_search.ini[204]` 少林方丈定位1599,3182；对应GS脚本明确 `NPC_NAME=玄慈`。定位提示不是精确原GS NPC运行时坐标。
- 原客户端逻辑 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8` 解码worlddb：mapId/sceneId7，场景10007；玄慈entry1252、spawn15280，Unity点(102.88800048828125,0,70.89469909667969)。它只在GS身份绑定后用于表现和接触，不提供入门/奖励规则。
- NEW变换：锚点GS(1599,3182)→上述玄慈Unity点，比例X=0.32、Y=-0.16（与现泉州NEW比例相同）。13个同名定位提示的误差0至1.7269767559537879m，详见 `semantic-anchor-projection.json`。**没有证明这就是原版转换公式。**
- 保留原GS目标整数，NEW映射到(71.52800048828125,47.53469909667969)，原生多边形1361内。不是原client teleport207=(76.05999755859375,53.529998779296875)，也不是现转换camp=(78.6,54.9)。二者未被用作入口。
- 泉州接引人是原worlddb map25/entry1138/spawn22611，(77.80000305175781,0,53.099998474121094)，npc_10041；少林玄慈是npc_10018。地图逻辑ID7/25、资源号10007/10025和GS204/100明确分开。
- 原客户端接收服务器Vector4并直接加载场景，已读路径没有旧GS二维→Unity变换。本片NEW政策已单独声明，不由可视点反推业务权限。

## 可消费接口与边界

- `Load` 从同一文件句柄读长度/二进制SHA一致的导航，验证原导航来源、4649多边形、必须到达点及玄慈路线；失败即不可用。
- `DescribeArrival` 返回不可变目标：原GS整数、NEW表现点、战斗状态、语义profile版本/hash。不是授权票据。
- `TryPlan` / `Contains` / `ContainsSegment` / `CanContactXuanci` 供未来地图移动、到达及NPC接触统一消费。错map、越界/非有限数、不可行走和过长路径拒绝。
- `CanContactQuanzhouGuide` 以现泉州已验证nav、真实接引人点、1m距离和可行走线段验证接触；不检查owner/会话，也不授予传送权限。
- `ValidateColdPosition` 只接受精确NEW语义ID/版本/hash、可走Q16位置和相同actor map/派生整数。输入/结果无可变存档引用；它不加载/迁移/保存角色、不创建会话。未来冷加载器须先验证身份/存档schema/合法迁移receipt，再消费本接口。现 map204 存档仍不能被生产 BusinessStore 接纳。
- 语义hash由固定规范字符串生成，独立于JSON/文本换行和系统culture。原字节SHA仅离线来源检查；runtime只精确校验binary gzip，局部 `.gitattributes` 明确 `-text`。

## 后续真实传送最小闭环

1. 同Host gate重新验证活跃账号owner/generation、来源地图100、实际接引人接触、已停止移动、现有会话/战斗/交互互斥和全部保存状态；目标204资源与本profile已加载。不得由客户端传目标坐标/奖励/费用。
2. 新有限whole transition同时更新player Q16/profile、actor派生map/x/y、世界epoch和合法迁移receipt，保持held对象身份/full preimage fence。持久化前失败不动旧状态；持久化后未发布只能cold reload，经已发布统一Host门拒绝旧内存后续读写和未启动旧队列。
3. 明确撤销旧map移动/对话/路径lease和缓存，保存成功才发布新map；客户端按服务器绑定的10007/nav语义切图并确认。现HUD/path和新世界组合需实际TCP/渲染验收。
4. 生产冷Store需窄域迁移验证，真实earned存档到204、断线、重启、重登、错误profile/缺失目标文件、before/after replace故障和跨owner隔离均测。不能仅调用纯位置接口就宣称迁移通过。
5. **返程必须同时闭合。** 原净圆脚本 `TB_TRANSPORT_INFO[1]` 是随机送至GS200的四个汴京点，不是泉州。当前普通玩家GS100-only。可另行实现并清楚标NEW的“返回本次出发泉州落点”，保留出发位置/合法往返receipt，入口文字不得冒称原净圆送泉州；当前片只记录方案，未实现。
6. 只有真实来回到达与玄慈接触/恢复全通过后，才注册已有283事务，在野叟真实菜单接入接领和玄慈交付。原level条件OR已完成282与当前NEW已完成282域差异须继续明确，不造升级/成长凭据。

## 资源/验证限制

官方main已有10007场景转换资源和玄慈模型；本地构建树是裁剪源树，缺文件不能等同远端资源缺失。本轮实际读回原导航、玄慈prefab/mesh/material/PNG/idle和派生模型/导航；22MB原场景及整图map/rendering/全部材质依赖尚未完整复核/渲染，原shader等价性未证。

实际精确maps_s包的GS204为held：467个区域，315个缺失，983846B区域数据。TransferWorldCatalog只持有不透明区域，不能证明原GS完整碰撞、目标授权或可用世界。NEW导航由原Unity NavMesh提供；不能混称原GS碰撞。

没有执行旧GS/Lua4，没有发布或包含账号存档/凭据，没有真实transfer/冷Store迁移、283生产入口或GUI通过声明。早期无restore构建缺assets、默认并行restore无诊断失败均保留日志；明确restore及单进程构建成功后完整运行最终356套件。
