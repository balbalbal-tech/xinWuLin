# Held-current bridge allocation regression

Test-only files. Do not place the two `*.TestOnly.cs` files in production WalkStep: its project glob compiles all `.cs` files. `run.py` injects them only into a new isolated copy.

Requirements: Python 3, .NET 8 SDK, the repository after the approved map and fixed-task adapter B publication (the reviewed 221-leaf core-with-fixed-tasks closure) with the reviewed optimized leaf applied, and all ordinary source/resource dependencies already present in that checkout. No original GS, listener, GUI, native game assets, saves or user computer are used by this differential. No performance instrumentation is included.

Run from any directory:

    python3 path/to/run.py /path/to/repository --output /tmp/bridge-review --dotnet /path/to/dotnet

The output directory must be outside the checkout and is validated before creation. `SOURCE_INPUTS.json` is a reviewed exact-path allowlist of 569 code/project/resource inputs, based on the successfully built dependency graph including property-selected GS modules. The runner does not enumerate the checkout or copy whole runtime, server-business, config or shared trees. It reads only listed regular files; it rejects symlinks in input/output paths, never copies bin/obj, credentials, saves or logs, and fails closed on missing inputs. Only two explicitly named server-business code/resource files and three config resources are included. No NuGet.Config or other credential-bearing local configuration is copied. Source copying does not itself protect against malicious MSBuild/source code: use a trusted checkout.

Builds use `-m:1` with shared compilation disabled. Logs, `copied-inputs.json` and the isolated copy are retained for inspection. Existing `NUGET_PACKAGES` is respected. The former broad-copy and `--prebuilt` paths have been removed.

The synthetic isolation test requires no build and uses non-secret sentinel content:

    python3 path/to/test_input_isolation.py /path/to/repository

It verifies runtime/saves, runtime/logs, server-business/private, .credentials and an unlisted LocalCredentials.cs are neither opened nor enumerated (Python audit hook) and never copied. It also checks symlink input rejection before reading the target, and rejection of an output inside the repository before mkdir.

Expected `differential.json`: status passed, 87,243 comparisons, 13 scenarios, 10,000 miss reads allocating 2,480,000 bytes in the old implementation and 0 in the new implementation (validated .NET SDK 8.0.415, Debug). The runner fails on a changed production SHA256, any comparison mismatch, count mismatch, or allocation mismatch. It compares success, complete returned record, exception type/message and callback order, including known/unknown/default-null, dynamic states, full/pop/wrapped physical queue, trigger and metric exceptions/null fallback, all represented offsets and integer extremes.

The oracle is the reviewed preimage with only `HeldCurrentBridge` renamed to `HeldCurrentBridgeOracle`; its type lives only in the test assembly. This is not an independent reimplementation of the old semantics. The differential does not establish whole-game FPS, full lifetime/ownership integration, actual collision behavior or end-to-end movement acceptance.

Existing maintenance and heartbeat suites remain separate and unmodified. They must not be reported as all green: Maintenance has 528 passing assertions; FiniteHeartbeat has 8 passing groups including 10,800 real accepted frames and one original Ownership fixture failure after Invalidate; WalkAuthority reaches 23 passing cases before its original missing `<Revision>k__BackingField` reflection target. Those same two failures were reproduced with the old DLL. This runner deliberately does not suppress or rewrite them.

Compatibility: this allowlist targets the approved map/B closure, not an earlier main revision. It explicitly includes CombatTestEquipmentDirectory.cs, SourceWorld/SourceFixedTextPreviewWire.cs and SourceFixedTaskAdapterContract.cs, as well as SourceWorld/SourceSingleMapPlayerContract.cs supplied by that closure. Missing inputs fail closed before output creation. No promise is made for earlier or materially changed source closures.
