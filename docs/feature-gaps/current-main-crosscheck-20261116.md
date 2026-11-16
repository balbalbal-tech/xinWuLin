# FG-EQUIP-FEEDBACK-003：当前 main 对照补记（2026-11-16）

## 固定对照与范围

原客户端固定于 `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`；已有 NEW 源码对照固定于 `balbalbal-tech/xinWuLin@68fe13bdd9b0305edf6c7e7c8c1bfd6dc2b3324c`。本补记复核当前 `main@16f025e7d7943939df8fa4c6ed8b0be9d4319ff1`，只更新代码现况，不改写既有来源证据或测试结果。

既有原/NEW 文件摘要与行摘录在 [evidence.json](equipment-feedback-return-20261111/evidence.json)。当前 main 与旧对照之间，训练装备客户端状态、Main 接线及视图均有后续变化；本轮按当前检出源码逐段核对，不把旧编译和组件测试当作当前 HEAD 结果。

## 固定原版事实

- 原 [装备详情点击处理](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/EquipTip_Single.cs#L1712-L1733) 调用装备发送，再在普通分支关闭表单；原 [卸下处理](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/EquipTip_Single.cs#L1777-L1784) 调用卸下发送后关闭表单。
- 原 [ItemStorage](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ItemStorage.cs#L693-L722) 的 `EquipItem`／`DeEquipItem` 在发送后返回 `InvErrorOK`。这记录的是客户端发送路径的同步返回值，不是服务器持久化成功回执。
- 原 [响应处理器](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L3074-L3105) 将装备、卸下响应分别转换为 `OnItemHandler`（卸下还通知 `SpellInfoRefresh`）；物品创建、移除、更新则是独立处理器。这些消息差异不能推导完整物品更新顺序或对应存档提交时点。

## 当前 main 的实际行为

- [客户端状态](../../client/Business/NewTrainingEquipmentClientState.cs) 只在同一已认证会话与当前 owner 下显示；`CanReturnToInventory` 还要求窗口打开、无请求/变更/未知结果、无 prompt/preparation 且有当前快照（当前文件第 44–47 行）。`Confirm` 的回复校验要求 store revision 增加、aggregate 与 operation receipt 改变，并分别验证领取、装备、卸下的数量/库存守恒（第 154–171 行）。成功文案明确表示已保存；未知结果继续锁定本会话。
- [Main 接线](../../client/Business/New_ConfiguredWorldMain.TrainingEquipment.cs) 另要求同角色、连接、地图、map epoch 和 world revision，且排除冲突窗口、命令或排队移动（第 69–84 行）。显式返回会先执行原有 Close 语义，再 `OpenInventory()` 发起一次新的只读读取；它不是回放装备页面打开前的表单栈。
- [训练装备视图](../../client/UI/NewTrainingEquipmentView.cs) 将该动作标为“返回只读背包（重新读取）”，并在新视图代际重建按钮时把滚动归零（第 40–50 行）。

因此，当前 main 已将操作确认、手动返回和新的背包读取分为不同步骤，并保持未知结果时不可返回/重试。它没有复刻原客户端“装备详情立即 PopForm 并恢复前一页面”的导航，也没有将原响应事件直接等价为当前存档 receipt。

## 精确差距与既有证据边界

本项目前是已记录的**行为差异**，不是根据现有资料发现的生产缺陷。若目标是恢复原版页面返回，需要先决定在服务端结果未决时如何呈现；不能为模拟原即时关窗而绕过当前 unknown/prepare 锁，也不能把背包刷新失败写成前一笔提交失败。

主索引 [FG-EQUIP-FEEDBACK-003](../FEATURE-GAPS.md#fg-equip-feedback-003原装备关页刷新与失败提示不是同一结果凭据) 已记载原来源与 NEW 回执边界。其引用的组合测试、视图检查仍以各自历史输入为准，不是当前 HEAD 的重跑；本补记仅做固定字节来源与当前源码的静态交叉核对，未编译、未运行 QA、Main、Host、Store 或游戏，也没有更改生产功能。
