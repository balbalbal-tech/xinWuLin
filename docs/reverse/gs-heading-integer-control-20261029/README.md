# Original GS heading integer/control recovery

Original ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf` (26,589,960 bytes). This isolated research component is not registered with Shared or Host and does not change NEW ordinary monster reaction.

## Confirmed boundary

The observed immediate command-9 path calls `516D81(selfX,selfY,targetX,targetY)`, then `516EDB(direction,64)`, compares signed-byte getter `600596`, and conditionally writes actor+0x94 through `6005AE`. This is not the E09C58 hit-target handler, nor proof that every hit immediately turns a monster.

516D81 preserves wrapped dy shift, signed IDIV, table indices 0..31, fresh GOT and pointer dereferences for every access, exact-match/nearest-neighbor comparison with ties retaining lower index, and nonnegative-dx mirror. Its initial selected=-1 is not silently clamped; required memory/domain admission remains external. Same positions or a zero supplied distance return -1. 516EDB is wrapped DWORD multiplication followed by arithmetic right shift six, not modulo or floating rounding. Nonpositive count returns -1.

The initial original g_nSin table is copied exactly to `sin-table.json`. Original symbol, pointer and table byte hashes and all five original spans are in `original-evidence.json` / `original.asm`; nearest exported objdump labels are not reliable stripped helper names. Live globals are not assumed immutable. Conditioned on ordinary cardinal distance values the table yields +Y=0, -X=16, -Y=32, +X=48 in these GS coordinate arguments. No Unity/Godot coordinate-axis correspondence is established.

## Actual validation

The exact C# and table bytes here passed **14 cases / 31 checks**, 0 warnings/errors, in 4.121 seconds using an isolated two-source project. Full expected JSON, input/staged hashes, owned-process termination and lock cleanup were checked. `actual-control-results.json` records the author run. The project here changes only compile paths to adjacent files; its XML closure is checked, but this new repository-relative layout was NOT separately executed. Do not claim CI or a second test run.

Tests explicitly provide fixture distances, including artificial boundary inputs: zero/required-distance suppression, cardinal argument order, ties, mirror, nineteenth fresh table-pointer read, missing negative-index memory, IDIV overflow, shift wrap, and six scale boundaries. These are control tests, not numeric original FP or live-world input proofs.

## Remaining requirements

`Distance506118` stays required. Original distance wraps squared DWORD differences, rounds signed int to single, widens, calls sqrt/libm, then truncates. MXCSR/FP/libm equivalence is not recovered; substituting Math.Sqrt on unrounded doubles is not justified. Managed overflow rejection does not emulate x86 signal ABI. The managed dependency-null guard is NEW. No target lifecycle, production AI, original execution/emulation, or complete attack/chase-to-heading integration is claimed.

## Optional local check

With .NET 8 installed and from this directory:

```sh
dotnet restore HeadingIntegerCheck.csproj --configfile NuGet.Config
dotnet run --project HeadingIntegerCheck.csproj -c Release --no-restore
```

No packages, binaries, save files, or copied previously published GS dependencies are included.
