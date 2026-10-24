# Source-wide item configuration, with exact source bytes and explicit opaque encodings

Scope is the complete recursive `settings/item` inventory at GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`: 195 files, not merely the existing six-table evidence reader or the configured equipment directory.

- 195 files have exact original bytes verified against their Git blob identities. Of these, 180 are decoded into raw physical rows and 15 retain exact bytes as opaque configuration because text encoding is unsupported.
- Both formerly unavailable files now match their fixed Git blobs: `item_use_add.ini` retains 1,673 exact opaque bytes; `pet_summon.txt` retains 1,198 exact bytes and adds 30 physical rows, no numeric descriptors. No source-byte gaps remain; unsupported text is not decoded lossily.
- Decoded configuration retains 94,425 physical rows including headers/blank rows. 38,339 rows have a numeric genre/detail/particular tuple under matching source headers. Neither number is a distinct-item, grantable-item or executable-item count; duplicates across files remain ambiguous rather than silently merged.

Every decoded row preserves its column positions, raw values, physical source line and original-byte row hash. Original table headers, full-file hash and Git blob remain attached to the table. Item descriptors expose typed source keys plus source path/line/file hash/row hash, never an allocated instance ID. Small/large icons, equipment/drop presentation and scripts retain source strings; resolved client assets are null until separately proved. Scripts are never evaluated. Unknown attributes are not translated into invented formulas, default zero stats or automatic capabilities.

## Actual consumer and existing parser reuse

`SourceItemCatalog.Shipping` still loads its existing trusted capability policy. It now binds the new `SourceItemConfiguration.Current` afterward, checking each legacy source row against the full configuration. `_grants`, `RequireGrant`, equipment checks and all issuance plans are unchanged. New configuration lookup `FindAll` keeps duplicate tuples; `RequireUnique` refuses missing/ambiguous keys and grants nothing.

The configuration-only CLI links the existing `GsFullItemCatalog` and `SourceItemCatalog` parsers without reimplementing their source formats. It cross-checks all 15,710 rows from the existing six-table reader and all 10,620 rows from the existing source-item policy tables against the new view. It retains the two existing SourceItems grant definitions. The separate configured equipment directory (87 definitions) and default test grant plan (28) are untouched and must not be conflated with those two source-task grants or with the 38,339 numeric source rows.

The two old parsers deliberately have different row-hash conventions: `GsFullItemCatalog` uses original row bytes; `SourceItemCatalog` uses decoded UTF-8 row text. The adapter compares each convention correctly without changing existing identity hashes. An initial schema-check run detected that difference and failed; it was corrected before freezing, not suppressed.

## Regeneration, limits and validation

`tools/item-configuration/export.py <inventory> <verified-source-directory> <new-output-directory>` requires each present file's byte length and exact Git blob. Missing sources remain explicit entries. The gzip contains no timestamp/name/comment, uses OS byte 255, and is deterministic with the pinned Python/zlib toolchain. Exact regeneration is checked separately. The 6,496,233-byte gzip is split into 32 ordered parts, each at most 200 KiB, with individually pinned hashes and an aggregate hash. A deployment-pinned manifest bounds count, order, names, per-part length and total length. The reader reconstructs only a bounded in-memory compressed stream, enforces an 8 MiB compressed bound and a 128 MiB expanded bound, and checks the trusted expanded SHA256 before indexing. Missing, reordered, changed or extra-length parts fail closed.

`tools/item-configuration/ItemConfiguration.csproj` builds the configuration-only CLI. Run it with the repository root and verified source directory. It only loads configuration and checks source identity; it never grants, equips, uses, drops or executes an item. The Host project embeds `all-source-items.v1.parts.json` as `SourceItems.FullConfiguration.Manifest` and each `chunks/part-NNN.bin` as `SourceItems.FullConfiguration.part-NNN`. No monolithic gzip is published.

This batch is configuration coverage with zero source-byte gaps and 15 opaque-encoding files, not a claim of complete original item semantics. Compilation, source integrity and schema checks only; no functional regression matrix, GUI, listener, deployment or original GS execution.


## Recovery and verification scope

recover_uploads.py takes the pre-recovery repository root, exact witness directory and a new output directory. It authenticates the original manifest, all32 parts and compressed/raw pins, invokes the same exporter for the two witnesses, replaces only the exact missing identities and preserves the other193 table objects. The canonical32-part output uses the existing resource names; the reader changes only its two fixed hashes. Independent reproduction matched all33 resource leaves byte-for-byte; expanded bytes are50,469,371.

Fresh cloud validation at2026-10-24T20:30:23Z compiled the actual production reader with existing catalog sources and the configuration CLI, both with zero warnings/errors, and executed SourceItemConfiguration.Current against the new embedded resources. It passed strict schema validation at195 exact sources/180 decoded/15 opaque/0 unavailable/94,425 physical rows/38,339 numeric descriptors. This is a new narrow validation after workspace recovery; the CLI was compiled but not executed. The six-table/source-policy CLI comparisons described above, full cross-catalog coordinator and full Shared/Host build were not rerun against this repack. Gameplay and GUI testing remain deferred.
