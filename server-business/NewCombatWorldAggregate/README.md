# NEW synthetic world aggregate

This is an opt-in, in-memory preparation module. It does not change the existing All31 game, its fixed 25/27 damage rules, Host, client, character files, schema14 history, or the published journal/process demonstrations. Nothing calls this module from an existing gameplay route.

## Purpose and input boundary

The published NEW temporary unarmed profile supplies all 27 arithmetic inputs for a fresh synthetic owner and target, at explicit levels 1 through 20. Every input, including intentional zeros, remains tagged NewTemporary. This is not an importer for original attributes, weapons, skills, buffs, accounts, learned levels or monster templates. Its profile values are policy choices, not recovered original balance.

CreateFresh initializes one owner and one target once. Subsequent attacks bind the target's current HP and the current world/life revisions into the original template. They never recreate a fresh full-health target. The initialization proposal's arithmetic result is discarded; the world's initial probability seed is the seed explicitly supplied in the definition.

The opaque OwnerHandle has an internal constructor and is checked by reference against this world. It only prevents accidental use of a different local world handle. The public factory is not account authentication, authorization, global owner registration or proof of a real character's ownership. A future trusted Host must supply those prerequisites independently.

WorldAttackIntent contains an exact request ID, world/map/epoch, target identity, and expected world, owner-combat, owner-movement, target-generation, target-combat and target-pose revisions. It contains no HP, damage, coordinates or timestamp. ObserveOwnerMovement and ObserveTargetPose are explicitly trusted server-side observation methods, not client movement endpoints. Their position and logical-time arguments are caller-supplied contracts; this library does not establish their real-world authenticity or own a clock.

## NEW plane and lifecycle rules

- Initial owner position (0,0), target (1,0); inclusive Euclidean range 1.5.
- Finite coordinates within plus/minus 1000 and a maximum observation step of 0.75. These are NEW plane guards, not original navigation, collision, speed or line-of-sight validation.
- Attack cooldown 750 milliseconds. Accepted movement, target observation and attacks share monotonic logical time. Historical exact replay does not require the caller's current time to pass a new-attack gate.
- Target respawn is allowed at least 30000 milliseconds after its death. Respawn restores only that target's HP and initial position, advancing target generation, combat and pose revisions. Owner state, RNG, cooldown and historical attack identities remain retained.
- At most 4096 state mutations and 1024 retained attack receipts. At capacity, new mutations or attacks fail closed; there is no automatic history eviction or reset path. Limits are source-level guards, not a verified maximum-history performance result.

Only the owner attacks the target. There is no incoming target attack, owner death flow, reward, XP, loot, quest, skill/MP, multi-target roster, map transfer, geometry service or durable external event consumer.

## Atomic in-memory transaction

All admission and identity checks, formula calculation, receipt lookup and state replacement occur under one gate. An accepted attack stages current target HP, owner/target combat revisions, aggregate revision, RNG seed, cooldown and the immutable receipt dictionary, then publishes one state reference. A rejected new attack leaves the complete state unchanged and returns no receipt. A miss is an accepted transaction: it consumes the miss draw, advances owner/world revision and cooldown, and retains a receipt, while target HP/combat/generation/pose remain unchanged.

An exact historical request returns its historical receipt plus the current snapshot without applying damage, RNG, cooldown or a death transition again. The same request ID with different intent is rejected. After a target respawns, an old lethal receipt still describes the old death; it does not kill the new generation. External consumers must not treat historical TargetDied as a new effect. No external death delivery or reward idempotency is implemented here.

This is not persistence, a distributed CAS, a transaction across the existing store and a separate journal, or a claim of crash consistency. Process exit loses this world. Do not combine an old-world write with a NEW journal write as a two-file atomicity workaround. A later durable implementation needs a single versioned world owner, full historical replay rules, exact request receipts and explicit recovery semantics in a separate namespace before any real-game routing is considered.

## Verification source

The tests are a standalone BCL executable and reference only this core, NewCombatProfile and SourceAlignedDamage. dependency-pins.json records the five exact published dependency leaves; it is source provenance, not runtime authentication. Build and run with .NET 8:

    dotnet build server-business/NewCombatWorldAggregate/tests/Tests.csproj
    dotnet server-business/NewCombatWorldAggregate/tests/bin/Debug/net8.0/Tests.dll /absolute/new/RESULT.json

The test source covers fresh/foreign identity; all intent scope fields; movement and pose invalidation; finite and step guards; exact range; current-HP successive hits; cooldown; same-ID conflict/replay; accepted miss; critical and level-dependent damage; death/respawn and old lethal replay; 400 level-pair critical/HP-clipping fixtures; and ten two-Task stale-world samples. The matrix has five strict HP clips. A single-CPU Task sample is not simultaneous execution or exhaustive concurrency verification. Build/run results belong to the actual recorded attempt, not merely to the presence of this test source.

The test result includes each loaded product/test assembly's ManifestModule MVID and its Assembly.Location file SHA256. These identify the runtime module and corresponding disk output, not a hash of live process memory. No complete Host/Client, real account, storage, network, GPU, device or original-game integration claim follows from this isolated suite.
