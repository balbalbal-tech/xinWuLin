# Current skill selection — three-FDE standalone companion

Compiled static recovery of **5C115E /56D5EE /4F24E6**, total356 source bytes.
This is selection state at **WORD1390 /BYTE1392**, not actual skill1388/138A,
command acceptance, casting, effect/damage, windup timing or a Unity skill bridge.
Original GS/Lua is never run or emulated. Tests execute only new self-written C#.
No production adapter, original map/table/backing or invented defaults are supplied.

## Exact source

Original `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`,
`SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
Derived ELF SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`,
Build ID `89802bf6f9431c8a89b21b19955acd50bf4a07c7`, ELF64LE x86-64.
No DWARF type names/layout are asserted. ELF is not distributed.

| Complete FDE | Bytes | Projection |
|---|---:|---|
|5C115E..5C11F1|147|TrySetCurrent5C115E|
|56D5EE..56D63B|77|OwnedSkill56D5EE|
|4F24E6..4F256A|132|OwnedSkillValue4F24E6|

**3 FDEs /356B,4 calls,9 conditional branches,17 critical anchors**. Two caller
slices /100B establish actual ordinary-selection calls and their differing uses
of results. All full FDE bytes, every call/Jcc and critical reads/writes are pinned.
Unknown callee **4F3770..4F3857 /231B** is hash/FDE-pinned, **not implemented**.
No full callee dump or inferred standard-library/container behavior is included.
`branch-audit.json` maps all9 branches and the important paired trace examples.

The small source bodies were previously known/pinned in reverse work. This package
makes their bounded control independently compilable; it is not a claim to have
newly discovered three native functions. No old frozen source is changed. No scalar
helper is needed, and the only byte-reused files are standalone configuration.

## Setter: ownership before level, second lookup before write

`TrySetCurrent5C115E(actor,id,level,native)`:

1. Form actor+**14D8** by LEA and call OwnedSkill with captured `id`.
2. If owned returns0, return0. Only **after** that lookup, test signed `level>0`.
3. Form actor+14D8 again and call OwnedSkillValue with captured `id`, selector1.
   This is a **fresh query**, not reuse of ownership's returned cell/slot/value.
4. Compare that full int result with the **full signed level**, not its low byte.
   If available value<level, return0 without the setter's direct1390/1392 writes.
   Unknown native-callee effects are not constrained or rolled back.
5. Write original captured id's low16 bits to **1390** (5C11CD), then original
   captured level's low8 bits to **1392** (5C11DD), then return1.

No level>255 early guard is added: a level256 request still does both lookups
before the final comparison rejects it against a zero-extended byte result.
The first lookup still happens for a valid ID with level0/negative. Unknown lookup
side effects are not optimized away. Returned1 means these two selection writes
were reached in this projection; it does **not** mean a command or spell ran.

Ordinary caller E0A0E9..E0A107 calls5C115E at E0A0FB, then overwrites RAX without
checking it. The frozen core deliberately ignores that return. Do not upgrade
setter return0 into a new caller early-exit, nor assume an ignored result is success.

## Different helper ID domains must remain different

`OwnedSkill56D5EE(container,id,native)` rejects signed ID<=0 or>65535 before any
map operation. Otherwise form container+**248** by LEA, pass the address of this
helper's **own local key copy** to required4F3770, then **directly dereference**
the returned pointer as a signed DWORD. Return canonical1 only when that value>0;
otherwise0. No null-return-pointer guard is present in the source.

`OwnedSkillValue4F24E6(container,id,selector,native)` first captures selector's
**low byte**, then rejects **only ID==0**. Negative IDs and IDs>65535 still reach
its required lookup. Form container+248, pass the address of this helper's own
local key copy to4F3770, and directly read its returned signed DWORD slot.
Slot<=0 returns0 without a container-byte read. A positive slot gives:

```
offset = (signextend64(slot) + 6) * 8 + (lowByte(selector) != 0 ? 9 : 8)
result = zeroExtend(containerByteAt(offset))
```

This is64-bit address arithmetic; no int32 wrap, slot-capacity guard, map-size
check, default value or null skip is inserted. Selector256/-256/INT_MIN choose+8;
selector1/255/-1/INT_MAX choose+9. Every nonzero low byte is equivalent for this
branch, not only selector1. Result is an **unsigned byte0..255**, not sbyte.

ID/slot bounds do not imply real backing exists. Direct helper tests with negative
IDs/large indices are explicit input/address projections, not observations of an
original map. `Lookup4F3770` is a convenient boundary label, **not evidence of a
pure/read-only lookup**: unknown native behavior may mutate its key, backing,
allocation or returned storage. The interface takes `ref int` and requires an
explicit returned-cell image. It never supplies a synthetic zero cell for missing
keys. Returned pointer identity and signed DWORD observation remain required.

Each helper's key is its own by-value argument local. A required callback mutation
of that local does not rewrite the outer setter's original `id`; tests change it
to-123 in the first query and65536 in the second, yet require the second query and
accepted WORD write to use the original outer id. Native stack/local alias
corruption is outside the supported domain; no general pointer interpreter is used.

Caller E0A011..E0A057 independently uses OwnedSkill and then selector1 Value, but
compares **equality** with its chosen level, unlike the setter's `value>=level`
condition. This package preserves the helpers, not a merged invented global
validation rule. The earlier core keeps its own caller branch.

## Signed getter consequence — no invented range repair

Under explicitly supplied qualifying backing, the source permits:
- ID32768 /level128: writes WORD8000 then BYTE80.
- ID65535 /level255: writes WORDFFFF then BYTEFF.

Already-frozen Phase25 getters56D63C/56D652 sign-extend1390/1392. Those bit patterns
therefore project to(-32768,-128) or(-1,-1). Tests retain these exact arithmetic
consequences. They do **not** claim those IDs/levels are valid configured skills,
that the actual GS uses such states, or that the manager accepts the later signed
values. Do not silently clamp, reinterpret as unsigned or map them to Unity11971.
No direct writes to actual-skill1388/138A occur in these FDEs; effects of the
required native callee remain unknown.

## Required interfaces and supported domain

**7 mandatory signatures = six storage/address operations + required4F3770**.
Exact PCs/contracts are in `required-boundaries.json`. Addresses14D8 and248 are
pure calculations, not loads of pointer fields. Same base+offset must preserve
identity; tests do not fabricate different maps for the same stable address.
Repeated address projections appear in traces but are not counted as original
native calls or additional memory loads.

Supported domain: valid faithful storage/address images, ordinary unaliased
arguments/local key copies, correctly preserved int32/byte semantics, finite
normally returning native-boundary implementations and sufficient resources.
Raw pointer faults, invalid backing, stack corruption, address-space wrap,
concurrency/memory model and C++/managed exception equivalence are not claimed.
No standard map class, real owned-skill state, source-level type name, map default,
null repair, lock, retry or hidden callback implementation is supplied.

Three additional injected-effect cases show that first/second lookup mutations
are not rolled back on rejection and accepted direct writes follow those effects.
These do not assert the native callee actually makes those mutations.

Four negative-domain tests retain null returned-cell cases for each helper and
for the setter's first/second lookup. Only the new managed model's
NullReferenceException is recorded. No native return/fault/signal is asserted, and
no direct setter write to1390/1392 is reached. Strict fakes reside only in the test project;
library Compile whitelist contains only the two `src` files.

## Reproduce

Copy manifest-listed files plus manifest.json to a temporary directory. Do not
build in frozen directories. .NET8 SDK only, empty NuGet sources, no original
input or prior package materialization needed for C# tests. Ancestor build props,
targets and packages imports are disabled before SDK imports; Compile is explicit.

```sh
dotnet build tests/SelectionCheck.csproj -c Release --configfile NuGet.Config
dotnet run --project tests/SelectionCheck.csproj -c Release --no-build
```

Recorded **100 scenarios /266 top-level checks /305 strict boundary operations**,
0 warnings/0 errors. Copied build under deliberately poisoned ancestor imports
must produce byte-identical JSON (`evidence/isolated-build.json`). Full trace output
is `tests/result.json`; operation name/argument order, result, state and script
completion are checked before hashing. Counts are not original execution,
instruction coverage or an AI-equivalence percentage. Tests use only scripted
hypothetical observations. All24 prior frozen packages /1428 file references are
checked unchanged.

Optional static verification of a separately authorized local input:

```sh
python3 verify_source.py --elf /path/to/derived.data
```

Python3/readelf/objdump; validates full ELF hash/architecture/build ID, PT_LOAD/FDE
mapping, source bytes/asm/calls/Jcc, caller slices and unknown-callee pins without
running/emulating original code. Also verifies the **next-candidate ledger pins**,
not an implementation of them. Optional `--output` writes only that destination;
keep it outside frozen packages. Different tool text formatting needs review.
No ELF, entire original table, binary/cache, credential or production data is in
this publication package.

## Ordinary-chain ledger is intentionally historical as-of27

`inventory-as-of-phase27/` updates the prior after23 index through ownership27:
**20 separately compiled/uncomposed core signatures,1 scalar-only,5 source-known
uncomposed,10 unexpanded/native dynamic**. All36 frozen-core signatures remain
mandatory; there is no composed runtime adapter and these counts cannot be summed
into a completion percentage. This Phase28 selection package is deliberately
**excluded from those historical counts**. Its three wrappers do not erase their
own7 requirements or other skill manager/virtual/effect unknowns.

The ledger records13 transitive boundary maps without summing or deduplicating
members. Actor+EF8 initialization/ownership and actual tick identity are listed
as the **next candidate only**; no new initializer, scheduler, actor driver or
Unity bridge is compiled by this package.
