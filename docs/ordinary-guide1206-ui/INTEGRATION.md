# 1206 原 TaskForm / DialogueForm 呈现候选

仅新增 `client/Business/New_Guide1206ClientView.cs` 与 `client/UI/NewGuide1206DialogueView.cs`。不改 Main、默认菜单、1204/1205、只读 NPC 或发布中的 world-map/selection 源码。依赖独立配对的 Guide1206 shared 协议/绑定与 client coordinator/state；不是可单独默认启用的玩法。

## Main 接口

`NewGuide1206ClientView` 是 internal Control。像现有 generic view 一样挂到 Canvas 后：

- `Configure(Func<NewGuide1206Request,Task>, Func<NewGuide1206ClientContext?>, Func<uint,NewConfiguredEntityState?>, Action<string>)`。
- `ConfigureTracker(confirmed, completed, readRetired)` 连接现有来源任务追踪，绝不客户端产生到达/Visit。
- `Bind(NewGuide1206BindingInput?, bool explicitlyEnabled=false, string? pairedIdentity=null)` 默认关闭；只在明确配对服务端、输入 identity 一致时显式启用。
- `Activate(1206, actualAdmittedNpc)` 只发 Inspect；`Receive` 必须从已配对 typed reply 分流，协议异常不能当本地资源缺失吞掉。
- `Invalidate(bool notifyServer=true)` 失焦/切角色/断线清呈现；`IsOpen`、`OutcomeUnknown` 供 Main 生命周期读。相同 owner Bind 不可消除未知执行/ACK。

## 实际原控件

- 保留原 TaskForm：`NewSourceTaskAction` / `NewSourceTaskClose`。
- 保留原 DialogueForm：`NewGuide1206DialogueText` / `NewGuide1206DialogueAcknowledge` / `NewGuide1206DialogueClose`。
- RichTextLabel 的 `unity_source_text` 保留实际 source page；只来自 `binding.GuideDefinitions.Single().BeforePages`，不手写对白。
- 按钮短标签「确认本页（七页后接取）」；提示明确只有第七页获服务端确认才接取，不直接发奖。
- 每页至少渲染一帧后允许显式点击。等待中禁用，退役 generation 和 exact current display 拦旧回调；没有自动 ACK。
- 只有第七 ACK 的持久化 Active 确认显示接取成功（根 XP 不变）。Ready/Submit/650 增量全部是服务端能力与 receipt，不由 view 推断或发放。

## 有界验证

`tests/Guide1206OriginalUiReview` 在实际 Godot 中实例化完整 Client 内的真实 view，以原资源和真实鼠标输入测试全部七页。输入服务器 reply 是明确的合成 component fixture，不是 TCP/Main/存档验收。独立 adapter 的真实 TCP 验证另归 server lane；最终默认入口仍须同一配对 Main/Host 全链路与 Store 审计。

本地脚本 `ui-guide1206/run-ui-checks.sh` 必须由共享 runtime.lock 包裹；完整编译 300s/6144MiB 总/4096MiB 单，native build120s，native60s。原资源缺失负测只操作独立测试副本并 finally 恢复，保留 canonical。
