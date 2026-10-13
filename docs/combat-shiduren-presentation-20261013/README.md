# 尸毒刃 GS2429：限定男1011原骨架部分呈现

2429→client11019→level11019→cast11019，不是图标ID。官方原clip skill_5d_01_m1，136轨2313key；绑定128骨架轨2297key，含5条头部Bone旋转。8条mod_m1_1004_*恒定mesh轨保留但unbound。原FashionComponet四身体部件只读asset并合并sharedMesh入SkeletonObj，AnimationComponent播SkeletonObj。原骨架及当前1011的1010服装部件无1004节点。裤装1004_2旋转与其prefab默认相差180°X，没有迁移到任何其他衣装；不得称全部136轨恢复或任意装备安全。

Cast600ms（原Attack effect20），stage[0,600,666,0]总1266ms，goTime1566ms，关键帧尾1.5000001s，serialized StopTime1s独立保留。NEW Saved后1x完整尾播放不截1秒，不声称原castSpeed/Lua/网络时序等价。

原Ready/Go/Hit、Channel/Hit声为空，missile无对应行。不造特效/声音。GS武器mask128/type7。原矩形/扇形选区、派生2432、毒及完整玩法未恢复；服务端仍单目标代理。女性/m2/w2不绑定。server覆盖值用现codec的original-main-stage-only，client诊断明确partial128of136。

窄测试仅Host/client编译、native真实骨架＋synthetic Saved/去重/取消/替代/死亡/1.5秒尾/600ms派发。UI/TCP、像素、听感未测，本地视觉由用户验。source-proof与unbound-mesh-audit保留精确来源。
