# Original initial point selector, isolated finite translation

This is a pure C# translation of the reviewed original ELF function 0x6dca70 through 0x6dce52. It does not activate maps, allocate creatures, run the original GS, change existing plans, or replace the current NEW anchor-cycle policy. The latter remains a known distribution mismatch pending a proven adapter.

## Original control flow

The initial loader at 0x6dc0ac compares INI names to DAT names with strcmp and retains the last hit. It passes the joined DAT index to the selector, but the attempt loop bound at 0x6dc3dc is the current INI sort Number. The selector's comparison at 0x6dcaf4 uses INI[joined DAT index].Number. Do not silently replace this with the current sort's Number. The catalog already exposes NativeAnchorNumberOperand separately.

If signed anchor count <= that operand, the selector scans in order for a counter equal to zero and a terrain result of 0 or 4. Otherwise, or if none qualifies, it draws a random anchor. It increments that anchor's DWORD counter, draws a 64-way direction, and probes step 1 through 249 using ((originalDirectionComponent * 2 * step) >> 10). Only terrain 0 accepts a probe. On the first other value it stops, retaining the last accepted offset (zero if the first probe is rejected). There is no uniform spacing or round robin. Source native XY is not divided by 32 here.

The actual creator at 0x6dc3a7 is called after selector effects; 0x6dc3ac advances the attempt loop regardless of creator return. Therefore INI Number is an attempt limit, not verified living population. No callback failure is silently converted into success. Our explicit unknown terrain failure preserves already performed RNG/usage effects; it is a NEW fail-closed boundary, not an original GS exception.

The exact f628c6 LCG is uint32(state*0xf25+0x7385) then unsigned remainder. Zero bound returns zero without updating state. One external state must be shared across ordered calls; this library does not choose a seed. Usage belongs to the caller and must not be recreated per attempt. Invalid/empty anchor count, mismatched counter array and signed-coordinate overflow domain are rejected before mutation. These are bounded managed rejection rules for unsafe native inputs, not claims that original code safely rejected them. Negative Number is not arbitrarily clamped; native selector comparison is preserved if explicitly called, while the original outer loop makes no calls for a nonpositive attempt count.

## Direction and terrain provenance

The 64 integer parameter arrays are literal recovered direction parameters, not regenerated trigonometry. They match existing SourceDirectionMath, but are kept local to this independent library to avoid coupling to the actor/native project. proof.json records exact original executable SHA and table locations/hashes. No original ELF or instruction byte ranges are distributed.

0x6da50a calls coordinate conversion 0x6d9ade then region query 0x6cf71c. Out-of-region returns byte 255. The region query combines low-nibble terrain, high-nibble diagonal sub-cell shape tests, and occupancy layers (return 5 / 4). Thus a Unity navigation predicate is NOT an interchangeable terrain provider. This batch deliberately accepts an explicit byte? terrain callback. null means unknown and throws, never becomes traversable.

## Verification

Build tests/SourceSpawnSelection/SourceSpawnSelection.csproj with .NET 8, then execute the resulting SourceSpawnSelection.dll. When setting ArtifactsPath, invoke that DLL explicitly rather than dotnet run's default apphost path. The 405 real C# assertions exercise all 64 directions, 249 probe boundaries, RNG order/state, counters, initial 0/4 versus probe-only 0, unknown terrain and finite invalid domains, and a synthetic caller-side creator failure retaining the consumed prefix. Initial attempts are distinct from subsequent respawn scheduling; no respawn algorithm is claimed here. All terrain and seed fixtures are synthetic. They do not validate live GS105 terrain or an original startup seed.

For a local original ELF already authorized for static inspection, run check_direction_source.py --elf /absolute/path/SO2GameSvrD.unpacked.elf --selector /absolute/path/Recovered_InitialPointSelector.cs. It reads at most 32 MiB, requires the pinned full hash, verifies exact table pointers/values/hashes, and never executes the ELF.

## Remaining production work

Before source-mode replacement: close original coordinate/region terrain loading plus occupancy semantics, establish shared global RNG lifecycle and count/join inputs, preserve ordered creation effects and source provenance, then separately test planner/Host integration. No source-mode call site is changed by this batch. No visual, navigation, UID, runtime alive count, save or deployment result is inferred.
