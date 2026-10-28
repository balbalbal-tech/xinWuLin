# Distance4CA0A4 — read-order wrapper with required external sqrt

Independent .NET 8 static-recovery companion: **one new 456-byte FDE**,
`4CA0A4..4CA26C`, plus exact reuse of already recovered pool lookup, position
wrappers and scalar leaves. No frozen package or production adapter is changed.
The frozen ActiveAttack2 core still requires `Distance4CA0A4`; this package is
not automatically connected to it.

**The sqrt implementation is deliberately not recovered or supplied.**
`IDistanceSqrt.Sqrt44B538` is mandatory; no `Math.Sqrt`, default return or
synthetic game service fills it. Tests supply explicit scripted callee returns.
Neither original GS nor an actual sqrt implementation is executed by these tests.
No original binary emulation, Unity coordinate bridge, navigation implementation
or whole-program equivalence is claimed.

## Original evidence and reuse

`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, original
`SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
Derived ELF SHA256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
ELF64 little-endian x86-64. The ELF is not included.

`source-map.json` pins:

- new Distance FDE: 456 bytes, 4 conditional branches, 6 calls;
- reused `4BB42E..4BB46B` pool lookup (61 bytes),
  `5FFC8A..5FFD12` position (136 bytes), `6D99D0..6D9A8B` conversion (187 bytes);
- combined 4 FDEs / 840 bytes / 8 conditional branches / 7 calls;
- 45 critical new-function instructions, all 8 native FP instructions;
- two ordinary ActiveAttack2 caller slices totaling 41 bytes;
- 16-byte sqrt PLT entry and original root/sqrt relocations.

`44B538` jumps through GOT `1E8E940`, relocated to `sqrt@GLIBC_2.2.5`.
The ELF also records `libm.so.6` as needed and sqrt as undefined. This is an
**import/symbol-version fact**, not proof of a particular deployed libm file,
its implementation, original process FP state, errno behavior or exception path.

`reused-sources.json` maps seven byte-identical prior library source files:
scalar leaves, predicate pool interfaces/core, position interfaces/core and
Approach FP interfaces/guarded SSE adapter. Only the already recovered pool,
position and scalar methods needed here are called. Small copied files contain
other previously recovered methods; those are not newly recovered or invoked.
All reuse hashes and original bounded FDEs are checked. No table, original
configuration or runtime actor/world data is provided.

## Recovered decision and observation order

1. Load GOT `1E8E4C8` global root, then `root+12A9E8` pool; call `4BB42E`
   with the first index. **Repeat both root loads and lookup** for the second
   index, even if the index or returned actor pointer is the same.
2. Only if both actors are nonnull, read first `+74`, then second `+74`.
   If they differ, return **-1** without region reads or FP calls.
3. If either lookup is null, the source does **not** return a safe sentinel:
   it skips both `+74` reads and proceeds to dereference first `+7C`, then
   second `+7C`. The companion does not add a repair/default branch.
4. If regions agree, read in exactly this order:
   `A+80, B+80, A+8C, B+8C, A+84, B+84, A+90, B+90`.
   Each axis is `wrap32((cellA-cellB)<<5) + SAR10(wrap32(fracA-fracB))`,
   with wrapping sum. Pure local integer work cannot expose managed checked
   overflow. Differences happen **before** the signed shifts.
5. Otherwise call the exact reused Position wrapper for A, then B. It observes
   fresh actor `+90,+8C,+84,+80,+7C`, world root, then `+74`, and for a valid
   region reads the world region backing twice (X then Y). Earlier world/region
   comparisons are not reused as snapshots. The companion forwards actor field
   requests to the same required actor image; it supplies no map or conversion
   data. Original private X/Y slots are marshaled by the exact frozen
   `PositionValue5FFC8A` helper.
6. Same-region uses the two calculated deltas; cross-region forms B-minus-A
   position differences. Perform two low32 squares and a low32 sum.
7. **Signed** `CVTSI2SS` converts the wrapped sum to float32; `UNPCKLPS`
   duplicates the low lane; `CVTPS2PD` widens those low two float lanes to
   double. Pass the low double to the **required sqrt**. Convert its returned
   low double to signed32 with `CVTTSD2SI`, then return that integer.

The original receiver RDI is stored but never used in this FDE, so no invented
receiver identity is required by the scalar wrapper. Original cross-region code
loads its private coordinate slots twice per axis; the managed value projection
is restricted to ordinary unaliased private locals, not arbitrary native
callee-stack aliases or concurrent changes to those locals.

## Required boundaries and supported domain

`required-boundaries.json` lists **15 required signatures** used by this
composition: five new root/FP/sqrt signatures and ten inherited actor/pool/world
storage/address signatures. All are explicitly required, without default values
or live implementations. The offset-forwarding Position actor adapter is not a
GS-to-Unity adapter. Position's output captures are private managed storage,
not a fabricated production memory model.

| Part | Proven/implemented here | Still required or excluded |
|---|---|---|
| Pool | Exact frozen signed-bound lookup, fresh root calls | Actual roots, pointer arrays, identity/lifetime |
| Same region | Exact field read order and wrap/shift/square arithmetic | Actual actor storage |
| Cross region | Exact reused Position wrapper and ordered invocation | Actual world/region roots, bases, bounds, origins |
| FP conversion | Instruction-ordered required operations | Original FP environment, traps/status/ABI |
| sqrt | Exact import, argument and return forwarding | Entire external implementation and side effects |
| Optional SSE | Explicit measured-current-thread value adapter | No automatic selection; no sqrt implementation |

`SseDistanceConversions` is optional and never installed by `DistanceCore`.
It reuses the frozen `SseApproachFloat32.Cvtsi2ss` source and implements
`Sse.UnpackLow`, `Sse2.ConvertToVector128Double`, and
`Sse2.ConvertToInt32WithTruncation` explicitly. It requires SSE2 and an actual
current-thread `ICurrentThreadMxcsr` reader, and checks controls before each
conversion operation. No host double/Math shortcut replaces the int-to-float
step. No MXCSR value is invented or installed.

Optional adapter domain: RN-even, all six SSE exception masks enabled, DAZ and
FTZ disabled, reserved high control bits zero. Sticky status bits are ignored,
not equivalence-claimed. The injected reader must truthfully observe the same
thread without changing controls. No asynchronous control change may intervene.
After the required sqrt returns, controls must still satisfy that domain;
otherwise the adapter throws a **new domain diagnostic**, not a recovered
native branch. Original GS controls are unknown.

No equivalence is claimed for FP status/errno/traps, NaN payload/sign, full
registers (including upper lanes), legacy-SSE versus VEX upper-state effects,
invalid pointers, native/managed faults, stack aliases, concurrency or resource
exhaustion. Required sqrt may have side effects; this package does not erase,
simulate or certify those effects. Test NaN/Infinity returns merely exercise
forwarding and masked conversion values, not a proof of actual libm behavior.

## Reproduce: copied standalone directory, no native helper needed

With an existing .NET 8 SDK:

```sh
dotnet build tests/DistanceCheck.csproj -c Release
dotnet run --project tests/DistanceCheck.csproj -c Release --no-build
```

No packages, network, original ELF or original libraries are required. The
projects have explicit Compile whitelists and disable ancestor
`Directory.Build.props`, `Directory.Build.targets` and `Directory.Packages.props`
imports before SDK imports. NuGet sources are empty. `global.json` allows the
installed .NET 8 feature band. No machine-specific path is compiled. Copy first
if preserving a frozen package, because build writes `bin/obj`. Supply a writable
`DOTNET_CLI_HOME` if needed.

Default tests use the exact copied **test-only** rational binary32 converter,
a small exact finite float32-to-double bit projection, and a rational double
truncation value oracle. They never evaluate sqrt. Every root, storage read,
address lookup, conversion argument/result and sqrt boundary is explicitly
queued and checked. Unexpected calls fail; no fake has a default true/zero.
The oracle/trace plan is separately written, but not an independent formal proof.

Optional real conversion tests on this Linux x86-64 host used an already
installed GCC and **new test-only read-own-MXCSR source**, not a game library:

```sh
mkdir -p local-probe
gcc -O2 -fPIC -shared -msse2 tests/mxcsr_probe.c -o local-probe/libgs_ai_test_mxcsr.so
dotnet run --project tests/DistanceCheck.csproj -c Release --no-build -- \
  --mxcsr-probe "$PWD/local-probe/libgs_ai_test_mxcsr.so"
```

Only an explicitly supplied own-test library is loaded. No binary is shipped,
no tool is installed, no process is inspected, and no controls are changed.
The source also has a Windows export declaration; that optional DLL needs an
existing suitable compiler. Cross-platform default tests need no native helper.
The optional test still uses **scripted sqrt returns**, never libm/Math.
Compact own-JIT instruction excerpts and installed SDK primary API instruction
mappings are in `evidence/own-toolchain-evidence.json`. JIT pretty-print register
names are not offered as byte-level operand-width proof; signed/beyond-int32
primitive probes check the typed API. Native GS is never run.

## Results and meaningful negative cases

Default: **26 scenarios / 106 assertions / 536 strict boundary operations**.
Optional SSE conversion run: **52 / 212 / 1,072**, observed test-thread controls
`1f80`. Default-tier and no-tier optional JSON matched exactly. Isolated copy
under poisoned ancestor build imports also built 0 warnings/errors and produced
identical JSON. Counts are new-code tests, not original-program runs or complete
equivalence coverage.

Per mode, 20 scenarios are ordinary valid-storage scripts and 6 check only the
managed invalid-storage prefix. A `NullReferenceException` in those six is not
asserted to equal a native signal/fault. Additional primitive checks exercise
signed input rounding, exact widening after float32 and signed32 truncation.

Concrete constraints protected by the traces/tests:

- same index or same actor pointer does not suppress repeated root/field reads;
- null actor lookup is **not** synonymous with the genuine world-mismatch -1;
- `SameRegionAxisDelta(0,0,0,1)=-1`, while separately converted position
  difference is 0 — do not replace the same-region path with Position values;
- 46341 squared wraps negative; 65536 squared wraps zero. No nonnegative clamp
  or long-integer square is introduced;
- `INT_MAX` converts to float32 `2^31`, then double `2^31`, not double INT_MAX;
- cross-region Position calls can see new world/region values and different
  X/Y region backings; earlier field values are not cached;
- scripted sqrt return `-1.9` truncates to -1, not floor -2; out-of-int32 and
  NaN/Infinity conversion tests are masked-value checks, not recovered sqrt.

## Static verification and publication

With the separately authorized exact ELF and existing Python3/readelf/objdump:

```sh
python3 verify_source.py --elf /path/to/authorized-derived-ELF
```

This only reads/hash-checks/disassembles; it never executes or emulates GS.
It verifies whole-file SHA, ELF architecture, four FDEs and bounded bytes,
all calls/conditional branches, critical instructions, source-boundary PCs,
caller slices, reused source hashes, original root/sqrt relocations and import
metadata. No writes occur unless `--output PATH` is supplied. Pure .NET tests
remain independent of the ELF.

`manifest.json` maps every published file to length, SHA256 and origin/category.
Original binaries/tables/configuration, helper DLLs/SOs, build outputs, caches,
raw ASLR JIT dumps and machine-specific logs are excluded. All 16 earlier frozen
packages are checked read-only in `evidence/prior-freeze-integrity.json`.
No original source/data mapping to Unity or production gameplay is established.
