# Complete exact-path NPC reference pass and pinned index

Call `SourceMonsterReferencedContent.LoadIndex(absoluteIndexPath, expectedSha256)` for `config/source-monster-references/referenced-content-index.v1.json`, pinned to SHA256 `751b45eee5d4a10c1c442fe0d3c3b18f6797ba6ce8b5a00c5a17d1f4ab90936d`. It explicitly loads 20 independently pinned bundles in the same directory and returns the existing read-only query surface. `BundleSha256` is the index identity for an index-loaded set. There is no directory search, implicit fallback or runtime startup change.

Index parsing checks exact keys, revision, original file count, unique safe basename entries, per-bundle size/SHA256 and strict bundle contents. Duplicate raw references across bundles fail even if bytes happen to match; no winner is chosen. Limits are 64 KiB index, 64 bundles, 4096 distinct files, 16 MiB aggregate encoded and decoded bytes, plus existing 1 MiB bundle / 128 KiB source-file limits. The expected index hash is checked before reading any child bundle; malformed pins are rejected before filesystem access. The production portable no-follow regular-file reader is used.

## Exact final coverage

GS revision `5988037fa7f800370581c30c23d3b12a37655a9c`; full NPC source table SHA256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`.

All 4952 physical template rows and all 14856 cells in columns 37 / 46 / 52 were inspected without trimming or normalizing them. There are 600 distinct path-shaped references:

- Drop files: 451 distinct paths; 383 verified files covering 728 edges; 68 exact-path 404 observations covering 157 edges.
- BossAISetting: 73 distinct paths; 59 verified files covering 59 edges; 14 exact-path 404 observations covering 16 edges.
- Behavior-tree scripts: 76 distinct paths; none recovered; all exact file queries returned 404, covering 102 edges.

Total: 442 verified files (474359 original bytes), 787 verified physical row/column edges; 158 unavailable exact paths, 275 unavailable edges. Seven additional nonempty cells are opaque, not paths: four literal spaces in the drop column, two numeric BossAISetting cells and one behavior-tree description cell. They are preserved literally, not coerced into filenames or silently treated as empty.

`referenced-content-summary.v1.json` carries final counts and those opaque cells. `referenced-content-gaps.v1.json` records each missing exact path and physical row/hash/column edges. A 404 observation does not prove absence from every package or other source. The failed transport read of npcdropratexb024 was separately retried and recovered with its exact original Git blob; it is not counted as a source gap.

The initial source-only result states remain `NotReferenced`, `ContentNotInBundle` and `VerifiedContentUnsupportedExecution`. Verified content does not imply executable drop rules or AI/scripts. No transitive references, Lua, original GS, model mappings, source coordinates, actor admission, HP, respawn or gameplay behavior are changed.

## Validation scope

All bundles passed the actual strict referenced-content parser. The index-loaded aggregate passed configuration/schema validation using the exact production portable-reader method and imports plus the production index/bundle readers. Isolated .NET 8 compile: zero warnings/errors. No full Host build, gameplay regression, listener, actor/world creation or GS binary was run; unrelated native-hash signatures were compile-only substitutes and were never invoked.
