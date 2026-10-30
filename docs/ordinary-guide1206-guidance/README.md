# Guide1206 原控件可读性：仅两处来源文案

候选只改 coordinator 第111/164行两个表达式，无动作、路径、能力、lease、目标坐标或来源身份变化。它保留上次核验NPC真实名称，以及来源地点/地图、完整X/Z（Invariant R）和原任务状态。

原候选将“点击仅回访…”置末尾，实际原 tracker 520×132 / source font30 测得其开始约Y211/252，已被clip。改成两行前缀：点击仅回访真实NPC；非地点导航、不自动接取或提交。加原历史状态头共103px，完整可见。

实际 hover 命中 SourceTaskTrackerInspect 的诚实通用只读NPC提示。body 是 MouseFilter Ignore，不能将其 TooltipText 属性存在冒称用户能悬停看到完整坐标。完整来源坐标可在原 TaskForm 通过实际滚轮阅读，测得Active/Ready滚动范围432/370px，均可到底；按钮仍可用。未改通用tracker、font、尺寸或布局。

同候选原adapter49回归通过，实际原Godot控件native20通过。测试使用真实来源页/字体与明确合成的已准入服务器回复，不是Main/Store验收，也不声称GPU截图。原fast Main证据不能冒充该文字修订的最终组合测试。

复现：构建 tests/Guide1206GuidanceUiReview/GuidanceHarness.csproj，RepositoryRoot 指完整已编译repo，CoordinatorSource可覆盖到候选；配置JX2_GUIDE1206_QA_CONFIG、JX2_REQUIRE_VISIBLE=1。将native/RESOURCES.json列出的canonical资源按assets相对路径提供。务必共享runtime.lock；build120s/3072MiB总/2048MiB单，Godot headless60s/2048MiB总/1024MiB单。纯回归项目同RepositoryRoot/CoordinatorSource参数，传config目录。最终仍须将文字与reading lease/cache修复一次性编译配对，不能热替换已编译产品。
