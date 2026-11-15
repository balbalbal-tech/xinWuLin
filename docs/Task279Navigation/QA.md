# NEW：任务279显式狩猎目标导航

普通泉州任务279尚未达标时，任务日志详情提供独立显式目标导航。原任务人物交谈、交付和导航保留。精确同角色、会话、地图、修订的已确认静止位置、世界与原始兔子快照才可用；优先已确认可拾取兔尾，否则存活兔子。不预测掉落，不使用V2练功目标。

仅用户点击后调用既有服务器验证的Move，不自动攻击、拾取、交谈或接交，不新增查询、奖励或任务权限。失效时禁用，可重新打开日志核对；旧按钮不能操作后继面板。

## 验证
- 五项生产源码交叉审查通过。Client联合类型编译实际通过：2026-11-15T17:19:07.960587Z启动，耗时59.712878秒，csc退出0，1879输入稳定，无警告/错误，仅12项既有CS9258提示。输入图SHA256：50262fd21c0075d33e6dacee0ba1f6143d9f96da783cabfa51cf1274a2e6881e。DLL 308012ad1124995eea39c416f54f6ad9e1e33dabd1ed8b14c8ca9b7aa64d99a6 未执行。联合图另含地图便签改动，本包不包含地图源码。
- 实际纯检查已通过9组：resolver/model/NHEnvelope实际源码及Outer.cs明确的逐字边界摘录，2026-11-15T17:16:22.897786Z启动，耗时1.484856秒，compile/check均0、179输入稳定、无诊断。输出SHA256：0a81478de3d38e8b7f3258d47a856af32109e8b0f8e1fbd851e9e13a40d8aeaf。
- 检查覆盖目标优先级、同会话/修订/角色/地图、静止及保存状态、完成/达标、空或消失目标、原代限制及NPC联系人保留。这些是DTO值边界，不是合法真实存档来源证明。
- tests/Task279Navigation/Task279Navigation.csproj为静态复现项目，未通过该项目运行。实际检查使用独立csc输入图；不把项目文件存在当作已运行。
- 未运行原生客户端、真实服务器、任务资源或存档操作；文字和透明点击区布局、真实抵达体验未验收。

Outer.cs仅摘录client/Business/AdventureEnvelope.cs的Object/常量、ActiveSkillEnvelope.cs的实际边界方法，以及Task273PracticeNavigation.cs的结果record；不替代上述validator，也不实例化UI/Host。

静态复现参数：`dotnet run --project tests/Task279Navigation/Task279Navigation.csproj -p:SharedAssemblyPath=/absolute/path/to/Jianxia2.Shared.dll`。必须提供已获准构建的Shared DLL；缺失或路径不存在即报错，不自动构建Shared或加载其资源构建依赖。此命令及项目仍未运行。
