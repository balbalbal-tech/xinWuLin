# Independent Guide-only recovery: authoritative empty Genesis

Parent: `task-guide1267-prepared-store-20261108`, `aec8cd2d0a02c9ff83b9ca9f11d57eedfc1d28d9`.

## Actual transaction implemented

The new `GuideOnly1267GenesisRecovery` validates only an empty revision0 Genesis under the exact reviewed1267–1269 deployment. It checks world/character/deployment, the complete transaction and before/after hashes, and rejects all seeded tasks, visits, deaths and rewards. It does not weaken the old composite recovery path.

`NewGuide1267GenesisStore` implements a concrete read-only adapter over the existing `NewConfiguredManualLevelWorldSave`, not a caller-supplied WorldContext. The world must be an authenticated fresh TrainingDamage profile with its real level1 and zero XP. The adapter captures the actual aggregate root plus authenticated owner lease and connection generation. Each read/publication checks that the root, owner and connection remain unchanged. It takes the stored birth map, epoch and pose revision directly from that root. The authenticated connection generation is the WorldSave's legitimate next connection, not a fabricated committed map-entry generation.

The existing real `QuestEngine` generates Genesis and receives acknowledgment only after an independent CreateNew record, file flush, no-replace rename and directory synchronization. The journal allows one Genesis only. Cold read requires the exact current concrete source root and revalidates the complete transaction. It is not an `IRecoverableQuestJournal`: reading this empty Genesis does not install a session or perform RootResume.

All contact checks return false and all Guide position/proof methods reject. No contact, movement, arrival, roster acknowledgment, quest completion, XP or level privilege is conferred. Source-world changes during publication cause failure/unknown outcome, not rollback or automatic replay. This single-record slice is not a cross-store atomic transaction protocol.

## Real fixture, no position or reward injection

The test creates a wholly new normal career3 character via the unchanged `NewOrdinaryCharacterWorldRootFactory` at normal birth map25. It authorizes the actual WorldSave with that new fixture's own credential, without exposing it. No Host listener, TCP session, movement or protected prior TCP flow is started.

The real Core publishes an empty independent Genesis using that authenticated world. Its context matches the actual character, level1, birth map and pose revision. Attempting1267 Accept is rejected by the original level3 gate. Two independent cold file reads match the actual transaction. The complete source-world snapshot remains identical, including position, level, XP and old task state.

Negative cases include unauthenticated attachment before any journal creation, unavailable Guide proof, exclusive owner, repeated Genesis, rehashed non-Genesis, rehashed injected Active task/reward, a foreign authoritative context, and legacy composite recovery refusal. Artificial malformed data is used only as rejected input, never persisted as accepted player progress.

## Validation

- Actual changed Online sources, complete GenericQuestCore and production QuestStoreDurability projects compiled:0 warnings,0 errors,6.77s.
-22 assertions passed,4.01s, observed runtime peak495,132KiB. Existing120s/1024MiB group/768MiB process guard reported no bounded failure.
-86 formal dependency DLL hashes were rechecked. Existing concrete factory/WorldSave/All31 Store source scopes remain byte-identical to base `b40e2c8`. See `dependency-proof.json`.
- Formal Core and durability DLL references are explicitly excluded; those projects are compiled from current source. The unchanged factory and remaining dependencies use the verified formal DLLs. No whole Host or Client build is claimed.
- The earlier prepared-store test project now lists its two actual source files explicitly so this new concrete-world adapter cannot accidentally expand that earlier component's dependency scope.

Commands from repository root, with the normal cloud toolchain sourced:

```
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-authoritative-genesis/build.log -- dotnet build tests/Guide1267AuthoritativeGenesis -c Release -m:1 -nodeReuse:false /p:UseSharedCompilation=false /p:VerifiedHostAssemblyDirectory=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0 --nologo
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-authoritative-genesis/run.log -- dotnet tests/Guide1267AuthoritativeGenesis/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD" /workspace/scratch/82170c2f696a/npc-guide1267-authoritative-genesis-20261108
```

## Not yet enabled

This is a real zero-progress transaction/recovery slice, not the full task loop. Accept/GuideVisit/Submit recovery, authenticated runtime map entry, direct-prior-root position proof, real level3 attainment, independent multi-record durability and full Host wiring remain future work. Old save profiles, factories and source-world files were not extended or migrated. Synthetic fixture directories and credentials are never committed.
