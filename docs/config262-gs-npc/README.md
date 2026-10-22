# GS NPC lifecycle consumption, bounded 262

## Scope and authority

This candidate is based on validated261, not a claim that261 has been published. Complete server table authority is balbalbal-tech/gs at5988037fa7f800370581c30c23d3b12a37655a9c, settings/npcs.txt,699994 bytes, SHA256914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47. All4952 rows and54 columns remain available through the existing complete catalog, including duplicate names and blank keys. Only an explicitly referenced unique key can resolve. Unity/worlddb is not the gameplay authority. Existing spawn positions retain UNKNOWN original provenance; this change does not label those positions as verified GS spawns.

The complete baseline consumer inventory is CONSUMER_MATRIX_261.json. Reproduce against an unchanged261 source checkout, with report outside that checkout:

    python tools/audit_gs_npc_consumers.py --root /path/to/261 --output docs/config262-gs-npc/CONSUMER_MATRIX_261.json --check

This is a bounded audit of the named production consumers, not proof that all recovered symbols execute. CombatTest parsed fields are distinguished from actual effect consumers. Original AI, scripts, drops, resistances and unsupported formulas are not activated. No original GS executable was run.

262 changes only the existing ordinary stationary basic-attack target uid28732, explicit NEW display adaptation1183/model4058 → unique GS key 无赖. Rabbit rows are offline source evidence only; no rabbit is shown using a human model. City character names, positions, dialogue and visible resources are unchanged. GS level9 is still not newly connected to a level-dependent damage formula. Legacy defense4/3/3 is not silently replaced by nearby GS fields.

## Source duration and units

The source header at one-based column10, zero-based Cells[9], is exactly 重生时间(游戏桢数). Its 无赖 cell is540. Adjacent Cells[10] is NpcResType, containing 无赖, NOT the duration. The parser verifies this header, and tests independently decode the original GBK header and row instead of sharing the production field accessor. An initial implementation off-by-one was caught by source tests with ordinary_gs_lifecycle_source_frames; its failed log is retained as failed evidence and is not counted as acceptance.

Recovered C# FiniteOrdinaryDeath reads0x18c0 (annotated0x5ba2c7), forms the expiry deadline during command9/action5→6, and continues refusing expiry while frame<=deadline. The supported boundary0x5bf215 occurs strictly after deadline. KCoreServerShell.DefaultFramesPerSecond is18 (annotated original0x4b000c). Thus540 accepted core frames is nominally30 seconds from action5→6, not from the lethal hit, and not540 seconds. This round verifies the source header and recovered C# consumption chain with its address annotations. It does NOT claim a fresh disassembly or machine-code verification. Actual wall scheduling can differ. Full original respawn reset/AI/scripts remain unsupported; the existing NEW Host replacement retires83 and creates82 only after the source expiry boundary.

## Explicit deployment adaptation

Adventure/Resources/ordinary-gs-lifecycle-v1.json defaults enabled=false. Both the existing GS health-v2 ordinary basic capability and this lifecycle configuration must be enabled. Select the alias matching the configured health multiplier:

- gs-default-x1/x2/x3 uses source frames ×1/1.
- new-fast-third-x1/x2/x3 uses explicit NEW bounded test scaling1/3.

The only admitted numerator is1; denominators are1 or3. Non-integral division, zero, overflow, unknown keys, duplicate aliases, forged identities and unsupported archives fail closed. No raw duration override is accepted. The registry is immutable for the process; there is no hot reload. The digest binds source file/row, health-domain identity, alias, exact scale and effective frames. Every archive must still agree with the complete source and the existing verified display adaptation. Archives never silently become current.

The actual path is full GS row → verified lifecycle registry → captured canonical creature → projected native construction → native0x18c0 → strict expiry guard → replacement carrying the captured descriptor. Legacy v1 and261 health-v2 with no lifecycle retain540. Existing client packets and damage ProfileSha remain unchanged because the server owns time; the client observes death and83/82 replacement rather than predicting a deadline.

## Persistence and downgrade

Only a fresh save file may opt in. The local persistent Mode becomes gs-business-lua55-online-npc-lifecycle-v1, with a mandatory trusted NpcLifecycleDomain. OnlineState.Version remains1. Legacy Mode plus new header and new Mode without header are both rejected. Existing legacy files, including an empty world, are not automatically migrated. Current lifecycle different from the enrolled save requires a fresh directory or a deployment explicitly matching that retained archive; no automatic conversion is performed.

The new basic receipt Policy is new-mobile-basic-gs-npc-lifecycle-v1. It requires the lifecycle header plus the original health-v2 source/domain and unchanged damage/RNG proof. Append admission rejects mismatched histories before stale pending-cast cancellation or proposal mutation. Store writes also require the original opened lifecycle identity, preventing a trusted but different archived domain being substituted in a proposal. Existing JSON snapshot cloning, capacity checks, flush/atomic replacement and import clone paths retain the same state structure and Mode. No whole-save envelope or poisoned collection is used.

A real frozen261 Host DLL downgrade probe covers empty worlds, existing characters without attack history, and existing complete histories. Its ordinary control fixtures are readable. New Mode plus header is rejected by its actual strict deserializer; stripping the unknown header still triggers its actual online_save_schema check. The new history Policy independently triggers basic_health_version when extensions are stripped. Merely adding an unknown header under old Mode is insufficient: after stripping it,261 accepts the control. These observations explain the required known Mode/Policy discriminators.

Cold reads validate the enrolled lifecycle and exact historical receipt/domain/RNG values. They do not restore remaining NPC HP or an old corpse deadline. A fresh creation starts full HP with the same enrolled duration. Existing user saves are neither migrated nor reinterpreted.

## Tests and limits

OrdinaryGsLifecycle tests use the real full source parser, archive registry, persistence policies and actual BusinessStore writes/cold reads. OrdinaryGsHealthDomainV2Client supports optional lifecycle-default or lifecycle-third after its existing four arguments, in addition to the unchanged legacy option. It uses the real client networking and TCP Host, existing ordinary path/portal/basic-attack flow, native death, observed action6 deadline, strict pre/at-expiry refusal,83/82 replacement and cold recreation. Per-run logs and terminal exit files, not this document, establish execution results. Failed or unfinished runs are not successes.

The desired5–6 metre density is not delivered in this change. A future explicit NEW test-spawn planner must use reachable navigation polygons, projected source regions and collision clearance, avoid portals/city NPCs, bound actor count and produce deterministic placements. Multi-target health leases, death attribution, historical target stamps, pooled identity and observer/lifetime handling need an explicit compatible version before populating extra live combat targets. No hardcoded dense point list or unsupported multi-target combat is enabled here.
