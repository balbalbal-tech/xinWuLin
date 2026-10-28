# Approach641FAA — bounded original-GS operation projection

This independent .NET 8 companion recovers **one complete 274-byte FDE**,
`641FAA..6420BC`, with 2 conditional branches and no native callees. It does not
change or connect the frozen ActiveAttack2 core. That core's
`ApproachPoint641FAA` interface remains required until an explicitly reviewed
adapter supplies the appropriate inputs, output storage and FP semantics.

This is not production game AI, pathfinding, GS execution/emulation, or a
GS-to-Unity coordinate/prototype conversion. The original GS FP environment is
**unknown**. Do not call this a full-domain floating-point equivalence proof.

## Source and scalar reuse

Original source: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`,
`SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
Derived ELF SHA256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
ELF64 little-endian x86-64; original ELF is **not distributed** here.
`source-map.json` binds the complete function, 32 critical instructions,
17 FP instructions and a 58-byte ordinary ActiveAttack2 caller slice to original
bytes. `evidence/641faa.asm` strips misleading nearest-symbol annotations.
The ABI saves but never reads RDI; its unused receiver is not invented in C#.

`reused/RecoveredAiScalarLeaves.cs` is copied byte-for-byte from the frozen
compiled core, SHA256
`910e8e33562f3d344e3a8ebf30ffd2cb3916e5ace8b57fda058ef022e69a9521`.
Only `AbsWrap` is used. No previously recovered scalar is counted as new work.
All integer subtraction, absolute-value corner cases and addition use native
32-bit wrap, including `AbsWrap(INT_MIN) == INT_MIN`.

## Exact operation sequence

Names `actor`, `target` and `standOff` describe the established caller usage,
not an original debug-type recovery. Let `S = standOff != 0 ? standOff : 40`.
Negative values are **not** clamped.

1. Compute wrapped `abs32(ax-bx) + abs32(ay-by)`, convert with `CVTSI2SS`,
   capture this binary32 distance `D` (`641FED`).
2. Convert S (`64200B`), `UCOMISS` against D and `SETA` (`642010/14`).
   If S-float is **strictly above** D, write actor X, then actor Y; return 1.
3. Otherwise convert wrapped dx; **convert S again**; `DIVSS(D,S)`;
   `DIVSS(dx,ratio)`; convert target X; `ADDSS(targetX,step)`;
   `CVTTSS2SI` to signed32; **write X at 642071**.
4. Only then start the Y arithmetic: convert wrapped dy; **convert S a third
   time**; **repeat** `DIVSS(D,S)`; divide dy by that ratio; convert target Y;
   add; truncate; write Y at `6420B2`.
5. Return EAX=1 at `6420B4`. This is not navigation/command acceptance.

Do not replace two divisions with multiplication/division, promote to double,
cache the second ratio, reorder X's store after Y arithmetic, replace raw wrapped
coordinate differences with position conversions, or call a guessed Math
routine. `source-map.json` records every FP/output operation's address.

## Required boundaries — no defaults

`ApproachCore` requires five `IApproachFloat32` operations and output locations
through `IApproachI32Output.WriteI32`. Their implementation is not guessed by the
core. The production library contains **no** rational test fake or implicit FP
provider. `required-boundaries.json` maps each signature to native instructions.

Optional `SseApproachFloat32` uses explicit .NET SSE intrinsics. It requires an
injected **actual current-thread** `ICurrentThreadMxcsr` reader. There is no
hardcoded-state provider, automatic library loader, Math fallback, or MXCSR setter.
The reader must be truthful and not alter controls. It is called before every FP
operation. Unsupported hardware or control bits throw instead of silently
approximating. Guard failures are adapter diagnostics, not recovered GS branches.

Supported optional-adapter control domain:

- SSE available; round-to-nearest, ties-to-even;
- all six SSE exception masks enabled;
- DAZ and FTZ disabled; reserved high bits zero;
- status/sticky exception bits may differ and are **not compared**;
- no asynchronous control changes between the checked read and operation.

The guard is `(mxcsr & 0xffffffc0) == 0x00001f80`. The original program's MXCSR is
not established by this. The value projection does not claim equivalence of
NaN payload/sign propagation, FP status/traps, upper vector registers, the full
native ABI, native callee-stack aliases, invalid addresses, or races. Inputs are
by-value signed32; outputs are valid 32-bit locations. X/Y may refer to the same
ordinary location (last write wins), but cannot alias native callee stack locals
or argument slots. Output behavior must respect the declared storage boundary;
managed exceptions and arbitrary callback effects are not native fault recovery.

## Reproduce without an ELF or native helper

Copy this directory independently. With an already installed .NET 8 SDK:

```sh
dotnet build tests/ApproachCheck.csproj -c Release
dotnet run --project tests/ApproachCheck.csproj -c Release --no-build
```

The project uses explicit Compile whitelists, no package dependencies, an empty
NuGet source list and disabled ancestor `Directory.Build.props/targets` and
`Directory.Packages.props` imports **before** SDK imports. No absolute machine
path is compiled. `global.json` selects installed .NET 8 via `latestFeature`.
Tests are not compiled into the library. Build artifacts write `bin/obj`; copy
first if preserving a frozen package. Set a writable `DOTNET_CLI_HOME` if needed.

Default tests use a **test-only**, BigInteger rational binary32 RN-even value
oracle, not host float/double arithmetic and not an original-binary simulator.
They run the recovered C# with injected operations and record call traces.
The reference control plan is separately written but is not an independent
third-party or formal proof. Expected JSON: `tests/pure-result.json`.

### Optional actual test-thread SSE values

On this Linux x86-64 environment an already installed GCC built the new,
10-byte read-only MXCSR getter from `tests/mxcsr_probe.c`:

```sh
mkdir -p local-probe
gcc -O2 -fPIC -shared -msse2 tests/mxcsr_probe.c -o local-probe/libgs_ai_test_mxcsr.so
dotnet run --project tests/ApproachCheck.csproj -c Release --no-build -- \
  --mxcsr-probe "$PWD/local-probe/libgs_ai_test_mxcsr.so"
```

Do not pass an old game library. The optional test program loads only the
explicitly supplied path and obtains `gs_ai_test_read_mxcsr`. The source also has
a Windows export declaration; compiling a test DLL is optional and requires an
existing suitable compiler. The cross-platform default test does not load any
native library. No binary helper is shipped. No tools were installed.

This test helper reads **its own calling thread**, never GS/process memory,
and never changes MXCSR. Actual observed test controls were `1f80`. Intrinsics
and the helper are self-written test/new code only. Compact own-JIT excerpts,
typed SDK XML instruction mappings, local compiler control-bit definitions and
the helper's 10 instruction bytes are in `evidence/own-toolchain-evidence.json`.
JIT pretty-print register names are not offered as byte-level operand-width
proof. Signed negative and beyond-int32 conversion probes exercise the typed
32-bit API. JIT emitted VEX instructions; full-register legacy-SSE equivalence
is not claimed. No-tier and default test JSON matched exactly on this host.

## Results and counterexamples

- Default: **28 cases / 1,206 checks**, 382 named-case FP/output operations.
- Optional SSE run: **53 cases / 2,349 checks**, 745 named-case FP/output operations.
- Each mode also compares 256 deterministic full-range signed32 input tuples,
  1,024 checks / 3,086 FP/output operations, trace digest `413e4ea2`.
  This is a bounded sample, not exhaustive coverage; its generator is a new
  test LCG, **not** GS randomness. Counts above include these checks, while
  named-case operation counts exclude the separately reported 3,086 operations.
- 15 explicit control-policy cases, 17 primitive conversion checks per mode.
- Two test-only mutation countermodels reject caching Y's ratio and computing
  Y before writing X, even when endpoint coordinates happen to match.

Concrete value differences from tempting substitutes:

- `A=(INT_MAX,0), B=(INT_MAX-40,0), S=40`: target conversion rounds to `2^31`;
  the tested masked `CVTTSS2SI` value is **INT_MIN**, not ideal/double INT_MAX.
- `D=16777216, S=16777217`: both convert to the same float32, so the strict
  comparison is false and the full arithmetic path runs.
- Negative range at coincident points can produce NaN intermediates and the
  masked-conversion indefinite value. The tests normalize NaN **class only**,
  not payload/sign/status. Negative range is not repaired into a valid distance.
- The reused wrapping abs/add can make the nominal Manhattan value negative
  or zero. A safety clamp would change this recovered control flow.

Every count is about **new C# / new tests**, not original GS execution. The test
sample and source pins do not establish whole-program equivalence or that these
inputs occur in a particular production GS build/runtime.

## Read-only source verification and delivery

With the exact, separately authorized derived ELF and existing Python3,
`readelf`, `objdump`:

```sh
python3 verify_source.py --elf /path/to/authorized-derived-ELF
```

No download or execution occurs. The verifier checks full-file SHA, ELF kind,
FDE, original bytes, all calls/conditional branches, critical opcodes, caller
slice and exact reused scalar. It writes only with explicit `--output PATH`.
The compiler and pure tests do not require the ELF. Original ELF/config/table
files, caches, generated binaries, temporary paths and raw ASLR JIT dumps are
excluded from the publication manifest.

`manifest.json` gives every delivered file's SHA256/length and source category;
`evidence/prior-freeze-integrity.json` records a read-only check of all 15 prior
frozen packages. Previously frozen source and tests were not edited.

Next unclosed geometry boundary remains `Distance4CA0A4` (456 bytes), including
fresh actor-pool reads, original position semantics, float32 square conversion,
external `sqrt@GLIBC_2.2.5`, and truncating conversion. This package does not
silently supply that function or any navigation/Unity mapping.
