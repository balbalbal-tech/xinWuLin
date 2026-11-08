# 已发布任务、装备和地图候选的接入边界

本轮只读核对远端heads后固定：main `b40e2c878`，任务unified `ecf31bc8c`，装备claim-v2 `3c43b6c80`，装备native-bag `44eca3826`，地图入口状态 `1c83f7ec7`。完整SHA在manifest/result中。不合并、cherry-pick、部署或重跑历史fixture。

已先读各候选自己的README及依赖报告。本项新增的是跨分支祖先/修改路径、真实读取者与默认入口关系，不重复宣称其已有测试为本轮通过。

## 祖先包含不等于能力已接通

任务ecf已经包含装备claim-v2与native-bag祖先，不应再次整枝移植它们。任务分支之后还修改了部分Combined源标签、协议和服务文件，逐文件清单在result.json；这不自动代表冲突或回归，但3c的旧测试结果不能直接转写为ecf完整组合验收。

地图1c不是任务祖先。两者相对main的client/server-business/shared/scripts改动路径交集为空，因此未见同文件覆盖风险；**没有运行合并、编译或行为测试**，不称为“无冲突可直接合并”。全局输入、模态、owner和生命周期冲突不能由路径集合排除。

## 三种实际可达层级

1. **任务optional生产API与独立fixture**：真实TLS lobby的JoinUnifiedAsync接到同一认证stream上的task/movement协调器。当前fixture覆盖真实选择、显式恢复、任务控件、移动和提交；它是可执行生产类的独立验收，不是默认全客户端入口。原文报告198项production-lobby/native/unified检查，以及另一182项业务层exchange检查，范围不同，不能相加成整机通过。
2. **装备optional背包/claim-v2**：真实空目录/创建状态/TCP选择与原背包鼠标操作已在该候选自身fixture验证，无预先发放。它不是只有纯组件，也不是默认Host/GameUi已启用。只允许固定来源训练物品、单角色一次和明确确认，不授予额外战斗属性。角色创建状态adapter实际使用不等于角色创建表单文本框被点击。
3. **地图ordinary视图修复**：1c修改当前普通地图目录行/tooltip，区别未知和已知不可用；报告为40项C#与4项静态绑定检查，没有Godot/Host。它不是给unified新增跨图能力。

任务分支的client.bat、server.bat、Start-ConfiguredWorld.ps1、BusinessMain.cs、New_ConfiguredWorldMain.cs与main完全相同。结合上述明确optional说明，不能将“远端已有这些类”称为普通BAT玩家现在能够沿一条入口完成任务、装备与地图所有功能。也不能用这个结论否认其他独立模式本来就可执行。

## 最重要的两个衔接约束

### 单一读取者与能力协商

任务客户端自己串行读SslStream；服务端RebindUnifiedFrameRoute身份计算明确`Equipment=false, Upgrade=false`，只挂task和movement。装备NewCombinedConnectionDispatch则附着GameConnection现有Drain，禁止第二reader，且有自己Join、序号、根版本与票据。

因此共享Store或祖先包含装备代码都不能成为“同一条task stream顺便发送装备opcode”的依据。需要新增明确版本/能力身份和唯一分发owner，规定装备写根后任务观察/ACK/confirmation如何失效。不可并挂两套读循环，也不可吞掉未知opcode或放宽现有身份校验。先由相应功能路设计适配，不能靠UI直接调用另一路类完成。

### 移动与跨图不同

unified movement操作仅Destination/Advance/Stop/Read；回复必须保持原Map/Epoch，当前scope不可跨图漂移。ordinary世界地图的portal按钮不能直接接到这个接口当跨图。需要显式目标地图授权、新map owner/session交接与重新协商，或先明确optional入口只支持当前图移动。不要移除Map/Epoch相等条件来让按钮“能点”。

## 可立即推进的窄验收

任务ecf completion view对Escape、失焦、ExitTree做Dismiss；pending期间Dismiss关闭共享连接，不能撤销已落盘奖励。报告明确当前仅程序触发本地Dismiss，未动态测试实际Cancel按钮、Escape/失焦以及in-flight dismissal。建议任务路沿已建立独立native fixture和原守卫补这些窗口，验证不重发、旧按钮失效与冷恢复；这是覆盖缺口，不是本项认定的缺陷。

整合计划则应先选一个明确入口/协议版本，再覆盖task写根→装备票据失效、装备写根→task观察失效、移动→两边临时操作失效。最后才测试新跨图handoff；未实现相关wire前不把测试fixture内部准备角色/等级/任务的操作称为完整玩家可达流程。

## 本轮验证

`python3 docs/published-entry-seams-20261108/verify.py /path/to/repository`：36项静态检查，固定10个候选文件摘要及条件、祖先关系、默认入口未改和精确路径交集；输出与result.json一致。装备后续文件列表仅是变动清单，不是语义冲突判定。

没有运行任何Host/Client/Godot、源脚本、旧fixture、merge或部署；旧86个依赖DLL的核验是候选报告记载，不是本轮重新核验，也不证明现在相应本地绝对路径仍可用。所有候选均未由本项合入main。隔离FEATURE分支及其候选内容未读取或复制。
