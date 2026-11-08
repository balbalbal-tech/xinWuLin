# Optional original jailer resources through actual ActorView

Depends on `c68811bc4d6833c08b5f01a170bc064c57cadcf7`. This is an isolated ActorView presentation slice. It does not invoke Main, bind a configured NPC owner, create a live server identity, authorize interactions, apply the unknown original spawn heading or open map 518.

## Resource-role compatibility

ActorView.Initialize selects the local presentation role `idle`; the original jailer clip is named `stand`. The repository's existing `convert_characters.py` already uses stand-to-idle aliases for source NPC models. This optional package applies that explicit role alias, preserving `sourceOriginalClipName=stand`, every original channel/tangent/value and clip duration. Reversing only the alias and its added metadata must exactly recover the source package JSON. `relax` remains named relax; no unsupported movement/combat/death role is invented.

The previous 16-digit texture-URI compatibility package is reused. Production assets and source-loader policy are unchanged.

## Actual module identity, not an assumed old DLL

The probe reuses the existing source-closed `Map518ClientMountAdmission` module. Preparation checks **253 source files** against the current checkout; these include all 45 ActorView/loader-related files. At runtime their PDB checksums, PE/PDB identity, loaded MVID and dependency file hashes are checked. ActorView and SourceModelLoader must belong to that exact verified module. The new probe alone is compiled; the whole Client is not rebuilt.

Two other sources embedded in that historical module differ from the current checkout: `client/Business/New_ConfiguredWorldMain.cs` and `shared/New_ConfiguredMapSourceContracts.cs`. They are explicitly recorded as older and not invoked. This test makes **no claim** that those Main/contract APIs were updated or that current Main startup was validated. Preparation rejects any additional source drift.

## Real ActorView scope

The probe calls the real native-presentation initializer, verifies its selected idle role, 117 source tracks and original duration, then calls the real `SetSourcePropsPreservingRootScale` with model 3063. It resolves the actual `$youshou` socket, checks prop placement and animation-following behavior, source mesh/material registration and the existing -60-degree projection pose. It also checks the duplicate-initialization guard, absence of configured ownership authority, and teardown/cache release.

The fixture ID 46875 is a local source label only. It is not sent as a live creature Guid, and no NPC dialogue/menu request is generated. Actor processing is disabled during the bounded probe; animation is advanced explicitly. This avoids inventing world motion or heading and does not exercise movement, interaction, network lifecycle or Main ownership.

## Reproduction

Under the existing exclusive runtime lock and unchanged guard, run `prepare.py --stage <fresh owned directory>` then `run.sh <stage>`. The prepared package is local to that stage. Existing cloud SDK/XDG paths and headless Godot are used; no display configuration is changed and no binaries are duplicated in this commit.

## Recorded result

The probe build completed with **0 warnings and 0 errors**. Runtime passed **283 checks**, including 253 current-source PDB checks and actual ActorView idle/material/socket/prop lifecycle behavior. The combined prepare/build/Godot run took **4.52 seconds**, exit 0, peak group RSS 344,540 KiB, with no guard trigger, engine error or resource-leak warning.

This is an idle-only ActorView slice. Relax is retained as a source clip but is not scheduled or given a new production playback policy here. Current Main startup, configured NPC ownership, live interaction authorization, unknown original heading and visual acceptance remain outside this result.
