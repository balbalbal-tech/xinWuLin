# 通缉首组自有战斗：验收、运行和原值替换

记录时间：2026-10-06。有限通缉战斗链已发布到私有仓库main：[功能提交0e5f06d](https://github.com/balbalbal-tech/xinWuLin/commit/0e5f06dfcdfc78cc57d5c31fee8fca26753d90fa)，前置来源与配置提交为10d8bab。本文保留该阶段的验收范围，不表示整个客户端、服务端或原版 GS 已完成。原始 GS 可执行文件和旧 Lua VM 均未执行。

当前已证实：真实账号认证与本人选角 → 原脚本接取任务 → 宿主可信到达 → 创建真实持久目标 → 原目标对话 → 服务端战斗与死亡 → 原死亡脚本、真实同伴、捕头交还 → 退出重登与新宿主读盘。投降、过期和玩家倒地另有独立路径。实际到达仍由验收宿主的可信移动接口驱动，尚不能据此宣称自由地图行走、寻路或完整开放世界玩法已接通。

**该已发布阶段的有限战斗验收已完成。** 动画队列中目标移除的问题已修复，新增回放回归 11 断言通过；修复后同一客户端／宿主闭包的实际渲染击败通过 148 断言、headless 投降通过 33、过期通过 29。下列视频与截图已换为修复后版本。该结论仅覆盖本文的有限模式，发布提交和总体项目完成是独立事实。

## 1. 已验证的边界和证据

| 层级 | 实际结果 | 证明范围 | 证据 |
|---|---:|---|---|
| NEW 配置／纯算术 | 942 断言 | 四主目标、独立同伴、严格配置及已有算术回归；不启动世界 | [报告](../../tests/WantedCombatProfiles/results/report.json)、[源码绑定](../../tests/WantedCombatProfiles/results/verification.json) |
| 受保护死亡 Lua 与桥接回归 | 63 检查／5542 断言 | 源码调用顺序、夹具实际状态变化、桥接／原生命周期／交还源模块；不等同真实世界 | [说明](../../tests/WantedDeathSource/README.md)、[死亡源报告](../../tests/WantedDeathSource/results/source-report.json) |
| 最新自有世界 | 179 断言 | HP、身份、归属、冷却、重连、容量、死亡与持久化边界 | [报告](../../tests/WantedWorld/results/report.json)、[本次闭包](../../tests/WantedCombatHost/results/compatibility-verification.json.gz) |
| 最新真实源宿主 | 8 场景／510 断言 | 真实受保护 Lua 调用同一世界服务；每个死亡持久前缀、任务不匹配前缀及重启不重派 | [报告](../../tests/WantedWorldSourceHost/results/report.txt)、[本次闭包](../../tests/WantedCombatHost/results/compatibility-verification.json.gz) |
| 真实战斗 TCP | 5 场景／97 断言 | 实际生产 BusinessServer、真实 loopback TCP、接取、击败／同伴／交还、投降、过期、倒地、重登／新宿主读盘 | [报告](../../tests/WantedCombatHost/results/tcp-20261006-1/report.json)、[117 项指纹](../../tests/WantedCombatHost/results/tcp-20261006-1/source-binary-hashes.json) |
| 修复后实际 Godot 渲染击败 | 148 断言 | 生产控制器与真实服务器、真实窗口、源素材动作、终态读盘；非原 NPC 外观／原 UI 证明 | [runner](../../tests/WantedCombatHost/results/render-20261006-132308/runner.json)、[控制器](../../tests/WantedCombatHost/results/render-20261006-132308/defeat/controller.json.gz) |
| 修复后同版客户端投降／过期 | 33／29 断言 | 真实服务器的两条独立路径与终态读盘；这两次是 headless，无渲染证明 | [投降](../../tests/WantedCombatHost/results/repaired-surrender-20261006-1324/runner.json)、[过期](../../tests/WantedCombatHost/results/repaired-expiry-20261006-1324/runner.json) |
| 受影响旧宿主兼容，13:17–13:19 UTC | 生命周期 21／464；交还 12／150；业务 20／683 | 真实旧业务／NPC／经济／传送／训练及通缉宿主回归，不是全部静态大库重验 | [五套验证闭包（gzip）](../../tests/WantedCombatHost/results/compatibility-verification.json.gz) |

最新五套宿主回归共 1986 断言；它们均构建零警告、零错误，481 个相关源码文件以及每套实际运行的 DLL／依赖／原生库在运行期间保持不变。完整五套闭包已无损归档为上表gzip文件；三个冗长控制器JSON也采用gzip。原始字节数／SHA-256及压缩文件身份见[压缩证据索引](../../tests/WantedCombatHost/results/compressed-evidence.json)。可用 `gzip -dc 文件.json.gz` 读取；不需要仓库外工作区目录。

TCP 的 97 断言是该次实际结果；攻击次数可能随服务端真实战斗 RNG 而改变，因此后续合格运行的动态断言总数不要求机械等于 97。不得重试直到获得有利战斗结果、替换战斗 RNG 或把脚本源抽样夹具说成自然抽样。

修复后实际窗口视频文件名为 `wanted-combat-real-server.mp4`，通过 ChatGPT Library 单独交付，Library ID `libfile_81e3dc18a178819192114731f5c3f95e`、version1。待机、攻击、受击、死亡、完成五张PNG同样作为媒体附件交付，仓库不重复保存MP4／PNG，也不提供不存在的仓库媒体下载链接。所有原媒体的字节数及SHA-256见[文件身份清单](../../tests/WantedCombatHost/results/render-20261006-132308/artifact-sha256.json)。画面录自真实Godot窗口，动作消费服务器结果；不代表人工鼠键验收。

## 2. 原来源与 NEW 实现分别是什么

| 项目 | 当前实现与限制 |
|---|---|
| 任务和目标身份 | 固定原提交 `5988037fa7f800370581c30c23d3b12a37655a9c` 的有限来源模块。接取后的名称、地点、主模板、任务变化由实际源调用产生；不直接导入已接任务、NPC 或已完成状态 |
| 有效战斗属性 | 用户批准的可替换 NEW 设计，详见[决定和完整属性表](WANTED_COMBAT_DECISIONS.md)。四主模板 1036–1039 的 HP 为 240／270／300／330；同伴 1006 的 HP 为 120。模板名后缀和来源表 Level 列不证明实际角色等级 |
| 验收玩家 | `new-wanted-acceptance-player-1500-v1` 显式将测试玩家 MaxHp 改为 1500，其他属性继承版本化测试档案。实际等级 86、经验 100、下级门槛 10000000、六个计数各 7 均为明确夹具输入。1500HP 不是生产默认或原玩家数值。独立 180HP 场景验证实际 NPC 攻击致倒地且重登不复活 |
| 攻击与归属 | NEW owner-only：本人当前遭遇、实体 ID／代次、角色／档案代次、版本、实际地图与位置共同授权。主任务完成后的同伴仍属于该遭遇；不能跨新任务冒充当前目标 |
| 距离与时序 | 原始 WorldX／WorldY 欧氏距离，半径 32（含边界）；玩家冷却 600ms，NPC 间隔 1500ms。都是 NEW 规则。离线不补打，重连有完整间隔宽限；TTL 继续按宿主时钟推进 |
| 经验 | `explicit-known-no-level-change-v1`：真实保存经验，但没有原升级曲线。`当前经验 + level × level × 12` 必须严格小于已知下一等级门槛；等于门槛也拒绝。等级 86 本次实际增加 88752，从 100 到 88852。源仍实际调用两次前置 GetLevel、ModifyExp，并在特殊分支之后重新 GetLevel；不伪造后置等级 |
| 六个灵石值 | 原死亡源通过任务 2320–2325 读取并增加对应计数，世界把它们保存为显式 `LingShiCounters`。这不是向背包添加六类实物，也不证明灵石使用／兑换系统已实现；未知计数不能默认填零 |
| 同伴 | 首组主模板经原表的 Level 连接选出 1006。实际源分支创建 3–5 个可战斗、可受击、可保存的独立实体，先持久化真实索引，再返回六标量并适配零下标表。每个设置原同伴脚本与 600 寿命；同伴死亡只寿命清零后清脚本，不重复主奖励 |
| 交还绑定 | 验收生命周期档案明确导入 `VerificationBinding.Kind=known-nil`，含观察说明。原生产全局仍是 Unknown，不能从本例推断其本来为 nil。源需要该绑定时按已知夹具执行；未知生产绑定须保持拒绝／停止，不能补零或编造任务 ID |
| 随机数 | 攻击和概率流由生产宿主生成并保存，未被验收覆写。为稳定覆盖击败／同伴、投降和奖励，测试仅经 friend-test seam 提供源脚本 random 的合法分支输入；没有对应网络命令 |
| 显示 | 客户端使用已核验的原 player1011 模型／动画资源，但将其映射给通缉目标是 NEW 临时设计，原 NPC 模型对应未证。固定展示位置、当前 HUD 和 Godot 字体均为 NEW；没有原 UI、GS→Godot 坐标映射、地形、碰撞或寻路证明 |

原来源没有被 NEW `KillerDeathRewards` 预计算计划替代。主死亡实际按调用顺序运行：抽样、任务1106、寿命清零与脚本清理在原任务奖励 guard 前发生；即使任务1100或1105不匹配，仍保留这一前缀。有效奖励路径再执行任务完成、经验、消息、计时器移除、可达同伴分支、后置等级与灵石计数。原内层 `<=100` 分支不能改写为“80%令牌掉落”；同伴脚本注释中的令牌逻辑仍不执行。

NEW 普通算术采用显式 `NewWantedOrdinaryV1` 契约；`MagicType=10` 不等于 skill ID 10。反射、吸收、护盾、代理、致死保护等未支持分支没有启用。

## 3. 身份、保存、容量与失败行为

[世界服务](../../server-business/Online/WantedCombat/WantedWorldService.cs)与[源宿主](../../server-business/Online/WantedQuest/WantedLifecycleService.World.cs)共用生产状态和保存边界。正整数实体 ID 先持久预留再暴露；已退休墓碑不重用身份。服务器产生 HP、死亡与归属，客户端只提交带版本的本人操作请求。严格 JSON、匿名／跨玩家／旧代次／旧版本及重放边界由实际 TCP 覆盖。

- 新的普通攻击先暂存 HP、RNG、冷却和版本，保存失败一起回退，不对外发布成功伤害
- 原 Lua 已执行效果则保留其前缀；后续调用或保存失败不撤销源已做的任务／经验／同伴变化，也不能通过重登重放整次死亡补发
- 死亡收据保留原脚本、真实实体及代次，在派发前持久预留。源码异常和每个持久前缀的直接重启均已测试；中断可被显式恢复阻断，不是假装整次奖励已成功，也没有自动复活
- 全局快照上限 8MiB，战斗部分 3MiB；共享预留保护生命周期及主／同伴死亡尾部，其他操作不能抢用别人的预留。near-limit 测试按实际序列化字节构造，验证 NPC tick 被拒绝时 HP、RNG、排程、全部保存字节及已接纳死亡空间不变
- 操作接受、源调用成功与持久保存成功是不同事实；UI 显示实际 `Accepted`、`Saved` 和错误码。未知档案／HP不显示为零；不能因客户端动作播放就推断服务器击杀或奖励

这证明当前本地共享快照实现的有限行为，不提供断电／目录 fsync／跨主机数据库事务保证。

## 4. 构建与可复现验收

已验证平台为 Linux x64、.NET SDK 8.0.425、Godot .NET 4.6.3、官方 Lua 5.5.1。下列从仓库根目录运行；路径变量必须指向已安装／已核验的工具和资源。输出目录必须是不存在的新路径，避免覆盖旧证据。使用 Debug 与 runner 当前查找路径一致；构建按单进程串行执行。

```bash
export WANTED_REPO="$PWD"
export WANTED_DOTNET="/absolute/path/to/dotnet/dotnet"
export WANTED_GODOT="/absolute/path/to/Godot.NET"
export WANTED_NATIVE="/absolute/path/to/wanted-death-native-api1-20261006"
export WANTED_MAPS="/absolute/path/to/maps_s.pak"
export DOTNET_ROOT="$(dirname "$WANTED_DOTNET")"
export DOTNET_CLI_HOME="/absolute/path/to/task-local-dotnet-home"
export NUGET_PACKAGES="/absolute/path/to/existing-nuget-cache"
export DOTNET_GENERATE_ASPNET_CERTIFICATE=false
export LD_LIBRARY_PATH="$WANTED_NATIVE"

"$WANTED_DOTNET" build tests/WantedCombatHost/WantedCombatHost.Tests.csproj \
  --disable-build-servers -m:1 -p:UseSharedCompilation=false
"$WANTED_DOTNET" build client/Jianxia2.Client.csproj \
  --disable-build-servers -m:1 -p:UseSharedCompilation=false -p:NuGetAudit=false

"$WANTED_DOTNET" tests/WantedCombatHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll \
  "$WANTED_REPO" "$WANTED_MAPS" /absolute/path/to/fresh-tcp-report

python3 tests/WantedCombatHost/run_godot_live.py \
  --dotnet "$WANTED_DOTNET" --godot "$WANTED_GODOT" \
  --native-directory "$WANTED_NATIVE" --maps "$WANTED_MAPS" \
  --output /absolute/path/to/fresh-live-report --mode all
```

依赖使用既有缓存；`NuGetAudit=false` 不是安全审计通过。API1 原生库验收 SHA-256 为 `1ddce1163e9ae37be351fa00ed66ca14a5be235c68bc2d90da7de2d2060841b1`。世界模式启动先调用固定的 `RequireDeathApi()`，缺库／缺符号／版本不符就拒绝，不能换用旧库静默关闭死亡能力。旧普通 Lua 模式不要求此新能力。

要记录真实窗口，在具有实际 DISPLAY、xwininfo、ffmpeg／ffprobe 的同一桌面及网络命名空间运行：

```bash
python3 tests/WantedCombatHost/run_godot_live.py \
  --dotnet "$WANTED_DOTNET" --godot "$WANTED_GODOT" \
  --native-directory "$WANTED_NATIVE" --maps "$WANTED_MAPS" \
  --output /absolute/path/to/fresh-render-report --mode defeat --render
```

runner 自动注册随机本地账号、停服导入显式夹具、启动真实生产宿主、运行生产控制器、验证实际捕头接取后才执行可信到达，并在结束后新宿主读盘和重登。`expiry` 仅在确认实际战斗后推进宿主测试时钟。口令／配置／信号／存档／原始日志位于权限0700临时目录，连接配置0600，结束删除；导出的报告已清理会话凭据。不要手写控制器报告代替运行，也不要把录屏变成合成回放。

五套宿主复验入口：

```bash
"$WANTED_DOTNET" build tests/WantedWorld/WantedWorld.Tests.csproj --disable-build-servers -m:1
"$WANTED_DOTNET" tests/WantedWorld/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll "$WANTED_REPO"
"$WANTED_DOTNET" build tests/WantedWorldSourceHost/WantedWorldSourceHost.Tests.csproj --disable-build-servers -m:1
"$WANTED_DOTNET" tests/WantedWorldSourceHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll "$WANTED_REPO"
"$WANTED_DOTNET" build tests/WantedLifecycleHost/WantedLifecycleHost.Tests.csproj --disable-build-servers -m:1
"$WANTED_DOTNET" tests/WantedLifecycleHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll \
  "$WANTED_REPO/server-business/ModernLua/data/npc-learning" "$WANTED_MAPS" \
  "$WANTED_REPO/server-business/Online/WantedQuest" /absolute/path/to/fresh-lifecycle-report
python3 tests/WantedLifecycleHost/run_regressions.py \
  --dotnet "$WANTED_DOTNET" --native-directory "$WANTED_NATIVE" \
  --maps "$WANTED_MAPS" --nuget "$NUGET_PACKAGES" \
  --output /absolute/path/to/fresh-legacy-report --suites WantedTurnInHost BusinessHost
```

本次修复后已执行 [regression runner](../../client/QA/run_wanted_combat_regression.sh)：消息边界186、视图9、队列回放11、旧通缉54、旧交还102、旧生命周期212，六套共574断言；见[客户端验证闭包](../../client/QA/WantedCombatVerification.json)。真实宿主148／33／29结果绑定本次DLL，没有把修改前142断言结果归到新版本。后续代码再改动时应重新按影响范围验证。

## 5. 显式启用与停服导入

主服务器仅在显式 `--business-runtime` 下转入 BusinessEntry；直接运行 `Jianxia2.BusinessHost.dll` 则进入该业务宿主。旧默认服务器路径与客户端 `res://Main.tscn` 保持原入口。客户端业务场景也必须显式选择 `res://Business/Business.tscn`。未提供战斗配置与死亡来源时，不产生这套世界战斗能力。

已有真实账号、本人角色和生命周期档案是前提。新账号不会凭空获得战斗属性；现有训练状态也不会自动迁移成真实玩家属性。停服导入按角色、生命周期、战斗档案分别执行，一次只能指定一个 import 开关；服务器仍持有存档时会因独占锁拒绝。角色与生命周期完整输入契约见[生命周期说明](WANTED_LIFECYCLE.md)及[实际验收夹具](../../tests/WantedCombatHost/FixtureData.cs)。正式玩家输入必须来自可信观察，不应复制以下测试数字充当原值。

下例仅用于已有角色 ID1／Generation1／Level86 的独立 NEW 测试存档，展示完整战斗导入 JSON。它不创建账号、角色、生命周期任务、目标、奖励或随机结果。存为 `/absolute/path/to/trusted-combat-fixture.json`；角色 ID／代次不匹配、已经导入或缺少任何必填观察都会拒绝。

```json
{
  "Version": 1,
  "ProvenanceKind": "new-test-fixture",
  "ProvenanceDescription": "NEW isolated acceptance player; explicit observed state only",
  "Players": [{
    "CharacterId": 1,
    "CharacterGeneration": 1,
    "Profile": {
      "Id": "new-wanted-acceptance-player-1500-v1",
      "Revision": 1,
      "Provenance": "NEW acceptance player MaxHp1500; not original player statistics or a production default",
      "Stats": {
        "MaxHp": 1500, "AttackMinimum": 60, "AttackMaximumExclusive": 101,
        "Hit": 70, "Dodge": 100, "FixedDefense": 16,
        "PercentDefense": 20, "PenetrationPercent": 10, "Series": 0
      }
    },
    "Hp": 1500,
    "ObservedLevel": 86,
    "Experience": 100,
    "NextLevelExperience": 10000000,
    "ExperienceObservation": "NEW isolated fixed acceptance threshold, no original experience curve inferred",
    "LingShiCounters": { "2320": 7, "2321": 7, "2322": 7, "2323": 7, "2324": 7, "2325": 7 }
  }]
}
```

导入 JSON 使用实际 C# 契约的 PascalCase，和 `wanted-combat-v1.json` 的 camelCase 配置格式不同。它不接收 RNG、实体、死亡收据或任务完成。当前生产导入为两个私有流生成种子；不要给文件加自定义随机字段。

```bash
export WANTED_SAVE="/absolute/path/to/stopped-existing-business-save"
"$WANTED_DOTNET" server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll \
  --data-dir "$WANTED_SAVE" \
  --import-wanted-combat /absolute/path/to/trusted-combat-fixture.json \
  --wanted-combat-config "$WANTED_REPO/config/wanted-combat-v1.json" \
  --wanted-lifecycle-data "$WANTED_REPO/server-business/Online/WantedQuest" \
  --maps "$WANTED_MAPS"
```

导入成功输出角色 ID 后进程退出，不启动监听。重新启动时必须保持同一配置字节与来源组：

```bash
"$WANTED_DOTNET" server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll \
  --business-data "$WANTED_REPO/server-business/ModernLua/data/npc-learning" \
  --maps "$WANTED_MAPS" --data-dir "$WANTED_SAVE" --port 9001 \
  --wanted-lifecycle-data "$WANTED_REPO/server-business/Online/WantedQuest" \
  --wanted-combat-config "$WANTED_REPO/config/wanted-combat-v1.json" \
  --wanted-death-data "$WANTED_REPO/server-business/Online/WantedCombat/DeathSources"

"$WANTED_GODOT" --path "$WANTED_REPO/client" res://Business/Business.tscn -- --business-port 9001
```

宿主只监听 `127.0.0.1`，客户端业务连接也是本机；这不是公网部署说明。含已有旧版独立 wanted/turn-in 档案的存档还需对应旧来源开关，不能把混合存档当作新的空 canonical 生命周期档案。

实际使用顺序是登录本人角色、在捕头界面接取、由可信宿主完成真实地图进入、打开“当前通缉目标”、选择本人实体并交谈，源选择使其进入战斗后才能攻击；主目标完成后可处理同伴并回捕头交还。UI 的位置标签显示权威源坐标，点击展示场景不会把玩家传送到目标。当前普通网络客户端没有任意地图／坐标／时钟／HP／任务写入权限，开发验收的自动到达流程不能作为产品移动功能说明。

配置身份为 `new-wanted-combat-v1`／revision3，SHA-256 `88bc32e4d8d447b61d8d9cf259cc46882033911f597c73bd783dbb19f2f43bf9`。任何字节变化（包括空白）都改变绑定。不能改完 JSON 后让旧 HP／实体静默套用新值，也不能删掉存档的绑定字段来绕过检查。

## 6. 原值替换与剩余工作

| 待替换／补齐 | 所需依据 | 实现及复验要求 |
|---|---|---|
| 四主目标／同伴属性 | 原版本中的有效 HP、攻防、命中、闪避、穿透、五行与最终叠加链 | 新配置集／档案 revision 与来源证据；保留 NEW 历史，显式迁移既有实体，重跑纯算术、世界、源宿主、TCP和客户端 |
| 真实玩家属性与升级 | 角色、装备、技能叠加和可验证经验曲线／实际状态 | 可信导入代替测试角色；升级更新同一等级权威，源后置 GetLevel 读取真实新级别；增加跨级／溢出／失败持久化验收 |
| 原攻击资格／归属 | 原合法目标、技能、归属和组队规则 | 不以任务等值、模板名或 CreateNpc 尾参猜测；单独版本化授权规则及多人负例，不能仅开启旧分支开关 |
| 地图可玩移动 | GS与客户端坐标映射、实际地图进入、碰撞、导航与通行性 | 先实现可验证的权威移动链，再替换 host-only 验收到达；证明显示坐标不授权攻击 |
| 目标外观与原 UI | 原 NPC 模型／动画绑定和 UI／字体资源对应 | 替换 player1011 临时映射及NEW固定锚点；用真实输入、实际实体及真实录屏重新验收 |
| 灵石、交还全局和其它任务系统 | 六任务计数后续用途、验证全局真实绑定、原观察器行为 | 保留 Unknown；不把计数当物品、不从 known-nil 夹具推广生产值，扩展源接口与失败前缀测试 |
| 生产恢复与规模 | 明确可审核的中断恢复、长期存储／迁移及部署需求 | 不重放已执行死亡、不凭空复活；容量和长期实体清理需实际负载验证，loopback 验收不代替公网部署 |

本轮不恢复暂停的原 NPC第16列／解析器以及旧 Lua stdio／rehash研究，也不执行原 GS。上述缺口须在授权范围内逐项补证，不能为了“原版一致”去重新标记当前 NEW 数值。

## 7. 修复后最终证据与发布状态

- 队列回放边界：[11断言报告](../../client/QA/WantedCombatReplayReport.json)；配合同次六套客户端回归与实际目标移除路径
- 客户端 DLL SHA-256：`4bee3ee593f8e2f1863e545f06ef39151c966e43d170b67a0a800ba6f795954c`
- 击败148／投降33／过期29三次运行的 `source-hashes.json` 完全一致：[击败闭包](../../tests/WantedCombatHost/results/render-20261006-132308/source-hashes.json)、[投降闭包](../../tests/WantedCombatHost/results/repaired-surrender-20261006-1324/source-hashes.json)、[过期闭包](../../tests/WantedCombatHost/results/repaired-expiry-20261006-1324/source-hashes.json)。每次独立 runner 均记录源／二进制稳定、成功终态、磁盘重开及私有目录清理
- 新视频55.633秒，1180×812，H.264，30fps，1669帧；SHA-256：`f0609ed3146402e9723f38c29339365b8300346d327417dc0f9af2ddc333c773`。尺寸／帧数／时长见[探测结果](../../tests/WantedCombatHost/results/render-20261006-132308/defeat/captures/video-probe.json)，文件身份见上方哈希清单；完整解码检查记录在客户端验收闭包
- 已远端核验功能提交0e5f06dfcdfc78cc57d5c31fee8fca26753d90fa及完整树4a02e786fefe7cacd63074bc42b004a23161937e：88文件、保留完整基础树、0删除。五套闭包及三模式控制器已归档为仓库内gzip证据。该SHA无GitHub Actions运行或提交检查，验证依据为本文列出的实际本地验收，不能称远端CI通过。
