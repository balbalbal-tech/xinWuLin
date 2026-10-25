# Original level-script inventory closure

This authoring-only snapshot joins cumulative batch 03 with disjoint inventories 04–24. `LITERAL-INVENTORY-CLOSURE.v1.json` pins every input artifact by SHA-256 and gives the exact row partition against the original source index. Earlier cumulative batch 01/02 are deliberately not summed again.

## Exact coverage

- Original master: 2895 rows.
- Indexed original script paths: 2420; exact bytes preserved for 2420.
- Materialized source-script rows: 2835; 2532 fully parsed rows / 27326 levels and 303 rows / 2659 unsupported levels.
- Outside materialized script rows: 41 are table-only source-present rows with no original LvlSetScript, 19 reference exact paths absent in bounded fixed-original-repository parent observations, and none remain blocked by byte transport. No-script rows and missing referenced paths are not interchangeable.

The earlier transport exception for row1675, `script/skill/外传新增/太一塔/荒火鎏金.lua`, was resolved in separate inventory24 using the exact authorized download URL returned by immediate parent-directory metadata. Original1260bytes/Git blob `5f80d4107ce592d98f59e60d298779a1199f0ebc` match exactly, including the invalid comment byte. No byte was guessed or repaired. Frozen inventory20 records the historical failed text transport; this closure includes the later verified recovery. The19 missing paths are not silently case-folded or rebound to similar names.

## Reproduce

For each generic inventory, use the `--verify-inventory` command and exact bundle SHA documented in its inventory document. Batch 03 uses its compatible legacy `--verify-batch03` command. The generic verifier independently authenticates source body identity, exact path/case, original master/index row IDs and levels before regenerating canonical data. Summing the disjoint rows identified by the pinned artifacts yields this closure; no script executes.

Source-present oversized integers are not missing configuration. Original bytes already preserve them; the separate opaque-token authoring mode preserves their exact decimal lexemes and byte spans without evaluating packed values or widening runtime numeric bounds. This closure intentionally retains existing computed-level unsupported classifications. Unknown grammar, formulas, targets and actions remain unsupported.

No runtime policy changed: existing 18 MP costs, 8 table-gas owners and six primary profile families remain bounded. No automatic grants, gameplay tests, listeners, native Lua/GS execution, default launch or full-client/Host playability claim is made. Source inventory completion is not runtime implementation completion.

## Published carrier formats

Cumulative batch03 and inventories04–13 retain their original plain JSON artifacts. Inventories14–24 use `.json.gz` carriers because the multi-megabyte plain transfer stalled before publication. The closure pins actual gzip artifact paths and carrier hashes plus the unchanged canonical payload hashes/lengths. For inventories14–23, every decoded payload was compared byte-for-byte with its reviewed plain candidate; all row/level counts and unsupported classifications are identical. Inventory24 is the separately verified new byte-recovery increment. Original frozen plain candidates are superseded, not silently overwritten or included in the published closure.

Generic verification regenerates the expected bounded carrier rather than decompressing supplied artifacts. Exact compressed bytes use the documented .NET8.0.21 Linuxx64 toolchain; cross-platform deflate identity is not claimed. See `GENERIC-GZIP-CARRIER.md`.

## Original repository path audit

`EXACT-LEVEL-SCRIPT-PATH-AUDIT.v1.json` records fresh fixed-commit parent-directory evidence, not merely derived-index absence. Eighteen exact filenames are absent from nine returned immediate-parent listings (22–194 entries); the remaining `script/skill/n其他` parent returns explicit404. Sanitized complete returned entry lists and all19 exact references are included. No case folding, filename alias, Unicode spelling substitution or guessed source binding was used. These are bounded exact-reference observations, not claims that equivalent functionality is absent everywhere in the repository. The41 no-LvlSetScript rows retain their master-table configuration and are table-only source-present, not missing configuration.
