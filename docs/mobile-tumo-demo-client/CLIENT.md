# 屠魔1038：独立真实回执动作客户端

## 当前状态

客户端有限链已实际完成：首 consumer 43 项、Godot C# 首编 0 / 0、原资源 actor 节点 22 项、同 DLL 的独立 UI 节点 18 项均自然 exit 0。后续真实 Host 链证实 MP85 准入漏项，最小修后 consumer 必要增编 0 / 0、50 项自然 exit 0，最终 Godot 必要增量编译亦 0 / 0；细分前后输入及一次 fixture 编译失败见下文。Host 真实 MP / 库存事务与网络联通结果见独立联合后端收据，不能由本页的合成回执检查代替。

## 原来源与明确NEW边界

- 原mobile1038对应男1011动作skill_sl_1005_m1，现专用TumoPresentationProfile明确GS2359。原123轨/976键、key extent0.9333334s、serialized StopTime1s完整保留，不使用斩魔11036的Ready/Go或act_j2。
- 原Chant193(0)选择该动作；Channel194(666)才播放body1原zmdf；Cast195(266)的animIdGo为空，不重播动作。原Ready/Go/Hit/missile均为空，不合成粒子。
- 原193/194/195总932ms与1s动作不同。本NEW动作演示在真实MP1提交后即时188→193→194，server+666ms发195，+1000ms才197，保留原1s动作端点；不声称是原GS时钟。客户端时钟只采样已确认动作，绝不产195/197/176。
- 原zmdf.ogg已固定官方audio tree/OID与原缓存逐byte核同；194仅一次原Ogg。当前NEW Master音频混音，不声称原mixer一致。缺音只记本回执诊断，动作继续，无替代音。
- 原Hero197不采非Hero坐标/方向/AbortSmooth分支。实际matching197只结束对应动作，保原一次音尾；离场/断线/creation变化完整清理。
- 此独立profile仅MP1＋动作，不产生176、伤害、练习技能账或原六技能扩容。NEW idle/移动取消/目标范围与fresh赠刀策略见联合Host约定。

## 准入与生命周期

- 默认关闭TumoDemo，严格独立runtime和父transport组合，不借CombatPractice/Starter261。既有male/female、六技、188/197路径保持。
- 原82真实单件1001来自独立0x64000000|character域，64格袋起始bag0。客户端验GUID/Serial/type/owner/creator、slot10；来源资格另依2961的SourceInstance1/gen1/Approved。外观或类型相同不能代替真实装备。
- 每个当前known28732/1183、当前scope与两creation允许一次187；方向复用已证target-self平面helper。真实188后才创建stage事件，193/194/195严格顺序，197匹配SN/instance才退休。未答188时空2961不能清请求；197后等更高StateSequence2961，不伪造PlayerRevision推进。
- 5秒仅给一次状态投影waiting_for_completion，仍等待真实完成且不重发、不解锁。
- 2960只读查询单pending；失败Result必须先通用Correlate且精确同请求才能清专用查询。2961不授予新NPC身份。
- 离开时仅保已协商同connection/旧epoch+1的一根有限身份与查询ID，原在途188/stages/197和2961只解码丢弃。断线、新scope/newconnection绝不重绑或重播。
- Adventure独立选中圈，避免旧Practice每帧清圈；receipt显示独立cursor，目标切换不重写已持根。Missing actor/asset消费一次，不等其稍后出现重播。

## 实际有限验证

本次运行树为 integration/mobile-tumo-live。client15 使用 FILES revision2（27cb7ee2）；编前仅修正原三 presence flags 与两新 bool pair 的静态契约，原 revision1 保留。首 consumer / Godot / actor / UI 链期间没有源码或 fixture 修正；随后真实 Host MP85 暴露了首合成consumer未覆盖的准入缺口，追加增量独立留痕。

### 后续真实 MP85 增量

第四次 Host 实际链已经提交 MP100→99 并产生成功188/193/194；客户端在原 Hero85 掩码门失败 hero_attribute_mask。原因是调用 ApplyPlayerLimited 的 allowMana 只含旧 Fuhu / Medicine 准入，漏了独立 TumoDemoAdmitted。

最小生产修仅在该调用追加已协商 TumoDemoAdmitted。没有打开旧成长或其他玩法能力，原当前 Hero / scope / creation、原5/6字段掩码、值域与 MP≤MaxMP 验证保持。

有限 consumer 新增7项实际85检查。第一次必要增编为 fixture 的3处单params元素target-typed new触发CS8752，自然exit1；仅改显式 AttributeValue 类型，原日志保留。第二次增编 0 / 0，50 项自然exit0，含未协商拒、extra mask拒、越Max拒、未知Hero拒、错误creation拒与拒绝无部分写入。生产最终 MobileBootstrapClient SHA d8705512，consumer Program SHA 34f5e8a1。新增Networking已在真实consumer以及最终必要Godot增量编译覆盖。最终Godot自然exit0、0 warnings / 0 errors，耗时1:23.50；实际CoreCompile890明确含最终d8705512，输出DLL SHA从06f9e43b变为ef91886a。actor22 / UI18仍引用修前首链节点时点，没有声称这些节点在新DLL上重跑；两轮890记录均保留。

后核：第二次982评估输入（缺项fail-closed）、43运行源/资源、15候选及当时joint53逐SHA零漂移。固定 POST_MP85_SECOND_READBACK.json。最终Godot另有982/43/15/890零漂移后核 POST_MP85_GODOT_READBACK.json；没有使用Rebuild或重复consumer/actor/UI。

### 首轮显示与回执检查历史

1. MobileTumoDemoClient：首 build 0 / 0、43 项自然 exit 0。实际链接生产 Networking，出站187走真实 loopback；入站188/193/194/195/197/2961为合成服务器样本。覆盖真实单件库存域、默认关闭/旧认证省略、目标独立选择、单 pending、空状态不能清根、197后等更高StateSequence、迟旧根、target重建、精确查询失败和同连接退休前缀。未借本地超时授权施法。
2. Godot C# 首次实际编译 0 / 0，耗时 1:31.30。编前评估 5 个项目 / 982 个实际存在的源及配置输入；实际 CoreCompile 890 项，含本批生产/QA 与独立 UI 作者的三直接 C# 输入。
3. TumoDemoPresentationProbe.tscn：22 项自然 exit 0。加载原男1011四mesh、原戒刀1001/model3009与右手挂点，实际绑定123轨/976键；原zmdf由Godot实际解码、194一次播放；195不重播，932ms仍保1秒动作尾，精确197/旧根/取消/退役保持各自边界。所有receipt为合成。退出时原日志有“ObjectDB instances leaked at exit”警告，未将其记录为无运行警告；没有追加不相关资源或生命周期矩阵。
4. 同一实际 DLL 串行运行 MobileTumoDemoUiProbe.tscn，18 项自然 exit 0；原图标/节点/一次pointer请求、K刷新、modal与owner清退由该 UI 作者另出文档收据。

首轮输入枚举脚本对非ProjectReference的不存在项曾跳过，因此982仅声明当时实际存在并锁定的评估输入，不声明缺项检查完整。另有独立实际CoreCompile890记录及实际成功编译。未来runner已改为缺项fail-closed，首锁/首日志未覆盖，也未为此重跑SDK。

本次实际 actor 运行输入 55 项；联合39个既有原资源、4个QA源/scene、15候选、982编译输入、890实际Compile在全部节点终态后逐SHA回核零漂移，后核先于后端wholecommit增量。6项命令日志及各自自然 .exit 保存在 integration/validation/mobile-tumo-client-*-first.*。

这是有限consumer与真实Godot节点检查，未进行完整地图GUI或用户视觉/听觉验收，不声称原屠魔伤害、AI或原GS时钟已恢复。

LOCAL_PREREQUISITES列所有原资源的实际缓存、SHA/OID；这些既有资源不作为本批新增payload，也不依赖已清理的bin/obj/.godot。
