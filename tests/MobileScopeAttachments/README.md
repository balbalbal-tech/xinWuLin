# Source-map scope attachment regression

The production change is limited to `BusinessMain.MobileBootstrap.cs` and the new `BusinessMain.MobileScopeAttachments.cs`. Source-mode geometry may attach the existing authenticated remote-player scope and send the unchanged ready packet before a source NPC roster arrives. A later committed ordinary scope is attached before reconciliation. Identity, generation, map and retirement guards remain required. No source roster, NPC acceptance, wire format, server rule, asset mapping or combat capability is fabricated or enabled.

The original small harness passed 78 checks with .NET SDK 8.0.426, zero warnings and zero errors. It links the actual new production partial, the unchanged ordinary view implementation and map catalog. Two original method bodies are extracted from the pinned parent, with only the legacy callback name changed for comparison. Godot, connection, facade and adapter boundaries are explicit doubles. These checks are not TCP, rendering, account-map-flow or original GS execution evidence.

## Reproduce the relocated harness

Use Python 3 and a .NET 8 SDK. Supply a separate source checkout at parent `b761e6f320a68d0e44b9b3f3cc6c5291931d9bec`; only four existing parent leaves are needed, not copied into this commit. The extraction script verifies all four SHA256 values and the two extracted method hashes before compiling. Restore those baseline files as exact Git blob bytes (for example, create the separate checkout with core.autocrlf=false); newline-converted copies intentionally fail the source pins. The current project root must contain this candidate's two production files.

```
python3 tests/MobileScopeAttachments/run.py --dotnet /path/to/dotnet --project-root /path/to/current-checkout --baseline-root /path/to/b761-checkout --work-dir /path/to/new-empty-run-directory
```

The wrapper copies only the small harness into a new run directory, records the actual SDK version and input hashes, retains analyzers, clears package sources, and isolates HOME/CLI/NuGet state. It does not edit either source checkout or require a cloud-specific SDK path. Build output, test output and the extraction hashes remain in that run directory. A failed build is not counted as a test pass.

The relocated project paths, extraction CLI and runner differ from the original cloud layout. Their execution result is recorded separately; the original 78-check result must not be attributed to an unexecuted wrapper. At preparation time this new wrapper has not yet run.

A separate build of the restored Client project with these same two production files completed with zero warnings/errors. The large `assets/maps/textures` directory could not be enumerated completely, so this is not a claim that the entire repository's inputs were restored. No native Godot login/map-entry or complete visual acceptance is claimed here.
