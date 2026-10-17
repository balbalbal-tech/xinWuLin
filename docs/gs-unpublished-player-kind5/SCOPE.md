# Original player native-kind5 creation stage

This batch adds a separate unpublished creation projection. The existing NEW Hero profile, nativekind1 health/lifecycle/skill gates, wire GUID types and Host admission remain unchanged.

## Source identity and real owner path

Original4cb2f2..4cb5e9 allocates from global+12a9e0 Player pool. The function's original failure literal1361a80 says “AddPlayer fail, no free, player count=%d”; the AddCharacter entry673f24 calls it at6740c4 (literal13af600). Thus the kind5 store is identified by its real caller and Player/NPC chain, not an objdump nearest symbol.

4cb3f0 creates the NPC. 4cb41b copies its UID to Player+8;4cb462/+470 write Player+178 index/+180 pointer;4cb488 sets NPC flags138/200;4cb491 writes nativeNPC+15c=5. Current mobile ObjGuid.Create(id,11) is independently a wire object category. It is not this native scalar.

The new factory owns a private existing canonical Player registry and handle. Its NEW bounded initialization and actual root/Player pools are retained. In the separate source-kind5 path, the existing paired-UID and178/180 writers run before claim; a narrow unclaimed-root stage checks their actual readback and writes5 at15c. Existing owner/FIFO claim follows. Position, attributes, metric support and allocation remain NEW bounded setup; the entire original AddPlayer function is not claimed restored.

The returned capability exposes only Inspect, read-only finite relation and Dispose. Registry and handle never escape; even internal Publish rejects this marked entry. This does not make a business-usable Hero. Existing health/skill constraints are not broadened.

## Actual null-camp relation subset

The relation method accepts only an actual canonical table5 ordinary runtime source and this same exact owned source-created player target. It checks lifetime, paired Player storage, pool and original root kind/camp observations through the existing authority gate. The original4c8dc8 kind7 substitution is outside this finite kind0/kind5 domain.

If source+d8 is known null, the original short-circuit goes directly to the kind table. If source+d8 is non-null, target+d8 must be known null; two non-null camps stop at4c8ec1. The exact original matrix cell g_cNpcToOthersRelation[0,5] at1e94e74 is8. No caller relation value is imported. Unknown pointers do not become null. No EFC/F00 acquisition, timestamp or queue writes occur.

Original SetCampToPlayer/e61308 and SetCampToNpc/e61581 install camp-name lookup96324c results into NPC+d8. The class is KCamp;96a358 manages paired relations with expiration and source default78. Its complete allocation/configuration/mutation/release lifecycle is not restored here, so a non-null camp pair remains explicitly unsupported.

## Validation status

On 2026-10-17 the first isolated build exited 0 with 0 warnings and 0 errors (80.36 seconds); the first run exited 0 with 8 actual owner checks. No source or fixture repair was needed after build started. The 410 staged source/resource inputs were rechecked against STAGED_INPUTS.json after the run. Logs and SHA receipts are delivered separately.

The fixture uses the existing West navigation resource only for the current bounded registry constructor; no scene is opened or simulated. Its 8 checks cover actual native kind5, actual UID/index/pointer pairing, owner/FIFO/pools, read-only 0→5 relation, no target/tick writes, the old published kind1 path, legacy NPC rejection and retirement. The runtime remains at the unpublished projection and actual read-only relation stage. Native region registration, candidate enumeration, acquisition writes, non-null camp cache, live business admission and command3 were not exercised or opened. Previous batch checks are not counted here; the original ELF was only inspected statically.

The required template-producer batch is now published as 7cde4684b134c0f58a192518a7fb94c19c35d1e0; the original candidate was pinned by its exact final/freeze manifests before that commit became available.
