# Original NPC defense cells, including blanks

The NPC loader calls f5a0d4(path,0,0). The KTabFile constructor installs the vtable identified by relocation 1e8c8e8; its address point plus slot50 points to f5afd8. The slot data resides in the second PT_LOAD (VA minus600000), not the executable segment's mapping.

f5afd8 calls f5b6f0 with zero-based row/column and a32-byte buffer. Bounds failure returns0; a zero-length cell writes NUL and returns-1. Only status1 goes to atoi. Other statuses write the caller-provided default. The NPC column3 call at5f7148 supplies0 and subsequently stores its low byte; it does not skip the row. Successful cells are truncated to31 bytes before atoi. A space-only cell is successful and parses as0, independently of the default.

The separately verified f5a394 -> f5a8ac -> f5a90c indexing chain retains intermediate empty tab cells and zero-initializes short-row missing cells. A final tab at EOF does not manufacture another indexed column. The component accepts an already indexed cell and bounds observation; it is not a replacement generic TSV tokenizer. Local source-check.json pins all nine complete functions and the actual integer-reader vtable slot.

New safety boundary: atoi results outside signed32 are rejected before insertion, rather than defining native overflow. No-digit strings produce0, not the fallback. Input names retain the prior byte-level hash and loader63-byte limit; equal keys retain the first payload.

The original pinned npcs.original.txt contributes4945 eligible names:3528 numeric defense fields,1414 zero-length fields and3 one-space fields. Tests replay these rows in source order into one held defense projection, then use each retained field in the existing reached ChangeDefendSeries restore and separately reached non-player refresh. Expected numeric values and keys are independently extracted by extract_cells.py. No private player data or credentials are included.

Validation:19516 checks passed in3.01 seconds under the unchanged120s/1024MiB total/768MiB process guard. The resulting projection has4672 keys,273 duplicate rows and3 conflicting later defense bytes.

This closes the omitted blank fields for this source file's defense projection. It does NOT load the other NPC template fields, create an original NPC, execute the intervening template-refresh lookup, calculate complete695 damage, or register a Host runtime entry. The held NPC attributes remain synthetic. Full parser/cache/file-loading behavior outside this verified source domain is not claimed.
