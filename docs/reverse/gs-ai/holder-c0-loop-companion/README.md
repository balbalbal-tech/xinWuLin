# Holder+C0 repeat/step/measurement — bounded local recovery

Source-backed .NET8 recovery of **10 complete FDEs /524B**, closing the local
591C22 control and arithmetic while retaining **59278C..5927F7 /107B** as required.
This is not named cleanup, construction, enqueue/dequeue or any standard container.
No original GS/Lua is executed or emulated. Only new self-written C# and exact
copies of previously recovered C# run in pure injected tests.

The new library has **4 mandatory signatures**: address projection,64-bit read,
64-bit write and the unknown auxiliary callee. These do not replace the many
requirements of initialization, ownership, scheduler/core or the game environment.
Real C0 backing/allocation/initial state/lifetime, imported code and live AI dispatch
remain absent. No production/core/Unity runtime adapter is supplied.

## Source and byte pins

Original `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`,
`SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
Derived ELF SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`,
Build ID `89802bf6f9431c8a89b21b19955acd50bf4a07c7`, ELF64LE x86-64.
No DWARF class/layout names are asserted; original executable is not distributed.

| Complete FDE | Bytes | Projection |
|---|---:|---|
|591C22..591C60|62|Repeat591C22|
|591C7A..591C94|26|Forward measurement|
|591C94..591CAE|26|Forward step|
|591EE4..591F0D|41|Form two measurement argument addresses|
|591F0E..591F6E|96|Three-read step or required auxiliary call|
|5926B3..592763|176|Exact64-bit word arithmetic|
|593385..593395|16|Forward constant12|
|591BF9..591C22|41|Unsigned threshold/divisor helper|
|59276E..59278C|30|Forward second argument to proved leaf|
|592764..59276E|10|Private-local store and return, no external effect|

**524B /10 calls /3 Jcc /30 critical anchors**. Two caller slices /87B and seven
previously compiled context FDEs /874B are pinned separately. Those874 bytes are
not new recovery or an added scope claim. Eight earlier C# files are byte-identical
copies, with exact origins/hashes in `reused-sources.json`; they compile into the
**test executable only**, not the new two-source-file library. No frozen package
is changed and scheduler58B392 is not rewritten.

## What591C22 actually does

1. Form holder+C0 and call591C7A→591EE4→5926B3.
2. Test **all64 returned bits for nonzero**, not signed>0, a null head, an assumed
   boolean, or a guessed count invariant.
3. If nonzero, form holder+C0 **again** and call591C94→591F0E, then repeat the test.
4. Return only when the observed result is0. No depth/iteration bound, progress
   check, cycle detector, default empty state or fallback is introduced.

There is no recovered guarantee this loop terminates for every supplied backing.
591C22's void projection makes no promise to remove, destroy or free a logical item.
Its native ABI return residue is not used as a success result.

### Step591F0E

Read container+10, then container+20. Compare the first bits with wrap64(second-12).
- **Unequal:** read+10 a **second** time; forward that observation to59276E, which
  forwards only its second argument to592764. Then read+10 a **third** time,
  add12 modulo2^64 and write the fresh result to+10.
- **Equal:** call required59278C(container). There is **no extra outer increment**
  after it returns. Its effects and return behavior are unknown.

The10-byte592764 leaf only saves its argument in a private stack local and returns;
there are no external accesses/calls. Therefore its empty managed projection is
**instruction-proved in the ordinary private-local domain**, not an invented
native default or an inferred destructor. Calling it does not justify collapsing
the three source+10 reads. None of the pointer bits is dereferenced by this leaf.

## Exact measurement arithmetic, not generally division12

591EE4 forms container+**10 first**, then container+**30**, but passes+30 as first
argument and+10 as second to5926B3. The constant helper completes before all reads:
593385 calls591BF9(12), which returns512/12=**42**. Generic591BF9 compares its
unsigned64 argument with511: larger returns1; otherwise unsigned512/argument.
Argument0 is outside normal-return support (native DIV fault). Only the new
managed DivideByZeroException is tested; no native signal/ABI equivalence is claimed.

Let `W(x)` keep the low64 bits and `S(x)` reinterpret those bits as signed64.
After factor42, the exact field-read sequence is:

1. first+18, second+18;
2. first+00, first+08;
3. second+10, second+00.

The returned bits are:

```
a = W(42 * W((S(W(first18-second18)) >> 3) - 1))
b = W((S(W(first00-first08)) >> 2) * 0xAAAAAAAAAAAAAAAB)
c = W((S(W(second10-second00)) >> 2) * 0xAAAAAAAAAAAAAAAB)
result = W(a + b + c)
```

All shifts are arithmetic; subtraction, multiplication and addition wrap at their
original64-bit points. The constant is the multiplicative inverse of3 modulo2^64,
not permission to replace every emitted sequence with signed division12. An
unaligned difference4 gives term `AAAAAAAAAAAAAAAB`, not integer4/12=0. Tests use
an independent BigInteger/mask/sign oracle plus exact read traces, including
signed wrap and unusual raw-word inputs. Raw-word arithmetic coverage does not
validate the pointed-to allocation, alignment or a specific container invariant.

**Critical negative example:** all six observed words0 produce
`FFFFFFFFFFFFFFD6` (signed interpretation-42), **not0**.591C22 therefore takes its
nonzero branch. Zero-filling C0 is not a recovered empty-state implementation.
Phase29's direct initialization prefix does not create C0 backing; valid original
construction/allocation/lifetime is still missing. No infinite loop or old native
code is run to demonstrate this: the result is the pure arithmetic projection.

## Smallest composed test scope (test-only, not a runtime adapter)

`tests/Composite.cs` and `composition-scope.json` exercise one shared artificial
byte/reference backing across:

1. Exact frozen **Initialize58B040** writes its prefix; its required591C22 boundary
   is explicitly routed by a **test adapter** to this new Repeat591C22.
2. C0 state is **explicitly supplied** by the fixture, never defaulted to zero or
   guessed from a template. Normal completion precedes captured owner+B8 binding.
3. Exact frozen **SetCurrent58B1BC** binds a supplied opaque test strategy and
   optionally baseline. This is not a recovered registry factory/config decision.
4. Exact frozen **Schedule58B392** checks the supplied clock/stamp/interval,
   observes current/owner, invokes the **required dispatch boundary**, then stamps
   a second fresh clock. No original or recovered actor Tick method is invoked.
5. One fixture changes current inside the dispatch callback, then calls frozen
   RestoreBaseline afterward, preserving the captured old dispatch receiver and
   baseline/current/read order.

The same backing implements actor+EF8 and holder views; actor+F60/F64 overlap
holder+68/+6C and are checked explicitly. Reference images get unique stable
**test tokens**, not real native addresses. C0's address windows share that same
backing. This tests composition identity/order; it does not supply original memory,
map state, lifetime, IDs, valid native allocator objects or Unity mapping.

Ten composition scenarios retain empty/three-step local loop, exact interval
non-due, uint32 wrap due, null current/owner stamping, same-current callback,
current change/restore, auxiliary convergence and a managed stop before owner bind.
Nonzero intervals/stamps are explicit test inputs after initialization, not alleged
initializer/config writes. Dispatcher result73 is deliberately ignored, not success.

### Boundaries that remain unclosed

- Real memset44B268 implementation/backing: explicit test-only byte fill, not
  original libc, and no library default.
-59278C: explicit scripted auxiliary effects or injected stop; no implementation.
- Ownership virtual+30: required explicit table/callback fixture, not bound to a
  real class or substituted with the unrelated proved592764 no-effect leaf.
- Global frame and current AI virtual+10 dispatch: scripted mandatory operations.
  `ComposedCoreNative` supplies only those two for Schedule; its other**34** core
  interface methods throw if accessed. All36 native members remain mandatory for
  the complete frozen core. No unused member returns fake0/true/gameplay.
- Generic dynamic-vtable identity/lookup and original caller environment remain
  unknown. The native scheduler resolves vptr/slot+10 **before** its later fresh
  owner/current reads. The frozen core exposes an opaque dispatch boundary using
  captured objects; this test does **not** independently recover those native
  vtable loads or validate mutable-vtable/aliased-getter behavior. Supported
  composition uses stable supplied images/target selection; it does not enlarge
  the frozen core's ordinary/fixed-vtable specialization domain.
- Full3633B actor driver reachability, actual factory classes, NPC template/client
  prototype and GS-to-Unity bridge are not recovered. Context caller slice alone
  proves neither unconditional scheduling nor an executed original game tick.

No production adapter is compiled into the library. The test adapter is an explicit
example of required-interface composition, not a generally ready engine component.
Eight copied source files remain unchanged; most of the copied core's other methods
are not called or newly verified by these ten scenarios.

## Tests, domain and reproduction

Recorded **103 scenarios /758 top-level checks /1342 strict boundary operations**,
final build0 warnings/0 errors; copied build with poisoned ancestor imports must
produce byte-identical JSON. Scalar factor checks cover1..511 and unsigned high
inputs;79 six-word vectors include64 deterministic **self-test**, not GS RNG,
patterns. Unit traces cover negative measurement, end subtraction/addition wrap,
three fresh+10 reads, equal-branch no outer increment, no-effect leaf and no-progress
behavior stopped only by an explicit managed test exception.

No maximum iteration limit is added to the recovered loop. Supported traversal
uses valid observed backing, faithful address/alias identity, unaliased private
arguments, sufficiently resourced arithmetic, and finite normally returning
required calls. Malformed backing, races, pointer faults, stack aliases, raw ABI
returns and native/managed exception equivalence are not claimed. Changing-read
unit fixtures are observation counterexamples, not proof of native concurrency.
The two managed-stop scenarios do not assert a native fault or termination result.

Copy manifest-listed files plus manifest.json into a temporary directory. Do not
build in frozen packages. .NET8 SDK only; empty NuGet sources; explicit Compile
whitelists; ancestor Directory.Build.props/targets/Packages.props disabled before
SDK imports. No earlier package materialization, GS input, native helper or
platform-specific path is needed for the C# tests.

```sh
dotnet build tests/C0Check.csproj -c Release --configfile NuGet.Config
dotnet run --project tests/C0Check.csproj -c Release --no-build
```

`tests/result.json` records every strict trace. Counts are new-code assertions,
not original execution, complete native coverage or a restored-AI percentage.
`control-audit.json` maps all three branches and the important ordered
counterexamples. All26 prior packages /1473 listed file references stay unchanged.

Optional static verification of separately authorized original input:

```sh
python3 verify_source.py --elf /path/to/derived.data
```

Python3/readelf/objdump; validates entire ELF hash/architecture/build ID, PT_LOAD
mapping, complete FDE bytes/asm, calls/Jcc/critical anchors, caller/context pins,
unknown auxiliary FDE and the8 byte-identical reused C# files. It never runs or
emulates original code. Optional `--output` writes only that explicit result path;
keep it outside frozen packages. Different objdump formatting needs review.
Publication excludes original ELF/tables, original runtime data, credentials,
SDK/cache/binaries, raw logs and temporary build copies.
