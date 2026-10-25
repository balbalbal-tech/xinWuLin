# GS35 legacy QA: original source exists; consumer binding remains deferred

Date: 2026-10-25. Reviewed checkpoint: `23cb8015b87bb3818b5472ecee71790be452d05e`.

**Decision:** do not implement a live-only split or validation refactor in this round. The original GS35 data is available and authenticated. The unresolved issue is a safe engineering boundary for first-use source failures across legacy live execution and persistence replay—not missing source data or unknown L1 operands. This note does not claim full SKILL configuration closure.

## Exact original authority

Original repository/commit: `balbalbal-tech/gs` at `5988037fa7f800370581c30c23d3b12a37655a9c`. Existing local bytes were rehashed during the read-only review.

| Original input | Bytes | SHA256 | Git blob |
|---|---:|---|---|
| `script/skill/少林武僧/罗汉拳.lua` | 1,319 | `43cf934188f3603fe8d9838f789fdb1d48466772c3b33ac7d168eda96c1ed734` | `89b36bfea8d85595879d0c98f68e0df9b5d726eb` |
| `settings/skill/skills.txt` | 470,245 | `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5` | `965d2b04a914b5aa486dfa7ddb920beb4487b56d` |
| `script/skill/skillfunctions.lua` | 7,016 | `1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818` | `2df0ce373692db6a3e2b807351070e50c304bce7` |

The script bytes currently exist at `config/runtime-skill-sources/gas/35.lua`. Independent original master/helper copies already exist under `server-business/Online/CombatSkills/Resources/native/`. Master physical row 35 has 61 cells, SHA256 `511932b598df73cbe062a26b31a39919cfe1057d0421c6f131e41bb28359cea6`, ID35, MaxLevel7, Type1 and Series7. Its script path matches the original above.

A future independent owner should seal an independently deployed copy of the original script plus the original master/helper. It must not obtain operands through `LuohanSource.Row` / `ConfiguredRootStageScalars` / `RuntimeSkillCostSource.ReadConfiguredSourceLevel`, whose ownership includes runtime cost-profile selection. `teacher/luohan35.source.base64` is not this damage script.

### Complete L1 script records

Static inspection of the literal script and `SourceSkillLiteralReader` gives these six records, in category/ordinal order. This review did **not** execute the reader or Lua; executable parser confirmation remains a future configuration-only check.

| Category | Index | Exact value |
|---|---:|---|
| `SKILL_LEVEL_BASE_ATTRIB` | 1 | `skill_burst_time,12` |
| `SKILL_LEVEL_BASE_ATTRIB` | 2 | `skill_effect_persist_time,2` |
| `SKILL_LEVEL_BASE_ATTRIB` | 3 | `skill_nextskill_wait_time,9` |
| `SKILL_LEVEL_MISSLE_ATTRIB` | 1 | `skill_missle_num,1` |
| `SKILL_MAGIC_DAMAGE_ATTRIB` | 1 | `damage_life,0,0,0,0,0,0,0,95,0,0,0,20,0,100,100` |
| `SKILL_MAGIC_STATE_ATTRIB` | 1 | `state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,25` |

`SKILL_LEVEL_COST_ATTRIB` and `SKILL_MAGIC_IMME_ATTRIB` are empty. Damage X95/PB20/PX100 and fetter Z1/PX25 are authored curves; absent factors follow the pinned helper's defaults, including PD100. Master default gas1 is separate from the script. No record authorizes additional levels, stages, missiles, states, native timing or cost behavior.

## Observed loading and mutation boundaries

Paths below are relative to `server-business/Online/`.

| Callsite | Existing behavior and consequence |
|---|---|
| `ActiveSkills/ActiveSkillService.cs:22–30` | Constructor checks the explicit seed when the world is absent, then assigns `ActiveSkillWorld` and calls `save()` **before** `Validate(state)`. A new loader after that save can fail after mutation/persistence; moving it earlier changes failure precedence and can add a dependency to the shared ordinary/whole service. |
| `BusinessStore.cs:164,212,307` | Store opening invokes `Validate`; its active-skill branch calls `ActiveSkillService.Validate`. Every save also invokes validation before writing the replacement. These paths precede or bypass service construction, so constructor-only preload does not cover replay. |
| `ActiveSkills/ActiveSkillService.Persistence.cs:43–57,104–141` | The read-only validator checks cast schema, calls `ValidateCastSchedule`, and then continues receipt/event/world checks. Replay uses probability100, `ResolvePrimary`, and fetter25 at lines127–130. First loading there is mutation-free locally, but a source failure can replace a later pre-existing schema error. On a save, caller mutation may already have happened. |
| `ActiveSkills/ActiveSkillService.Persistence.cs:146–161` | `PrepareIsolatedQa` has a useful fresh-owner boundary after all existing guards/capacity checks and before line156's first player mutation. But it is also an internal preparation step for whole QA. |
| `ActiveSkills/ActiveSkillService.LuohanWhole.cs:254–261` | `PrepareWholeQa` validates its profile/source, then calls `PrepareIsolatedQa(..., deferCommit:true)` before converting ownership. Adding an unconditional legacy source load to the shared method changes whole-profile dependencies. `deferCommit` must not be repurposed as a mode discriminator. |
| `ActiveSkills/ActiveSkillService.WholeLifecycle.cs:41–55` | `BeginWholeProposalSession` requires `owner.Whole != null`; it is not an ingress for legacy primary-only ownership. |
| `ActiveSkills/ActiveSkillService.cs:74,118,145–198` | `Cast` checkpoints before its request gates; its arithmetic preflight precedes cast mutation. `Tick` checkpoints first, may expire fetters or process earlier owners, then increments revisions/clears pending state before hit/probability/damage/fetter processing. Loading at a literal expression is therefore too late. |
| `ActiveSkills/ActiveSkillArithmetic.cs:35–46` | `ResolvePrimary` is an existing arithmetic API delegating X95 to `ResolveFactor`; the latter performs the HP/caller-domain guard. Inserting a loader into this wrapper can precede existing invalid-input errors. Leave this API unchanged in the deferred round. |

The actual live literal sites are `ActiveSkillService.cs:185,190,197`; the persistence replay sites are `ActiveSkillService.Persistence.cs:127–130`. Fixed receipt witnesses such as damage49/factor95, the QA profile, gas handling, RNG schedule, clocks, caps and persisted schemas are distinct contracts—not permission to configure them from arbitrary records.

## Future options and required validation

There is **no single existing boundary** that covers fresh admission, loaded-state replay and live execution while also preserving strict old error precedence, shared-profile dependencies and API callers unchanged.

1. **Scoped live-only binding:** retain replay as fixed receipt verification; warm a private immutable original snapshot after successful legacy validation and after fresh-QA guards, before mutation. Shared QA preparation would need an explicit internal separation so whole callers do not inherit the new dependency. This can avoid mid-Tick first-use loading, but deliberately does not close replay operand binding. Not approved for this round.
2. **Full live/replay binding:** authorize either new source-failure precedence within the read-only validator or a separately designed two-phase validation boundary. The latter must not silently duplicate replay work or reorder existing failures. Constructor-only initialization and expression-site lazy loading are not substitutes.

Before either option is accepted, focused validation must cover exact six-record/static-parser equality; wrong source/helper/master rejection; cost-only-variant independence; fresh versus loaded legacy owners; empty/ordinary/whole-only states; shared preparation including deferred commit; source failure before mutation; old invalid-input/schema precedence; and unchanged live/replay receipts and draw order. Configuration-only byte/vector checks can establish source ownership, but cannot alone establish the changed service/checkpoint/replay contract. Any necessary service-level checks require a separately reviewed, bounded validation scope.

**Evidence scope:** read-only source/data inspection and hashing only. No source modifications, service construction, Resolve/Tick/replay execution, RNG, original Lua/GS, gameplay, tests or shared-output writes. GS35 legacy QA consumer binding remains explicitly deferred.
