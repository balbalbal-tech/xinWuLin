# Current/baseline pointer control — 290-byte bounded companion

Standalone .NET8 recovery of four original GS FDEs. This closes their **control
flow**, relative to **10 required signatures: nine storage/root/address operations
and one unknown dynamic callback**. It does not recover that callback, supply the
registry/actors, compose the published ActiveAttack2 core, or implement production
AI. No original GS/Lua was executed or emulated. Only new self-written injected
C# tests run. No GS-to-Unity identity, coordinate, timing or gameplay mapping.

## Source and scope

Original `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`,
`SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
Derived ELF SHA256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
Build ID `89802bf6f9431c8a89b21b19955acd50bf4a07c7`; ELF64LE x86-64;
no recovered DWARF types/layout. Original executable is **not included**.

| Complete source FDE | Bytes | New compiled method |
|---|---:|---|
|58B1BC..58B22A|110|SetCurrent58B1BC|
|58B248..58B2A4|92|SwitchCurrent58B248|
|58B2A4..58B2D1|45|RestoreBaseline58B2A4|
|4F2EEE..4F2F19|43|RegistryGet4F2EEE|

All four complete FDEs /290B, four calls (one indirect), six conditional branches,
13 selected critical instructions, one root relocation and three caller slices
/126B are byte-pinned. The selected-anchor count is not an exhaustive coverage
metric: full source spans and **all** calls/Jcc are separately verified.
`branch-audit.json` maps every conditional branch to paired trace cases.

The same native functions appeared as pseudocode/evidence in earlier packages;
this is their small independently compilable projection, not four newly discovered
native functions. No prior frozen file is edited or compiled through a relative
path. No previous scalar helper applies here. The two configuration files retain
exact earlier bytes and all new file hashes/origins appear in the manifest.

## SetCurrent: three current reads, not one old-strategy local

`SetCurrent58B1BC(holder, replacement, setBaseline)`:

1. Read holder+**A8** (58B1D3) only to decide whether to invoke the old callback.
2. If nonnull, read **A8 again** (58B1E3). Dereference this second object at+0 to
   read its vtable (58B1EA), then read its vtable+**30** function pointer (58B1F1).
3. Read **A8 a third time** (58B1F8). Invoke the previously captured function
   pointer using this third observation as receiver (58B202). The function-pointer
   owner and receiver are not collapsed into the same object.
4. Only after callback returns normally, write the captured `replacement` to+A8
   (58B20C). A null replacement is allowed; equality with old current is not tested.
5. If `setBaseline != 0`, write that same captured replacement to+B0 (58B221),
   **after** the A8 write. Any nonzero int32, including negative, takes this branch.

The dynamic slot+30 is **not named destructor, exit, cancel, cleanup or free**.
Its runtime target, body, side effects and normal return remain required. No
matching class/vtable identity is asserted. The first null current skips callback
resolution entirely. A second null current or null vtable is outside valid-access
support; no null repair is introduced. A null function pointer is still followed
by the third current read before the attempted invocation. In contrast, a null
**third receiver** is passed to the required callback unchanged: this wrapper does
not dereference it or assert that every possible target faults on null.

Tests use deliberately different observations to detect caching/owner-receiver
merging. These are boundary-observation counterexamples, **not proof that such
changes occur in a valid single-threaded native run, nor native data-race
semantics**. Pointer identity matters; identical names/fields are not identity.

## Switch: caller-only bounds; registry address is a LEA

`SwitchCurrent58B248(holder, index, roots)` first rejects signed index<0 or>23,
without reading holder or roots. For valid indices it performs its own A8 null
check. Only then it reads the root at GOT1E8E4C8 and forms **root+1308E8 by LEA**
(58B27F). This is the address of the registry region, **not a QWORD load of a
registry-pointer field**. A null root cannot be silently converted into a null
registry: native LEA would still compute root+1308E8. Required address backing
must represent the actual arithmetic/identity; this package supplies none.

Call RegistryGet with the captured index, then SetCurrent with its returned
pointer and flag0. A null registry **entry** is not rejected and is not replaced by
baseline: SetCurrent can call the old callback and then clear A8. SetCurrent makes
its own first/second/third current reads; the earlier Switch guard is not reused.
Thus an ordinary nonnull path observes A8 four times across the two FDEs.

`RegistryGet4F2EEE(registry, index)` checks only whether the **supplied table
address** is null. Nonnull: sign-extend the int32 index to64 bits, then read one
QWORD at table+index*8. This getter itself has **no 0..23 check**, capacity read,
entry-type check, positive-index requirement or nonnull-entry default. Signed
scaling fits int64 for every int32 index, so no multiplication overflow repair is
needed. Tests of -1,24,INT_MIN,INT_MAX are address projections only, not claims
that the actual original registry has backing there. Null table returns null for
any index without a read; this standalone getter branch is distinct from a null
entry and from Switch's pure root-address calculation.

## Restore: captured baseline, no retry or tick redirection

`RestoreBaseline58B2A4` reads holder+B0 **once before** calling SetCurrent with
flag0. It does not check baseline/current equality or nullness and does not reread
B0 after the old callback. If the callback mutates B0, A8 still receives the
captured baseline while B0 retains the callback's mutation. It does not itself
write B0, but this does **not** guarantee the callback leaves B0 unchanged.

Native caller evidence:
- E090DE..E090FE: existing ordinary tick passes **actor+EF8** to Restore, then
  clears actor+F64. This companion operates on the holder directly; it does not
  implement actor+EF8 address mapping or the subsequent caller writes.
- E0B61E..E0B649: existing approach/escape path passes actor+EF8 and registry9 to
  Switch, then independently reads the global clock and writes actor+F64.
  Nothing here establishes a return-to-spawn operation.
- 5ADDBE..5ADDF1: one initialization branch obtains registry1 then passes
  actor+EF8 and flag1 to SetCurrent. This does not establish every creation path,
  configuration AI value, or the actual runtime current strategy.

These wrappers change pointer storage. They do not transfer control to the new
strategy, automatically run its tick, restart a call already in progress, or
change the caller's captured `this`. Earlier fixed-registry3 core/current-tick
semantics remain in their frozen package. All three mutators are **void control
projections**: neither original C++ declarations nor useful native ABI return
values have been recovered. They expose no success/acceptance result. Incidental
RAX contents are not a switch/restore/initialization-success contract.

## Required backing and supported domain

See `required-boundaries.json` for all10 signatures with exact source PCs. No
interface has a default implementation. Library Compile whitelist contains only
`OwnershipBoundaries.cs` and `OwnershipCore.cs`; strict test fakes are in the test
executable, not in the library. No native implementation, table dump, object pool,
constructor, object allocation/lifetime policy, actor adapter or registry mapping
is hidden in this companion.

Supported projection: valid observed reads/writes/calls, faithful object/address
identity, ordinary unaliased local arguments/stack, finite normally returning
required operations and sufficient managed resources. Native pointer/address
faults, stack/local alias corruption, concurrent-memory ordering, C++/managed
exception equivalence, unbounded callback recursion, hangs and nonreturn are not
claimed equivalent. There is no new recursion-depth limit, retry, try/finally,
locking, callback cancellation or fallback strategy.

Explicit tests cover callback-before-write observations, callback mutations,
captured replacement/baseline and **one scripted reentrant callback**; the callback
body is a test double, not recovered original code. Four negative-domain cases
retain second-current-null, vtable-null, callback-null and a test callback that
throws. These record only the new model's managed exception/no subsequent writes;
there is no claimed native fault, signal, return value or unwinding behavior.

Published ActiveAttack2 required `SwitchCurrent58B248` and
`RestoreBaseline58B2A4` can now be backed by these control methods **only after an
explicit identity-preserving adapter and the10 requirements are supplied**. No
adapter is provided and the frozen core's36 required signatures are unchanged.
This is narrower missing control flow, not a complete ordinary AI runtime.

## Reproduce without prior report materialization

Copy manifest-listed files plus manifest.json into a temporary directory. Do not
build in frozen evidence directories. Installed .NET8 SDK, empty NuGet sources;
no download/package, native helper, platform-specific path or original GS needed.
Ancestor Directory.Build.props/targets/Packages.props imports are disabled before
SDK imports, and all Compile items are whitelisted.

```sh
dotnet build tests/OwnershipCheck.csproj -c Release --configfile NuGet.Config
dotnet run --project tests/OwnershipCheck.csproj -c Release --no-build
```

Recorded **87 scenarios /256 top-level checks /532 strictly ordered boundary
operations**, final build0 warnings/0 errors. Full expected traces and JSON result
are checked in. Counts are pure test observations, not original program execution
or a percentage of gameplay equivalence. Every operation name/argument and script
completion are checked before trace hashing; identity/state expectations are
checked separately. Tests cover all24 admitted Switch indices and direct getter
signed limits, including distinct caller/getter boundaries.

`evidence/isolated-build.json` records a second build from copied sources under
poisoned ancestor imports and exact output JSON comparison. An initial test-source
syntax error (extra closing parenthesis) was fixed before these successful runs;
its small failure record is retained, not silently counted as a pass. No native
code or frozen source was changed by that correction.

Optional read-only check of an authorized local original input:

```sh
python3 verify_source.py --elf /path/to/derived.data
```

Python3/readelf/objdump. Verifies entire ELF hash/architecture/build ID, ELF address
mapping, complete FDE bounds/source bytes, bounded asm (including continuation
bytes), every call/Jcc, critical instructions, caller pins and root relocation.
Never executes/emulates ELF. `--output` is optional and writes only the specified
path; keep it outside frozen packages. Different objdump formatting requires
review rather than silently modifying evidence. Manifest contains no original
ELF/table/cache/binary, credentials, machine-specific runtime path or production
configuration. All23 prior packages /1406 listed file references remain unchanged.
