# Independent finite GS movement-probe tests

## Scope and provenance

The expected values were enumerated independently from the actual, matching GS machine-code disassembly, not from the candidate, a live game, or the existing managed static evaluator. No GS executable was run or emulated. `build_source_fixtures.py` records the human-derived branch cases; it does not load production code or calculate expectations using the candidate. The frozen `source-fixtures.json` has 97 cases and SHA256 `ad767c6508320bdc583a0220993ce3bdcc4df8aa5c67bd6d67c418cf30ae5316`.

By default the verifier checks the packaged two raw function slices, exact lengths and SHA256 pins, ASM content pins, and contiguous ASM instruction bytes against raw bytes. It resolves `docs/gs-movement-probe/evidence` relative to the checkout, independent of the current working directory. The small raw `.bin` files are intentional source evidence, not compiled build outputs. No full ELF is required or bundled. Optional `--elf /path/to/SO2GameSvrD.unpacked.elf` adds full matching ELF size/hash, ELF64 PT_LOAD virtual-to-file mapping, and exact slice equality checks. `--evidence` can override the packaged evidence directory. The report explicitly distinguishes packaged-source and full-ELF modes.

Authoritative branch anchors:

- `6da230..6da290`: signed-negative and strictly greater-than-32767 normalization; X then Y.
- `6da2ac/6da30a/6da369/6da3c7`: four neighbor fields; each subsequent lookup uses the updated region. `-1` branches return 255 at `6da2b7/6da315/6da374/6da3d2`.
- `6cf884/6cf890`: static index X*32+Y, low nibble. `6cf8dc/6cf8ed` and `6cf90d/6cf91e`: Y*16+X dynamic indices, 1570 then 1170.
- `6cf8c1`: nonzero static code skips every overlay, even when a shape returns zero.
- `6cf953..6cf9a2`: shape2 sum<=32; shape3 X>=Y; shape4 X<=Y; shape5 sum>31; other shapes retain code.
- `6da453..6da471`: same region and both grid coordinates plus result4 is suppressed to0. This is not proof of an identity-based self-occupancy exception.

Bounds/knowledge/diagnostic fields are NEW managed boundary contracts, not native GS behavior. The diagnostic source instruction addresses are pinned separately from the source-return arithmetic.

## Execution

Use a private gate with the candidate project and unchanged RegionGrid dependency closure. `GsMovementProbeProjectPath` can point to the candidate project; the candidate's `GsRegionGridProjectPath` can point to the frozen dependency.

From the repository root:

```sh
python tests/GsMovementProbe/verify_source_oracle.py --self-test
dotnet restore tests/GsMovementProbe/GsMovementProbe.Tests.csproj --configfile tests/GsMovementProbe/NuGet.Config
dotnet build tests/GsMovementProbe/GsMovementProbe.Tests.csproj -c Debug --no-restore --disable-build-servers -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false
dotnet tests/GsMovementProbe/bin/Debug/net8.0/GsMovementProbe.Tests.dll tests/GsMovementProbe/source-fixtures.json gs-movement-probe-debug.json
python tests/GsMovementProbe/verify_source_oracle.py --results gs-movement-probe-debug.json --self-test
dotnet build tests/GsMovementProbe/GsMovementProbe.Tests.csproj -c Release --no-restore --disable-build-servers -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false
dotnet tests/GsMovementProbe/bin/Release/net8.0/GsMovementProbe.Tests.dll tests/GsMovementProbe/source-fixtures.json gs-movement-probe-release.json
python tests/GsMovementProbe/verify_source_oracle.py --results gs-movement-probe-release.json --self-test
```

The test-local NuGet.Config clears package feeds; this dependency closure needs no external packages. The installed SDK must include the net8.0 targeting pack. Result files above are written to the current working directory; choose other writable output paths if preferred. These default commands use only repository-packaged source evidence. Add `--elf /path/to/SO2GameSvrD.unpacked.elf` to either Python verification command if the matching full ELF is available. SDK and Python must be installed; no original GS execution is involved.

The runner deliberately records actual results without supplying expectations to the query. Only the independent Python verifier decides acceptance. A successful runner invocation alone is not acceptance. Exact field/case membership, duplicate keys, nullable source codes, diagnostic site, normalized target, and ordered lazy field reads are checked. The fixture digest fixes expected content and case membership against accidental self-regeneration.

## Negative checks and limitations

`--self-test` rejects 20 corruptions: missing/duplicate/unknown cases, missing/extra fields, source-code mistakes, same-cell4 retention, commit-style boundary normalization, unknown-as255, shape equality, eager/reversed overlay reads, wrong-region diagonal routing, index transposition, source-site forgery, booleans posing as integers, changed fixture bytes, and duplicate JSON keys. These are verifier/result tamper negatives, not executable production-code mutations.

The synthetic fixture provider physically maintains distinct 512-slot static and overlay arrays. At (2,3), static index67 and overlay index50 contain independent values and poison alternatives. The candidate interface receives coordinates, not buffers: this proves correct observed coordinates and the test provider's source-layout contract, not the correctness of any future live-memory adapter. All unpopulated cells and fields are explicitly unknown. Synthetic occupancy is not claimed to be live world state.

Both changed-region and changed-grid4 are covered, but within the supported one-cell domain a region transition necessarily changes a grid coordinate. Consequently no allowed input can isolate the region comparison while keeping both final grid coordinates equal to the original. The exact three-way native comparison remains grounded in ASM inspection.

No socket, Hero commit, occupancy producer, scheduler, route finder, Godot control, or online adapter is tested or claimed complete. Snapshot immutability is a caller precondition; arbitrary mutable or reentrant terrain providers are outside this fixture contract.

## Status

Independent source verification and all 20 verifier negatives passed before SDK handoff. SDK execution belongs to the separately assigned gate owner; this worker did not run an SDK, engine, or original GS.
