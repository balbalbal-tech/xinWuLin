# 左键怪物：接近后普通攻击（NEW）

## 改动范围

在现有 All31 战斗入口中，左键点击一个**可战斗、存活的怪物**后，先沿当前地图原生导航接近，再发普通攻击。此前 `client/Business/New_ConfiguredWorldMain.cs:384` 直接调用 AttackAll31Monster；`New_ConfiguredWorldMain.All31.cs:29–41` / `Business/All31/NewAll31CombatClientState.cs:31–35` 没有超距接近流程，远处点击会被服务器拒绝。

不增加 BAT、模式开关、服务端技能或伤害规则；不改变默认出生点。NPC仍走NPC交互，只读怪仍显示已有不可攻击原因。Key1/普攻按钮保留每次明确输入的一次请求，不变成自动搜怪。点击新怪物会先清除旧的手动普攻选择；新目标尚在接近、没有实际发出攻击时，Key1取消追击并报告没有当前目标，不会误打上一个怪物。新目标实际发出攻击后才重新记录手动选择。

## 原版来源与刻意区别

原始 Unity C# 仓库固定提交：[`balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`](https://github.com/balbalbal-tech/jian2Code/tree/28a9d045635b830e32b03ef55364de13c1c4f6d8)。以下为源码条件，不是原Windows运行录像：

- [`TouchInput.cs:247–255,374–380,436–441`](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/TouchInput.cs#L247)：触摸结束、短按且未移动才转发 MouseClick；受输入/过场门禁。这不能单独证明原Windows鼠标按钮编码。
- [`PlayerController.cs:2088–2206`](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/PlayerController.cs#L2088)：MouseClick检查移动/UI状态，CreatureLayer进入对象OnClick或特定功能NPC接近逻辑。
- [`CreatureController.cs:226–236`](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/CreatureController.cs#L226) → [`LocatableController.cs:328–332`](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/LocatableController.cs#L328) → [`PlayerController.cs:695–735`](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/PlayerController.cs#L695)。**首次选择与再次点击同一可攻击对象不同**：后者设置 `m_bAttack2Die` / TargetGuidNew；首次选择本身不等于已启动自动战斗。
- [`AutoState.cs:213–216,317–333,490–551`](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/AutoState.cs#L490)：已有自动/单次战斗意图并通过施法、控制等门禁后，比较技能配置的 GetCastDistMax，在范围内施法，否则按目标当前 PositionReal 接近。680–690读取 GetCastDistBest；不是固定1.5的原版规则。
- [`PlayerController.cs:366–390,1450–1468,1929–1934`](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/PlayerController.cs#L366)：输入中断、目标移除/死亡等会清理攻击意图。

这里按照需求实现“**第一次明确左键即接近并普攻**”，是NEW体验映射，不冒称逐字复刻原版首击语义、原GS AI或自动打怪选目标。

## 权威与边界

- 当前项目服务端NEW规则：水平XZ普攻范围 **1.5**、冷却 **750ms**；本地最小重复间隔 **800ms**。这些不是逆向得到的原版距离/时间。
- 本地接近目标距离1.2（0.3余量）；**Move接受/Revision推进不等于到达**，等待真实权威XZ到目标点的误差≤0.08，再重新检查目标当前范围。
- 移动AI使用当前完整、同owner/实体/生命代/targetRevision的服务器pose；不拿出生点或视觉插值代替当前位置。过期则等待真实新帧，不发送试探攻击。
- 每击必须等待匹配的 Committed 和完整更新HP快照后才能下一击；拒绝即停止本次意图，不自动重试。生命死亡/换代即停止，不自动选择另一个怪。
- 新鼠标/触摸/非重复按键、模态、焦点离开、玩家死亡、断线、连接代/地图epoch变化等取消。取消不撤销已被服务器接受的移动，也不伪造Stop包。
- 单次意图限30秒、16段接近；每段最多4096导航点/128地图单位。仅原生导航；实验point-road地图失败关闭并反馈，不宣称所有场景都已验证。
- 重复点击同一怪物可能重新发送一次合法接近路线，但不能复用旧pending攻击或旧ACK。不存在GUI前拾取绕过。

## 已做的验证

1. **实际Intent组件37检查通过**：held/wrong ACK、完整HP门禁、拒绝、owner/transport/receive generation/epoch/instance替换、目标死亡/换代、时钟倒退、30秒/16段边界、重复issued和新点击不接旧ACK。无Godot/Host实例。
2. 初次完整编译r1失败保留：`Environment`与`Godot.Environment`歧义及presentation可空警告。r2仅明确 `System.Environment` 和非空门禁。
3. r2完整编译已通过，但发布前源审发现“新目标接近期间Key1仍可能保留旧目标”缺口，未发布r2。r3仅在 RequestClickAttack入口清除旧手动选择，不能放在全局CancelClickAttack（否则每次Key1会清除合法选择），也不伪造CaptureIssued。
4. r3使用官方.NET SDK8.0.415和Godot.NET.Sdk4.6.3，本地离线包、全新工作目录实际csproj完整构建，**0警告/0错误**。产品Client源1236（原1233替换7、新增3）；编译输入1239（另3个SDK生成文件），167引用、7资源、9个analyzer程序集。9不是声称Godot生成了9个源文件。Shared实际208产品源+3个SDK生成文件、9资源。
5. r3实际Client DLL SHA256：`5bf7a004ac8d8913c465bc4768be0486dc4491320d9009d5bfdcd093acb2032b`；Shared：`ca6ff19d5fbdeb3de25232850fbaca02318c2b819a6ea5f9f2b22f8cdf874f6b`。
6. 追加10检查通过：**反射执行实际r3程序集的纯Selection类**验证A已发出→清选择→不可解析A→B真正发出后可解析B、旧A健康不替换B；**只读Main IL**核实Clear在Begin/视觉选择前、不伪造CaptureIssued、全局取消不清合法选择、ACK/HP处理无重新Capture调用点。没有构造Godot Node，未执行Main输入路径；IL检查不等于实际迟到网络包验收。
7. 发布目录布局中的相对路径组件csproj也实际重跑37检查通过，不只是检查Include字符串。

**尚未完成：实际Main点击/路径/TCP闭环、移动AI实战、Godot场景及Windows运行验收。** 资源恢复及新Host构建仍在继续。没有借用历史211检查或历史二进制冒充本次通过；当前是已编译、组件已测的修复候选。

## 本地验证

从仓库根目录运行组件测试（需要.NET8 SDK，不需要Godot）：

```powershell
dotnet run --project .\tests\ConfiguredClickAttackIntent\ConfiguredClickAttackIntent.csproj -c Release
```

预期末行 `PASS_TOTAL=37`。游戏继续使用原来的 `server.bat`、`client.bat`；可新建人物测试。选远处可战斗怪物单击，观察先接近后普攻；点击地面/打开界面应取消后续自动攻击。请分别核对普通怪与移动AI怪；不能把组件通过当成Windows实战已通过。

可选选择回归：先用当前源码构建客户端，再传入该客户端输出目录（需其中实际Client、Shared、GodotSharp及相关依赖DLL；不启动Godot引擎）。

```powershell
dotnet run --project .\tests\ConfiguredClickAttackSelection\ConfiguredClickAttackSelection.csproj -c Release -- ".\client\.godot\mono\temp\bin\Release"
```

预期JSON结果 `status=PASS, checks=10`。该程序反射执行纯选择组件并读取Main IL，不是Windows游戏场景测试。
