# 原任务追踪 HUD 独立呈现组件

## 状态

**未接入 Main，未默认上线。** 两个新 C# 文件和一个原节点子集 JSON；不修改 d645 normalKill27、不修改移动线 Main、不新增启动模式。这里只完成独立原控件呈现/生命周期。组件编译通过 0W0E、Godot 4.6.3 native 22 项通过且无 ERROR/WARNING/leaked；不是完整 Client 重编译或真实任务网络测试。

## 原版来源查证

`balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`：

- `RoleTaskWindow.cs` Git blob `cd84124490a528ffde3169c72a7207a57ffee8a6`。OnInitialize 将 `$taskListTable` 绑定 mQuestTrackList；SetQuestInList 从已接任务列表填充；QUEST_UPDATE/ADD/REMOVE/REFRESH 事件刷新。原行选择 OnSelectQuest 最后调用 Hero.GoToQuester，并处理原版导航/自动战斗等状态。
- `RoleTaskWindowItemSlot.cs` blob `ccb4a068b5352a2cca88b2fb4ff4ec68616e789f`。Label 显示 QuestName，MainTaskInfo 显示 GetShowContent；背景和碰撞区域依据正文高度调整。OnClick_Jiao 本身为空，不可据此声称直接领奖已实现。
- `RoleTaskCanGetTaskSlot.cs` blob `b796b997a7c54463745decbdfeadf774ffab82fa` 属于可接推荐列表，本轮不接入。

三原文件通过官方 fetch_file 固定 ref 获取；UTF-8 原字节重算 Git blob 均匹配，私有 original 目录保存原件及完整回执。

原 Unity `Assets/Resources/MainWindow.prefab` 导出已存在 `LegacyMainWindow.json`，sourceCommit `10997606fbcb870f23762487239e6a5fa9f7db72`。`$taskListTable` 的 serialized m_template 指向 `1532152858763359`、m_templateClassName 为 RoleTaskWindowItemSlot。本轮只提取该模板及全部 9 子节点，**节点/组件序列化字段逐项不改**；新增 adapterNote 标明用途。保留原字体/图片；SourceFonts 另需 simhei 中文 fallback。精确资源与节点清单见 extraction receipt/evidence JSON。

## 明确 NEW 差异

- 当前协议没有任务进度推送，所以**不复刻原版 QUEST_UPDATE 自动刷新**，不从怪物 HP/RootDeath 猜进度。仅 controller 已确认 Inspect 的 Active/Ready 任务能形成 tracker snapshot。
- 明确单条“上次核验”呈现；不是全部已接任务目录、自动任务追踪器或任务保存系统。controller 将已完成/已删除任务设为 Current=null，view 退休。
- 原行点击的 GoToQuester 改成安全的 **RequestInspect** 回调；无自动寻路、Accept、Submit、ACK、奖励能力。来源 NPC 不在接触范围/owner 未准入/生命不可行动/旧 mutation 未知时 controller 必须拒绝 CanInspect。
- 原模板原本依赖 NGUI table/tween 定位；独立 view 用 NEW 设计坐标定位，复用原字体、背景、标题、正文、碰撞按钮，不画替代面板。隐藏原 `$Jiao` 装饰、特效占位和重复背景，避免误导可提交。
- 原正文区域加首行、Top 对齐的“上次核验 · 非实时进度”。长目标可裁切，但非实时提示不被正文挤掉；完整目标在 tooltip。尚未实现自动滚动的任务长文本详情，完整正文仍由原 TaskForm 承担。

## 接口与生命周期

INewSourceTaskTrackerAdapter 只含 Current、IsCurrent、CanInspect、RequestInspect。没有 wire/capability/reward 字段。DisplayOwner/DisplayRevision/QuestId/Phase/title/objective 是 local presentation，不能冒充服务端凭证。

view 在资源构造前验证基本模型；controller 的 exact snapshot/owner 校验不在本地资源 catch 内。每个 exact snapshot 只允许一次显式 read 回调，Close/re-show 不重置。controller 必须在真正新回复或已退休只读失败后创建新 snapshot 才可再读。绝不能因为 view 关闭/重开/资源错误清除 mutation unknown。

同对象 IsCurrent=false、Current 替换/移除、树退出立即退休旧控件与回调；恢复准入不会自动复活旧 UI 或发请求。构造失败释放本 view 资源并继续抛错，不吞模型错误。

## 测试及负控

22 项包括实际原节点/鼠标行点击，1280×720/1920×1080/2560×1440/2560×1080 可点区域，双击/重复 callback、Close/reopen、owner 替换后旧回调、unknown/unavailable 只读门槛、地图/死亡失效与恢复、ExitTree、模型错+资源缺失优先失败、资源恢复、420 字/70 行目标保留首行非实时提示、任务移除退休。

早期 native1 因测试闭包漏 simhei fallback 失败，补私有依赖后通过；没有改生产字体工厂。中间 native2 不是最终代码证据。

对照 fixture `BottomStatusTrackerView.cs` 仅恢复“状态提示放长正文末尾”的旧策略；同最终测试在第 21 项失败，证明新用例能捕捉提示裁切风险。它是有意窄故障注入，不是旧全产品回放。最终重编译/22 项 native 终态另存，不能将负控 exit1 当成功。

## 重放/后续接线

默认 harness 引用完整 Client 已编译类型，不再无条件重复编译同名源。组件先行/负控本轮显式 CompileTrackerSources=true，使用不含 tracker 类型的 d645 Client 依赖闭包，并传 ClientAssemblyDirectory、TrackerSourceDirectory 编译独立 Godot harness；资源使用私有 copies，因为测试会临时移除 JSON 并 finally 恢复。对照可传 TrackerViewFile 指向 fixture。最终生产程序集尚需在 main 接线时正常完整构建。

后续 controller 必须绑定实际连接/角色/map epoch、已确认任务 snapshot 和来源 NPC；缓存跨地图是否只读保留、何时隐藏由 owner 设计明确，不可直接放宽现 contact 校验。实际Main原任务/三杀/提交证据仍由 normalKill 线单独提供，本组件不借用它声称上线。
