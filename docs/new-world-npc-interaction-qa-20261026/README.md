# NEW NPC 来源只读交互：真实 Godot 验收

**2026-10-26 / run `20261026T164854Z`：PASS。仅只读交互，不是任务接取、完成或奖励实现。**

实际 Godot 4.6.3 Mono headless、独立新存档、真实 TCP。正常 `InputEventMouseMotion/MouseButton` 经产品 GUI/未处理输入分发；不调用产品私有移动/交互函数，不发送按钮信号冒充点击。headless 未验证 GPU 像素或物理鼠标硬件。

## 实跑范围

- map25 代志强（spawn24841 / prototype1458）：先走到远处点击被拒，再正常路面鼠标走近至 NEW 2-unit 权威XZ范围，点击实体姓名打开原来源菜单；publisher662 原正文 **3/3页**，verifier661 正文预览，返回/关闭。
- map25 药店老板（24884 /1439）：只有源 function821，不生成任务，也不执行功能；map1 武林盟护卫（13518 /1088）：源无choice，菜单不编造选项。
- pending Open 后 M/Escape/25→1向导导航取消，延迟响应不能抢界面；Read 延迟31.2秒后实际面板关闭、旧按钮销毁，同TCP session/epoch仍connected且明确返回stale；主动断线关闭菜单、重连新owner可再次打开。
- **5562检查、101地面点击、10 NPC点击、14 UI点击、14对滚轮事件；635权威位置、4665逐帧、4662连续线段、102接受路径**。实际原native导航审计无放宽、无显示容差补偿。
- 引擎结束后独立 raw TCP 阶段 **20/20**：源hash握手、旧epoch/revision、generation、伪spawn/prototype/实体、实际怪物/远距NPC/向导、RequestId重放、未绑定quest1284、失败Read消费token、跨连接token等。攻击负例不冒充正常UI成功。
- 所有结果禁执行；任务/奖励无写入实现。运行前后存档 inventory 语义摘要相同；本版本没有quest/reward存档字段，源/协议没有执行命令。**TaskTransitions=0、RewardWrites=0**，不是任务功能通过。

source bundle gzip SHA `320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10`，decoded SHA `511d9812c6467a7487029caf199b00c59957f333afbba1762b040e942daed380`；config SHA `b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8`。
最终 Shared `c5416b690fc0feeec9d3fc67deb63b377aee7a119e32944c369d5b6151583a8e`；Client `9fd037273120005fd72f9a89d3447eae2e7a227429208e3508694b3396afa639`；Server `44384242155581dbfddef11b4ea4a9923f2caeb3354000741884e4c58a70dfa5`。347 ScriptPath 工程内物理源、PDB检查及Release→Debug匹配由runner预检；产品字节全程未改。

## 边界与失败保留

全31图748 NPC来源人口不是本次互动分母；实际只互动上述3 NPC。59选项分页、全源NPCPt绑定和group1缺项属于独立纯模型/源检查，**不声称本次Godot已遍历**。group1仅1284/1305无NPC角色绑定，未伪造菜单；未知执行条件仍未求值，不把预览显示为“可接”。原NGUI文字只适配显示，不执行源文本指令。

前三轮在page1→2失败：QA滚轮只有press，没有同index release。第三轮观察到目标Next没有任何gui_input/down/up/pressed，虽hover指向它。补齐真实wheel release后产品不改即全部通过。其因果与 [Godot 4.6.3 viewport.cpp 1753–1863](https://raw.githubusercontent.com/godotengine/godot/4.6.3-stable/scene/main/viewport.cpp) 的mouse_focus_mask生命周期一致。首轮还跨过QA准备编辑窗口，不作为最终验收。摘要和原证据hash保留在 `harness-failure-history.json`。

最终log只有一条预期主动断线WARNING，无ERROR/SCRIPT ERROR；不要把该warning误报为脚本异常。

## 单一验证入口

在已发表repo中（不启动engine/listener、不读save/token、不安装/下载）：

```sh
python tools/new-world-npc-interaction-qa-20261026/verify_recorded_run.py
```

这检查归档记录、逐帧连续性、源页/生命周期、成对鼠标事件、TCP负例、HMAC脱敏、固定计划及运行凭据。压缩文件设置解压上限并禁止symlink。

完整原恢复工作区仍在时，可独立重放 **固定SHA实际C#权威导航与源文本审计**，已实跑并与归档audit逐字段一致：

```sh
python tools/new-world-npc-interaction-qa-20261026/verify_recorded_run.py --workspace /absolute/original/workspace
```

需要工作区内已编译审计器、最终Shared、原navigation、源bundle及其已核decoded JSON；这些二进制/原大数据不重复装入本QA包。没有这些输入时只能做归档一致性检查，不声称重新算过几何。`audit/NpcRuntimeAudit.cs`保留实际执行源码。

`run_root_serial.py`、qa scene/script 是本次实际runner/harness归档，依赖原工作区目录与冻结构建；不是通用下载器。原工作区可用 `python new-world-npc-interaction-qa-20261026/run_root_serial.py` 只读预检，**root协调端口空闲后**才加`--execute`串行实跑。此包不提供自动装依赖、启动旧server或修改产品源码的捷径。

原access/menu/interaction/read能力token与save不发布。wire仅稳定HMAC-SHA256别名，随机HMAC密钥只在proxy内存，同一run跨session可关联重放，不能还原能力token。`wire-engine`是完整wire的精确前缀，明确隔离正常UI与后续攻击阶段。
