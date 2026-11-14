# Explicit fresh-only rest creation groundwork (disabled)

This is Stage A, not a playable rest feature. Four production files add an immutable manifest bound to both the newly created player and its creation receipt, exact new-intent request digest/replay checks, and the actual same-proposal creation hook. The only existing Create entry passes null; both service and Store reject a non-null new intent before cloning/writing. No wire/catalog version2 is exposed. Stage B must integrate resource/history/recovery, then UI, before enabling either guard.

Legacy AdventureInitialPolicy/ProfileValid, crafting v2, catalog v1 JSON shape and request digest remain unchanged. Absent marker properties are omitted from old JSON; an old character without crafting history receives no rest eligibility. No loading, first-craft or replay path stamps a marker. PairValid supplements the full root validator; the helper alone does not prove that a pair is newly created or authorized. It must never become an import/migration utility.

NEW planned rule: explicit10-second rest, +20 stamina capped100. This is not original regeneration. The canonical manifest includes the fixed recipe/usable/skills_compose hashes, separate creation-policy identity, account/nonce/request, character generation and creation time. No healing, stacking, item grant, cross-profile or All31 schema change is included.

## Validation

Checks.cs executed16 nonempty assertions against the actual full player/receipt DTO, AdventureInitialPolicy and new manifest helper. Checks.Outer.cs supplies only unrelated unused branch type declarations and the pinned female visual source constant. Direct csc/net8 compile and pure run both returned0, no diagnostics,1.039s, all process groups reaped. The assertions cover legacy serialization/digest/replay, new/old nonce conflicts, exact pair ownership fields, missing required JSON, invalid generation/revision, female original policy and no automatic crafting adoption.

Separate compile-only validation included all four complete changed files, actual InitialPolicy, MapDefinition/configuration and MetricProjection, plus exact LearningActor/NpcEconomy/Travel/OwnedCharacter/MetricPoint/Vec3 declarations. External OnlineState unrelated value types, existing Store partial fields/methods, NPC service, map/navigation, snapshot capacity, mobile equipment/medicine, quest/combat and history-policy methods were explicit narrow declarations/throw facades. No changed method or private member was replaced by a facade. Snapshot(ReadOnlyMemory<byte>) was only an external throw signature, not executed configuration validation.

The first two compile attempts failed solely on missing external declarations: MapDefinitionConfiguration, then NewConfiguredJsonInput. Both failures were retained; no production edit was made to satisfy them. Third attempt compiled with181 frozen inputs, exit0/no diagnostics,0.874s, process group empty. Production hashes stayed unchanged. verification.json records each actual result and exact source hashes.

These are not full-host, storage-write/recovery, authentication, native UI or multiplayer results. No API output was loaded. SDKs, binary outputs, old source copies and bulk input/log snapshots are intentionally not part of this package.

To reuse the pure assertions, compile Checks.cs, Checks.Outer.cs, current AdventurePlayerState.cs, AdventureInitialPolicy.cs and OrdinaryRestCreationManifest.cs together under net8/C#12 with normal framework references only. Do not include Checks.Outer.cs in the production host. The complete-host/facade compile is a separate scope, not reproduced by this small assertion program.
