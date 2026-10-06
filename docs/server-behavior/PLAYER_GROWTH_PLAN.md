# Manual player growth: source rules and provisional policy

This stage adds a usable, opt-in ordinary86→87 advancement to the replacement
server. It is an explicitly mixed contract: the source table and reached Lua
control flow are preserved, while native refresh, state-effect formulas, byte
layout and timer scheduling use named NEW policies. It is not a claim that the
original native `LevelUp` or every level/class is complete.

## The actual advancement

The server reads the authenticated selected actor's real level, ordinary EXP,
known potential and current revisions. It consumes477,764,379 EXP and adds11 to
existing potential exactly once. Level86 becomes87 in both the canonical actor
and combat observation; the next threshold is554,206,680. Surplus EXP remains,
and the operation does not repeat automatically. Existing `ModifyExp` remains a
separate accumulation operation.

Known live/out-of-combat context is required. An upgrade is not a resurrection:
current HP is preserved, including when maximum HP grows. Active combat, downed
state, pending source/death/recovery work, forbidden upgrade, insufficient EXP,
unknown facts and stale revisions refuse before a new operation is reserved.
The first policy preflights PK enmity<=0. The positive-PK source relocation remains
outside this runtime slice rather than being silently skipped after mutation.

The five request fences contain profile, lifecycle, combat, actor and growth
revisions only. Level, EXP, potential, gains, effects, callbacks and timer values
are never supplied by an ordinary network request.

## Preserved source callback

Seven original Lua/config files are pinned to
`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c` under
`server-business/ModernLua/data/player-growth`. The manifest records their exact
Git blobs/SHA256 and the finite derived module. This module exposes only the
reached upgrade and timer entries; it does not load the complete Include graph
or replace missing includes with successful no-ops.

At87, `OnLevelUp` reaches `levelTianMing`: register/continue trigger2024, read
task3510, apply destiny with amount task3510+74, apply poison immunity100, then
call the source `gf_SetTaskByte(1538,1,0)` wrapper and inspect PK enmity. Task3510
is read only here. The computed destiny amount goes to `CastState`; it is not a
task3510 increment. The novice reward callback remains commented out in source.

The verified timer row maps2024 to `creen_capture.lua/OnTimer`. Its active
book-reading function evaluates behavior, equipped book, time and task2499.
When its strict delay gate passes, `GetSubData` is evaluated before the
behavior17 check. Lua numeric0 is true; only nil/false suppress that term.
The successful source branch sets read speed9,999,999 and then task2499 from a
second time read. The verified constant `itempart_book` is11. Trigger count1
alone does not establish a one-second scheduling rule.

## Named NEW rules

The policy `new-manual-player-growth-86-87-v1` records these replaceable decisions:

- `new-declared-base-plus-gains-preserve-hp-v1`: start from the explicitly declared
  immutable base combat profile and add declared maximum-HP, attack, hit, dodge
  and fixed-defense gains. Preserve current HP. These gains are configurable
  inputs, not recovered original class-growth values
- `new-destiny-flat-attack-poison-resistance-v1`: apply the source destiny amount
  as flat additions to the own profile's attack range; persist the poison effect
  and enforce it through an owner-bound typed damage filter. Current live combat
  schedules physical strikes only. A poison-filter test is not full poison-skill
  gameplay, DoT, resistance stacking or original native effect parity
- `new-one-based-little-endian-byte-v1`: byte1 means the low eight bits; the reached
  source call clears that byte of task1538. The native `SetByte` convention is
  unproved, so this interpretation is a declared replacement policy
- `new-online-deferred-one-shot-1000ms-no-replay-v1`: trigger2024 owns a persisted
  handle/deadline and runs once for an authenticated online owner after the
  declared one-second delay. Offline/deferred/interrupted behavior is handled by
  this policy, not inferred from the original trigger count
- `new-utc-unix-seconds-int32-v1`: source time queries use the already declared
  bounded UTC clock. Original epoch, timer units and cross-VM scheduling are not
  thereby recovered

The acceptance fixture declares potential37, task3510=23 and gains
HP+120/attack+12/hit+10/dodge+2/fixed defense+1. It therefore gets potential48
and source destiny amount97. These are explicit test/profile observations and
NEW gains. They are not production initial values or an original balance claim.

## Context and persistence boundaries

Old profiles do not gain default potential, forbid state, tasks, effects or gear.
An explicit stopped import supplies the existing actor's known context and NEW
policy, checks current revisions and commits through the same owned snapshot.
Missing values stay unknown. A save containing growth records requires the
growth runtime on restart; omission cannot reinterpret it as an older profile.

BehaviorStatus, actor-index alias, book/subdata and PK fields are retained
imported NEW context authorities. They are not fresh reads of the original GS
NPC/action/inventory engine. Movement does not turn them into verified native
behavior observations; no native meaning is assigned to status17. Positive book
indices require an owned NEW equipment record tied to character/generation,
identity, index and proven slot11. This is separate from a complete general
equipment/book-use workflow. Empty-book context must be explicit, not guessed.

An upgrade receipt separates reservation, arithmetic/refresh and source dispatch.
The actor, EXP, potential, HP/profile and receipt share one snapshot. A durable
source-dispatch reservation is a replay boundary: an interrupted source prefix
is retained and blocked, even if a crash may have preceded its first instruction.
The server does not blindly repeat potential grants, buffs or task writes.
Successful `OnLevelUp` completion is distinct from the later timer outcome.

The source module, policy, context, effects, timer and receipt all need explicit
version/migration handling before expanding or replacing this profile. Full
original refresh, all growth levels/classes, potential allocation, book progression,
PK relocation, complete status/damage systems and original map/UI parity remain
in the replacement backlog. Final executed validation is recorded separately.
