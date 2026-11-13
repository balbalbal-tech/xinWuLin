# NEW: exact destination-map IDs in portal filtering

The portal-list filter now recognizes `#25`, `地图:25` / `地图：25`, and case-insensitive `map:25`. These identify the **destination map**, not an entrance or NPC. The helper delegates to existing `WorldMapCatalog.Search`; malformed explicit prefixes return no matches, rather than falling back to a name substring. Existing unprefixed names and bare numeric substrings are unchanged. Duplicate entrance rows remain visible. This is a NEW extension of the former substring contract, not a retroactive bug claim.

Production changes: one helper branch and one explanatory tooltip. There is no new timer, request, movement, selection, cancellation or admission capability. The existing resource-fed `WorldMapPortalFilter/Program.cs` changes exactly one assertion from “no exact-id syntax introduced” to the new positive contract. That original resource-fed suite was not rerun.

## Observed verification, 2026-11-13

| Layer | Result | Boundary |
|---|---|---|
| Full Catalog + filter helpers, before/after | 25 + 25 cases; 12 changed cases; four stages exit 0 | Pure BCL, not walking or server permission |
| Real filter/draft partials and helpers, before/after | 17 flows / 50 snapshots each; only 33 snapshots and 66 VisibleKeys/Count fields differ; four stages exit 0 | UI controls/signals and BuildControlled are doubles, not full View or engine execution |
| Known Client with official API/generator | One csc exit 0; 1,534 source files + one compiler wrapper, 167 references; 2,480 generated files; 12 informational CS9258 diagnostics, no warnings/errors | Compile-only; no output DLL, Main, native or network execution |

The controlled flows cover both prefixes through zoom, fit, sorting, refresh and explicit clear; newer same-field/same-word writes; stale action/TextChanged callbacks; Close/reopen, selected-map/catalog/epoch changes and invalid control owners. Complete real partials execute, but the controlled rebuild sequence does not construct source prefabs or establish Godot event/lifetime behavior.

The API compile used fixed published base **db8584b2fc6b8f5dca9004b35c61d86536125c71** plus only these two production changes. This base includes Filter36, K33 and Life30; Cue14 is test/QA-only. Whole elapsed 37.546 s, csc 37.215 s. View BuildWindow/BuildDetail and RefreshPortalIntentNotice zero-argument generated bridges and the View ScriptPath were observed. This is not raw PDB source-binding or loaded-MVID evidence. No assertion is made that Main has a ScriptPath bridge.

The earlier 30 + 30 draft-retention fixture's strict-empty compiler-log failure remains unchanged in [its QA](world-map-portal-filter-draft-20261113.md). The new controlled fixture renamed its private spy backing field from `value` to `scrollVertical`, avoiding that informational diagnostic; its compiler logs are genuinely empty. It did not rerun or rewrite the historical failure.

## Reproduction and remaining checks

See [the recorded tests](../../tests/WorldMapPortalExactId.Checks/README.md). The public Python reader checks original logs, precise source bytes, expected matrices, the one-assertion migration and source-only wiring. The prepare-only portable recipe has not been executed; it generates commands, never starts processes. API diagnostics use a documented machine-path projection, with original byte count/hash retained. SDK, PE/PDB, assets and private coordination files are not included.

Visual layout, native widget events, real walk/teleport acceptance, missing resources and full application startup remain untested here. Filtering does not prove a blocked destination is usable.

## Later publication-base relationship

This candidate is prepared against later fixed base **3df8c26aaf66b467c7da7d78c3eea54b2af4ee6f**. The intervening All31 batch changes only tests/QA; the Journal batch changes only NewRecordedQuestJournalFilter.cs and NewRecordedQuestJournalView.cs in production. Neither changes these two Map files or the migrated original Program. This is a byte/tree relationship, not a new combined build or runtime result. The observed API compile remains the earlier db8584b2 candidate; it does not include the later Journal changes.
