# Int32 Line cohorts: remaining source rows

The signed-Int32 reader pilot contains IDs23/2361,11levels. These21 additional gzip shards contain287 different source IDs and2430levels, with no pilot or inter-shard duplicate. Combined:289 master rows,2441row-levels,261 unique script paths. Aliased master IDs explain the difference from2256 unique-script levels. All newly readable script paths are represented; no unsupported source is promoted.

Each shard preserves the original master sourceLine/rawRowSha256, script Git blob/SHA, maximum, baseline inventory identity and helper/index/table pins. Its parser is explicitly signed-int32-v2; historical million-v1 snapshots are untouched and reproducible. Source scripts are referenced, not copied. Inventory14..24 baseline pins refer to their actually published gzip artifacts; both compressed and canonical baseline SHA are recorded.

`materialize_shards.py` takes already pin-checked current reader output, the pilot, an output directory and historical inventories. It selects only wholly integer_domain-rejected historical rows that are now fully readable. Overlapping cumulative baseline rows are identity-checked and deduplicated. Output gzip uses deterministic mtime0, and the catalog records compressed/canonical hashes and sizes. Maximum compressed shard size is20,664bytes; total93,524bytes.

Every output row was rejoined to the original master raw line and its source maximum, and every record compared with the checked source-reader output already independently matched against pinned-AST double Line arithmetic. Zero identity mismatches, zero duplicate IDs. Shards do not overwrite or claim to refresh embedded aggregate coverage, and do not add runtime resources, learning/cast admission, native packed-value interpretations or Lua/gameplay execution. The178 remaining unsupported unique-script levels retain the reasons in the pilot validation receipt.

Publication is separated into four manifests; a prepared catalog is not evidence that all manifests have been published. No further Host compile is needed for these data-only artifacts; the parent owns integration/publication.
