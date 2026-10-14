# Reproduce the Player checker-entry fragment

Use a Linux .NET 8.0.425 SDK with the original 8.0.31 reference pack. This candidate restored that exact SDK from Microsoft's official release archive, verified its official SHA512, and matched all 165 existing pinned SDK/reference files. No SDK is included in the delta.

Apply the new `server/GS/PlayerCheckerTail`, `tests/GsPlayerCheckerTail`, `tests/GsPlayerCheckerTailComposition` and this document directory to the fixed prerequisite repository at commit `4d4a1a3875102093d4f13109905bfe28da091342`. No original source or project is replaced. `DEPENDENCIES.json` pins 599 same-repository prerequisite files, including genuine production/project ownership, source-only old oracle inputs, and the original standard checker regression's authenticated source/segmented-transport closure. Missing or mismatched files fail without workspace fallback.

All generated output directories must be disjoint from the repository, source inputs and SDK. The scripts reject source/output overlap before making directories, copying files, invoking the SDK or writing logs. The script must reside in the declared repository. Use one SDK owner and a shared lock root; no other `dotnet` process may be running.

Example commands (replace the three absolute paths):

```sh
repo=/absolute/path/to/repository
sdk=/absolute/path/to/dotnet-8.0.425
work=/absolute/path/to/disjoint-output
mkdir -p "$work"
doc="$repo/docs/gs-player-checker-tail-20261014"
python3 "$doc/reproduce_source.py" --root "$repo" --out "$work/source"
python3 "$doc/reproduce.py" --root "$repo" --sdk "$sdk" --out "$work/standard" --lock-root "$work"
python3 "$doc/run_mutants.py" --root "$repo" --sdk "$sdk" --out "$work/mutants" --lock-root "$work"
python3 "$doc/run_shadow_mutant.py" --root "$repo" --sdk "$sdk" --out "$work/shadow" --lock-root "$work"
python3 "$doc/run_failclosed.py" --root "$repo" --sdk "$sdk" --out "$work/faults" --lock-root "$work" --healthy-actual "$work/standard/GsPlayerCheckerTail.actual.json"
python3 "$doc/verify_output_safety.py" --root "$repo" --sdk "$sdk" --out "$work/output-safety" --lock-root "$work" --healthy-actual "$work/standard/GsPlayerCheckerTail.actual.json"
```

`reproduce.py` performs actual standard `dotnet restore/build/run` on both new projects, not a Roslyn-only substitute. All NuGet sources are cleared, audit/workload resolution are disabled, compilation is serialized, and no third-party packages are allowed. It runs the 93 standalone cases, six real-composition cases/nine visits, five explicitly NEW managed guard probes, actual type/assembly ownership, then the unchanged old checker standard entry's 102 cases. The old entry takes the shared SDK lock after the new entry releases it; there is never a nested competing SDK invocation.

The new executables take exactly input path, actual-output path and frozen input SHA256. They never receive expected files. `compare_exact.py` first requires identical case order, then calls the unchanged frozen comparator. This additional wrapper closes the frozen comparator's top-level ID-order limitation; it does not change any expected value. Missing, empty, reordered, duplicate or changed actual data fails.

`reproduce_source.py` runs only source-derived Python projections, never original GS or new production. The frozen historical composition generator contains an absolute old source-root locator. The new wrapper keeps that file unchanged, verifies prerequisites, makes a separate output copy, substitutes that single locator with the verified same-repository oracle root, and records both hashes. All four generated input/expected files must be byte-identical to the independent freeze. Do not directly run historical generators in the frozen `independent` directory.

Mutation kills require actual compiled assemblies, successful harness completion, a full comparator mismatch and a designated-case mismatch. Infrastructure failures never count as kills. The additional shadow-link mutant changes the test adapter only and verifies that shared-link identity is behaviorally necessary. Fault testing uses verified copies of genuine formal fixture paths, restores their exact bytes, and performs a healthy rerun.

This is an isolated program-point fragment. No whole Player loop, outer reachability, timing/reset/disconnect policy, Host/NEW32/36, socket, client or wire-protocol bridge is reproduced.
