# Finite Lua scalar stack operations

This group adds the supported normal effects of nil/number push and settop to the **same existing owned stack cells**. Numbers are actual64-bit payload bytes in that backing, followed by type2 and the source top update. Nil is a type1 store only. Settop can shrink, apply a negative relative index, or fill actual additional cells with nil in source order.

This is a bounded reconstruction of stack operations and their proved failure prefixes. It does not execute Lua, a C closure, an original error function, native EH, or the original GS. It adds no global/stdio/rehash behavior, does not create another VM, and does not advance the accepted `f9935c` initialization boundary. The [two platform-paused branches](../../gs-reconstruction/CURRENT_BOUNDARIES.md) remain paused. No worlddb authority is used.

## Fixed original functions and unresolved calls

The fixed ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Five complete FDE ranges total590 bytes:

| Original range, exclusive end | Bytes | Documented semantic correspondence |
|---|---:|---|
| `f85237..f8528a` | 83 | lua_settop |
| `f859b2..f85a04` | 82 | lua_pushnil |
| `f85a04..f85a6a` | 102 | lua_pushnumber |
| `f88cca..f88d78` | 174 | luaD_checkstack |
| `f88dd9..f88e6e` | 149 | luaD_adjusttop |

The official [lapi.c](https://www.lua.org/source/4.0/lapi.c.html) and [ldo.c](https://www.lua.org/source/4.0/ldo.c.html) support these semantic correspondences. These functions have no exact exported ELF name, so the implementation keeps address-qualified names. The GS instructions remain authoritative for widths, stores and branches; no upstream runtime is substituted, built or run.

[elf-contract.json](evidence/elf-contract.json) preserves every original byte and hash, exact FDE bounds, call operands, the scalar writes, signed and unsigned arithmetic points, equality/strict-space decisions and the original diagnostic literal. The full byte extent of the space helper is inspected, but its two error callees remain **unimplemented execution boundaries**:

- `f88d45 -> f89a75(receiver,5)`: the original limit is already beyond logical size−1
- `f88d71 -> f89a38(receiver,"stack overflow")`: after the actual source `limit += 40` store at`f88d5f`

No return behavior is invented for either error call. The component stops **before** it, retaining already-written payload/type/limit bytes and reporting the pending address. The added40-cell limit is not advertised as successful growth or permission to continue. Existing physical reserve cells came from the already accepted stack allocation.

## Source effects and actual ownership

Number push takes the original argument's bit pattern unchanged. At`f85a20` the actual cell's payload receives the eight bytes; at`f85a2b` a fresh top read selects the type2 destination; the later equality test reads top/limit separately. Only a supported normal space result permits the final top read and `+16` store at`f85a65`. The CLR `double` adapter performs no arithmetic or decimal conversion. Signed zero, infinities, subnormals and NaN payload patterns are tested as raw64-bit values on the recorded Linux-x64 .NET8 runtime.

Nil push writes only the DWORD tag at`f859c5`; it does not zero padding or payload. Its source top store is`f859ff`. Both pushes call the space helper only when top **equals** limit; this is not silently changed to `>=`. Unknown limit/size observations encountered after value stores retain those actual earlier effects rather than turning the call into an all-or-nothing precheck.

Positive settop captures Cbase, then the adjust helper reads top and computes the original DWORD-wrapping difference. A nonpositive difference performs one top store at`f88e2d` and never clears old cells. A positive difference first checks space, then each loop iteration writes type1 at`f88e4c` and advances top from that same captured cell at`f88e5a`. Nil fill preserves previous numeric bytes or actual managed-reference observations. Negative settop reads top without Cbase, widens its signed32 index before adding1, and stores the result at`f85285`. Even index−1 performs that source store although the position is unchanged.

The generic space helper admits a normal return only when `limit-top > requested`. Equality is insufficient. Its size−1 calculation retains DWORD wrapping before sign extension. Physically invalid target positions are NEW owned-domain refusals; an original error prefix is retained when the source reaches that prefix before any potential unbounded fill. In particular, a huge positive request can stop at the bounded source error call without allocating or iterating that count.

## Numeric knownness and the four required compatibility edits

The original16-byte cells and existing evidence-byte array remain the only stack backing. Bit5 of that already held evidence byte now means that the actual eight payload bytes were written by the numeric store. `NewObserveScalarPayloadBits` observes that knowledge independently of the current tag: a later nil write preserves the payload, exactly as the source does. Padding`+4..+7` remains unknown.

No separate number dictionary, detached TValue, simulated pointer or external-value token is introduced. Numeric writes clear prior table/string/closure/userdata reference views at the actual payload store; the owning table/bucket/closure objects stay alive until their real owner is released. This is a managed view replacement, not native destruction or GC, and the source accounting word is not decremented.

The four old reference writers now clear numeric bit5 at their existing actual payload writes:

- table at`f861d4`
- string at`f85a9d`
- closure at`f92445`
- userdata at`f86a15`, also used by the already accepted duplicate-userdata second-QWORD copy

The actual number bytes may remain in the raw managed array after a reference overwrite, but their public observation becomes a managed reference with unknown native pointer bits. They are never leaked as a fabricated native address. A duplicate-userdata first-QWORD copy preserves the destination's numeric payload knowledge until its distinct second-QWORD store replaces the payload with the real userdata identity; this precise intermediate state is tested.

The exact four reversible old-source changes and before/after hashes are in [compatibility-deltas.json](evidence/compatibility-deltas.json). The only additional production source is `Recovered_ScalarStack.cs`. No old regression assertion, frozen manifest, collector, global table or startup composition is changed.

## Explicit NEW safety and lifecycle rules

The existing exclusive, non-reentrant held-owner lifetime applies. A disposed stack rejects entry. Arithmetic can hold a same-backing one-past pointer; a scalar write must address an actual cell. Foreign backing, underflow and unsupported physical positions are distinct NEW refusals, not original native error results or invented success.

When value evidence metadata is needed, it uses the existing actual table-reference/evidence backing allocation, charged as `Capacity * (IntPtr.Size + 1)` NEW backing bytes. Numeric knowledge uses no additional per-cell array. The default admitted metadata ceiling is16MiB, with a64MiB hard input bound. This budget is separate from the source allocation counter. CLR headers, temporary objects and runtime overhead remain unmeasured. Deterministic metadata-budget refusals are tested; actual `OutOfMemoryException` injection is not claimed.

Effect-free NEW admission/budget/unknown-state refusals do not invent an original error and may be followed by a separate valid operation. Any retained source-write prefix that cannot complete, or either pending original error call, sets the existing terminal stack-operation flag. The scalar methods and existing writers cannot retry or advance that failed prefix. There is no clear/retry API, emulated error callback, hidden fallback, source rollback or fake native return. Read-only observation and real NEW owner disposal remain possible.

`NormalEffectsCompleted` means that this bounded managed operation completed its proved stores. It is not a native return, error-unwind success, Lua execution or VM-ready certificate. Original void-function incidental register values and native pointers remain unspecified.

## Acceptance

[The final acceptance record](evidence/acceptance.json) is based on `ce37016dee64d0814efdb9eb3338070e763fec79`. All360 baseline source/project/data/test files were matched by Git blob SHA to the current remote before testing. Exact [SHA256 dependency pins](evidence/dependency-pins.json) and the reversible deltas make both original and candidate builds reproducible.

- Debug and Release each pass20 scenarios /33,130 assertions, including12 important IEEE bit patterns,1,024 deterministic random64-bit patterns and a512-operation independent stack/payload model
- Real numeric values are read by the previously accepted actual stack-inspection API. Nil push/fill and both pop forms preserve old payloads; all four reference-writer directions and the two-step duplicate-userdata overwrite are checked against actual object identities and backing release
- Unknown initial top, Cbase, growth limit, post-store limit and logical size, wrong backing, one-past write rejection, metadata budgets, signed32 extremes and both original error-call boundaries are covered. No-value/unknown/error distinctions are preserved
- Fourteen unchanged old suites are built and executed against both exact baseline and candidate, covering every affected writer family, compatibility/host/userdata closures, string references, previously accepted input/output aliases, cold startup, hook words and actual stack inspection
- All31 deterministic old JSON outputs match byte-for-byte. The two old stdio suites' four address-dependent raw phase/vector files are retained in run output but are explicitly not compared bytewise across processes; their existing behavior assertions and result summaries pass independently
- Ten compiled mutations are rejected by actual assertions, including each of the four missing numeric-bit clears. Correct sources are restored, rebuilt and rerun before the final full-server Release build
- All builds are serialized with `-m:1`; the final full-server build has zero warnings/errors and is not run. No original GS/Lua/error body or paused continuation is executed

The regression matrix executes the original C# test programs against both trees; it does not claim that every older whole-tree-hash Python aggregate was rerun against changed shared source. Those historical scripts/manifests remain unchanged, and the exact old dependencies are reconstructed rather than weakened.

The first development build found a nullable warning-as-error in a test's reflection assertion. The test annotation was corrected without changing production logic. The final full aggregate uses the corrected, expanded tests, including exact unknown-state and two-QWORD overwrite checks; earlier development outcomes are not counted as acceptance.

## Reproduce

With .NET8, Python3, readelf, objdump and the fixed decoded original input:

    GS_ELF=/path/to/SO2GameSvrD.unpacked.elf \
    DOTNET=/path/to/dotnet \
    bash tests/GsFoundation.LuaScalarStack/run-tests.sh --mutants

Use `--output /new/empty/path` for another isolated run. Nonempty evidence output is not overwritten. The runner verifies every dependency, exactly reverses the four reviewed current files when reconstructing baseline, overlays the five tested production deltas, verifies the original ELF as data, executes both configurations and the entire old matrix, rejects compiled mutations and builds the server. Sparse preparation may supply `--baseline-source /path/to/repository`. Unrelated source changes are refused rather than silently accepted. Complete VM construction, original error execution, script loading/conversion/execution and service startup remain separate boundaries.
