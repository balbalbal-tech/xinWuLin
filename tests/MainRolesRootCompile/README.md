# Explicit roles root entry: complete dependency compilation

The new NewRebindQueuedSessionRoot.Roles.cs adds an explicit SelectRolesAsync and read-only original NpcRoles/RoleActions access. It reuses the reviewed coordinator entry, original private root constructor, sole _Process Pump and retirement lifecycle. The old v1 entry is unchanged. No menu, Actor role mounting, authentication, second session or receiver is introduced. Keep showTaskSelector=false for this narrow entry scope; its optional legacy selector argument does not implement a role menu. Reading cached actions does not itself authorize a selection.

## Result

One standard Godot SDK build completed with zero warnings and errors: 349 C# inputs, including all four Root partials and all 47 real ActorView partials. All 349 input SHA-256 values match the emitted Portable PDB document hashes. No DLL, Probe, Godot scene or native application was executed. This is a complete-dependency compilation result for the new entry, not a runtime Ready/selection/retirement test.

The original successful 344-source NPC click-approach manifest was retained with reviewed roles/actions/coordinator source replacements and five additions. No Main.cs or Main.* is in the closure. The mutable stage04 Probe was not read as the historical fixture: the exact preserved Probe.cs.prepared, with its original expected hash, was compiled instead. No stage04 input or output was overwritten. Complete legacy Root/Actor sources and ten real embedded resources remain; no stub or partial removal was used.

The unique complete roles Shared is SHA-256 61014fef0cbfcd498647a7eaa8278176c9602d2c997d9aaa04ab009ae23f26cf. New role DTOs are not source-linked a second time. Store/Core are the independently successful roles-test outputs, not stale stage04 outputs. The 28 Store production source files are byte-equal to the earlier Root source set. The existing two Mobile DLLs and Host dependency exclusions remain. This build does not establish whole-Host ABI compatibility or a new Store runtime test.

## Resource evidence

build-01: exit 0, 18.35 seconds, peak group RSS 790088 KiB, peak process RSS 601656 KiB. The original 120-second/1024-MiB group/768-MiB process guards were unchanged. Build-end stage allocation was 14,565,376 bytes, below the new target's 24 MiB cumulative limit; final packaging allocation is recorded separately. Original 2.25 GiB startup and 2.125 GiB early-stop rules and runtime.lock were used. Free space at build completion was 2,550,829,056 bytes.

Before first execution the project fixed standard MSBuild copy-local symlinks and related files to .pdb, avoiding unnecessary XML copies. The 86 explicit reference files total 25,969,152 logical bytes and are reused without rewriting donors. Full font/model copies were not needed because nothing runs; all compiled source and embedded resources were retained. There were no failed attempts, resource-limit changes or retries.

## Limits and dependency order

Local candidate only. Apply the reviewed roles and actions candidates, then Coordinator.SelectRoles (patch 44262803972c87c8f41791bec875791a5828ad74cf2d19f0d06a8ee880ab3d99), then this single new Root partial. This validation composes that specific input set, not every newer local completion/menu/display candidate or a blanket latest-main build.

The old MountNpcActors still consumes publisher-v1 candidates. Roles roots are not thereby wired to it. There is no claim of role menu integration, four-model completion, default Main support, or runtime root success. No stopped login/full Client/v2/Item/audio/model target was rerun or replaced. Publisher/Verifier choice and Submit authority remain separate responsibilities.

root.patch SHA-256: 4ea5bad3ec0a02c7f5442f84b658127e88bfb54692483d26709f0495083c00d5.
