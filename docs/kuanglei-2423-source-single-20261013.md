# 杨家狂雷枪2423：第三条数据化原表现

## 身份、时刻与来源缺口

GS2423→client/level/cast11280→Attack453。GS武器mask64/type6，原客户端spellLimitWeapons128是另一张表的掩码；旧报告mask16笔误已经r2更正，不能按旧值接入。保留既有NEW单目标伤害、已学/装备/距离/保存/CAS/nonce/replay授权，Host只补准确source11280与男1011表现元数据。

原skill_ym_1003_m1：123轨/1039keys/41路径，key尾1.0666667秒、serializedStop1秒。原stage[0,533,400,0]，Attack Cast反馈533ms；nominal933ms、AutoCast go933ms独立保留。原animIdChant有值、animIdGo空；当前在有效Saved后的Begin启动动作，533ms只作目标反馈，不将整个动作推迟至533ms。NEW默认阶段时钟与原曲线1倍速保留完整key尾，未还原服务器phase、castSpeed或Lua。

Channel原为空，正Saved Damage+Hurt在533ms播放原catalog yjpfqB一次；Miss不播。原ogg10453字节，原stereo双声道、容器granule9024/22050Hz，对应约409.251701ms；正常声尾约942.251701ms。运行按实际Godot解码长度和自然Finished/实际墙钟超时，独立于动作尾；粗帧不会同帧裁掉刚启动声音。

原Hit sfx_ym_skr1001_hit|1已有prefab，但启用月晕(1)层引用deadbeef缺真实mesh，另一启用无我心法层材质fileID0待审，不能称完整Hit。整项保持Unresolved，无占位/近名几何或ks_hit替代。原Enemies/Rect[3,1,0]及GS Sub2427/Missle400、女性原动作未恢复。

## 数据化边界

仅向现有有限registry追加第三个批准条目和真实资源；123轨由41路径×3约束，不修改通用解析/播放器/adapter，不增加IsKuanglei或专用Advance/音尾类。旧穷途与灭魂probe仅更新registry条目数量，行为断言保持。

原件hash/精确字节数仅来源QA；运行固定路径、有界读取和格式/身份/骨架检查。Saved receipt与权威HP流程、动作/声音owner和generation隔离均沿现已验证generic路径。

## 测试边界

本批限定来源/Host codec/真实节点和旧新descriptor小回归；不声称2423真实TCP、完整UI、像素或实际听感验收。最终运行结果冻结时补充。

## 最终结果

原来源离线671项、真实Host decorator/codec/武器门33项、狂雷native124项、灭魂189项及穷途229项全部通过。客户端一次编译、Host编译均0 warning/0 error。验证原123轨与532/933/1066ms实际Hermite姿态、533ms正Damage/Miss/致死反馈、nominal933与Stop1均不截完整1.0666667曲线、真实自然Finished和粗帧、狂雷↔灭魂同generic互替及stale回调。

原yjpfqB实际FFmpeg解码为9024帧/18048交错样本，与双声道容器granule9024一致；运行Godot解码长度另由native验证。Hit缺口继续公开保留，无替代FX。

data-only-proof.json记录6个通用runtime算法文件逐字节未改且不在payload；来源验证另外核registry剥离Kuanglei数据后与已发布灭魂二条目版本逐字相同。两旧probe只有registryCount与label更改。未扩大为全项目、实时TCP或用户本机视觉验收。
