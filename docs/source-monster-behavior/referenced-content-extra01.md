# Additional exact referenced-content batch 01

This independently pinned bundle is consumed by the same `SourceMonsterReferencedContent.Load` / `Parse` API. Use `config/source-monster-references/referenced-content-extra01.v1.json` with SHA256 `c7bba7bc42352c95a20a05c66b7008cd65e18b884954a7e97ddc630893d0c388`. It supplements, not replaces, the initial two-file bundle. Select the explicit pinned bundle for a query; there is no implicit global merge or runtime loading.

At GS revision `5988037fa7f800370581c30c23d3b12a37655a9c`, eight exact direct references were recovered: drop tables 095, 003, 004, 005, 006 and 007, plus BossAISetting files 藏剑山庄外院总管50 and 藏剑山庄外院总管60. These are the next distinct populated original table references, not guessed paths. Original raw strings are preserved alongside exact repository paths.

The full pinned NPC table joins these eight files to 155 physical source-row/column edges. Repeated names and repeated references remain separate evidence edges, including reserved/placeholder rows. These are configuration-reference counts, not admitted actors or implemented behaviors. Full row keys and Git blobs are in `referenced-content-extra01-coverage.v1.json`; each file's original bytes, byte length, SHA256 and Git blob are in the bundle.

Both Chinese BossAI files were returned as transcoded text by the connector. GBK reconstruction was accepted only after matching the exact pinned original Git blobs (`377b440fc0ed4d1eed7bd973e994b4a6c80bd929` and `580f829451d3254fb8d990741b9022b2591e9d6a`). All eight files passed the real strict reader's byte/hash/blob/reference and lossless GBK checks. Text remains raw, preserving comments and duplicate INI keys/sections. No transitive include is loaded and no drop/AI/script semantics are inferred or executed.

Validation was configuration/schema-only using the already compiled production referenced-content parser. No runtime admission, models, coordinates, gameplay tests, listeners or original GS execution changed.
