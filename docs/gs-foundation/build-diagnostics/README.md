# Bounded .NET parallel build diagnostic

## Observed result (2026-10-03)

With the already provisioned official .NET SDK 8.0.425 on this cloud Linux environment, the PlayerChildC0 test project returns exit1 during ordinary parallel Restore, with zero warning/error diagnostics. The same default project references build and test successfully with `-m:1`. The exact source stage is `5925a6fa1efcda6e062161e47e2d0a98e19b7711`; its behavior tests remain independently passing. This note does not claim that serial success explains the parallel failure.

A separate control removes every GS source, resource, project-property override and gameplay dependency:

- Two ordinary SDK-style projects, Root referencing Leaf: parallel and serial builds pass
- Seven ordinary SDK-style projects, Root→A/X, A→B/Y, B→C/Z: parallel returns exit1 with the same empty Restore diagnostic; serial passes
- Serializing only Restore via `RestoreBuildInParallel=false` lets the seven-project control finish Restore, but a later build phase still exits1 with no warning/error detail

The controls contain only empty public classes and net8.0 project references. This proves the symptom can occur without GS code. It does **not** establish an SDK defect, resource shortage, permission cause, universal depth threshold, or failure on another machine. No system/security settings, SDK installation, repository source, or native GS program was changed to obtain these results.

## Supported current validation

Use the existing module commands with `-m:1` and ordinary project references. The published self-owned server also builds from a clean Git archive with Release, `-m:1`, zero warnings and zero errors. No parallel-build success is claimed. Historical module checksum snapshots remain unchanged.

The installed SDK's `NuGet.targets` lines52–53 and its graph-walk task definitions explicitly expose `RestoreBuildInParallel`; the restore-only control used that existing project property. It did not bypass a denied action, change process limits, or disable host protections. No cause was inferred from incidental SDK resolver fallback messages.

## Minimal independent reproduction

`tools/gs_build_diagnostic/reproduce.py` creates new runtime-only control trees and an offline NuGet config, then builds the two graphs in both modes and runs the restore-only variant. Supply the existing trusted official SDK executable and a new output directory inside repository `runtime`. It does not download packages or inspect game inputs. Output JSON reports actual return codes; parallel success on another environment is a valid result, not a test failure. Only the serial controls must pass for this local diagnostic to complete.

```sh
python3 tools/gs_build_diagnostic/reproduce.py --dotnet "$DOTNET" \
  --output "$PWD/runtime/gs-foundation/build-diagnostic/reproduction"
```

The script refuses a nonempty output directory, writes no production files, bounds each build wait, and records normalized output. This is a build diagnostic, not a game runtime, production benchmark or original GS execution. The committed compact result records the independently rerun script; full logs stay in runtime.
