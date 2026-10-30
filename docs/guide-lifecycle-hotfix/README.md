# 普通 Guide1206 转图/复活生命周期修复

基线：已发布的五任务 paired41（Client 9fb3d85b…），不包含“前往地点”UI或任何新导航协议。

## 原因与修复
Active1206 的普通转图与真实复活成功替换 map journal 后，首个 State 早于 Roster。旧 normalGeneric 仍 ready，自动 GuideVisit 使用已退休 journal，抛出 `default_generic_store_actual_store_map_owner_retired`。

仅修改 `server-business/Online/New_ConfiguredWorldHost.cs` 两处：成功替换地图所有者或成功 CompleteRevive 后、首 State 前调用 `normalGeneric?.BeginRoster()`。失败 Travel 的 Prepare/Validate 位于此操作之前，保留当前地图可用性。后续真实 Roster 全部 ACK 才重新获得新 journal readiness。Store owner、根 SHA/revision、实际位置、生命与资格验证均未放宽。没有新访问协议、奖励、自动接取或自动提交。

## 证据与范围
测试输入来自真实 Main 最终07 Active 与09 Completed 角色存档，复制安全 JSON 字节完全相同，现有根凭据仅在本地私有副本沿用、不发布；未复制租约。此测试以普通真实 Host TCP 开已有角色根，**不是原Selector/新UI验证**。原失败与资源路径预检失败保留。

本地隔离 stage：`recovery-2350/server/guide-goal-host/stage`。名称沿用最初发现缺陷的任务，但其产品变化只有上述 Host 两处。原 final41 stage 不变。

测试源码 `GuideGoalHost.csproj` 是本地证据工程，引用上述已编译 Host 闭包的绝对路径；它不是可直接在任意仓库运行的可移植项目。复现需先按同来源配置与资源构建 Host、将 Reference 路径指向该闭包，并提供合法实际 Active/Completed 同版本存档副本与31地图 navigation 资源；不得伪造任务前置或修改存档。Program 参数为 `stage copied-character-root maps-directory travel|death|completed`。所有运行须串行 runtime.lock 和受限预算。

Main 真实转图/复活配对回归与独立 Store 根审计由相应证据包记录，不能以此 TCP 测试替代。
