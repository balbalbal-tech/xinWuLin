# 原版路径执行与 NEW 地图路线预览的边界

2026-11-14 源码核对。原客户端固定于 `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`；当前实现固定于 `balbalbal-tech/xinWuLin@5d5d32593a2492e5cf56be48d0fa45d91370e433`。三份文件的 Git blob、SHA256 见 `source-pins.json`。本记录是静态来源对照，不是原生、联机或原版 GS 验收。

## 原版确有路径执行，不只是地图提示

`Assets/Scripts/Assembly-CSharp/AutoWay.cs` 的 `RunAutoFindWay` 先检查死亡、位置同步资格与特殊技能移动状态，调用 Unity `NavMesh.CalculatePath`，成功后把路径角点、目标和保持距离交给角色路径组件，并发送路径开始消息。它不是当前地图目录的只读定位函数。

`SyncMove4AutoWay` 在移动中累计时间超过 0.1 秒后发送同步；暂停、恢复、挂起和唤醒也调用相应路径组件与开始/停止消息。`TraverseOffMeshLink` 包含导航区域位 17/18 的分支，区域 17 的轻功流程会查找技能 4100 并尝试施放。此处的存在不证明当前版本已实现相同轻功、碰撞或服务端许可。

同文件的组队跟随系列方法整段被注释，注释明确提到未移植的 TeamMgr、AutoPath 等。不能将注释里的跨实例位置调用计作有效的组队跟随或跨图导航实现。`AdjustAutoWay4OnHeroPushToWorld` 调用下一子路径，也不足以单独证明世界地图路由规划、传送网络或 UI 行为。

## 当前路线参考是不同层的 NEW 能力

`WorldMapCatalog.DescribePortalRoute` 基于已装载目录给出传送连接参考，优先连接段数少、未验证连接少；条件允许时再比较到首段入口的直线距离。文案区分保留来源连接与 NEW 导游网络，并说明后续未验证段、未计算步行距离或费用、仍需服务器逐段校验。

`ConfiguredWorldMapView.RouteFirstPreview.ShowRouteFirstEntry` 在既有范围及目录门槛下，切换所查看的底图，延迟定位首段入口标记。它保留目录、角色、当前地图与视图代际校验；本方法没有发送步行或传送请求。地图中的一个标记不意味着角色已经到达，也不扩大可执行权限。

因此，当前路线文字与首段预览不能当作 Unity NavMesh 路径执行、原版轻功、组队跟随或原商业传送网络的还原证明。后续加入“返回路线目标筛选”等本地浏览便利仍应标记 NEW，而非填补上述执行层缺口。此记录未改变任何玩法规则，也不替代待完成的完整构建、原生输入及真实联机验收。
