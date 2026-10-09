# Explicit cold-reload response recovery

This is a small NEW recovery-policy follow-up to the default-disabled path client. It changes one production file, `PathMovementClientSession.cs`, and does not enable path movement or quest 283. The predecessor's 27-file frozen package is unchanged.

## Failure and fix

The published Host-wide recovery gate takes precedence over the path-specific gate. After a durable replacement whose in-memory publication fails, its standard `Op.Result` carries `business_cold_reload_required`. The older client recognized only `path_authority_unpublished`: negotiation/command failures chose ordinary resynchronization, while a heartbeat error was not consumed and the client continued heartbeats.

The fix recognizes exactly those two fatal codes. A heartbeat failure is consumed only while Active, for opcode Heartbeat and a currently pending heartbeat request ID. Unknown errors, foreign IDs, wrong opcodes, already-acknowledged requests and prior-epoch requests cannot trigger this fatal path. Ordinary business errors retain their existing recovery behavior. The existing sticky ConnectionRequired state and BusinessMain physical-GameConnection fence then clear prediction, block fallback/retry, and require fresh connection/authority recovery. No schema, opcode, Host, shared-code, renderer, animation or production-default change is included.

## Executed evidence

Tests used the actual source combination now published through `449d0fea7514b53de08d8546026c188625fe3614`: HUD/audio, Host recovery gate v2 and Atomic v2, plus the preceding path client and this one-file fix. All 365 declared server/dependency/test source inputs and 47 composed client/HUD/candidate files were checked. This is fresh new-Host execution, not reuse of the earlier 0e Host logs.

The exact same final tests against the predecessor session produced **185 checks, 19 failed expectations**; the fix produced **185 checks, zero failures**. Original preliminary six-scenario evidence (134/12) was retained locally, then the final suite added correlation guards and the successful-ACK-before-fault case. Red and green logs are deliberately separate.

Seven real production TCP scenarios explicitly enable path only in the isolated fixture:

1. Initial negotiation after the real publication fault.
2. Intent after the fault.
3. Heartbeat after the fault.
4. A successful heartbeat ACK is received, the Host then faults, and the next one-second Poll uses a new GUID heartbeat and consumes the fatal reply.
5. Accepted queued before socket write, then faulted.
6. Accepted paused after the optimistic outbound check, then faulted.
7. Fault inside the path command after shared movement execution.

Each uses actual newly registered/created ordinary characters. The fault performs a real durable replacement with an identical valid snapshot and then throws at the publication boundary. No earned reward or quest completion is fabricated. Queued unsafe path frames are suppressed; a new socket cannot log in to the still-faulted Host; connection-only exit stays safe; only a genuinely cold-loaded Host admits a fresh authenticated path session. The test does not claim that already-written network bytes can be recalled.

Correlation guards cover wrong ID/opcode, success replies, ordinary errors, duplicates, acknowledged old IDs, old-epoch IDs, no resend after fatal, and ordinary invalidation not downgrading the barrier. Historical acknowledged heartbeats remain ignored: the next fresh pending heartbeat observes a newly occurring failure.

Final composed verification also passed:

- Complete client, default analyzers: 0 warnings, 0 errors.
- Actual portable path-client regression project: 9,186 checks.
- Actual portable cold-recovery project: 185 checks.
- Headless Godot + new Host TCP and existing labeled controller injections: 68 checks.
- Legacy snapshot probe: 432 moving frames, 0 zero-displacement frames, 0 wrong-idle frames, settled at rest.

Byte-for-byte raw logs, frame data, inputs and final source/binary hashes are in `evidence/`. Processes exited and the isolated listener closed. Godot's existing controller fault-injection cases do not constitute a complete UI logout/relogin test; the new durable-fault scenarios exercise actual transport and the production pure session with an injected clock. The new `business_cold_reload_required` code was executed through the production pure-session drain over actual TCP; the Godot BusinessMain strict ActionResult decoding/dispatch path was independently inspected, not separately exercised with that new code. No rendered visual acceptance or original-client parity is claimed.

## Reproduce

With the repository's existing SDK/native prerequisites and `MAPS_S_PAK` configured:

```sh
dotnet run --project tests/PathColdRecovery/PathColdRecovery.Tests.csproj -- "$PWD" "$MAPS_S_PAK" /tmp/path-cold-result.json
dotnet run --project tests/PathMovementClient/PathMovementClient.Tests.csproj
```

Use the previously documented explicit QA Host flag and `PathMovementTcpProbe`/`MovementTcpCadenceProbe` for engine regressions. Red reproduction replaces only `client/World/PathMovementClientSession.cs` with the predecessor commit's file; never replace the server or test sources when comparing red/green.

## Remaining activation gates

This closes the demonstrated cold-error classification/HB gap. Production path remains disabled. NPC auto-approach, ordinary FreshAuthority display behavior, source turn-time/keep-distance/special-motion details, full UI interruption flows and rendered visual acceptance remain separate activation work. Atomic 283 is compiled into the tested Host but remains unregistered; this report does not claim a staged-skill/quest-283 gameplay transaction run.
