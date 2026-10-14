# Native mobile3/4 enabled end-to-end (2026-10-14)

## Actual feature

The experimental mobile Godot entry now explicitly enables native3/4 probing. An opted-in MobileBootstrapClient sends an empty3 on its ordinary Pump when the source strict elapsed>1000ms condition is met and no native request is pending. The production Host replies with4 containing its existing injected TimeProvider's signed Unix milliseconds. The facade installs the source-shaped wall-clock offset, records full observed latency, and exposes diagnostic presentation. BusinessMain passes that presentation to the existing HUD timeLabel (UTC and milliseconds); its layout is unchanged.

This is actual Host/facade TCP functionality, not only a codec. Existing JSON1400/1401 remains the sole safety/session watchdog. Native4 never clears that pending request or authenticates a session. Native3/4 itself introduces no retry, timeout, periodic thread or disconnect rule. Native clock data does not influence tickets, saves, gameplay, GS frames, movement authority or native6/7.

## Source facts and deliberate NEW boundaries

Original jian2Code28a9d045635b830e32b03ef55364de13c1c4f6d8 starts TestLatencyTime from the connection event, without a client auth/selection/map gate. It resets lastSend to0, sends only when nonpending and monotonic-lastSend>1 second, and while pending only grows displayed latency. The4 handler reads signed I64 Unix milliseconds, assigns AppTime's offset, then refreshes full RTT. The source property's getter returns seconds; the wire setter consumes milliseconds. Disconnect stops the GameSession coroutine group. Original3/4 has no nonce.

The reconstruction's explicit adaptations are:

- enableNativeClock is a NEW constructor opt-in, default false for existing JSON-only diagnostic/fixture consumers. The real BusinessMain experimental mobile entry explicitly passes true; this is not a test-only activation.
- The normal facade Pump supplies scheduling opportunities instead of reproducing Unity's0.033/1.01-second coroutine yields. The existing injected monotonic provider supplies the clock domain; lastSend remains0. At1000 no send, at1001 send. If that clock is already greater than1000 at connection, a first probe can occur immediately. This is not an exact1Hz or one-second-after-connect promise.
- Native owner lifetime is ConnectionGeneration, not authentication generation, map scope or movement token. Login, selection, loading, enter, leave and logout on the same socket preserve it. Disconnect/failure clears it; reconnect binds a new generation.
- Only live mobile-profile peers gain NEW permission to send3 before authentication. The source proves client intent at connection, not the original server's permission matrix. A nonmobile Host gains no native3 handler.
- Outbound4 is connection-only only for Peer.MobileBootstrap. It still traverses existing rate/channel budgets, close/recovery/travel latches and serialized write checks. It is not recoverySafe/travelSafe, and no arbitrary legacy packet becomes actor-free.
- A valid unsolicited4 with no pending native probe is ignored by the adapter, a NEW restriction relative to the source's unconditional consumer. Malformed4 still fails closed. This is not replay authentication: a duplicated old4 arriving during a later pending probe on the SAME socket cannot be distinguished. Reconnect generation isolation does not fix that native wire limitation.
- UTC in the diagnostic HUD is deliberate: opcode5's timezone/start-time configuration is not enabled. Out-of-range presentation timestamps produce a bounded display message; no timestamp is fed into business state.

## Handler and writer path

TryHandleMobileProfile recognizes3 before the JSON-control/metric/45 branches, checks exact-empty payload with the existing codec, snapshots GetUtcNow().ToUnixTimeMilliseconds once, and queues EncodePong through the ordinary SendMobile/Peer.Enqueue path. The mobile outbound allowlist admits4; the peer-specific connection-only classification prevents preauth4 from being silently dropped by actor ticket filtering. All other actor authorization remains unchanged.

The facade's opt-in binary4 branch decodes once, updates only MobileNativeClock, and returns without consuming JSON control correlation. Native3 uses GameConnection's existing serialized, generation-captured binary send with connection cancellation, deliberately without map cancellation.5/6/7 remain forbidden. The earlier pure clock-contract test's generated host predicate snapshot was updated to reflect the deliberate4 outbound addition; its old evidence remains a historical codec-only milestone.

## Validation and negative controls

MobileNativePing runs the actual production Lua-backed Host, GameConnection and facade over loopback TCP, with isolated fresh saves and an injected server clock. It checks strict threshold/pending state, exact Unix-millisecond response before auth, offset/full RTT, real register/create/select/load/enter/leave/logout/reconnect, mutual JSON/native pending independence, unchanged JSON timeout, old-socket isolation, malformed3 and every malformed4 prefix/tail, unsupported5/6/7, nonmobile behavior, recovery suppression and existing60-request budget.

Three intentional production-source mutations must fail the same real E2E test:

1. Remove the mobile-only connection-level4 exception: no preauth response reaches the writer/test times out.
2. Send Unix seconds instead of milliseconds: exact server-time assertion fails.
3. Clear JSON keepalive when native4 arrives: independence assertion fails.

Mutation source hashes, exact expected failures and original logs are retained. Final green runs restore the actual overlay before execution. Legacy/default-mode client/control/presentation regressions and the previous pure clock225-check test are run with the final source. The complete Godot client is separately compiled in Debug and ExportRelease, and source wiring assertions verify the actual entry and unchanged HUD arrangement. Compilation is not a claim of rendered visual acceptance. No original Unity or GS binary is executed.

## Reproduction

The docs retain the exact validation scripts, source/DLL pins and logs. In a prepared source tree, build tests/MobileNativePing/MobileNativePing.csproj and run its Jianxia2.BusinessHost.Tests.dll with three arguments: source root, maps_s.pak, and a fresh output directory. The existing Lua/native test dependencies and offline Godot SDK are the same previously verified project toolchain. No user save is modified.

## Diagnostic clock boundary

The timestamp and offset arithmetic deliberately retain unchecked signed 64-bit behavior. Display catches an out-of-range calendar timestamp; these diagnostics do not validate a trusted clock or correct overflow. Local wall-clock adjustments can change the displayed estimate, while scheduling and pending/RTT use the separate monotonic provider. A provider that violates its monotonic contract can produce negative RTT; no rollback correction is claimed. No time value here drives combat or movement proofs.
