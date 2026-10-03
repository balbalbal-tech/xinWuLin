# GS foundation: application-frame validation and handler directory

## Implemented scope

This managed .NET8 library under `server/GS/Network` uses **only static evidence from the approved old GS ELF**. It has no reference to the existing game server, shared protocol, client data, database exports or CSV compiler. It does not open a socket, load a native library, run the old server, create a session or execute gameplay. The Godot JSON protocol is unrelated and is not represented as an original client wire format.

Implemented:

- Original complete85-entry `g_nProtocolSize` table, including sentinel index0. Accepted application opcodes are0x20..0x73; size index is `opcode - 0x1f`
- Exact fixed-frame lengths and variable little-endian u16+1 rule, with separately identified NEW safety guards
- Directory of71 original `KProtocolProcess` handler bindings; all remain unimplemented.13 locally valid opcodes have no original gameplay-table binding
- Reproducible static ELF extraction and cross-check against the existing opcode, constructor/relocation and session-table evidence
- Independent deterministic .NET tests and static-extractor negative tests

No existing `Program`, `GameServer`, protocol, state, E/F work or runtime configuration is modified. The source now has its intended repository layout under `server/GS/Network`. Its independent project references no current server code; placement does not connect it to the live `Program` or gameplay flow. The existing parent server project is not changed.

## Source and naming contract

Approved static input: `analysis-inputs/SO2GameSvrD.decoder-verified.elf`, SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. It is opened as data only and is not redistributed here. `tools/gs_network/verify_elf.py` uses Python's standard library to parse ELF64 program headers, symbol tables, relocations and exact instruction bytes; `c++filt` demangles verified symbol strings. It never invokes the inspected ELF or a dynamic loader.

| Managed artifact | Original evidence | Naming/semantic limit |
|---|---|---|
| `KProtocolProcess` |71 dynamic function symbols under this original class; global `g_ProtocolProcess` VA0x2669340, size0x740 | Original class name; new managed shell, not the native class layout |
| `Recovered_ProtocolCatalog.g_nProtocolSize` | Original object symbol VA0x1e98620,340bytes; GOT0x1e8df10 | Original variable spelling retained as an immutable span property.85 raw signed integers, sentinel included |
| `Recovered_ApplicationFrameValidator.Recovered_Validate` | VA0x67b834..0x67b923, with range/index/length instructions rechecked | No exact original function/class symbol found at this address. The name is explicitly reconstructed and is not assigned to a guessed original class |
| `Recovered_LegacyVariableLength` | `movzwl`0x67b89a, add0x67b89d, 16-bit store0x67b8a0 | Pure original-width arithmetic only, not a packet acceptance API |
| `Recovered_InspectDispatch` | Related native directory initializer0x663124 and dispatcher0x663a7a; neither exact method symbol recovered | NEW inspect-and-reject API. It is not a claim of full native dispatcher equivalence |
| `Recovered_HandlerMetadata` |71 contiguous constructor blocks; RIP-relative GOT relocations resolve original mangled signatures and VAs | Metadata only. Original spelling, including `C2S_NewTongHanlder`, `C2S_TradeMonySync` and `C2S_SepxxxxxxItem`, is retained without “correction” |
| Session evidence JSON | Five absolute64-bit branch addresses at0x135b098; record stride0x88/state+0x60/player+0x5c in prior research | Evidence only. No enum-name invention, session manager or login implementation |

`evidence/elf-verification.json` records all original mangled/demangled handler names, function addresses, constructor store addresses, GOT addresses, zero member adjustments, byte checks, source/evidence hashes and five session branches. Unknown function names have empty `originalSymbols`, not nearby `objdump` labels falsely promoted to exact names.

## Framing rules and NEW hardening

Input to `Recovered_Validate` is exactly one **already delimited application frame**. The library is not a TCP stream reassembler and does not consume prefixes or silently accept concatenated frames. It compares the complete supplied span length; trailing bytes fail just like truncation.

The original validator reads opcode before verifying the supplied length. For a variable entry(-1), it reads two bytes at packet+1, adds1, stores into a16-bit local and compares the zero-extended result with the caller's signed received length. Fixed entries also pass through that16-bit local; every actual positive table value is1..130, so the managed comparison is exact for this table.

| Input | Recovered arithmetic / check | Managed result and provenance |
|---|---|---|
| Opcode below0x20 or above0x73 | Original range rejection | `OpcodeOutOfRange`, original rule |
| Correct fixed frame | Exact table length | Valid framing only, no gameplay permission |
| Fixed wrong length / variable wrong complete length | Original exact-length comparison | `LengthMismatch`, original rule |
| Empty span | Original would dereference packet[0] without a prior length check | `EmptyPacket`, **NEW safety guard** |
| Variable span length1 or2 | Original would read packet+1 u16 outside the received span | `TruncatedVariableHeader`, **NEW safety guard** |
| Variable field0 or1 with a complete header | Original expected1 or2 cannot contain the3-byte header | `VariableLengthBelowHeader`, **NEW explicit safe classification**; a complete supplied frame also fails original equality |
| Variable field2..65534 | Original expected3..65535 | Exact-length framing accepted |
| Variable field65535 | Original16-bit result wraps to0, not65536 | `VariableLengthOverflow`, **NEW explicit safe classification**. `ExpectedLength=0` preserves original arithmetic. No unsafe empty-frame emulation |
| Any frame above65535bytes | No representable original expected length | Rejected; it cannot match a valid fixed/variable rule |

`NewSafetyGuard` identifies deliberate hardening/classification. `Recovered_LegacyVariableLength(65535)` returns0 under an explicit `unchecked` cast even when the project uses checked arithmetic. This preserves the edge-case evidence without reproducing invalid memory access or accepting a65536-byte frame.

Framing-valid does **not** imply payload-valid: per-handler minimum/structure, authentication, ownership and business invariants have not been reconstructed here. For example, a minimally framed0x23 packet must not be fed into a handler that later reads command operands. There are no callable handlers in this library.

## Fail-closed handler boundary

`Recovered_InspectDispatch` returns one of:

- `InvalidFrame`: bounded validation failed; no handler metadata returned
- `NoOriginalGameplayBinding`: valid frame, but no constructor-installed gameplay slot
- `HandlerUnimplemented`: original named slot exists, but no maintained handler implementation is bound

`Executed` is alwaysfalse. There is no registration API, delegate callback, native pointer conversion or success-shaped fake response. The71 original function names are metadata strings; no empty business methods are invented.

The native dispatcher additionally invokes an arbiter gate at0x10c8250 and performs member-function ABI dispatch after entity/session checks upstream. This slice neither implements nor bypasses those gates: it invokes no gameplay at all. A future real dispatcher must audit its full entry/gate path before adding execution.

The13 empty slots are0x20,0x21,0x22,0x2f,0x4e,0x4f,0x56,0x5d,0x5e,0x70,0x71,0x72,0x73. Empty gameplay slots do not imply no GS functionality: login/challenge and extension paths sit above the gameplay table. In particular, the inspected extension pre-handler consumes values above0x6f before ordinary validation;0x73's local validator range does not prove ordinary gameplay reachability. None of those flows is simulated here.

## Reproduction

Run from the repository root. Provide the approved local ELF **as a data path** through `GS_ELF`; it is never executed. The verifier defaults to `docs/gs-static-recovery/evidence`; override `GS_EVIDENCE` only when validating this layout in an isolated directory before merge. Python3, `c++filt` and an existing .NET8 SDK are required. There are no external package dependencies.

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Optional, only if the prior GS evidence is outside this checkout:
# export GS_EVIDENCE=/path/to/checkout/docs/gs-static-recovery/evidence
python tools/gs_network/verify_elf.py
python tests/GsFoundation.Network/test_elf_verifier.py
DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2 \
  dotnet run --project tests/GsFoundation.Network/GsFoundation.Network.Tests.csproj \
  -p:UseSharedCompilation=false -m:1
```

The standalone projects set `BaseIntermediateOutputPath` and `BaseOutputPath` **before** importing SDK props. Build products go to `runtime/gs-foundation/network/{bin,obj}/{module,tests}/` (the existing repository-ignored runtime root), outside the entire `server/` tree. Thus the existing parent server's recursive default compile glob cannot pick up nested module `obj` assembly attributes or test `Program.cs`. The only module C# files under `server/GS/Network` are the three intended library source files; the fourth file is the independent csproj. No parent csproj edit or test-entrypoint inclusion is required.

The isolated layout verification also queries the standalone module's actual MSBuild `Compile` items after building: exactly the three intended source files, no tests. Build artifacts and Python caches are excluded from the merge whitelist. See `layout-origin.json` for the mapping from the prior frozen staging files to repository paths and their old/new hashes.

The verifier defaults to read-only artifact verification. `--write` regenerates only `server/GS/Network/Recovered_ProtocolCatalog.g.cs` and `docs/gs-foundation/network/evidence/elf-verification.json`, after all ELF/evidence checks pass. It rejects a different ELF SHA rather than auto-accepting changed source. The static tests reject altered frame/handler/session evidence and a wrong ELF, and verify deterministic output twice.

Tests cover all256 opcode bytes, every accepted fixed opcode's exact/truncated/trailing length, all65,536 u16 fields for each of23 variable opcodes, every truncation of representative lengths through65535, endian boundaries, unchanged input, all71/13 directory outcomes, and25,000 deterministic random frames checked against a separate oracle. They open no ports and do not reference the existing runtime. See `evidence/validation.txt` for actual results.

## Completion boundary

This is a tested GS-only framing and metadata foundation, not a recovered network service, login, actor-command handler, game session or complete wire protocol. Five-state session evidence is retained for a later audited slice. Protocol business, extension routing, payload decoders, session state and integration remain intentionally unavailable.
