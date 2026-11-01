# 普通配置世界：野叟 NEW 测试快捷入口（V2）

## 已实现的最小范围

当前 `NewConfiguredWorldMain`、真实普通角色目录/ManualLevel 域，map25 已接纳的野叟只读页增加独立 **NEW · 已支持的测试入口**：

- **手动逐级升级（服务器核验）**：退休当前只读页后调用既有 HUD 升级入口。服务器重新 Prepare，成功后的 Confirm 仍须另行显式点击；余额不足按原规则拒绝。
- **查看当前库存（只读，不领取）**：退休当前只读页后调用既有库存读取入口。

源NPC `Choices=[]`、`ExecutionEnabled=false`不变；没有把源只读 token 升格为写权限，没有新增NPC、服务器协议、存档schema、奖励、经验或物品写入口。不是一键60级，不代表原NPC执行、装备/药品领取或技能教学已恢复。未启用功能不显示相应入口；当前资格失效则禁用。

## 身份与旧回调边界

复用已实际入场的目录角色与 ordinary-life 身份；同时保留精确 transport/receive/local/server/world owner、NPC菜单引用及视图generation、map/epoch/position revision、实体generation/source行身份、接触距离、死亡/连接/移动/模态门控。先重验，再关闭只读页，最后由目的入口重验自己的权限。关闭、过期、重新绘制、移动及换图后的旧按钮不能继续操作。

NPC只读菜单使用30秒生命周期；ManualLevel新能力仍按原10秒规则处理，两者不能混称。无副作用 `IsExpired` 只供观察，原Main负责过期关闭。原NPC模态期间地面输入行为不变；关闭后地面点击才进入原移动流程。

## V1失败与V2修正

V1在真实NPC approach后永久禁用了按钮：正常移动推进WorldRevision，原 `AuthenticatedCharacterId` 要求最新账本revision完全相等，因而返回空。保留失败窗口，不将它计为成功。

V2改用现有已admitted的目录/ordinary-life身份；同owner `DisplayState` 可在移动后展示先前已确认账本，仅用于本地入口可用性。并未用旧账本授予升级权限；既有Open仍按当前scope重新请求服务器，Prepare/Confirm/CAS均未改。该身份原则与既有continuing-owner一致，不借其他导航/任务能力，也不放宽捕获的位置。

## 本次证据

- 纯.NET测试：**31项通过**（17、26是开发中间计数，不是当前总数）。覆盖精确NPC形状、距离、只读source模型、视图generation、非变异过期、移动后账本回归、当前scope Open以及零经验拒绝。
- 独立实际源码过期测试：**7项通过**；两路独立权限审计无阻断。
- V2完整Client：**98.19秒，0 warning / 0 error**；5产品源与最终runtime stage逐字一致。
- 实际headless Main/Host retained UI：**91项通过，Main 46.6秒**。包括零经验原Open拒绝、库存完整confirmed读取/关闭、NPC实际30秒过期、关闭后新地面输入及既有guide换图后旧按钮失权。
- 7个只读边界保持相同commit与aggregate；零Confirm。之后只有显式地面移动、guide接近及既有NEW map25→3传送写入。
- UI资源从固定仓库版本验证14文件闭包；文件字节、SHA256和Git blob列于相邻安全证据JSON。没有用stub或伪造UI替代。

`tests/ConfiguredNpcTestShortcuts`提供可复现纯测试入口，连接产品实际源与Shared项目；本轮执行使用这些实际源及已构建的Shared DLL，不运行引擎。

**未验收**：GPU/图形渲染、70XP任务及成功升级、升级能力过期/重复确认、升级后重登；这些属于独立后续episode。本包不把它们算作通过。证据仅保留安全汇总，不发布真实角色身份、token、存档或原始日志。
