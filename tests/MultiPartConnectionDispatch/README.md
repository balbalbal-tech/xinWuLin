# One-reader equipment dispatch

`NewMultiPartConnectionDispatch` is an explicit, optional adapter around the real
GameConnection. It never reads a Stream and never dequeues the public queue. The
frontend's existing sole `ConnectionReceiveDispatcher.Drain` must pass each packet
to `TryDispatch` before unrelated handlers, and dispose this adapter on closure,
owner retirement or scene exit. The active predicate must identify the exact live
owner, not a reusable UI-visible flag. Default frontend registration is unchanged.

Each socket generation may mint one adapter only, even after disposal. A new
session needs reconnect. Write admission and generation comparison share the
GameConnection lifecycle gate; old adapters cannot write on replacement sockets.
Weak receive stamps survive dequeue (ConditionalWeakTable retains no packet) so
fabricated/public-queue packets and old socket replies cannot mint provenance.
The original receiver remains the sole socket reader.

The adapter permits one flight, validates strict Join identity and reply opcode/
request sequence, and never retries. Rejection/unknown results are delivered but
make the adapter terminal. Malformed/unexpected replies, cancellation and the
15-second wait timeout retire the adapter. Retirement does not close another
owner's connection. Commands whose result is unconfirmed require resynchronization;
callers must not infer rollback, especially after Confirm. Timeout is implemented;
this slice specifically exercises cancellation rather than waiting fifteen seconds.

## Boundary

Transport admission is not world authorization or equipment state admission.
The actual lobby handoff must still verify character identity; the equipment
client must still verify root/instance/version/receipt before publishing state.
This adapter is not yet wired into NewConfiguredWorldMain/GameUi, and does not
replace NewMultiPartSelectedClient's Stream implementation. Do not run both on
one stream. No default Host/profile/save migration or account changes.

## Verification

24 checks use real loopback TCP, actual GameConnection/receive dispatcher and
actual protocol code: one reader, single flight, fabricated packet refusal,
request correlation, reconnect, retained old packet refusal, generation-bound
send rejection, cancellation and late reply retirement. The fixture responds with
valid codec messages, not a Host/Store implementation or server-authority claim.

The Regression project compiles the unchanged original JsonReceiveLifecycle
Program.cs and the real connection sources against the verified Shared DLL.
All 44 original lifecycle checks pass. It intentionally avoids an unnecessary
Host project reference; no Host functionality or substitute host is involved.
Both projects run serially under the original lock and unchanged
120-second/1024-MiB total/768-MiB process guard. No Godot or full Client/Host build.

### Unified client state follow-up

JoinDispatchedAsync now feeds the existing equipment state machine through this
adapter, without a second reader. The same client still offers the exclusive
Stream entry for non-GameConnection callers. The component includes the real
state class and its dispatched partial; 30 loopback checks now include accepted
state adoption and terminal OutcomeUnknown preservation. The earlier 44-check
receiver regression remains historical evidence from the preceding commit;
receiver code did not change in this follow-up. Actual Godot/Store integration
is recorded separately in tests/MultiPartBagNative.

### Formal lobby handoff to state (explicit, not mounted by default)

`JoinLobbyDispatchedAsync` consumes the already-admitted NewNamedLobbyHandoff,
sends the exact selection Join once through the dispatcher, validates the reply
and same character, completes the lobby's multipart admission, and constructs
the existing equipment state without another Join/read. The dispatcher must have
been bound at construction to that exact lobby transport-lease object. The caller
must use the same GameConnection as its existing generation-fenced lobby sender
and keep its exact-owner active predicate and sole Drain running.

A wrong lease or repeated handoff fails before consumption/network effects and
does not retire the first live client. A failure after consumption retires the
old lobby/adapter; the old lease cannot disconnect a newer lobby owner. Socket
currentness is checked again before publishing state. Dispatched clients now
also report closed when their captured connection generation is no longer current.

The joint component now has 53 passing checks, including real TCP lobby request/
response framing with actual lobby state/codec, duplicate calls both in flight
and after success, foreign ownership and selection retirement before Join reply.
The loopback peer constructs protocol fixtures: this is not a production lobby
Host/authentication or Store integration claim. The prior native/Store evidence
is historical and was not rerun in this slice. Default startup, GameUi and old
saves remain unchanged. A first run correctly threw on a retired handoff; its
negative-test exception filter omitted InvalidDataException. Only that filter
was fixed before rerunning under the same unchanged guard.
