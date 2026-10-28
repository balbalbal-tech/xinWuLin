# Region UID resolution and exact First/Next observations

Standalone .NET8 recovery of original64140A/6418F8 and their tiny First/Next
callees. This is **exact-UID traversal**, not nearest/candidate search, not a
standard collection implementation, and not a GS-to-Unity UID/prototype bridge.
No original GS/Lua was executed or emulated. Nothing is connected to production
or to any previously frozen core/search/validation package.

The local native call graph is now closed **relative to14 required storage/root/
address signatures**. This means no unexpanded native callee inside these spans;
it does not supply actual world/region/list/pool/actor backing, runtime identity,
configuration or a functioning original AI environment.

## Source and scope

Original `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`,
`SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
Derived ELF SHA256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
ELF64LE x86-64; no recovered DWARF types/layout. ELF not distributed.

| Full native FDE | Bytes | Role |
|---|---:|---|
|64140A..6415EE|484|Region/local+neighbor UID resolution|
|6418F8..6419FB|259|List UID traversal, both pool modes|
|4F23A8..4F23C2|26|First delegates same receiver to Next|
|4F230C..4F2343|55|Next's repeated pointer reads/guards|
|4BB42E..4BB46B|61|Exact frozen signed pool lookup|
|4B9ECA..4B9EDB|17|Exact frozen DWORD+8 getter|
|4D4F3C..4D4F79|61|Entire-byte-identical alias of pool lookup|

Four newly compiled FDEs /824B; two exact reused helper FDEs /78B plus61B identical
alias. **7 FDEs /963B,12 calls,19 Jcc,55 critical instructions**. Four caller slices
/107B prove ordinary target resolver and validation use64140A, and frozen candidate
search uses these exact First/Next leaves. Two global-root relocations are pinned.
`source-map.json` and read-only verifier cover full bounds/bytes, all calls/Jcc,
repeated-read anchors and the entire61-byte alias identity, not a name resemblance.

Two library source files are copied byte-identically with origins/hashes. Their
unused recursive/attribute/action methods are not new coverage. Mode0 uses a
**different root pool** (+12A9E0); identical lookup bytes do not equate it to the
actor pool+12A9E8 or supply either pool's actual objects.

Original receiver of64140A is only forwarded to6418F8, whose receiver is unused.
Managed value projections omit that unused receiver. This does **not** erase
caller root/address observations: e.g. validation separately reads global-function
root/+3420 before invoking its required RegionUid boundary. No original C++ type/
method declaration or general ABI equivalence is asserted.

## Region order: first strictly positive, not first UID match

1. Negative world or region input returns0 before any root read.
2. Capture world-table root/base once; compute signed64 worldIndex*C70.
3. Fresh world+18 region base; own regionIndex*1F88; list address+08; FindUid(mode1).
   If result<=0, **freshly** read region base and search own list+38.
4. Only a result>0 returns early. An exact UID match whose newly observed node
   index is0 or negative does not stop the outer region search.
5. Iterate neighbor slots0..7 in source order. For each, freshly read region base,
   own region, and DWORD+128+4*slot. Negative value skips this neighbor. Zero is
   valid for this branch. No deduplication or sorting is added.
6. For neighbor list+08, first capture a **destination region base**, then capture
   another region base to reread the own-region neighbor index. Resolve the
   neighbor using the first captured base and the freshly read signed index.
   Search+08; a strictly positive result stops.
7. Otherwise repeat both base observations and the neighbor-index read again
   for list+38. It is not the previously checked or used index. No second negative
   check, clamp, world-capacity guard or visited-region repair is introduced.
8. Return the **last result**, including a negative result if all later neighbor
   guards skip. Do not normalize every unsuccessful outer traversal to0.

Tests retain destination-base-before-index-base ordering, distinct bases, initial
neighbor guard5 then fresh address index-1, different08/38 neighbor indices,
zero/duplicate neighbors, final-slot success, all16 neighbor lists, and last result-17.
Changing/negative index scenarios are observation/address projections, not proof
that a corresponding original raw allocation or concurrent execution is valid.

Caller distinction: ordinary resolverE0B0FA passes the returned index to another
pool lookup **without an added index>0 guard**. Validation5ACCE2's type14 branch
has its own explicit positive guard. This companion does not rewrite either caller.

## List helper: compare UID bits, then reread node index

`FindUid6418F8` invokes First on the supplied header before checking mode. For each
nonnull node, read signed DWORD+18; then freshly read the selected global pool:
mode!=0 chooses actor pool+12A9E8, mode0 chooses related pool+12A9E0. Negative mode
is nonzero. Exact frozen signed pool helper follows, preserving negative-index and
capacity equality behavior. Then the returned pointer is passed directly to the
DWORD+8 UID getter **without a null guard**.

Compare all32 UID bits. On equality, freshly read node+18 and return that new
signed value; do not return the earlier lookup index or continue to later nodes.
On inequality, invoke exact Next and repeat. Exhaustion returns0.

The two native mode loops are merged only because the captured mode argument
never changes and their bodies differ solely in the selected pool/root and the
61-byte-identical lookup target. No caller-stack alias/corruption is modeled.
Native4D4F3C alias is rechecked byte-for-byte against4BB42E by the verifier.

This differs materially from candidate search's null-actor skip: here a failed
pool lookup proceeds to UID dereference. Replacing it with `continue`, default UID0
or return0 would add behavior. Tests keep four **outside-domain** counterexamples:
negative node index, capacity equality, null array entry and null second Next read.
They record only the new C# model's NullReferenceException, with **no native return
value and no assertion of an actual GS fault/signal/ABI result**.

## First/Next is not `node.Next`

First4F23A8 delegates its exact same receiver to Next4F230C. Next performs:

1. Read receiver+8; if null, returnnull.
2. **Read receiver+8 again**, then read that second result's+8; if the latter is
   null, returnnull. The second receiver read itself has no added null check.
3. **Read receiver+8 a third time** and return that new pointer, even if different
   or null. It is not the first pointer, second pointer, or the referent's next.

There are up to three receiver loads plus one referent load. Tests deliberately
make them differ and compare actual returned object reference identity. Header,
node and tail roles are opaque pointer images, not a claim to have recovered a
standard-container/sentinel layout or ownership policy.

No cycle detection, maximum count, timeout or deduplication exists in these source
loops. Supported traversal domain is finite observed paths with valid accessed
storage and sufficient resources. Cycles/nontermination, native pointer faults,
address overflow/aliasing, races and C++/managed exception equivalence are outside
this projection. No infinite loop is run in tests; no original code is simulated.

## Required backing; no production integration

`required-boundaries.json` gives exact PCs for14 mandatory signatures:
node pointer/index reads;3 roots; world/region address and base/index/list-address
operations; pool capacity/base/entry reads; actor UID DWORD read. There are no
unknown native implementations hidden behind defaulttrue/empty callbacks. Roots,
addresses and pointer identity remain required. Address projections are not new
memory reads or bounds checks, and the same base+offset must preserve identity.

Existing frozen core's RegionUid boundary and candidate search's First/Next
boundaries are not automatically connected. Their opaque interface types and
real shared-object identity need an explicit compatible adapter; this package
does not fabricate one. No original map, whole table, UID mapping or runtime data
is exported. Nearest search tie/65535/final-winner rejection rules remain in their
separate frozen companion and are not substituted here.

## Reproduce in an isolated copy

Copy manifest-listed files plus manifest.json to a temporary directory; do not
build in frozen evidence directories. Installed .NET8 SDK only. Explicit Compile
white list, empty NuGet sources, ancestor Directory.Build.props/targets/Packages.props
imports disabled before SDK imports. No fixed platform paths or native helper.

```sh
dotnet build tests/UidCheck.csproj -c Release --configfile NuGet.Config
dotnet run --project tests/UidCheck.csproj -c Release --no-build
```

Recorded: **25 region +14 list +4 Next +4 invalid-domain cases /94 top-level
checks /1137 strictly ordered boundary operations**, build0 warnings/0 errors.
Full traces in `tests/result.json`; every step and value is checked before hashing.
94 checks are result/identity/exception expectation plus exact-script completion,
not a native instruction coverage or gameplay-equivalence metric. All maps/pointers
are explicitly scripted test observations, never original loaded-world state.

Copied build with deliberately poisoned ancestor imports produces exact matching
JSON (`evidence/isolated-build.json`). All22 prior packages /1379 listed file
references are unchanged. Manifest omits binaries, original tables/ELF, caches,
raw local logs and temporary build copies.

Optional read-only original-byte verification:

```sh
python3 verify_source.py --elf /path/to/derived.data
```

Python3/readelf/objdump; validates full ELF hash/architecture, PT_LOAD maps and FDE
bounds, bounded asm including continuation bytes, calls/Jcc/critical/boundary PCs,
caller slices, roots, exact reused sources and pool alias. It never executes or
emulates the ELF. Optional `--output` writes only the requested destination; never
point it into a frozen package. Different objdump formatting may require review
rather than silently changing pinned text.
