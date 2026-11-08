# Guide1267 actual level gate and durable Accept

Depends on `task-guide1267-entered-world-genesis-20261108`, `bb60d26b8ef6dc5903db0ea2a7770c1a89983f39`.

## Production slice

`GuideOnly1267AcceptRecovery` adds a closed, independent two-record history: empty Genesis followed by exactly one1267 Active instance, progress0 and no rewards/visits/deaths. It verifies original deployment, source eligibility, exact transaction hash/CAS chain, actual-world identity, immutable source task identity and the source Store revision used as the acceptance floor. It cannot admit1268, a completed state, Visit, Submit or Resume.

`NewGuide1267AcceptStore` is a separate new profile/directory, not an extension of the old six-task Store. Its authority is the actual authenticated WorldSave and the same current production MapJournal. It reads actual derived level and HP, fences the complete source-root hash/owner, and checks publisher identity, map, original3D contact radius and native navigation segment. Four source-bound acceptance page ACKs must occur in exact order at the same current root/contact before Core can prepare/confirm Accept. No generic contact capability or position proof is supplied by the caller. ACK routing is currently an internal component API, not a newly enabled client protocol.

The real QuestEngine produces both transactions. Each record is CreateNew, flushed, renamed without replacement and directory-synchronized; records pin the source root, binding and previous record identity. Cold read checks the complete two-record layout and chain against the same actual source root/current map owner. It does not rewrite, import or update the old Store. Reconnection onto a different root is not implemented.

## Genuine path to level3, without invented rewards or positions

The isolated test performs these actual component operations:

1. Normal career3 factory birth at map25, level1 and0 XP; authorize with that fixture's own credential. The new accept Store refuses level1 before creating any directory.
2. Normal NEW guide-network travel25→1 through `NewConfiguredWorldTravel` contact/proposal validation, followed by the production MapSession/MapJournal entry and original population roster.
3. Navigate to1207's original publisher and verifier using the original catalog's authoritative path and movement-step resolver. The helper follows the Host's bounded movement loop at actual wall-clock speed6, caps each elapsed interval at0.25s and commits through the normal WorldSave. No waypoint teleport, permissive geometry, position rewrite or arbitrary arrival coordinate is used.
4. Actual normal quest session:1207 Accept, original Talk page ACKs, Submit. The existing Store commits its one70 XP receipt.
5. Actual `ManualLevelSession` Open/Confirm twice. Real upgrade receipts cost10 then20, yielding level3, earned70, spent30 and available40. The original task/level policies are unchanged.
6. Navigate to1267's original publisher. The independent Core rejects skipped pages and1268's missing prerequisite. After the original four ordered page ACKs, its actual Accept commits one Active1267 instance. Two cold reads reproduce that exact independent aggregate.

The normal source Store retains only its actual1207 task and70 earned XP.1267 Accept grants no650 XP and does not modify that source root. GuideVisit and Submit remain refused. No1208 kill, Host listener, TCP run, Godot, old save migration, synthetic completion, manually set level or XP grant was involved. Population completion is invoked through the real in-process host-session ACK entry with actual rows; packet-level client delivery was not tested.

## Validation

- Actual new production sources and complete Core/durability projects compile with0 warnings and0 errors. The first compile caught the test calling nonexistent `SavePosition`; it was corrected to actual `WorldSave.Commit`. Both logs are preserved. No guard was triggered or modified.
- Corrected build3.26s;32 runtime checks pass in27.82s. Runtime peak504,272KiB under the original120s/1024MiB group/768MiB process limits.
-86 formal DLL hashes and unchanged factory/WorldSave/MapSession/normal quest coordinator/session/manual-level source scopes rechecked; see `dependency-proof.json`. Formal Core/durability references are excluded and those projects are recompiled. Whole Host/Client builds are not claimed.
- Fixture roots/credentials are private scratch outputs and are not committed. Only source and sanitized PASS/error evidence are published.

```
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-real-level-accept/build-corrected.log -- dotnet build tests/Guide1267RealLevelAccept -c Release -m:1 -nodeReuse:false /p:UseSharedCompilation=false /p:VerifiedHostAssemblyDirectory=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0 --nologo
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-real-level-accept/run.log -- dotnet tests/Guide1267RealLevelAccept/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD" /workspace/scratch/82170c2f696a/npc-guide1267-real-level-accept-20261108
```

## Remaining boundary

This is a real independently persisted Accept with same-root cold validation. It is not yet wired into the main Host/UI, cannot follow a later source-world movement root, and cannot complete1267 or unlock1268/1269. Future movement/visit/reward integration must prove the actual prior root and preserve original source positions and prerequisites rather than manufacturing a completion. The previously protected career3 TCP timeout remains untouched.
