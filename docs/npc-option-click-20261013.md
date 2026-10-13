# 测试 NPC：整行点击、完成状态与轮询竞态（2026-10-13）

## 用户问题及独立原因

用户反馈测试 NPC 菜单难点、点击无反应。实际截图显示说明区覆盖首项，且角色已经 60 级、已学 1245 项技能。

1. 服务端 `server-business/Online/CombatTest/CombatTestService.cs: View` 对已 60 级与已学技能返回 `Enabled=false`，分别带 `combat_test_already_level60` / `combat_test_already_learned`。旧 UI 仍显示相同黄色文字，未告知这些操作已经完成。这类点击不应再次发命令。
2. 对仍可用的操作，客户端每次后台状态查询都会设置所有选项 Disabled。真实 Godot 节点的鼠标按下 → 状态查询 → 松开序列已复现丢失操作。
3. 原版说明标签原为单行，独立测试说明被扩成多行后，选项区域未向下让位。

这三点分别处理；未把已完成行为冒充点击竞态，也未改变服务端禁止重复学习的规则。

## 生产修改范围

只修改：
- `client/UI/GameUi.CombatTestNpc.cs`
- `client/Business/BusinessMain.CombatTest.cs`

### 原版复用与 NEW 差异

按文件名复用 `Assets/Resources/NpcMainWindow.prefab` 对应的 `client/assets/ui/source/LegacyNpcMainWindow.json`。保留面板、行图片、字体资源与原 1012×69 source-unit 整行碰撞区，不复制资源，不增加运行时 SHA 锁。

NEW 适配：说明字号使用 24 source units、固定 102 source-unit 说明区与 12-unit 间距；列表保留原底界，通过滚轮与新增 Godot VScrollBar 查看全部选项。原版 prefab 没有这个新增原生滚动条。仅调整此测试菜单的树顺序，确保滚动条不被原全窗背景 collider 吞掉。

后台查询不再禁用已有有效快照的选项。用户显式点击时只退休本地只读查询等待，晚查询回包不能匹配新命令；现有角色、会话、菜单令牌、快照新鲜度、CAS、服务端保存门禁保持不变。未改协议或服务端，也没有取消已发出的修改命令。

操作提交与保存结果在菜单内持续显示，空状态轮询不擦除结果。已完成的三类服务端 code 明确标注“已完成”；其他禁用项标“暂不可用”，仍不发送命令。取消重复的行文本 tooltip，保留完成/不可用/出城条件说明。

## 定向测试

场景：`res://QA/CombatTestNpcClickProbe.tscn`

测试使用真实 Godot 节点、真实 `Viewport.PushInput` 鼠标按下/松开/滚轮、生产 UI 及请求路由、TCP loopback、合成角色与回包。没有直接发 `Pressed` 信号来冒充鼠标测试。

覆盖：
- 原状负向：说明区重叠、读请求禁用已按下按钮、松开无命令
- 修后：按下/读请求/松开发一条命令，晚读回包不退休命令
- 保存期间连点不重复发，保存后同一个节点恢复可用
- 行左右边缘可点；菜单内提交/保存回执可见且经轮询保留
- 服务端已完成项与其他禁用项分开显示，已完成项不发命令
- 滚轮、滚动条点击、滚动位置保留、底部离开、重新打开

测试中特意启用的合成“升级/学习”行只验证输入路由；真实 Host 的已完成禁用行为另用实际相同的 code/flags 验证，不代表真实 Host 允许重复升级或学习。

结果详见同目录 `npc-option-click-results-20261013.json`。原状旧输出中的 `status=PASS` 仅表示 baseline runner 正常退出；三条 `passed=false` 是保留的缺陷证据，不是修复通过。

## 验收边界

没有 GPU 视觉验收，没有真实 Host 端到端保存验收，没有全客户端回归。这里只报告实际节点布局、鼠标路由与合成协议回包覆盖。没有上传用户截图，没有修改 2423 批的 12 个文件。

## 运行

使用现有客户端 SDK/资源与增量构建环境，构建 `client/Jianxia2.Client.csproj`。设置可写 HOME 与 `COMBAT_TEST_NPC_CLICK_OUTPUT` 为新的输出目录，然后以 Godot 4.6.3 mono `--headless --path client --audio-driver Dummy res://QA/CombatTestNpcClickProbe.tscn` 运行。正常修后运行不设置 `COMBAT_TEST_NPC_CLICK_BASELINE=1`。
