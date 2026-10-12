# 持械跑步修复（待本地效果验收）

## 原因

原代码 [AnimationComponent.cs:354–409](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/AnimationComponent.cs#L354-L409) 使用 `body*10000 + item.Get3rdClass()*100 + state` 选择基本动作。[STATE_ID](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/STATE_ID.cs) 中 Normal_Stand=0、Walk=2、Run=3；[Item.Get3rdClass](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/Item.cs) 返回Unity物品分类，不是GS武器detail或handType。

重建客户端原先只在空手时使用已验证的基本动作。拿武器后退回glTF通用 `run`，它实际是原表武器8的Walk行 `s_move_m1/w1`（10802/20802），因而选错武器组和走跑状态。

本次查原worlddb表并恢复：
- 刀1001/2171的thirdClass=4，剑2249=3。男/女Run分别为 `d_walk_m1/w1`，普通站立为 `d_stand2_m1/w1`。
- 杖1010/2177的thirdClass=9。男Run/普通站立为 `c_walk_m1`、`c_stand2_m1`。
- 女杖原20900–20903行为空。明确警告 `source_basic_action_empty`，临时回退女性已验证空手基本动作，未声称原版女杖动作已恢复。

文件名含walk并不表示STATE_ID.Walk；最终依据原表状态行。

## 实现边界

独立动画库加载6个原片段，压缩数据81,550字节。保留全部123/126条原通道，复用已有Hermite采样器、30Hz烘焙与Z轴反射。Run以实际原键范围循环：刀男0.6666667秒、刀女0.6333334秒、杖男0.6秒，没有补成1秒尾段。原模型和combat/training别名未重写。

换装仅使普通idle/run选择失效，不再清空技能租约；不改变服务器位置、移动速度、动作时长、技能伤害。拿武器本身不进入战斗站姿。其他武器/体型不在本轮新增支持范围。

原播放倍率 `1 + field9 - proto.speedWalk` 的权威字段仍未接入，本轮保留既有1x，不声称原速度倍率完全恢复。当前协议也未提供本轮可接入的原Walk flag22/2048，因此本次仅纠正现有Run与Normal_Stand请求。

## 来源身份

原worlddb SHA256：`53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`。按原basic_actions schema解码896行，零未读字节。

6曲线来自已验证路径 `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Resources/`，Git blob：
- d_walk_m1.anim：9fc4d94517f271b6ff688103567a1333dd9c0bea
- d_walk_w1.anim：7dd7fe188161cfafd127db001adccb946bb4a5b7
- c_walk_m1.anim：9d03671d65b021a73d77850d97b0e7d4619e4671
- d_stand2_m1.anim：6ef0291f4039e0fe9bc173824f2e447366b6c595
- d_stand2_w1.anim：ac202431ccc6bf144cf9793ad4940f7fcd28fe7e
- c_stand2_m1.anim：343e5a931de4e6184b692207259a61a9472f67f4

## 验证

离线原表/曲线键/通道/骨架路径检查通过。client编译0警告/0错误，真实Godot探针自然退出0、144项通过；未运行全量UI/多技能TCP验收。运行场景：`res://QA/EquippedLocomotionProbe.tscn`，成功标志 `EQUIPPED_LOCOMOTION_PASS`。

本地效果验收：
1. 男空手→刀→剑→杖→卸下，逐项跑动、停下、再起步，确认跑步连续循环、站姿自然。
2. 跑动中换武器，不应停住、滑步或突然变速。
3. 出招时换装/卸下，动作应保留正常打断逻辑，结束后按最新装备恢复跑/站。
4. 女空手→刀→剑→卸下同样检查。女杖当前仅为上述明确临时回退。

最终屏幕姿态、握持感、遮挡和换装手感仍待用户本地效果验收。

探针第一次采样未先Advance初始化当前动画，空手基线足部比较失败。仅修正探针的Play→Advance(0)→Pause→Seek采样顺序，保留断言；未修改生产空手逻辑。最终探针覆盖换装途中、移停/循环、服务器速度独立性、训练与原技能租约。
