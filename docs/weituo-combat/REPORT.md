# GS38 韦陀拳真实战斗呈现交付候选

已通过真实原 UI / Host TCP 验收。最终源码对应独立执行证据 `R8/SOURCE_BINDINGS.json`（SHA256 `9f0193774b53be3ca1aa882f647fae879c81c4305db20d69e5947e218d4d9ed6`）；尚未由此任务发布 Git 或 Library。

## 实际结果

- R8：新 Client 完整编译 0 warning / 0 error；真实 ActorView 节点 160、GS24 回归 85、正常原 UI/TCP 218 项全过。
- 精确复用 R5：原 Ready/动作曲线 642、Hit 源解析/时间线 138；精确复用 R6：回执 132、26 个服务页 52。各阶段原报告及 SHA 见 ACCEPTANCE.json；旧总失败结果均保留，没有改写成通过。
- 正常注册建男 1011、NPC 升级/学满 1245、原背包领取和穿戴拳套 type0、地图 105（40 怪物：4 原动物 + 36 无赖）、原技能书进阶页 1、显式测试角色流派下拉 career3、Study306、等级1、HUD槽8，全由正常控件/鼠标事件完成。
- 一次真实地面移动、一次世界选怪、一次 HUD 施法；目标105004的权威事件为 Cast → Damage144 → Hurt → Death → Completed。Mana 70→69、Stamina100→99，目标HP144→0。
- 保存即时生效；自然视觉时钟166ms前原123曲线/41骨姿与Ready先播、死亡姿态hold，166ms后七层Hit与解码wtq播放节点各一次。正常轮询不重放、无第二次扣费、无虚构第二击。
- 正常回城、登出、所有原生对象清理通过；Host自然退出及冷构造存盘逐字不变。
- 根父四阶段全自然释放，ECHILD=true，活进程集合为空。最终 release：`c1a86ea3832f294d201be1c74826ab5d956c1227180b7000e58d96ff7b82e2f7`，2026-10-12 22:16:08.202397 UTC。

## 原件与新行为的边界

- GS38→client11072 为明确跨版本呈现映射；male1011原123曲线、Ready `sfx_sl_skr3008_sf`、Hit `sfx_sl_skr3008_hit`、非零Damage/Hurt才一次wtq。10019/10025原 `$hit/0` 精确锚点均经真实节点测试。
- 166ms只作 NEW 原表默认视觉时钟；服务端仍既有即时 single-impact 代理，数值/命中概率未改，没有原第二击/连招规则承诺。
- Go无原alias证据，女性/其他缺源体型保持unbound。当前云端headless只验真实节点、变换和播放状态；未做像素或可听输出验收。
- “原七层”限定于原层定义、网格/纹理/材质参数来源和已测时间线，不等于Unity粒子算法或像素等价。沿用既有 `NEW-preview-hash-annulus-v1`，固定呈现seed11072；粒子随机/环形采样、ZXY旋转解释、生成mip、Godot过滤/合成、Master音频混音均为明确重建兼容/近似项，不宣称还原原Unity PRNG、导入器像素或原AudioController类别/响度。
- 本次真实随机结果为1 Hit / 0 Miss；Miss、防重、换图、重生/generation、死亡、已死目标呈现拒绝与跨24↔38抢占有独立节点/回执负例，不能称本次TCP观察到Miss。
- 修复了旧GS24跨独立wrapper被抢占后仍延时回调的问题：Completed仅自然结束置真，打断立即退休；两向抢占和粗帧自然完成均已回归。
- R7 popup失败来自Godot真实MouseMotion要求非零Relative/Velocity。独立4.4秒GDScript同路由负/正对照及键盘备用均通过；R8只给原鼠标扫描补两字段，未直接Select/EmitSignal。

## 最小源码候选

SOURCE_INDEX.json 是相对已测原UI/GS24基线的34件实际来源：33件代码/文档（18生产C#）及1件本地补齐的既有正式资源引用。SOURCE.patch只含33件文本差分。所有7件Weituo资源，包括wtq.ogg，都已经逐byte核同正式75d625原资源，不应再次作为新增Git资源上传。

QA私有Host存盘、注册数据及临时账号不包含在源码ZIP内。原测试README中“40人形”是旧文案，应按本报告“40怪物（4原动物+36无赖）”理解；本次未为文案改动冻结的已测源码。
