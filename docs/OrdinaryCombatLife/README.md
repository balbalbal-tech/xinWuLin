# 普通战斗死亡边界与动作所有权

## 范围

这是一项客户端修复，适用于已发布的普通罗汉拳35、迦叶腿36。未新增武功、伤害、回复、复活操作、自动攻击或重试施放；未修改服务端、协议、原资源、NPC朝向或暂停的GS39。

## 原版依据

唯一原客户端来源为 `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`，仅静态阅读：

- [PlayerController.cs 383–391](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/PlayerController.cs#L383-L391)：`ResetTargetNew`撤销选中表现、目标和持续攻击意图。
- [PlayerController.cs 1455–1465](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/PlayerController.cs#L1455-L1465)：收到所选对象移除或死亡事件后清退目标。
- [HeroController.cs 255–262](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/HeroController.cs#L255-L262)：入世重置选择、按住施法状态和触摸输入。
- [HeroController.cs 350–373](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/HeroController.cs#L350-L373)：死亡角色不能施法，非允许死亡目标技能拒绝死亡目标。

原文件Git blob分别为 `30f8eb78144505e3ccb2a467a0fc74167e3a520d`、`1ac3955964aba00a5c891c2774fd2f17d1437737`。当前实现的网络会话、请求epoch与跨投影revision屏障属于NEW适配，并非声称原Unity具有相同协议或函数。

## 已发布基线缺口

基线为 `xinWuLin@d922f310b4164b2a8e97ba84bfe9db4936822ae1`。死亡World更新路径虽然会清掉技能视图，却没有阻止普通技能状态的重新读取与再次建立呈现。

当前自有服务端投影 `Movement.PositionRevision = player.Revision`。正常角色死亡World会推进两者，所以既有位置过期处理通常已经清掉当时的主动技能pending；不能把“所有真实死亡都会保留pending”当成已证事实。仍然缺少的是：死亡后重新获取技能所有权的门禁，以及两个投影之间的死亡高水位。合同允许的同位置revision死亡另作防守测试，不冒充当前服务器输出。

## 修复

- 经既有身份/会话/地图和消息形状验证的World角色死亡，锁住当前普通战斗所有权。
- 同时撤销普通技能读取/学习请求、主动技能pending、选择、按键手势和呈现epoch。只清视图不再被视为完成清退。
- 周期Ensure、死亡前迟到的State/Changed/错误以及仍在死亡范围内的普通状态，不能重新打开技能所有权。
- 已验证的主动技能投影（包括普通技能所有权中嵌入的投影）若先报告角色死亡，同样锁住；旧的活着World不能覆盖它。
- 只有严格更新的活着World，或正常角色/场景/连接所有权清退后的新上下文，才能再次读取。恢复需要新的请求与重新选目标；历史动作不重播。
- 目标自身的Hurt、Death、Completed继续走既有事件收尾路径，不因目标死亡就整体撤销角色的技能owner。原35/36动作、受击和死亡表现不在该修复中重写。

这道屏障只决定客户端普通战斗操作/呈现是否可建立，不决定服务端生死，也不改世界投影的角色姿势裁决规则。

## 验证入口与边界

- `tests/OrdinaryCombatLifeFence`：无Godot的次序/高水位/所有权测试。
- `client/QA/OrdinaryCombatLifeProbe.tscn`：隔离TCP回环，真实FrameCodec、GameConnection、BusinessMain.Handle；使用明示合成权威fixtures，不是完整游戏服。
- 设置 `COMBAT_LIFE_NATIVE=1`：同一入站测试构造真实原泉州、原男性角色、原练习目标与35/36动画/受击适配器。仍为headless程序化验证，不是画面验收、OS鼠标测试或用户Windows实测。
- 红色变体只把两个修改的生产partial还原为d922精确前像，移除两个新增生产文件；保留同一QA入口，不以编译失败作为回归红色结果。

执行结果由本目录验证记录列出；未运行项不得标为通过。原GS二进制与旧客户端均不执行。

## 本次结果

最终候选完整客户端构建0警告/0错误；纯屏障20、TCP/Main41、原生场景TCP/Main69项通过。精确d922生产红树也构建0/0，两种Main探针都在 `dead_owner_cannot_reopen_ordinary_state_read` 以退出码1失败。见 [验证记录](validation.json) 与 [原版字节证据](source-proof.json)。测试fixture的两次早期错误及修正保留在记录中。

普通开发环境可运行：

```sh
dotnet run --project tests/OrdinaryCombatLifeFence/OrdinaryCombatLifeFence.csproj
dotnet build client/Jianxia2.Client.csproj
"$GODOT_BIN" --headless --audio-driver Dummy --path client res://QA/OrdinaryCombatLifeProbe.tscn
COMBAT_LIFE_NATIVE=1 "$GODOT_BIN" --headless --audio-driver Dummy --path client res://QA/OrdinaryCombatLifeProbe.tscn
```

以上需要项目既有原资源、.NET 8与Godot 4.6.3 Mono。测试本身不连接外部服务，只临时监听回环地址；没有账号凭据或真实游戏存档。
