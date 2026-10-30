# Normal Kill 原 TaskForm 生命周期边界

## 范围和结论

本轮只有独立测试和文档，**没有生产修改**。使用已冻结 normalKill27 Client `d6459d616fd159d706a99650d18ff35d2c1f3e9774dfad6cf85192b8462d88e1`。Godot 4.6.3 Mono 原 TaskForm 实际节点/鼠标输入 34 项通过，编译 0 Warning/0 Error，native 退出无 ERROR/WARNING/leaked。沿用原 22 项并加 12 项生命周期断言；不是新增 34 项不同功能。

上下文、NPC 和权威回复均为明确测试夹具。Main 只调用未挂树实例的实际身份协商/接触距离小入口；**不是完整 Main、TCP、实际击杀、RootDeath 或真实 roster ACK 回放**。真实完整任务/怪物/死亡账本由独立 Main 与 Store 验证，不能将本报告替代它们。

## 当前产品行为（静态核实）

- Main 不把怪物 HP=0 推导成任务进度，也不接收 Store 内部 RootDeath 作为任务计数通知。正常 Kill 进度只由当前请求的权威 `Snapshot.CreditedCount` 更新。
- 目前没有野外实时任务追踪栏或自动 Inspect。用户回来源 NPC，打开任务或点原 TaskForm 的“重新核验”，才请求新进度；这不是自动完成/领奖。没有把旧值标作实时值。
- `New_ConfiguredWorldMain.DefaultGeneric.cs:DefaultGenericContext` 要求 `OrdinaryLifeWorldCurrent`、`ordinaryLife.CanAct`、`all31Client.Ready`、当前 owner/地图 epoch、无移动/其他模态冲突。
- `New_ConfiguredWorldMain.OrdinaryPlayerLife.cs:OrdinaryLifeWorldCurrent` 验证同地图 epoch 的全部 roster 页已写 ACK、当前生命/实例/位置 owner；**不是每次 RootDeath 都产生新的 roster ACK**。
- `All31/NewAll31CombatClientState.cs:Ready` 要求已发布完整 health、没有 partial/committed 待补 checkpoint、没有 attack pending。`AcceptHealth` 完整验证并发布后才恢复 Ready。
- 角色死亡时 `AcceptOrdinaryPlayerLife` 调用 `RetirePlayerGameplayForDeath`，退役正常 Talk/Kill 呈现。恢复生命/完整入场本身不重开旧 UI，也不自动发送 Inspect。
- `New_DefaultKillClientCoordinator.ContactCurrent/Tick` 绑定精确连接、角色、位置（含 map epoch/revision）、NPC 实体 generation。失效旧树退休；Execute 未确认必须保留 unknown，复活不解除。

## 新增实际原控件断言

1. 非 pending 请求号的进度回复不更新 0/3、不主动发请求。
2. Main-supplied CanInteract=false 导致旧原控件树退休。
3. 恢复 CanInteract 不自动重开/发 Inspect。
4. 鼠标点击旧按钮位置不触发旧回调。
5. 未恢复准入时显式 Activate 仍不发请求。
6. 恢复后显式重开只发新 Inspect。
7. 匹配新回复才显示 2/3。
8. map epoch 更换退休旧 TaskForm。
9. 旧 epoch 的 Ready/Submit 回复不能重开。
10. 显式新 epoch Inspect 使用新 scope。
11. 同 NPC ID 的 generation 替换退休旧控件。
12. Execute 后失去准入/恢复仍 unknown，不能重试。

本轮未发现需要改动冻结生产的边界缺陷。任务进度必须主动核验是当前明确限制，不能称为自动实时跟踪已实现。

## 重放

测试 csproj 的 `ClientAssemblyDirectory` 可指向完整 d645 编译闭包（Godot .NET 4.6.3）。使用 normalKill27 同源四配置，环境变量 `JX2_NORMAL_QA_CONFIG` 指向其目录。复制已验证原 TaskForm 六资源到私有测试目录 `assets/ui/source`；不可用 production 资源符号链接，因为测试包括临时删除并 finally 恢复。

同 runtime.lock 下先 dotnet build，再 Godot --headless --path 测试目录。私有 run.sh 记录本地精确命令。资源清单见证据 JSON，配置和 DLL SHA 均固定。
