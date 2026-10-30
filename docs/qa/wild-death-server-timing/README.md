# 634 死亡/自然重生：服务器时序只读核验

生产Host4c98、旧Client3e55，普通生产入口关闭近距pilot；未改变产品，也未新增engine运行。唯一QA提供两次真实四击/自然重生基线，脚本只读取其已完成结果和透明relay元信息。

## 已核边界

- Core真实四次25伤害使HP100→75→50→25→0，死亡记录DiedAt。原source634 Respawn=true；OutCombatRevive保留true，但普通Core不额外以该字段为复活闸。
- Host在线主循环约50ms唤醒，path为空即自然Tick；无需UI动作。Core在逻辑时间距DiedAt≥30000ms提交Respawn：HP100、generation+1、targetRevision+1、清DiedAt；同mapepoch。移动路径未完可延后Tick，不能把30秒误称绝对定时客户端回调；离线无wallclock追赶。
- 每个实际AttackResult之后，完整relay都观察到6个HealthPage、6个PosePage、Progress、State顺序；Result本身无HP。Main已接受Health记录四个HP变化及gen2/HP100。relay只记录帧opcode/时刻，不冒称重新解码全部payload；有效HP来自真实Main ledger与另包Store根审计。
- 死亡的完整Health/Pose仍含实体；pose只强制Moving=false，无服务器删尸/隐藏指令。源人口生命周期计时器被明确排除，避免第二套战斗权威。

## 实际对照

idle2：PASS113/52.361s，HP0第一帧仍Visible/death；原动画完成后才隐藏，新gen2自然重生恢复。独立Store确认真实Respawn37距DiedAt30032ms。Escape1：PASS114/51.797s为缺陷复现证据，不是无缺陷验收；21.829s按前HP0可见death、owner仍在，21.841s按后HP0未变却Visible=false/clip空/owner=null/naturalFinished=false/cancelled=true，约30秒后gen2恢复。两次服务端有效状态及消息顺序一致。

因此当前最小修复边界是客户端输入不应提前退休仍合法的死亡播放；不修改服务端伤害、死亡、重生、协议或HP权威，不让死怪恢复可选。新客户端候选尚需独立实际回归，不能用这份旧基线替代。

SOURCE_CONTRACT的pending字段是最初只读审查时序；本README和两个WIRE_AUDIT是其后实测补充，未篡改初始记录。Main与relay计时起点不同，不跨时钟相减。失败idle1尚未四击/死亡（QA无合法1.35m屏幕候选），由QA/Store另包保留，不算服务端失败。

复核：在工作区根运行 `python3 recovery-2350/server/wild-death-timing-review/audit-wire.py <实际run目录> <输出JSON>`。需要对应原始main-result/traffic-observer；不访问凭据或lease，不写存档。
