# Receive dispatch lifecycle boundary

Baseline: published HP commit fa5de83e228d10a44b7104e17c1cb49b00724848. Isolated working source is derived from its sealed owner-hp-wire-candidate source. Production scope is only GameConnection.cs and MobileBootstrapClient.cs. No movement/AOI semantics or wire format changes.

## Verified gap

Original jian2Code Session.Update checks IsRunning before every dequeue; Session.OnDisconnected sets Disabled. KConnection.Close atomically deactivates and invokes OnDisconnected. RPCSession interrupts pending RPCs; GameSession disables MoveProver immediately, then schedules the main-thread Reset/IsInWorld cleanup. Reset clears receive and fragment queues. Thus receipt of a packet before disconnect does not guarantee later dispatch after the session has become Disabled.

The current facade checked Notices only at Pump entry, then checked only Phase != Failed for each queued packet. The transport's receive loop can cancel and enqueue a notice during a callback without changing facade Phase. Remaining queued packets would therefore dispatch in that same Pump after known transport retirement. This is a confirmed code path; the runtime regression will deterministically exercise it with two real server-produced 85 frames and a first-frame callback that waits until the real reader observes EOF, invalid header or truncated body.

## Implementation

TakeIncoming owns only the narrow transport lifecycle gate: check cancellation, client presence/Connected and pending notices, then dequeue one packet. Return Empty, Packet or Closed; Empty must not retire the session. ReceiveLoop's existing cancellation/notice finalization uses the same gate. No user callback runs under the gate. A packet already admitted before close can finish; prefix state is preserved. The next admission is closed. This is a bounded packet-admission linearization, not a promise to roll back an in-flight callback.

Pump captures facade connection generation and stops if a callback replaces it. Every next packet uses TakeIncoming. A Closed result uses the existing Disconnect path, retiring map/creation/clock/control state and clearing queued packets. The old Pump must neither consume nor retire a replacement connection.

## Map and GS limits

Original handlers 43/44/42 implement leave/load/enter on the same session; 43 cleans movement and spell buffs, 44 selects the new map or the same-map load path, 42 creates a new instance. They carry no modern epoch. Existing managed scope guards and load45 cancellation remain unchanged. This patch does not add unrestricted map switching, new maps, or claim to identify arbitrary late same-connection packets by GUID alone.

The retained GS 4e72c0 data-event queue is a different queue: flag10/40 delay and typed removal/save routing remain required; type0 calls mandatory PrepareRemovePlayer. It does not establish TCP teardown, save completion or permission to discard native pending business work. No socket shutdown is mapped to fabricated native cleanup or ACK.

## Tests and status

Prepared: three deterministic mid-Pump fault modes, same-facade replacement generation isolation, idle-live preservation, real socket partial header/body and FIFO, EOF/local-close admission. Production changes are not yet compiled or claimed PASS. SDK execution awaits exclusive slot. Regression suites will include HP admission, transport, disconnect and map isolation; no original native execution.

Facade operations (ConnectAsync continuation, Pump, callbacks and public world/control methods) retain their existing single owner/main-thread precondition. This change does not make the entire facade thread-safe. Only transport receipt/closure crosses worker threads. All current transport notices are closure/failure notices; informational notices are not introduced.

Runtime concern: TcpClient.Connected reads Client, which returns null after disposal, then null-coalesces to false. Socket.Connected checks its nonblocking-connect flag then reads cached state; this connection uses completed ConnectAsync, not pending synchronous nonblocking Connect. The actual installed .NET 8.0.31 getter IL and 128 concurrent dispose/read trials are included in test output. Primary source comparison: https://raw.githubusercontent.com/dotnet/runtime/v8.0.21/src/libraries/System.Net.Sockets/src/System/Net/Sockets/TCPClient.cs and https://raw.githubusercontent.com/dotnet/runtime/v8.0.31/src/libraries/System.Net.Sockets/src/System/Net/Sockets/Socket.cs . The former is explicitly a comparison tag, not falsely labelled the installed runtime; actual getter IL is retained for that identity.

## Independent review C1 and v3 correction

The v2 four-file snapshot is historical. Reviewer found that an admitted85 property callback could successfully replace the connection and then throw a caught InvalidOperationException/InvalidDataException. That bypassed HandleWorld's normal-return ownership check; the old Pump catch unconditionally called Fail against the replacement. This was a genuine candidate defect discovered in the frozen v2 snapshot.

V3 checks captured pumpGeneration before handling the error; if retired, it returns from the old Pump without failing the replacement. Same-generation exceptions retain the existing Fail behavior. Tests cover both exception types after successful real-socket replacement and both without replacement. They assert the old raw write is visible inside the callback, but a throwing callback does not increment AppliedMessages (which increments only on normal return). The replacement packet stays queued until the next Pump, which still rejects its deliberately unknown opcode. No exception caught by Pump's existing filter is allowed to fail the replacement owner.

This supersedes the initially successful v2 regression runs; final v3 validation is rerun, not inferred from v2 results. The new negative drop-stale-error-guard must compile and fail the replacement-then-throw assertion.
