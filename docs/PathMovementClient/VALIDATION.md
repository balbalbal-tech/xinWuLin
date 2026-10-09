# Client path seam validation — 2026-10-09

## Tested composition and result

Client/shared input is published main `7aded5c9493961b1cc912b6a679a4cbb02c1d46d` plus this default-disabled client seam. This includes the east-storage 17-NPC contract, the 283 read-only prerequisite slice, published source-path math/oracle, formal 0e path shared files, and all 22 verified audio-slice files. The modified existing client files retain exact unchanged preimages from north-storage 5579. No HUD candidate or unpublished quest/server logic was mixed in.

The actual TCP server was the author-tested Host binary recorded in the published 0e receipt: SHA256 `512e32d6624a51884c3c0e0ce2ca894b7cf10414aafffe5d1a751d99fdd96a6f`. It was explicitly started with `--enable-path-movement-qa` for this isolated run. This is not evidence for another Host binary or an untested combination of later features.

Final checks passed on the connection-fence revision:

- Whole client, default SDK/Godot analyzers: 0 warnings, 0 errors.
- Actual portable `tests/PathMovementClient/PathMovementClient.Tests.csproj`, referencing the newly built formal shared project: 9,186 assertions.
- Already-published source-vector math/oracle rerun: 9,060 assertions, 3,017 geometry cases, all four branches. Its published files are unchanged.
- Headless Godot + actual `GameConnection`/Host TCP: 68 checks. Real actor/map/camera loaded, with 17-NPC world validation.
- Unchanged legacy snapshot TCP probe: 432 moving frames; 0 zero-displacement frames while the server moved; 0 erroneous idle frames; settled at rest.

`evidence/` preserves raw build/run logs, frame data, exact staged inputs and a post-run check that all compiled owned source/test files and the published math/shared dependencies remained unchanged. The low-memory source-link harness also passed 9,186, but the published primary evidence is the actual portable project. The first full build failed only on a new-code `NavigationMesh` namespace ambiguity; its original log is retained and the ambiguity was fixed by explicit aliases before both successful groups.

## What the 68 engine/TCP checks establish

Actual transport cases: newly registered/created ordinary character; deliberately discard the first Negotiated reply; time out without entering legacy; acquire fresh idle authority and renegotiate a different epoch; ignore the old negotiation. Delay route acceptance to verify local motion starts before acknowledgement. Withhold path authority while still receiving heartbeats to verify the 500 ms prediction freeze, block stale retargeting, then resume on a valid cursor. Stop locally, receive the authoritative stop, reject late acceptance, preserve locomotion continuity, and follow the actor with the camera in the same frame.

Explicit client-only fault injection additionally covers a reset arriving before its legacy snapshot, stale snapshot rejection, active-view retirement, and the connection-level fatal barrier. It calls real BusinessMain packet/lifecycle methods with injected state over real live connection identities: immediate fatal latch, no new session sends, pose held against stale snapshots, same-socket character/authentication-counter changes cannot unlock, a rebuilt AdventureView remains frozen, and a separately opened physical TCP connection has a different recovery identity. These injected packets never enter the Host/store. This is not a full UI click-through Logout/Leave/relogin test, nor a real storage-publication fault test. Already queued transport bytes are not claimed to be unsent; the Host's fatal gate rejects them.

## Reproduce

Use the repository's existing .NET/Godot and Lua-native prerequisites. From repository root:

```sh
dotnet run --project tests/PathMovementClient/PathMovementClient.Tests.csproj
dotnet run --project tests/SourcePathCorrection/SourcePathCorrection.Tests.csproj
DOTNET_GCHeapHardLimit=0x08000000 DOTNET_gcServer=0 dotnet build client/Jianxia2.Client.csproj \
  -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false \
  '-p:CscEnvironment=DOTNET_GCHeapHardLimit=0x80000000'
```

Build the formal business Host and start an isolated instance using a new writable data directory and existing `MAPS_S_PAK`/native-library configuration:

```sh
dotnet server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll \
  --business-data server-business/ModernLua/data/npc-learning --maps "$MAPS_S_PAK" \
  --data-dir /tmp/jianxia-path-qa-save \
  --adventure-navigation server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz \
  --port 19571 --enable-path-movement-qa
PATH_TCP_PORT=19571 PATH_TCP_OUTPUT=/tmp/jianxia-path-qa \
  "$GODOT_BIN" --headless --audio-driver Dummy --max-fps 60 --path client res://QA/PathMovementTcpProbe.tscn
MOVEMENT_TCP_PORT=19571 MOVEMENT_TCP_OUTPUT=/tmp/jianxia-legacy-qa \
  "$GODOT_BIN" --headless --audio-driver Dummy --max-fps 60 --path client res://QA/MovementTcpCadenceProbe.tscn
```

The compiler used a 2 GiB heap cap; MSBuild used 128 MiB. Host and engine ran after compilation, not concurrently with it. No video was recorded.

## Acceptance limits

Both production defaults remain off. These results accept a bounded direct-ground movement integration seam, not activation of ordinary gameplay. NPC auto-approach sequence ownership is still an activation blocker. Source turn-time consumption, keep-distance, attachment/off-mesh/ride/special motion, MoveProver reporting and dynamic speed/opcode 56 mapping remain unported. Original Run's field-9/prototype multiplier remains unresolved and unchanged. There is no rendered visual acceptance, full UI logout/relogin acceptance, whole-gameplay parity, or unpublished-state storage-fault acceptance in this report. User-accepted 701 locomotion assets, loop data, playback rates and default snapshot behavior remain intact.
