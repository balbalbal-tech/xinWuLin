# NEW 配置成员地图旅行与展示验证（2026-10-28）

本批是明确启用的 NEW FieldAiV4 成员集合，不是原 GS AI 恢复，也不把全部资源编号当作可玩地图。默认普通 `server.bat` / `client.bat` 仍从泉州25开始，普通31图范围不变。启用集合后93必选，9/39可选；两端须配置相同集合。Join绑定集合身份，帧与轮询绑定当前成员的真实源身份。Generic1204与此实验互斥；带玩家健康的实验仍仅93且禁止旅行。没有新增BAT、版本号或任意地图授权。

## 已完成的实际范围

- 真实 Host 765 / Shared 202：raw TCP 26项，93→9→39→93及玩家健康模式旅行拒绝，另有7次fresh Host过程；不是客户端画面证明。
- 真实 Main（Client31c772 / Sharedb15ebc / Hostd6a7a8）：143个唯一UI检查＋8个外层检查，28.462秒。经过实际MapLoader原地形、完整人口/健康/成员帧、实际世界地图和导游按钮完成三次旅行，并完成一次明确协议负例。
- 三张图：93总人口107／战斗55、9总人口186／战斗181、39总人口258／战斗254；实际roster分别5/8/11页，帧2/6/8片，9和39各4个Static记录。没有把战斗数冒充全部NPC人口。
- 正常段内容不改写，但有7次明确记录的200毫秒观察延时（4次旅行转发前、3次目的地最后roster前）。窗口里真实FocusIn和RequestRefresh回调不生成新的Manual Read序号或出包。这是“内容透明、受控延时”，不是直连或完全透明时序。
- 独立负例只把第四次真实UI Travel的revision从5改为合法旧值1；其他字段不改。保存原/改后字节摘要和exact1修改记录。真实Host返回travel_stale_scope及同scope State后，Main恢复新的Read与单调递增Poll，不伪造ACK。正常三次旅行均逐字转发。
- 真实fresh journal为5个commit（Genesis/首次进入9/39/重返93等），未制造伤害、任务、物品或等级奖励。旧视图actor/camera/picker的native实例在切图后退休；当前位置与相机仍由当前world绑定。

## 发现并单独修复的原无赖展示门禁

旧31c的143项不等于254个动态模型全部接纳：地图39只应用198/254。随后真实Main39独立诊断12＋5项，逐ID证明另外56个都是原型1183、模型4058、Monster、NEW-Chase、已验证monster_10019、实际native body/player、Resolve非fallback。它们的源/当前健康/life/模型所有权/运动resolver均通过，唯一拒因是把实验`NEW-Wulai-placeholder`路由标签误要求为fallback。

修复只在一个ActorView私有模型门禁增加十行：精确上述源绑定且保留非fallback身份，再调用原有当前body/player祖先关系、ExactWulai witness、禁止曾绑定retained模型后降级等完整门禁。不放宽其它非fallback模型，不改Host/Core/Store/Shared、成员身份、坐标或伤害权威。

最终 Client3f5cdb / 同一 Sharedb15ebc、Hostd6a7a8 的真实新人物 Main39 另验 **50个唯一检查＋5外层检查，15.111秒**。254全部应用，render root与当前权威pose位置最大距离0；56原无赖仍为非fallback，其他198亦未退回。全部254的源entity/prototype/model/Role/XYZ/静态标记与旧诊断逐字段一致。

其中37项为明确的受控组件拒绝/恢复检查：source和非fallback choice不匹配、外来或空body/player、曾绑定retained不得降级、仅同祖先却无源witness的假body/player、错误entity/map/life/health revision、错误epoch/connection/member/pose revision cue。临时私有展示引用均同步finally恢复；没有成功伪造pose/cue、网络包或权威状态。cue序号负例是当前floor（fresh时可能为0），**不计作实际收到过旧cue后的重放测试**。

此代完整编译仍1223源／167引用／7资源，7个Godot生成器、2218份fresh生成结果、旧生成输入0；相对31c只有上述十行单源变化。实际程序集公共API、私有方法签名/字段和7资源相同（不表示方法体相同）。真实Host/engine均exit0，无hiddenerrors，RSS观察线程正常退休；本代核6135唯一pins、四个独立app DLL副本和1749只读资产硬链。

## 其他独立证据与边界

- 有界NPC靠近：真实普通25的218＋4项、受控69项分别记录在NPC专属QA；受控ACK失败/断连/重绑有三条预期警告，不称无错误日志或Host自然死亡。地图窗口M取消不等于真实Travel时已有pending意图取消。
- 保留2008双道具模型：97项组件验收见模型专属QA，不由full编译或本Main旅行自动提升为全场景GPU验收。
- 本Main旅行没有自然走近怪物验证追击/攻击；新帧不等于实际位移。旧partial/cue重放、已写wire退休Read迟到reply、本轮自然pending NPC意图→Travel均未实际发生，不计覆盖。
- r1空Assembly.Location、r2ValueTuple反射别名失败保留；改用磁盘SHA＋实际loaded MVID、精确typed tuple读取后诊断通过。它们是fixture问题，不伪装产品修复。
- Windows BAT/PowerShell、OS鼠标键盘、GPU画面与原GS公式/原特效均未验证。原传送点effect脚本资源绑定仍未知，保留显式NEW光环，不命名为原版特效。

证据代：`field-v4-map-bundle-main-travel-preparation-r1-20261028`、`field-map39-wulai-main-diagnostic-r3-20261028`、`field-map39-source-wulai-client-r5-20261028`、`field-map39-source-wulai-runtime-r1-20261028`。历史PASS各自绑定当时实际程序集，不把Client31c证据重写为新Client实测。
