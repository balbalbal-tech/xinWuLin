# GS session routing, entity gates and ownership: read-only contract

## Result

This slice verifies the **upper-layer call contract**, conditional on the original transport/application input already being supplied. It does not supply that prerequisite. The [NOP decode blocker](../transport-callback-contract/README.md), handshake state, authentication, external services, arbiter and gameplay handlers remain unsupported. Maintained raw envelopes are still unverified and cannot be dispatched.

The important additions to the previous reports are:

- Router numeric return `1` includes silent skips, invalid states, absent associations and downstream declines. It does not report handler execution or successful authentication
- Entity helper `0x4b9eca` reads a raw DWORD at entity `+0x08`; flag helper `0x4d49b8` masks player `+0x8720c`. Their business meanings are not recovered
- Per-packet ordinary entity gating tests `player+0x2fc >= 0`; it does not compare that field with the current link ID. A **separate MainLoop maintenance path** performs a link comparison. Neither fact alone proves complete player ownership enforcement
- The connection clock/deadline previously labelled “units unknown” is now traced to **logical frames**. A different record field uses `time(NULL)` wall-clock seconds. They must not be interchanged

No C# implementation, fake login, default player, callback invocation, socket, native library, GS executable or original Lua execution is added. No actual ticket, session initial value, key, password or worlddb-derived data was read. The 71-handler directory is referenced, not recopied.

## Source, names and scope

Input SHA-256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`, approved `SO2GameSvrD.decoder-verified.elf`. All addresses are native VAs.

Exact dynamic method symbols are absent at `0x486894`, `0x674fc0`, `0x64863a`, `0x663a7a` and the reviewed field/registry helpers. They are identified by addresses, not neighbouring `objdump` symbol labels. “Router”, “entity gate” and “query” are descriptive terms. A future maintained API would use `Recovered_` names.

Original symbols do prove `g_GlobalVariable`, `g_GlobalFunction`, `g_ProtocolProcess`, `_ZTV7KPlayer` and `_ZTV9KObserver`. The five `PlayerBegin` / `PlayerInputPassword` / `PlayerSyncEnd` / `PlayerPlaying` / `PlayerExchangingServer` names are diagnostic strings, not recovered enum declarations. Type predicate slots are proven, but their original method names are unknown.

The fresh verifier checks 15 bounded function fingerprints, 66 instruction spans, 43 direct calls, the five-state table, two type vtables, relevant global relocations, selected framing lengths, an ownership-query branch and the `time` import. It does not load the binary or inspect process memory. Full machine-readable results: [session-routing.json](evidence/session-routing.json).

## 1. Input and route order

`0x486894` receives `(routerObject, rawLinkId:int32, packetPointer, receivedLength:64-bit)` at the observed ABI level. It immediately reads the link record's state `+0x60` and associated player reference `+0x5c` through existing raw accessors. These accessors assume a valid link index/record; this function does not establish generation, current connection ownership or safe bounds for an arbitrary invented caller.

The order is:

1. Extension interceptor `0x4874d6` reads `packet[0]` **before** ordinary application validation or the state switch
2. For opcode `<=0x6f`, it returns `0` to continue ordinary handling
3. For every higher byte, it consumes/skips the ordinary path. Nonzero player reference and length `>5` permit selection of extension candidates `0x71`/`0x72`; all other higher bytes are still intercepted. This is not proof of an existing player object or successful relay
4. Only the ordinary path calls application validator `0x67b834`. The router narrows the supplied 64-bit length to low32 first (`0x486933..0x48693a`)
5. An invalid ordinary frame sets raw record failure marker `+0x58` to `1`, calls disconnect wrapper `0x4863e4` and returns `0`. The wrapper delegates full native cleanup to `0x49c00e`; no maintained equivalent is claimed
6. Valid ordinary frames reach the unsigned state-range check `0..4` and absolute64 table at `0x135b098`

The native interceptor and validator read `packet[0]` without a prior positive-length guard. The existing managed application validator has separately labelled NEW short-input guards. Neither those guards nor this report converts a raw transport envelope into a decoded/verified input. Native callers supply a `KG_Buffer` length; the narrowing is not permission to accept an arbitrary span longer than 2^32 bytes by truncation.

Selected ordinary frame lengths, rechecked directly from the original table: `0x20=5`, `0x21=97`, `0x22=1`, `0x26=6`, `0x5d=1`, `0x5e=33`. No business payload interpretation is inferred from those sizes.

## 2. Numeric function return is separate from dispatch

The machine-readable contract has separate `functionReturn`, `dispatchDisposition` and `authenticationVerdict` fields. The last is always `NOT_ESTABLISHED`.

| Case | Router return | What was actually established |
|---|---:|---|
| Extension intercepted, including an unsupported high byte | 1 | Ordinary dispatcher was not attempted; selected external forwarding may have been attempted |
| Invalid ordinary application length/opcode | 0 | Native failure marker and disconnect path called |
| State outside unsigned 0..4 | 1 | State branch silently skipped |
| State 4 | 1 | No packet action in this switch |
| State 3 with raw player reference equal to zero | 1 | Ordinary route skipped |
| State 1 helper reports no completion/failure, or final sync fails | 1 | No transition to state 2 in those paths; no ordinary dispatch |
| State 2 receives anything other than `0x22` | 1 | State unchanged in this branch, no ordinary dispatch |
| State 3 calls the core wrapper, but a later gate/slot/arbiter declines | 1 | Router does not inspect or report downstream handler execution |

The common return at `0x4874c4` writes EAX=`1`. It must not become `Authenticated=true`, `HandlerExecuted=true`, or a success-shaped login response in maintained code. Entity/dispatcher functions also do not have a recovered boolean result contract to be substituted for this distinction.

## 3. Five branch targets and opaque session operations

| Raw state / diagnostic label | Target | Bounded behavior |
|---|---|---|
| 0 / PlayerBegin | `0x486fb2` | Calls opaque attach helper `0x4880e0`; zero result disconnects/returns 0. Subsequent opaque conditions can write states 0, 1, 2 or 3 and store a returned player reference |
| 1 / PlayerInputPassword | `0x486ba1` | Calls `0x488522`; nonzero completion plus successful `0x488bee` writes state 2. Other outcomes return 1 without ordinary routing |
| 2 / PlayerSyncEnd | `0x486c18` | `0x4880b4` compares only opcode with `0x22`; true leads to state 3 plus bookkeeping/notifications. This helper performs no own length or player-existence validation |
| 3 / PlayerPlaying | `0x486a9a` | Nonzero raw player reference required; special handling and then ordinary core wrapper with alternate-selector 0 |
| 4 / PlayerExchangingServer | `0x4874a8` | No action in this switch; return 1 |

This is not a linear `0→1→2→3` authentication state machine. In state 0, the router contains a special header predicate that can write state 3 after opaque attach processing, alongside other 0/1/2 writes. Its version/security meaning and the external helper contracts remain unaudited. This report does not export a packet recipe or implement that shortcut. The locations of the router's writes are sufficient to disprove a guessed linear flow; they are not standalone permission to execute the transitions.

In state 3:

- Opcode `0x20` first calls `0x487eb6`, which requires exactly five bytes. Its raw player-range check is `1..0x707`; references outside that range can still return 1 while skipping response/bookkeeping. Thus that helper's result is not player authentication either
- The textual `0x73` branch remains unreachable through the recovered ordinary ingress because the earlier interceptor takes every byte above `0x6f`
- Helper `0x49bd14` increments record DWORD `+0x54` for ordinary packets, except `0x26` with its second byte equal to zero. It is a raw wrapping counter, not a timer or named anti-abuse policy
- The core wrapper is called at `0x486b97`, with the original raw association and low32 length. Its outcome is not checked before the router's common return 1

## 4. Registry lookup and entity predicates

Wrapper `0x674fc0` chooses an object registry:

- Selector zero: pointer registry at `g_GlobalVariable+0x12a9e0`, lookup `0x4d4f3c`
- Selector nonzero: registry at `g_GlobalVariable+0x1307a8`, lookup `0x4d53e0`

Both lookups check signed `0 <= index < registry.count@+8`, then return `registry.pointerArray[index]`, which may itself be null. They do not create an entity or prove that a nonnull pointer belongs to the current connection. The selected object is supplied to `0x64863a`; null exits without dispatch.

### Ordinary entity branch

The gate invokes object virtual slot `+0x08`. A nonzero result chooses this branch. The original KPlayer vtable maps that slot to `0x4f2ede`, a constant-1 function. This proves the classification behavior for KPlayer, not a recovered method name.

All of these predicates must hold:

1. Signed DWORD `entity+0x2fc >= 0`
2. DWORD `entity+0x08 != 0`, via `0x4b9eca`
3. `(DWORD(entity+0x8720c) & 0x10) == 0`
4. `(DWORD(entity+0x8720c) & 0x8000) == 0`

Do not label the marker or masks as alive, logged-in, frozen, dead or transferring without additional evidence. A negative marker at `+8` is still nonzero for this predicate. The association field is not compared with the current raw link ID in this packet path. Indeed, that link ID is no longer passed to this wrapper; the supplied number is the player reference.

On passage, dispatch uses the object's DWORD at `+0x0c`, returned by `0x4dcef4`, rather than blindly retaining the requested registry index. The selected object, stored identity field and registry key are separate facts; this slice does not validate their consistency.

### Alternate branch

If virtual `+0x08` is zero, the gate requires virtual `+0x18` nonzero. The original KObserver vtable has that pair (0 then 1), whereas KPlayer's `+0x18` returns 0. This supports a concrete matching original type, but is not a proof that every member of the alternate registry is KObserver.

Further requirements are signed `entity+0x150 >= 0`, raw DWORD `entity+8 != 0`, and opcode exactly `0x26`. It then reads DWORD `+0x19c` via `0x4d4a20`, performs native 32-bit `NEG`, and supplies that result as the dispatcher index. No special overflow guard is present for INT_MIN. The two ordinary-player mask checks are not performed in this branch. Length/ownership/authentication are not established by this predicate subset.

### Dispatcher boundary

`0x663a7a` checks nonnull packet and opcode `0x20..0x73`, then a nonempty member slot. It does not repeat the whole application-frame length validation. It next calls arbiter boundary `0x10c8250`; a false result suppresses the indirect handler call. No arbiter result is invented or bypassed.

The eventual member call receives `(adjustedProcessThis, selectedIndex, packetPointer, length:int32)`. The original directory and member-function ABI are already covered by the [network module](../network/README.md). This slice implements no handlers and does not duplicate that catalog.

## 5. Ownership comparison exists in a separate maintenance path

The absence of equality in the per-packet gate is a **local observation**, not a claim that the whole server lacks ownership checks.

MainLoop maintenance calls core query `0x675556` with selector 4 at `0x453cdb`. The signed-relative query table at `0x13ad164` maps selector 4 to `0x675c66`. In the bounded case:

- Reference zero skips, retaining the query's default result 0
- Unsigned reference above `0x707` returns -1
- A missing registry player also skips, retaining default 0
- An existing player returns its DWORD `+0x2fc`

At `0x453ce3..0x453cef`, maintenance checks this result against -1 and the current raw link ID. Mismatch follows further cleanup/exchange-dependent logic, which this slice does not implement. This comparison is temporally separate from packet dispatch, and the default-zero case is not a distinct “player found” signal. In particular, query result zero alone must never authorize link zero.

Full attach/gateway trust, player lifetime, registry consistency, relog, transfer, detach and persistence remain unresolved boundaries. Existing local link-pool generation is a NEW stale-reference guard, not original authentication or proof of this complete ownership lifecycle.

## 6. Time units: evidence upgrade

The prior connection report accurately left units unknown at that stage. This slice supplies the missing producer/consumer chain:

1. Main passes singleton `0x1f5b900` to outer Breathe at `0x44c451..0x44c456`
2. Breathe passes the same object to MainLoop at `0x453233..0x45323d`
3. MainLoop calls core Breathe at `0x4538c8` and stores returned EAX into outer `+0x10` at `0x4538d4`
4. Core increments global logical frame DWORD `g_GlobalVariable+0x1c` on an accepted frame and returns that field at `0x67b81f..0x67b826`
5. Helper `0x4772f6` reads outer `+0x10`
6. OnConnected calls it for the singleton and stores `frame + 0x5a` into record `+0x48` at `0x49c3eb..0x49c3f8`
7. The timeout path reads record `+0x48`, requires signed positive deadline, and compares it with cached current frame using signed `deadline < currentFrame` at `0x453ae1..0x453b09`

Therefore the deadline addition is **90 logical frames**, not 90 seconds or milliseconds. It uses 32-bit addition and signed expiry predicates, not a newly invented overflow-safe elapsed-time subtraction. The previously proved default target 18 FPS is not a guarantee of elapsed wall-clock time under stalls, catch-up or the original clock fallback.

The activity helper `0x49bd7a` records two different observations:

- Record `+0x40`: QWORD return from imported `time(NULL)` at `0x49bdad`, native wall-clock seconds
- Record `+0x38`: DWORD cached logical frame from `0x4772f6` at `0x49bdd9`

The `time` import is verified through its actual PLT/GOT relocation. No current clock/time values are read. [connections-correction.md](connections-correction.md) gives an explicit upgrade index and minimal proposed edits for the parent to merge; prior reports/code are untouched in this staging slice.

## 7. Possible future pure subset, not implemented

A bounded read-only **predicate explainer** could later accept explicit caller-supplied entity facts and report `Skip` or `WouldReachUnimplementedDispatcher`, with exact failed raw predicates. It would need a separate `AuthenticationEstablished=false` and could never return `Admitted`, execute a handler, create a player, synthesize type/ownership facts or accept raw envelopes. This is a proposal for review, not a new runtime API or session state machine.

For this slice, preserving the static contract is preferable to pretending the unresolved authoritative facts and external gates already exist.

## Reproduction

From repository root, with existing Python 3:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Only in standalone staging without the previously merged reader:
# export GS_NETWORK_VERIFIER=/path/to/repository/tools/gs_network/verify_elf.py
python tools/gs_session_routing/verify_elf.py
python tests/GsFoundation.SessionRoutingEvidence/test_elf_verifier.py
```

Default verification is read-only. `--write` explicitly regenerates only this slice's evidence JSON. Tests reject altered length, state-table, return, registry, entity, ownership and time witnesses, and assert that return/dispatch/authentication stay separate. They are static integrity tests, not execution or authenticated integration tests. No .NET or runtime behavior test is claimed. See [validation.txt](evidence/validation.txt).
