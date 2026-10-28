# Recursive predicate companion — static GS recovery, Phase 18

Standalone .NET 8 recovery of `5d0c1a` and its complete small direct-call graph. **No original GS/Lua execution or emulation, no production connection, no full-AI claim.** Older frozen packages are unchanged.

## What became concrete

The six recovered function bodies contain **477 bytes**, **11 conditional-branch sites** and **8 call sites**. Every direct-call target is one of these six functions, including one self-recursive call. There is no remaining opaque *native callee* in this slice; **five required storage/global-root interfaces** still lack real backing. This is control-flow closure, not a complete game environment.

| FDE, end exclusive | Bytes | Method |
|---|---:|---|
| `5d0c1a..5d0d24` | 266 | `Predicate5D0C1A` |
| `4bb42e..4bb46b` | 61 | `PoolLookup4BB42E` |
| `4b9eca..4b9edb` | 17 | `Dword08_4B9ECA` |
| `4d492a..4d4971` | 71 | `Action5Or6_4D492A` |
| `4d4906..4d492a` | 36 | `ActionEquals4D4906` |
| `4d483a..4d4854` | 26 | `Attribute4D483A` |

```
5d0c1a
  -> 4bb42e             pool bound/base/entry reads
  -> 4b9eca             linked actor DWORD+08
  -> 5d0c1a             self recursion, only on matching link
  -> 4d492a             two short-circuited equality calls
       -> 4d4906        fresh actor DWORD+140 each call
  -> 4d483a (C1, C2)    raw attribute-array reads
```

The same source ELF also supplies two bounded ActiveAttack2 caller excerpts, `e09283..e09293` and `e0b1bc..e0b1cc`, **32 bytes** total. They pass an actor, call `5d0c1a`, test EAX and branch on nonzero. This package does not rename the result as a guessed gameplay state or replace all surrounding caller conditions. It is **not** the candidate-gate virtual slot from `5d0b00`; the prior gate package proved different slot targets for its pinned registry classes.

## Exact decision/read order

1. Read signed DWORD `actor+e8` as a link index.
2. Read the global pool root **before** calling the pool helper, even for negative indices. The source loads the GOT entry for `g_GlobalVariable`, then QWORD root `+12a9e8`. Each recursive invocation reloads it; no root is cached across a chain.
3. The pool helper returns null immediately for a signed negative index, without reading its receiver. Thus a null pool plus negative index does not require a dereference. For a nonnegative index it reads signed DWORD pool `+8`; `bound <= index` rejects, including equality or a negative bound. On admission it loads QWORD pool `+0`, sign-extends the index, scales by 8 and loads the actor pointer. No added null guard or bounds repair exists.
4. A null linked actor skips both identity reads. Otherwise read linked actor DWORD `+8`, **then** original actor DWORD `+ec`, and compare their 32-bit values for equality. These are opaque comparison fields, not a proved Unity/network-ID mapping.
5. If equal, immediately return the recursive predicate result on the linked actor. There is **no `+15c` gate**, self-pointer rejection, visited set, depth cap, local action check before recursion, or local post-recursion check.
6. If the link was null or mismatched, apply local checks to the **original actor at this recursion level**. Read DWORD `+140` and compare to 5. If equal, return 0. Otherwise read `+140` **again**, compare to 6, and return 0 if equal. These are equality tests, not flags; no names for states 5/6 are inferred.
7. Read attribute index `C1` from base `actor+1c0`, i.e. DWORD `actor+4c4`, **once**. Keep the captured value. If bit `2` is set, return 1. Otherwise if `(value & 0xc000) == 0x4000`, return 1.
8. Otherwise read attribute index `C2`, DWORD `actor+4c8`, and return canonical 1 iff bit `1` is set, else 0. Other C2 bits do not accept.

`4d483a` is a raw DWORD indexed read, not an opaque modifier evaluator in this specific binary. Its index is sign-extended **before** multiplication by 4. The managed method accepts an actor facade as an explicitly documented projection of the original receiver `actor+1c0`; the byte-offset arithmetic uses `long` so large/negative indices are not accidentally wrapped to 32 bits.

A concrete repeated-read distinction: observations `+140 = 6` followed by `+140 = 5` make `4d492a` return **0**, not 1. Replacing it with one cached `action == 5 || action == 6` would change this ordered-observation behavior. In contrast, the two C1 bit checks use one captured attribute value and must not reload C1.

This link traversal differs from the ordinary relation companion: `4c8dc8` substitutes only when `+15c == 7`, only one level, without this `linked+8 == actor+ec` gate. There is no evidence permitting both paths to be replaced with one invented “owner resolver”.

## Recursion and termination domain

The core preserves direct recursion, with no invented limit or cycle-return value.

- A finite observed chain terminates when a lookup yields null or the two comparison DWORDs differ. It then returns that terminal actor's local result unchanged through its callers. Valid accessed storage and enough native/managed stack are prerequisites; this does not prove stack-layout or resource-exhaustion equivalence.
- A fixed, valid self-link or multi-node cycle with matching comparison DWORDs has no terminating branch in this source. The existence of a finite actor pool alone does not guarantee termination. Local action/attribute values are never reached while all links continue matching.
- Repeated identity is not itself a stopping condition: one pure test follows a self-link once and then observes a mismatch, terminating normally. Adding a visited-set shortcut would change that trace.
- The tests exercise finite chains of 1, 2, 8 and 64 actors, each with return 0 and 1. **64 is a test size, not a recovered safe maximum.** No arbitrary-input termination theorem or original runtime maximum is claimed.
- Four cycle-prefix tests follow a self-cycle/two-node cycle for 2 or 5 matching edges, then the **test storage adapter** throws `TestObservationBudget` at the next root observation. The caller catches this sentinel outside the core. It is instrumentation to prevent a hanging test, not a production timeout, a recovered depth guard, a false return or an original stack-overflow run.
- A different sequence of scripted reads is hypothetical boundary data, not proof of live mutation/concurrency. Both fresh reads and intentionally captured locals are preserved without assuming such mutation occurs.

## Build and pure tests

Copy this directory, enter it, and use an already installed .NET 8 SDK:

```sh
dotnet build tests/PredicateTraceCheck.csproj --configuration Release
dotnet run --project tests/PredicateTraceCheck.csproj --configuration Release --no-build
```

These commands also work in PowerShell. No install/download is performed. `global.json` selects .NET 8 with `latestFeature`; empty NuGet sources and disabled audit require no package feed. Both projects disable ancestor `Directory.Build.props`, `.targets` and `Directory.Packages.props` imports before explicit SDK imports. Compile white lists include only two library sources or two test sources. No test fake enters the library. No earlier package, game data, original binary, absolute path or production project is needed.

Observed with SDK 8.0.415: **0 warnings / 0 errors; 65 scenarios / 65 result assertions / 1,334 strictly ordered boundary operations**. A copied directory under intentionally failing ancestor build files produced byte-identical JSON. The test result breaks down as:

- 54 finite-valid-storage traces;
- 5 address-arithmetic-only observations (not claims that extreme offsets have valid game backing);
- 4 explicitly externally bounded hypothetical cycle prefixes;
- 2 outside-domain managed null-storage fault witnesses, **not native crash equivalence**.

`tests/trace-result.json` records every operation and domain label; `tests/build-receipt.json` binds final source hashes and isolated-build results. Queues reject missing, extra and reordered observations and must be fully consumed. Pool signed bounds, null array entries, identity mismatch, child propagation, fresh roots, action repeated reads, C1 masks and C2 low-bit boundaries are covered. These are self-written pure tests, not an independent all-input equivalence proof or execution of original functions.

## Source verification and provenance

Original repository `balbalbal-tech/gs`, commit `5988037fa7f800370581c30c23d3b12a37655a9c`, `SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`. Derived ELF SHA-256:

```
ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
```

ELF64LE x86-64, no recovered DWARF/type layouts. Names such as capacity/action/link are based on the observed use, not original member declarations or gameplay enum identification.

With the authorized exact ELF and existing Python 3/GNU binutils:

```sh
python verify_source.py --elf /path/to/derived.data
```

Use compatible tools/local paths on Windows. The verifier never executes the original program. It writes no file unless `--output` is requested; put such output outside the frozen package. It checks the input SHA/class/machine, six exact FDEs/hashes/disassembly, all 11 Jcc/8 calls, **39 critical instructions**, callee closure including one recursive call, both caller slices and the global-root symbol/relocation. Formatting differences between objdump versions may fail the strict text comparison even when code bytes match. Counts are static sites, not native executed coverage.

## What remains absent

`native-boundary-map.json` identifies the five mandatory signatures: actor DWORD reads, fresh global pool-root read, signed pool bound, pointer-array base and QWORD actor entry. They have no default implementation. Actual allocation, global loading, actor/pool identity and lifetime, synchronization, valid backing and any link-creation mechanism remain unknown/unprovided. A closed direct-call graph does not establish them.

Valid actor entries and valid storage whenever the source dereferences it are required. The native source has no added positive-index null-pool or null-array guard; managed tests preserve that absence, but managed exceptions, native faults, ABI aliases, address overflow and stack exhaustion are outside equivalence claims. Pinned instruction predicates do not authenticate Unity `567–570`, `11971`, monster `2006–2009`, skill/display IDs, or a live build loaded with the examined data. No original/Unity bridge or production AI is supplied.

## Publication

Suggested destination: `docs/reverse/gs-ai/recursive-predicate-companion/`, outside production compile globs. Publish only `manifest.json` and its listed files. Exclude `bin`, `obj`, Python cache, isolated build copies and raw local build logs. No original ELF, full table, Lua, runtime data, credentials or compiled binaries are included. Each file has size/hash/origin metadata; prior frozen artifacts are read-only and unchanged.
