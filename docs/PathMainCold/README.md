# Godot BusinessMain cold-recovery acceptance

Test-only follow-up against main `56f42f5d8d936f24df337b2cc7875c4568168369`. No production source or default activation changes. This supplies the actual Godot incoming-message evidence that the preceding 185-check portable suite and static dispatcher review did not supply.

## Executed result

- Full client with default analyzers: 0 warnings, 0 errors.
- Separate test Host wrapper: 0 warnings, 0 errors.
- Actual headless Godot BusinessMain: **51 checks**, 441 observed frames, zero frames showing ConnectionRequired without its physical connection fence.
- Two actual durable replacements followed by injected publication failures; two refused stale shutdown checkpoints; three genuine cold-loaded BusinessServer/Store generations (Dispose and new instances in the same test Host OS process). Final normal logout completed and every process/listener exited.

The main connection is drained only by the unmodified production `BusinessMain._Process`. Neither the QA driver nor the control socket consumes that queue. No reflection, direct `Handle`, direct `ReceiveFailure`, synthetic incoming `Op.Result`, or direct latch invocation is used. Standard server-generated `business_cold_reload_required` travels over TCP into the real strict ActionResult decoder and recovery dispatcher.

The driver uses normal controller registration, creation, movement, selection, leave, logout and login entry points, plus the existing character-selector button signal. This is controller/scene lifecycle acceptance, not pointer-driven UI or rendered-pixel acceptance. One additional negative assertion directly tries `Begin` with old cached authority and requires false; that assertion does not inject a response or drive the actual recovery chain.

## Real sequences

1. Register/create/select an ordinary character, load the actual map/player/HUD, negotiate through BusinessMain, and receive a successful heartbeat ACK.
2. A separately authenticated real control socket sends Ping. The test-only Host hook performs a real durable replacement with an identical valid snapshot, then throws at publication. The next new heartbeat receives the global cold error through BusinessMain and freezes the player/idle pose on the same physical connection.
3. Attempt ordinary Move/Stop, wait beyond another heartbeat interval, and verify the server sees no new legacy Move, path Intent or heartbeat. A saved old authority snapshot cannot resume the session.
4. Call the real character-leave entry point and wait for its actual server reply; reselect on the same socket and observe rejection while the fence stays locked. Start actual Logout; the pending logout/authentication reset cannot clear the fence. Only the actual Logout reply retires that physical connection.
5. The test wrapper disposes the faulted Host without checkpointing stale memory and cold-loads the saved state. A fresh physical connection authenticates, selects the character, obtains fresh authority and negotiates a new session.
6. Repeat with a normal movement entry point whose actual path Intent triggers publication failure after shared movement execution returns and before the path reply is sent. Repeat the complete leave/logout/cold-restart/login cycle.

The Host trace contains only test request IDs/opcodes and fault-generation events, not credentials. Local account/save files are excluded from the deliverable. The test wrapper is a separate executable under `tests/`; its Ping hooks are not installed in the production Host. Only the explicit QA scene sets `PathMovementEnabledForQa`; shipped scene/profile defaults remain off.

## Reproduce

With repository SDK, native prerequisites, `MAPS_S_PAK` and `GODOT_BIN` available, build the client and `tests/PathMainColdHost/PathMainColdHost.csproj`. Use a fresh writable output directory. Start the wrapper with repository root, maps package, output directory and a free port, then run:

```sh
dotnet tests/PathMainColdHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD" "$MAPS_S_PAK" /tmp/path-main-cold 19575
PATH_MAIN_COLD_OUTPUT=/tmp/path-main-cold "$GODOT_BIN" --headless --audio-driver Dummy --max-fps 60 \
  --path client res://QA/PathMainColdProbe.tscn -- --business-port 19575
```

Use separate terminals/processes. The scene requests two cold restarts through files in that isolated test directory and requests final shutdown. Raw logs, frames, server trace, source/binary hashes and closed-listener evidence are in `evidence/`.

This closes the demonstrated Main new-cold-code ingress/lifecycle gap. It does not enable path movement, prove full original-client parity, or close the remaining [activation gates](ACTIVATION_GATES.md).
