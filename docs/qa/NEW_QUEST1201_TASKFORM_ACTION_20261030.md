# 1201 条件对白回归原 TaskForm 动作位

## 原路径与本次修正

基线固定 `ff8e5df0cc2e0532917d6a4703a1d9063bb6ff54`，不是旧容器快照。当前 `client.bat` 固定 All31Combat/All31SourceMotion/ManualLevel；`Start-ConfiguredWorld.ps1` 因 All31Combat 启用 Quest1201，当前 Main 在地图1的原1201发布/核验菜单进入 `NewConfiguredQuest1201Client`。因此这是实际默认模式内的任务路径，不是另起未接通候选。出生泉州25不变，1201仍只在其原地图1执行。

基线 Client 收到 BeginTalk 能力后，在屏幕 `(16,64)` 创建框外调试按钮，TaskForm 原完成动作位仍只支持 Submit。本次删除该框外入口，将 Active 状态的原 `$FinishBtn` 命名为 BeginTalk 并显示“开始对白”；Ready 保留原“完成任务”和 Submit，NotAccepted 保留原接取按钮。不改原布局、美术、NPC主窗口、默认入口、任务库、服务器规则或保存结构。

## 能力与中断边界

- 原服务器 BeginTalk token、NPC/connection/map epoch/quest revision/checkpoint 原样传给原 BeginTalk opcode，不把开窗当对白确认，不发送 Execute 来代替 BeginTalk。
- 原TaskForm模型增加独立 BeginTalk 意图；只接受 Active、明确授权、匹配 verifier NPC 和scope的cap。三种动作互斥，首次观察TTL、已消费token与UI generation沿用原门禁。
- 无cap、未确认、只读、过期、错误NPC、旧epoch、旧连接、旧revision/checkpoint均不能启用。阶段只选择展示，不计算服务端资格。
- Close/Back/Escape/焦点丢失/切NPC/换scope仍沿原Cancel与Invalidate路径；旧按钮、旧回复不复活窗口。重复点击、短TTL与发送失败不自动重试、不推进条件或奖励。
- 条件页仍是原 DialogueForm，等待匹配服务器PageIssued和实际可见帧后，由明确确认按钮发送末页ACK。原原文、缺失QUEST_DESC说明及NEW规则边界保持。

## 实际验证

环境：官方 .NET 8.0.415，Godot 4.6.3 mono；编译和native测试通过共享runtime锁串行执行。

| 检查 | 结果与范围 |
|---|---|
| 原TaskForm纯模型回归 | **95 PASS**，含新增35项BeginTalk能力/owner/TTL/防重/中断门禁 |
| 原条件对白纯模型回归 | **89 PASS**，原ACK、nonce、可见帧和旧请求门保持 |
| 隔离真实Godot控件与Client | **32 PASS**，真实viewport鼠标点击原TaskForm动作与DialogueForm确认；Close/Back/Escape/焦点/换epoch/切NPC/过期/无cap/迟到回复/发送失败 |
| 可移植测试项目编译 | **0 errors / 0 warnings**；复制自当前仓库的原资源 |

所有使用的旧本地美术都先与固定Git ref的真实blob SHA逐一比对，匹配后才复用；TaskForm与DialogueForm JSON按固定ref恢复。没有以“文件存在”替代资源版本核验。

Godot测试链接当前产品三文件与原UI渲染/读取代码，只有无关世界载入的position record与recoverability predicate使用明确标注的测试投影。服务器回复是正确关联的合成夹具；**不声称实际TCP/服务器落盘、Windows启动、GPU像素或完整任务链联合验收**。第一次夹具使用32字符nonce，被原43字符门正确拒绝；仅修正夹具，不放宽产品校验。测试项目放在原UI review下，不新增玩家BAT或要求用户运行测试命令。

最终组合全Client编译由恢复集成线单独记录，本报告不将隔离编译冒称完整Client验收。技能开发仍暂停。
