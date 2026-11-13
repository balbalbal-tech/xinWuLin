# SourceFonts unpublished-primary cleanup

This is a whole-source regression fixture, not a separate model of the proposed algorithm. Both processes compile the actual complete SourceFonts implementation with the complete existing AssetFile validator. Only Godot/FileAccess calls are replaced by deterministic managed doubles, using synthetic SFNT headers rather than original fonts.

## Observed result

On 2026-11-13, the five stages (official GodotSharp API compile, baseline compile/run, candidate compile/run) exited 0 in 4.012 seconds. Both managed processes completed the same 21 ordered observations. Baseline success means BASELINE_CLEANUP_GAP_OBSERVED, not that the old implementation cleans failed objects. Candidate success means CANDIDATE_MANAGED_CONTRACT_PASSED.

The candidate made one explicit Dispose attempt for each of nine ordinarily failing, unpublished objects, and one attempt in each of two deliberately failing-cleanup scenarios. Successful/cached objects and the borrowed fallback were not disposed. Both cleanup failure and diagnostic-storage failure preserve the original initialization exception. Retrying an unsuccessful primary creates a different object and never returns the failed one.

The unchanged path, byte-count and format guards precede construction. The constructor-throws observation means no completed managed-double object was returned to the caller. It does not demonstrate recovery of partially constructed native state.

## Read saved evidence

From the repository root:

    python3 -B tests/SourceFontsCleanup.Checks/verify_saved.py

The reader checks source hashes, every ordered label, all 15 per-object disposal records in each result, original log bytes and the compact execution projection. AssetFile is checked when present in the repository; a standalone copy can explicitly provide --asset-file. This only consumes saved results, not a new runtime execution.

## Prepare a new run, without executing it

Use an existing official .NET 8.0.428 SDK (reference pack/runtime 8.0.34) and Godot 4.6.3 Mono Debug GodotSharp.dll. The recipe checks their recorded host/compiler/reference identities and all six source inputs. It downloads nothing.

    python3 -B tests/SourceFontsCleanup.Checks/prepare.py --repo . --sdk /path/to/dotnet-8.0.428 --godotsharp /path/to/Api/Debug/GodotSharp.dll --check-only
    python3 -B tests/SourceFontsCleanup.Checks/prepare.py --repo . --sdk /path/to/dotnet-8.0.428 --godotsharp /path/to/Api/Debug/GodotSharp.dll --out /path/to/new-font-check-window

The second command creates three compiler response files, two runtime configurations and a command plan only. It never starts the SDK. Execute separately under bounded supervision: stage limits 45/30/15/30/15 seconds, whole 150 seconds, 8 MiB log cap per stage, replacement environment, isolated writable HOME/TMP, and explicit process-group reaping. The managed GC heap setting is 512 MiB, not an RSS quota. Run each executable in a fresh process; do not run OfficialApi.dll. Record new outputs and terminals rather than comparing new PE/PDB hashes across different paths.

## Limits

No native FontFile allocation, font decoding, Godot refcount, fallback rendering, Prefab/GetImage, K page, Main, or network behavior was executed. The native API artifact was only compiled. This change does not alter shared fallback ownership, cache eviction/threading, row cloning, or temporary native collection lifetime.
