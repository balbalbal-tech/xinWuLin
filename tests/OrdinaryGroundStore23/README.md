# Store23 portable small-chain fixture

This .NET 8 project exercises the explicit fresh schema23 Store module. It does not start a Host, game, socket, UI or real save. It creates two new private Store roots, performs at most 16 source-resolved attacks, checks death/offer and pickup/inventory commits, tests scoped rejection cases, and cold-opens the resulting history. Cold runtime rebind/Resume and capacity testing are not included.

## Build and run from the repository root

Use a working .NET 8 SDK and the repository's normal project references:

```sh
dotnet build tests/OrdinaryGroundStore23/OrdinaryGroundStore23.Replay.csproj -c Release
dotnet run --project tests/OrdinaryGroundStore23/OrdinaryGroundStore23.Replay.csproj -c Release --no-build -- --new-private-roots "<absolute-repository-root>" "<absolute-new-output-parent>"
```

Replace both placeholders. The output parent must **not exist**, its immediate parent must already exist, and its tree must be disjoint from the input repository. Existing empty directories, nonempty directories, files, links, ancestor links and overlapping/filesystem-root paths are refused. Do not use real saves or allow concurrent writers into the private output tree. Path validation is not a hostile-filesystem race-proof sandbox. All created evidence is retained on success or failure; there is no automatic deletion or retry.

These are normal project commands with no external guard dependency. This batch validated the exact source/project semantics through direct-csc reconstruction and execution, **not** a complete `dotnet build`/MSBuild run or SDK default-analyzer pass. See the [validation record](../../docs/qa/store23-portable-replay-20261111.md).

## Exact runtime inputs

The embedded `Inputs.v1.json` fixes the paths, byte lengths and SHA256 hashes of 37 source inputs from baseline `5ea3544f58087fa33362842ea4ae5f11da2c14de`. Matching bytes are required even when using a later checkout. All 37 are checked before output creation, then the real policy/registry loaders, four-input deployment normalization and all 29 native map inputs are loaded. The fixture uses actual catalog geometry, not a navigation stub.

**A default checkout is not guaranteed to preserve these bytes.** Git line-ending conversion, especially Windows `core.autocrlf`, or other working-tree filters can change text inputs and cause strict verification to reject them. Use a byte-preserving checkout/export of the pinned inputs and verify it against `Inputs.v1.json`. Do not edit the manifest or disable the checks to accept transformed files. Windows execution has not been tested.

## Results and rejection cases

Success exits 0 and emits `store23-result` with `passed=true` and matching operation/completion counts. JSON events describe startup and before/after operations. A legal Miss is allowed; reaching the 16-attack limit without completing the scenario fails rather than forcing a hit or restarting.

The CLI can also be invoked with controlled invalid inputs to check these boundaries. Run each case separately and verify that it does not create the proposed output:

- Missing arguments, wrong flag, relative input or relative output: exit 64.
- Existing empty/nonempty output directory, existing output file, dangling output link or linked output ancestor: exit 65. Existing contents must remain unchanged.
- Missing input root, overlapping input/output or filesystem-root input: exit 65.
- An existing empty input directory, or a same-length but hash-mismatched first input file in a separate private input directory: exit 1 before output creation. Do not corrupt repository inputs for this test.

Each argument rejection includes a structured exact reason. Input, loader, scenario, I/O or budget failures exit 1; an unexpected environmental failure is not a successful business rejection. The recorded batch covered these 14 CLI/path/input cases plus one default-entry positive. The external validation matrix and process supervisor are not part of this project.

## Observation limits

The portable gate checks elapsed time and logical 4KiB-rounded file sizes at operation boundaries: 60 seconds, 256KiB per business file, primary 12MiB/foreign 2MiB, 22/2 commit records and 16MiB total. It emits observations without waiting for a supervisor ACK. These checks are **not** allocated-block accounting, a hard disk quota, a continuous watchdog, a process memory limit or a bound on pending serialization. The project has no process lock or child-process cleanup supervisor. Resource-sensitive execution needs a separately managed process envelope; that does not change the normal CLI or require a machine-specific path in the repository.
