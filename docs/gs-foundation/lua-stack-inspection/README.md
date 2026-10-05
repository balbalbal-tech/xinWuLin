# Actual Lua stack argument inspection

This group adds read-only argument inspection to the **existing actual `Recovered_StackStorageOwner`**: stack height/space, acceptable positive/negative indexing, raw type, type name, string-compatible type and C-closure classification. The APIs inspect the same owned cells and actual held closure identity. There is no second stack, copied runtime, producer advancement or registration state.

This is useful groundwork for later original host-argument checking and diagnostics. It does not load or execute a script, call a closure, implement a function body, convert a number/string, or certify a VM. Its direct tests create genuine table, closure, string and userdata values through previously accepted independent storage producers; no global table assignment, stdio or rehash is needed for these fixtures. Existing regression suites retain their already accepted narrower scope.

The [f9935c initialization boundary and both safety pauses](../../gs-reconstruction/CURRENT_BOUNDARIES.md) remain unchanged. This component does not depend on, recreate, restart or provide an alternate entry into `_STDERR`/mixed64→128. NPC column16 remains paused. Original GS/native/Lua and worlddb-derived authority remain excluded.

## Closed original function/data evidence

The fixed decoded ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Its FDE records establish all seven complete function extents, totaling425 bytes. The [frozen evidence](evidence/elf-contract.json) contains every byte and hash, direct call edges, the exported data object, its GOT relocation and actual literals.

| Entry and exclusive end | Size | Supported upstream semantic alias | Original calls |
|---|---:|---|---|
| `f84c0e..f84c6c` | 94 | luaA_indexAcceptable | none |
| `f84cce..f84cf7` | 41 | lua_stackspace | none |
| `f84cf7..f84d20` | 41 | lua_gettop | none |
| `f853d9..f85413` | 58 | lua_type | f84c0e |
| `f85413..f85440` | 45 | lua_typename | none |
| `f85440..f85495` | 85 | lua_iscfunction | f84c0e |
| `f854f9..f85536` | 61 | lua_isstring | f853d9 |

The [official Lua4.0.1 lapi.c](https://www.lua.org/source/4.0/lapi.c.html) supports the listed semantic correspondences. None of these seven functions is an exact exported ELF symbol. Production methods therefore retain address-qualified names; the aliases are documentation, not an original-name or whole-runtime equivalence claim. The original ELF governs widths, branches, data and results. No upstream code is substituted, compiled or executed.

`luaO_typenames` **is** an exact exported64-byte data object at`1c1dc60`. The `f85427` load uses GOT entry`1e8d5b0`, whose `R_X86_64_GLOB_DAT` relocation names that symbol. Its eight real entries are userdata, nil, number, string, table, function, the empty string, and lightuserdata. In particular, entry6 is not an invented type label or a missing input; entry7 is the source literal lightuserdata. Type−1 selects the separate `no value` literal at`157f0f6`. The managed read-only table retains the proven original object name, with immutable ASCII string observations. Recorded literal addresses are fixed-file provenance, never manufactured live pointers.

The verifier checks complete425-byte spans, exact FDE ends, the closed call graph, absence of nonlocal stores, signed index branch, unsigned top comparison, absent-value−1, raw DWORD type read, ushort C-closure kind, number/string type tests, all64 name-table bytes and the relocation/literals. It reads the original file solely as bytes and disassembly.

## Same-held-state semantics

- Height reads top `+00` first and Cbase `+20` second, returning their16-byte-cell difference. Space reads limit `+10` first and top second. Negative differences are preserved; no readiness or nonnegative clamp is added
- A nonnegative index computes `Cbase + index - 1`, with the signed32 argument widened before subtracting1. Only then does the source read top and return null if the candidate is at/above top
- A negative index computes `top + index` and does not read Cbase or perform the source's upper-index null check. Existing owned cells below Cbase can therefore be observed when the source permits them; index0 is not blanket-rejected if `Cbase-1` is an actual held cell
- The typed managed domain permits one-past positions for arithmetic, but a dereference must resolve inside the same live cell backing. Physical underflow, a foreign backing, and a position beyond one-past are explicit NEW admission refusals, not original absent-value returns
- Type reads the actual four known tag bytes. Uninitialized/unknown cell bytes remain unavailable. Known raw32-bit tags are preserved, including a private test observation of tag−1; that observation is distinguished from the original absent-index branch
- String classification returns true for raw type2 or3. It neither parses nor converts a value
- C-function classification returns false for a known non-function type without reading a closure. For type5 it requires the actual live held closure reference and both known bytes of its kind at`+18`; every nonzero ushort is true, not only1. A missing, released or partly unknown closure is unavailable, never an invented false result. No function identity is called
- Type-name inspection permits−1 and actual table entries0..7. The original other-index path has no bounds guard; the managed adapter refuses all other indices with a distinct NEW outcome instead of performing an unsafe table read or inventing a name

`New_StackInspectionOutcome.OriginalNoValue` identifies the original upper-index null branch. Its type result is−1, while its classification results are0. Unknown source state and NEW domain rejection instead carry a null scalar result and, where applicable, the first unavailable source-read address. These outcomes must not be collapsed into an ordinary false/absent result by later callers.

The managed C-function classifier reuses the group's pure type reader; the original C-function body calls the index helper directly and then reads its tag. This is explicit managed code reuse of identical read semantics, not a claim that the compiled managed call graph duplicates the native call graph. No original pointer bits, receiver allocation or ABI compatibility are inferred.

Existing exclusive/non-concurrent ownership remains required. An already disposed stack throws before the source reads, using the existing NEW lifecycle rule. Reading the group does not allocate owned stack/table/string/closure/userdata resources or alter source accounting. The managed static name-table metadata is an adaptation, not an original allocation. Inspection leaves control words, hook observations, resource identities, raw/knownness bytes and source-store history unchanged.

## Acceptance and reproducibility

[Acceptance](evidence/acceptance.json) uses baseline `ee663ee9ea91aef4500ff77862d0643f55910d1a`. All339 pinned baseline files were independently matched to the actual GitHub blob tree. Production only adds `Recovered_StackInspection.cs`; no existing source, project, test or frozen evidence file is modified.

- Debug and Release each pass10 scenarios /15,560 assertions. Their result and actual-value vectors are identical
-7,168 index cases use a separate arbitrary-width integer oracle across512 real same-backing layouts, signed32 extremes, zero, negative indices, equality with top and one-past arithmetic
- Actual table/C-closure/string/userdata identities are inspected in both index directions; unknown bytes, unusual raw tags, half-unknown/nonzero ushort kinds, released closures, wrong backing and source read ordering are checked
-1,100 full API traversals preserve the captured raw bytes, knownness, typed identities, control fields, source accounting and backing sizes. Compiled inspector bodies contain no receiver/array stores or producer/invocation calls. Existing real cleanup releases the objects afterward
- Raw number/nil/lightuserdata or corrupt/unknown state tests use explicitly private observation fixtures. They are not new production imports or claims that the corresponding missing value producers now exist
- Four unchanged old suites run against baseline and candidate: StackStorage14/17,423, StackTablePush18/1,628, ColdStartup72/26,208 and HookSetters9/17,200. All nine JSON outputs are byte-identical across versions
- Six compiled mutations are rejected by actual assertion failures: positive off-by-one, negative indexing from Cbase, accepting equality with top, unknown type becoming absent, rejecting number as string-compatible, and requiring closure kind exactly1. Correct source is restored, rebuilt and rerun
- Full server Release compilation passes with zero warnings/errors. All builds are serial `-m:1`; building the historical server entry is not a recovered startup test

Reproduce from a complete repository with .NET8, Python3, readelf, objdump and the fixed original input:

    GS_ELF=/path/to/SO2GameSvrD.unpacked.elf \
    DOTNET=/path/to/dotnet \
    bash tests/GsFoundation.LuaStackInspection/run-tests.sh --mutants

Use `--output /new/empty/path` for another run. The runner refuses to overwrite nonempty evidence. It reconstructs isolated baseline/current trees from exact SHA256 [pins](evidence/dependency-pins.json), adds only the new production file and tests, then performs static, managed, old-output, mutation and full-build checks. A staged preparation can supply `--baseline-source /path/to/repository`. Native GS/Lua are never run. Original script loading/execution, conversions, hook invocation, complete runtime construction and application startup remain separate work.
