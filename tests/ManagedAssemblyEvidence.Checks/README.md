# Managed assembly identity regression

Actual result: the two C# files here compiled with .NET SDK 8.0.428, then passed 19 managed checks on Linux. This is a new framework-only identity test, not a game-client test.

It demonstrates that LoadFromStream can return an assembly with an empty Location. The helper preserves loaded FullName/MVID/Location, then checks an explicitly declared file's bounded bytes, SHA-256 and raw PE metadata. A nonempty Location must match the declared path. No path is guessed.

A changed-copy counterexample matters: after loading the original stream, appending one byte to an explicitly declared copy changes its disk hash without changing its name/MVID. Accepting a separately declared hash is therefore not proof of loaded-memory bytes or a mapped backing path. Even the hash of bytes supplied to LoadFromStream is not a post-load memory-image hash.

## Read the retained evidence

Run `python3 -B validate_evidence.py`. This verifies the published source/19-record projection and 15 negative reader models. It does not rerun C# or inspect absent binaries.

`observed-result.json` is the actual JSON report with only the original temporary run-root prefix replaced by `<run-root>`. `ACTUAL.json` identifies the original log and output hashes, actual stage/terminal results and explicit limitations. DLL/PDB/SDK files, machine paths, grants and private supervisor records are not included.

The post-runtime evidence-save shell had an extra heredoc delimiter and exited 127 after saving two complete records. Read-only verification confirmed both records and all eleven referenced outputs unchanged. It did not rerun or fail the already completed managed test; this bookkeeping error remains recorded.

## Portable rebuild recipe (new wrapper, not yet executed)

Install SDK 8.0.428 yourself; this package contains no SDK or downloader. From this folder:

```sh
dotnet restore --configfile NuGet.Config
dotnet build --no-restore -c Debug
dll="$(pwd)/bin/Debug/net8.0/ManagedAssemblyEvidence.Checks.dll"
dotnet "$dll" "$dll" "$(pwd)/fresh-case-files"
```

The final directory must not exist. Choose another fresh directory for a deliberate later test; the program refuses an existing directory. The source also accepts equivalent canonical absolute Windows paths, but this version has only the recorded Linux csc/managed run. The new project wrapper/restore recipe has not been run and does not inherit the original binary hash. `global.json` pins the SDK and `NuGet.Config` disables remote package sources; no package dependencies are required.

The old actual compile used csc directly against 163 framework references with portable PDB/source embedding. These exact C# files are unchanged; the project wrapper is packaging for a future reproduction. A new build must obtain its own output identities.

## Limits

Only ordinary unsigned, neutral-culture managed assemblies are supported here. A 2 MiB file-read bound is not a process memory limit. Final-component reparse rejection is not a hostile-filesystem race defense. Unload is requested, not proof of GC completion.

No production change, Client/Main/Auth/Store execution, PNG/font/JSON resource requirement, Prefab construction, GetImage, Godot or original native16 result is included. The earlier unpublished Prefab/native16 artifacts remain unavailable and are not recreated in this package. No independent raw PE/PDB audit or loaded-memory-image hash is claimed.
