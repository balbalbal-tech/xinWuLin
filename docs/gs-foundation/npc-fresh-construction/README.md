# Complete fresh NPC local construction, source entry 0x5a8f9c

## Deliverable and limits

`Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c()` now produces the complete proved fresh normal local state through the original normal return at **0x5a9102**, using the previously approved **NEW owned managed allocation** adapters. It holds actual independent trees, lists, FIFO and EF8/index backing resources. The result is published only after the reset and both later owner bindings finish.

This is not a pool/materialization grant, world registration, template initialization, account/login implementation, nonempty reset, original unwinder or native-runtime equivalence claim. Original GS/native allocators/Lua never run. Worlddb and its derivatives are not used. Identity/index/frame values below are constructor writes, not assigned pool identities or initialized sessions.

The source function itself has no exact exported method name. The **KNpc** type is supported by the `_ZTV4KNpc` GOT relocation read at 0x5a8fbb, followed by its +16 vtable adjustment and store. The public method therefore retains `Recovered_` and the entry address.

## Original ordering and the real endpoint

1. 0x5a8fb2 constructs Character at this; its closed path establishes Core, then Character virtual type
2. 0x5a8fc6 changes the current virtual metadata to KNpc
3. Source-ordered children: +1c0/60633c, +ef8/58af20, +1058/5f0830, +1228/4f501a, +1240/5e0904, +1388/5d7bbe, +144c/5da9e8, +14d8/6b2a58, +1928/cc1df8
4. 0x5a906f writes +1a28=null
5. 0x5a9081 calls 5a998c. Its first operations are **606ee2 on the same +1c0 attribute instance, then 5ffada on Character, then queue clear**
6. Reset also performs its scalar writes, fresh-only EF8 pointer clearing, same-backing +14d8 reset, vector clearing and +1058 reset. Its optional +1a28 destructor branch is excluded by the real earlier null store
7. Reset return is **not** the constructor endpoint: +14c8=0 follows, then **58b040(+ef8,this)** and **5e1756(+1240,this)**
8. The final +174/+164/+168/+1925 zero writes follow those calls; normal return is 0x5a9102

The source explicitly writes identity +8=0, index +c=0, kind +15c=0 and frame stamp +18e8=0. They replace earlier unknown observations. No clock, scheduler, configuration, authentication or player-state input is invented. Every newly analyzed global read is vtable metadata; the native allocation boundaries remain those of the separately documented managed adaptations.

## Current state, ownership and history

A single private builder holds the actual instances through all intervening siblings. There is no external mutation window, user-supplied callback, externally resumable prefix or public `isFresh` token.

The authoritative `current` knownness/reference store is the only public source of current scalar and owner values. In particular:

- `CurrentEf8.OwnerAtB8` resolves the **actual same root object** written by 58b22a inside 58b040
- `CurrentChild1240.OwnerAtA8` resolves the **actual same root object** written by 5e1756
- Both bindings are tested with `ReferenceEquals(owner, root)`
- No public `ChildAt1240`/EF8 constructor object is exposed as if its old observations were current
- Current reference facts use held managed objects or typed source-region/offset identities, never invented native pointer numbers

`CopyConstructorHistory(offset)` and `CopyPreResetConstructorHistory()` are immutable, owned historical snapshots. The latter demonstrates the earlier unknown identity/stamp/owner observations before reset and post-reset binding. Historical snapshots do not grant a resumable fresh-state capability. Current access fails after disposal; retained historical fact copies remain independent.

The only shared production delta is in AttributeFreshReset: the existing public construct-then-reset factory keeps its behavior, while an `internal` entry accepts the never-published constructor instance held by this private builder. Its only friend is `GsFoundation.NpcFreshConstruction`. All original child instances, including the three actual dual-sentinel lists, survive. Nonempty input is rejected under an explicit NEW invariant guard, rather than pretending a destructor or event factory succeeded. Before/after hashes are in `source-manifest.json`; the old public regressions are unchanged.

## Branch proof and actual held resources

- 58b1bc observes the constructor-written EF8 +a8=null, so its virtual +0x30 callback is not reached; argument flag=1 causes the subsequent +b0=null store as well
- 6b2d76 keeps the same 512-byte +14d8 backing; it resets only its count, clears the same four fresh tree headers, and preserves the same empty vector
- Root vector 4f5034 and the fresh +14d8 vector range helpers are audited through their actual leaf bodies
- +1a28 remains the same proven null until its optional destructor check
- 58b040 performs its scalar stores before `591c22`; the latter queries the actual held width-12 sequence with `591ee4 → 5926b3 → 593385 → 591bf9`
- The iterator calculation is the original bounded 64-bit arithmetic: same map-slot positions, node current/first offsets zero, node last offset 504 and 42 elements per node produce a size of zero. The nonempty pop body is not faked or executed
- NEW runtime guards check actual owned map/node identity and map slot 3 before relying on that empty case
- Both EF8 held copies retain distinct storage. Only each map's slot 3 is source-known; all 1004 held node payload bytes remain source-unknown despite CLR zero allocation
- The actual FIFO is cleared without presenting its NEW CLR slot bytes as original initialized commands; its 120 inactive source bytes remain unknown

## Evidence accounting and preservation

The bounded prefix is **[0,0x1a30)**, 6704 bytes. It is not inferred native sizeof. **1353 bytes remain source-unwritten**, including padding, opaque gaps and inactive command slots. Static tests seed every unknown byte with all 256 byte values and prove it is preserved.

The root proof decodes **86 local functions**, uses **8 pinned dependency summaries**, and derives **714 mixed writes/final facts**, **53 reads**, **23 conditional decisions** and **115 expanded local/dependency calls**. These counts deliberately do not inflate previously proved dependencies into a newly reviewed all-instruction trace. **20 of the 714 items are EF8 header final facts** from the pinned successful-empty copy/allocation contract; they are labeled as such, not assigned fabricated native store addresses. Its two later direct scalar stores retain their real sites.

`normal-root-paths.json` contains necessary selected code bytes and decoded operands. `dependency-summaries.json` is regenerated from pinned GS evidence. `verify_elf.py` checks bytes, instruction operands, call closure, relocations, prior-field facts, finite loops and write ranges using static symbolic address/constant analysis. It never executes original instructions/native side effects. `Recovered_NpcInitializationPlan.g.cs` is the deterministic, compiled C# local transfer plan derived from that proof. The runtime applies real owned-state writes and finite resource operations; it does not load or run an ELF/Lua program, accept dynamic commands or turn a metadata catalog into fake handler success.

Exception/nonempty branches remain outside this fresh normal closure. Native allocators may have global/hooks/TLS effects, so original whole-runtime preservation is not claimed. The explicitly NEW managed backends are isolated and preserve the proved local resource/state relations without executing those native effects.

## NEW allocation and failure policies

The full successful build has 9 logical backing requests: the original eight EF8 map/node requests and the +14d8 512-byte request. Cumulative logical requests total **2776 bytes**, peak live requests **1696**, and final held backing **1644**. These are requested payload-byte totals, not CLR heap estimates: object headers, GC metadata, observation arrays, dictionaries and other managed objects are excluded.

All nine deterministic failure ordinals, request-count limits, cumulative-byte boundaries and peak-live boundaries are tested. Failure publishes no root and releases all owned managed backing. A failure in +14d8 also releases the earlier EF8 held regions. This is a **NEW failure-before-publication/cleanup policy**, not the original native null-return continuation or C++ unwind. The source +14d8 initializer bool remains documented as ignored at its native caller. Catastrophic CLR OOM is caught defensively but was not forcibly induced by tests.

Successful owner disposal releases +14d8 backing, then EF8 held resources, with a separate NEW release trace. It is not labeled as the original KNpc destructor. Double disposal/use-after-release are rejected. Factories may run independently in parallel; an individual returned root is single-owner and its reads/disposal require external serialization.

## Reproduce

After integration, from the repository root:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export GS_DEPENDENCY_ROOT="$PWD"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
python tools/gs_npc_fresh_construction/verify_elf.py --elf "$GS_ELF" --dependency-root "$GS_DEPENDENCY_ROOT"
python tests/GsFoundation.NpcFreshConstruction/test_elf_verifier.py
dotnet build tests/GsFoundation.NpcFreshConstruction/GsFoundation.NpcFreshConstruction.Tests.csproj -c Release -p:UseSharedCompilation=false -m:1
dotnet runtime/gs-foundation/npc-fresh-construction/bin/tests/Release/net8.0/GsFoundation.NpcFreshConstruction.Tests.dll
```

For isolated staging, set `GS_DEPENDENCY_ROOT` to the published checkout, run:

```sh
python tools/gs_npc_fresh_construction/prepare_dependencies.py --dependency-root "$GS_DEPENDENCY_ROOT"
dotnet build tests/GsFoundation.NpcFreshConstruction/GsFoundation.NpcFreshConstruction.Tests.csproj -c Release \
  -p:GsFoundationDependenciesRoot="$PWD/runtime/dependencies/server/GS" -p:UseSharedCompilation=false -m:1
```

The preparation tool verifies pinned dependencies, copies them into `runtime/dependencies`, overlays only the reviewed shared delta, and copies the unchanged regression tests/resources. No target/source checkout is edited. All bin/obj paths stay beneath the applicable root's runtime directory. The module contains library sources only; test Main remains outside the server glob.

Final checks: Debug/Release **21 scenarios / 681621 assertions**, static **30/30**, and unchanged public regressions: FreshReset **14/697234**, Attribute **14/713693**, EF8 **16/272082**, Character **12/395186**. See `evidence/validation.txt` and the exact `FILES.sha256` integration whitelist.
