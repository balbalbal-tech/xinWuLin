# 5ACCE2 command validation — decisions and reject-side effects

Standalone .NET8 companion for the complete original validation gate
`5ACCE2..5AD3F6`. This closes the **control flow** behind the producer's mandatory
Gate5ACCE2 boundary, not its native environment, skill execution, pathfinding,
script or network implementation. It is not wired into any frozen core/producer
or production server. No original GS/Lua was run or emulated.

Unlike producer5ACA52's unknown return signature/residue, every normal return
path of this gate supplies EAX0 or1. The managed int return projects those bits;
it does not claim a recovered C++ declaration. **Gate1 only permits the producer
to continue its additional checks; it is not enqueue, cast, movement or damage
success.** Producer rejection can still leave EAX1. The caller slice is pinned.

## Exact bounded source

Original `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`,
`SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
Derived ELF SHA256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
ELF64LE x86-64; no original DWARF field/type layout. ELF is not distributed.

| Newly compiled full FDE | Bytes | Projection |
|---|---:|---|
|5ACCE2..5AD3F6|1812|Complete gate control|
|5D0566..5D0583|29|BYTE actor+1360 nonzero|
|5D6EDA..5D6EEF|21|Signed queue BYTE+78|
|4D48CE..4D48E2|20|DWORD actor+1380 template value|

Four new wrappers /1882 source bytes. Seven directly called existing helper
implementations are reused from frozen sources: flags138, related flags8720C,
attribute, action equality, flags1448, pool lookup and Position. Position brings
its exact6D99D0 conversion too: eight reused FDEs /543 bytes. Total byte verification
**12 FDEs /2425 bytes,36 calls,71 Jcc,64 critical instructions**, plus48 caller bytes,
six root relocations and eleven unexpanded callee pins /5239 bytes. The gate alone
has35 calls /67 Jcc; these are source counts, not an equivalence/coverage percentage.

Ten library source files are copied byte-identically; origins/hashes are in
`reused-sources.json` and manifest. Unused members in copied files are not new
recovery coverage. The fixed1387660 argument toC8DA2A is an **opaque static ELF
address token**; no string, script body or native pointer is dereferenced here.

## Preserved source decisions and order

### Common checks

1. First action+140==5 and command!=9 rejects immediately. Otherwise **freshly**
   read action+140; value6 rejects. Thus command9 does not bypass second-read6.
2. Commands8/9 return1 before later checks.
3. Read BYTE1360. If nonzero, unsigned command<=28 and bit mask1402C000 matches
   (14,15,17,26,28), return0. Before that rejection, mask200 at actor+138 can trigger
   related5FFB94; nonnull related causes message-root/+AE100 and required4E7A20
   with arg3. The native result is ignored. Do not discard reject-side effects.
4. Fresh flags138 mask200 may trigger another5FFB94; related flags8720C mask1000
   rejects. This is not a cached first related/flags observation.
5. AttributeA8 arithmetic-shift6==2 admits only commands18,5,11,10. AttributeC1
   bit8 admits only18,24,25,5,11,10. Then a fresh A8 read shifted==1 rejects;
   otherwise another fresh A8 shifted==3 rejects. Do not combine them into one
   snapshot or treat SAR as an unsigned shift.
6. Fresh action20 rejects except command21. Fresh action23 then returns1 only
   for command2 or23 and returns0 otherwise, skipping all later per-command paths.
7. Commands6/7 require fresh action0 and signed queue count<=0. Nonzero action
   rejects without queue-address/count observations. Negative count is not repaired.
8. Other commands reach return1 only after these common checks. It is an explicit
   native default branch, not a default implementation of any unknown dependency.

### Command2 path

- Fresh kind15C==3 rejects. Read **signed actual skill WORD1388** before fresh
  skill-manager root / required5D7250. If returned14, check three separate action
  reads for15,14,16 in that order; a match rejects.
- Fresh attributeA8 bit2 rejects without flags read. Otherwise fresh flags1448
  mask400000 rejects. This is not the earlier common A8 observation.
- Fresh kind15C==5: first signed world74<0 rejects. Capture payloadP3 low16,
  then load fresh world root/base, **then reread world74** and compute signed64
  index*C70. Compare world DWORD+10 to payload low16; mismatch rejects.
  There is no second negative-index guard. The changed-index negative test is
  an address-observation projection, not a claim native memory is valid there.

### Command3 path

- Fresh attributeA8 bit2, then flags1448 mask400000, then signed actual ID1388 /
  required5D7250==14 short-circuit in this order. If any qualifies, a fresh query
  of payloadP3 low16 returning20 rejects.
- Another fresh query of the selected low16 ID is made even if just queried.
  If14: capture actor region7C **before** world74, then global-function/+3420,
  required64140A(world,region,payloadP2 as uint32). Index<=0 rejects without pool
  access. Positive index uses exact frozen signed pool lookup; null rejects.
- Target template getter reads1380; fresh template-manager lookup5F816A; dereference
  returned template byte44 without an invented null guard. Byte14 rejects.
- Use the **exact frozen compiled Position** path over the same target read
  backing. Its private value marshaling represents native caller-local X/Y slots;
  no game environment or coordinate units are supplied.
- Read signed target direction BYTE94; call5D787E(direction,64), scale with int32
  wrapping `((value*3)<<5)>>10`, subtract from captured X. Then **freshly** read
  BYTE94, call separate5D7854(direction,64), same wrap/shift, subtract from Y.
  Required5EA968(actor+118,x,y,1)==0 rejects. No Math trig or guessed navigation.
- Another fresh query of selected ID. If50, required5FFB94; nonnull related with
  first signed+2FC>=0 triggersC8D948 thenC8DA2A(dispatcher,14,@1387660,related,
  selectedId,0,null,0). Then **freshly read related+2FC**, load sender root/+2950,
  call64F77A(freshIndex,32,0). Do not recheck the new index or roll back effects.
  This path **always returns0**, even after invocation and sender calls.

Numeric types14/20/50, attributes, flags, direction units and object roles remain
instruction labels, not invented gameplay enums. P1/P4 are saved in the gate's
native prologue but never subsequently read. Tests use opposite int32 extreme
pairs to preserve that fact; it does not imply other producer/consumer callees
ignore those payloads. Current selection1390/1392 is a different getter chain
and is not substituted for actual-skill1388/138A here.

## Still required:35 signatures, not a game implementation

`required-boundaries.json` lists **24 storage/root/address +11 native signatures**
and representative exact PCs (the full source map pins every instruction).
Native bodies still required are5FFB94,4E7A20,5D7250,64140A,5F816A,5D787E,
5D7854,5EA968,C8D948,C8DA2A,64F77A. These are not replaced by defaults.
Effects and repeated calls remain visible, even when the gate ultimately rejects.

Multiple inherited actor views must denote the **same original image/identity**:
IPredicateActorImage.ReadI32(long), IGateActorImage.ReadI32(int), and command byte/
word storage. The internal PositionActor forwards reads to that same target;
it is not a Unity actor or snapshot. Actual roots, pool, world/region, template,
message address and native callee implementations are absent.

Source-valid-access domain only: accessed storage and required returned objects
must be usable where native dereferences them. Null pool/template bases after
native guards, raw pointer overflow/aliasing, process-memory faults, concurrency,
C++ exceptions, stack exhaustion and native ABI-wide state are not emulated.
No extra gameplay guards, clamping, default success or missing-object repair are
added. Constructor argument checks are managed setup checks, not new native paths.
Copied unused writer/current-AI methods are not invoked; test fakes throw if they
are. No test fake or original runtime/data mapping is compiled into the library.

## Tests and reproduction

Copy manifest-listed files plus manifest.json into a temporary standalone directory;
do not build in frozen evidence packages. Installed .NET8 SDK, no external packages.
Projects explicitly disable ancestor Directory.Build.props/targets/Packages.props
before SDK imports and use a Compile whitelist. Empty NuGet sources. No fixed
machine paths, original executable, native helper or hardware FP dependency.

```sh
dotnet build tests/ValidationCheck.csproj -c Release --configfile NuGet.Config
dotnet run --project tests/ValidationCheck.csproj -c Release --no-build
```

**76 scenarios /152 top-level result+trace-completion checks /1122 strictly
ordered boundary operations**, build0 warnings/0 errors. Full traces and hashes
are in `tests/result.json`. Every boundary name/argument/result is checked before
hashing; message and dispatcher object identity is additionally checked. Unknown
callee values are scripted, not claims about reachable original runtime states.
Cases include all mask bits/common exception values, fresh property changes,
unsigned command/UID/low16 boundaries, signed byte/WORD and int32 scaling wrap,
null/equality pool rejection, notification on rejection, nonzero-negative native
results, and post-invocation changed index. These are not original program runs,
formal equivalence or a proof every original environment is supported.

A copied build with poisoned ancestor imports reproduces JSON exactly; receipt
`evidence/isolated-build.json`. Earlier20 packages /1314 listed references are
verified unchanged. Counts include the small chain-inventory package; no old
source or manifest was edited.

Optional static read-only source verification with your separately held ELF:

```sh
python3 verify_source.py --elf /path/to/derived.data
```

Requires Python3/readelf/objdump only; does not run/emulate ELF. Full input hash,
ELF architecture, PT_LOAD maps, FDE bounds, exact bounded asm/continuation bytes,
all calls/Jcc/critical PCs, boundary PCs, caller, six relocations, unknown-callee
pins and reused-source hashes are verified. Optional `--output` writes only the
specified destination; never point it into a frozen package. Different objdump
formatting can require manual text comparison. Manifest omits all executables,
original tables, local raw logs, temp copies, caches and build outputs.
