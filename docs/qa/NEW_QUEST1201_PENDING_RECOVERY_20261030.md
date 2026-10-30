# 条件对白等待态不再隐形挡住重连

检查默认模式的普通NPC/任务关闭与迟到回复路径后，没有据此改动已具备请求关联和Close/Back门禁的NPC只读菜单。实测找到的是原1201条件对白等待态：`ExpectPage` 尚未创建任何原面板，就设置全屏 `MouseFilter.Stop`，挡住头部“重新连接”的真实鼠标点击。Escape可以关闭，故不是不可恢复的死锁，但不应要求用户猜测一个看不见的模态窗口。

## 证据与修正

- 原 `NewQuest1201ConditionDialogueView.cs` Git blob：`93cf5671240326a7325277048b86256cb2d07552`（基线 `ff8e5df0cc2e0532917d6a4703a1d9063bb6ff54`）。此前TaskForm三文件修正不改此文件。
- headless首次夹具把header固定在默认64×64视口之外，该次点击结果不能证明缺陷。修正夹具为真实1920×1080并先验证header按钮可点后，**同一夹具在原文件通过阳性对照、随后失败于等待态重连检查**；未因夹具问题放宽原任务协议。
- 产品只改一文件：未挂载页面的等待态 `MouseFilter.Ignore`；有效相关服务器页进入原DialogueForm挂载时恢复 `MouseFilter.Stop`。原UI、美术、nonce、ACK、scope、过期、关闭和generation逻辑均不变，不新增恢复按钮或玩法入口。
- 等待态 `IsOpen` 仍为true。已检查当前Main `_UnhandledInput` 和 SourceHudVisible/ManualOpenAllowed/GuideInteractionAllowed 保留任务打开门禁；不会把GUI透传等同于允许行走、攻击、开背包或执行其他任务。本项是源审查，不冒称整世界鼠标联合验收。

## 实际验证

官方 .NET 8.0.415 / Godot 4.6.3 mono，统一runtime锁，执行开始后计时的有界新进程组，禁用nodeReuse/shared compilation。

- 正确视口与阳性对照下，原文件预期失败于“等待时header重连可达”。
- 修改后独立项目编译 **0 warnings / 0 errors**，**28项原DialogueForm真实控件检查通过**：等待态可点重连但不ACK；旧/替换/关闭回复不重开；有效原页保持模态；实际确认一次；原关闭、畸形nonce、Escape、焦点、scope、超时均保留。
- 测试项目不依赖绝对恢复路径，默认引用当前仓库真实产品文件。五个原资源来自此前已按固定Git blob核验的恢复副本，不用旧DLL冒充新代码。
- 不复做此前已通过的32项TaskForm集；本次是不同的等待/恢复边界。既有纯模型没有行为修改。

边界：服务器页为合成正确关联夹具；无真实TCP/服务器落盘、Windows、GPU画面或全图声明。在已通过的40文件组合stage独立副本中，仅覆本次一个产品源文件；实际完整Client重新编译通过 **0 warnings / 0 errors**，耗时107.21秒，组峰值RSS 3,379,276 KiB。源差异逐文件核验只含本文件；未修改原组合stage。技能和物品使用/丢弃功能均不扩展。
