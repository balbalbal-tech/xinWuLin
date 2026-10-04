# Actual owned loopback raw ingress

This independent .NET module owns real accepted managed TCP streams, actual private pool reservations and one actual raw-envelope parser per stream. The separate executable `GsRawIngressInspect` opens a loopback-only ephemeral listener, connects its own peers, checks that each accepted stream matches its own peer, observes copied unverified envelopes, then closes all local resources before output. It is a **NEW managed composition**, not the native accept/handshake, authenticated session, original Recv, gameplay server or native disconnect.

No original executable/library/Lua is run. No client database or derived authority is used. It calls no application validator, handler, player or world API, sends no handshake/ACK/application response and never promotes a marker or payload to verified/decoded data. `AuthenticationEstablished`, `NativeDisconnectCompleted` and `ServerReady` remain false. The unchanged output envelope also keeps identify/decode/dispatch flags false.

## Exact finite profile

`Recovered_LoopbackIngressProfile` requires all three values explicitly:

- Actual simultaneous connections: **1..32**
- Per-connection envelope and receive-scratch capacity: **6..65,536 bytes**
- Queued unverified envelopes per connection: **1..8**

These are NEW probe budgets, not recovered GS deployment limits. The structural mode is explicitly fixed to four-byte little-endian total length plus one unverified identify byte, the original inspected initial shape. No negotiated mode or native handshake is implied. Standalone Transport still supports its other modes unchanged.

The native rejected/full stream tag is999999. Existing standalone pool capacity1,000,000 can locally allocate raw999999, so this separate profile refuses the colliding capacity before creating the pool or buffers. The old pool remains byte-for-byte unchanged. **Tests open32 real simultaneous accepted streams; no999999-socket capacity is claimed.**

Per-connection queued-byte maximum is `capacity × queued-count`. Owned parser + receive scratch + queued byte-array payload is bounded by `connections × capacity × (queued-count + 2)`, at most20,971,520 bytes. This is a byte-array payload bound, not a measured process/RSS limit; it excludes object/CLR overhead, OS socket buffers and detached outputs retained by callers.

## Ownership and executable behavior

`Recovered_RawIngressOwner` privately constructs the current `Recovered_LinkPool`. There is no public mutable pool or raw state/player setter. A sealed local lease holds the actual handle including pool identity and generation; it is not a login token. Each private entry owns the same accepted socket used for the pool reservation, its parser, bounded queue and receive scratch.

`Recovered_TakeAcceptedLoopbackStream` consumes ownership of the supplied TCP loopback socket on entry, including refusal/exception. Duplicate registration leaves the previously owned stream unchanged. It allocates buffers before reserving/publishing; any subsequent publication exception releases only the local reservation and closes its socket. Endpoint checks do not distinguish a client-side connected socket from an accepted socket. The API therefore explicitly requires a socket supplied by the caller's accept operation; the executable and tests perform real `AcceptAsync` and check both endpoints against their own client. Endpoint continuity is not authentication.

`Recovered_ReceiveAsync(lease, expectedStream)` checks private owner/lease membership, actual current pool identity/generation and the same stream reference before reading any bytes. These guards are **NEW**, stronger than the source's raw-ID range check. A stale, foreign or cross-stream call returns before reading or altering parser state. Only one read per connection can be in flight; no background reader, timer or hidden task keeps draining sockets.

Each actual managed receive is limited to the parser's current free capacity; the entire returned count must append. Existing raw framing, unsigned bounds and immutable output ownership are reused unchanged. Copied outputs carry a detached actual local origin. Failed validation never becomes an accepted application packet.

Backpressure is deliberately conservative: any existing queued observation stops further socket reads until the caller dequeues it. Buffered suffix envelopes then drain before another read. Count and derived byte bounds are enforced; unconsumed suffix bytes stay in the parser or OS stream. There is no silent resynchronization, unbounded queue or fabricated native Recv return code.

Malformed/oversized headers, EOF, cancellation, transport failure and explicit disposal close the owned managed socket, reset actual parser storage, clear/drop queued references and release only the local slot. A receive in flight owns its scratch until completion, avoiding concurrent buffer mutation during OS I/O; closing the socket wakes that receive, which clears scratch and drops its result. Disposal iterates the private map without a temporary array allocation. Repeated disposal is idempotent; repeated close returns InvalidLease without affecting another stream. Reuse follows the unchanged dense-index order with a newer generation.

Closure discards still-buffered raw bytes and queued unverified observations. `DiscardedBufferedBytes` counts parser bytes only, not queued envelopes, OS buffers or returned outputs. Previously returned immutable envelopes remain caller-owned and unchanged. These are explicit NEW local lifetime policies, **not** native role/exchange/logout completion.

## Primary native boundaries

Pinned GS source revision:5988037fa7f800370581c30c23d3b12a37655a9c. ELF SHA-256:ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. `evidence/primary-source-checks.json` records32 exact instruction spans,14 calls,four original Async vtable destinations and ten bounded function fingerprints, independently checked by `tools/gs_raw_ingress/verify_elf.py`. Exact method symbols were not recovered for the addresses below; nearby objdump labels are not used as names.

- `0x4ab4e6` calls accept at0x4ab5ac, then requires setup0x4a77fe return1 before constructing Async0x4aa182 and initializing0x4aa2ca. Successful initialization transfers descriptor ownership by setting its local to-1 at0x4ab6e6. **This prerequisite is not implemented**; our raw observation probe cannot be called native accept completion
- Event construction writes new flag0x800000 at0x4ab896, stream pointer at event+8 at0x4ab8b0 and clears its local at0x4ab8b4. Pump0x48645e tests new/readable bits separately and calls diagnostic-supported OnConnected0x49c282 at0x48650d
- OnConnected allocates one-based index, writes raw index-1, initializes fields, stores the same connection at record+0 at0x49c4e8 and calls virtual+0x50. Async slot resolves0x4ac03e; instruction0x4ac052 (`48 89 50 50`) writes the QWORD tag at stream+0x50. Getter slot+0x58 resolves0x4ac05e;0x4ac06a (`48 8b 40 50`) reads it
- Full pool tags999999 at0x49c30a. Pump narrows returned tag to32bits at0x48659c, checks999999 at0x4865a2, then calls range helper0x48e932. That helper only tests signed0<=rawID<capacity; it does not prove active slot or same-stream ownership. Source rejected streams are released on a later readable path; the probe's immediate refusal close is NEW
- Native receive slot+0x38 resolves0x4aab84. The existing parser stops at raw envelope extraction before identify/decode. The supplied NOP wrapper at0x4ad130 remains an unresolved compatibility boundary, never a successful plaintext decoder
- Async release slot+0x10 resolves0x4aa144. It calls atomic decrement0x4a39da on stream+0x20; the exact `lock xadd`/decrement sequence starts0x4a39e9. Only resulting zero calls0x4aa62c, which runs cleanup0x4aa50e then deletes the stream. Cleanup calls descriptor-close helper0x4a7086 and sets descriptor+0x28=-1
- Full native0x49c00e removes an index and invokes unresolved role/exchange functions before capturing/clearing/returning the stream at0x49c20f/0x49c25e/0x49c276. Wrapper0x4863e4 then releases that returned pointer. Our local dispose never claims this native sequence ran

Source static proof and managed runtime proof remain separate. Existing callback/session reports remain authoritative about unsupported setup, decoding, gateway trust, attach, entity ownership, arbiter and handler boundaries. No fake session transition is added.

## Validation and limits

Recorded current runs are under `evidence`. The managed suite covers13 scenarios,109 actual socket pairs per run and32 simultaneously owned streams, exact pool initialization/reuse, private generation/pool identity corruption rejection, cross-stream/foreign/stale rejection before byte consumption, all16 split positions of a representative envelope across two interleaved peers, copied-output survival, coalesced input larger than the parser, all queue limits, malformed unsigned totals, minimum/maximum capacities, EOF, cancellation, in-flight disposal and retained actual buffer clearing. Tests accumulate partial reads and do not assume TCP send boundaries.

The standalone CLI subprocess suite checks four successful profiles (including32 actual peers/640 raw envelopes), sixteen argument refusals and broken output. Ten compiled behavioral mutants are rejected. Static tests cover every new instruction/call witness, each vtable slot/function boundary, wrong ELF, dependency pins and forbidden application dependencies. Unchanged Connections/Transport/Network suites pass69,877 /704,616 /7,767,618 assertions; unchanged callback/session evidence suites pass12 /19 tests. Earlier missing sparse-staging fixture failures were fixed by copying unchanged original evidence before the recorded successful regression run.

No deterministic allocator/OOM or OS-descriptor-exhaustion injection is claimed. No public listener, native-authenticated client, non-loopback network, original deployment capacity, real-world session state, full native disconnect, world activation or complete server startup has been tested. Full clean parent-server integration is the integrator's separate check.

## Reproduce

Use existing .NET8 and Python3, with `GS_ELF` pointing to the pinned input as data. The unchanged ELF reader defaults to `tools/gs_network/verify_elf.py`; `GS_NETWORK_VERIFIER` can point to that exact dependency in isolated staging.

```
bash tests/GsFoundation.RawIngress/run-tests.sh
python3 -B tests/GsFoundation.RawIngress/run_mutations.py
dotnet runtime/gs-foundation/raw-ingress/bin/cli/Release/net8.0/GsRawIngressInspect.dll --connections 32 --capacity 64 --queue 2 --frames 20
```

No NuGet dependencies or original/native loader are used. All build output is under ignored repository-root runtime, outside server's source glob. Default tests do not overwrite frozen evidence. `dependencies.json` pins unchanged runtime modules and reader; `regression-dependencies.json` pins the exact unchanged old test/fixture files used. The parent-only merge whitelist excludes dependency copies, build outputs and mutants. Existing historical entrypoints, shared protocol and client remain untouched.
