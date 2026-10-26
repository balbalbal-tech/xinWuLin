# Portal presentation source review harness

This offline harness compiles the production portal-presentation source against
explicit pure-.NET Godot/app doubles, executes 42 checks, reproduces five expected
baseline failures, and optionally compiles the changed source against an existing
GodotSharp managed reference. It **never launches Godot, opens a listener, downloads
packages, or verifies GPU/UI pixels**.

## Prerequisites

- Python 3.10 or newer.
- An already-installed .NET 8 SDK, .NET 8 runtime, and local .NET 8 reference pack.
  The runner uses the installed C# compiler directly; no NuGet restore is performed.
- For the API compile, an existing `GodotSharp.dll`. Saved evidence used version
  4.6.3. This assembly is not redistributed and is never executed by this harness.
- The repository's presentation policy, population contract, and population JSON
  described below. The full population JSON/assets are **not duplicated in this packet**.

The packet was actually tested on Linux with Python 3.12.14, .NET SDK 8.0.415,
runtime/reference pack 8.0.21, and GodotSharp 4.6.3. **Windows has not been tested;
this is not a Windows one-click launcher or a full client build.** The Python runner
has no shell/`patch` dependency and accepts executable/input paths, but that is not
proof of Windows execution.

## Run from a repository checkout

```bash
python3 tools/configured-world-portal-presentation-review/run_review.py \
  --repo . \
  --dotnet /path/to/existing/dotnet \
  --godotsharp /path/to/existing/GodotSharp.dll \
  --output .artifacts/portal-presentation-review
```

`--dotnet` may be omitted when `dotnet` is on PATH (or `DOTNET_HOST_PATH` is set).
The default `--repo` is the repository containing this tools directory. The default
output is `<repo>/.artifacts/portal-presentation-review`.

Default input locations:

| Input | Repository-relative location | Override |
|---|---|---|
| Two presentation source files | `client/Business/ConfiguredWorld/` | `--presentation-dir DIR` |
| Entry controller | `client/Business/New_ConfiguredWorldMain.cs` | `--controller FILE` |
| Presentation policy | `client/Business/ConfiguredWorld/NewConfiguredPresentationPolicy.cs` | `--policy FILE` |
| Population contract | `shared/New_ConfiguredPopulationContract.cs` | `--population-contract FILE` |
| Population JSON | `config/new-configured-world/population.v1.json` | `--config FILE` |

For historical reproduction after the checkout changes, add
`--use-patched-snapshot`. The runner reconstructs the reviewed revised sources from
`baseline/` and `patches/` in a temporary directory, verifies their normalized-LF
SHA-256 against `reference.json`, and uses those three sources instead of current
repository sources. Policy/contract/config still come from the repository or the
explicit overrides. Do not combine this flag with `--presentation-dir`/`--controller`.

To deliberately run without a GodotSharp reference, pass `--skip-api` instead of
`--godotsharp`. API status then says **not-run**. Exit zero in this mode establishes
only the source-double and merge checks, not full API validation.

## Expected results

- Baseline: **37 pass / 5 fail**, and those exact five failures are required.
- Revised/current source: **42 pass / 0 fail**.
- API: compile exit zero, or explicit `not-run` with `--skip-api`.
- Merge: both the pristine-base route and already-themed-Main route reconstruct
  exactly the reviewed revised source hashes, entirely in memory.

An expected baseline test-process exit 1 is handled by the runner. Its own exit is
zero only when all requested stages meet their expectations. An unexpected test,
missing input, compiler failure, or patch drift makes the runner fail. The historical
counts intentionally are strict: update/reference-review the suite rather than
silently changing its baseline to accept a new failure.

`summary.json`, `inputs.json`, `merge-result.json`, and text compile/result logs are
written to the selected output directory. Input paths are represented by logical
roles/hashes, not machine-specific paths. Sources are fingerprinted with normalized
LF line endings so Git checkout line-ending conversion does not alter snapshot
identity. Temporary compiler response files, DLLs and runtime configuration are
not published; the temporary build directory is removed on exit.

## What the doubles do not establish

`Stubs.cs` supplies a simple projection, non-null dummy font, controllable mesh-hit
result, and synchronous scene-graph model. This executes the actual production
branches but does not test native Godot behavior, asset loading, glyphs, actual mesh
geometry, real label extents, occlusion, frame timing, screenshots or performance.
`ApiBoundaryStubs.cs` leaves Godot types real for metadata compilation while replacing
non-Godot app dependencies. The header/clear and entry projection are extracted from
the selected controller; this is not a full controller/client build.

The existing guide picker uses source-mesh AABBs, not triangle-level picking.
Screen-label half-sizes are NEW input affordances, not original trigger radii.
Travel authority and the unresolved original portal-effect binding are unchanged.

See `docs/configured-world/portal-presentation-review/REPORT.md` for results and
safe merge instructions. This harness never mutates the integration target or Git.
