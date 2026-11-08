# Direct original-file defense projection on the reached raw path

NpcTemplateRawTable executes the recovered f5a90c byte-scanning behavior over an owned original buffer. It retains consecutive tab cells, treats CRLF as one row boundary, does not append a phantom cell after a tab at EOF, and gives short rows empty entries within the maximum rectangular width. The existing f5afd8 integer-cell component consumes those entries. The ordered template loader skips the header and empty/overlong names, hashes original encoded bytes, keeps the first equal key, and uses the loader's cleared fallback projection.

The regression feeds the actual pinned npcs.original.txt directly, not a pre-parsed JSON record list. It independently compares all4945 eligible names and defense cells against the earlier raw-source extraction, then applies each held field through the reached9B restore and non-player refresh. Source-buffer mutation after construction checks owned lifetime. No NPC/Host registration or frozen code is changed.

Important actual-load boundary: f5a0d4(path,0,0) selects KTabFile but does not force conversion off. f76124 requires decode mode and exact strcmp path membership; it does not normalize separators or case. f75e4a obtains the policy from settings/xx_config.ini; a matching path can invoke f73a70 and replace the original buffer. That configuration has not been established for this source snapshot and conversion is not implemented here. The test explicitly supplies conversionRequired=false to exercise the reached raw branch; it does not establish that a live server selects it. Supplying true fails before any parse rather than silently treating converted input as raw.

The class is an executable finite parser/defense projection, not full f5a0d4 file/cache/recycle initialization or the full template record. Its16MiB input cap is a NEW safety bound. Allocation exceptions, native integer-overflow dimensions, transformed files, and liveNPC inputs are not claimed.

Sources: previous npc-template-default-cells-20261108 includes complete f5a90c, f5a8ac, reader, constructor and loader pins. Evidence branch commit771db0edc315224df6c98abdaa5e93535f20c274 documents exact path selection. Do not interpret initialized/successful loading as a proven conversion policy.

Validation:19518 checks passed in3.01 seconds under the unchanged120s/1024MiB/768MiB guard. Actual source indexing yields4953 rows and54 columns, with4672 retained defense keys. No Host or original GS executable was started.
