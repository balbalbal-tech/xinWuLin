# Incoming portal reference pages (NEW)

This is read-only paging of the catalog's **incoming connections to the selected map**, not a travel action or server-confirmed route. Each page contains at most four entries; original `Describe` and its 29 assertions are unchanged.

Recorded on 2026-11-13:
- Original 29 assertions and 16 complete pure JSON results passed.
- 33 complete controlled results passed. Six controls remain valid and inside the tree while queued for deletion; artificial button emissions were rejected without text/state changes.
- The fixed `4a58e6a3d03f4e07eba09ee023925611363aeff3` known Client graph plus only the three pagination sources compiled against the official Godot API/generator: 1536 Client/component sources + one wrapper, 167 references, 12 existing informational diagnostics, no warnings/errors, 2480 generated files.
- Both managed compiler logs and run stderr were empty. API stdout is nonempty; only its local source-root prefix is removed in the public projection. Original byte counts/hashes remain in RECORDED.json.
- No output Client DLL, native engine, full View lifecycle, real late signal, resource loading, pixel/layout, touch target or glyph validation was performed. The controlled host and UI objects are explicit doubles; the complete real IncomingPages partial, helper and catalog/window state run in them.

## Read the evidence
`python3 -B tests/WorldMapIncomingPages.Checks/validate_recorded.py` checks the immutable recorded package, not current production. Add `--repo .` to require the exact historical production/source bindings. Later source changes may intentionally fail that identity gate; this is not evidence of a C# behavior failure.

The original `tests/WorldMapIncomingPortals/check_binding.py` has a narrow current-source migration from Describe's direct label to AddIncomingPortalPages and its owner guards. The old Program/Describe contract remains unchanged; this migration is not a relaxed behavior test.

## Prepare a reproduction
With an already installed .NET SDK 8.0.428 / ref pack 8.0.34 matching TOOLCHAIN.json:
`python3 -B tests/WorldMapIncomingPages.Checks/prepare.py --sdk /path/to/dotnet --output /fresh/output --repo .`

This only writes RSP/runtimeconfig files and explicit commands. It does not execute or supervise processes. Use your own supervisor and capture both streams/exits. Run `compare.py pure LOG` and `compare.py controlled LOG` against the exact expected matrices. The portable recipe has **not been executed**. It reproduces the managed fixtures, not the historical full known-Client API compilation.

The API record is a compile-only result. Generated excerpts bind existing full View entry bridges/ScriptPath; they are not loaded-MVID, raw-PDB embedded-source, native scene or permission proof. No SDK, PE/PDB or private execution paths are shipped.
