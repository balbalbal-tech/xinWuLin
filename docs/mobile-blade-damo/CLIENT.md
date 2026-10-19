# 达摩武经31 / mobile11038：独立原可见层

## 当前状态
基于已封129独立候选，以下本地结果来自实际已锁输入、日志与自然退出；Host结果单列。

## 原源和NEW单主根范围
- 原GS31为Type1、WeaponLimit40、MP14/X120/Series7；来源及具体准入由Host源模块证明。本客户端不推算伤害。
- 原mobile11038为达摩武经，独立男1011动作skill_sl_1006_m1；并非无常或别技能改名。
- 本批同23–25入口的目录第七项，catalog8；22保持原两项。
- 原默认四段[0,466,400,433]、goTime1300；当前wire仍只用Chant0/Channel466/Cast400，正常197阈值1301ms是明确NEW编排，不增加第四段wire字段。真实195只承接这一单主根试验伤害；原Next172后续伤害/15%眩晕和多段均未执行。
- 原31的effect111/114/404及原多段资料仅作源事实，不拿legacy proxy帧/延迟300来授权第二次176。

## 动作、Ready、两音
- 188冻结当前根；真实193才开始原动作和Ready。
- 原anim GitOID09af7a36e8f6dd31cb5b520025872c2bc807bf0a，123轨1308键，41骨骼路径都唯一且可达。Position末键1.3，Rotation/Scale末键1.3000001；serializedStop1单独保留。当前NEW 1x sampler播放完整1.3000001键尾，不压到1秒。
- 新damo-m1.json是本次确定性派生payload，不是已存在原JSON。export_damo_visual.py逐值保留原keys/tangents/weights和clip settings，--check已静态逐字节相等。
- 原Ready为sfx_sl_ty_dg|true|self|$youshou|1300|0.8|CasterRotation，原Xft手部挂点、90顶点/348索引、材质纹理复用；1300ms独立自退。真实195不重播、不删Ready；匹配197/身份失效清理当前根。
- 真正194一次dmwjA；原SpellExhibitionMgr只在Channel调用soundGo。
- 真正positive176一次dmwjB，原HealthComponent的非零OnNetDamage→spellSoundCatalog门已核。复用无常精确owner/scope/双creation/SN/instance/definition/195阶段/一次消费门；miss和0消费但静音，旧root/83新life不串音。致命同creation反馈允许，声音不写HP、不覆盖Death。缺音不阻数字或hurt。
- 两声音均原OGG字节。当前输出沿现NEW Master mix，未声称原混音器/用户耳听验收。
- 自然末键结束只恢复现actor动作状态，不制造197、伤害、音频或任何网络事件。服务器1301阈值也不证明任何具体客户端已渲染到末键。

## Go/Hit精确缺口
- 原Go字段不是空：sfx_sl_skr1006_sf|true。原prefab六可见层中四层有三个普通mesh GUID但未闭到原asset，两qiquan层是deadbeef/4300000。仅一材质达摩武经A_0完成GUID映射，完整shader/texture/其余mesh仍未闭。
- 父ParticleSystem maxNumParticles=0，不能把其native材质作为会发射层或据此添假粒子。
- 本批不拼部分层冒完整Go，也不猜Quad、Shape19 null或其他技能几何。
- 原三个effect的Hit Sfx字段为空，不造命中特效。真实176数字/存活hurt/171死亡仍原渠道。

## 最小验证计划
1. MobileBladeDamoClient：计划25，真实loopback发送187显式11038；输入188/193/194/195/witness176/197为合成帧，检查MP13拒/14接、目录顺序/配置冻结、旧22拒、newcreation和Leaving精确根。合成damage200只是协议数值，不是GS公式验证。
2. res://QA/BladeDamoPresentationProbe.tscn：计划46，原actor/戒刀挂点/123轨，真实engine两frame后的Ready端点、1秒仍保尾、1299/1300ms Ready自退、1.3000001全部末键；匹配取消与旧root；原A/B流、positive/zero/miss/重复/致命同creation/目标退役。原节点使用合成receipt seam，不声称Host发包。
3. 同必要Godot DLL后UI作者原MobileTumoDemoUiProbe场景，入口/实际数量以其最终候选为准，不重整套技能矩阵。

16原runtime资源与新curve payload分别锁；与UI26预期合42唯一原件。无完整地图GUI或用户视觉验收。原129生产冻结由整合者按唯一增量应用。

## 本地有限实测结果

- 阶段 first：consumer 25、原 actor 46、同 DLL UI 168，各自然 exit0。
- Consumer 编译 {'warnings': 0, 'errors': 0, 'elapsed': '00:00:07.67'}；Godot 必要增编 {'warnings': 0, 'errors': 0, 'elapsed': '00:01:26.20'}。真实 Csc 903 authored + 3 generated = 906，与 CoreCompile capture 逐路径相同。
- 实际求值 5 项目 / 1003 源配置输入；998 预期源码全部捕获，跨阶段 1226 capture 行含重复。联合 41、原资源 42 与外部配置前后零漂移。
- actor 日志有 ObjectDB instances leaked at exit 的退出清理警告，原日志完整保留；actor 自然 exit0且46项通过。UI本轮未报warning/error。这不作为用户视觉或无泄漏验收。
- 123 轨 / 1308 键完整原尾采样、Ready1300/.8 自退、194 dmwjA、正伤176 dmwjB及精确退役由原节点检查；其入站receipt为合成，不作Host/原公式证据。未进行完整地图GUI或用户听觉、视觉验收。Go六层及Next172多段眩晕仍未执行。
- 固定收据 `/workspace/shared/mobile-blade-damo-client/CLIENT_VALIDATION_RECEIPT.json` SHA256 `76391f016b9b13a232ddd2baaf12f9b88de9867dcd80114bc246cca35541e68e`；实际DLL SHA256 `b832579df4e4a1825515d3a619424699dd4e6af27b6185423bdcf5fc06e78b52`。所有原log/exit和actualCsc在 `validation/first/`。
