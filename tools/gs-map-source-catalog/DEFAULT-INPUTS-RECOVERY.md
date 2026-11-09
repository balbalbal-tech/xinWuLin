# Default population compiler inputs

This is a deliberately limited recovery from published checkpoint 2dfd68d3f3bca035baff9d801ee1ea66f6d53f3a. The five input files are byte-exact Git blobs already required by the current tools/source-population-config/compile.py. The original source-manifest.json records provenance, not a claim that every original raw file or full catalog tool has been restored here.

Restored: effective-map-catalog.json, configured-dynamic-spawns.json.gz, all-dynamic-spawn-records.json.gz, source-npc-template-joins.json.gz and priority-fixed-npcs.json. Original GS revision: 5988037fa7f800370581c30c23d3b12a37655a9c.

The current unmodified compiler regenerated all 42 text shards and their manifest byte-for-byte identically to config/source-populations-v1. Manifest SHA256: 4bb777e83005f23b111945040520c7d5a61298d512fca49bf9c0b87e61cc0424. Coverage: 693 maps, 318 server1-selected candidates, 547 dynamic declarations, 461 records, 32933 candidate points, 399 template keys and 48 materialized priority fixed records. Existing 3814 reported records and 8692 unresolved regions remain distinct. Compiler activation count remains zero.

The missing-directory failure, rejected modified input and rejected symbolic-link input were tested through the real compiler. No pins, production scripts, runtime configuration, projection, actor admission or source contents were changed. This restores reproducible default configuration generation, not world activation or a map-opening capability.

Not restored: optional region-catalog.json.gz / --full-regions, the full raw GS archive, source-map-runtime-bindings raw definition witnesses, or the original catalog extraction tool suite. Do not infer those consumers work from this default-only recovery. Use existing production compiler validation; do not update its pins to fit other data.
