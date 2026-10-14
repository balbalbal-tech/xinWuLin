# Explicit static mobile-bootstrap launch

This is an opt-in NEW static display profile. `Start-Client.bat`, `Start-Server.bat`, the ordinary server launcher, and the default `Main.tscn` route keep their previous behavior. No movement, combat, NPC interaction, quests, inventory grants, travel or skills are enabled by this profile.

## Windows local test

Use the already approved Godot 4.6.3 .NET Windows x64 engine, .NET 8 SDK, verified `maps_s.pak` and the approved NEW `business_lua.dll` bridge. These instructions neither install a toolchain nor run the original GS executable.

Start the separate server in a PowerShell terminal (replace the example absolute paths):

```powershell
./scripts/Run-MobileBootstrapServer.ps1 -Maps C:/verified/maps_s.pak -NativeLibrary C:/verified/business_lua.dll -SaveDirectory C:/playtests/mobile-bootstrap-new
```

Then start the real Business scene explicitly:

```powershell
./scripts/Run-BusinessClient.ps1 -Godot C:/Godot/Godot_v4.6.3-stable_mono_win64_console.exe -MobileBootstrap
```

Both scripts accept `-Port` (default 9001). Only the client `-MobileBootstrap` switch emits `--business-world-profile mobile-decompressed-bootstrap-v1`; no switch leaves the old client profile untouched. Server/client profile mismatch fails closed, with no fallback. The profile is fixed before authentication for the full connection/Host lifetime.

Register a local test account and create a new male1011 character. Do not use an existing developed character: authority requires the original restricted initial profile, level1/HP100, unchanged initial position, no owned items/equipment/skills and no later gameplay state. Existing state is never erased to pass admission.

## Separate-save policy

- The first launch requires an absolute, nonexistent `SaveDirectory`.
- The Host writes `mobile-bootstrap-save.json` only for its new directory, with the exact profile and source projection identity. The business store remains the authoritative save owner.
- Later launch of this same folder requires `-Resume`. The Host independently checks the marker; ordinary/combat-test/unmarked saves are refused.
- A mismatched save is never imported, migrated, rewritten or relabeled. Choose another fresh directory.
- Direct CLI use is subject to the same Host marker admission. A fresh direct CLI directory is admitted; any existing unmarked directory is rejected. This marker does not retrofit a different profile into an existing save.

## Direct Host CLI

```text
--business-data <npc-learning> --maps <maps_s.pak> --data-dir <absolute separate save> --adventure-navigation <quanzhou navigation> --mobile-bootstrap-profile godot-static-bootstrap-v1 --mobile-bootstrap-projection <godot-static-projection.json> --port 9001
```

Only this finite option set is accepted with mobile options. Duplicate flags, missing values, unknown profiles, gameplay feature flags and all offline imports fail before save open or socket startup. The projection JSON is bounded to 32 KiB, strictly parsed, rejects duplicate/unknown/missing fields, and validates the exact map/type/display tuple and source references. It is read-only input; the launcher does not rewrite it.

## Source facts and explicit NEW differences

`godot-static-projection.json` contains the validated finite inputs and links to the pinned source evidence. The digest `84969d34…758b40e` identifies the previously verified display projection document; this change does not re-decode the original world database or verify historical Unity row900. The marker binds the launch profile to that source evidence; it is not a runtime asset-byte lock. Godot model/texture admission keeps the current editable-asset policy and bounded dependency checks, without restoring historical hash locking.

- GS map100, mobile map25/type1, and Godot resource map10025 are separate keys. Fixed instanceUID1/server0 remains NEW bootstrap scope policy.
- Hero CreateConfig1011/model0 uses the existing Godot male appearance1011 route. Its supplied CharPrototype900 is a nonzero NEW test diagnostic, unused by Godot. It is not a recovered Unity row or a claimed1011→900 source mapping. Another nonzero diagnostic does not select another appearance.
- Static spawn24849 → prototype1116 → model4075 is source-backed. Its verified position is `(74.41600036621094, 0, 79.4822998046875)`. The Godot source model is `npc_10045`, with existing right prop3035. These IDs cannot select arbitrary resource paths.
- Wire direction `(0,0,1)` and native sample `(1447,2800,0)` remain explicit NEW fixture inputs. Fixed display heading270 comes from the presentation source; no original heading conversion is claimed.
- NPC Values32[4]=80 is a NEW template-level display projection. No absolute NPC HP is invented from the source sampling byte.
- The existing accepted GS frame/sample gate remains the only NPC discovery path. No timing, codec or protocol schema changes occur here.
- `HeadlessFixture` remains the default C# mobile audience for existing tests. `GodotStaticBootstrap` is a separate finite opt-in, with all no-gameplay restrictions retained. There is no general `HeadlessOnly=false` bypass.

## Verification boundary

The launch and source-validation code alone does not prove Godot visual success. Real asset/build/UI acceptance requires the actual BusinessMain route, geometry-ready→45, Hero82 rendering and later sampled NPC82, then retirement/interruption/default-route regressions. Visual review is performed locally by the user; no video recording is requested or required.

Windows verification boundary: the PowerShell scripts were source-reviewed but not executed or parsed with PowerShell in the Linux executor (`pwsh` was unavailable). Linux .NET/native-bridge TCP tests do not prove Windows process launch, DLL loading or PowerShell execution. No extra tool installation was required for these source changes.
