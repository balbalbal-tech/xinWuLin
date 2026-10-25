# Additional exact referenced-content batch 02

Load `config/source-monster-references/referenced-content-extra02.v1.json` through `SourceMonsterReferencedContent` with SHA256 `13ccd5bbe1c727b32ac465ee971f491744de5d60d30382cd40f11edbe530da79`. It is an independent supplemental bundle, not an implicit global merge or automatic runtime resource.

This batch preserves the next 16 distinct original drop-table references not covered by the initial or batch01 bundles, joining 16 physical source-row/column edges. Files: npcdroprate008, 009, 010, 011, 012, 014, 015, 016, 017, 020, 023, 024, 025, 026, 028 and 032 (all original .ini paths under settings/droprate). Raw byte lengths, SHA256 and Git blob SHA1 are checked against GS revision `5988037fa7f800370581c30c23d3b12a37655a9c`. Full row keys and unchanged references are in `referenced-content-extra02-coverage.v1.json`.

All original bytes were recovered without transcoding and passed the actual strict referenced-content parser. The 699994-byte source NPC table pin and every exact referencing row were checked. Comments, blank lines and duplicate keys/sections are not normalized. No item/drop interpretation, AI, scripts, transitive include, model binding, placement or runtime admission is added. This was configuration/schema validation only, not gameplay regression.
