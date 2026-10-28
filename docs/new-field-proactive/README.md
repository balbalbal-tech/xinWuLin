# NEW 野外主动感知（默认关闭）

这是独立的 **NEW 服务端玩法实验，不是已恢复的原 GS AI**。源码证据仅支持原 `isSensePlayer` / 半径字段；6 世界单位、250ms 检查间隔是本实验规则，不把 GS 600/18 换算成它们。

仅在显式启用的 V4 + map-owned windup player-health 模式下，地图93的原 prototype2009/model4343 怪物可主动发现当前已认证、已完成 roster ACK 的玩家。没有伪造 PlayerAttack、LastHit 或 CombatCommitted；主动仇恨来源和获取时间单独保存。保持原 lease/map epoch/life/导航与 one-use windup impact 授权。其它地图/原型不因此增加主动感知；9/39保持原被击反击路径。

发布配置 `config/new-configured-world/field-proactive.new.v1.json` 的 `enabled` 为 `false`；不改变普通启动、已有 Kill/Talk 功能，不增加 BAT。启用必须使用**独立新目录**，规范参数纳入 fresh envelope 身份，拒绝旧 off 根和不同参数根，不迁移旧存档。Kill/普通模式与本实验互斥。

## 使用已有 server.bat / client.bat

以下是脚本静态审查后的 opt-in 操作，**Windows PowerShell/BAT、当前客户端显示未在本次 Linux raw 测试中执行**。保留原发布 JSON，另存 enabled 副本。在仓库根 PowerShell：

```powershell
New-Item -ItemType Directory -Force .\runtime | Out-Null
$p = Get-Content .\config\new-configured-world\field-prototype-policy.new.v4.json -Raw | ConvertFrom-Json
$p.enabled = $true
$p | ConvertTo-Json -Depth 30 | Set-Content .\runtime\field-v4.proactive-test.json -Encoding UTF8
$h = Get-Content .\config\new-configured-world\player-health.new.v2.json -Raw | ConvertFrom-Json
$h.enabled = $true
$h | Add-Member -NotePropertyName damageTiming -NotePropertyValue 'NEW-source-policy-windup-current-contact-impact' -Force
$h | ConvertTo-Json -Depth 30 | Set-Content .\runtime\health.proactive-test.json -Encoding UTF8
$a = Get-Content .\config\new-configured-world\field-proactive.new.v1.json -Raw | ConvertFrom-Json
$a.enabled = $true
$a | ConvertTo-Json | Set-Content .\runtime\proactive.test.json -Encoding UTF8
```

先选一个**不存在的新绝对目录**。两个终端必须给相同目录和同配置。下面示例使用 `D:\xinWuLin`，按实际仓库位置调整：

```powershell
.\server.bat -FieldAiV4 -FieldAiPolicy runtime\field-v4.proactive-test.json -PlayerHealth -PlayerHealthConfiguration runtime\health.proactive-test.json -FieldProactive -FieldProactiveConfiguration runtime\proactive.test.json -SaveDirectory D:\xinWuLin\runtime\saves-proactive-new-v1 -StartMap 93
```

看到服务端 listening 后，在另一终端：

```powershell
.\client.bat -FieldAiV4 -FieldAiPolicy runtime\field-v4.proactive-test.json -PlayerHealth -PlayerHealthConfiguration runtime\health.proactive-test.json -FieldProactive -FieldProactiveConfiguration runtime\proactive.test.json -SaveDirectory D:\xinWuLin\runtime\saves-proactive-new-v1 -StartMap 93
```

不要把 Host 的 `--configured-world-field-proactive` 直接传给 PowerShell；使用上面的脚本参数。只有 Server 转发 Host 参数，Client 检查同根 envelope 并使用已有 V4/health RPC。当前 HUD 尚未通过新增服务器字段显示主动模式；控制台提示不等于客户端 UI 验证。

更改规范视野/间隔需换另一个新目录。不要手改 marker 或把旧目录 relabel。本次测试伤害是独立 fixture 的原10规则，示例不自动修改你的 prototype damage 列表。

## 已验证与未验证

完整779源码 Host 编译通过、118实际程序集/566引用匹配；真实 raw TCP **phase1 的13项通过**：真实原 source100035706 无玩家先打→追击→500ms windup→HP100到90→自然死亡→原 nonce 复活/完整 final ACK→新 life→旧 nonce 拒绝→新 life 再次被706伤害。没有改 source 坐标、感知半径、clock 或启动时强行设置 HP。详见 [QA.md](QA.md)。

**尚未验证：**新主动模式的跨图93→9→39→93、进程重开、错根进程负例、15秒 expiry 风筝、第一次挥击闪避、真实 Main/Windows/GPU。旧完整测试断言保留，不把这一局部13项当成全功能通过。固定720种八边形路线均不符合原导航/感知约束，expiry 当前没有可执行路线，不修改地图来造成功。
