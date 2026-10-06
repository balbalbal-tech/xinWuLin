# Wanted lifecycle host verification

This suite uses actual authenticated loopback TCP, the real `BusinessServer`, its
serialized background scheduler, and the pinned officer/accept/cancel/timeout Lua
sources. It imports explicit isolated player state, without importing an assigned
target, warrant, random result, timer or region resource. The test clock and
trusted movement seam exist only in the friend test process; no client opcode can
set a task, map, clock, random result or target identity.

Build `WantedLifecycleHost.Tests.csproj`, then run its DLL with:

```
npc-data maps-pak lifecycle-data fresh-report-output
```

Use `server-business/ModernLua/data/npc-learning` as NPC data and
`server-business/Online/WantedQuest` as lifecycle data. Set `LD_LIBRARY_PATH` to the
verified native Lua bridge directory. Reports contain scenario names and assertion
counts; isolated passwords and saves are deleted when the suite ends.

The host tests cover real source acceptance and selection, owned warrant and
resources, request replay/authority boundaries, source cancellation, online/offline
wall-time expiry, typed pushes, expired ticket denial, durable reopen, save failure
prefixes and background-fault disposal. Map tests prove a trusted movement is
recorded before source arrival dispatch, survives persistence/admission failures
and departure/reopen, and never arises from existing target-map residence or a
failed movement. Source `CreateNpc` remains an explicit unsupported boundary.

## Real Godot production-controller test

After building the host and client, run:

```
python3 tests/WantedLifecycleHost/run_godot_live.py \
  --dotnet /path/to/dotnet --godot /path/to/Godot \
  --native-directory /path/to/native --maps /path/to/maps_s.pak \
  --output /new/report/directory
```

The default runs independent `cancel` and `expiry` fixtures sequentially. Each uses
random ephemeral account names/passwords in a mode-0600 configuration inside a
mode-0700 temporary directory. The production Godot controller logs in, selects
its actual owned actor, opens the source officer menu and accepts by opaque option.
The expiry fixture checks the actual accepted server state before honoring a local
file signal that advances only its host-owned clock by 1801 seconds. The running
server scheduler owns dispatch and pushes; the client sends no clock command.

Both modes check source terminal task/inventory/reputation changes, return to the
canonical business wallet, logout/reconnect and reread. The fixture then closes
the host, opens a new persisted-store owner, verifies the terminal disk state,
and deletes configuration, signal and save files. Raw controller output stays in
the temporary directory; exported reports remove opaque dialogue/session tokens.
Source and binary hashes are recorded before the run and checked afterward.

This is headless production-controller and real-host verification. It does not
prove original GS execution, native timer units, genuine UI/assets/fonts/models,
manual mouse input, an actual wanted NPC, world combat, kills or drops. The new
1800-wall-second offline-capable timer policy is explicit.

## Recorded final verification

The final host and Godot client were rebuilt from source with zero warnings/errors.
The host passed 21 scenarios / 464 assertions. The real Godot controller passed
cancel 47 and expiry 43 assertions, including independent terminal disk reload and
private-file cleanup. Its final scripted envelope regression passed 212 assertions.
The affected service and legacy host regressions passed lifecycle 368, turn-in 352,
business/NPC/economy/travel/training 683, wanted dialogue 443, wanted TCP 323, and
turn-in TCP 150 assertions. These runs used the same production host/native hashes.

See `results/verification.json` for suite counts, exact source/assembly/native
hashes, final report paths, clean build results, scope boundaries and cleanup
checks. `results/tcp-final/report.json` and `results/live-release/` are the current
host and real-controller reports.
