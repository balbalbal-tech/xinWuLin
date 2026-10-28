# 地图3：1185 / 4060 小土狼保留模型与所有权验证

## 改动边界
- 只修改11个客户端呈现文件。配置地图3的24个精确来源实体（100013645–100013668，prototype1185/model4060）使用已保留转换的 `monster_10021`，不改原实体、位置、模板、SourceAttr、服务器技能/伤害、网络或保存规则。
- body有26个skin绑定，无原始左右手prop；不新增猜测装备。角色契约独立保留 idle `stand_513`、run `walk_319`、attack `act_272`、hurt `hit_179`、death `die_265`，不冒用无赖动作契约。
- 与1184共享本地owned-body实现，但1184的右手骨/3027装备契约独立保留。native曾成功绑定后，失效不能降格为同Actor的Wulai fallback；资源缺失时新建fallback Actor仍保留真正1185身份。
- Wulai fallback补live Actor及Actor→body祖先关系。拒绝foreign/stale receipt前先验证身份，不先清理他人的播放器。元数据字符串及Godot生成名称均不是授权。
- 该资源选择绑定configured map3精确来源，不依赖v3开关；本次引擎验收是受控组件，未把它扩大为所有模式整图实测。

## 来源及资源观察
普通Git保留闭包3文件共565,555B，glTF/bin/PNG均与固定Git blob精确一致；资源早已在仓库，本次不重复新增。没有重新引入生产raw hash/固定长度门槛。离线39检查与资源characterization49分别保留，不替代本次新产品验收。

五个实际Godot Animation.Length分别为1.466666698 / 1 / 1.066666722 / 1 / 1.166666746秒；不将manifest统一1秒当真实时长。characterization使用自然AnimationFinished，idle/run仅测试时暂改单周期并恢复。不能据此声称原Unity109来源认证或原技能公式恢复。

## 实际验证
全Client：1214显式源（含生成元数据1215），7生成器，完整实现编译通过。
- Client SHA256：`57b62cef3c5298ef588ab80f63af181190d82546ca12919136025f8e66f5501b`
- Shared SHA256：`5bd62ae7a14ec515364c35e23471e0950749376547fcd1ce1dc83f4c50e0cdb1`
- 精确父60d6的PortalCarrier及BasicAttack模态修复保留；不含后续scroll候选。

独立headless Godot组件三套均exit0、日志clean、运行后全部资源hash复核通过：
1. 新1185 **80/80**，8.284秒：实际164来源挂载中24新body、47旧1184、8木桩、40无赖和45fallback；受控HP、选中、pose/cue、自然hurt/death、生死代际及BOM/CRLF资源通过。foreign body reparent时HP/pose/cue/receipt拒绝，显式同步调用不Stop/替换/推进他人动画，归还后合法fallback恢复。
2. 原1184 **68/68**，8.645秒：原断言源码不变，body/3027/生死及合法缺资源fallback回归。
3. 原替换负例 **26/26**，1.472秒：四种完整Wulai替换均拒绝，既有native witness不能失效降级。

上述是实际Actor/呈现组件与受控权威输入，不是Main整图、真实Host伤害、TCP或GPU端到端；SetProcess(false)同步foreign负例不声称覆盖全部自动tick/cleanup。

ABI严格全等结果为FAIL并保留：0移除，精确6个Godot生成表面新增（5个helper MethodName及1个ownership字段PropertyName）；7嵌入资源相同。仅这6项获得派生验收，不放宽任意新增/删除，也不声称全部私有实现相同。

## 可恢复缓存说明
80套成功postflight之后，其Client/Shared两份重复app缓存已按记录回收16,902,656B；canonical完整编译产物、原资源、源码、日志及收据均保留。该套原位复跑须先restore-only，不声称回收文件仍在。字体/atlas是不可变硬链接，glTF/manifest及app DLL为独立副本；全部原预算不变。
