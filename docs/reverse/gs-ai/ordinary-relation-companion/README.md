# Ordinary relation companion — static GS recovery, Phase 16

**A standalone .NET 8 library and pure trace tests, not a production AI.** This closes the ordinary pointer-relation control-flow boundary used by the previously recovered search caller. It does not connect to that frozen search package or change it. No original GS/Lua program was run or emulated.

## What is recovered

| Original FDE, end exclusive | Bytes | Compiled method / scope |
|---|---:|---|
| `4c8dc8..4c8f09` | 321 | `Relation4C8DC8`: one-level substitutions, context relation, table fallback |
| `96a358..96a490` | 312 | `ContextRelation96A358`: identity, lookup, expiry, value or erase/fallback |
| `96a6e6..96a73f` | 89 | `PairKey96A6E6`: ordered getter calls, signed ordering, wrap32 shift plus add |

Three compiled methods correspond to **722 bytes**. Seven additional tiny FDEs, **189 bytes**, establish required getter/iterator contracts or wrappers whose deeper tree callees remain unresolved. They are not seven extra implemented native functions. `source-map.json` pins all **10 FDEs / 911 bytes / 17 conditional branches / 18 call sites / 53 critical instructions** to the source ELF. The branch/call counts are decoded static sites, not executed native coverage.

Original provenance: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, `SO2GameSvrD` Git blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`. Derived ELF SHA-256:

```
ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
```

The input is ELF64LE x86-64, with no recovered DWARF/type layouts. Offset names here are opaque storage observations, not reconstructed C++ field declarations. Closest-symbol objdump annotations are removed because they are not proof of function names.

## Build and run (no original inputs needed)

Copy this directory anywhere, then **enter the copied directory**. Installations are not performed by this package; use an already installed .NET 8 SDK.

```sh
dotnet build tests/RelationTraceCheck.csproj --configuration Release
dotnet run --project tests/RelationTraceCheck.csproj --configuration Release --no-build
```

The same commands work in PowerShell. `global.json` selects .NET 8 (`latestFeature`). Empty `NuGet.Config` sources and `NuGetAudit=false` prevent package feeds being needed. Both projects set `ImportDirectoryBuildProps`, `ImportDirectoryBuildTargets`, and `ImportDirectoryPackagesProps` to false **before** explicit SDK imports. Compile items are whitelisted: only the two `src/*.cs` files enter the library; test fakes enter only the test executable. There is no package dependency or reference to the repository, frozen reports, absolute local paths, original ELF or game resources.

Observed with SDK 8.0.415: **build 0 warnings / 0 errors; 39 scenarios, 39 result assertions, 299 strictly ordered boundary operations**, matching `tests/trace-result.json`. An isolated copy under intentionally failing ancestor props/targets/packages files built and produced byte-identical JSON. `tests/build-receipt.json` records that limited check. These are self-written pure tests, not execution of original functions and not a proof of all-input equivalence.

For static source verification only, an authorized holder of the exact ELF can run Python 3 with existing GNU `readelf` and `objdump`:

```sh
python verify_source.py --elf /path/to/derived.data
```

On Windows, use an available compatible Python/binutils installation and a local path. The verifier reads the ELF and uses readelf/objdump as file analyzers; it never executes it. It writes no file unless `--output` is explicitly supplied. It verifies the SHA, ELF class/machine, FDE boundaries, code hashes, bounded disassembly, every listed call/Jcc, 53 critical instruction bytes, and two exact relocation/symbol entries. Original table/global contents are **not exported**. Different binutils textual formatting may fail the strict disassembly-text comparison even when raw bytes match; this is not a semantic mismatch. Preserve the frozen package; write any requested verifier output elsewhere.

## Original decision and read order

### `4c8dc8`: ordinary relation, not the separate `4c8f0a` path

1. Read first actor DWORD `+15c`. If exactly 7, read its signed DWORD `+e8`, obtain the fresh global pool pointer and call `4bb42e`. Replace the first local pointer only if the result is nonnull.
2. Repeat once for second actor. No recursion on a replacement that also has `+15c == 7`; no added zero/negative pool-index rejection. The meaning of 7 and `+e8` is not named as pet/owner/AI/template.
3. The original has late actor-null guards returning 1, **after** entry dereferences. They are retained in code, but unreachable in the supported valid-nonnull-entry domain. This is not a null-safe actor API.
4. Read first `+d8` as a null check; only if nonnull read second `+d8` as a check. When both checks pass, **reload second `+d8`, then first `+d8`**, then obtain the manager address and call recovered `96a358` with those reloaded pointers. Any result other than exactly 1 returns immediately, including 0, 4 or a negative value.
5. If a context check failed, or `96a358` returned 1, read first `+15c` then second `+15c` again. Only afterward read the relocated relation-table base. The DWORD element index is `signextend64(firstKind) * 16 + signextend64(secondKind)`. No clamp, sorting, ushort cast or enum translation is added. The table value is returned uninterpreted.

The table is required injected data. GOT `1e89fb0` has relocation to `g_cNpcToOthersRelation` at `1e94e60`, symbol size 1024 bytes; this establishes address/stride, **not values**. GOT `1e8e4c8` names `g_GlobalVariable`: pool pointer is loaded from root `+12a9e8`, manager is the **address** root `+1a2fb0`. A zero static GOT file slot is not evidence the runtime table is absent.

### `96a358`: identity/cache/expiry

- Null first or second context returns 0, with no key/map calls. Native pointer identity equality returns 4, with no key/map calls. Two distinct pointers with equal DWORD `+c` identifiers are not pointer-equal.
- Call the key helper, then Find on manager `+8`, then End on manager `+8`, then the known iterator-slot equality leaf. Only AL is consumed; the leaf is nonmutating `sete al`. Missing entry returns the **first context's DWORD `+78`**, not constant 1.
- For a found entry, call the known iterator dereference leaf (node pointer `+20`), then read QWORD entry `+10`. **Only this first read being zero** skips further expiry checking.
- If that first read was nonzero, call dereference again, reread QWORD `+10`, then read manager QWORD `+0`. The second value must be **strictly greater, signed64**. Equality expires. If the second read changes to zero, it is compared normally: 0 vs 1 expires, 0 vs -1 accepts. There is no second zero special case.
- A usable entry triggers another dereference call, then returns DWORD entry `+8`. An expired entry calls Erase with the iterator **by value**, ignores its return, then reads first context `+78`. The latter must observe post-Erase storage.
- Units and update source of either QWORD are unknown. “Expiry” describes this comparison, not Unix time, wall time, frame count or a proven live concurrency mechanism.

### `96a6e6`: key arithmetic

Call getter `4b9edc` on first context, then second; it reads signed DWORD `+c`. Compare these signed32 values. Return `unchecked((signedMax << 16) + signedMin)`. Native ADD, wrap32 and negative inputs are preserved: no bitwise-OR repair, 16-bit mask or validation. The original unused receiver in `4c8dc8` and `96a6e6` is not modeled as an extra game object.

## Required adapters and supported domain

`native-boundary-map.json` lists **10 native/direct-root signatures + 6 storage signatures** with original PCs, exact contracts and missing evidence. Every one is abstract and required; none defaults to true, a fabricated relationship or an empty table. Context facade identity is an additional invariant.

- Actual actor/context/manager/entry/pool/table storage, lifetimes, native pointer identity and relocated globals are absent. One context object must uniquely represent each original native pointer; do not use value-equality or construct duplicate wrappers for the same pointer.
- Find/End/Erase wrappers lead to `970658`, `97070e`, `97073a`; their inner tree algorithms, construction and ownership are **not recovered** here. They are explicit required interfaces, not an invented .NET dictionary substitute.
- Four tiny leaves have known contracts despite requiring storage adapters: context `+c`, first context `+78`, iterator-slot equality and node `+20`. They are not arbitrary unknown callbacks. Test fakes enforce getter values, pointer equality and stable entry identity, and do not mutate iterator slots in these leaves. The interface's `ref` preserves native slot passing, not permission to invent writes.
- Valid nonnull actor entries and valid manager/tree/entry backing when accessed are required. Canonical matrix kinds 0..15 on both axes are the supported table domain. Native out-of-object accesses, arbitrary ABI aliasing, pointer overflow, original fault/exception behavior and arbitrary concurrent memory corruption are not reproduced by managed interfaces.
- Separate repeated observations are retained. Scripted changes between observations show why caching/reordering is not permitted by this recovery; they do **not** prove such changes occur in the original runtime. Unknown Erase may affect storage; its order is preserved, not its unproved implementation.
- Special search selector `+15c == 13` calls `4c8f0a`, not this ordinary relation function. That separate 4505-byte function remains unresolved. This package does not replace it.
- No original relation enum, NPC template mapping, GS skill/network-ID conversion, Unity `567–570`, `11971`, or monster `2006–2009` bridge is claimed. Original commit co-location does not establish a loaded online build or matching Unity data.

## Test limits and negative boundaries

Strict queued traces reject extra, missing or reordered native/storage operations; every queue must be consumed. Cases cover pool substitutions on both actors and null retention, no recursive replacement, context-check short circuits vs reloaded pointers, missing/same/distinct contexts, override values 0/1/-7/8, matrix endpoints 0/255, signed key extremes, zero/nonzero/equal/past/future/negative/min/max thresholds and fresh second reads. Erase is scripted to change first fallback storage before the known getter runs.

All ordinary reachable branch sites have selected trace references in `source-map.json`; the two late actor-null guards have no supported-domain test, and no claim of exhaustive input/side-effect or native ABI coverage is made. Test fixture results are deliberately hypothetical, not extracted original table contents. The independent search audit remains separate and frozen.

## Files and publication

Publish only the files in `manifest.json` plus that manifest. Bounded asm is source evidence; test/source map/README are newly written recovery work. No ELF, full original relation table, runtime backing, credentials, Lua, binaries, `bin`, `obj`, Python cache, isolated-copy build output or local raw build logs belong in the publication. Manifest entries bind each file to its SHA/size and origin; SDK configuration copies have exact prior-source hashes. Suggested repository destination: `docs/reverse/gs-ai/ordinary-relation-companion/`, outside every production compile glob. This stage neither modifies nor imports old frozen packages.
