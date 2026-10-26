# 五路配置恢复与现有消费者交付总览 · 2026-10-26

**当前已核验发布：`a09d50d3fa5269a6555d15861471a16699a0139f`。五路持续推进，本轮交付不是停止点，也不是全项目完成。** 本轮从 `dfdb0d4dee35d60d2a753e176634d2b92dddec82` 连续增加五个提交；全部逐文件远端核验已完成。原总览以 `66289f1` 为截面，原文保留在本页末尾并明确标为历史；其“Mono 未运行”、旧 V16 与旧客户端 warning 状态不再代表当前结论。

本次只更新文档并复核已发布证据，没有重新编译、运行引擎或执行玩法。[机器可读台账](checkpoint.json)保留历史快照、精确提交、证据路径与边界。始终区分：**原始源数据 → 只读配置投影 → 既有消费者接入 → 单独的运行验收**。

## 本轮已发布的五个提交

| 提交 | 实际交付 | 范围与未包含内容 |
|---|---|---|
| `514f535f5260bc96961990191a3b77f32e1d45cc` | [本地 map105 官方 Mono headless smoke](../../mobile-map-policy/local-map105-headless-smoke.json) | **仅一次**，04:02:28–04:02:30 UTC、两帧、退出码 0；不覆盖随后新增 probe。 |
| `a846dbbfeda8b8341e40c87261c1dfe781411961` | [V17 服务端整合](../2026-10-26/resumed-server/parent-integration.json)：冻结 crafting V1 常量消费、ordinary Item capability 提前拒绝、既有 GS116/722 L1 参数改为静态原文读取 | crafting 仍是原 V1 的 100/2/3000；不能据此热改历史成本/时长。Ordinary 不把另一已准入物品错发为固定武器；MobileV2 仍是独立适配器。未新增技能/物品准入。 |
| `cbcdd6bb63088a68840b0c44238caf9db23cdeea` | [map105 navigation/ground diagnostic cursor](../../mobile-map-policy/LOCAL-MAP105-NAVIGATION-PROBE.md) | **18 项纯检查 + 完整源码客户端编译**；只是诊断标记，不是玩家/actor。该改动未再运行引擎，鼠标/UI/执行中清理尚未验收。 |
| `671095c237d3900e72f8492c72eea820072a112a` | [V18 服务端整合](../2026-10-26/pinned-damage-server/parent-integration.json)：medicine 单次 index 快照、ordinary chain/cash precheck、Meihua/Indra/Wuying 既有参数静态读取 | 五个参数来源 2374/51/42/188/189；190/191/2377 仅 family byte seals。Index 快照不是文件系统原子快照或即时撤销；任务修正提前对齐现有存储约束，不执行奖励/存档。 |
| `a09d50d3fa5269a6555d15861471a16699a0139f` | [V19 最终组合](../2026-10-26/combined-configured-reach/parent-integration.json)：Bawang107/Liuhe110 L1 静态读取、ordinary 261–263 变量阶段预检、三处 item deployment bounded reads、导航采样半径契约、NEW configured click reach | 两条新技能配置观察不授予施法或眩晕实现；变量投影不修复/重置状态。读取预算不保证同长度原位改写原子性。`SampleSpawnPoints` 当前无 shipping caller，是 API 契约修正，不冒称已观察到玩家缺陷。 |

普通任务的新 Item → chain → cash → variable prechecks 已按依赖顺序整合；既有错误优先级与 MobileV2 独立路径的边界见各报告。静态技能读取仅替换这些既有私有参数入口：原字节/主表/helper 身份、原记录验证与缓存所有权保留；这些入口不再依赖 native Lua，但**不意味着全服务端或所有 legacy/aggregate 路径已无 Lua**，也不意味着所有旧错误情形完全相同。

## 当前组合的构建与配置证据

| 证据 | 当前记录 |
|---|---|
| 实际 Host | **689 PDB source documents / 0 mismatch；0 warnings / 0 errors**；DLL SHA256 `a4f67c6c67e57276555acd9f4f7a24b409dab357aedd6c70314f41cf723ff952`。 |
| 实际 Shared | **174 PDB source documents / 0 mismatch**；DLL SHA256 `baadea8c86a0b6d8eb21be23d95f6dd6ff7cabbc09f1460741a343f2f6b674f6`。 |
| V19 配置 preflight | **98 行；107 source / 43 resource / 29 runtime-source pins；26 runtime-cost rows 不变**。旧 V18 的 **95 条非 checkpoint 行按顺序逐字节保留**，不是声称旧输出完整文件或连续前缀相同。新观察为107/110。 |
| 最终完整客户端组合 | **1,112 源文件；1,115 physical + 2,105 Godot-generated PDB documents；0 mismatch；0 warnings / 0 errors**。包含已发布 QA probe，不是旧客户端 DLL 替代。 |
| 配置点击范围纯检查 | **52 项**，引用上述实际 Host，实际运行副本与输入程序集一致；**0 cast / 0 network / 0 engine / 0 save**。验证客户端仅加 friend metadata，**不是分发二进制**。 |

V19 [JSONL](../2026-10-26/combined-configured-reach/preflight.v19.jsonl) SHA256：`4e2e66e15c853a81b6d8c4bf8ea1f549c798cf9c0dce216847749f428fae4e00`。客户端与纯检查见[最终组合结果](../2026-10-26/combined-configured-reach/client-final/RESULT.json)。当前客户端记录 `NuGetAudit=true`、NU1900 为 0；**不是完整依赖安全审计结论，也不是 CI 或发布部署证明**。历史 51/29 项 approach fixture 包含三次 C# proxy cast/RNG，仍是各自历史证据，不能混写为本轮 52 项 no-cast 检查。

### 窄范围 V2 的明确兼容性要求

[Configured click reach](../../NEW-COMBAT-TEST-CONFIGURED-CLICK-REACH.md)仅在显式有效最小范围 **<0.5** 时发非空 hint 与 Reply **V2**；**须同批更新客户端/服务端**，旧严格客户端会拒绝。默认及有效最小范围 ≥0.5 仍为 **V1 / omitted-null**，原 wire bytes、0.35/0.45 路径规则保持。Hint 只是保守规划提示，不能授予 cast；真正施法仍由服务端复核技能、距离、导航、成本、所有权及 receipts。没有新 opcode、存档字段或迁移；窄范围不足安全间距时明确拒绝自动接近，不扩大服务端范围。

### map105 smoke 与后续 probe 必须分开

一次已发布 smoke 使用官方 **Godot 4.6.3 Mono**，真实加载隔离场景并创建地图/material/mesh；记录 **1,315 draws、113 textures、576 native polygons**，复用117个已核验资源路径。它只有两帧/两秒的 headless 观察，**不是 GPU 像素、完整原版物理、角色移动、网络或持续运行验收**。后来加入的诊断 cursor 只有18项纯 helper 检查及编译，最终组合也仅重新编译；**没有第二次引擎运行，不把旧 smoke 延伸到 probe 输入/UI/生命周期**。Main、autoload、online 25/8 admission 与 offline9 策略未因此扩张。

## 五路仍开放：源覆盖、权威缺口与下一步

- **技能**：2,895 master rows；29,946/29,985 indexed row-levels、24,191/24,210 unique script-levels 可读。39/19 不支持等级、41 empty-script rows、19 missing-exact-path rows、5 unknown maxima 的分母边界保留；不是可施放技能数。新静态入口不解除缺失文件/曲线/magic-shape 的原始证据要求。
- **NPC**：4,952 源模板行及现有 NEW policies 不等于原始自然 AI；actor/holder 生命周期、当前状态、manager winner 与 common-loop 权威缺口未解除。NEW approach / click hint 不是原版速度、朝向或 walking animation。
- **任务**：1,272 main rows，1,268 finish projections、4 blocked。924/949 仍缺7001/7002；1007/1009 仍缺原版 `Plate` registration/initialization。默认特定 StarterStory 原始 cohort 261/262/263 **不是全游戏只有三个任务**。新 prechecks 没有恢复原始 role-create/save/load 默认值或 Item 消耗事务。
- **物品**：38,339 canonical descriptors；18,021 partial restriction views / 20,318 unsupported；30,216 native initial-write declarations 的原分母保留。重复 winner、final family construction、actor-domain、callback/transaction 权威仍缺，不能扩大 native equip/use/grant。
- **地图**：原29-scene batch 为 **24 narrow declared byte-closed + 5 partial**，不是全部189个 client records。1/5/29/107/134 的 false gates 与 **691 个 GS↔client 物理关联未知**保持；不得用名称、ID或文件名替代原始 registry/loader/physical binding。

**持续工作而非交付即停：**当前继续检查导航 bounded-read 候选及2336/2337静态参数候选；二者在本截面**尚未合入/发布**，不计为完成项。后续继续五路寻找可验证的小范围消费者接入与原始证据，先验证再整合，不能把暂时无新结果当作停止条件。低磁盘余量下优先薄层、有界读取与复用已核验输入，不为总览生成大副本。真实缺失权威仍保持 fail-closed；不伪造关联、源文件、原始状态或默认值。

## 历史快照（保留原文，不代表当前状态）

下列原文读取自 `a09d50d3fa5269a6555d15861471a16699a0139f` 下尚未刷新的总览，其自报证据截面为 `66289f1` / 2026-10-26 01:10:13 UTC。旧的“未运行 smoke”、V16、client warning 与“无待发布 packet”只描述当时状态；**当前状态以上述新摘要及 JSON 当前字段为准**。历史组件说明不因最终整合而自动变成重新运行过的测试。

<details>
<summary>展开此前正式总览原文</summary>

# Five-lane configuration checkpoint — refreshed 26 October 2026

**Verified published baseline: `66289f1490b907e33a863dd822bc030a01f2f364`.** All five workstreams remain open. This updates the existing 25 October ledger; it is not a project-completion percentage.

**Publication/source reconciliation:** 2026-10-26T01:10:13Z. The published NPC approach receipt and final parent evidence are now reconciled with the earlier ledger; earlier source observations retain their timestamps. This documentation refresh performed no build, test, service, engine run or fresh broad source audit. Exact commits, evidence paths and boundaries are in the [machine-readable ledger](checkpoint.json).

## Separate data coverage from admission

The four stages are **imported source bytes → authenticated source-only projection → an existing consumer bound to configuration → separately accepted runtime behavior**. A read-only view does not restore gameplay.

| Lane | Source coverage | Existing consumers and remaining boundary |
|---|---|---|
| **Skills** | 2,895 master rows; 29,946 readable of 29,985 indexed row-levels; 24,191 readable of 24,210 unique script-levels. Remaining: 39 / 19 unsupported respectively, 41 empty-script rows, 19 missing exact paths and 5 unknown maxima. | Existing root/child providers and ordinary 1 / 2 / 3 / 6 L1 rows remain source-backed; recent bindings are below. Runtime cost configuration remains 26 rows. Readability is not cast, learning, higher-level or effect admission. |
| **NPC / monster** | 4,952 physical template rows; immutable seed, selector/caller and script-initial-hash projections. | Existing `SourceWorldPopulation` and `SourceFixedRootLease` serve bounded **NEW** stationary/display profiles and gated source fields. Recent source-only APIs add no natural AI, current actor state or template-winner authority. NPC 701 / L2 binds two existing NEW practice/Root wrappers. The published, default-off fresh-only discrete approach is a separate NEW policy, not natural AI. |
| **Tasks** | 1,272 main rows; 1,268 finish-plan projections / 4 blocked. Prize/progress projections remain source-only. | Original shipping cohort **261 / 262 / 263** consumes authenticated actions, conditions and dialogue; reward and reserves are now bound. Plans are not inventory deletion, awards, progress or completion. Other NEW sidecars are not original-row restoration. |
| **Items** | 38,339 canonical descriptors; 18,021 partial restriction views / 20,318 unsupported. 30,216 native initial-write declarations = 30,132 canonical + 84 native-only; 127 unsupported key declarations remain separate. | Existing canonical readers retained; fixed medicine, three female equipment types and Root stick/spear metadata now consume original operands. Initial writes do not prove final items, script availability, equip/use or grant authority. |
| **Maps** | 189 client records; 29-scene batch. **Published: 24 narrow declared byte-closed + 5 partial**. All 29 original recovered scenes have static audit coverage; no unattempted candidate remains in that batch. **691 GS/client associations remain unknown.** | Existing online carrier 25 / 8, offline 9 and two portal directions retain their admission; the new default-off local 105 test scene is separate. Byte closure is not physical loader binding, navigation, renderer acceptance, whole-scene semantics or activation. |

## Completed existing-consumer bindings

All rows below are published; L1 means only the already supported level. Exact callsites, original authorities and retained gates are in `completedBindings` in the JSON ledger.

| Publication and evidence | Existing consumer | Source-owned operands now consumed |
|---|---|---|
| [V9 · `2b18cc6`](../../skill-configuration/dacheng-passive-v1/parent-integration.v9.json) | Dacheng 30 / L1 passive | `damage_factor_z` **5 / 10 / 20**; fixed receipt, no-stack and no-free-heal rules retained. |
| [V10 · `08fb0a2`](../../skill-configuration/admitted-consumer-bindings-v1/parent-integration.v10.json) | Fuhu practice/replay; Mingjing 2367; missile 38 / 39 | Fuhu **X 70 / Z 90** and probability; Mingjing **five 256** coefficients and probability; root count **2**, Wenshu wait **6**. Fixed 2 / 1 caps remain; child count 1 is a legacy default. |
| [V11 · `569f85b`](../../skill-configuration/yangyan-consumer-v1/parent-integration.v11.json) | Yangyan 2458 / L1 | **Five 360** coefficients and probability through independent original pins and exact eight-record validation. |
| [V12 · `62e3c6a`](../../skill-configuration/lieyang-consumer-v1/parent-integration.v12.json) | Lieyang 1056 / 1069 / L1 and replay | **X 100 / 120** and probability vectors; companion witnesses do not activate new effects. |
| [V13 · `f80d6f0`](../../skill-configuration/daxumi-consumer-v1/parent-integration.v13.json) | Daxumi 41 / L1 missile path | Damage/amplifier probability vectors and both amplifier trace fields, sharing the original-sealed row/parameter cache. |
| [V15 · `e476c5a`](../../skill-configuration/gs35-legacy-live-v1/parent-integration.v15.json) | GS35 / L1 existing legacy **live-only** Cast/Tick operands | Original **X 95**, damage probability and fetter **25** through independent pins and exact six-record validation. Loaded-only cache bridging fixes pre-existing service instances; persistence replay remains its fixed receipt witness. |
| [V14 · `13c5481f`](../../npc701-configuration/parent-integration.v14.json) | NPC skill 701 / L2 practice and Root wrappers | Original **X 100** and helper-default probability **0 / 0 / 0 / 100 / 100** from independently pinned originals; same two NEW wrappers, not natural AI or new level admission. |
| [`81df9e7`](../../verification/task-medicine-consumer-bindings-20261025/parent-integrity.json) | Starter reward construction and capacity | Immutable original weapon descriptor, tuple **0 / 0 / 10015**, physical row **988**; no new reward key. |
| [`7038582`](../../verification/reserve-female-consumer-bindings-20261025/parent-integrity.json) | Starter accept/finish reserve checks | Original cells 9 / 10 for tasks **261–263**; exact **3;50** guards remain before parsing; other modes/defaults unchanged. |
| [`81df9e7`](../../verification/task-medicine-consumer-bindings-20261025/parent-integrity.json) | Fixed MP, HP and Root medicine readers | Exactly three Lazies use canonical original `usable.txt`; HP **1 / 0 / 42**, MP **1 / 0 / 45** definitions retained. |
| [`7038582`](../../verification/reserve-female-consumer-bindings-20261025/parent-integrity.json) | Female equipment `Resolve` | Original weight/construction for **1012 / 1014 / 1004** only; unknown types reject before source access. Raw `短笛 ` retains its trailing space; protocol labels are unchanged. |
| [`abda073`](../../verification/root-weapon-metadata-binding-20261025/parent-integrity.json) | Root stick/spear metadata | Original **Name / Weight / RequiredLevel**, rows **68 / 154**, types **1009 / 1006**; source access follows all pre-grant/collision checks and precedes seed creation. |

No row expands cast, child, level, effect, inventory or grant admission. Original-source operands remain separate from NEW cost-profile inputs; helper defaults are not relabeled authored literals.

**Dependency changes matter.** Dacheng and the new Mingjing consumer use static originals instead of native Lua load/query; separate legacy APIs remain. Fixed medicine relocates loose-file failures to canonical-source failures, without fallback or changes to direct `Load(path)` / NEW paths. Female known types gain a canonical dependency. Root metadata may fail after existing checks but before seed allocation. Yangyan/Lieyang first-use parsing precedes RNG; Daxumi reuses its already loaded cache. NPC 701 / L2 retains invalid-HP errors before source access; valid HP now validates originals before the hit draw, even on a would-miss path, and caches failures without fallback. Successful operand parity does not mean every historical operational failure is identical.

## Later published consumer work across all five lanes

These are actual existing-consumer changes, not more source-only catalog views. **NEW temporary policies are not original-game recovery.** Omitted/null defaults and successful baseline outputs are preserved where recorded; intentional rejection/error changes remain explicit.

| Published change | Existing consumer and scope | Acceptance boundary |
|---|---|---|
| [`d691463`](../../verification/new-three-lane-configuration-20261025/parent-integrity.json) | Medicine capacity agrees between UI and Stage; optional NEW retaliation uses one rule at four live/replay sites; task override entry fails closed. | No new grant/task/AI admission; null policy keeps old JSON/hash. |
| [`e476c5a` · V15](../../skill-configuration/gs35-legacy-live-v1/parent-integration.v15.json) | GS35 live-only original operands and successful-cache bridge; empty/whole-only paths retain their dependency boundary. | Live field access does not perform source IO. Local preparation/constructor atomicity excludes outer server checkpoints. Replay and ResolvePrimary remain unchanged witnesses/APIs; recorded zero-cast preparation/cache checks are not a Cast/Tick gameplay run. |
| [`0a964ff`](../../mobile-map-policy/CARRIER-BUNDLE-CONSUMPTION.md) | Real client carrier consumes a shared map/three-sidecar identity contract; complete client project compiled. | Existing 25/8 and offline 9 only; no recovered GS pairing or GPU acceptance. |
| [`073d342`](../../mobile-map-policy/MAP-LOADER-PREPARATION.md) | MapLoader prepares CPU identity, sidecars, ground and navigation before its own retirement. | Caller retirement remains; later texture/mesh errors are not transactional. |
| [`f6e4c2c`](../../verification/new-followup-configuration-20261025/parent-integrity.json) | Medicine request-to-descriptor binding and duplicate fields; bounded task read; narrowing-only NEW target range; MobileV2 terminal Int32 upper bound. | Replay first; defaults unchanged; no new task variable, source admission, original integer semantics or global reload atomicity. |
| [`fde9a59`](../../verification/config-read-guards-20261025/parent-integrity.json) | Medicine single-handle bounded reads, including original usable comparison; rules entry rejects duplicates after the original Deserialize. | Policy hash/error precedence documented; no full filesystem snapshot or global serializer change. |
| [`99f4a25` · V16](../../configuration-startup-preflight/weapon-source-length-v16/parent-integration.v16.json) | Existing weapon reader captures Length once; one existing reviewed source pin refreshed. | No new catalog/grant capability; 84 / 43 / 29 pins and every V15 result line retained. |
| [`27b3a6c`](../../mobile-map-policy/LOCAL-MAP105-TEST-CARRIER.md) | Independent default-off local map105 geometry scene; 117 payloads and 12 CPU checks recorded. | Explicit opt-in only; no network, save, player/NPC/story creation or online admission. Engine/GPU smoke remains unperformed. |
| [`66289f1`](../../verification/npc-discrete-approach-20261026/parent-integrity.json) | Default-off, fresh-only NEW discrete approach through the existing timer, owner proposal, nav policy and persisted replay. | Old null JSON/hash and fixed spawn retained; no old-save migration. Actual Host passed 51 no-cast checks and 29 legal C# proxy checks including three casts/RNG; not original AI, animation or network/engine acceptance. |

**NEW approach boundaries:** opt-in is only for a genuinely fresh empty isolated
world; the creation marker binds the whole rules hash. An old unmarked world,
even empty, cannot opt in, and a marked world cannot silently change/disable its
bound rules. The default budget is **16 moves per epoch** (configurable 1–32),
shared across targets; the hard cap is **64 moves across the owner's retained
history**. Reset does not change Epoch or restore its budget. Travel starts a new
Epoch but retains the history cap; no history is automatically trimmed.

Movement merges with command/respawn/upgrade history by receipt cursor and strict
TestRevision. Replay checks the selected policy, generation, from/to and final
Position, not merely whether a saved point is walkable. Server-observed owner
position is an observation input, not cryptographic historical authenticity.
Definite **BeforeReplace** failure leaves live/disk state unchanged; uncertain
post-replace failure latches **global recovery**, blocking stale retries/checkpoints
until reload. The private attempt throttle is separate from persisted atomicity:
eligible no-segment attempts may clone once per interval but never save or grow
history. Approach itself neither attacks nor draws RNG; shared validation can
replay already committed C# casts. The unchanged client **snaps positions**; no
walking animation, heading or original movement speed is established.

The independent local 105 carrier does not alter the normal Main scene or autoloads. It verifies exact payload lengths/hashes, native navigation and a source-ground query, not full Unity physics or a render-ready world. **A trusted matching official Godot Mono runtime is not provisioned; installed standard Godot is not a substitute for the C# runtime.** Real scene launch, missing-opt-in refusal, load/unload and engine acceptance remain to be done. The trusted Mono engine has not been downloaded or run; the map engine smoke remains unperformed.

## Remaining original authority gaps

- **Task:** the earlier no-candidate finding concerned further original shipping operands after reward/reserves; NEW loader and preflight safety fixes are now published below. Remaining inspected literals protect capability, persisted layout or ownership. Tasks **924 / 949** need conditions **7001 / 7002**; **1007 / 1009** need original `Plate` registration/initialization. Fresh task state requires the matching gateway/database role-create/save-record builder, authoritative defaults and complete post-load/login setter coverage—not inferred zeros. None of the **893** source Item conditions matches the currently admitted tuples. See [database producer boundary](../../source-task-db-producer-boundary/README.md), [finish-plan boundary](../../source-task-finish-consumption/README.md), [Item opt-in boundary](../../source-task-item-accept-optin/README.md).
- **NPC:** need current actor/holder identity, lifetime, common-loop invocation, upstream validity and manager selection before connecting immutable seeds to natural AI. Caller operand `+0xf18` is not table AI processing interval `+0xf14`; do not substitute them or convert frame seeds into the NEW millisecond policy. See [caller evidence](../../source-monster-skill-caller/README.md), [script initial-hash boundary](../../source-monster-script-initial-hash/README.md).
- **Skill:** missing files and unsupported curve/magic shapes need authentic inputs or original semantics, not path normalization or zero fill. GS35 / L1 independent original ownership and the **existing live-only** binding are now published at V15, including a loaded-only cross-instance cache bridge. Persistence replay remains the fixed receipt witness, not newly source-bound replay. The [earlier engineering note](../../skill-configuration/gs35-legacy-qa-binding-boundary.md) is historical; [V15](../../skill-configuration/gs35-legacy-live-v1/parent-integration.v15.json) is the current implementation authority.
- **Item:** need final family construction, duplicate winner, actor-domain and callback/transaction authority before broader native equip/use/grant work. Do not silently invalidate accepted saves/loadouts. See [restriction denominator](../../item-configuration/native-restrictions/GANG_TOKEN_ADAPTER.md), [initial writes](../../item-configuration/native-base-scalar-initial-write/README.md), [native admission](../../item-configuration/native-admission/REPORT.md).
- **Map:** partial maps **1 / 5 / 29 / 107 / 134** keep false gates for unsupported materials, unresolved texture dependencies or inactive authored Tilemap references. The **691** unknown associations need the original protocol-44 `InstGUID.MAPID` producer/source registry or a proven GS-to-mobile conversion table. Original `resource.bytes`, loader schema/package and physical asset binding remain separate requirements. IDs, names and basenames cannot substitute. See [identity chain](../../map-source-linkage/README.md), [loader boundary](../../map-source-linkage/ADDRESSABLE-REGISTRY.md).

## Original map batch and recorded integrity

Final map evidence is [map 12 at `f6855e91`](../../map-source-linkage/MAP12-STATIC-ORIGINAL-ONLY-ASSET.md): **24 narrow declared exported-byte-closed + 5 partial** across the original **29 recovered scenes**. There is no unattempted candidate left in this batch. This is **not all 189 client maps**, and the **691 physical GS/client pairings remain unknown**.

[Map 14](../../map-source-linkage/MAP14-STATIC-EMPTY-TILEMAP.md) preserves an exact empty inactive Tilemap. Map 12 retains one original-only inactive Sprite/texture asset chain without inventing a converted payload (frozen source report SHA-256 `6db83da8d3686e16498386ae76d76db32805b67fb5f5acf2162542f09ee41f4a`). Neither proves future inactivity, whole-scene semantics, physical loader binding, rendering readiness or runtime activation. Partial maps **1 / 5 / 29 / 107 / 134** and all their unresolved gates remain unchanged.

Two exact pending-texture GUID queries against the repository default branch returned empty. This is a reported bounded index observation, not independently reverified source evidence. Index coverage and version are unknown: this is **not** global absence or pinned-commit proof and contributes nothing to verified byte coverage. Map 5 GUID `11ac7136f35c7454db0d726ddd4a38c8` and map 107 GUID `779b09663d62cdd4abe18005d5b5085c` remain unresolved; both material gates stay false.

NPC 701 / L2 remains complete as two existing wrappers, not natural AI. GS35 live-only is also complete as described above; **fixed-receipt persistence replay is not upgraded to original source-bound replay**.

## Latest recorded integrity and still-open acceptance

The published NPC approach parent at `66289f1` records actual Host build **0 warnings / 0 errors**, **689 PDB source documents / 0 mismatches**. Host DLL: `410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b`; PDB: `7c6caca9870729bf2fb364edb6ed9eb7075a914026c5004a568c47b0ca64f23c`. The unchanged default V16 preflight has **89 lines**, SHA-256 `6ed68f8272383c6bc56206c6aa068fdaf595dc99f375983b6eef0ca3b5f74e4f`; **all lines are byte-identical to published V16 and corrected V15**. It retains **84 source / 43 resource / 29 runtime-source** pins and the same **26** runtime cost rows. Default preflight parity does not itself exercise the enabled approach policy.

Separate bounded runs against that **actual Host** passed the frozen **51-check no-cast fixture** and **29-check legal generic C# proxy fixture**. The latter is one scenario: movement → three existing skill 2107 casts with deterministic C# RNG → legitimate death/respawn → later movement at the same timestamp/receipt cursor → full replay and exact cold-reload fingerprint. It is not no-cast evidence or original skill recovery. The **17 pure policy checks**, including 289 navigation vectors, remain earlier component evidence and were not rerun against the final Host. See [the actual-Host result](../../verification/npc-discrete-approach-20261026/actual-host/RESULT.json). These are bounded temporary-save checks, not network, engine, original AI or complete runtime acceptance.

The complete client project also compiled, most recently with the local 105 carrier: **0 errors / 1 NU1900 warning**. That warning concerns unavailable vulnerability metadata; this is **not a completed dependency security audit**. The recorded **117 payload checks / 12 CPU checks** do not establish engine, GPU, full-scene physics, screenshot parity or runtime readiness. See [client evidence](../../mobile-map-policy/local-map105-test-evidence.json).

Historical component-only prose remains historical. Matching parent reports and verified receipts establish later compile/PDB completion and the separately recorded actual-Host focused runs; they do not turn every old component check into an actual-Host test. AssemblyRef names/versions do not prove referenced DLL byte equality. This documentation refresh executed no tests or services. The recorded C# proxy scenario does not establish original GS/Lua, natural AI, networking, engine/rendering, animation or broad regression acceptance.

**The project remains open across all five lanes.** The published changes above should not be repeated as pending implementations; remaining authority gaps and engine/gameplay acceptance must stay explicit. Update publication status and acceptance evidence together without widening admission or guessing missing original facts.


</details>
