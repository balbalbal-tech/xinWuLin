# NEW All31 content-addressed combat/quest aggregate

**Component actual-disk71 cases /387 assertions PASS; independent production-layout copy71/387 PASS. Full Host/engine/native Windows NOT_RUN. Independent disk review pending.** A source-only independent review found an orphan-reuse bug; its real failing regression and fix are retained. Do not interpret component success as all31 scenes already wired/playable.

Assembly `All31CombatAggregate`, namespace `XinWuLin.All31Combat.Persistence`, production root `server-business/All31CombatAggregate`. Old1202 and1203 packages remain untouched; all three assemblies were compiled and loaded together in one executable. Fresh-only schema4/profile `NEW-all31-content-addressed-combat-quest1201-1203-fresh-v1`; no import or migration of old saves.

## Atomic authority

One committed aggregate manifest owns character/world/connection fences, inventory, original frozen1201 model state,1202/1203 progress and reward ledgers, unique consumed deaths and hashes of every visited map's latest complete CombatMutation. Full map mutations (including all source identity/flags/hash domains) live in immutable `map-<sha256>.json` files. Write payloads first, then immutable aggregate manifest, then atomically publish/sync the commit record. Only that final commit makes all state visible. Orphan payloads are never promoted. Existing changed-payload filenames require byte-for-byte readback, not File.Exists trust.

World-only movement writes a small manifest and reuses every unchanged map payload. Active Combat and LastCombatMutation are derived from the committed active map reference; neither is another mutable persisted authority. In-memory hashing/validation reuse is restricted to the exact previously validated immutable mutation object and matching cached content hash. Open has no such cache and validates full payload hashes, source identities/order, life/history/clock and ledger invariants. Changed maps receive full semantic/hash validation before commit.

First visit permits one Genesis. Return/reconnect requires Restore with strictly newer epoch and preserves instance,HP,generation and logical floor. Entry commits new active-world/connection and map mutation together; old map journals lose write permission. A new authenticated connection generation must exceed the saved value; same-connection travel keeps that generation. Map keys are canonical uint strings; duplicate/numeric-alias keys and unknown maps are rejected.

31 visited partitions,6088 admitted HP targets over19 maps,12 legal empty-candidate maps,9 read-only source monsters excluded from HP,11 source Respawn=false targets permanently generation1. Full registry covers6097 source identities; this is not6097 killable entities or original dynamic spawn completeness.

Map1/prototype1087 deaths alone can advance active1202 after actual1201 completion. Every other death is consumed once without that quest credit. Lethal HP/death/progress share one CAS;1202 and1203 submissions share the same aggregate, and read-only TotalExperience derives70+200+650=920. No client kill boolean, projected prerequisite GUID or independent XP file is accepted.

## Explicit NEW clock and durability limits

Inactive/offline maps pause at their last COMMITTED logical timestamp. Restore starts a fresh monotonic clock above that floor; no wall-clock catch-up. Uncommitted elapsed time before travel can conservatively be lost. This is not original GS time semantics. Fixed HP100/damage25/750ms cooldown/30s source-gated respawn remain the independently pinned NEW core policy.

Maximum31 partitions,4096 core mutations per map,131072 aggregate commits,24MiB single manifest/payload limit,512MiB total append-only save directory. Reject exhaustion without pruning,healing,new-instance resets or raising the limit. Windows backend remains inherited fixed-local-NTFS process-crash-only; Windows and power-loss claims are NOT_RUN. Hash chains/content addresses are integrity checks under trusted filesystem ownership, not signatures against an actor who can rewrite all save files/anchors; protect server save access.

## Measured same-save workload (not isolated-case budget evasion)

The rejected full-snapshot prototype reached534,701,323B at48 loop entries/42 hits and could not finish. Historical source/results remain evidence only.

Final content-addressed implementation completed, in ONE save:
-31-map visit and return loops (62 counted entries), plus completion/reopen entries;
-19 combat maps each four hits, plus two additional map1 kills:84 hits total;
-actual model1201→server core kills→1202→explicit1203 submissions, total920;
-500 normal world-pose commits;
-reopen preserving all maps and another Resume without extra reward.

Total append-only size **55,926,638B (53.34MiB)**, still under the unchanged512MiB limit. Map payload count before/after500 moves was147/147. Full6097 canonical source identity serialization is5,803,009B; pinned registry file is7,512,328B. The71-case suite's largest compact manifest was13,146B. This is a bounded NEW test profile, not unlimited MMO persistence.

## Evidence and reproduction

`API.md` gives Host-ready opaque MapJournal/trusted-context instructions and lock order. Host is not wired by this lane. `results/final-fixed-tests.json`, `final-fixed-budget.json`, production logs/references, and `source-candidate-pins.json` bind current code. Tests use actual filesystem fsync/reopen and separate child-process exits, with test geometry admitting hits;1201 fixture uses checked model transitions rather than real page UI. Three kinds of operation—new-map Genesis,existing-map Resume and lethal damage/progress—exercise all7 throw points and all7 process exits. Missing/corrupt referenced payloads fail closed, unreferenced orphans are ignored, and valid/mismatching existing-payload controls are tested.

Only new GUID fixture directories under the named run are cleaned after disposing; results/byte peaks are preserved and symlinks/path escapes rejected. No frozen packages,original resources,active baselines,Git,9007 or user saves are touched.

`verify.py` checks frozen component bytes. `production_check.py` reconstructs explicit pinned production-target dependencies, verifies references do not use workspace fallbacks, compiles and runs71 cases and old/new coexistence. Its external component manifests must be available; it is not a full-repository Host build. Runtime DLLs,obj/bin,private fixture saves and capabilities are excluded from the component manifest.
