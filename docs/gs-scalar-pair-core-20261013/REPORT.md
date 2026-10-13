# GS scalar/pair attribute helpers: isolated pure core

## Scope and result

Six complete switch-helper bodies are ported for their valid-memory normal domain:

| Original entry | Effective selectors | Scalar / double |
|---|---:|---:|
| 0x531ff6 | 7 | 4 / 3 |
| 0x532334 | 8 | 2 / 6 |
| 0x53284a | 8 | 8 / 0 |
| 0x5329b2 | 9 | 9 / 0 |
| 0x532b2e | 18 | 17 / 1 |
| 0x532e00 | 9 | 7 / 2 |
| Total | 59 | 47 / 12 |

This is a separate pure module and executable test project. It is not connected to a production caller, Host, Godot, sender, network, AOI, ACK/sequence, reset, initialization or slot scheduler. Indexed helpers 0x5330c8/0x5331aa and stub0x5330b2 are excluded. Existing FIFO and frozen NEW32/36 behavior are unchanged. No claim is made that a complete attribute subsystem or original networking has been restored.

Original source is pinned to ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The upstream helper closure is repository commit `9ff3bec0827fb511ac6fbffe1a3143aaf26ff0f4`; original 15-file packet core baseline is `ec95eb55c7e52fb91aad9c1fcc2d70b483464140`. `SOURCE_MAP.json` records exact source-summary and captured-byte hashes. The six archived asm files are exact copies, covering 4,281 contiguous bytes; all 277 relative table entries, including defaults, are preserved in the source map.

## Recovered semantics

- Six separately named entrypoints retain the original function identity. `int selector` carries every original DWORD bit pattern, and `uint value` carries every original value32 bit pattern. Switch dispatch never truncates the selector to WORD. Unlisted selectors return0.
- The supported native count domain is 0..5. Scalar cases append at count0..4. Every double case additionally requires strict `5-count>2`, so only count0..2 succeeds. Count3 is rejected even though two physical slots remain. All six reject count5.
- Normal selector/capacity rejection returns0 without changing any cache byte, count, or any of the five physical pending slots. Success returns1.
- Scalar success writes its cache, low16 type/value pair, then increments count. Double success writes high16 pair and increments count, writes cache, then writes low16 pair and increments count. The source statements retain this logical order. Final-state tests alone do not establish intermediate order; independent source review checks it. This is not a guarantee of native WORD-sized machine stores, JIT store order or concurrent observation.
- Helpers have no equality/dedup test. Supplying an already-cached value still appends if capacity permits. Caller-owned comparisons, early exit, and getter behavior are outside the port.
- Cache width is literal source behavior, not inferred from pair count. Five DWORD-cache cases emit just one low16 pair: 0x531ff6/1a, 0x532334/18 and19, 0x532b2e/44, 0x532e00/70.
- 0x531ff6/0f sign-extends input32 to cache64 at+a8, emits types0e/0f, and remains distinct from the existing 64-bit-input, three-pair 0x53326c helper. The old32 case is proven in the body but lacks a currently witnessed direct selector0f caller.
- 0x531ff6/1b writes bits8..15 at+bc and bits0..7 at+bd; its pair still contains original low16. The port's logical right shift followed by BYTE truncation is bitwise equal to the original SAR followed by BYTE truncation for every value32.
- 0x532e00/1c deliberately emits types1d then1c. The cache offsets for 0x532b2e selectors86..8a remain12c,12e,130,128,12a.

Per-case original offset, width/kind, ordered types, literal golden bytes and instruction addresses are in `../../tests/GsScalarPairAttributeHelpers/oracle.tsv`. The full source contract and witnesses are in `SOURCE_MAP.json`. No business enum names, value clamp, or signed business interpretation are inferred.

## NEW managed representation and safety differences

These are engineering choices, not recovered original abnormal-domain behavior:

- `Span<byte> cache` is exactly164 bytes for original [+0xa8,+0x14c), including untouched holes. It is a raw cache window, not a native object layout, constructor, or complete checker state. Cache accesses use explicit little-endian byte writes.
- Pending storage is exactly five `Recovered_RawAttributePair` values from the existing packet module. `ref int count` represents original signed-BYTE count only within0..5. Callers own initialized storage and serialize access; the module owns no scheduler or persistent state.
- Count outside0..5 raises `InvalidOperationException`. A cache length other than164 or a slot length other than5 raises `ArgumentException`. Any pairwise storage overlap among cache, physical slots and count also raises `ArgumentException`.
- These guards all run before mutation, even for an otherwise rejected selector/count. Original code has no corresponding managed exceptions. In particular native negative BYTE counts may index before storage; this port neither reproduces nor claims equivalence for those unsafe states. Invalid native pointers, races and external mutation remain outside the original normal domain.
- No native exception/fault timing, interleaved WORD stores or object ABI is modeled. For valid, distinct, serially used storage there are no user callbacks inside the write sequence.

## Independent oracle and test coverage

The 59-row oracle was separately transcribed and checked from original asm and table bytes without reading the candidate implementation. Every row includes literal cache bytes and ordered pair bytes at raw32=0x89abcdef. Runtime goldens are never generated from the implementation's mapping. `ORACLE_REVIEW.md` records the separate source/oracle and subsequent implementation reviews.

The small managed test executable covers:

1. All59 literal per-case goldens at every count0..5. The entire164-byte cache window, all five active/inactive slots, and surrounding sentinels are compared, so wrong cache width/offset and failed-call mutation are visible.
2. Every case/count with337 vectors: boundaries, all32 one-hot bits and complements, and256 fixed-seed pseudorandom values.
3. For every case, all65,536 low16 values with upper16=89ab, and all65,536 upper16 values with low16=cdef. This is not enumeration of all2^32 values; support for the full bit domain also relies on the direct shift/truncation/sign-extension expression review.
4. Every low-WORD selector for all six functions and all counts0..5, including every default table entry and out-of-range value. Each of59 accepted low words is also tested with all65,535 nonzero upper words to catch DWORD truncation aliases. Additional signed DWORD extremes are tested at every count.
5. Explicit sign-extension, splitBYTE, inverse1d/1c, and double-capacity goldens; repeated equal values; failure after the last successful append; existing three-pair0f distinction; and pure0x34 encoder composition.
6. NEW malformed count, span-length and pairwise-alias protection, with full-state preservation; all216 overlap rejection layouts and six adjacent non-overlap success layouts are checked. This validates the new API guards, not native abnormal-domain equivalence.

Final managed run: 11 groups, 14,079,507 successful/normal-rejected helper calls, 50,094,729 assertions; all PASS. The call counter excludes exception-guard invocations. Existing packet-core regression: 14 groups and1,179,894 assertions; PASS. Warnings are treated as errors, checked arithmetic is enabled, and raw truncations are explicit unchecked conversions. No full-client build was run, no software installed, and no original GS was executed or emulated.

Static verifier against original ELF: six ranges,4,281 source bytes,277 table entries,59 valid cases,170 source witnesses and228 independently entered oracle witnesses; PASS. The verifier without an ELF separately passes archive-consistency checks and labels that reduced assurance explicitly.

## Portable reproduction

The new project references the already-existing relative project `server/GS/AttributePackets/GsFoundation.AttributePackets.csproj`. It does not reference any private absolute path. In a checkout containing the15 baseline files plus this overlay, use an installed .NET8 SDK:

```sh
dotnet run --project tests/GsScalarPairAttributeHelpers/GsScalarPairAttributeHelpers.csproj --configuration Release -p:UseSharedCompilation=false -p:BuildInParallel=false -m:1
dotnet run --project tests/GsAttributePackets/GsAttributePackets.csproj --configuration Release -p:UseSharedCompilation=false -p:BuildInParallel=false -m:1
python3 docs/gs-scalar-pair-core-20261013/verify_evidence.py
python3 docs/gs-scalar-pair-core-20261013/verify_evidence.py --elf /path/to/SO2GameSvrD.unpacked.elf
```

No external NuGet packages are required. Module and test outputs live under `runtime/gs-foundation/`, outside recursive `server/**` source globs. In this review workspace the exact15 baseline files were copied to an isolated `verification-tree`, then the disjoint new overlay was layered on top. Those baseline copies, runtime products, SDK, original ELF and local logs are excluded from the new overlay manifest. Baseline hashes were checked before and after all work.

The authorized local SDK was exclusively held using `.sdk-owner.lock`; absence of existing dotnet processes was checked before acquiring use, and ownership was released afterward. Actual local command/output logs accompany the candidate outside the deliverable overlay. Nothing has been published or integrated by this implementation task; independent parent review and publication policy still apply.
