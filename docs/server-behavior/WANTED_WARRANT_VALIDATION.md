# 原通缉令 VIP 传送：运行与验收

2026-10-06。已接通实际 GDP `(2,0,338)` 通缉令、原物品菜单、原 `NewWorld(map, x+3, y+3)` → `SetFightState(1)`、持久地图到达，再接现有真实目标／战斗／奖励／捕头交还及重登。成功链没有测试到达信号、直接夹具移动或客户端坐标写入。它是显式启用的有限原脚本传送；自由行走、原 UI 和完整原 GS 等价仍未完成。

## 来源与实际玩家路径

[八份原输入及原字节范围](../../server-business/Online/WantedQuest/WarrantSources/manifest.json)固定在 GS `5988037fa7f800370581c30c23d3b12a37655a9c`。原物品表第321行将该 GDP 绑定到 `script/item/tongjiling.lua`；固定入口执行原 `OnUse`、`go_to_kill_pos`、`nothing`，由官方 Lua 5.5.1 保护桥承载。329个位置行、原 GBK 文本和源加3/3顺序均有源测试。模块局部菜单适配、有限表后端及显示整数处理见[来源说明](../../server-business/Online/WantedQuest/WarrantSources/README.md)，未执行旧 GS 或完整 Include 图。

1. 真实认证角色从明确空闲状态通过原捕头菜单接取，原调用创建实际通缉令；不导入任务实例、物品、目标或奖励
2. 客户端读取真实背包对象，以服务器返回的正整数 Key 作为 `ItemIndex`，携带本人 profile／生命周期／actor／warrant 版本请求使用；只接受已放置、数量1的该 GDP 实例
3. 源菜单决定是否存在 VIP 传送选项。客户端仅回传服务器生成的不透明菜单／选项身份，不提交地图、坐标、回调文本、VIP、任务或时钟
4. 服务器执行原加3/3后的 NewWorld，改变真实世界成员及 actor；随后执行 Fight1。实际 Fight1 调用处独立读盘已看到目标坐标、Fight0、真实到达收据且没有目标实体，证明移动先落盘、到达回调未重入物品 VM
5. Lua 返回后由既有到达调度器创建一只本人目标。生产战斗状态确认实体后，真实对话、HP战斗、主目标及三名同伴死亡、原奖励、原捕头交还、重登和独立 OS 进程重开存档均已验收

通缉令页面分别显示实际坐标／Fight、源结果、已执行 NewWorld／Fight 前缀、保存与待处理到达；传送成功不等于出生成功。真实实体来自另外的生产战斗状态查询。服务器先发送含当前 actor／生命周期快照的关联 Reply，再发送到达 Changed；客户端用 warrant revision＋事件序号去重，旧旅行回复不能覆盖更新 actor 状态，重复使用／选择／攻击维持一个在途生产请求。

## 明确 NEW 的事实和限制

- VIP 只来自可信停服导入的精确 task1300、task1301观察；缺失为 Unknown，不默认VIP，也不把缺失字段补0。原脚本虽只用1301比较VIP，仍读取1300；不需这些事实的源提示分支可正常执行
- 时钟策略为 `new-utc-unix-seconds-int32-v1`：每次独立 `GetUtcNow()` 转为检查范围的 UTC Unix signed-int32秒。原活动菜单两次读取仍分开；该历元／单位是 NEW 策略，不是原运行时事实，显示时区不改变到期
- 选择时追加 NEW 现场资格检查：已知 FightState、无队伍、启用战斗时存活、仍有效任务与VIP、持有地图资源及容量。到期相等由实时调度器优先处理；不能把孤立源脚本的“负剩余时间”判断当成 live 入口策略
- 验收角色明确使用 NEW level86、1500HP、初始EXP100、下一门槛10000000、六个灵石任务计数7、Fight0／无队伍及既有 `new-wanted-acceptance-player-1500-v1` 自有战斗配置。源奖励88,752后EXP为88,852，实际等级仍86；这未改变既有临时战斗属性／归属策略，也不证明原NPC有效属性
- 测试 epoch 为 `2026-10-06T12:00:00Z`，源抽样只控制已有最小分支 seam；真实战斗 RNG、HP死亡、奖励和背包没有注入。VIP／非VIP／过期／Unknown均为隔离夹具，不授予生产VIP

## 顺序、失败与恢复

[完整服务器权威约束](WANTED_WARRANT_AUTHORITY.md)包括版本栅栏、两分钟菜单、退出／刷新／断线撤销、共享门下死亡／到达／超时排序，以及独立且有界的 warrant 收据。生命周期、死亡或交还日志替换不能抹去旅行防重放状态；相同或新网络 request ID 都不能重复执行已接受的选择。

同图且存在匹配的本人存活目标时，原调用仍可改变坐标／Fight，但不制造到达或第二只目标。同图没有该实体时返回 `same_map_without_encounter`，不会假退出再进入。地图资源在准入及 NewWorld 再检查；源忽略普通 NewWorld 返回值，因此宿主失败必须抛错以阻止后续 Fight1。

六个保存故障保持到关服，不先修复内存或补存再“重启”：

| 失败检查点 | 重新打开最后成功磁盘前缀 |
| --- | --- |
| Reserved、NewWorldPending、NewWorldApplied | 没有持久移动或到达；不得把 pending 当作已执行 |
| FightPending、FightApplied | 保留真实移动及到达，Fight0；不补执行 Fight1 |
| Finished | 保留真实移动及 Fight1 |

重启将未完成收据标记 Interrupted，不重跑 Lua 或缺失尾段；只由既有调度器恢复真正落盘的到达与超时。保存失败也可能留下实际内存前缀，后续依赖修改须等同一状态成功保存。部分 NewWorld 成功仍可形成真实到达；客户端同时保留操作失败结果与后续目标状态。保证范围仍限于既有快照替换机制，未声称断电／目录 fsync／跨主机事务保证。

容量验收在148个明确 NEW 被动空闲元数据角色下，将 warrant 区占用推至510868／524288字节：实际 TCP Use 在 Lua 前拒绝且整份存档字节不变，另一真实接取角色仍可利用预留执行源取消。独立旅行32KiB区预留／64KiB共享快照预留继续保留同一角色生命周期／死亡终态空间，不能由旅行占尽。

## 运维入口与可信导入格式

以下来自实际 [BusinessEntry](../../server-business/Online/BusinessEntry.cs)、[导入类型](../../server-business/Online/WantedQuest/StoredWantedWarrant.cs)及[导入实现](../../server-business/Online/BusinessStore.Warrant.cs)。命令从仓库根目录执行，使用已构建 .NET8 host、已核验地图和具备 warrant API1 的原生桥；原只有 death API1 的旧库会在启动时拒绝。路径为操作者替换项，不创建默认玩家或VIP。

先停服，独占原存档，只给**既有空闲生命周期**添加观察：

```sh
dotnet server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll \
  --data-dir /approved/existing-save \
  --maps /approved/maps_s.pak \
  --wanted-lifecycle-data server-business/Online/WantedQuest \
  --import-wanted-warrant-vip /approved/known-warrant-vip.json
```

该命令返回实际导入角色ID、`mode="trusted-offline-warrant-vip-observation"` 和 clockPolicy；它不要求 `--wanted-warrant-data`，但后续运行含 warrant 状态的存档必须显式启用该来源。一次只能选择一种停服导入模式，文件最多512KiB，无网络导入端点。

JSON 字段均必填、区分大小写，未知成员拒绝。以下是**明确非VIP的隔离示例**；角色／代次／profile必须替换成目标存档已验证的身份。两个0是声明的测试观察，不能据此推定生产状态。

```json
{
  "Version": 1,
  "ProvenanceKind": "new-test-fixture",
  "ProvenanceDescription": "NEW isolated non-VIP observation; both task values explicitly known.",
  "Observations": [
    {
      "CharacterId": 1234,
      "CharacterGeneration": 1,
      "ProfileGeneration": 1,
      "ObservationVersion": 1,
      "ObservationRevision": 1,
      "Task1300": 0,
      "Task1301": 0,
      "ClockPolicyId": "new-utc-unix-seconds-int32-v1",
      "ObservedAtUtc": "2026-10-06T12:00:00Z"
    }
  ]
}
```

允许 provenance 为 `trusted-existing-state` 或 `new-test-fixture`；说明须非空、不含控制字符且不超过512字符。观察 version必须1，revision为正且满足既有生命周期版本上限，两个 task必须是精确 signed-int32，时间须非默认值且UTC偏移0。每批1..100个不同角色；须实际存在、角色代次及生命周期 profile匹配、task1100=0、stage=idle，没有恢复阻塞、运行计时器／区域、到达收据或既有 warrant 状态。该首片禁止覆盖已有观察。整批先在私有快照副本验证容量和所有观察，再一次写入，不改物品、任务接取、地图、目标、菜单或服务时钟。

完整已验收旅行／世界战斗模式：

```sh
LD_LIBRARY_PATH=/approved/warrant-native-api1 \
dotnet server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll \
  --business-data server-business/ModernLua/data/npc-learning \
  --data-dir /approved/existing-save \
  --maps /approved/maps_s.pak --port 9001 \
  --wanted-lifecycle-data server-business/Online/WantedQuest \
  --wanted-combat-config config/wanted-combat-v1.json \
  --wanted-death-data server-business/Online/WantedCombat/DeathSources \
  --wanted-warrant-data server-business/Online/WantedQuest/WarrantSources
```

角色的生命周期／战斗及旅行事实须按[既有运行说明](WANTED_COMBAT_VALIDATION.md)预先明确。启用独立普通经验模式的存档另加 `--wanted-experience-data server-business/Online/WantedCombat/ExperienceSources`，其事实导入仍遵守[经验规则](WANTED_EXPERIENCE_VALIDATION.md)。不启用combat时，生命周期单独模式仍不创建NPC。若从 `server/bin/Debug/net8.0/Jianxia2.Server.dll` 启动，则另加 `--business-runtime`；直接 BusinessHost 不加。后端仍仅监听loopback。

## 已执行证据

每项保留自身来源／二进制哈希及范围，不把不同层次断言相加当成完整覆盖率。运行均使用共享串行构建／引擎租约；本页文档整理未重新执行测试。

| 层次 | 已执行结果 | 证据 |
| --- | --- | --- |
| 原源与保护ABI | 79 checks／7289断言：warrant16／1747，原bridge／生命周期／交还／死亡63／5542 | [来源验收](../../tests/WantedWarrantSource/README.md)及其 `results/` |
| 原生ASan／UBSan | 6943断言，含400次类型化旅行；LeakSanitizer明确未启用 | [来源验收](../../tests/WantedWarrantSource/README.md) |
| 最终服务器权威 | 79断言；可信导入、真实成员、收据、防重放、六故障点及容量 | [最终回归](../../tests/WantedWarrantHost/results/regressions-final-20261006/runner.json) |
| 客户端合成边界／旧回归 | 901断言；最终构建0警告0错误 | [客户端验收](../../client/QA/WantedWarrantAcceptance.md)、[验证](../../client/QA/warrant-results-20261006/WantedWarrantClientVerification.json) |
| 真实认证TCP | 17场景／271断言；真实源旅行、战斗、持久化和独立进程重开 | [成功runner](../../tests/WantedWarrantHost/results/tcp-second-20261006/runner.json)、[宿主细节](../../tests/WantedWarrantHost/VALIDATION.md) |
| 真实服务器→Godot生产控制器 | vip／nonvip／expired／unknown四模式，180断言；均为headless | [live runner](../../tests/WantedWarrantHost/results/live-first-20261006/runner.json) |
| 既有战斗／经验兼容 | 战斗5场景／95，经验12场景／494断言 | [最终回归](../../tests/WantedWarrantHost/results/regressions-final-20261006/runner.json) |
| 既有业务／生命周期及默认服务器 | BusinessHost20／683、WantedLifecycleHost21／464断言；默认服务器构建0警告0错误 | [兼容验证](../../tests/WantedWarrantHost/results/legacy-compatibility-20261006/verification.json) |
| 当前产物闭包 | TCP148、Godot205、回归129摘要匹配；历史摘要未改写，私有夹具均移除 | [最终manifest](../../tests/WantedWarrantHost/results/final-manifest.json) |

最终权威79断言取代删除四个重复容量断言前的83断言中间报告。首次TCP遇到测试时钟推进后的调度假设，成功第二次改用生产 warrant State 排空到期工作；兼容首次生命周期命令用了错误DLL名且测试未启动，纠正后21／464通过。这些历史失败记录保留，不写成通过。

独立只读复核结论为有范围限制的通过，复核者没有运行测试。两项发现均已修复并纳入最终证据：原先跨receipt的UI去重会隐藏新操作的同序号事件，现改为 revision＋sequence；原先到达Changed先于关联Reply，现保存实际结果／当前快照并先Reply后通知。复核核对42份source／native哈希、八份原输入及片段、14份权威接入文件、12份客户端文件，并检查真实TCP／Godot报告、近512KiB容量及另一角色终态预留；未据此扩展为渲染或原UI验收。

重跑命令及新输出目录要求见[宿主README](../../tests/WantedWarrantHost/README.md)和[源README](../../tests/WantedWarrantSource/README.md)。真实四模式 Godot 运行分别核对存档及新进程认证，非VIP／过期／Unknown保留实际物品与原位置且不产生目标。报告不导出凭据、不透明令牌或私有存档。

## 尚未验收的完整功能

原UI闭包仍缺十项资源，包括原图集及两个simhei字体路径。901条客户端检查是合成控制器／传输夹具；180条 live检查是实际TCP的headless生产控制器，两者均不证明原菜单／背包绘制、人工鼠键操作或原NPC模型对应。本片没有新增渲染录像，也不把历史经验或战斗录像挪作旅行视觉证据。

移动静态审计固定 Unity `10997606fbcb870f23762487239e6a5fa9f7db72` 的下列原文件，逐字节核对结果保留如下。`AutoWay` 的路径／同步调用和 `MovementComponent` 的 NavMesh／CharacterController 碰撞实现只证明客户端存在这些代码；该版本 `GameSession` 的 `SendHeroMovePathStart/Sync/Stop`、`SendPlayerMovementSync/Stop` 发包函数体仍被注释，不能由调用名推定服务端行走已接通。

| 固定原文件 | SHA256 |
| --- | --- |
| [AutoWay.cs](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/AutoWay.cs) | `be69a7d704c39b1c38ab2bf200f665fc802964261fb9952d0b4c4b6c9e360347` |
| [MovementComponent.cs](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/MovementComponent.cs) | `50a92b59cfbd5019ca8a1e616d776702ec1fcc3165d58c847f05fc4359df82b6` |
| [GameSession.cs](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSession.cs#L1780-L1855) | `e06d854385464ac755de4d46951141fc5b43bfd90a689391180facaa5c562e4c` |

这些客户端实现仍不证明 GS 坐标到 Unity 地形的映射。[既有站点展示边界](https://github.com/balbalbal-tech/xinWuLin/blob/0e5f06dfcdfc78cc57d5c31fee8fca26753d90fa/docs/server-behavior/STATION_PRESENTATION.md)只授权固定显示配置。原通缉令已使真实任务旅行可通过物品完成，但没有解决自由行走。

GS→Unity坐标转换、地形投影、自由行走／碰撞／寻路、原NPC属性／动画对应、完整成长与全部原战斗／掉落仍保留在[功能清单](FEATURE_COVERAGE.md)。原默认业务、训练及旧生命周期模式继续保留；本片不恢复两个暂停的底层研究分支，不宣称完整客户端或服务端完成。
