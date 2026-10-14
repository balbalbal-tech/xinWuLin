# Mobile movement protocol: publication overlay

Package for `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`. Source contract,29 pinned blobs,28 direction schemas,29 source-derived fixture cases and independent review are bundled here. The module is payload-only; it adds no GS scheduler, movement solver, correction threshold, gameplay prediction or transport LZ4.

## Repo paths and dependencies

- Library: `shared/MobileMovementProtocol/MobileMovementProtocol.csproj`
- Test executable: `tests/MobileMovementProtocol.SourceFixtures/MobileMovementProtocol.SourceFixtures.csproj`
- Required sibling: `shared/MobileWorldProtocol/MobileWorldProtocol.csproj`
- All fixtures,source,evidence,NuGet.Config,SDK pin,README and reproduction helpers live under this docs directory. No repo-root README,global.json or NuGet.Config is replaced.
- The tested C# files and library project are byte-for-byte unchanged. The test project only changes its fixture item from local Update to repo-relative Include with Link/TargetPath=`source-fixtures.json`. The test executable still reads its original output filename.

The main legacy Shared project may implicitly compile all `shared/**/*.cs`. Before integrated Shared/Host build, its owner must exclude `MobileMovementProtocol/**/*.cs` from that project's Compile glob, as well as the other independent modules. This overlay intentionally does not edit that main project. Failing to exclude it duplicates module source and can break compilation or type identity. The Host owner verified this separately in Debug and Release using the `02-movement` Shared-project snapshot. The prerequisite still applies when importing into any other repository; that Shared snapshot is delivered separately, outside this overlay.

## Reproduce without SDK

From the repo root:

`python3 docs/mobile-movement-protocol-20261014/reproduce.py --verify-only`

This validates bundle hashes and relocated fixture wiring, rechecks29 original source blob identities, reruns276 source-contract checks, compares29 typed Debug/Release actual objects (424 scalar fields per configuration) using the independent reader, tests8 comparator negative cases, and checks149 index-safety boundary cases against the managed arithmetic receipt. It does not invoke a compiler or original client/GS.

The independent review scripts are preserved verbatim. `verification/portable_review.py` only substitutes their historical local paths in memory; original comparison/parser/guard logic is unchanged. Fresh verification output goes to an external temporary directory by default.

## Reproduce with SDK (one assigned owner only)

Apply the world dependency first, then:

`python3 docs/mobile-movement-protocol-20261014/reproduce.py --build --dotnet /absolute/path/to/dotnet-8.0.425/dotnet --output-dir /absolute/path/to/fresh-results`

The helper requiresSDK8.0.425, clears package sources for offline restore, builds Debug and Release sequentially with `-m:1` and `-p:BuildInParallel=false`, passes `--disable-build-servers`, disables shared compilation and node reuse, runs the original test C#, exports typed actual JSON, and re-runs the portable independent comparison. It uses the normal sibling ProjectReference without a common-project property override.

Direct execution after build:

`dotnet tests/MobileMovementProtocol.SourceFixtures/bin/Debug/net8.0/MobileMovementProtocol.SourceFixtures.dll /absolute/path/to/debug-decoded.json`

Use the Release path for Release. The harness also writes `.arithmetic.json` next to that decoded output. Running an individual payload test project does not replace the required final main Shared/Host integrated build.

## Evidence and scope

SDK gate: **PASS**. The actual repository-layout wrapper built Debug and Release with 0 warnings/errors; each configuration passed 29 source fixtures, 1071 truncation cases and 1278 assertions. Independent review compared all 424 scalar fields per configuration and passed 149 index-safety boundary cases and 8 comparator negative cases. Separate actual Host/Shared builds also passed both configurations with 0 warnings/errors. `REPO_LAYOUT_VALIDATION.json` records the tested manifest, exact input hashes, results and evidence hashes.

`VERIFICATION_STATUS.json` and `artifacts/` retain the historical pre-relocation candidate receipts, including their then-pending status. `independent-review/` retains the independent PASS. Repository-layout actual semantic hashes match those bundled candidate actuals. The final sealing step changes documentation and manifests only; tested C#, projects, wrapper and fixtures remain unchanged.

The wire reader preserves raw uint and float bits and accepts source nonzero bools; defensive count/trailing-field guards are explicitly NEW safety choices. Default delivery policy accepts real-player TID11 observer47/48/49 only. No ownerACK or natural-arrival equivalence is claimed. The uint path-window guard excludes reaching/wrapping uint.MaxValue, while the wire codec still accepts the raw uint field. See `SOURCE_CONTRACT.md` and `ORIGINAL_CANDIDATE_README.md` for details.
