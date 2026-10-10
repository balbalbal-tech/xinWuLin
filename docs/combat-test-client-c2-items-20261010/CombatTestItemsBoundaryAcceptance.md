# C2 背包与用药边界验收

验收日期：2026-10-10 UTC。范围：真实客户端、真实 Shared 协议、原 RoleBag / ItemTips 控件及 GameConnection 出站 TCP；角色、库存位置与服务器回复由边界夹具构造。

## 实际结果

- Client 编译成功，0 warning / 0 error。
- Godot 无界面运行通过 **273 条检查、全部 12 个 case**；退出码 0，硬错误日志 0。
- 首次打开物品与执行动作使用真实鼠标移动、按下、跨帧、松开，核对实际接收控件与一次 Pressed。
- 使用真实地图与五个原模型；原控件的名称矩形、分页、数量位置与生命周期已检查。
- 保留并核验 19 个完整出站帧：13 个物品命令、1 个兼容武器技能命令、4 个明确触发的 CombatTest 查询、1 个 Quest283 查询。
- 超时后的新合成会话观察窗口实际只有一个 opcode **2450** 的 Quest283 只读请求。其版本、严格字段形状及当前 pending 所有者均匹配；未出现同 nonce 或新 nonce 的物品重试。
- 清理完成：两个视图的 ActiveLoads 均为 0，原场景创建/释放为 1/1；UI、冒险视图、角色选择视图均释放，根节点子项与孤儿节点均为 0。
- 独立进行了 85 条证据核验，包括帧长度、opcode、字节摘要、UTF-8、生产与 QA 源码/PDB、运行 DLL/MVID 一致性。**85 不计入 273 条运行检查。**

## 12 个动态场景

| Case | 实际覆盖 |
| --- | --- |
| 01 | 满 64 格背包允许原格换装，卸装需空位；发送前不乐观搬移物品；请求实例、代际、槽位、CAS 与 nonce 正确。 |
| 02 | 最后一瓶药在回复前保持数量；匹配 Saved 回复删除实例、释放格子并投影资源值；旧行不能重发。 |
| 03 | 同实例的新 generation 使旧行、旧提示回调失效；重新选择只发送当前 generation。 |
| 04 | accepted 但 Saved=false，以及 accepted 但 state=null，触发冷恢复并退休连接、认证、UI 与缓存；预期换装不能提前解锁技能。 |
| 05 | Saved=false 拒绝保持冻结；Saved=true 拒绝保留背包；匹配通用 Op.Result 清理两类 pending；只有 Saved 查询重新使操作可用。 |
| 06 | 错请求、错 opcode、错角色、错代际、旧水位均不能清 pending；后台查询不能替代命令终态；合法迟到回复仅生效一次，重复回复无效。 |
| 07 | Escape 仅关闭背包；结局未知时 I/F3/F4 不能重开；关闭后的 Saved 回复不重新弹窗；新面板建立后旧回调仍无效。 |
| 08 | 真实等待超过 5 秒触发未知命令超时；隔离旧 GameConnection 收包队列与旧行；新合成会话不消费旧回复；逐帧核验唯一合法只读请求且无 mutation 重试。 |
| 09 | 真实输入框焦点拦截快捷键；发送前水位变化被控制器拒绝且不留下 busy；重新选择当前物品可以操作。 |
| 10 | 当前目标与真实五模型下检查武器条件；物品 pending 阻止旧技能按钮；Saved 换武器后旧绿色 HUD 回调也不能越过新 mask；兼容技能使用新的 Saved CAS。 |
| 11 | 物品命令 pending 阻止移动、NPC 与旅行的真实入口；Saved 终态恢复入口。 |
| 12 | 检查两页背包、五个装备位、全部 22 条目录定义、长名称与 99 堆叠；名称矩形匹配原 Button 的 90×90 / 78×78 矩形，原零尺寸父槽未被改写。 |

附加生命周期检查：UI 创建前退休、无 modal 的最小 UI、queued/freed modal、queued/freed GameUi。父 UI 已排队释放的同帧，保留的真实物品行与动作回调不能发请求。

## 历史失败与修正

前一轮实际完成 248 条检查、11 个 case 后失败。当时测试仅以 socket 非空判断“自动重试”，但真实生产处理循环也可发送普通只读查询；这一断言不足以识别 mutation。前一轮未保存当时剩余帧，不能用本轮结果反推它的 opcode。

前一轮另有退出码 -11 与原生退出错误，原始失败记录保留。本轮增加逐帧留存、严格只读白名单及有界原生清理后，实际退出码为 0、硬错误为 0。历史退出崩溃的独立根因尚未确定。

## 可复现入口

使用包含这四件 QA 的完整客户端工程及其既有原资源、Shared、NPC/Recovery/Skill 探针依赖；无需另写 Shared 或服务器替身。

- 工程：`client/Jianxia2.Client.csproj`
- 场景：`res://QA/CombatTestItemsBoundaryProbe.tscn`
- `COMBAT_TEST_ITEMS_BOUNDARY_OUTPUT`：一个新的可写结果目录。
- `COMBAT_TEST_ITEMS_CATALOG`：仓库 `server-business/Online/CombatTestItems/Resources/catalog.json` 的绝对路径，只读使用。
- 目录 SHA-256：`206486df4b0c80d19e5304e88b106dfe1c23fb1684fed915233e90f5c38a7649`。
- `COMBAT_TEST_ITEMS_RENDERED`：省略或设为 `0`。本次没有使用渲染模式。
- 实测工具链：.NET SDK 8.0.425，Godot 4.6.3 Mono。
- 编译完整客户端后，由 Godot Mono 以 `--headless --audio-driver Dummy --path client res://QA/CombatTestItemsBoundaryProbe.tscn` 启动。

运行结果必须同时满足：RESULT 为 PASS、case_01 至 case_12 各一次、实际退出码 0、无硬错误日志、nativeCleanupComplete=true，以及有效的同一生产 DLL/PDB 来源。仅看到 PASS 文本不足以验收。

500 ms 是超时后出站观察窗口；每个已开始的帧读取仍有 4 秒超时，最多 32 帧。这不是硬性 500 ms 总执行期限。失败时保留原始首错、已收完整帧与独立清理错误。

## 验收边界

本次为 synthetic owner / synthetic replies，`realHost=false`，未认证真实世界 Ready。完整 64 格、generation 更替等边界是明确构造的夹具；真实初始装备包为 44 个背包实例加 5 个穿戴实例。

本 Boundary 夹具不覆盖真实 Host。本批另有真实客户端与 Host 的 278 条检查及停机存档读盘验收，见 [真实流程验收](CombatTestItemsLiveAcceptance.md)。其中实际服药与领药分别取证；停机读盘不等于冷重连或重启 Host 后的业务校验。

无界面检查覆盖原控件几何与真实鼠标事件；本次没有截图，也没有进行名称、数量、相邻格遮挡的像素审查。
