# 泉州—少林客户端往返（NEW 重建协议）

## 实际范围

- 泉州门派接引人（`sect-guide`，原模型 `npc_10041`）对话去少林。
- 服务端采用 GS 去程落点 `204 / 1501 / 3328`；客户端使用原 `10007_shaolin` 场景。GS 与原客户端地图之间的坐标映射是明确标识的 NEW profile，并非宣称恢复了原坐标算法。
- 少林可按服务端权威导航行走，原模型净圆 `npc_10048`、玄慈 `npc_10018` 均需真实载入。玄慈后续任务及 283 **未开放**。
- 净圆“返回本次出发地”是 **NEW 临时规则**：恢复本次去程收据中的泉州 Q16 坐标和 FightState。原净圆脚本回 GS200，不能把本实现称为原版回泉州。
- 泉州默认仍为 legacy 服务端权威移动；既有 predicted-path 开关只用于显式 QA。少林不协商泉州 path profile，返程后不沿用旧 path epoch。泉州小地图在少林隐藏。

## 启动与资源

服务端与客户端须配套更新。Windows 启动脚本在现有参数之外增加可选 `-EnableShaolinTravel`；默认不开放新去程。它对应服务端 `--enable-shaolin-travel`，并始终提供：

`server-business/Online/FactionTravel/Resources/shaolin-navigation.json.gz`

关闭新去程时也保留此资源，以便冷载已有少林旅程并返程。脚本保留原本独立测试存档、原生 Lua DLL 校验和 `-Resume` 约束；本次 cloud 测试未执行 Windows PowerShell 脚本，不宣称 Windows 启动已实跑。

客户端从 `res://assets/maps/10007_shaolin/map.json` 加载地图、`rendering.json.gz`、`ground.json.gz`、175717 字节的固定导航 gzip 及 map.json 声明的全部 881 个贴图 URI，并加载对应 NPC glTF/buffer/image、字体和男女原角色资源。女性角色还需仓库原有 `assets/characters/female-characters-manifest.json`。缺失依赖不能用占位模型冒充 Ready。

仓库 main 原先已包含 `assets/maps/textures/77d2c0a29b916d544b160fd4ae4d02dc.png`；cloud 的连接器不能取回其原二进制，不等于远端缺文件。原 Git blob 为 `0148de931a79f5178f28f2f37713ceea3de7799d`。图形验收在独立副本中使用用户提供的同尺寸 1142×1258 PNG（SHA256 `130e0e51cc3e02fd556d2a55a5e1d891bf72bd5ebf29df1d11aa230594ce7c79`），与地图完整 UV 对位，但未证明与原图像素/alpha 一致。此用户文件**不替换仓库原贴图、不纳入本次生产补片**。因此验收表述是“用户副本渲染验收”，不是“原 881 张贴图全像素一致”。

## 连接、Ready 与失败恢复

- 去程/返程成功后建立新的 `GameConnection`，使用当前登录发放、仅保存在内存中的 AuthResume 票据，重新选中角色并冷载实际存档。
- 票据过期、Host 重启失效或 Logout 后走正常登录。票据不记日志、不落盘，不自动保存密码，也不凭空免密。
- Ready 绑定连接/认证代、角色代、movement session、地图/profile/nav、MapEpoch 和加载 token。只有正确原场景、原角色及当前 World 所需原生 NPC 实际载入后才发 Ready；服务端另有独立权威写入门。
- Commit 保留单一操作 ID。ACK 丢失时新连接查询原 ID 和当前权威地图，不能用新 ID 自动重发，也不能按旧收据强行重建过期地图。
- 真实少林加载失败时只在服务器明确允许的本次旅程上下文中显示 NEW 恢复返程。物理连接 fatal latch 不因切图解除。
- 已提交但登录/owner 失效的回复不能解释为未提交，必须正常登录冷载确认。

## 静态地图出口与门派接引人分开

泉州原静态对象 281/282/283 是 model=0、isTransfer 的静态实体；此片按原位置显示“泉州-罗浮山 / 泉州-泉州府北 / 泉州-泉州府西”和“目的地暂未开放”。标签与像素点击区域是 NEW 表现，不冒充原 Script16 特效或原触发半径。

选择仅显示提示，不发 Move/Stop/PathIntent/旅行 Commit/任务 Open，不自动移动、不切图。此片未恢复这些出口目的地图，也没有把府北等入口替换为少林。标签 110/109 绘制优先级是修复重建地图透明排序覆盖的 NEW 设置，并非原 Unity 参数。

## 验证边界

测试使用 cloud Godot 4.6.3 Mono 的实际 OpenGL 窗口和隔离本地 Host/账号；不是用户电脑，未生成用户视频。测试账号随机凭据仅在内存中，测试输出不包含真实登录票据。

本轮输入方式分别记录，不能混称为 OS 鼠标覆盖：

- 地面、NPC 与静态出口的按下/释放通过实际渲染窗口的 `GetViewport().PushInput(...)` 注入，经过正常 Main `_Input` / `_UnhandledInput` 输入链；这验证游戏内事件处理与场景拾取，不包含 OS 鼠标设备到窗口的传递层。
- 已启用的菜单按钮由 QA 调用 `Button.EmitSignal(Pressed)`，进入正常按钮处理、真实协议与服务端流程；此项没有验证 OS 鼠标对按钮的实际命中。
- F4/F6 使用 cloud 桌面的真实 OS 键盘输入。两次按键实际完成后才释放被延迟的旅行回复，并以请求 owner 和同连接精确 State 请求 ID 的 FIFO 屏障核验旧回复不复开。
- 图形渲染、真实 TCP、原生场景 Ready、Commit 与新连接冷载均为实际运行；上述分层范围不等于用户 Windows 的全流程鼠标验收。

- 男角已完成 legacy 地面点击/Stop/可交互 NPC、三静态点可见且点击不产生网络写入、真实键盘 F4/F6 撤销隐藏旅行请求、同连接精确 State FIFO 屏障后迟回复不复开、少林 native Ready/行走/净圆 NEW 返回、实际丢 Commit ACK 后原 ID 冷查询恢复。
- 女角已完成显式 QA path 的地面点击/Stop/NPC、少林 legacy 往返、回泉州新 path session/epoch，以及真实服务端测试时钟使下一 AuthResume 超过两小时后退出正常登录、正常账号登录冷载已提交少林并再次返程。
- 原缺图副本另完整验证真实 loader 失败与 NEW 恢复返程。QA 只在该故障案例绕过去程预检，不修改真实加载失败或服务端 Ready 门。
- 原失败日志保留：早期 QA 错选未开放李丰收、快捷键第二次未完成即判关闭、借前一条 path Stop 的 idle 游标。后两者修的是测试同步条件，未放宽生产能力或门禁。男完成链所在的早期双性别总运行仍为 `passed=false`，其男分项与之后女单组分别记录，不能把原总运行改为全通过。
- 本片没有实跑用户 Windows、未证明替代 PNG 与原像素相同，也没有开放 283 或静态出口目的地图。
