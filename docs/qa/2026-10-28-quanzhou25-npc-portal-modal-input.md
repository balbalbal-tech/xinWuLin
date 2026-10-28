# 泉州普通 NPC：真实场景指针、传送标牌与菜单输入验收

## 已证明的修复与边界

本片修复两个不同的输入问题：传送向导文字原固定 200×64 屏幕热点遮住了文字外的可行走地面；普通攻击栏的父 Panel 在 NPC 窗口打开时仍截获滚轮。文字命中改用当前 Label3D 生成的文字几何投影、4 像素 NEW padding，并拒绝空/不可见/异常几何。原 carrier pivot、实际源模型 mesh、传送授权与源坐标没有修改。攻击栏在 modal/未就绪/无当前 owner/HP 禁行动时隐藏，原攻击发送门禁不放宽。

用户此前黑屏截图的明确错误是 `NEW NPC UI source asset length mismatch: res://assets/ui/source/LegacyNpcMainWindow.json`。它属于此前的资源原始长度门禁及全局失败路径，不是本次两项输入遮挡的根因。相关格式兼容和局部资源失败隔离已有独立修复；本次正常菜单场景不冒称重新进行了损坏 UI 资源注入。

## 实际构建与运行

- 测试基底：已发布 aaf4c0498efc30a13d95d3780118a2800e8114d1 加未单独发布的 prototype-contact balance 候选及两项 UI 窄修复；不含 Generic1204 候选。
- Client：`60d6d3aeabcfb1a77f0aeed85c7946835bc6b0d428b2b85f37814ea62bf4f1e2`，1214 个产品源，167 引用、7 资源；完整实现和全新 Godot generator 编译通过。
- Shared：`5bd62ae7a14ec515364c35e23471e0950749376547fcd1ce1dc83f4c50e0cdb1`。
- Host：`dcdbbd501e0eeb7293ff80e06438fa7dc3f5fb6bf3e7adda29cc1ad6e158fc80`。
- Fresh 普通地图 25 **泉州**，正常 ManualLevel/All31/source-motion 参数；没有 field、PlayerHealth、Generic 或 NPC-status opt-in。1280×720 实际 Godot Main，真实 GameConnection、Host、原 terrain 与 65 个 NPC actor。
- Root 实际运行 23.024 秒：**161 个唯一内部断言 +4 个唯一外层断言通过**。Host/engine 均退出 0，无原生 ERROR；私有运行峰值 20,045,824 B，在原 24 MiB 限制内；输入资源保持不变。

## 正向场景与原始失败对照

1. 先验完整 68 行原人口、65 NPC、城市完整空战斗 health、3 页 roster 最后 ACK、唯一相机及原 terrain（6965 batches /5475 sprites）。实际 ClientInputs 还检查全部 31 图导航（29 native +2 road），不是只带地图 25 导航。
2. 重测相同六个屏幕/地面点和 105 点只读网格。前四个仅落在原文字外 padding 的点不再被 guide 吞掉；余两点实际 caption/mesh 重叠仍命中 guide。真实文字中心和 mesh 仍能被只读 picker 选中。首个真正地面点击就是原失败点 `(550.29504,232.68565)`，服务端正常到达原 native 接近点；并未移动 NPC、guide、玩家初始点或相机来凑测。
3. 全程 6 个真正地面指针 Move，自然接近 NPC `100024845 先锋杨宗保`（空菜单）与 `100024841 代志强`。前者可正常打开、阅读、关闭、重开；后者精确显示 `quest:662:publisher 失窃富商(一)` 与 `quest:661:verifier 遗失的玉器(十)`，共 6 个原始预览页全部由真实按钮请求、原文一致，滚轮到末行。
4. 32 个真实滚轮事件全部到达 SourceScrollRegion 且 offset 有进展。12 次菜单按钮点击均具有有效祖先 clip 内的中心和至少16×16可见命中区域，并由实际 GUI hover 证明目标控件；完整 collider 是否被包含单独保留原始诊断，不把裁剪外部分声称为可见。
5. 四次 NPC modal 打开均隐藏攻击栏，实际按键 `1` 不发 Attack 且不关闭菜单；关闭后当前 ready owner 的攻击栏恢复。此普通场景没有玩家 HP，不据此声称实际死亡门禁已验证。
6. 透明只读代理实录：1 Join、4 Open、8 Read、0 Travel/Attack/field/HP/Generic。代理不改 payload 或顺序，但不声称与无代理 TCP 时延完全相同。末态同 world/hero/camera/epoch、全部 68 行源身份和坐标不变，XP0、背包空、任务未接；真实持久日志只有 Genesis/Resume，没有 Damage、奖励或等级变更。

## 证据与未覆盖

- 历史普通25失败：`quanzhou25-ordinary-npc-main-preparation-r1-20261028/run-once`。
- 修复前 6 点/105 网格实测：`quanzhou25-picker-geometry-preparation-r2-20261028/run-once`。
- 当前实际原始日志及 journal：`quanzhou25-portal-modal-main-preparation-r2-20261028/run-once`。
- 作者只读终审：`quanzhou25-portal-modal-review-r2-20261028/receipt.json`，重新验证 961 个 staged 输入和 118 个 Host assembly pins，并精确对照六点和首个实际 Move。
- 当前实际 Client 的 NPC JSON policy 另有 9 项小验证：`npc-ui-current60d6-format-review-20261028/actual-result.json`。原资源38656B、CRLF/BOM/额外合法空白/minify均接受；坏 JSON、重复属性和超预算仍 typed 拒绝。该小验证不等于实际 UI 局部故障注入。

这些是云端 Linux Godot 的真实软件指针/引擎与 Host 验收，不是用户 Windows/GPU QA；文字几何命中不等同逐像素 alpha 遮挡检测。没有实际执行 Travel，没有声称恢复原 Unity 自动接近、原门户特效或所有748个NPC的实景菜单。未知可执行源任务继续只读，不因菜单显示而授予任务能力。
