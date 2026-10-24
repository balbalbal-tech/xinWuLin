# Complete GS NPC presentation authoring configuration

This is configuration-first work. It imports every physical data row from the complete original GS `settings/npcs.txt` inventory. It does not enable a runtime map or claim that the client resource closure is available.

## Coverage and identities

- 4,952 source data rows across 39 bounded presentation chunks. Each JSON chunk is below 200 KiB.
- 4,945 rows have a nonempty original template name; these represent 4,672 distinct nonempty names.
- 4,646 rows have a unique name/hash in this table. 299 rows have ambiguous duplicate names; seven rows have empty names. All are retained. No duplicate winner is guessed.
- Every row preserves the source inventory's `npcs:{tableSha256}:{physicalLine}:{rawRowSha256}` identifier, physical source line, raw-row SHA-256, exact GBK name bytes, recovered native name hash, original `NpcResType` and original weapon-resource cell.
- Physical source lines, native lookup hashes, model IDs, map IDs and runtime UIDs are different identities. This global table does not fabricate a source map membership. Placement/contact joins must retain their map-specific source revision, map ID and original origin evidence.

The source revision is `5988037fa7f800370581c30c23d3b12a37655a9c`; the exact table SHA-256 is `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`. The source inventory's frozen template-manifest SHA-256 is `833fa35eed84c60e64a18e008b9b45eefda2d7dfdcfd8d081db8d77ab9563708`. Its 39 logical source shard hashes are recorded in `manifest.json`. This output does not duplicate the original 54 gameplay columns or reparse source placements.

## Unknown model policy

All 4,952 global `sourceModelMapping` values remain null. The same explicit `NEW-generic-source-npc-placeholder-v1` display policy is recorded for all rows. It names the already evidenced `npc_10070` idle-only body as a NEW placeholder, not the original model, profession, NPC identity, combat capability or task/shop contact.

The fallback retains the exact scene/buffer/texture Git-blob pins and buffer length from evidence SHA-256 `36c5dfd01817a29569039b4d856c2a9cf36b24180a32ccaa6ecfb5d8679310fa`, descriptor `NEW-gs100-npc_10070-body-idle-v2`. This reuses evidence for the selected art only; it does not generalize that descriptor's original map/prototype association to all source NPCs. Existing explicit per-map SourceVisualCatalog bindings remain separate and unchanged.

`runtimeActivationSupported` is false. This catalog grants no roster membership, UID/generation, world lease, spawn, source contact, combat, task, shop or travel capability. Ambiguous/empty rows stay blocked for name-only lookup. The existing per-map template budgets are not widened. Runtime consumers still require an independently prepared map-specific source identity and verified resource closure before rendering.

## Loader and export contract

`SourceNpcPresentationConfiguration.LoadBundle` accepts the pinned manifest bytes plus a caller-owned read-only chunk reader. It validates exact chunk names/order, length/hash/budgets, strict case-sensitive JSON shapes, duplicate/case-alias rejection, complete physical source-line coverage, exact raw GBK/native-hash identity, null source mappings and the explicit fallback policy before publishing immutable rows. Its reader receives only logical `presentation-NNN.json` names; filesystem callers remain responsible for anchoring their root and rejecting unsafe links. Missing, mixed or partial chunks fail closed.

`Decode`/`Encode` provide a bounded full-document import/export for tooling. `FindSourceRow` uses the complete source-row identity. `FindHashCandidates` preserves every candidate; `RequireUniqueSourceName` refuses ambiguous/absent names. None is an authorization to interact with a source NPC.

The deterministic exporter is `tools/source-npc-presentation/export_configuration.py`. Its inputs are the source-monster lane's frozen logical `templates-NNN.json` shards and exact manifest pin, plus the exact fallback evidence and descriptor ID. If repository transport uses compressed source shards, first materialize their verified logical bytes with the source inventory tooling. The exporter verifies every shard, reconstructs each original GBK row and hash, and copies only presentation-related source cells. It writes `manifest.json` and the 39 bounded presentation chunks. Output contains no cloud absolute paths.

Current validation is compile plus schema/byte-integrity only, including all-row C# load and canonical import/export equality. No new functional regression matrix, GUI, listener, TCP Connect or user-computer work was performed for this batch.
