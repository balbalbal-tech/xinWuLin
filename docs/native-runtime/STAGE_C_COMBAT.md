# Historical rebuilt attack11017, monster1087 and quest1202 fixture

## Authority correction — 2026-10-03

**Quest status: `REBUILT_PENDING_GS_AUDIT`.** This is a historical reconstruction using worlddb client metadata plus explicitly NEW combat-host policies. It is not recovery of the original GS combat/quest implementation. The user's current requirement is “不要依赖worlddb.bin”, including its exported JSON/CSV as server authority. The current implementation remains preserved for reference; this document does not authorize new execution, expansion or deployment of that data-driven path.

In particular, client quest1202, target1087, spawn IDs, Exp200, spell11017 and its table timing cannot establish GS identity or behavior by themselves. The GS reachable entry, task variables, kill-event routing, delivery conditions, reward and durable state must be audited independently. Client Lua literal extraction is not GS Lua semantics. See [Stage B correction](STAGE_B_QUESTS.md) and [dependency inventory](WORLDDB_DEPENDENCY_AUDIT.md).

The historical gates are `--unity-runtime --unity-combat`, `--catalog` and optionally `--native-combat-rules PATH`. Without combat, the Stage B fixture remains isolated. Existing demo rules are a separate NEW fixture, not a GS substitute. No runtime behavior, saved state, reward, protocol or configuration changes accompany this documentation correction.

## Client reference data and NEW fixture policy

| Area | Client reference evidence (not GS authority) | Historical implemented boundary |
|---|---|---|
|Basic action|Role1011.actionId5 includes11017; spell weapon mask16/career mask65538; item1001 third-class4|Requires this owned role and equipped original刀; an unarmed attack value does not bypass the source weapon limit|
|Timing|11017 level stages `[0,500,500,0]`, source MP0, cast `goTime1000`|Actual server impact after500ms; action/next-cast lock1000ms; no damage at request acceptance. Native combat ticks must be≤100ms|
|Presentation|Cast `animIdChant=act_d1`, source body suffix `_m1`, hurt SFX `sfx_d_hit\|1`|Server-issued client-spell/action/effect IDs and timestamps in new transport events|
|Selection|Source `SpellSelectType.Enemy=3`, `SpellSelectMode.Sector=2`; cast range1; effect args `[1.5,90,0,0]`|This basic slice validates the singular selected enemy; no invented splash-target expansion. Server requires living target, same map, range≤1 and walkable straight segment, including another check at impact|
|Script|Inert `skills/PuGong1.lua` literal `attack1.X={{1,100},{20,100}}` and full raw source text|Known100% factor validated; no Lua execution or generic effect host claimed|
|Monster|Prototype1087 天阴死卫, model4000/monster_10001, all210 client spawn rows on native map1/client10001|Client XYZ/heading/scale/level, source spawn identities retained; off-nav points quarantined, never projected|
|Timers|201 source respawn-enabled rows,9 disabled; prototype min=max respawn6000ms; deadDisappear24000ms|Both raw timers plus the independent spawn flag are exposed. NEW conflict policy:6s respawn replaces the old corpse; no-respawn corpse remains until24s then disappears|
|Animation|monster `act_290`, `hit_196`, `die_283`; player `k_hit_m1`, `die_m1`|All raw clips have `m_StopTime:1`. NEW default hurt/death holds are1000ms and cannot be configured shorter than the complete clip|
|AI|Prototype references AI448; original host/mapping absent|Explicit NEW retaliation only after being hit, no aggro/patrol/chase/loot or claimed original skill213 mapping|
|Quest1202|Client publisher/verifier13420, kill prototype1087×3, Exp cheque200|Only an actual server-applied killing impact credits the direct final attacker. Quest progress and monster death save atomically; claiming uses the reconstructed quest transaction, once only|

`docs/gs-static-recovery/combat/GS_COMBAT_RECOVERY.md` was read as architecture/formula evidence. Its verified old-GS snippets were not used to establish field-by-field parity for this fixture. They are not a complete compatible host or a mapping between the two ID domains. No80-level GS monster stats, full GS formulas or old-server binary execution were imported.

## Editable NEW numerical configuration

The separate `server/data/native_combat_rules.json` and public `NativeCombatRules` DTO explicitly declare `provenance:NEW_RECONSTRUCTION`. They are not part of the immutable Unity export files:

- Player HP120, monster HP90, retaliation attack3, both defenses0 and hit probabilities100%
- Weapon attack uses worlddb client item1001's external interval20..40 sampled by the **NEW** `source-midpoint` policy (30), plus NEW playerBaseAttack0. Unarmed panel attack10 is NEW;11017 remains unavailable without an allowed source weapon
- NEW damage formula `max(0, attack-defense)` and integer percentage hit roll. No critical, element, absorption, level stat formula or unproven source learning fee
- NEW retaliation impact500ms, lock1000ms, start-to-start cooldown1500ms. The extra500ms gives a controllable window after a full1000ms player hurt animation instead of permanent retaliation lock
- NEW player basic cooldown is independently configurable with `newPlayerBasicCooldownMs` (default1000ms, bounded0–30000ms). The source11017 stages support the separate 1000ms action lock; they do not establish a recovered native cooldown category. Both gates must expire. While the action is playing, the host returns `action_locked`; if only the configured deadline remains, it returns `cooldown`. The deadline remains visible through the existing player/skill readiness fields and persists across restart. This is a NEW per-spell policy, not original `CoolDownMgr` type/category behavior.
- NEW priority `death-hurt-cast-idle`: lethal hit overrides other actions; hurt interrupts pending retaliation/cast and completes its full hold before another cast. Player due impacts are processed by scheduled impact time then stable actor ID. A second impact cannot damage an already dead generation
- NEW revive policy restores the client-table role birth after the complete death hold and increments the player's life generation. No invented payment or free-learning claim
- Configuration is startup-validated with bounded integers, probabilities, exact implemented policy names and minimum full-clip locks. Lowering configured maximum HP caps existing health; increasing it does not heal existing damaged lives

The NEW AI does not implement the original unresolved AI448 or infer original behavior from `isOutCombatRevive`, combat/patrol/sense fields, or absent monster skill mappings. Here, partial damage persists through disconnect/restart; logout cancels pending casts/retaliation targeting that player. Those choices are explicit host policy.

## Fixture server validation, persistence and event delivery

`CastRequest.TargetGeneration` is mandatory for native casts. Target generation, living state, map, range, line of sight and the caster's owned weapon are checked at acceptance and again at impact. Client damage, timing, caster-ID and kill-count fields have no authority. A cast reply only acknowledges scheduling; the later hit/miss/cancelled event describes its actual result.

Each client-listed monster spawn keeps a stable identity and a durable life generation. Death, scheduled respawn, corpse expiry, HP and native quest progress are persisted; respawn advances generation. Non-respawn deaths remain dead across restart. In-flight cast execution is not resumed after restart or logout. Cooldowns remain durable, so reconnecting cannot manufacture extra attacks. After a save has entered combat mode, reopening it without `--unity-combat` is rejected, preventing the older1HP noncombat sentinel from overwriting real character health. StageB fixtures need their own save directory. Hurt/death deadlines also persist, preventing a reconnect from skipping the complete death animation.

Killing impact writes the monster state and player's reconstructed1202 progress in one atomic save; failure rolls both back and does not emit a successful hit/death. Quest claims remain the same checked-long transaction as StageB. Native kills award no fabricated gold, loot or direct XP. Only the adopted client quest reward adds200 to the native Exp cheque balance (70+200=270 after1201+1202); no demo30XP level curve is applied.

Protocol additions:

- `WorldSnapshot.NativeCombat`: explicit host provenance, ruleset, source spawn/respawn counts, quarantined IDs, source timing/range and NEW AI/corpse policy
- `MonsterState`: source spawn/prototype/map/model/heading/scale, generation, source respawn flag and both client-declared timers, action identity/deadline
- `PlayerState.NativeGeneration`, `ActionUntilUnixMs` and existing action fields
- `WorldSnapshot.NativeCombatEvents`: bounded32 recent events, sorted unique sequences; kinds `cast/hit/hurt/death/respawn/miss/cancelled`, actor/target kinds+IDs+generations, source spell ID, times, client animation/SFX and actual damage. Events remain until action end+2seconds; clients deduplicate sequence and reject old-life events. Snapshot state remains authoritative if a client misses an event

The legacy `GameRules` DTO is retained for transport/map compatibility. In this historical fixture the server-issued `PlayerState`/`SkillState`, `NativeCombat` and combat events determine the observed session state, with numerical defaults from NEW configuration. “Authoritative” in this transport sense does not mean the values or rules have verified GS provenance.

Monsters are nearest-first bounded to fit the real u16 frame budget; full source counts and quarantines remain visible in diagnostics. This is not a claim that every210 spawn fits every snapshot or that all models have been visually accepted by the client.

## Historical verification scope (before the authority correction)

`tests/NativeCombat` starts real TCP servers and clients. It checks source500/1000ms timing, no instant damage, actor/target generations, exact raw spawn positions, off-nav quarantine, source weapon restrictions, forged damage/time inputs, range, missing/neutral/other-player targets, same-map authority, client animation/SFX IDs, full hurt priority, configurable hit/defense/basic cooldown, death/revive, restart/relogin, client-declared6000ms respawn, client-declared24000ms non-respawn corpse life, actual server1087 kills, one-time1202 reward, and concurrent last-hit ownership.

The1-unit-range wall regression uses an **explicit temporary thin-wall native-schema geometry fixture** with original spawn rows and the real server/TCP path. No opposite-side wall witness was found around the shipped1087 spawns at that very short cast range. This fixture tests line-of-sight authority; it is not represented as original scene geometry, and no production nav file is modified.

The24s corpse test waits on real time. Long waits avoid repeatedly rescanning every buffered snapshot in the general test helper, which otherwise creates quadratic deserialization work; no timer, fake TCP reply or gameplay result is injected.

Recorded prior-checkpoint counts: **native combat6/6 scenarios,520 assertions; native A/B5/5 scenarios,738 assertions; existing demo29/29 scenarios,2,409 assertions**. Logs are recorded beside this file. For the 2026-11-17 NEW cooldown extension, the complete `tests/NativeCombat` suite passed **7/7 scenarios,591 assertions**, including the configurable 500/1600ms cases and cold-restart persistence. The separate server Debug build passed with0 warnings/errors. Native A/B and demo suites were not rerun for this extension. These counts prove this implementation's TCP behavior, not old-GS parity. Existing demo test assertions are not changed. No new client visual acceptance is claimed by these server tests.

Historical reproduction commands only; do not read them as approval to resume worlddb-driven server work.

```
dotnet run --project tests/NativeCombat -- "$PWD"
dotnet run --project tests/NativeRuntime -- "$PWD"
dotnet run --project tests/ProtocolServerTests -- --skip-timeouts
```
