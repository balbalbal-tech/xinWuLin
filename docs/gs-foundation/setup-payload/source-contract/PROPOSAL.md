# Source setup producer, matched receiver, and minimum memory implementation

The producer at `0x4a75cb` is closed for its normal source inputs. The initial accept path passes mode 0, producing 42 payload bytes and a 44-byte wire envelope after setup adds its two-byte total-length header. Only 10 payload bytes are assigned by the producer. The other 32 bytes have no proved initial native value.

The same ELF contains a concrete receiving path that checks/reads exactly those 10 bytes and does not retain the packet. This supports a **NEW deterministic zero-fill policy for the three unread ranges in that bounded receiver profile**. It does not recover their historical values or prove compatibility with Unity, every external client, another binary version, or every possible IKG_SocketStream implementation. Nothing has been sent.

This deliverable contains static evidence and own pure mathematical tests only. No producer/runtime code, native execution, clock sampling, live state access or network operation was performed. Source input SHA-256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`; target baseline is `5b3ec92b7dbeaaf6dce56ba73cecd4ea0aa101b4`.

## Producer inputs, branches, outputs and ownership

`0x4a75cb` receives a DWORD mode, two DWORD output addresses and one buffer-pointer output address. It rejects any null output address. Its uint32 `(mode + 1) <= 4` check selects the exact relative table at `0x135cfc8`:

| Mode | Destination | Effect |
|---|---|---|
| -1 | `0x4a77a5` | No allocation or generator call; commit state 0/state 0/null buffer and return 1 |
| 0, 2, 3 | `0x4a765a` | Allocate KG_Buffer(42), obtain its data pointer, generate two states, write the 10 bytes below |
| 1 | `0x4a7725` | Allocate KG_Buffer(32), generate two states, write markers and complemented DWORDs at 8 and 12 |
| Other int32 values | failure | No successful output commit |

Mode -1 is a genuine source branch, but the initial client accept mode is 0. It is not a fallback or an acceptable bypass for this reconstruction.

On mode 0, allocation and the nonnull data-pointer check precede both state-generator calls. The producer then writes byte 0, byte 1, the encoded first state at 17, and the encoded second state at 8, in that order. At common success `0x4a77a6`, it commits the two output DWORDs, transfers the actual buffer pointer, and sets return 1. Failure releases any locally allocated buffer through virtual +0x10 and returns 0; caller output addresses have not been zeroed or committed on that failure path. The normal caller uses distinct output storage. Arbitrary pointer aliasing is not part of the proposed managed domain.

KG_Buffer is the already-proved class: requested size 42 is preserved as reported size, data begins after eight reserved headroom bytes, and the factory/constructor do not establish the unwritten payload's original contents. In particular, a reused native pool block can retain prior payload bytes. No process-memory contents were inspected or copied.

## Exact generator and arithmetic

Helper `0x4a6f74` checks a C++ initialization guard. The first initializing call obtains `time(NULL)`, stores its low 32 bits at the private static state location, and releases the guard. Every call then performs:

`x = (x * 0x343fd + 0x269ec3) mod 2^32`

It stores and reloads the full DWORD result. It does not apply a conventional `rand` high-bit extraction or 15-bit mask. Replacing it with a generic Random API would change the protocol states. The first two outputs are `step(low32(first-use time))`, then `step(first output)`. The source does not reject `time` returning -1 before narrowing it. No current time or static-state bytes were read here.

The initialization guard is visible, but the subsequent recurrence is an ordinary load/multiply/add/store/reload without a lock instruction. Single-threaded/serialized use has a closed arithmetic contract; concurrent historical interleavings are not established.

For mode 0/2/3, define `S(x) = (x >> 24) | (x << 24) | (x & 0x00ffff00)`, narrowed to uint32. This exchanges only the outer bytes, preserving the two middle bytes; it is not a full byte reversal. Then:

`E(x) = ((~S(x) + 0x2e6d2399) mod 2^32) XOR 0x2e6d23cf`

The receiving arithmetic is its inverse:

`D(y) = S(~((y XOR 0x2e6d23cf) - 0x2e6d2399))`, with uint32 arithmetic

These are instruction constants operating on generated transport state, not extracted runtime keys, passwords or account data. This is separate from the unresolved KSG payload decoder.

## Mode-0 payload and header layout

Intervals below are half-open payload offsets. Source writes/consumes `[0,2)`, `[8,12)`, `[17,21)`: 10 bytes total.

| Payload range | Producer effect | Verified receiver use |
|---|---|---|
| `[0,1)` | Literal 0x20 | Must equal 0x20 |
| `[1,2)` | Literal 0 | Must equal 0 |
| `[2,8)` | Original value unproved, 6 bytes | Not read by this receiver |
| `[8,12)` | Little-endian E(second generated state) | Inverted to peer outgoing state |
| `[12,17)` | Original value unproved, 5 bytes | Not read by this receiver |
| `[17,21)` | Little-endian E(first generated state) | Inverted to peer incoming state |
| `[21,42)` | Original value unproved, 21 bytes | Not read by this receiver |

The selected NEW policy is deterministic zeros for `[2,8)`, `[12,17)`, `[21,42)` only. These ranges are semantically unnamed/unread in the inspected receiver, not universally asserted structure padding. The 10 source fields and the exact length remain unchanged.

Setup `0x4a77fe` uses `data - 2`, adds 2 to the reported length and writes its low16 value there. For this fixed 42-byte payload the prefix is bytes `2c 00`, so the whole envelope is 44 bytes. The source writes into the last two of KG_Buffer's eight headroom bytes; they are not part of the 42-byte payload.

Mode 1, recorded for completeness rather than proposed execution, has 32 payload/34 wire bytes and 22 unread payload bytes. Its first/second states are bitwise complemented at offsets 8/12. The proposed implementation remains mode-0-only.

## Why the bounded receiver ignores those 32 bytes

The actual `_ZTV18KG_SocketConnector` connects its concrete stream-creation slot to `0x4a8ef0`; that path constructs `KG_SocketStream` through `0x4a80a4`. Base constructor `0x4abc34` leaves both identify callbacks null. Connector receive-wrapper paths call `0x4a793c` at `0x4a91b7` and `0x4a9a7e`.

`0x4a793c` temporarily selects a two-byte length field and calls the stream's receive slot. For the concrete KG_SocketStream vtable this is `0x4a85aa`. With its null identify callback, the header is exactly two bytes. It reads the uint16 total and subtracts the header; it reads the entire resulting payload into an owned KG_Buffer, then returns that buffer. No transform or payload-content check runs before the setup field consumer in this concrete fresh-stream path. The generic receive size guard is unsigned payload <= 0x40000; the later mode-specific check is stricter.

The mode-0/2/3 branch of `0x4a793c` requires exactly 42 payload bytes, nonnull data, byte0 == 0x20 and byte1 == 0. It reads only DWORDs at 17 and 8. Constructor `0x4a8960` receives the underlying stream, two scalar states and selector inputs, never the setup packet pointer. It retains the underlying stream and stores the state words. The original packet is released through virtual +0x10 on the common exit at `0x4a7f18`.

Thus those 32 bytes affect neither this routine's field checks nor its projected state values. The raw receive naturally transports them as opaque bytes; that is different from interpreting them. No escaped packet pointer, bulk packet comparison or checksum over the unused regions occurs in this bounded chain. The conclusion applies to this concrete same-ELF path. No original receiver was executed and no external client binary has been proved equivalent.

## Full setup/send success and failure boundary

`0x4a77fe` requires descriptor != -1, two nonnull output addresses and a real nonzero producer result. A returned buffer follows the actual headroom/write/send path. The producer commits state outputs before send; if send later fails, those outputs remain changed. Setup does not roll them back. Its temporary buffer is released on the common exit whether send succeeds or fails. Descriptor ownership remains with the caller.

Send helper `0x4a7244` is called with nonzero direction, the descriptor, the prepended header pointer, positive total length, and timeout pair `(0,1000)`. It selects write-readiness helper `0x4a7188`, whose conversion is seconds*1000 plus microseconds/1000: 1 millisecond for this pair.

- Readiness uses poll event bits 4. A zero poll result returns timeout 0. A positive result becomes 1 without inspecting revents; actual send determines subsequent errors
- Negative poll/send results retry only when `0x4a7043` sees errno 4 (EINTR). The source send path does not retry errno 11/EAGAIN
- `send` uses flags 0. A return of zero fails. Positive partial progress advances the pointer and subtracts the amount, then polls/sends again
- Only exhaustion of the entire positive remaining length sets helper result 1. Other non-timeout failure paths return -1
- The same timeout is used on each iteration/retry; it is not a proved 1 ms whole-operation deadline

Setup requires helper result exactly 1. Caller `0x4ab4e6` closes a failed setup's accepted descriptor and continues accepting. Only successful setup permits Async allocation/construction; epoll registration and `0x4aa2ca` still follow. Current raw loopback sockets do not establish any of this. The NOP KSG decoder remains unresolved.

## Smallest proposed pure-memory feature

Create one new mode-0-only project referencing the unchanged TransportBuffer project. Existing/shared source changes can remain **zero**. The Async fresh-object module, listener and raw probe remain untouched.

Proposed API scope:

1. A NEW producer owner is constructed with an explicitly supplied first-use epoch-seconds value and a maximum of 32 live output buffers. No original clock or global state is claimed observed. Applying that supplied low32 value lazily after the first successful buffer allocation preserves the source's allocation-before-generator order. A future actual-clock/process-global binding remains an integration dependency
2. `Recovered_ProduceMode0` allocates a real KG_Buffer(42), advances the exact recurrence twice, writes the 10 native field bytes in source order, and explicitly zeros only the approved three ranges. It publishes an opaque owned output only after construction succeeds. Allocation/publication exceptions release the actual temporary buffer; NEW post-generation faults preserve consumed generator advances rather than inventing rollback
3. Owned output exposes independent payload copies and the two generated scalar outputs, with stale/duplicate/cross-owner safeguards. Disposal releases its real KG_Buffer. The owner has a bounded private KG_Buffer allocator; this is NEW allocation/resource policy, not native allocator equivalence
4. A pure field-consumer projection enforces length42 and both markers, inverts the two fields and returns peer-direction scalar values. It does not perform Recv, construct a security wrapper, decode gameplay payloads, authenticate or create a setup-success token
5. `NewCopyWireProjection` can return a copied 44-byte view with a two-byte total-length prefix. This is explicitly a **NEW detached projection**, not the original in-place headroom write or a send operation

The current KG_Buffer API deliberately exposes no mutable headroom. Therefore this zero-shared-edit feature cannot claim to implement the headroom mutation in `0x4a77fe`. Actual in-place headroom access and full send integration require a separately reviewed API extension or ownership composition. No false setup completion is used to bridge that gap.

Finite functional acceptance: exact synthetic first-use clock narrowing and recurrence; real requested/reported size42 and one-reference ownership; source write ordering; exact 10-byte fields; poison only the 32 unread bytes in a NEW test fixture and prove the selected zero fill clears precisely those ranges; copied wire prefix44; all payload-size/marker refusals; two peer state projections; capacity refusal before generator advance; cleanup after explicit NEW failures; generator advances retained after post-generation failures; stale/duplicate/cross-owner refusals; disposal; and independent reuse of the published KG_Buffer regression suite. No socket is needed.

## Completed evidence and mathematical checks

`verify_source.py` passes 57 exact instruction spans, 30 direct calls, six imported-symbol bindings, 13 bounded function hashes, the producer selector table and relevant class vtable slots. `test_math.py` passes **101,791 assertions**, including 69,671 recurrence inputs, 4,135 scalar vectors, 10 synthetic clock inputs, all 8,192 one-byte perturbations of the mode-0 unread regions, and 256 combined synthetic unread-region fills. Complement-mode checks are separately labelled and do not expand the proposed mode-0 implementation.

These are mathematical/source-field models, not execution of original code or a claim that a real remote handshake passed. No actual clock value, global state, credential, configuration secret, native heap byte, paused branch or external service was read. No network was opened. Source and runtime integration remain separately reviewable.
