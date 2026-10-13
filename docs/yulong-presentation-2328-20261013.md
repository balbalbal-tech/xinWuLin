# 御龙掌法2328：原动作、双声音与共用Hit

已有NEW单目标代理保持，catalog Type1/Target2/DamageType0/range96/weaponmask1。客户端/Host只补准确Unity1034身份和男1011表现；原派生2332与连招/脚本/范围未恢复，不修改伤害、学习、武器、距离、CAS/save/nonce/replay规则。

## 原时刻与双声

原skill_gb_1004_m1，123轨/937keys，关键帧尾0.90000004秒，serialized StopTime1秒。原stage[0,566,333,0]：Channel0播放quan；Attack效果566ms进入，NEW单体反馈取该默认时点。nominal899ms、AutoCast goTime0、关键帧尾各自保留，不据猜测合并或修正。

原quan为3795字节、11000Hz/3072帧，约279.273ms；原spellSoundCatalog bwqC为8474字节、22050Hz/10944帧，约496.327ms。bwqC只在同operation/skill/source/target generation的Saved正Damage+Hurt于566ms播放一次，Miss不播放。两种声音独立player与自然尾；原bwqC的预计尾约1062.327ms，不被0.90000004秒动作结束截断。粗帧可同时穿越阶段，但不使新声音同帧启动即停止。取消、替换、离图及新life停止旧owner，不把旧音效挂到重生怪。

运行按文件名读取、合理有限上限和实际JSON/Ogg解码；原件字节数、SHA与音频长度只在QA核验，非运行内容锁。

## 共用真实四层Hit

原spellHurtSfx=sfx_ks_hit|1，直接复用已接入的WubuHitSourceData/Timeline/Effect及同一组原mesh/4PNG/shader，不复制资源、不另造特效。仅现已证10019/10025原$hit/1。566ms先创建正伤害Hit再同点受伤/死亡/飘字，Miss无Hit。Hit根1.5秒独立生命周期；有效同life死亡可完成，旧代/替换/离图回收。

共享的明确NEW空Sprite原点出生、随机/发射边界、billboard/stretch/屏幕尺寸与UV方向兼容沿用无怖说明，不能称Unity逐像素一致。shader仍原straight-alpha、texture×_Color；不把未消费的粒子COLOR写入shader。此批不扩原几何、连锁或状态规则。

客户端与Host同步更新。完整UI输入、真实2328TCP、像素和可听音量由对应实际验证才能声称；本批以小范围生产adapter/native检查为主。

## 本批验证

最终客户端及Host编译0 warning/0 error。实际生产Host decorator/compact codec 20项、御龙生产adapter/native 296项、共用无怖renderer/adapter回归350项全部通过。检查覆盖566ms前后、正伤害/致死/Miss、双声自然Finished、动作尾不截bwqC、同life死亡完成Hit、替换/取消/离图/新代隔离及粗帧余量。

初次探针有一处多次double累加比0.90000004小1 ULP，未跨动作尾导致断言失败；仅探针增加1e-12跨界量后最终重编译通过，生产时钟/尾界未改。headless退出仍有ObjectDB实例提示，结果不代表像素、真实音量或完整UI/TCP验收。
