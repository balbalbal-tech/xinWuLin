# Guide1267: real map-entry authority before independent Genesis

Dependency: `task-guide1267-authoritative-genesis-20261108`, `f9da0b16376edf5e73f51f8a9815677d726092fd`.

## Implemented

`NewGuide1267GenesisStore.CreateEntered` and `ReadColdEntered` require the actual `NewConfiguredManualLevelCombatSession` journal to be the current entered MapJournal of the same authenticated WorldSave. The committed root connection must equal the authenticated connection. The concrete Store verifies journal identity, owner lease, character, map and epoch. Merely supplying a matching map/epoch DTO does not establish ownership.

Entered-mode live reads/publication keep rechecking that concrete map owner. Cold validation checks ownership before and after reading the independent Genesis. A retired/disposed map session cannot create or reattach an entered journal. Existing pre-entry APIs and file format are unchanged; neither path grants contact or Guide proof.

## Real test path

A fresh ordinary career3 factory world starts at original map25, level1 and0 XP. Its actual credential authorizes the save. The unchanged production `NewConfiguredManualLevelCombatSession` performs normal map entry through the real Store, MapJournal, WorldCombatCore, population roster and catalog-backed geometry. Entry increments epoch and pose revision while retaining the exact stored birth X/Y/Z. It does not move/teleport the player to any task landmark, create a custom geometry stub or fake a combat roster.

The new entered adapter then accepts a real Core zero-progress Genesis and validates repeated cold file reads while that concrete map owner remains current. The old source snapshot after normal map entry remains unchanged by the independent journal. Disposing the map session makes entered reattachment fail. The original level3 requirement still blocks1267 Accept. No task visit, reward or XP is synthesized.

This proves production map-entry authority for a zero-progress journal, not packet-level Host join/roster ACK, reconnection RootResume, or Accept/GuideVisit/Submit. Those remain separate work. The current restoration is a cold read of the same immutable Genesis against the same active source root, not migration or recovery onto a different source root. No Host listener/TCP/Godot or protected timed-out test was started.

## Validation commands

Use the existing cloud toolchain and unchanged120s/1024MiB group/768MiB process guard:

```
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-entered-world-genesis/build.log -- dotnet build tests/Guide1267EnteredGenesis -c Release -m:1 -nodeReuse:false /p:UseSharedCompilation=false /p:VerifiedHostAssemblyDirectory=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0 --nologo
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-entered-world-genesis/run.log -- dotnet tests/Guide1267EnteredGenesis/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD" /workspace/scratch/82170c2f696a/npc-guide1267-entered-genesis-20261108
```

The complete current Core and durability projects and changed Online source are compiled. The unchanged real factory/WorldSave/MapSession and remaining dependencies use the86 verified formal DLLs; source identity and hashes were rechecked in `dependency-proof.json`. No complete Host/Client build is claimed. Synthetic credentials and fixture stores are not committed.

## Recorded results

Actual changed source and dependencies built with0 warnings and0 errors in6.77s.20 checks passed in4.01s. The guard recorded no bounded failure and464,172KiB runtime peak RSS. Real map entry published a newer source root/connection/epoch without changing birth coordinates. Independent Genesis/cold reads did not change that entered root. Missing and retired concrete map owners were rejected before creating a new journal. The level3 gate, no-contact policy and disabled Guide position proof remained intact.
