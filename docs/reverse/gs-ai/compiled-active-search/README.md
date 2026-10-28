# Recovered active-search companion — Phase14

This independent .NET8 module narrows the previously opaque `Search641C32`
boundary by implementing its original region/list traversal and candidate
selection control flow. **It does not change the frozen ActiveAttack2Core, supply
a live native environment, run original GS/Lua, or connect production/Unity.**

## Build the pure tests

With an installed .NET8 SDK, from a writable copy of this directory:

```text
dotnet build tests/SearchTraceCheck.csproj -c Release
dotnet run --project tests/SearchTraceCheck.csproj -c Release --no-build --no-restore
```

No package dependency, game data or original ELF is needed for this build/run.
The projects select the local empty-source NuGet.Config, disable ancestor
Directory.Build.props/targets/Directory.Packages.props imports before SDK props,
and explicitly whitelist the two library and two test sources. The test fake is
not compiled into the library. The verification platform was Linux/.NET8.0.415;
relative-path projects are portable but Windows execution was not tested here.

Result: **29 pure scenarios /29 explicit outcome assertions /700 strictly queued
boundary operations**, including375 native-interface operations. All pass. The
700 includes direct storage/address projections, not700 original native calls.
One additional **intentionally unscripted operation is rejected** to test failure
on missing dependencies; its attempted trace is retained separately. None of
these numbers measures native-program execution or exhaustive equivalence.

## Original source and supported entries

Only four **already-recovered** complete FDEs are used; no new FDE was added:

| Public entry | Original half-open FDE | Bytes | Role |
|---|---|---:|---|
| Search641C32 |641c32..641c74|66|Ordinary entry fixes relationMask8, excludedUID0, allowWithoutGate0|
| SearchRegions641AB4 |641ab4..641c31|381|Own region then eight neighbor slots, strict best replacement|
| SearchOneList6422FE |6422fe..64255e|608|Ordered candidate checks and wrapped Manhattan nearest selection|
| ProactiveIndexE0A656 |e0a656..e0a6d9|131|Separate final-winner flag filter and index return|

Total: **1,186 original bytes**,20 decoded calls and19 conditional branches.
`source-map.json` records original offsets/hashes and the unchanged prior asm
source paths. `evidence/*.asm` contains only these four bounded disassemblies.
Original GS provenance is
`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, blob
`dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`; derived ELF SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
No original binary, full table, credentials or runtime save is shipped.

The ordinary entry has no AI member-table mutation machinery. The parameterized
region/list helpers implement the complete visible parameter branches of their
FDEs, but expose value/opaque-handle projections, not a general native ABI or
recovered C++ type layout. Region/world/list/actor names describe observed use;
there is no DWARF type recovery. The unused native manager/AI receiver parameters
are not re-created as fake objects.

## Exact traversal and call order

### Region traversal: cached world, fresh region observations

`641ab4` reads the world-table pointer from the root at1e8df68, then actor+74 and
selects the world by signed index*0xc70. **That world pointer is cached for the
entire scan.** It reads world+18, actor+7c, computes region index*0x1f88 and passes
region+8 as the own list. The own list is searched first.

Each neighbor slot0..7 then performs:

1. Fresh world+18 region-base read; fresh actor+7c read; neighbor DWORD at
   `sourceRegion+0x128+4*slot`.
2. If that first neighbor value is signed negative, skip it. Zero is allowed.
3. Otherwise read world+18 **twice** (`641b88` destination base, `641b90` index
   source base), then actor+7c **again**, then the neighbor DWORD **again**.
4. Compute the destination using the first captured base and the second neighbor
   value. There is **no second sign check**, deduplication, sorting or snapshot.
5. Search that list independently. Replace the cross-region winner only if this
   list's returned distance is strictly smaller; equal distance keeps the earlier
   region/node. Empty lists return null with65535 and do not improve an equal best.

The fixture deliberately varies all these read results, including a nonnegative
first neighbor and negative second value, and returns different base handles.
This establishes the required observation order in the pure model. It does **not**
claim negative array indices are valid in a real deployed GS; actual pointer
validity is an external premise, and no fabricated safety repair is inserted.

### Candidate traversal: every rejected node still advances afterward

Each list initializes its own signed bestDistance=65535, then calls Position(self)
**even for an empty list**, then First(list). That self position stays captured
for this list, but the next list obtains it afresh.

For every nonnull node, in order:

1. Read node+18 and call the fresh global actor pool lookup. Null skips the rest.
2. Call candidate UID; equality with excludedUID skips the rest. The ordinary
   entry excludesUID0; no explicit self-pointer exclusion is added.
3. Read actor+15c. If exactly13, Index(candidate) **before** Index(actor), then
   Relation4C8F0A(actorIndex,candidateIndex,0). Otherwise Relation4C8DC8 receives
   actor/candidate pointers. The numeric13 is not named as a recovered enum.
4. Require relation&mask !=0. Unless allowWithoutGate !=0, CandidateGate5D0B00
   must return nonzero. Nonzero bypass skips that call, not the later filters.
5. ActionEquals5 must be0; then ActionEquals6 must be0; then Attribute(C2)&1 must
   be0. Each rejection short-circuits later callbacks.
6. Position(candidate), then signed wrap32 arithmetic:

   `d = wrap32(AbsWrap32(wrap32(selfX-x)) + AbsWrap32(wrap32(selfY-y)))`

   Admit only `d < vision && d < bestDistance`, both strict and signed. The initial
   upper bound65535 is not a saturation clamp: equality fails, and overflow can
   produce an admitted negative result. INT_MIN absolute remains INT_MIN.
7. Fetch Next(current node) **after** all preceding callbacks, including every
   rejection path. There is no early exit at distance0 or snapshot iterator.

### Final-winner filter is separate and does not retry

`Search641C32` returns the raw selected actor; it does not apply mask80000.
`ProactiveIndexE0A656` reads visionF10, performs that search, then checks only the
final winner's Flags1448&80000. Null/flagged winner returns0 without rerunning the
search; an unflagged winner calls Index once. A valid runner-up is not substituted.

The frozen ActiveAttack2Core **already implements this outer wrapper** and later
pool/distance/acquisition gates. A future adapter for its `Search641C32` boundary
must delegate the **raw search**, not this filtered index wrapper or a prefiltered
candidate enumeration. No such adapter is provided here.

## Required environment — no defaults

`native-boundary-map.json` lists every member's exact original address/PC,
observed operands and remaining evidence/adapter requirement:

- **13 required native/direct-root operations:** world root pointer loads;
  position; First/Next; actor pool; UID/index; both relationship functions;
  candidate gate; action comparison; attribute; final flags.
- **7 required storage/address member signatures:** actor DWORD reads; signed
  world address arithmetic; world region-pointer reads; signed region address
  arithmetic; neighbor DWORD reads; region+8 list address; node DWORD reads.

All20 are abstract. Address-arithmetic projections must represent the original
address selection, **not add new callbacks/gameplay, bounds repair or dictionary
fallbacks**. The fake exists only under tests and refuses unqueued observations.

Still unresolved for a live implementation:

| Boundary | Required premise / missing implementation |
|---|---|
| World/region backing | Correct pointer bases/strides, ordered repeated reads, valid object storage/lifetime; no guessed .NET collection mapping |
| Lists/nodes/pool | Actual intrusive list order/link changes, node+18 index, pool backing/null behavior and lifetime; no sorting, dedup or inferred Unity IDs |
| Relations4c8dc8/4c8f0a | Complete original relationship rules and mutable manager state; no default enemy/faction model |
| Gate5d0b00 | Original flags and current-AI virtual20 backing; prior bounded gate analysis is not a live adapter |
| Attribute/action/UID/index/flags | Original backing, signs, modifiers and observable side effects; no synthetic defaults |
| Position | Original world/region/coordinate conversion and output semantics; no Unity unit conversion or navigation implementation |
| API projections | Valid actor/list handles; finite valid chains; original ordinary private/nonaliased distance/position out-slots |
| Exceptions/concurrency | No invalid native pointer fault emulation, arbitrary asynchronous mutation proof, or invented cycle guard; arbitrary caller output aliasing is outside the value-result API |

The search companion uses its own opaque actor/storage interfaces so it is
independent of the frozen core. An eventual identity-preserving facade between
the two interface sets is an additional obligation, not an automatic cast or a
new entity-ID mapping. No original script brain, GS→Unity skill/NPC join, full
pathfinding, skill execution, factory ownership or production integration is
claimed. Same-commit configuration provenance alone does not supply those joins.

## Evidence and tests

`tests/trace-result.json` retains each exact storage/native trace. The29 cases
cover ordered rejection stages, both relationship branches, excluded UID bits,
gate bypass, negative-even attribute, strict vision/65535 edges, wraparound,
within-list and cross-region ties, no zero-distance early exit, fresh region
reads, zero/negative neighbor guards, final rejection/no retry, and empty search.
These inputs are hypothetical, never old runtime data. The native callees are
not implemented or simulated by the fixtures; only their declared observations
are injected to test the recovered caller's order and arithmetic.

`verify_source.py` independently hashes the original ELF, checks the four FDEs
with fresh readelf, re-disassembles only those bounded spans, compares their bytes,
and verifies34 critical instructions. Its map records all19 conditional jumps,
the corresponding reviewed pure cases and `nativeBranchObserved=false`.
This is not a formal equivalence proof or native branch coverage.

Optional static verification requires separately authorized original input,
Python3/readelf/objdump already available:

```text
python verify_source.py --elf PATH_TO_AUTHORIZED_DERIVED_ELF
```

Alternatively set GS_AI_INPUT_DIR to the existing input folder containing
`derived.data`. No download is attempted. The verifier writes only
`evidence/verified-search-map.json`; run it in a temporary writable review copy,
never a frozen package. `manifest.json` is the source-only publication list:
exclude bin/obj/cache and all original binaries. Prior frozen packages, audits
and the standalone ActiveAttack2 deliverable remain unchanged.
