# Main task / level protocol union

This merge combines published equipment/shared work 7f2fc3dcf and task work 6bd4ee527 on main 609119141. It retains both the task/NPC optional capability and the separate LevelMode/LevelJoin route. The default remains two Ready frames; NPC and Level modes each have their own third frame. Enabling both server flags is rejected before any Ready or map-owner binding. The existing level cancellation and receiver retirement paths are retained. No ordinary equipment protocol, default Main scene, wire opcode or store rule is replaced.

Three textual conflicts were resolved in RebindMobileMapSession, RebindUnifiedFrameRoute and New_RebindUnifiedJoin. The automatic SelectedClient merge retains both the level partial API and task guide/intent behavior. The server optional parameter order is NPC first, Level second: published NPC callers use the first position, while Level callers use the named enableLevel argument. LevelMode with a nonnull NpcIdentity is rejected.

## Actual verification

The successful console fixture explicitly compiles 80 real source inputs, including all merged route/mobile/join/level types and current clients. It builds the current Store and GenericQuestCore projects (47 pinned project/source inputs and two resources), rather than using old Host implementations for those types. The 84 unchanged external DLL inputs are source-pinned dependencies. Their read-only symlinks are not replacement implementations. Runtime verifies route/mobile/join/level are in the current test assembly, and loaded Store bytes equal this run's actual Store build.

Twelve independent guarded modes passed, with 243 executed assertions including repeated identity and selection assertions: legacy 7, NPC enabled 20; Level 65, wrong Level nonce 65, real earned-XP level transaction and cold reopen 49; NPC disabled/wrong/bad-epoch/missing/duplicate/unsolicited 4 each; both server flags 13. The first eleven modes used the original prepared LevelFixture; the last added only the explicit both-flags branch. Production sources did not change between those runs. This is real console TLS selection/dispatch/store verification, not full Host/Client, Godot, login scene, default Main or deployment acceptance.

The both-flags test sends a valid LevelJoin over authenticated TLS to the actual combined route, requires its exact rejection exception, observes EOF without Ready, verifies no map-owner lease was bound, and cold-opens the unchanged committed root. Existing NPC body and Level/Earned check classes are retained rather than shortened.

Every mode uses the unchanged 120-second, 1024-MiB group / 768-MiB process guard and shared runtime.lock, with 2.25-GiB startup and 2.125-GiB early-stop checks above the 2-GiB reserve. All setup and mode outputs share a 16-MiB cumulative ceiling. Largest successful group RSS was 574268 KiB, longest successful mode 24.08 seconds. Final monitored stage allocation was 7757824 bytes. The lock was released after each mode. Resource checks were never loosened.

## Preserved setup failures

The first dotnet run attempt built successfully but looked in the default output directory instead of the relocated path. Direct DLL launch then exposed omitted runtime dependency declarations from Private=false. Using the original external Host deps file reached the fixture but failed the strict Store identity assertion: the loaded Store did not match this build. That attempt did not print its failing Store location and was not counted as a scenario pass. A first official copy-local correction still had an explicit Private=false override. All four failed records and log hashes are retained in results.json; original local logs remain intact.

The final setup uses explicit Private=true and the SDK's CreateSymbolicLinksForCopyLocalIfPossible=true, so MSBuild generates the complete Test deps metadata itself (89 entries). It does not hand-edit dependency metadata, edit original DLLs, install a resolver hook or weaken identity assertions. New Store/Core runtime links resolve to this stage's new builds, not old Host binaries. Loaded Store SHA256 was 35bf43564f0301bcba130dbfdb969b7fc319f6853d856180523486f0bfe5bf52, MVID 6203e18c-3547-494c-9f2e-cb2b95ea7258.

## Evidence and reproduction boundaries

The .txt files preserve the exact final cloud fixture and launch templates, including original absolute paths; they are not a portable one-command test. source-manifest.json pins production and dependency inputs. results.json pins each guard result, disk measurements and original log hash. Reproduction requires a new stage/fresh roots, rebinding the template paths, validating all input identities, and taking the original guard/lock. Do not overwrite historical logs, old fresh roots or existing build artifacts. No DLL/PDB, raw log, original resource bundle, temporary character save or denied local task/map commit is included here.
