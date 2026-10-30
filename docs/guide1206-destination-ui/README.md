# Guide1206 单独地点入口 UI 候选

生产仅两个文件：可选 `INewSourceTaskDestinationAdapter` 合同、新版 `NewSourceTaskTrackerView`。隔离候选，不热改 final41。Main/普通Move规划及完整编译/真实Host/Main证明由各owner集成后单独验收。

## 原来源和 NEW 差异

继续使用 `LegacyTaskTracker` 的真实 `MainWindow.prefab` template、字体、美术和原行。新增入口复用真实 `$Jiao` 文本/按钮（原文字 `[交]`、原button源行36750）；这是明确NEW重映射，不冒称恢复原“地点导航”。原小文本框70宽不足四字，使用renderer既有 `unity_bound_text_rect` 将该文字适配成160×44、原font30，实测四字宽120。footer在原520×202 NPC行命中框下12px，无覆盖。

- 原行 `SourceTaskTrackerInspect` 仍是回访上次核验NPC；旧callback、检查和一次性Inspect latch不变。
- 新按钮 `SourceTaskTrackerGoToLocation` 标签“前往地点”。仅 quest1206 / Active / adapter实现可选接口才呈现。
- tooltip明示 NEW，仅步行，服务端判定到达，不接取/提交/发奖；取消只撤本地意图，不能声称停止已发送Move。

## 主控合同

`bool CanGoToLocation(NewSourceTaskTrackerSnapshot row)` / `void RequestGoToLocation(NewSourceTaskTrackerSnapshot row)`。

UI只给exact current row，绝不传任意坐标、map/landmark或伪NPC。主控必须重取当前owned Guide binding目标，并同步将已准入intent置Pending，使第二次callback的Can为false；所有owner/map/life/unknown/modal/nativepath/预算检查属于主控。每帧UI读取Can；取消或终态后的重新启用由主控裁定。UI不替主控清unknown，也不永久消费同row，避免取消后不能重试。新按钮接受当前UI事件后再dispatch，避免关闭/切换控件时地面press穿透。

## 验证边界

实际Godot原控件+原font的component fixture，最终29 PASS / 1.76秒（含close/reopen保持主控Pending）；adapter是明确合成的本地意图计数器，未调用真实Move/Host。四分辨率：1280×720、1920×1080、2560×1440、2560×1080。检查footer与NPC行不重叠、label完整、原pointer独立分流且无地面press、pending重复拒绝、stale/unknown/非Guide/Ready/旧adapter无新动作、cancel后可再请求且不清原Inspect latch。

窄fixture直接编译exact候选view源并引用完整已编译Client中的其余原UI类；只在fixture压制CS0436（有意同名候选覆盖引用DLL旧view），不改产品warning设置。完整Client正常编译不能依赖此压制，需集成owner另跑。没有GPU截图/真实Main成功宣称。

复现测试项目 `tests/Guide1206DestinationUiReview/DestinationHarness.csproj`，参数 `RepositoryRoot` 指完整已编译repo、`UiSourceRoot` 指候选UI目录。资源按RESOURCE_INPUTS.json提供；本地仅符号链接canonical，无复制新资产。共享runtime.lock，build120s/3GiB总/2GiB单；headless60s/2GiB总/1GiB单。
