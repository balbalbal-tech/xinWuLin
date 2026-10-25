# Explicit NEW local geometry test carrier: 10105_huashan

This independent diagnostic is NOT an online mobile-map admission. `MobileMapDefinition`, existing bundles, 25/8 protocol and owner identities, portals, SingleMap domain plans, all saves, and offline-only map9 are unchanged. No original GS pairing is claimed (`originalGsPairingRecovered:false`). There is no business connection, player character, NPC, AI, task or story creation.

## Default and opt-in

`enabledByDefault:false` is mandatory and hash-pinned. It means this carrier is never started by the normal Main scene; it does not prohibit the separately declared `requiredArgument` opt-in. The default `project.godot` remains unchanged (`res://Main.tscn`, no autoload section). The dedicated scene only references `NewMapTestCarrier.cs`. The node refuses before asset reads unless exactly one user argument equals `--new-local-map105-test`. Missing, repeated or additional user arguments fail closed. Altering the config to enabledByDefault:true also fails its pin/scope checks.

A future explicit operator launch, **not executed as part of this change**, is:

```
godot --path client res://QA/NewMapTestCarrier.tscn -- --new-local-map105-test
```

This requires the repository's existing map105 files and textures. The patch does not duplicate them or fetch them at runtime. The test scene has a fixed camera at the verified entry, uses the real MapLoader, and logs loaded geometry. It is not an interactive gameplay/movement implementation. Close the isolated engine process to exit; no save is written by this code.

## Data authority and strict checks

The 117 entries are the actual map, native-navigation, ground and rendering payloads plus 113 exported PNG paths. Every entry has an exact length and SHA256, with a pinned 23,562-byte configuration. File cap is 8MiB and total cap15MiB; sidecar decoder retains its existing bounded expansion. Reads use one Godot FileAccess handle with exact length, bounded allocation and post-read length check. CPU preflight validates all hashes, the actual four-file identity contract, native navigation entry, and SourceGroundSampler query. Texture receipt reuse preserves the prior105 proof's one shared transport; no new independent original/export download claim.

Ground was the missing local preflight input: actual 48,935 bytes fetched at published ref073d342, Git blob `b8eb56adf59b3b95b25e9bd02b0d2adacd1226e1`, SHA256 `b1dc0f83d0574de14e00061a67af89ecfbd5985204e73e321f305cf3b6d5b53a`, identical to the pinned source-ground manifest. At native spawn (32.49,55.56), ground hit y=0 with518 shapes/970 surfaces. A nonzero short navigation segment also passes; a far-outside point fails.

MapLoader then rereads and revalidates its consumed identity snapshots. The preflight does NOT create an atomic filesystem snapshot; concurrent external file replacement between hash preflight and load is outside this local test contract. Run against an immutable checkout/package. It does not bypass the existing MapLoader checks or establish historical authenticity merely by matching metadata.

## Collision boundary

Native navigation membership/segments and source-ground queries are separate mechanisms. MapLoader's flattened navigation collision plane is NOT a complete reconstruction of original Unity scene physics. No full-world collider, dynamic obstacle, source script, future activation, shader equivalence, screenshot parity or runtime-ready claim is made.

## Reproduce CPU checks / build

From a complete repository checkout containing its existing assets:

```
dotnet run --project tools/local-map-test-carrier-integrity/LocalMapTestCarrierIntegrity.csproj -- "$PWD"
dotnet build client/Jianxia2.Client.csproj --no-restore -m:1 -nr:false -p:BuildInParallel=false --nologo
```

The checker optionally accepts a second JSON path mapping exact res:// paths to cached fixture files. This changes only fixture locations; all declared hashes/lengths remain required. Published CPU results use verified cached original bytes whose hashes match the exact converted PNG receipts; assets are not copied into the test packet. The cloud full-client build uses the actual project, complete verified source tree, shared projects and cached Godot.NET.Sdk4.6.3, not stub APIs.

No Godot executable was downloaded or started, and no GPU/engine test ran. Remaining acceptance: bounded dedicated-scene launch, missing-opt-in refusal, successful actual loading/unloading, navigation/ground engine checks; optional pixel inspection needs a graphics-capable environment. These remain unperformed, not blocked data recovery or claimed success.
