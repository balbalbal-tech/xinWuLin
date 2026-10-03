> 来源范围纠正（2026-10-03）：最新要求不依赖 worlddb.bin 及其导出JSON/CSV/缓存映射。本文涉及角色、NPC、物品、技能、任务数值/规则的结果仅为历史 client-ref 重建 fixture，不是 GS 权威或 GS 玩法恢复；相关复现命令现暂停。原 Unity UI/美术及独立交互框架可保留。详见 [UI_DATA_AUTHORITY_CORRECTION.md](UI_DATA_AUTHORITY_CORRECTION.md)。

# 原任务滚动初态绑定

实际截图显示原 QuestListForm 左侧首行下方约 306 源像素的空白。来源为原 UIPanel 的 `mClipOffset.y=306`，但恢复界面没有执行内容重置。

固定源码的 `Assets/Scripts/Assembly-CSharp/UI/Forms/MainWindow.cs:311` 只有打开 QuestListForm 的未移植注释。遍历固定源码未找到 QuestListForm / UIScrollView / UITable 类或 ResetPosition 消费调用。因此本次明确是使用原 reset 参数的新绑定，不宣称找回缺失控制器。

原左右 UIScrollView 序列化均为：`movement=1`、`contentPivot=0`（TopLeft）、`relativePositionOnReset=(0,0)`。首次打开按这些参数将内容顶部放入原裁剪窗口。源 GameObject Transform、UIPanel mClipRange/mClipOffset、所有原模板位置/字号/宽度都未修改，变化只发生在无视觉滚动适配器的滚动偏移。

选择已滚动到的任务时保留左侧列表偏移、详情从顶部开始；不相关服务器快照刷新保留两侧用户偏移；明确关闭再打开重新应用 reset。原 NPC 逐段对白、角色列表和行囊没有被改用新初态。

## 验证

- SourceUiScrollProbe：12项，实际滚轮访问首/末行并点击末行，验证两侧 offset 的保持/重新打开重置，确认原 Transform 与306序列化值不变
- 本版原 NPC/任务/token 回归：41项
- 本版原角色创建/选择/封存恢复/图标padding回归：49项
- 本版原登录/行囊回归：32项
- 独立UI构建0警告0错误，四个运行日志零ERROR

这些是合成快照的实际 Godot 输入分发测试，不是新一次真实TCP/主地图截图验收。原 Prompt 仍按其现有生命周期自然消失，没有为截图移除。

证据：scroll-probe-build.txt、scroll-probe.txt、scroll-regression-npc.txt、scroll-regression-characters.txt、scroll-regression-login-bag.txt。

```sh
source /path/to/shared-game-dev-tools/env.sh
bash client/QA/run_source_ui_slice1_probe.sh SourceUiScrollProbe
```
