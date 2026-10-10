# Real C1 Client–Host acceptance

On 2026-10-10, one newly built Client completed **174 actual checks** through a normal `BusinessMain`, its real `GameConnection`, the original retained controls and one local production Host. Four new QA files are added over `36afc86aabf24d750adaaa84e98f37a585cd7362`; this batch changes no production file.

The continuous flow was registration, creation, selection, original town native Ready, the NPC's four saved grants and departure, original map105/five-monster native Ready, 1,245 learned skills across 26 server pages, original panel binding of GS78 level1, one original HUD cast, saved Damage50 with HP/resource/revision checks, test return to the original town/refill, character leave and logout. Equipment and potion **grants** do not establish backpack, equip or potion-use controls.

The business stage took 73.244 seconds; the complete verification took 205.191 seconds including separate identity checks and inter-stage gaps. Both application processes exited0. Final ownership verification reported kernel ECHILD; an independent PID/start-time comparison found no matching survivor. Client/Shared and all14 Host/test-harness metadata results were byte-identical before and after; all3,194 bound files remained unchanged.

This was headless native-node/controller/TCP acceptance. It does not establish pixels, original sound, original skill effect/animation parity, the C2 backpack flow, a cold reconnect after return, or injected rejection/disconnect behavior. GS78 is an explicitly supported sword proxy. `METRICS.json` reports observed sampling gaps; resource sampling is not a hard-real-time guarantee.

## Files and privacy

- `RESULT.json`: deidentified actual assertions and scope.
- `METRICS.json`: actual execution-stage durations and unchanged guards.
- `SOURCE_IDENTITIES.json`: exact four new QA inputs and460 compiled Client/Shared handwritten source checksums, plus original Host project sources.
- `PRODUCER_IDENTITIES.json`: actual PE/PDB/native identities, runtime-loaded MVID and before/after evidence hashes. These identities describe this execution; a future rebuild needs its own identity checks.
- `RESOURCE_IDENTITIES.json`:1,432 original repository-relative inputs and the separately supplied `maps_s.pak` identity. It includes explicit branch reserves; listing a file does not assert that every reserve was read.

No binary, original resource payload, account, character/operation identifier, save, raw application log, temporary download URL, private runner or authorization record is included. Plaintext random test credentials were held in client variables and original input controls, then sent through normal registration to the local Host. The Host performed its normal private account/save persistence; those files are excluded here. Private raw receipts are represented only by their hashes.

## Original source build and entry contract

These are standard source entry instructions, not a separately executed portable automation wrapper. The recorded acceptance used the exact producers above under an isolated bounded process supervisor. No new wrapper PASS is claimed.

Prerequisites: the repository at this batch's commit; exact original inputs in `RESOURCE_IDENTITIES.json`; .NET8 SDK, Godot4.6.3 mono, the verified source-built `libbusiness_lua.so`, and the original maps package. Use a fresh ordinary source checkout and private writable output directories. The existing project references resolve GS foundation sources under `server/GS`; do not execute an original GS program.

Build the Client and original test Host from repository root, one at a time. The Client needs the normal Godot SDK package configuration; the original Host uses its repository-local package-source configuration:

```sh
dotnet build client/Jianxia2.Client.csproj -c Debug --disable-build-servers -m:1 -p:UseSharedCompilation=false -nodeReuse:false
dotnet build tests/CombatTestHost/CombatTestHost.csproj -c Release --disable-build-servers -m:1 -p:UseSharedCompilation=false -nodeReuse:false --configfile tests/CombatTestNuGet.Config
```

Validate each new PE/PDB association and its exact handwritten source checksums. A changed checkout or producer is a new acceptance, not the recorded174 result. The Client runtime is the project's `.godot/mono/temp/bin/Debug` output. `CombatTestRuntimeProducer` checks the loaded assembly's MVID against that current project DLL before the scene can report success.

Set `NATIVE_LIBRARY_DIRECTORY` to the verified native library directory before launching any Host. Under a bounded owned-process supervisor, start the original Host entry:

```sh
export LD_LIBRARY_PATH="$NATIVE_LIBRARY_DIRECTORY${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
dotnet tests/CombatTestHost/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll --live "$ROOT" "$MAPS_S_PAK" "$NEW_HOST_OUTPUT"
```

`NEW_HOST_OUTPUT` must not already exist; `LiveHost` creates its own `private-save` and uses the system clock and port0. Wait at most30 seconds for complete `ready.json`, and validate its integer port, `testMode=true`, `clock=system`, `save=private-save`, and policy `new-source-monster-single-impact-five-models-v2`. Read the actual port from that file; do not assume a fixed listener.

Start exactly one Godot client in the same bounded run:

```sh
COMBAT_TEST_C1_LIVE_OUTPUT="$NEW_CLIENT_OUTPUT" \
COMBAT_TEST_LIVE_HOST_OUTPUT="$NEW_HOST_OUTPUT" \
"$GODOT_MONO" --headless --max-fps 60 --path "$ROOT/client" \
res://QA/CombatTestC1LiveProbe.tscn -- --business-port "$ACTUAL_PORT"
```

The separator before `--business-port` is required by normal `GetCmdlineUserArgs`. Use isolated writable HOME/XDG/TMP directories, one CPU, and the recorded guards. Remove inherited demo/test/screenshot overrides. Do not set an account/password in command arguments, environment or logs. Do not bypass native Ready, inject inbound state or issue a second RPC driver.

The joint stage has a480-second total limit including readiness. The original Host independently retains its eight-minute internal stop deadline; its exact internal timer-start instant was not observable. Original QA local8/30/60/90-second waits remain unchanged. Metadata stages are limited to180 seconds, with30 seconds after verified process release between stages. Startup requires4,096MiB available memory and2,048MiB free disk; runtime floors are2,048MiB memory and1,024MiB disk, with combined owned RSS at most3,072MiB.

On success the scene writes its private result, then `complete\n` to `stop.request`, then its terminal marker and quits. The terminal `COMBAT_TEST_C1_LIVE PASS checks=N`, every ordered `PASS COMBAT_TEST_C1_LIVE` line and the result's assertion array must agree. Require current runtime MVID/SHA, all native/return/logout booleans, seven unique ordered send intents, both exit codes0 and unchanged before/after PDB/source identities. A complete result and stop file can precede process exit; allow at most15 seconds from first stop-file observation for both owned processes to exit. A transient valid prefix of `complete\n` is not itself success.

On any error or timeout retain the first failure and private evidence, stop only the owned processes and confirm release. Never automatically restart the client or replace/replay a transmitted operation ID. Missing or ambiguous replies remain uncertain outcomes. Do not publish the raw result, operation-fences file or private save.
