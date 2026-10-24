# Source-wide item configuration, with explicit unavailable sources

Scope is the complete recursive `settings/item` inventory at GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`: 195 files, not merely the existing six-table evidence reader or the configured equipment directory.

- 193 files have exact original bytes verified against their Git blob identities. Of these, 179 are decoded into raw physical rows and 14 retain exact bytes as opaque configuration because text encoding is unsupported.
- Two files remain unavailable as exact bytes: `settings/item/item_use_add.ini` and `settings/item/pet_summon.txt`. Connector text conversion substituted characters, and the exact Git blob REST reads rejected non-UTF-8 content. No lossy reconstruction is presented as an original file. Both inventory entries explicitly carry unsupported status and no fabricated rows.
- Decoded configuration retains 94,395 physical rows including headers/blank rows. 38,339 rows have a numeric genre/detail/particular tuple under matching source headers. Neither number is a distinct-item, grantable-item or executable-item count; duplicates across files remain ambiguous rather than silently merged.

Every decoded row preserves its column positions, raw values, physical source line and original-byte row hash. Original table headers, full-file hash and Git blob remain attached to the table. Item descriptors expose typed source keys plus source path/line/file hash/row hash, never an allocated instance ID. Small/large icons, equipment/drop presentation and scripts retain source strings; resolved client assets are null until separately proved. Scripts are never evaluated. Unknown attributes are not translated into invented formulas, default zero stats or automatic capabilities.

## Actual consumer and existing parser reuse

`SourceItemCatalog.Shipping` still loads its existing trusted capability policy. It now binds the new `SourceItemConfiguration.Current` afterward, checking each legacy source row against the full configuration. `_grants`, `RequireGrant`, equipment checks and all issuance plans are unchanged. New configuration lookup `FindAll` keeps duplicate tuples; `RequireUnique` refuses missing/ambiguous keys and grants nothing.

The configuration-only CLI links the existing `GsFullItemCatalog` and `SourceItemCatalog` parsers without reimplementing their source formats. It cross-checks all 15,710 rows from the existing six-table reader and all 10,620 rows from the existing source-item policy tables against the new view. It retains the two existing SourceItems grant definitions. The separate configured equipment directory (87 definitions) and default test grant plan (28) are untouched and must not be conflated with those two source-task grants or with the 38,339 numeric source rows.

The two old parsers deliberately have different row-hash conventions: `GsFullItemCatalog` uses original row bytes; `SourceItemCatalog` uses decoded UTF-8 row text. The adapter compares each convention correctly without changing existing identity hashes. An initial schema-check run detected that difference and failed; it was corrected before freezing, not suppressed.

## Regeneration, limits and validation

`tools/item-configuration/export.py <inventory> <verified-source-directory> <new-output-directory>` requires each present file's byte length and exact Git blob. Missing sources remain explicit entries. The gzip contains no timestamp/name/comment, uses OS byte 255, and is deterministic with the pinned Python/zlib toolchain. Exact regeneration is checked separately. The 6,493,197-byte gzip is split into 32 ordered parts, each at most 200 KiB, with individually pinned hashes and an aggregate hash. A deployment-pinned manifest bounds count, order, names, per-part length and total length. The reader reconstructs only a bounded in-memory compressed stream, enforces an 8 MiB compressed bound and a 128 MiB expanded bound, and checks the trusted expanded SHA256 before indexing. Missing, reordered, changed or extra-length parts fail closed.

`tools/item-configuration/ItemConfiguration.csproj` builds the configuration-only CLI. Run it with the repository root and verified source directory. It only loads configuration and checks source identity; it never grants, equips, uses, drops or executes an item. The Host project embeds `all-source-items.v1.parts.json` as `SourceItems.FullConfiguration.Manifest` and each `chunks/part-NNN.bin` as `SourceItems.FullConfiguration.part-NNN`. No monolithic gzip is published.

This batch is configuration coverage with two explicit source-byte gaps and 14 opaque-encoding files, not a claim of complete original item semantics. Compilation, source integrity and schema checks only; no functional regression matrix, GUI, listener, deployment or original GS execution.
