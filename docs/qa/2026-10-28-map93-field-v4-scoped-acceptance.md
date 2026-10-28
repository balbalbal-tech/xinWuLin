# NEW 会宁府 map93 Field V4：分层验收与边界

## 规则与来源

显式 `NEW-map93-full-roster-field-presentation-v4`，默认关闭，限map93，独立策略/存档，与旧map3 v1/v2/v3隔离。来源为55个怪物、四原型2006/2007/2008/2009（各1/13/11/30个），来源model1536/1537/4177/4343与坐标、生命身份保持。

**55个全部仍使用明确的无赖占位模型与act274，不是原模型恢复。** 来源act123/122/244/183、11971展示cover及11989记录关联仅为来源元数据，不能推出原版技能等级、伤害公式、AI脚本或攻击时机。追击/反击、玩家普通攻击伤害25等是显式NEW规则。本模式不启用玩家HP；双方拒绝HP协商，启动脚本也拒绝PlayerHealth及显式PlayerHealthConfiguration。NPC状态仍独立选择。

## 实际程序集与分层证据

客户端完整1213业务源编译：SHA256 `7b61d939516ca8965c9662b9241ad2f5e6e855ef1adcae90d287c6dd8fcd4ab5`；Shared199：`4215681161c71fffdcfc5d2d1578fc6b3b2f16a76fd3c1aa64d235a419af87bb`。Godot组件检查磁盘哈希与实际加载MVID，而非假定Assembly.Location始终非空。

| 层 | 已完成 | 不包含 |
|---|---|---|
| 纯合同/assembler | 实际Shared307项及present-null/原子性56项；完整55闭包、两片32+23、32KiB/片与64KiB/帧、逐字段required、nullable与非法null区分、晚坏health不部分写入 | Godot或网络 |
| 真实Main普通攻击slot | 42 unique；受控peer，真实单调clock500ms过期、两片收齐前零授权、旧life不恢复选择、新life明确重新操作、HP/错策略/旧mode拒绝 | Host授权/伤害写入、地形、GPU |
| 真实Godot Actor | 65 unique；55挂载且55占位、来源映射、第一片零位移、完整闭包后死亡过滤至54；四原型实际无赖骨骼变化/各一次自然Finished；hurt owner优先、cue消费后丢弃不重播；Clear释放55 | Main.Ready、Host/TCP、真实ground/nav、原模型 |
| 实际Host TCP与真实Client网络组件 | 41外层检查＋24 Client检查，119.884秒，五个Host exit0；真实完整55health/两片姿态、NPC只读、当前pose授权攻击、过期/旧life拒绝、真实死亡/30秒重生、重连；最终Client同Host/save中仅一次Damage25，目标2009从HP50至25 | Main/Actor/地形整合E2E、Windows/GPU |
| 启动脚本 | 58静态检查＋21 wrapper组成检查（10个BAT示例逐条无重复，旧4个重复示例负例）；旧PS逆变换byte-exact，显式四mode互斥、HP拒、新save、双端参数一致 | PowerShell或Windows执行 |

实际Client网络首攻击收到合法`Rejected:cooldown`，完整health/revision/checkpoint/progress不变后真实等待约852ms，仅一次显式重试成功；没有将拒绝冒充伤害。日志中的旧map3 v3玩家HP死亡/复活、v2/v1/普通模式回归是**分开的兼容控制组**，不表示map93支持玩家HP。Main42的controlled peer不等于网络24的真实Host；这些独立层不能合称全图端到端验收。

## 来源收据与限制

原始工作区收据：`field-map93-v4-main-independent-review-20261027/actual-main42-and-actor-source-review.json`、`actual-actor65-review.json`；`field-map93-v4-client-network-independent-review-20261028/receipt.json`；`field-map93-v4-host-tcp-preparation-r1-20261027/run-once/result.json`。Actor7.344秒/独立目录峰值18,599,936字节，Main2.129秒/28,975,104字节，日志干净、前后pin一致。TCP前后2428外部输入与准备输入一致，watchdog无错误。

无原Lua/GS执行、无Windows/GPU像素验收、无map93整图地形/寻路/每原型完整生命周期声明。原模型闭包未恢复时维持诚实占位，不以同一无赖模型宣称55原模型完成。旧失败准备代（Client预建run叶导致beforecompile拒绝等）保留；不以成功代覆盖失败证据。

发布前发现旧v3及新增v4 README示例重复传入BAT已固定的三个开关；独立r2仅修正文档四行，不改BAT/defaults或PS规则。两个真实wrapper精确readback后做参数组成静态检查，未将其称为PowerShell执行；旧r1候选保持HOLD并留证。
