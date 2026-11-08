# 普通选角入场与跨图权威：源码和证据分层

2026-11-08，固定审计 `b40e2c87871573553ad2340f415fc12a3b67d7a2`。这是独立只读审计，无玩法修改、无运行时人物数据。不是重跑历史验收，也不宣称原GS互操作。

## 结论

普通目录入口不是仅把角色名字换到画面上：生产源码将选中的实际WorldSave传给同一stream上的ServeSelected；Join必须消费单次、15秒的服务端引用，并匹配实际存档、传输引用、角色与根摘要。然后从该存档绑定OwnerLease和ConnectionGeneration。该链条是NEW服务端权威，不能据此宣称恢复原版账号/选角协议。

跨图任务导航不沿用旧地图的任务操作权限。当前导航意图要求同transport、本地/接收generation、角色、连接generation和life；只接受预期地图1、epoch恰好+1且revision越过Travel请求。Main继续等当前RecordedQuestJournalContext及NpcApproachAdmitted，再做新地图隐藏Read并核对request/view/owner/deployment及任务事实。这里的事实匹配不等于服务器任务实例ID连续性证明。

## 可复核调用链

1. `NewOrdinaryCharacterLobbyHost.cs`：Select → directory.OpenGameplay → 构造SelectionAuthorization → selected_awaiting_gameplay_join → ServeSelected(game.WorldSave)。选角回复本身不等于完成Join。
2. `NewOrdinaryCharacterSelectionAuthorization.cs`：保存实际save和stream引用，核验IsCurrentGameplay与角色/姓名/职业；Consume拒绝重用、异stream/异save、错误selectionId、非空accessToken、超过15秒以及根摘要变化。
3. `New_ConfiguredWorldHost.cs`：目录Join分支走AuthorizeDirectorySelection，仍检查既有协议/配置绑定。
4. `New_ConfiguredManualLevelWorldSave.cs`：Consume成功后BindAuthorizedOwner，绑定该Aggregate的CharacterId并生成连接代数；Commit无OwnerLease即拒绝。
5. `NewRecordedTaskNavigationIntent.cs` 与 `New_ConfiguredWorldMain.TaskNavigation.cs`：稳定身份→预期Position过图→新owner准入→隐藏Read→匹配事实→后续靠近，不把发送完成作为到达或任务权限。

## 既存证据应如何使用

| 证据 | 真正证明的范围 | 不应外推 |
|---|---|---|
| `docs/MOBILE_MAP_SESSION_ISOLATION.md` | 链接生产facade/connection、合成loopback，控制writer semaphore；取消尚未获socket写入准入的旧ready45 | 不是普通目录Host/Main；无法撤回已发字节；empty45没有map request ID，不是通用线级过图隔离 |
| `docs/qa/ordinary-cross-map-task-navigation/README.md` | 既存真实普通选角与Main窗口：准备1→3，后续3→1，独立Store验证完整106→110仅Resume/Travel/位置写入，任务1204保持Active0无发奖 | 报告91项纯测试是合成身份/事实；真实成功路线不等于真实取消/死亡/所有地图覆盖；Store观察实例连续不增加wire字段 |
| `docs/qa/ordinary-native-four-map-admission/README.md` | 既存真实Main 1→38→67→105→71、四次Travel，独立Store完整前缀及两次Resume+四次Travel | 无攻击/复活/背包读取；不等于这些地图的战斗/任务/像素验收，也不等于全部31图 |

上述报告均有自己的构建哈希和窗口。当前导航源码已列入1204–1209条件，不能把最早仅1204的91项/两个Main窗口直接当所有分支的最终覆盖。反过来，也不能因最早报告只写1204就断言后续分支尚无实现。

## 剩余差距和建议验收

- 保留原版协议与NEW普通目录/任务导航的区别，勿把mobile empty45结果移植为普通目录Join证据。
- 新提交若改变选角到Join链条，需要同一最终Client/Host的正常选择→Join、过期/异stream/重复挑战负例与旧根未改写证明；本审计只验证源码条件存在，不替代行为测试。
- 跨图取消、死亡、断线、迟到旧回复等仍应分别列出实际Main窗口与Store差异；不要将纯状态机用例计入实际客户端交互次数。
- 原协议任务实例标识缺口不能用客户端匹配QuestId/phase补足；未来若新增实例连续性能力，应明确NEW协议与服务端存储依据。

`manifest.json`固定本轮所读12个文件摘要；`verify.py`检查基线、摘要与关键链路条件，`result.json`只代表静态审计通过。运行：`python3 docs/feature-gaps/map-authority-20261108/verify.py /path/to/b40e2c878-checkout`。无完整构建、真实Host/Main、原GS或Windows验证。
