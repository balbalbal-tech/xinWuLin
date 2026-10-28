# Position wrapper companion — static GS recovery, Phase 19

**Two newly compiled position wrappers, exact reuse of an existing scalar source, no production/map adapter.** Original GS/Lua was never executed or emulated. Existing core/search and all earlier frozen packages remain unchanged.

## Inventory first: what was and was not already compiled

`prior-inventory.json` binds the inspected frozen source files by SHA and records:

| Boundary in frozen ActiveAttack2 core | Previous compiled status | This package |
|---|---|---|
| `Position5FFC8A` | Still required; Search also requires it. `WorldAxis` scalar existed, wrapper did not. | New `5ffc8a` + `6d99d0` wrappers, with required real storage |
| `Distance4CA0A4` | Still required. `SameRegionAxisDelta`, `SquaredDistanceBits`, and position arithmetic existed as scalar leaves. | **Not implemented**; 456-byte FDE remains deferred |
| `ApproachPoint641FAA` | Still required. `AbsWrap` existed, but not this complete float32 function. | **Not implemented**; 274-byte FDE remains deferred |

The copied `reused/RecoveredAiScalarLeaves.cs` is **byte-identical**, 2312 bytes, SHA-256 `910e8e33562f3d344e3a8ebf30ffd2cb3916e5ace8b57fda058ef022e69a9521`, from the frozen standalone core. The new wrappers call its existing `WorldAxis`; the other methods remain unchanged in that small exact source file and are not counted as new restoration. No existing scalar arithmetic was rewritten.

This is the smallest closed position subset. The two deferred functions are pinned in the inventory without dumping/recovering them again:

- Distance has two fresh pool-root/lookups, same-region difference-before-shift versus cross-region converted positions, float32 rounding before promotion to double, `sqrt@GLIBC_2.2.5` through PLT `44b538`, and `CVTTSD2SI`. Its original null paths still dereference actors; a convenient safe distance sentinel would be invented. The sqrt implementation/FP environment, invalid conversion and possible error-status effects are not replaced with a default `Math.Sqrt` assumption.
- Approach has no further native calls but has a zero-argument default 40, wrapped Manhattan arithmetic, float32 conversions, **repeated DIVSS**, ADDSS and `CVTTSS2SI`. FP control/status, exceptional conversion and operation ordering require a separately bounded recovery; no guessed steering/navigation is added here.
- The existing scalar example `SameRegionAxisDelta(0,0,0,1) == -1` differs from `WorldAxis(0,0,0) - WorldAxis(0,0,1) == 0`. **Do not replace same-region distance with a difference of this package's converted positions.** That distinction already has frozen scalar tests; this package does not claim it as a new discovery/test count.

The frozen interfaces remain required even though this isolated position implementation now exists. Nothing automatically installs it into the old core or Search.

## New source scope

| FDE, end exclusive | Bytes | New compiled method |
|---|---:|---|
| `5ffc8a..5ffd12` | 136 | `Position5FFC8A` |
| `6d99d0..6d9a8b` | 187 | `Convert6D99D0` |

**323 source bytes**, **2 conditional branches**, **1 native call**, **37 critical instruction pins**. Four caller slices, **92 bytes**, show Search/ActiveAttack2 passing actor pointers and private stack DWORD output locations. Counts are static source sites, not executed native coverage. The deferred 730 bytes and 16-byte sqrt PLT inventory are verified separately and are **not** counted as compiled recovery.

The native position path writes two output pointers; it does not have a recovered `Point` return ABI. `PositionValue5FFC8A` is explicitly an optional **managed private-output marshaling helper**. It calls the two-output method and only reads cells after they have been written. It is not an additional original function, a native return-register model or a game adapter.

## Exact read/store order and arithmetic

`Position5FFC8A` captures signed actor DWORDs in this order:

```
+90, +8c, +84, +80, +7c
GOT1e8df68 -> g_SubWorldSet, then QWORD root+0
actor+74
captured world base + signextend64(worldIndex) * 0xc70
call coordinate conversion with the captured operands
```

There is no added world-index range check. In particular, an invalid/negative **region** does not make the outer wrapper skip its actor/root/world-address observations.

`Convert6D99D0`:

1. Signed region < 0: write X = 0, then Y = 0; do not read the world.
2. Otherwise read signed DWORD world `+28`. If it is not strictly greater than region, write the zero pair, X first.
3. Read QWORD world `+18`, project region address with signed64 stride `0x1f88`, read DWORD region `+168` for X origin.
4. **Read world `+18` again**, project from that second base, read DWORD region `+16c` for Y origin. Do not cache the first table or region object for this read.
5. Using the existing exact scalar source, compute each output as:

```
wrap32(origin + wrap32(cell << 5) + arithmetic_shift_right(fraction, 10))
```

6. Write X, then Y, after both input origins have been captured and arithmetic completed.

For negative fractions, SAR10 is not C# integer `/ 1024` truncating toward zero: -1 shifts to -1, and -1025 shifts to -2. All coordinate additions/32-bit cell shifts wrap as the frozen scalar explicitly specifies. World/region address strides use signed64 arithmetic instead, so they are not accidentally wrapped to 32 bits.

“Origin”, “cell” and “fraction” are descriptive operand labels. Only these instructions/offsets are established, not a physical unit, map identity, pixel/metre scale or GS-to-Unity conversion. Calling the exact per-axis scalar may group pure nontrapping integer arithmetic differently from the original interleaved X/Y instructions; original observable storage read/write order and 32-bit results are retained. No instruction-by-instruction machine-state/flags equivalence is claimed.

## Build and pure tests

Copy the directory, enter it, and use an already installed .NET 8 SDK:

```sh
dotnet build tests/PositionTraceCheck.csproj --configuration Release
dotnet run --project tests/PositionTraceCheck.csproj --configuration Release --no-build
```

The commands also work in PowerShell. No installation or package download is performed. `global.json` selects .NET 8 (`latestFeature`); NuGet sources are empty and audit disabled. Both projects disable ancestor Directory.Build.props/targets/Directory.Packages.props imports **before** explicit SDK imports. Compile white lists include only the two new library source files plus one exact reused scalar file, or the two test files. Test fakes never enter the library. No original binary, game data, earlier report or absolute local path is needed for compilation.

Observed with SDK 8.0.415: **0 warnings / 0 errors; 25 scenarios / 47 result assertions / 196 strictly ordered boundary operations**. A copied source directory under intentionally failing ancestor build files produced byte-identical JSON; `tests/build-receipt.json` records source hashes and results.

- 20 ordinary valid-storage cases;
- 4 explicitly address-arithmetic-only observations, not proofs of real backing at extreme indices;
- 1 outside-domain managed null-world fault witness, not native fault equivalence.

`tests/trace-result.json` contains each complete trace. Cases check field/root order, signed invalid-region behavior, repeated region-base observations (including different table objects), same-base repeated loads, negative arithmetic shifts, 32-bit wrapping, signed64 strides, X-then-Y writes and same-output-address final-Y behavior. Private-output value marshaling is tested separately. The strict fake rejects unscripted/extra/missing/reordered operations and requires every queue to be consumed. Address projections additionally require stable identity for the same base+offset; they are not arbitrary lookup callbacks.

These are self-written hypothetical pure storage traces, not original runs, proof of actual concurrent mutation, or all-input equivalence. Distinct observations between repeated reads explain why the recovery cannot coalesce them; they do not establish a real race.

## Required environment and supported domain

`native-boundary-map.json` lists **8 required storage/root/address/output signatures**, with source PCs and no default implementations. Real actor/world/region tables, pointer identity, backing/lifetime, root relocation and output storage remain absent. Address projections are pointer arithmetic, not a navigation/map lookup policy. Output adapters must perform their stated DWORD store, not invent gameplay callbacks.

The supported domain requires valid storage wherever the source dereferences it and valid output locations. Negative region can safely bypass a null world because that source branch does not read it; a nonnegative region cannot. The managed code adds no null/default repair. Native address overflow, arbitrary callee-stack/ABI aliases, native faults/exceptions and resource exhaustion are not modeled. Ordinary output-output aliasing is represented as two ordered writes; arbitrary pointers into callee stack slots are not.

The four pinned caller slices use private stack output locations, supporting the optional managed value projection for that ordinary shape. This is not evidence that every possible native caller uses the same ABI alias pattern. Native incidental return-register contents and flags are not exposed.

No production adapters, pathfinding, motion execution, map loading, navigation success, loaded-online-build match, NPC/skill IDs or GS/Unity bridge are supplied. Existing AI code remains self-written until separately integrated and verified; this package is isolated recovery evidence/code only.

## Source verification

Original repo `balbalbal-tech/gs`, commit `5988037fa7f800370581c30c23d3b12a37655a9c`, `SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`. Derived ELF SHA-256:

```
ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
```

ELF64LE x86-64, no recovered DWARF/type layouts. Existing authorized input plus Python 3 and GNU readelf/objdump can verify it without executing it:

```sh
python verify_source.py --elf /path/to/derived.data
```

Use compatible local tools/paths on Windows. The verifier checks two exact new FDEs/hashes/disassembly, every Jcc/call, 37 critical instructions, caller slices, exact reused scalar bytes, world-root symbol/relocation and the separately labeled deferred FDE/sqrt pins. It writes no file unless `--output` is given; put requested results outside the frozen package. Different binutils text formatting may fail exact asm-text comparison despite matching bytes; that is not automatically a semantic discrepancy.

## Publication

Suggested destination: `docs/reverse/gs-ai/position-companion/`, outside production compile globs. Publish only `manifest.json` and its white-listed files. Exclude bin/obj, Python cache, isolated-copy outputs and raw local build logs. No ELF, full original table, Lua, runtime data, credentials or compiled binary is included. Manifest entries give sizes/hashes/origins; exact reused source is identified, and earlier frozen artifacts remain unchanged.
