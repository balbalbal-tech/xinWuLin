# 麒麟蛊2439：NEW有界范围测试 v1

## 可体验入口

在现有脚本/战斗测试角色中升60级、学习全部技能、领取测试装备；装备11类爪，进入105测试地图。在原技能界面找到麒麟蛊2439并绑定技能槽，选择当前存活的服务器NPC后施放。技能界面会标识`NEW范围测试`，不能把它当成完整原版麒麟蛊。

- 原施法主目标规则继续生效：已学/等级、武器、距离、角色生命、导航直线可达、地图/epoch、目标生命代与revision、整世界CAS、nonce、冷却与资源检查。
- NEW效果范围：以主目标当前服务器位置为中心，XZ平面闭圆半径6个当前测试地图单位；主目标优先，附目标按距离平方、EntityId升序，最多3个存活且原部署身份完整的NPC。附目标必须从中心导航直线可达。
- 一次施放只扣一次现有测试内力/体力并设置一次冷却。按稳定目标顺序独立命中随机数，伤害仍是现有NEW物理代理。只允许尚存活的主目标反击一次。
- 死亡使用各自服务器生命周期和10秒测试复活，旧generation结果绝不应用到新生命。

## 原数据与缺口

保留GS2439 / Unity11392 / effect714，原`FocusEnemies / Circle / [2] / selectNumber=0 / onlyCreature`的身份。上面的中心、6单位、闭边界、目标上限、排序与墙体规则全是独立NEW测试选择，不是把原参数2换算成6；原版真实中心、单位、目标上限、QiLinGu.lua伤害及连锁仍未闭合。此次不扩持续DOT、状态、召唤、宠物指令或AOI，也不把其他Self脚本自动改成范围攻击。

原男1011的`skill_5d_2003_m1`已绑定123条来源轨道；fgA在默认Channel800ms派发，所有目标反馈在默认Cast1000ms统一派发，完整动作尾保留至1.0666667秒，已启动的fgA独立播放约1.100045秒至自然Finished；取消/离图仍立即停声，音尾不延长动作或改变命中时点。这只是源模板的客户端呈现时序，不是恢复原GS伤害时钟；权威伤害在服务器原子提交时已生效。玩家在1000ms以前也不能选择或再攻击权威上已死亡的目标。其他体型动作未启用；未补造任何技能特效。

## 原子结果与包界限

同一operation先校验主目标与整世界CAS，在未发布的全快照中选取、计算并一次保存。失败不发布任一目标、RNG、资源、事件或账本改变；重复operation不再施加伤害。

事件沿现有严格形状，最多6条：`Cast`、1至3条带各自TargetId/TargetGeneration/HP的`AreaDamage`或`AreaMiss`、可选主目标`Retaliation/PlayerDeath`、`Completed`。`AreaDamage.HpAfter=0`表示该生命死亡。不另生成每目标Cast/Hurt/Death，因而原tail8可完整包含整批；保留事件预算小于6时拒绝area，绝不截掉Cast后继续扣血。包最大65531字节和所有帧校验保持。

客户端只消费当前Saved且非replay的完整匹配operation；对每个生命核前后revision/HP/metadata，拒漏目标变更、重复目标、旧代、缺Cast/Completed、错误顺序。1000ms之前只暂缓三目标终止姿势，权威HP与选择立即同步；500ms世界轮询不会重放或提前打断该精确生命的姿势保留。取消、换施法、离图或换生命后不迟播旧声音/伤害反馈。

并发边界：`CombatTestService.Command:132`精确检查ExpectedTestRevision；`CombatTestCombatService.Respawn:42–47`每次系统复活提升该revision。`BusinessServer:257`与`BusinessServer.Lifecycle:41`使用同一_gate，Command→View→Send期间不运行复活。先复活则旧cast被CAS拒绝，先cast则其即时回复不会混入无关复活。因此客户端对未受击对象要求快照不变是有意的完整性检查，不能随意放宽。

非主目标中不符合部署/地图/生命身份的对象被过滤，不能被伤害；上层完整状态验证还会拒绝持久化被污染的世界。这不是新增友方/玩家目标支持。

## 版本与旧存档

AreaPolicyId只在NEW2439成功结果行写入，默认null且序列化时忽略。旧2439缺省行继续严格重放旧single-impact，不回溯改成范围；旧row字节与hash需保持。新值绑定版本ID及SHA256指纹；可调伤害参数仍受原RulesSha256绑定。v1是不可原地修改的版本化规则，调整半径/上限/排序等必须另建策略版本并保留v1重放实现，不能直接改常量后继续读取旧档。旧程序不能读取NEW范围记录，不支持直接降级。客户端和服务端必须一起更新：独立技能流仍为16字节记录，但增加了仅2439/11392允许的范围能力值，旧客户端会拒绝未知能力。v1指纹：`356e546b6e050d0ae93cb3dbfd8b21ac29c4823b2083080fe676aa0df267aa75`。

## 验证入口

- `tests/CombatTestAreaHost`：真实服务/持久化、旧版2439生成/新版本冷读、完整canonical对照、原子回滚、重放、边界/LOS/稳定上限、击杀与复活。
- `tests/CombatTestAreaWire`：真实Host TCP登录、准备角色、独立技能同步、装备/入场/当前施放、三目标结果、保存故障回滚、重复operation和帧上限。
- `tests/DenseHumanoidField`：51合法物品、80目标、8事件、全78技能页及独立保守数值压力的完整WireJson/FrameCodec上界。
- `res://SkillVisual/Qilin/QilinNodesProbe.tscn`：真实骨架、原动作、800ms声音、1000ms脉冲、粗帧/取消/替换/离图。
- `res://QA/AreaCombatLiveProbe.tscn`：正常BusinessMain登录/建角/学习/装备/行走，原快捷栏信号→生产controller→真实Host TCP→生产回复处理→原动作及三目标反馈；不是人工鼠标或听感证明。
- `res://QA/AreaCombatNodesProbe.tscn`：真实Godot目标反馈与三生命姿势保留、同期脉冲、不同生命隔离，并可接收真实TCP结果夹具。

所有测试成功/失败以对应报告为准；来源存在、静态绑定、真实音频播放状态与实际听感是不同证据，Dummy音频不证明听感。

## 本次验证结果（2026-10-13）

- Host服务/保存53项通过；真实旧版2439账本的新版本冷读、canonical字节与hash5项通过。
- 真实TCP31项通过：第一批2次伤害与1次Miss；10秒原测试复活后的第二批3个同时致死，结果正确保留混合generation=2/1/2，旧生命请求被拒、重放不重复伤害。
- 客户端area/codec43项、已有single receipt119项通过；独立技能同步34项、world sync44项与原wire回归通过。
- 原动作/声音native36项通过，包括800/1000ms粗帧、1.0666667秒动作后fgA自然完成、取消/替换/死亡/离图停声。
- area native133项通过，包括真实TCP第二批未改结果、三个目标500ms权威HP0但动作姿势保留、1000ms一致死亡/飘字、复活新代免疫、同代节点替换按权威状态恢复而不重放旧反馈。
- 真正BusinessMain+Host正常快捷栏线路19项通过，实际为2杀1Miss；不是手工注入回复或手动推进时钟。登出后Host冷加载完整账本，保存字节不变。
- 完整80目标/51物品/8事件/78技能页压力payload最大63,405字节，旧65531上限保留2,126字节；新worldsync完整包最大56,128字节、metadata259字节。没有截断结果或移除校验。
- 最终客户端编译0 warning/0 error。Headless/Dummy验证不证明真实截图、物理鼠标或实际听感；独立native进程退出仍记录Godot ObjectDB实例回收警告，不将其描述为无泄漏测试。
