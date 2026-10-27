# NEW map3 全来源 v3：分层运行验证（2026-10-27）

v3 是显式选择的 NEW 临时野外规则：map3 的 164 条来源实体中，156 条动态、8 条静态；不等同原版 GS AI、技能等级或伤害公式。普通模式、v1、v2 与 v3 使用各自准入/存档范围，不自动迁移或重标旧存档。

## 实际完整程序集

- Host：753 个源文件，SHA256 `e28db94880c00841d10cbe2778009a70377456e0f6a9aab3fc8a541f1b5ed846`。
- Client：1208 个显式源＋1 元数据源，7 个 Godot 生成器，SHA256 `93a9181d7c5a877b4311be2bf83effd1cb3e43500c21de20d40e373b9bf9fb08`。
- Shared：198 个源文件，SHA256 `94cd1be5aa2e58bbcca342d805cd2cbf14d2accd8a7bda10e9c091c5e4b5e960`。

均完成独立完整编译；下列测试绑定实际程序集，不以源码替身代替产品实现。

## 分开执行、分别计数

| 验证层 | 实际结果 | 覆盖及限制 |
| --- | --- | --- |
| Godot 展示/Actor 组件 | **57 个唯一检查通过** | 真实 164 行六部分组装及 Actor 组件、实际加载 MVID；受控状态，不启动 Host 或完整 Main 地图。 |
| 真实 Host/TCP 外层 | **41 个唯一检查通过** | 实际 roster ACK、当前位置攻击、木桩静态位置、死亡/真实约30秒复活、过期/错误拥有者拒绝、v1/v2/普通模式对照。 |
| 同一 Host/save 上的实际 Client 网络组件 | 提示模式 **24 events / 24 unique**；生命模式 **30 events / 28 unique** | 使用真实 GameConnection 与产品状态组件；生命模式复活后的 roster/subset 准入重复了两个检查名，不能把30说成30个唯一检查。两支各新增恰1笔 Damage25；不运行 Godot 完整地图。 |
| 组合 DLL 的普通攻击槽 Main UI | **80 个唯一检查通过** | 真实 Main、viewport 软件键盘/鼠标、环回TCP，受控会话状态；模态/焦点/ACK/pending、Committed等待完整health、断线在Notice之前禁发、死亡/epoch失效。不是 v3 实战或真实 Host 伤害测试。 |

真实 TCP 生命分支观察到10次接触伤害、死亡停止行走、完整新入场/ACK后显式复活到生命2/HP100；没有新增持久玩家HP字段或物品/经验损失。静态木桩一次攻击后HP75，来源坐标不变且没有追逐/攻击提示。5个 Host 均退出0；运行后2502个外部输入与95个准备文件复核不变。提交链复核不等于拥有离线回滚防护。

## 退树历史与复核

组合 UI 首次完成75项，随后“QueueFree后仅等一次ProcessFrame即失效”的测试断言失败；保留失败证据，未改产品或隐藏错误。改进后的独立测试最多等待8帧/1秒，仍必须验证真实失效，而非等待到时就通过。

最终实际观察：**2帧 / 14ms**；TreeExiting、TreeExited各1次；Main与连接代数按真实清理递增，战斗状态清空；Main及攻击槽子对象原生ID全部消失。原76个检查名保留，新增4个生命周期检查，共80项；退出0、日志清洁、运行后输入复核通过。

## 证据索引与未证明的范围

工作区原始收据：`field-v3-host-main3d4e-build-preparation-r2-20261027/result.json`、`field-v3-presentation-runtime-r2-20261027/run-once/actor-result.json`、`field-v3-host-tcp-preparation-r1-20261027/run-once/result.json`、`field-v3-final-tcp-acceptance-r1-20261027/receipt.json`、`current-basic-attack-slot-ui-v3-preparation-r3-20261027/evidence/final-result.json`。

以上是分层验收，**不能拼成一次“完整 Main地图＋真实Host＋GPU＋OS输入”端到端通过**。未证明用户Windows运行、原版AI/技能公式、原始Lua执行或完整GPU画面；软件鼠标事件不等于OS鼠标输入。启动器另有静态检查，不冒称Windows/PowerShell实际执行。
