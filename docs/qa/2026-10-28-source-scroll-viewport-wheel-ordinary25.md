# 原界面小滚动窗步长与普通泉州 NPC 实景回归

## 本次改动及基线

`client/UI/SourcePrefabView.Layout.cs` 仅调整滚轮步长：有限且正的本地视口高度使用 `min(90, height / 2)`，无效高度不移动。仍只处理按下事件，保留方向、边界钳制、事件消费、原有 Factor 忽略行为与拖动；没有修改任务/网络/存档授权。

基底为已发布 `f57dbc5820bd99c8c0428c609a2077290b62b22c`（包含 1185 模型改动），仅再叠该单文件。完整实际 Client：

- Client `172d28f8a5475e3ec9bf5b381560b8050afda68b4b5dac0c55548cfce469e5aa`
- Shared `5bd62ae7a14ec515364c35e23471e0950749376547fcd1ce1dc83f4c50e0cdb1`
- Host `dcdbbd501e0eeb7293ff80e06438fa7dc3f5fb6bf3e7adda29cc1ad6e158fc80`

新 Client 为 1214 源文件、167 引用、7 资源、7 个全新生成器的完整实现编译；不是引用程序集验收。普通玩法未启用 FieldAI、玩家 HP、Generic1204 或 NPC 状态侧车。

## 故障依据与本次范围

Generic1204 独立实景 r9 曾证明：原选项窗实际高 70 本地单位（缩放后屏幕约 46.67 像素），每次固定移动 90 本地单位；目标行在 offset 90/180 之间往返 80 次，事件全部到达，却不能同时满足文字完整可见与按钮中心可点。历史失败保留。

这是小视口滚轮可达性问题，与此前的 Portal 字幕热区、工具栏遮挡，以及旧 `LegacyNpcMainWindow.json` 固定长度检查导致全局黑屏，分别属于不同原因。本改动不重新引入资源固定长度/哈希门禁。

## 实际结果

Root 执行 `quanzhou25-scroll-step-main-preparation-r4-20261028`：**191 个唯一内层断言 + 4 个唯一外层断言全部通过**，26.407 秒，Host/engine 均退出 0，无原生错误。私有峰值 20,094,976 B，小于 24 MiB；观察到的合计 RSS 峰值 2,574,950,400 B，小于 5 GiB。运行后全部输入保持一致。

### 原控件真实输入：新增 30 项

在创建 Main 前，分别建立真实 `SourceScrollRegion` 控件，以正常 `SetContent` 接入内容，并通过真实 Viewport 的软件鼠标事件测试；不调用 `SetOffset`，不直接调用 `_GuiInput`。

| 本地视口高度 | 实际单次步长 | 内容滚动最大值 | 按下滚轮到达数 | 实际拖动距离 |
|---:|---:|---:|---:|---:|
| 70 | 35 | 930 | 83 | 20 |
| 180 | 90 | 820 | 83 | 20 |
| 300 | 90 | 700 | 83 | 20 |

每组均验证：控件实际可见且命中、按下移动、释放不移动、上下方向、Factor 既有语义、滚至顶/底钳制、全部按下事件被接收/处理、原指针拖动，以及退出前原生控件释放。之后才开始真实 Main/Host 场景；该组件测试未产生世界操作。

### 普通泉州完整回归：原 161 项原序通过

- 新建普通人物进入地图 **25 泉州**，真实 ClientInputs 加载全部 31 图导航（29 native + 2 road）；本图原地形 6965 批、5475 sprites，68 源实体中的 65 个 NPC 挂载。
- 3 页 roster 及最后 ACK 完成；城市合法的 0 战斗健康行完整发布。
- 以 6 次真实地面指针移动到不变的原 NPC 坐标附近，4 次真实 NPC 点击开窗、8 次只读源预览请求；未反射调用游戏动作。
- `100024845` 先锋杨宗保：空选项菜单正常显示、关闭并重开。
- `100024841` 代志强：`quest:662:publisher`「失窃富商(一)」及 `quest:661:verifier`「遗失的玉器(十)」共 6 页源文字，真实滚轮可读至底部并关闭重开。未把只读源绑定伪称可接任务。
- 46 次菜单实际滚轮均到达；12 次选项/关闭指针使用有效祖先裁剪区内的可见中心、非零可见面积与实际 GUI 命中。原碰撞矩形部分超出裁剪区时保留诊断，不声称整个矩形都可见。
- NPC 模态期间普通攻击栏隐藏，真实键 1 不发攻击；正常关闭后恢复。原 Portal 文字/网格命中仍可选，旧纯字幕 padding 点可作为地面点击；本轮没有发送 Travel。
- 世界、角色、摄像机与 epoch 保持同一实例，68 个源行身份/坐标未变。
- 8 份真实 fresh schema5 提交的原始哈希及前链复核通过；本图仅 Genesis、0 Damage，经验 0、物品空、等级 1，1201/1202/NEW1203 均未接取/奖励。

## 证据与边界

- 实际输出：`quanzhou25-scroll-step-main-preparation-r4-20261028/run-once/{world-result.json,runner-result.json,proxy-observations.json,journal-verification.json}`。
- 逐输入及存档链复核：`quanzhou25-scroll-step-main-review-r4-20261028/receipt.json`，重读 3506 个唯一固定输入、961 个 stage 项，并重新执行实际 ClientInputs 的只读 postflight。
- 新增控件 30 项独立审阅：`source-scroll-viewport-wheel-independent-review-r2-20261028/receipt.json`。
- Generic1204 的实际 61/7 闭环另有独立 QA，不将其任务结果归入本普通场景。

这是 Linux headless Godot、原资源与真实网络 Host、软件 Viewport 指针的实测。透明观察代理不改 payload/顺序，但不声称与原 TCP 延迟等价；未做 Windows/OS 硬件滚轮/GPU 视觉一致性验收，未声称覆盖全部 748 NPC，也不将这个 NEW 步长称为已恢复原 Unity 数值。
