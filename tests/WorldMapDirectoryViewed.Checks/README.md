# NEW viewed-map directory marker

The player's current map retains `●`. The row matching the displayed detail gains `[正在查看]`; overview shows no viewed-detail badge. This is a read-only viewing indicator, not arrival, a confirmed route or permission.

Recorded on 2026-11-13:
- Two controlled compiles/runs exited 0. Both complete 28-row JSON matrices matched; only 13 Rows.Text cells changed. Compiler streams and run stderr were empty.
- Six exact real View methods, complete Catalog/WindowState and WorldMapRouteButton, and the new formatting helper run inside explicit UI/rebuild/lifecycle doubles. Same/different map, B→C, hide/clear, zero results, rebuild, stale row, overview, Close/reopen, owner/catalog/scope and route filtering are covered.
- Fixed published `80cbb1f5f4d79bb29203e0c0b8a7c24015ae287d` plus only these two sources compiled against the official Godot API/generator: 1843 known files, 1537 Client/component C# sources + one wrapper, 167 references, 12 existing info, no warnings/errors, 2480 generated sources.
- The later publication base `24bd730a7c03a1e3bd8cf7e3c27404b26e698ad2` only adds an unrelated NPC Model text change and tests after 80cbb. This package does not claim that later whole graph was compiled.

Full View runtime, actual input dispatch, rendered size/wrapping, glyphs, native scene loading, Main, network and travel permission were not tested. Artificial EmitPressed is not proof of an actual delayed Godot signal. Context/reset counters are spies, not real bookmark effects.

## Read recorded evidence
`python3 -B tests/WorldMapDirectoryViewed.Checks/validate_recorded.py`
checks immutable records without requiring current production. Add `--repo .` for exact historical source identities and extracted-method correspondence. Future source changes can reject this identity check without implying a C# behavior failure.

The current incoming-portal source checker still passes both before/candidate. Its separate recorded reader's default passes; its optional exact-source gate rejects this changed View as expected. CurrentUi/DirectoryEnter native probes use row IDs, not exact directory label text, but their old stage builders are not a portable current native test. See LEGACY-COMPATIBILITY.json and tests/WorldMapCurrentUi/README.md. No old hash gate is weakened.

## Prepare, do not execute
With the installed SDK/ref versions matching TOOLCHAIN.json:
`python3 -B tests/WorldMapDirectoryViewed.Checks/prepare.py --sdk /path/to/sdk-root --output /fresh/output --repo .`
writes four argv lists, response files and runtimeconfigs only. It does not launch or supervise processes. Capture both streams and exits under your own supervisor, then compare the two run logs with compare.py. The portable recipe has not been executed and does not reproduce the full historical known-Client compilation.

No SDK, PE/PDB, 1843-file source graph, full generated inventory, private paths or internal execution runner is shipped. API stdout removes only the canonical source-root prefix; RECORDED.json retains original byte counts/hashes.
