# Four ordered KPlayer prerequisites: +6838, +68c8, +68f8, +47120

## Usable owned state

`New_OwnedPlayer6838Cohort.New_ConstructConsecutivePrerequisites()` creates four independently held prerequisites in the real source order. Each address-qualified factory also works independently. This BCL-only module edits no shared factory and introduces no complete Player, Player pool, capacity change, task authorization, task read/write gameplay, world database or host callback.

Actual representation:

- +6838: owned lifetime identity with **zero known native bytes**; its fully decoded source constructor is empty with respect to the object
- +68c8: three actual nullable pointer-identity fields with source-knownness bits, not a metadata-only vector facade
- +68f8: two actual byte arrays of **262,144 and 2,048 bytes**, with independent source-knownness flags; small typed flags, DWORD and owner-null field; no per-byte object/record arrays
- +47120: only one typed DWORD, owner-null identity, and source-knownness bits; **no array for the 0x40018 logical footprint** and no inferred zero prefix

The data arrays are private behind retained-view-safe APIs. NEW cleanup clears the actual arrays, sets the views' private backing references to null, and drops the member's view references. Retained public views reject reads; failed partial construction uses the same actual clear/drop policy. This relinquishes this representation's references, not a guarantee of immediate CLR garbage collection/deallocation. Tests independently retain the raw arrays to confirm clearing and retain the views to confirm reference removal.

Warm construction plus disposal allocates **264,888 CLR bytes per cohort**, including the 264,192 raw backing bytes and excluding one-time metadata/test diagnostics. This is not retained size, peak memory, native sizeof or a full-Player pool budget. The four logical extents sum to 526,400 bytes, but the large unknown fourth-member prefix consumes no backing. Diagnostic byte copies are bounded to 4,096 bytes; compact range summaries describe knownness. No 1,800-Player construction or allocation experiment is performed.

## Original source proof

Authority: static decoder-verified original ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. `evidence/construction-contract.json` freezes all local function bytes/hashes, actual constructor and cleanup callsites/this setup, normal calls/stores/reads/branches, import binding and compact final byte ranges. Static disassembly/symbolic analysis never executes the original ELF or native libraries.

| Player offset | Real call | Normal functions / calls / writes / object reads | Logical extent | Known / unknown bytes |
|---|---|---|---|---|
| +6838 | `4d9200 -> aaa044` | 1 / 0 / 0 / 0 | 0 | 0 / 0 within represented extent; all other offsets unknown |
| +68c8 | `4d9212 -> 4f41c0` | 5 / 4 / 3 / 0 | 0x18 | 24 / 0 |
| +68f8 | `4d9224 -> 7e6104` | 3 / 4 / 7 / 0 | 0x40810 | 264206 / 2 |
| +47120 | `4d9236 -> 51eba8` | 1 / 0 / 2 / 0 | 0x40018 | 12 / 262156 |

Each memset is one exact-range store operation. No constructor reads prior object state or reaches native allocation/free. Footprints are independently derived from accesses, not adjacent Player offsets; native sizeof and original enclosing class names remain unproved.

### +6838: exactly empty, not unknown successful work

Every byte of `[aaa044,aaa04e)` is decoded: frame setup, stack save of `this`, leave and return. There are no object/global reads, writes or calls. The fresh owned representation records the construction/lifetime transition but does not invent any native field value. Constructor-unwind `4d9feb -> aaa04e` with this=Player+6838 independently pins `[aaa04e,aaa058)`, also a complete object-effect-free body. Only these exact bodies are classified as empty; other missing destructors do not inherit that classification. Neither body establishes a gameplay-ready state.

### +68c8: three null words and exact fresh-null cleanup

Complete construction chain:

`4f41c0 -> 4f66f2 -> 4f9e12 -> 4fcf68 -> 4fe92c`.

The leaf `[4fe92c,4fe936)` has no object effects. On return, stores at `4f9e2e`, `4f9e39`, `4f9e45` write null to +0, +8, +10 in that order. The NEW view holds three fields and updates knownness only after each actual assignment. No element type or nonempty behavior is inferred merely from vector shape.

Unwind `4d9fcc -> 4f41da` with this=Player+68c8 proves the cleanup entry. Fresh-null closure is **10 functions / 9 calls / 5 object reads / 0 writes**:

- `4f679a` returns the same header identity
- `4f41fc` reads end +8; `4f4204` reads begin +0
- `4f67a8 -> 4f9e9e -> 4fcfae` reaches the independently decoded object-effect-free leaf
- `4f670c` reads capacity +10 at `4f671f`, begin +0 at `4f672a`, and begin again at `4f6752`; null subtraction, arithmetic shift and multiplication prove zero distance on this exact path
- `4f9e6a` sees null and skips native release through `4fcf8c -> 13543c0`
- `4f66d8 -> 4f9e50 -> 4fcf82` reaches another complete object-effect-free leaf

The managed cleanup reads the actual held fields and requires the proved all-null state. Unknown/nonfresh state is rejected before any cohort release; native nonempty arithmetic, element/free behavior, allocator hooks and native exception routing remain unimplemented. The representation is locally owned so individual source writes and partial knownness are testable; no shared factory signature or source identity is relabelled.

### +68f8: actual bounded raw storage and seven ordered writes

`7e6104` calls `7e612a`, which calls `7e6154`. Exact source write order is:

1. `7e6171 -> memset@44b268`, destination this+0, value 0, size **0x40000**
2. `7e618d -> memset@44b268`, destination this+0x40000, value 0, size **0x800**
3. `7e6196`: BYTE +40800 = 0
4. `7e61a1`: BYTE +40801 = 1
5. `7e61ac`: DWORD +40804 = 0
6. after the helper returns, `7e6146`: QWORD +40808 = null
7. after that helper returns, `7e6120`: BYTE +40800 = 0 again

Bytes +40802/+40803 are unwritten and remain unknown; no backing is allocated for them. Bytes beyond +4080f remain unknown. The final repeated flag store really executes; a test perturbs the same field between steps 6 and 7, and a compiled mutant omitting the store is rejected. The two managed arrays are real held mutable state, not virtual all-zero answers. Tests poison them before the source clears and observe directly altered bytes afterwards.

The exact memset PLT/GOT symbol is pinned. Native provider body, ABI/performance/global effects, allocator hooks and exception effects are not recovered. The explicitly NEW managed adapter performs exact-range array clearing, separating physical CLR allocation from source knownness. A successfully allocated yet uninitialized backing remains source-unknown. No later storage lookup, update, validation, permission or task gameplay method is implied.

There is **no matching +68f8 destructor call in the audited Player constructor-unwind inventory**. The proof records independently decoded this offsets for that inventory. Original destruction remains unproved: `sourceDestructorRecovered=false`, `freshCleanup=null`, and public cleanup-write metadata returns null. NEW managed clear/drop is explicitly labelled and never advertised as an original destructor/reset.

### +47120: two sparse tail fields, no initialized large prefix

The complete body `[51eba8,51ebcf)` stores DWORD zero at +40008 (`51ebb4`) and owner null at +40010 (`51ebc2`), in that order. It makes no calls and reads no prior object bytes. The entire `[0,40008)` prefix and `[4000c,40010)` gap remain unknown. This representation allocates no native-sized block, zero array or rich byte-state array for that space; it holds only the proved typed fields plus knownness.

No matching +47120 destructor is present in the audited constructor-unwind inventory. This is not evidence of a trivial destructor. Its lifetime release is `NewDropOnlyNativeDestructorUnproved`, with zero claimed source stores. Nearby `51ebd0`, `51ec10` and other host/global/owner-dependent methods are outside the closure. They are not called or replaced with successful no-ops.

## Failure, lifetime and validation

All managed allocation, failure and resource policy is NEW. CLR exceptions propagate; a failed construction never returns a partial root. Completed predecessor members are disposed in reverse source order. Failed current members drop only their obtained NEW resources and do not claim recovered C++ unwind routing or a missing source destructor. Twenty injected allocation/source/publication boundaries are tested four times each. Tests verify exact compact knownness prefixes; poison actual obtained backing before failure; then verify real clearing, private-reference nulling, retained-view guards and completed-predecessor order.

The owning cohort preflights all complete members before any disposal. Borrowed members cannot independently destroy it. Individual factory disposal is supported and idempotent. Source cleanup summaries, actual backing release and unproved native behavior are separate. Fixed source facts are mapping/oracle metadata only; actual constructors assign fields, clear held arrays and change knownness, while tests perturb actual state to reject counter/metadata-only substitutions.

Final checks:

- 2,371,467 managed assertions, including full per-byte walks against compact static range oracles
- 18 static negative proofs and 8 nonzero incoming-memory patterns
- 10 independently compiled behavioral mutants, each successful Release build followed by assertion failure
- serial .NET 8 default-project-reference Release build (`-m:1`)
- fresh whitelist-only snapshot of 17 files

This module has no shared project or factory reference, so no old source is rebuilt or changed by its tests. Parent integration is responsible for aggregate full-server compilation. Bare parallel Restore previously failed in parent-reproduced earlier work with exit 1 and zero diagnostics; no bare parallel success or cause is claimed here. Validation logs use the accepted serial build and distinct output directories.

The tracked unresolved initial Player positions decrease **36 -> 32**. The whole Player is still uncomposed; 23 later local-call phases and 100 direct root stores in the original inventory remain outside that complete composition. The next real initial call is `4d9248 -> a8d350` at Player+871a8. This slice stops at the four-member boundary.

## Reproduce

Set `GAME_DEV_ENV` to the authorized official .NET 8 SDK environment script, `ELF` to the verified original ELF, and `PUBLISHED_ROOT` to the read-only integrated repository/dependency source. Run from the slice or integrated repository:

```sh
source "$GAME_DEV_ENV"
python -B tools/gs_player_cohort_6838/verify_elf.py --elf "$ELF"
python -B tools/gs_player_cohort_6838/test_static_contract.py --elf "$ELF"
"$DOTNET" build tests/GsFoundation.PlayerCohort6838/GsFoundation.PlayerCohort6838.Tests.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/player-cohort-6838/bin/tests/Release/net8.0/GsFoundation.PlayerCohort6838.Tests.dll
python -B tools/gs_player_cohort_6838/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_cohort_6838/test_compiled_mutants.py --output runtime/mutants-fresh
python -B tools/gs_player_cohort_6838/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/isolated-fresh
```

Outputs must be new directories; no old runs are deleted. The strict whitelist covers 14 new files, itself, and two unchanged old/new-hash-pinned static dependencies. Integration verification must stay outside the four scoped delivery directories. Native input and original code are never executed. No Git or target write is performed by this slice.
