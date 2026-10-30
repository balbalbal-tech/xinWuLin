# NEW map3/1183 普通入口策略选择（验证中）

此增量在已冻结默认关闭内部基础之上，仅修改现有 `scripts/Start-ConfiguredWorld.ps1` 与 `server-business/Online/New_ConfiguredWorldEntry.cs`。普通 `server.bat` 已转发参数，不修改或新增 BAT。

普通 Server + CharacterDirectory + ManualLevel（非 Field/独立 Generic 等配置）默认传固定 `--configured-world-ordinary-proximity NEW-ordinary-map3-prototype1183-proximity-pilot-v1`。`server.bat -DisableOrdinaryProximity` 不传此选项，保持旧被攻击才反击行为。直接启动 Host CLI 未传选项仍关闭；未知 profile、重复参数或非法配置组合拒绝。Client 不选择或授权此策略。

生产 `Program → BusinessEntry.RunAsync → NewConfiguredWorldEntry.Parse/RunAsync` 验证策略后，才传给普通角色 factory；打印独立 policy notice。未改变持久 factory Identity、存档 schema/marker、源出生点/数量、伤害/距离/冷却/技能。仅 map3/1183/4058 的 NEW 临时规则，原主动敌对/sense仍未知。

验证必须使用生产启动路径，而不是 QA HostOnly 硬注入。此前 QA wrapper 目录含不同外层 envelope，真实 Bootstrap 会正确拒绝；不能伪造 marker 或迁移。实际验证将从生产 Bootstrap 新建空目录，经原客户端 Creator→map25→map3建立合法链，然后逐字节复制这个合法链分别验证开/关。

Windows BAT 与 PowerShell 实际执行当前未运行（Linux无pwsh）；只能另做源参数检查，不能拿它替代 Windows 运行声明。生产 Host CLI 与真正 Entry.RunAsync 实际运行证据待补。内部基础225文件保持冻结，本增量独立。
