> 来源范围纠正（2026-10-03）：最新要求不依赖 worlddb.bin 及其导出JSON/CSV/缓存映射。本文涉及角色、NPC、物品、技能、任务数值/规则的结果仅为历史 client-ref 重建 fixture，不是 GS 权威或 GS 玩法恢复；相关复现命令现暂停。原 Unity UI/美术及独立交互框架可保留。详见 [UI_DATA_AUTHORITY_CORRECTION.md](UI_DATA_AUTHORITY_CORRECTION.md)。

# 原 NPC / 对白 / 任务窗恢复

本切片固定 Unity 来源 `10997606fbcb870f23762487239e6a5fa9f7db72`。原 GameObject、Transform、组件序列化字段、图集与字体来源均保留在 JSON 和 manifest 中；没有创建替代面板、卡片、按钮画稿。

## 原窗与接线

- `NpcMainWindow`：16 节点，`$selectGrid?` 的原模板与 70 像素行距，`$connectLbl` 的原文字位置/字号；原 topAnchor 为文字底部加 17、bottomAnchor 为背景底部留 20
- `DialogueForm`：11 节点，原 `$clicksBtn` 推进每条服务器 Lines；NGUI 色码转换到富文本，`NpcName` / `PlayerName` 替换为实际名称
- `QuestListForm`：70 节点，原左右 UIPanel 裁剪、源 UITable 的单列与 padding，原列表模板与详情/奖励槽
- `TaskForm`：29 节点，原 `$taskInBtn` / `$FinishBtn` 分别提交 accept / claim，原主体滚动区域与奖励槽

`GameUi.HandlePacket(Op.NpcDialogue)`、`OpenJournal()` 的现有入口保持不变，无 Main 接口改名。原未完成业务控件禁用或明确说明。原任务描述 stringCN 在 1201/1202/1203 均为 null，界面明确“原任务描述为空”，没有编造原文。目标文字由原条件类型/目标ID/实际进度构成，未知条件与前置门槛直说。原经验奖励使用 NativeExperience 体系，不显示演示银两。演示副本入口保留，通过原 TaskForm 控件操作并明确为演示模式。

## token 与取消

只有玩家推进完所有服务器原对白，且最后一段已滚动到底，才发送 `QuestRequest(Action=talk, QuestId, NpcId, DialogueToken)`。打开、滚动、收快照、Esc/关闭、切换窗口均不会消费 token。每个请求有 RequestId；同一任务等待响应时禁止重复提交。交付奖励仍需独立点击原任务完成按钮，不能对白结束即自动领奖。

稳定 QA 控件名：`DialogueNext`、`DialogueText`、`DialogueTextScroll`、`CloseDialogue`、`NpcQuest_1201`、`TaskAccept_1201`、`TaskClaim_1201`、`QuestRow_1201`、`QuestListScroll`、`QuestDetailScroll`。`SourceDialogueRemaining` 只读状态用于验证。

## 裁剪、点击和长文

长文保留原宽度、字体、字号和全部字符，使用源框内的无视觉滚动适配器；不会省略尾部或另造分页。原文本源串保存在富文本节点 metadata。鼠标点按继续对白，拖动/滚轮只滚动。

Godot GUI 命中顺序不跟 CanvasItem z 一致，NGUI 的大背景 collider 会截获高层前景按钮。`SourceDepthButton` 以原 panel/widget depth 检查更高层可见按钮及祖先裁剪，避免背景穿透/截获，不改源布局。退出时解绑 view 引用，probe 显式释放场景后进行资源回收。

## 验证结果

`SourceUiSlice3Probe` 独立小项目构建 0 警告、0 错误，41 项通过，实际 pointer down/up、真实滚轮，最终日志无 ERROR。测试覆盖原窗节点、色码/姓名、取消不发 token、接取、重复提交禁用、逐段读取、仅最后一次发送正确 token、交付独立操作、原任务列表/奖励、长段全文、滚动边界。

测试是合成服务器包，不建立 TCP，不改变用户账号。主客户端窗口/TCP/地图实际交互由集成验收另行记录。本轮通用 hit-test 后重新运行 slice1（32 项）和 slice2（49 项）均通过，未放宽旧断言，两者日志无 ERROR。

运行：

```sh
source /path/to/shared-game-dev-tools/env.sh
bash client/QA/run_source_ui_slice1_probe.sh SourceUiSlice3Probe
```

脚本不导入全项目；slice3 分支也不调用 editor import。任何 ERROR 会以非零退出。

## 明确保留的原资源缺口

- 原保留 NGUI 的 `UIItemTexture.m_path` 依赖现在一并复制、校验原字节、记录原声明大小/图片自然大小。原 NGUI 默认 sizing/pivot 消费者在固定源码中缺失；没有猜布局，因此这些动态装饰还未绘制。已保留 `NPCduihua_bg02`、`form_tbg2` 及先前角色/背包窗口的同类依赖。原 NPC 图集主框 `bg_NPCduiHuaKuang_chaoDa` 正常渲染，不拿动态装饰替换主框
- 原 atlas 内缺名 `_fm-01` / `_fm10` 等仍明确列在 manifest warnings，不生成替代图
- 原 TaskForm 动态业务消费者缺失；保留原文字组坐标，只在文字增长产生覆盖时向下扩展后续原组，再由原滚动框裁剪
- 原任务放弃、任务帮助与未恢复服务宿主没有臆造成功结果
- SkillForm、原战斗快捷槽、UnitIcon2D、BattleTipForm、原选择圈仍待后续切片，不能把本切片称为全部 UI/战斗恢复
