# 可选 NPC 网络测试启动

默认关闭。无需输入命令，继续使用已有双击启动器。先编辑仓库内 `runtime/business-launcher.local.json`，保留已有 Maps、Godot 等路径，在同一 JSON 对象中增加：

```json
"MobileNpcDialogueTest": false,
"MobileNpcDialogue": false
```

上面是对象内的字段示例，不要用它覆盖整份配置。需要联调时把两个值都改为 `true`，必须是 JSON 布尔值，不能写成字符串 `"true"` 或 `"false"`。

1. 服务端双击 `Start-MobileEquipmentCrossMap-BoundedExperimental-Server.bat`。只有这个 Bounded equipment cross-map 域允许服务端开关。
2. 客户端双击已有 `Start-MobileEquipmentCrossMap-Client.bat`。它沿用现有首次构建/第二客户端选择，不额外传 Bounded 服务端参数。
3. 窗口分别打印 server/client enabled 或 disabled。配置类型错误或选错启动器会明确报错，不会静默启用。

两个开关独立：MobileNpcDialogueTest 仅控制服务端，透传 `--mobile-npc-dialogue-test true`；MobileNpcDialogue 仅控制客户端，透传无值 `--mobile-npc-dialogue-v1`。另一端的开关不会自动启用本端；修改配置后重启对应进程生效。未配置或 false 不发送新增参数。

这是已加载真实李丰收对象的有限 Lua 网络测试域，原日期/KMis链未启用。客户端只开放现有网络 facade，没有新增 NPC 点击/菜单 UI，也不会自动发送 RPC；打开开关不意味着已经能用鼠标对话。现有存档目录、地图、普通/战斗启动器及默认设置不变。

## 验证

基线 `0b11999dbdffa62e3bfc7e692d5e95dbc2be1360`，生产只改 `scripts/Start-MobileRepeatedLocal.ps1`。PowerShell 7.6.7 在 Linux 实际解析最终脚本并执行其配置读取、范围校验和参数拼装 AST，27 项 focused 检查通过，退出码0。覆盖缺省/false/true、非法 JSON 类型、两端独立、错误 profile 和精确参数；未在 Windows 实机运行双击、构建或启动进程。对应测试为 `tests/MobileNpcLauncher/Check.ps1`。客户端 CLI 消费接线由同批配对修改提供。
