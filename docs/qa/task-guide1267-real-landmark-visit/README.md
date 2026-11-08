# Guide1267 real landmark8 visit and durable Ready

Parent: `task-guide1267-real-level-accept-20261108`, `06e85ef107810424174d9240b9b32b2034d434f5`.

## Implemented

A separate `NewGuide1267VisitStore` profile owns a closed three-record live history: Genesis, Accept and GuideVisit. Old profiles and saves are unchanged. It uses the same actual authenticated WorldSave/MapJournal and source-bound4-page acceptance as the prior slice.

After acceptance it permits only real source position/revision changes within the same current map/epoch/owner. The entire remaining source snapshot must still equal the original source snapshot: character, level, life, XP/rewards, inventory, other task state, map partitions and connection cannot silently change. It reads current coordinates from the actual Store and implements the Core's opaque Guide proof authority against the exact accepted instance, original source target and current source-root identity. It never accepts a client-supplied position DTO as authority.

`GuideOnly1267VisitRecovery.Transaction` validates the actual live transition: complete before/after CAS, exact original task/instance/landmark, full finite3D distance within1.5, actual world scope, current source-root revision/identity, and an exact zero-reward Ready1 state. The live authority rechecks the active instance and current source root. The real QuestEngine creates and consumes its one-use visit capability and emits the transaction; the journal flushes and publishes record02 without replacement, then rechecks the source root before acknowledging.

The target is original landmark8 at(-30.892200469970703,0,10.029999732971191), with original decoded-row identity `ec2172ca93ddc9c5c0d9174ca304d2c5303996323cc9c4cb1f84460240eb3227`. The3D1.5 completion rule is the existing NEW authoritative Guide reconstruction; original server completion internals have not been recovered.

## Real component test

The fixture repeats only the successful non-TCP source path: fresh normal career3 map25 birth, actual authentication/map entry/travel, actual original1207 dialogue70XP, manual upgrades costing10+20 to level3, and actual native movement at wall-clock speed6 to1267's publisher. Its four source pages are acknowledged before actual Core Accept.

It then uses real timed native path steps and normal WorldSave commits to reach landmark8. Preparing from the publisher is rejected as outside the radius. A capability prepared at the first arrival is invalidated by actually walking back to the publisher. No visit record appears. Walking to the target again produces a distinct real source root; a newly prepared capability commits GuideVisit, Ready1, exactly one visit receipt and no reward.

The test checks exact source target and real stored X/Y/Z/root identity, duplicate visit refusal, unchanged source reward/level ledger and1268 still blocked without a completed1267 reward. The acknowledged publication is read back byte-for-byte while the same live owner remains active; record02 remains present after closing the journal. Additional negative inputs exercise false vertical coordinates and rehashed650XP injection; these inputs are rejected and never installed as player state.

## Persistence boundary

The new journal intentionally exposes no cross-root cold-open/restore API. Accept and Visit reference different real source roots; a later cold restore must prove both against validated historical source authority, not accept copied snapshots or self-hashes. The current readback is verification of a publication already acknowledged by this live owner, not reopening a playable Ready session. This is also not a cross-store atomic protocol. Source changes around publication fault the adapter rather than roll back or replay an uncertain write.

Submit/650XP reward and1268/1269 continuation are not enabled. No Host listener, TCP,1208 kill, Godot, main UI integration, old save migration, synthetic level/reward grant or protected timeout retry occurs.

## Reproduction

With the normal cloud toolchain sourced and original guard unchanged:

```
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-real-landmark-visit/build.log -- dotnet build tests/Guide1267RealLandmarkVisit -c Release -m:1 -nodeReuse:false /p:UseSharedCompilation=false /p:VerifiedHostAssemblyDirectory=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0 --nologo
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-real-landmark-visit/run.log -- dotnet tests/Guide1267RealLandmarkVisit/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD" /workspace/scratch/82170c2f696a/npc-guide1267-real-landmark-visit-20261108
```

Actual new Online/Core code and full Core/durability projects are compiled; unchanged formal source dependencies and86 DLL hashes are verified in `dependency-proof.json`. No full Host/Client build is claimed. Synthetic live fixture stores and credentials are not published.

## Recorded results

Actual new production sources and dependencies built with0 warnings and0 errors in7.02s.48 runtime checks passed in33.58s; peak519,256KiB, no guard trigger. The source reward ledger remains70 earned/30 spent/40 available at level3.1267 is independently Ready1 with one original-target visit and zero rewards. The exact immutable third record was verified while owned and remains readable as a file after closing, without claiming a reopened gameplay session.

Future Host composition must serialize this internal adapter, movement and lifecycle under the same Host gate. It is not a standalone concurrent RPC endpoint. No version of the old save contract or existing task profile is relaxed.
