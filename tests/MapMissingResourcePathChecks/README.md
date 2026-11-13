# Missing map resource path checks

Five real `MapLoader.cs` throw statements are exercised with supplied ordinary and Chinese/space-containing `res://` paths. The same Program is compiled twice, against before/candidate throw hosts. No fake Godot implementation is used. The missing-file branches are supplied, not discovered by file I/O.

The recorded 2026-11-13 run passed all four stages. Ten rows per variant show only Message and the source-bound Diagnostic concatenation changing. Exception type, FileName, HResult, InnerException and the real recovery predicate remain identical. Diagnostic is not an executed Main label or tooltip.

Read-only checks, from the repository root:

```sh
python3 -B tests/MapMissingResourcePathChecks/validate_recorded.py --self-test --repo .
python3 -B tests/MapMissingResourcePathChecks/compare_runs.py --self-test
```

Omit `--repo` to check only the portable recorded test package. With `--repo`, the reader also requires the exact candidate MapLoader, its five reversible message edits, and the unchanged Main display/tooltip/reconnect fragments and recovery predicate.

## Offline reproduction

Supply an already installed .NET SDK 8.0.428 with runtime/reference pack 8.0.34. No download, restore or engine is required. Use a fresh output directory outside this test directory.

```sh
python3 -B tests/MapMissingResourcePathChecks/reproduce.py --sdk-root /path/to/dotnet --output /tmp/map-path-checks --prepare
```

This only writes RSP/runtimeconfig files, explicit isolated environment values and four commands in RECIPE.txt. It never launches a process. Review those commands, then run them sequentially in an appropriate supervised shell; stop on any failure. The recorded window used 30/15/30/15-second stage limits, a 120-second whole-window limit and an 8 MiB log cap. The portable generator does not enforce timeouts, process cleanup or OS quotas. Its printed recipe has not been executed as part of the recorded run.

After an independently executed recipe:

```sh
python3 -B tests/MapMissingResourcePathChecks/compare_runs.py /tmp/map-path-checks/baseline-run.stdout.log /tmp/map-path-checks/candidate-run.stdout.log
```

Use semantic matrix comparison rather than requiring identical new DLL/PDB hashes, which can depend on source/output locations. Recorded artifact hashes identify the original run; binaries and SDK files are not included.

This is not full MapLoader compilation, missing-resource discovery, map loading, Main/engine/UI, reconnect, native resource cleanup, visual-layout or end-to-end acceptance.
