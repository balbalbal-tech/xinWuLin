# 无怖刀法 2360 / 11027：普通角色确认命中表现

GS 的 2360 配置对应客户端技能 11027。项目已有 `sfx_ks_hit` 来源数据、严格来源读取器和 `WubuHitEffect`，但普通角色 root 收据路径此前没有把真实 176 命中接入该 Hit；它只报告 Shape19/null Sprite 的覆盖缺口。

本改动仅在下列条件同时满足时启动现有来源 Hit：source 2360、display 11027、root combat、L1、攻击结果为正伤命中、伤害大于零、第一命中 ordinal，并且当前 scope、目标 creation 与 actor 映射仍一致。只接受来源验证后的 `WubuHitSourceData`。Miss、零伤、错误技能、非 root、错误等级、额外 ordinal 或过期目标不创建效果。表现从该权威命中回执到达时开始，作为 NEW 的回执时序映射，不声称恢复原始 GS/Unity 播放时点。效果随当前目标 `$hit/1` socket 绑定，目标/范围退出时销毁。

原来源仍存在无法恢复的粒子语义：三个 Shape19 层的 Sprite 为空。复用的呈现器只按既有明确标注的 NEW 规则用 origin 处理这些层；其确定性粒子采样、视平面 billboards、sheet 行约定和尺寸上限都是兼容呈现策略，不声称与原 Unity 原生粒子/RNG 完全一致。此表现不参与命中、伤害、资源、冷却、目标选择、持久化或协议，不增加伤害，也不改变版本化收据。

## 验证范围

- `MobileWubuImpactReceipt` 实际运行 12 项门控与生产接线断言通过。
- `dotnet build client/Jianxia2.Client.csproj --no-restore -p:UseSharedCompilation=false` 成功，0 警告、0 错误。
- 未运行 Godot 场景、真实游戏内画面或联机验收；游戏内表现仍待用户验收。
