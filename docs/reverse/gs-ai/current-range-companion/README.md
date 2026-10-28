# Current selection ID, level and range — 56D63C /56D652 /56D66A

Standalone .NET8 source-backed companion for three complete original FDEs. This
recovers **current selection1390/1392**, not actual-skill1388/138A, not a Unity
prototype/range/unit mapping, and not an implementation of the selected skill.
Lookup and the actually loaded virtual target remain mandatory injected calls.
No original GS/Lua was run or emulated. No frozen core/producer is modified or
connected to production.

## The branch-local clamp matters

The initial attribute16E read controls two different paths:

- **First attribute==0:** resolve virtual+20, read fresh signed level1392,
  call selector3, then directly return its signed result. Negative values are
  **not clamped** on this path.
- **First attribute!=0:** the same virtual call is followed by two additional
  independent attribute reads, optional wrap32 scaling /100, then clamp negative
  result to0. Do not move that clamp before scaling or into the other path.

Concrete injected-result counterexamples (not observed original gameplay):

| Inputs to the source control | Result |
|---|---:|
|first attribute0, virtual=-1| -1 |
|first attribute1, later high/low0, virtual=-1| 0 |
|first attribute1, high0, low100, virtual=INT_MIN+1| 2 |
|first attribute1, high0, low100, virtual=INT_MAX| 0 |
|high16=65535, fresh signed current ID=-1, low50, virtual100| 100, not150 |

The negative-to-positive2 example comes from int32 multiplication wrapping to200
**before** division100. An early clamp, checked/64-bit multiply, unsigned current
ID or one cached attribute snapshot would change source behavior.

## Pinned source and exact reuse

Original `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`,
`SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
Derived ELF SHA256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
ELF64LE x86-64; no original DWARF types. ELF not distributed.

| Native FDE | Bytes | Compiled method |
|---|---:|---|
|56D63C..56D652|22|Id56D63C, signed WORD+1390|
|56D652..56D66A|24|Level56D652, signed BYTE+1392|
|56D66A..56D802|408|Range56D66A, full local control|
|4D483A..4D4854|26|Exact reused attribute reader|

New3 FDEs /454 bytes; including reused attribute: **4 FDEs /480 bytes,6 calls,
8 Jcc,36 critical instructions**. Three caller slices /87 bytes show ordinary
selection compares ID then level, strictly compares captured distance<fresh range,
and ordinary chase obtains fresh range before wrapped doubling for its already
recovered stand-off formula. They do not establish a Unity coordinate unit.

`source-map.json` binds exact source bytes, FDEs, call/branch/critical PCs, repeated
read ordering, root relocation and nullable lookup6C0140 (1350B, hash-pinned only).
The dynamic virtual+20 target is deliberately not bound to an invented class.

Four frozen source files are reused byte-identically. In particular, scaling uses
`RecoveredEffectDispatchLeaves.ApplyMatchedModifier(value,0,low16)`: its exact
wrapped product /signed100 with addend0 matches this source arithmetic. A `short`
modifier helper would be wrong for low16 values32768..65535. This reuses arithmetic,
not the original gameplay meaning of another caller. Old unused functions are
not new coverage, do not run, and are outside this companion's claim.

## Complete observation order

1. Read signed BYTE1392 **before** signed WORD1390. Then fresh skill-manager root
   at GOT1E8D920 and required Lookup6C0140(id,level,0,-1).
2. Null returns0 before actor guards. Otherwise read actor DWORD+F00; signed<=0
   returns0 before reading+EFC. Then read+EFC; onlyzero returns0, negative nonzero
   values continue. These fields are not assigned guessed type/ownership names.
3. Read attribute16E via exact reader (actor+1C0+16E*4, byte offset778).
4. On either path, read selected skill vtable, capture virtual slot+20 **before**
   freshly reading signed level1392. Invoke captured target(skill,3,level,actor).
   No dynamic skill class, actual level, modifier callback or side effect is supplied.
5. Zero first attribute directly returns virtual result without clamp.
6. Nonzero first attribute: fresh attribute read, **logical** shift-right16 gives
   unsigned high0..65535; then another fresh attribute read maskedFFFF gives low.
   These words can differ from each other and the first observation.
7. If high==0, skip current-ID read. Otherwise freshly read signed WORD1390 and
   compare to high. This ID read occurs **before** testing low>0, even when low0.
   Negative signed IDs never equal a positive high16 value such as65535.
8. If high0/matching ID and low>0, wrap32 `value*(low+100)` then signed divide100.
   Reuse frozen pure arithmetic. Only now clamp negative value to0. A nonmatching
   high or low0 still reaches this branch-local final clamp.

The getter methods are reused inside managed code for identical inline field reads.
That does **not** claim original56D66A calls56D63C/56D652; its original inline loads
and the separate original getter FDEs are all pinned.

## Why source magic division is signed /100

Native signed IMUL uses m=1374389535 (`51EB851F`), takes signed high32, SAR5,
then subtracts sign31. Therefore q=floor(x*m/2^37)-(x>>31).
Since m/2^37=1/100+28/(100*2^37), for |x|<=2^31 excess magnitude<=0.004375<0.01.
Integer x/100 is spaced in hundredths, so positive x cannot cross the next integer
boundary. For negative x, floor followed by adding1 gives truncation towardzero,
including negative exact multiples of100; x=0 is exact. This proves this local
replacement for all signed32 inputs, including the already-wrapped product.
It is not whole-program equivalence. Pure tests additionally compare source magic
and readable division at275 values, and frozen scaling with an independent
BigInteger-wrap oracle at389 values.

## Eight mandatory boundaries

`required-boundaries.json` enumerates6 storage/root plus2 native signatures:

- Actor ReadI16/ReadI8/ReadI32, with real signed representation and fresh observations.
- Fresh skill-manager root, selected skill vtable read, captured virtual+20 slot.
- Lookup6C0140 and actual loaded virtual invocation with selector3.

No default seed, original skill object, successful lookup, fixed level, fixed range,
callback, table or production bridge is provided. No raw native pointer is read.
Required callees may affect subsequent observations; the managed caller does not
cache or repair those effects. Fakes are only in tests and throw on unexpected
calls, including all unused inherited queue/writer/slot10/slot18 operations.

Supported domain is valid accessed storage and a usable returned skill/vtable/
function where native dereferences them. Original pointer faults/aliasing, races,
ABI register residue, stack corruption/exhaustion and C++ exceptions are not
emulated. Method constructor null checks are managed setup checks, not native
branches. Getter backing must supply the actual signed byte/word, not a clamped
or unsigned reinterpretation supplied by a game adapter.

The frozen ordinary core still exposes its36 required signatures. This package
makes three more local implementations available; it does not automatically
compose them or close their real-environment dependencies. Phase24's template
getter and these three bring the previously indexed13 available companion methods
to17, with one additional scalar-only LCG; this is **not** a runtime-equivalence
or percent-complete metric. The Phase23 inventory remains unchanged/as-of-Phase23.

## Reproduce, without original program execution

Copy manifest-listed files plus manifest.json into a temporary standalone directory;
do not build in frozen evidence directories. Installed .NET8 SDK only, empty NuGet
sources, explicit Compile white list, no external packages or native helper.
Ancestor Directory.Build.props/targets/Packages.props imports are disabled before
SDK imports. Paths are relative and platform-independent.

```sh
dotnet build tests/RangeCheck.csproj -c Release --configfile NuGet.Config
dotnet run --project tests/RangeCheck.csproj -c Release --no-build
```

Recorded: **35 range scenarios +25 getter pairs /809 checks /473 strictly ordered
boundary operations**, build0 warnings/0 errors. The809 comprise70 range result+
trace-completion checks,75 getter checks,275 division checks and389 scalar checks;
arithmetic is not added again as independent native scenarios. The bounded sample
LCG is new test-data generation, not original GS randomness.

Every operation/argument/result and skill/table/actor identity is checked before
trace hashing. Full traces in `tests/result.json`; negative and changed-reading
scenarios retain their explicit hypothetical-domain status. Unknown native returns
are scripted, not original observed levels/skills/ranges. Tests demonstrate the
stated projection/counterexamples, not whole original AI equivalence.

`evidence/isolated-build.json` records a copied build under poisoned ancestor
imports with exact matching result JSON. All21 prior packages /1354 listed file
references remain unchanged. Manifest excludes originals, raw local logs, caches,
temporary copies, executable binaries and build outputs.

Optional read-only static verification against your separately held authorized ELF:

```sh
python3 verify_source.py --elf /path/to/derived.data
```

Requires Python3/readelf/objdump. Verifies whole-file hash, ELF architecture,
PT_LOAD/FDE mappings, bounded asm including continuation bytes, calls/Jcc/critical
and boundary PCs, caller slices, root, lookup pin and reused source hashes. Never
runs or emulates original code. Optional `--output` writes only the requested file;
do not point it into a frozen package. A different objdump version can require
reviewing formatting differences rather than silently changing pinned evidence.
