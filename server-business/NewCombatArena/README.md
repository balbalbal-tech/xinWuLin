# NEW in-memory combat test arena

Policy: `NEW-in-memory-unarmed-test-arena-v1`. Attribute profile: `NEW-isolated-unarmed-test-profile-v1`.

This independent two-character owner turns the previously published fresh-test profile into a sequence of **in-memory synthetic combat transitions**. It is not connected to Host, a real character, a network protocol, an existing save or a file store. Original/live stats are not inferred. All 27 damage inputs retain explicit NEW provenance.

## Initialization and current state

CreateNewTestArena validates two distinct character IDs, a scenario ID, levels 1..20, an initial probability seed and a bounded receipt limit 1..1024. It uses the fresh factory only during initialization. Two pure bootstrap proposals supply immutable input templates; their calculated seed tails are discarded and do not advance the owner's supplied seed.

Later attacks never recreate fresh characters. The owner keeps current HP, each participant's revision/cooldown, the arena revision, probability seed, logical time and command receipts. The new current-HP input comes from that exact target snapshot. Immutable initial attributes retain their versioned profile evidence, with current arena/participant revision bindings appended.

Calling CreateNewTestArena again creates a separate fresh instance. It is not restart recovery or a reset feature. A future server registry must ensure unique authoritative ownership and must not recreate an arena to bypass death, a conflict or receipt capacity. There is no global registry or identity authentication here.

## Attack admission and one state replacement

Each command binds its unique ID, scenario, both participant IDs, arena revision, both participant revisions and an owner-controlled logical time. The module checks scope, self-target, participant membership, replay/conflict, revisions, time range/order, live HP, cooldown and receipt capacity before calculating damage.

The profile adds an explicitly NEW 750ms per-attacker cooldown, chosen for continuity with the current NEW combat cadence. Logical time is supplied for deterministic tests. An actual adapter must supply its own trusted clock; accepting arbitrary client timestamps would not be safe.

Within one process-local lock, the owner calculates the current input, stages HP, cooldown, revisions, seed and receipt, then replaces one immutable state object. A miss advances one LCG draw and the attacker's cooldown/revision without changing target HP/revision. A hit advances five LCG draws, changes target HP/revision and records whether this transition first reached zero. Every accepted command advances the arena revision. Rejections advance nothing.

The receipt includes the command, before/after arena revisions, resulting participant revisions, profile IDs, complete arithmetic/provenance trace and a target-death flag. The flag does not grant rewards or invoke a real NPC lifecycle. There is no separate HP write, RNG write or partial Apply API.

## Replay and bounded history

Repeating an identical previously committed command returns its existing receipt without a second mutation, even after later commands have committed. Reusing its ID for different content rejects. The existing receipt is checked only after scenario and participant membership checks. A future authenticated adapter must additionally verify the requesting owner before lookup or disclosure.

Receipts are not silently evicted. At the configured limit, new commands reject while exact replays remain available. History is in memory only and disappears with the process. This is not durable exactly-once delivery, replay protection across restarts, or distributed compare-and-swap. A replay of a lethal command returns its historical death flag with Replay=true; that flag is not a new death event. Any future death/reward consumer needs separate idempotency.

## Validation and limitations

The focused suite tests:

- Exact source pins for the two previously published dependencies.
- Fresh initialization without probability-seed consumption and invalid-creation rejection.
- All 400 attacker/target level pairs using the known seed 23 critical branch, including lethal HP clipping.
- Miss/cooldown boundaries; sequential damage from current HP through one death; dead actors/targets.
- Identical replay after a later commit, conflicting IDs, stale revisions, wrong scope, invalid/regressing time and full receipt capacity.
- Ten rounds of two Task submissions with competing versions and ten duplicate-command pairs, checking a single state change. This is process-local scheduled-call testing, not proof of simultaneous CPU execution or distributed stress testing.
- Immutable previously returned snapshots and receipts.

Tests record the actual loaded arena/profile/calculator/test DLL hashes and MVIDs. Their outputs concern synthetic state, not the user's running game's damage. No existing schema-14 25/27 profile, save, equipment flag or receipt is modified.

Before real integration, implement an authenticated owner registry, scene/target/cost validation, versioned hit/miss protocol, a distinct persistent schema/path contract and durable atomic state/receipt storage. Process-local locking does not establish crash consistency. A real reward/death pipeline requires separate idempotent ownership. Existing SourceItems equipment capability flags must not be broadened to fill unavailable combat stats, and null equipment evidence must not become known unarmed.

## Run focused tests

From repository root with .NET 8:

```
dotnet build server-business/NewCombatArena/tests/Tests.csproj
dotnet server-business/NewCombatArena/tests/bin/Debug/net8.0/Tests.dll "$PWD" /tmp/new-combat-arena-result.json
```

No Host/Client build, original GS execution, real authentication, save migration, persistence, network or device validation is implied.
