# 有限单玩家原 47 多拐点移动

## 状态与范围

这是独立默认关闭的 NEW 移动适配。第一批只接 map25 的 single-player repeated profile；已有鼠标地面点击和空格停止调用同一 facade，无须另造移动 UI。未启用时保留既有单直线判断。2026-10-18 在实际整合树完成有限检查：64 项纯/core FIFO/真实 TCP 断言、Godot C# 编译 0 警告/0 错误，以及同树 PowerShell 参数检查 31 项。Windows 鼠标像素实测未运行。

**本批不解决最终预测与服务器位置差异。** 客户端 render delta 与服务器 accepted 18Hz 各自推进；原 49 仍停止服务器实际当前位置，不采信包里的预测终点。整条路线只在末端发 49，消除了每个中间拐点人为停止/再启动的测试前提，但不能据此声称末端自动校正已恢复。

不恢复原 GS 47/48/54 后继处理，不宣称原 MoveProver 验算已完成，不接原转向耗时、off-mesh、keepDistance>0 或 nonzero-index 路线续送，不扩大 NPC/Chase 移动域。

## 原来源与现有能力

固定 jian2Code commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`：

| 原文件 | Git blob | SHA-256 | 对应行为 |
|---|---|---|---|
| AutoWay.cs | 65e151011be991c166107695b33ab06c8d54e1d4 | 37b79c49a1e76e97fb89afbd3bf33fab1535f29dfe7e168214fcf84939ffbfdc | 40–47 CalculatePath 后整条 corners 一次 Start / 47 |
| PathMoveComponent.cs | 4f59ed5325eed9569ea3477f2724b20145ecc9b6 | 670f208c0bc238c15c78c5cf414694abb1c6a13dda77c4a660cfa1079d4b6ba4 | 123–135 写 remaining points；138–157 fresh index0；250–330 同次预算连续跨角，整条结束才完成 |
| MoveProver.cs | f7dbf5788c7504f3da2418869d02547aa1fe6f14 | 9604dcc5c41c4c345520b0938aa6b5be3559dd598d57110c606b971db509a2a2 | 原片段记录/发送时序，仅作未恢复范围证据 |
| HeroController.cs | 1ac3955964aba00a5c891c2774fd2f17d1437737 | 2c91ff34f87dab65740f6f9bbe46a4dafd2a84ede5402f355c431c0020407fb5 | 291–294 整路径完成后发 49(false) |

既有恢复的 GameSession.cs 本地原字节 Git blob `25533ad17e459838ba20ece0c2b764f9ce6fb3c1`、SHA-256 `80f177109b33d109d0f5612ae21b22cd71a6fc1098a1e940906fd51a10ae30b8`，1791–1828 明确 FlushFrags 在 47/48/49 前；这一文件本轮未重新向外部固定提交复取。

原 C2S47 payload 不改：epoch U32@0、position Vec3@4、direction Vec3@16、target Vec3@28、keepDistance F32@40、pathIndex U32@44、pointCount U32@48、points Vec3[]@52，总长 `52+12*n`。本批 fresh pathIndex=0，发送当前 planner 产出的完整有序列表，不裁点、不把最后目标当整条路。当前 `NavigationMesh.FindPath` 是已有 NEW 原导航数据消费者，其输出不保证与 Unity NavMesh.corners 逐点相同，也不额外插入猜测点。原 codec 已能表达该列表，因此未改 movement wire 或使用 NEW PathIntent。

## 权威与生命周期

- 客户端协商成功才开启多点分支。同一 `MobilePathOperation` 保存不可变列表，按每次 render delta 的一次总预算跨角；中间不发 47/49，终点仅一次 49。替换请求仍直接新 47，不补旧操作 49。旧操作完成回调不能完成新路径；断线/离开清原 writer scope。
- `TryAcceptPath` 克隆有序点列，验证 actual origin、实际首段与每个后继段、最终点等于 target。1–256 点、累计不超过 256m 是 **NEW 上限**。保持原坐标域；不截断、不重排、不重新规划。
- 新 `EnqueueMetricPath` 只容许 map25、非 portal、repeated 的实际 Player。所有点进入一个既有 source command2 FIFO token；metadata 随 token 生命周期清退，旧 target-only 路线完全不变。
- admission、真实 pop、persistent-current retarget 三处均从各自当时 actual origin 验证同一列表。期间实际位置若使首段不合法，沿原 fail-closed 路径拒绝/冻结，不以终点重新 FindPath 兜底。
- 实际 `MetricAction` 已有每 accepted callback 共用 `4/18m` 预算跨角，本批不修改它。原 source frame/CAS/命令容量/whole-state 保存与 49 现位停止保持。

## 协商与旧 peer

新增可选 auth/resume 布尔 `MultiCornerPath` 和结果 `MultiCornerPathAccepted`，默认 false 且 false 不写 JSON。Host 与 client 都要求明确一致。开启的 Host 在注册存档或 resume 退休旧 session 前拒绝未声明能力的 peer；开启的 client 拒绝未接受能力的 Host。默认关闭的双方仍保持原行为。

构造、CLI 与启动脚本都限定 single-player repeated/map25；TwoPlayer、TwoPlayerCrossMap、EquipmentPreview、EquipmentCrossMap、ordinary/cross-map 组合明确拒绝。原当前 remote 消费器静读支持 Points，但本批没有双人实测，不以此放开历史 peer。实际单玩家准入容量沿现实现，不给旧双人发送新多点数据。

## 启动与鼠标操作

复用现有已配置 Maps/Native/Godot 路径，两端分别显式执行：

```powershell
.\scripts\Start-MobileRepeatedLocal.ps1 -Target Server -MobileMultiCornerPath
.\scripts\Start-MobileRepeatedLocal.ps1 -Target Client -MobileMultiCornerPath
```

仅此模式使用 `runtime/saves-mobile-multicorner-path-v1`。不复制旧角色或修改旧 JSON/存档。也可由用户显式在现本地资源配置填入严格 JSON boolean `MobileMultiCornerPath: true` 后使用原 repeated 两端入口；其它固定 combat presets 忽略共享 feature 配置，不会被静默启用。普通 launcher 只保存这项已显式配置，不把它传入普通战斗。

选择角色进入 map25 后，直接点击实际可导航地面；复用原 modal/owner/死亡/移动冻结门。空格仍发送原停止请求。没有额外寻路按钮、自动移动、门户点击或技能动作。

## 有限验证

已在作者候选真实 PowerShell AST 提取原函数执行 31 项参数/严格 JSON/配对/旧预设隔离检查，自然 exit0；无 SDK 或游戏进程。日志与源码 SHA 由候选外收据记录。

实际整合树有限链（均已自然终态）：

1. `tests/MobileMultiCornerPath` 第二次构建 0 警告/0 错误，并完成 64 项联合断言。运行参数为完整源码根、实际 maps_s.pak、全新输出目录。纯路线、原 47 字节、旧 defaultoff、严格组合拒绝；真实 source registry 单 FIFO token/immutable route/实际 pop/原 stop/retired root。
2. 同一程序只做一次 fresh 单玩家 TCP：旧 cap 注册拒绝且账户未新增；新角色正常入场/57；真实 blocked-direct-chord 的合法多拐点一次 47；服务器实际 waypoint 推进；客户端仅终端 49，实际 FIFO 清空。只读记录预测/实际最终差值，不把差值强制置零，不改实际角色起点。
3. Godot C# 生产编译自然 exit0、0 警告/0 错误。同树原 PowerShell 检查再跑 31 项自然 exit0。Windows 双击与像素/视觉未覆盖；不扩到战斗/传送/双人矩阵。

首失败保留原日志与新存档；修订只经精确后像交整合者。测试是当前 NEW metric 与原 packet 形状的实际消费证据，不是原 GS 全链恢复证明。

### 实际结果与保留边界

- 一次实际 C2S47：起点 `(75.316,78.8006)`，PathIndex=0、KeepDistance=0，完整三个点 `(42.666668,66.13333)` → `(36.716667,69.058334)` → `(32.96,75.02)`。首尾直线不合法，但各段真实导航合法。实际 authority 最大 index=2，最大 remaining count=3。捕获的 C2S移动序列恰为 `[47,49]`。
- 本地预测终点 `(32.96,75.02)`；原49后的实际服务器点 `(33.09474680196512,74.80615811196604)`，差 `0.2527525761542127m`。这是观察结果，不是容差放宽/位置校正。没有修改出生位置、Nav/49门或自动延时补偿。
- 首次构建自然 exit1：Heartbeat.cs 抽出路线规划 helper 后，原 nullable metric 解引用触发 CS8602，上层另报依赖 MSB4181。只将同一已持锁 metric 捕获为显式 checked local，再用于原 boundary/plan；输入从 `fa212c318e4202a1426e038efdfe111a9f6c3204566a483ae0cfe63bbaf68951` 改为 `be98e00635de7301be4f4cea90bcc45334569f5fad3294799f8103b130f8065d`。原失败/原输入保留，无其它运行期源码修复。
- 首编前通过 MSBuild 对 70 个项目的 Compile/ProjectReference/EmbeddedResource/Content 实际评估并锁定 1857 个存在的源码/项目/资源输入；生成缓存排除。另捕获 13 个显式 runtime 输入。二编前和最终完成后逐 bytes 重核，只有上述批准单叶变化。此列表不是操作系统/SDK二进制的完全依赖声明。
- 没有运行双人、跨图、战斗或原 GS54 validator，没有渲染像素验收。真实鼠标入口接线由生产编译/原调用链覆盖，有限 TCP 调用同一 RequestRepeatedPath facade，不冒称自动鼠标实测。

### 日志证据

| 日志 | 自然 exit | SHA-256 |
|---|---:|---|
| mobile-multicorner-path-inputs-first.log | 0 | d90ff0c6958b5be818db3c5932e286434d62edcebd4ffdacb46a53d42e9e37ba |
| mobile-multicorner-path-build-first.log | 1 | 354343574e0ac9e56297e89f489764fc6d6a46befdc090cf197f8a8b3c5d0587 |
| mobile-multicorner-path-build-second.log | 0 | 4027564e67462e398f1281e91bd29b40d905701edf855138ac76e42160fc1eb0 |
| mobile-multicorner-path-tcp-first.log | 0 | ae821fe047127ca30f94d731d190eaa5717e14446b2bbfde45baa28b9ef63d73 |
| mobile-multicorner-path-godot-first.log | 0 | 247cd155ddaa89a6c1a8df46f19cd991cb313a04ba94e4f9c15803cfc8aa1198 |
| mobile-multicorner-path-launcher-final.log | 0 | 2fe655ed74434bada648a306ec221daff184aa3f658674489f48ce810029515e |

PRE_BUILD_INPUTS.json SHA-256 `7ce044c8d08439c517ac537b5a4a85705123677ec6074ea83bd23cf0a7f69b3f`。

PRE_BUILD_SECOND_INPUTS.json SHA-256 `2bbddddb7c337d5d8bc336278bd4a27e2169995a09ff72b3a9d8a9731a53ec03`。

RUNTIME_INPUTS-first.json SHA-256 `fee64f67b800c19b682fb7b00e750da32ad8625b9ca2e829473290ad3e76e225`。
