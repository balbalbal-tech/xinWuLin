# Actual configured Main map1 verification (2026-10-30)

This is a QA observer of the reconstructed production Business scene, not a demonstration implementation. It uses the original map1 resources, original male1011 and monster10001, real reconstructed Host TCP, normal Join/ACK/full-health/life/pose admission, and Godot input dispatch through the unchanged Main. No reflected method calls, direct Move/Attack, injected DTOs, teleportation, immunity, or authority mutation are used. Reflection reads only diagnostics.

## Result

Run8: PASS, 51 checks; observer 15.941 seconds, full bounded Host+engine 19.58 seconds. Both engine and Host exit 0. Peak process-group RSS 1,839,224 KiB. Engine reports no ERROR lines. Exactly two issued Attack DTOs have RuntimePoseRevision 1 then 12. Target 100013186 (source spawn13186, prototype1087, model4000) uses original monster10001 with three meshes. Original male1011 binds the original123-track source receipt. Player HP 100 ->75, monster100 ->75 ->50. After actual retreat, the second hit occurs outside immutable source-spawn attack range using the moved target. Source run clip and server position align in the same observed frame. Escape cancels repeat between hits.

The final driver picks the visible source name/mesh center using the unchanged complete product picker. Each first and second pick found the target on attempt1, taking0.056/0.072 seconds. It does not exhaustively scan275 actors at hundreds of screen points while server combat continues.

## Failed attempts retained

Run5 reached first hit/chase, but synchronous exhaustive QA picker took3.95 seconds and the real player died; missing LegacyRelifeForm was a fixture closure error. Restored exact original death form/font resources before run6.
Run6 failed ground leg4 because projecting a world point, waiting one frame for pointer hover, then pressing with the old pixel allowed the follow camera to shift: commanded endpoint deviated0.102m from the test's planned goal. The server did commit real movement.
Run7 recomputed projection just before press but correctly failed the mouse-coordinate assertion because Godot mouse-motion events were still buffered.
Run8 dispatches the refreshed real motion with Godot Input.FlushBufferedEvents, verifies transformed pointer position, then sends/flushes the real button event through normal input handling. No production tolerance was changed, and timeout/RSS budgets remained unchanged.

## Exact scope and reproduction

Client DLL SHA256 c55a0cb72396349768c0134bb4646343f916f8dc0c2aac8b6a2480b14461b2c9. This is the frozen combined schema11+TaskForm build, not the subsequent dialogue waiting patch or Character UI build. Host is the frozen schema11 reconstructed Host using its public API and fresh map1 save. HostOnly does not run the default CLI all-map visual preflight. This does not establish Windows BAT behavior, all31-map visual loading, multi-player combat, or the later UI packages.

Build MainMap1Probe.csproj against the actual Client DLL with ClientAssembly and ClientAssemblyDirectory MSBuild properties. Mount independently copied current exact original Business/Business.tscn, all Client C# script resources required by Godot registration, the map1 asset closure, original characters and UI resources, and copied Client dependencies. Launch the prepared real Host with a new save; pass its ordinary configured-world runtime arguments to this project's headless Godot entry. The host token stays local and must never be published. The exact executed orchestration is preserved in the local run8 folder; portable source support is included below, and is validated separately. Independent Store root-chain audit is separate.

## Portable replay support (added after the successful run)

`HostOnly/Program.cs` is the same QA public-API launcher used by run8. Its project and the probe project now have repository-relative production DLL defaults, overridable by MSBuild properties. `replay.py` accepts `--repo`, `--client-resources`, `--client-dll`, `--host-dll-directory`, `--godot`, `--port`, and a required **nonexistent** `--work`. Resources are independently copied, never linked. `resources.json` freezes the753 resource/config inputs of this specific experiment; this strict check is QA-only and adds no production asset gate. No token value is copied into evidence or arguments files.

Example from repository root on Linux, after production Debug Client/Host builds and original resource restoration:

```sh
flock /tmp/xinwulin-qa-runtime.lock python3 docs/verification/20261030-main-map1/run_bounded.py --timeout 300 --total-mib 6144 --process-mib 4096 --log /tmp/xinwulin-main-map1-replay.log -- python3 docs/verification/20261030-main-map1/replay.py --repo . --godot /absolute/path/to/godot-mono --work /tmp/xinwulin-main-map1-new-run
```

Use the same runtime lock as any other concurrent project QA. The Linux watchdog enforces group RSS and the300-second end-to-end budget and terminates only its owned process group on a limit. Individual build commands are also capped120seconds, Host READY20seconds, engine90seconds. This is an engineering regression command, not a third user-facing launcher; normal launch remains server.bat/client.bat. Linux replay support does not imply Windows BAT has been run.

Support validation is separate from run8: Python syntax and753-input preflight pass; portable project build result is recorded in `portable-validation.json`. The new wrapper itself has not been executed end-to-end, so the run8 PASS must not be attributed to an unrun wrapper or newer production DLLs. Current production changes may require a deliberately regenerated input closure and new evidence rather than claiming the historical byte-identical result.
