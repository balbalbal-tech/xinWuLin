# GS raw transport envelope buffer

## Scope and result

`server/GS/Transport` is an independent .NET 8 library that splits a caller-supplied byte stream into **unverified raw transport envelopes**. It implements the bounded length/header/cursor rules directly observed inside the pinned GS ELF's `KG_AsyncSocketStream` receive routine. It has no network listener, socket, transform callback, identify verifier, application validator, handler, session, login or authentication integration.

The output type is deliberately `Recovered_UnverifiedRawEnvelope`. Its bytes may still be encoded, have a wrong identify byte, contain an invalid application opcode, or belong to no valid session. `IsIdentifyVerified`, `IsPayloadDecoded` and `IsApplicationDispatchAllowed` are always false. Even a caller-selected mode with no identify byte does not make the payload trusted or decoded. Reading an envelope successfully establishes **only a byte boundary**.

No original server/library was loaded or executed. No keys, passwords or tokens were read. No worlddb, exported client database, derived CSV, current Godot JSON protocol, or frozen gameplay DTO is an input. This library does not establish Unity wire compatibility or original login. Existing runtime code does not instantiate it in this stage.

## Source identity and naming

The only server authority is the approved local `SO2GameSvrD.decoder-verified.elf`, SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Original virtual addresses below are verified by `tools/gs_envelope/verify_elf.py` and recorded in [envelope-evidence.json](evidence/envelope-evidence.json).

- The original class name is proven by `_ZTV20KG_AsyncSocketStream`, vtable at `0x1c20780`
- Its virtual slot `+0x38`, relative to the address point at vtable `+0x10`, resolves to `0x4aab84`
- The diagnostic string `Recv` at `0x135d4d4` supplies the method label; no exact dynamic method symbol exists at that entry
- The maintained class is therefore **not** named `KG_AsyncSocketStream`. All new API types/methods use `Recovered_` qualification. No full native method/class equivalence is claimed

The previous [transport audit](../transport/README.md) proves the accept/event/virtual-interface path and callback bindings. This slice independently rechecks the instructions needed for envelope extraction, including the identify position and cursor operations, rather than treating the previous report as executable authority.

## Directly recovered rules

| Rule | Exact evidence | Implemented boundary |
|---|---|---|
| Length field is 2 or 4 bytes | `0x4aabb0`, `0x4aabcb`; native loads `0x4aaceb`, `0x4aad1e` | Explicit caller-selected width, unsigned little-endian |
| Header is width plus optional one-byte identify field | `0x4aabdf`, `0x4aabee`, `0x4aabf5`, `0x4aac03` | Header sizes 2, 3, 4 or 5; no universal 5-byte assumption |
| Wait for the full header before examining length | `0x4aacb3..0x4aacb9` | A complete length prefix without the selected identify byte still needs more bytes |
| Length includes the complete header | Header subtracted at `0x4aaf87..0x4aaf8a` | Payload starts after the header, length `total - header` |
| Total is strictly greater than header | Unsigned branch `0x4aad5f..0x4aad65`; original assertion at `0x135d400` | Empty payload is invalid |
| Total is at most the instance receive capacity | Unsigned branch `0x4aada4..0x4aadaa`; assertion at `0x135d430` | Oversize total is invalid before narrowing to managed int |
| Incomplete total waits; later bytes remain buffered | `0x4aade2..0x4aade8`, compaction `0x4aae51`, receive/recheck `0x4aaf29` | Arbitrary fragmentation and concatenated envelopes supported |
| Identify byte immediately follows the length field | Saved frame pointer plus 4 at `0x4ab065..0x4ab06c`, plus 2 at `0x4ab06f..0x4ab076`; byte reads `0x4ab09c`, `0x4ab0a9` | Raw identify is at `frameStart + lengthWidth`, never in payload or at its tail |
| Successful boundary consumption advances by full total | Header advance `0x4aaf94..0x4aafa3`; payload advance `0x4ab023..0x4ab032` | Each read removes exactly one envelope, retaining the suffix |

The original code saves the frame-start pointer before changing the cursor, copies the payload after skipping the header, then calls identify verification and payload decoding. In particular, it advances the cursor **before** callbacks. Its failure path restores opaque callback state but does not restore the consumed cursor. This library cannot simulate those callbacks or their outcome and does not borrow the native success/error codes (`1`, `-1`, `-2`, `-3`). Its enum describes raw parsing only.

The original 16-bit application length arithmetic at `0x67b834` belongs to a different inner layer. No application length-plus-one or application opcode checks are applied here. For a two-byte transport prefix, total `65535` is a possible valid total when capacity permits; there is no plus-one wrap in this envelope rule.

## Explicit NEW managed policies

These choices make a small testable parser; they are not claimed original GS behavior:

1. Capacity must fit `header + 1` and be at most **16 MiB**. This is a managed memory budget, not the native capacity limit, initializer default, or a recommended deployment size
2. Structural mode is mandatory constructor input. No packet-based inference, handshake, mode negotiation, callback availability or security downgrade is implemented
3. The parser has one owner and is **not thread-safe**. Callers must serialize all operations. No external callbacks run inside it
4. `Recovered_Append` copies at most the free capacity and returns the exact copied count. Zero/partial return is backpressure, not permission to discard the rest of the input. The caller must retain and retry the unconsumed suffix. Append does no validation
5. Storage is compacted when the contiguous tail cannot fit the next copied portion, even if the physical end is not yet full. Native `Recv` compacts only when received position reaches capacity. Logical unread bytes and order are preserved
6. An invalid length is a **sticky fault**. Reads keep returning `InvalidLength`; appends throw; mode changes fail. The parser never scans ahead to a plausible prefix. Explicit `Recovered_Reset` discards the bytes and clears the fault
7. Mode changes are allowed only when the buffer is empty and unfaulted, and the existing capacity can hold the new header plus a payload byte. Even setting an identical mode is rejected while bytes are pending. A rejected mode change preserves state
8. Output allocation and construction happen **before** the managed cursor commits. An allocation exception leaves unread bytes/cursor intact. Native code advances the header before allocating `KG_Buffer`; allocation/failure equivalence is not claimed. Deliberate OOM injection was not tested
9. Reset clears the storage, cursor and fault but retains capacity and mode. It is an analysis-buffer operation, not a connection/cryptographic/session reset

The original caller/error policy, callback-dependent state transitions, OS nonblocking behavior, transport shutdown and authentication remain unavailable. Do not attach this module to native gameplay merely because the boundaries parse.

## API and ownership

Namespace: `Jianxia2.Server.GS`

- `Recovered_EnvelopeMode(lengthFieldBytes, hasIdentifyByte)` is immutable
- `Recovered_EnvelopeBuffer(capacity, mode)` owns fixed-size storage
- `Recovered_Append(ReadOnlySpan<byte>)` returns the exact number copied
- `Recovered_Read(out Recovered_UnverifiedRawEnvelope?)` emits at most one envelope or returns `NeedMoreBytes` / `InvalidLength`
- `Recovered_TryChangeMode(mode)` implements the NEW empty-buffer rule
- `Recovered_Reset()` explicitly discards pending data
- Observations: `Mode`, `Capacity`, `BufferedByteCount`, `FreeCapacity`, `Fault`

Each output has its own copied byte array, including the original length prefix and raw identify byte. It exposes read-only spans `UnverifiedEnvelopeBytes` and `UnverifiedPayloadBytes`, immutable mode/length metadata and `UnverifiedIdentifyByte`. Copy methods return fresh caller-owned arrays.

This is **not zero-copy from input or parser storage**. Modifying the supplied input after Append returns cannot change buffered bytes. Parser compaction, later reads, resets and mode switches do not invalidate or mutate earlier outputs. No pooling, disposal, hidden lease, or next-read lifetime requirement exists. Read-only spans reference the output's owned array. Callers retaining many outputs are responsible for their own memory budget; the parser keeps no output queue or references to previously returned envelopes.

The APIs deliberately have no adapter to `KProtocolProcess`, application validation, current `GameServer`, or any frozen `PlayerState`/JSON protocol. A caller would need separate, proven security/session processing before application dispatch; this stage supplies none.

## Layout and build isolation

- `server/GS/Transport/`: three source files and an independent library project
- `tests/GsFoundation.Transport/`: independent console tests and Python evidence tests, outside the existing server's recursive source glob
- `tools/gs_envelope/verify_elf.py`: read-only by default, reuses the merged GS ELF data reader
- `docs/gs-foundation/envelope/evidence/`: pinned proof, migration/source manifest and recorded validation

Both projects set output/intermediate paths **before importing SDK props**, under ignored repository-root `runtime/gs-foundation/envelope/{bin,obj}/{module,tests}`. No generated `.cs` or top-level test `Main` is placed under `server/**`. The maintained source may also be compiled by the parent server's normal glob, but has no executable initialization or runtime binding. The parent server project and entrypoint are not changed here.

## Reproduction

From repository root, with the existing .NET 8 SDK and Python 3:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Needed only in isolated staging where the previously merged reader is elsewhere:
# export GS_NETWORK_VERIFIER=/path/to/repository/tools/gs_network/verify_elf.py
python tools/gs_envelope/verify_elf.py
python tests/GsFoundation.Transport/test_elf_verifier.py
DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2 \
  dotnet run --project tests/GsFoundation.Transport/GsFoundation.Transport.Tests.csproj \
  -p:UseSharedCompilation=false -m:1
```

The verifier hashes the approved ELF, validates the original vtable and exact instructions/calls, and compares the checked-in evidence deterministically. Only an explicit `--write` regenerates this slice's evidence JSON. It never dynamically loads the ELF or libraries. Tests use synthetic bytes and a list-based independent oracle; no captured credentials, ciphertext/key pair, packet exchange or original execution is needed.

Current results are in [validation.txt](evidence/validation.txt): 13 managed scenarios / 704,616 assertions and 10 static verifier tests. Coverage includes every u16 total value, u32 overflow/sign boundaries, all header truncations, all three-way splits of a representative envelope in every structural mode, concatenated envelopes with every partial tail, backpressure/compaction, sticky faults, mode guards, input/output ownership, all identify/payload first-byte values, 100,000 random state operations, and 5,000 randomized valid streams. This is not a full server, TCP or authenticated-client integration test.
