# C0 boundary transition: local source recovery, Phase31

Four complete FDEs, 283 bytes, seven direct calls, no conditional branches:
59278C..5927F7, 593396..5933C8, 5933C8..593424, 593BBA..593BDC.
Source is the exact same authorized GS ELF/commit pinned in source-map.json.
No original GS/Lua is run or emulated. The allocator is **not** recovered.

## Ordered behavior

59278C first reads container+10 and passes it to the previously proved no-external-
effect 59276E/592764 leaf. It next independently reads container+18 and passes it
through 593396 and 593BBA. 593396 computes the existing constant factor42, but
593BBA ignores that count and its receiver and forwards the pointer bits exactly
to 13543C0. The ELF dynamic symbol identifies that 312-byte function as _ZdaPv;
its entire implementation is kept required, not replaced with managed GC/free or
a successful no-op. Zero pointers are still forwarded. Caller validity, lifetime,
allocator hooks and exceptional behavior are not reconstructed.

Only after that required call returns, 59278C freshly reads container+28, adds8
modulo2^64, forms container+10, and calls 5933C8 on that window. In order, 5933C8:

1. Writes pointer bits to window+18.
2. Dereferences the pointer and reads its first64 bits.
3. Writes those bits to window+08.
4. Reads window+08 again, independently, then calls the recovered constant helper.
5. Adds504 modulo2^64 to that fresh value and writes window+10.

The original instruction sequence forms504 as ((42+42)+42)<<2. The managed
projection preserves that sequence. Finally 59278C freshly reads container+18
and writes container+10. The source does **not** add another12 after this branch.

The write before pointer dereference matters under aliases. Required allocator
side effects may alter container+28 or other backing before the later reads; the
projection does not cache those values across the call. This is a local raw-word
and pointer-window recovery, not a newly asserted class/container/API name.

## Composition and required boundaries

Two Phase30 C# files are byte-identical copies with provenance in reused-sources.
They supply the already-proved no-effect leaf, constant helpers and Step591F0E.
The new component library has no default memory or allocator implementation.
It requires three existing image operations (same-backing address projection,
64-bit read and write) plus pointer resolution and the allocator callback.
A test-only adapter routes Phase30's required Unknown59278C to this local
projection. Equal and unequal Step branches are exercised on one artificial
backing. This does not provide real native allocations, original game Tick,
AI strategy selection, combat decisions or a Unity/runtime bridge.

Only ordinary supported backing/private-argument and normal required-call domains
are claimed. Native pointer faults, stack aliases, races, raw return residue and
native exception equivalence are excluded. One managed injected-stop test proves
our projection does not issue later reads/writes after the required callback
stops; it does not assert the original function throws the same exception.
Changing-read fixtures are explicit observation probes, not a concurrency model.

## Evidence and reproduction

40 managed scenarios /107 top-level assertions /193 recorded boundary operations.
Tests cover wrap64 inputs, pointer0 forwarding, independent fresh reads,
write-before-dereference alias, callback mutation, required-call stop, count
ignored in593BBA and exact frozen Step composition. This is not original native
execution or a percentage of complete AI. All tests use new explicit fixtures.
The two Step tests are composition checks, not full591C22 loop or scheduler tests.

Copy manifest-listed files plus manifest.json to a clean folder. Use .NET8 SDK:

    dotnet build tests/TransitionCheck.csproj -c Release --configfile NuGet.Config
    dotnet run --project tests/TransitionCheck.csproj -c Release --no-build

Standalone explicit Compile lists and disabled ancestor props/targets/packages
imports precede SDK props. Empty NuGet sources. tests/result.json is deterministic.
Do not build inside a frozen package. Optional static verification:

    python3 verify_source.py --elf /path/to/derived.data

This reads/disassembles only and verifies ELF identity, PT_LOAD mapping, exact
complete FDE ranges/bytes/instructions, four reused FDEs97B, seven calls, symbol
and allocator312-byte pin. The allocator pin is evidence, not recovered code.
Original ELF, whole game tables, binaries, SDK and local build outputs are excluded
from publication. No current gameplay or save behavior changes in this package.
