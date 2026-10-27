# NEW Field V3：实际 Main 普通攻击槽与姿态门禁增补验收

本记录只补足“已协商 v3 的实际 Main → 普通攻击槽 → 当前姿态版本”链路，不改变任何玩法、模型、存档或协议。待下一次实质提交一并收录；不以文档替代产品发布。

## 实际输入与结果

- 完整 Client（1208 显式源＋1 编译元数据单元）：`93a9181d7c5a877b4311be2bf83effd1cb3e43500c21de20d40e373b9bf9fb08`。
- Shared198：`94cd1be5aa2e58bbcca342d805cd2cbf14d2accd8a7bda10e9c091c5e4b5e960`。
- 官方 Godot Mono 4.6.3；磁盘 SHA 与真实加载 MVID 对照通过。
- **43 项不同断言全部通过**，进程退出0；2.0024秒，独立目录分配峰值28,876,800B；日志干净、前后输入pins不变。
- 小fixture曾先使用真实 Godot SDK＋生成器完整编译方法体，0 warning/0 error；不是 `-refonly` 检查。

## 已实际验证

1. 实际 `Main.ConfigureFieldAiV3` 读取独立测试副本，实际策略/registry工厂得到完整map3 164身份；发布的默认false策略未改。
2. 以实际完整164健康页建立受控状态，实际 assembler 创建请求，Shared编码六片raw JSON，再进入实际 `Main.AcceptFieldAiV3Part`。无姿态或仅前五片时，原攻击入口不发送也不选择目标。
3. 第六片完整后，原目标攻击入口选中；实际 viewport Key1 与按钮订阅继续走原 `AttackAll31Monster`、`GameConnection` 和既有 Attack opcode，携带当前 `RuntimePoseRevision`，不复用旧请求序号。
4. 使用真实 Godot 0.56秒定时器及实际 Main 单调时钟，断言实际流逝大于500ms。没有人工推进/替换时钟。过期姿态及尚缺第六片的新帧均不产生packet/pending/序号增长；完整新帧后携带新姿态版本。
5. 一片旧生命帧后，目标权威形状的健康fixture死亡并进入新生命：选择清除；余下旧生命片完成不能为新生命授权。完整新生命帧也不会自动重新选择；必须再次显式目标动作，携带新generation、targetRevision及poseRevision。
6. 静态木桩仍以当前source姿态版本1作为玩家攻击目标，不虚构动态姿态。缺少HP入场ACK时，普通攻击槽仍禁用。
7. 只发出五个既有普通攻击请求；无新技能、装备或任务协议。Main最终真实退树一次并失效。

## 必须保留的边界

- 入站健康、策略启用副本、姿态帧和回复是明确受控fixture；loopback对端只记录真实客户端发包。**不是Host认证、命中、伤害、奖励或保存验收**；不把 `SendAsync` 成功视作服务器接受。
- Main沿已有 `exiting` guard阻止自动连接及主循环；其真实Ready、选中/按钮/快捷键/姿态处理方法仍执行。不是完整正常游戏会话。
- MapLoader和Presentation只是空容器，没有地形、导航、实体模型挂载或真实pointer命中；不声明GPU画面、Windows/OS输入或原版技能恢复。
- 既有实际Actor57（164挂载/占位/骨骼/Finished）、组合普通UI80和真实Host/TCP41＋24＋30是不同范围的独立证据，不合并成一项“整图完成”。

## 可追溯证据

独立运行目录：`field-v3-main-basic-slot-preparation-r1-20261027`。

- `manifest.json`：精确程序集、源、fixture边界和完整方法体编译。
- `expected-assertions.json`：43项固定集合；`prepared-pins.json` / `input-pins.json`：输入。
- `evidence/facts.log`：实际加载身份与逐项结果。
- `evidence/final-result.json`、`facts.monitor.json`、`postflight.json`：退出、外部有界监控和回读。

监控为25ms外部阈值检查，不是内核磁盘quota。旧历史runtime若已进行可恢复重复DLL清理，复跑前必须执行其明确restore-only流程；本次记录不意味着那些缓存仍完整存在。
