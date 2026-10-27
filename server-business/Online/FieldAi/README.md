# NEW 野外反击／追击实验（显式开启，默认关闭）

已经接入真实 Host 的认证会话、完整 roster ACK、服务端导航和独立怪物运行坐标，并接入客户端轮询、位置与 `11971/act` 展示。**普通 `server.bat` / `client.bat`、默认全地图玩法与旧存档不自动改变。** 已发布配置仍为 `enabled=false`；本批不是原 GS AI 或原技能伤害恢复。

## 范围与现状

- 仅地图3、原型1183的40个怪物参与 NEW 反击／追击／返位；地图3完整战斗健康快照仍包含164条源记录，不能把全表身份缩成40条。
- 原始出生坐标与 `Target.Identity` 不变，怪物运行坐标单独传输。玩家可以攻击移动中的怪物：客户端只提交已观察 revision，真正命中使用服务器当前坐标、当前距离与原生导航区域内线段检查（不等同于恢复原墙体遮挡／碰撞），同一 gate 下由真实存档 journal 复核。
- 只有真实成功的玩家攻击建立仇恨。范围、冷却、生命代际、owner lease、连接、地图epoch、最后ACK均受服务器约束；不开放任意客户端授予/伤害能力。
- 地图3实验禁旅行，世界地图禁用其它目的地；持久显示“当前测试未启用受伤”。**怪物 cue 不扣玩家HP/MP，不播放假玩家受伤，不扣XP/物品。** 玩家会话HP与显式复活属于后续独立 NEW slice。
- `11971/act` 和源客户端记录11989仅是展示关系。原怪物实际技能等级、原AI选择、伤害公式未知；500/500展示调度、1000ms冷却属于明确NEW策略，不把客户端四阶段原始值冒称GS时钟。
- 不把城市/NPC变成怪物，不挪动原有8个导航外出生点来掩盖问题。仅实验地图3要求原生导航；其它已加载目录仍遵循现有显式模式，NEW-road为168/170。

## 独立 profile 与参数

需要一份**另行复制且由操作者明确改为 `enabled=true`** 的 `config/new-configured-world/monster-contact-cue.new.v1.json`；程序不修改发布配置。Host在现有manual/all31基础参数上必须同时指定：

```text
--configured-world-start-map 3
--data-dir <独立的NEW field存档目录>
--configured-world-field-save-profile NEW-map3-field-runtime-hit-fresh-v1
--configured-world-field-ai NEW-map3-wulai-presentation-v1
--configured-world-field-ai-config <已明确启用的JSON绝对路径>
```

客户端在匹配的manual/all31基础参数上指定 `--configured-world-field-ai NEW-map3-wulai-presentation-v1`，并用 `--configured-world-token-file <该独立目录>/all31manuallevel.access-token`。服务端、客户端必须互相协商；旧客户端不能进入field profile。

日常入口仍只有既有 `server.bat` / `client.bat`。普通双击不启用实验。先手工复制上述JSON到独立文件，仅明确修改 `enabled` 为布尔值 `true`；不要修改发布的默认关闭配置。然后使用现有入口的显式PowerShell选项（不要把底层双横线参数直接交给BAT）：

```bat
.\server.bat -FieldAi -FieldAiConfiguration "C:\your-project\runtime\field-contact.enabled.json"
.\client.bat -FieldAi -FieldAiConfiguration "C:\your-project\runtime\field-contact.enabled.json"
```

两侧使用相同端口与存档目录；如需自定义，给两条命令追加同一 `-Port 9007 -SaveDirectory "C:\your-project\runtime\my-field-save"`。未指定目录时只在 `-FieldAi` 下选择独立的 `runtime/saves-new-world-map3-field-runtime-schema5-v1`，并只允许起始地图3；不会切换普通manual存档或删除已有文件。该实验禁止把普通默认manual目录当field目录；其它已有profile目录仍由Host严格marker拒绝。`-FieldAiConfiguration` 不得单独使用，默认关闭JSON、非布尔true、缺失/损坏配置会停止启动。

此入口只增加现有PowerShell参数，不增加BAT/额外启动器。启动器只做便利预检，不修改配置，所有配置字段仍由Host严格类型解析；无固定资源长度/hash门槛。云端仅完成静态PowerShell参数/拼接合同检查，不宣称已在Windows执行。

旧schema5与新field marker双向拒绝；不导入、重置或自动迁移旧存档。新profile保留现有聚合提交机制，重开/重连恢复怪物HP与代际，但运行坐标回原出生点、清仇恨与旧cue，这是NEW规则。没有独立inventory/pose双写sidecar。未新增外部head锚：离线删除最新commit尾部仍可能回滚，不能宣称防离线回滚或断电持久性。

## 验证口径

完整Host/Shared/Client编译通过；真实fresh Host TCP与production `GameConnection`/All31/field状态联合验证通过：认证/最后ACK、100–300ms观察延迟、当前动态命中与实际journal、失败攻击不停车、超时/旧scope拒绝、重连复位、真实30秒重生；另一个fresh旧模式验证31图/泉州25/合法空战斗快照/旧marker不变。实际客户端Actor API展示另有独立engine测试。

这些证据不是“已在Windows运行”，也不是“连接中的完整Main/Godot场景已经端到端验收”。前两次fixture失败（漏处理已有63021进度消息、把合法空城市快照误判未完成）完整保留，随后修正的是测试fixture而非放松产品规则。
