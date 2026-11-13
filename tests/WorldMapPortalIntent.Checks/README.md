# World-map current portal intent

This NEW read-only row shows the current local portal target or that a portal operation is processing. It does not grant an action, claim walking/arrival or socket delivery, or prove server acknowledgement.

## Validate saved evidence
From the repository root:

    python3 -B tests/WorldMapPortalIntent.Checks/validate_recorded.py --repo .
    python3 -B tests/WorldMapPortalIntent.Checks/validate_recorded.py --self-test
    python3 -B tests/WorldMapPortalIntent.Checks/prepare.py --self-test

The source check is intentionally pinned. Later changes need a new binding, not relaxed checksums.

## Prepare a new pure managed check
Use an installed .NET 8.0.428 SDK and 8.0.34 reference/runtime pack:

    python3 -B tests/WorldMapPortalIntent.Checks/prepare.py --repo . --dotnet /path/to/dotnet --out /new/empty/output

This only writes an RSP, runtime configuration and two explicit argv lists. It never starts a process and has no --run option. Run those commands under your own timeout/process supervisor, capture their named logs, then compare the actual JSON:

    python3 -B tests/WorldMapPortalIntent.Checks/compare_output.py /new/empty/output/projection-run.stdout.log

The portable recipe has not been executed. Its pure configuration models were checked. It reproduces the helper/Catalog check, not the separate known-Client compile.

## Recorded evidence
- Pure helper: 30 rows passed with the complete production helper and existing Catalog/WindowState, not C# substitutes.
- Known Client: one compile passed for 1,532 Client/component sources plus GlobalUsings and the real Godot generator. No Client DLL, Main or native UI ran.
- Generated-bridge entries are verbatim line-range excerpts with original file identities, not complete generated files.
- Four pure logs and empty compiler stderr are original bytes. Compiler stdout is explicitly a path projection; original and published identities are recorded.
- No SDK, PE/PDB or private coordination files are included.

See docs/qa/world-map-portal-intent-20261113.md in the repository for limitations and manual UI checks.
