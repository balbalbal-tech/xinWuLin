# Reached zero-coefficient factor write, before modifier

This extends the existing owned skill record table with the first real receiver-side intermediate write. The input records are the unchanged actual695 Lua-generated strings from the previous batch. Execution starts explicitly at5b581c, AFTER the source attribute reads and possible proxy-owner resolution. Those reads and their actor provenance are not implemented by this API.

In the admitted domain every coefficient at+14..34 is zero, including M. The multiplication and sum sequence through5b5a45 therefore converts the record's signed int32 Z at+38 exactly through double arithmetic and writes it to the same record+44. The owner is mutable execution data, not an immutable Lua-output cache. All other bytes remain unchanged, including +40 and the input factors.

This operation stops at5b5a48. In the original code, cc214e is then called unconditionally and overwrites+44; later M handling and probability evaluation remain unexecuted. The returned value is labelled RawFactorAt44 and the returned boundary explicitly says incomplete damage. It is never sent to HP or treated as a completed receiver result. No actor/skill binding, empty modifier assumption or frozen runtime entry is fabricated.

NEW safety preflight admits only physical levels0..20, existing channel0 records with count0..20, and all nine zero coefficient words. A nonzero coefficient rejects before writes. The function is not proof of a live skill695 identity or of reaching the original address; callers still require those prerequisites. The previous source harness uses installed Lua5.4 with explicit getn/floor compatibility, not the original GS Lua runtime. This batch consumes its pinned generated output; it does not erase that version distinction.

## Verification

The complete5b5670 FDE1932bytes was freshly matched against the provenance-pinned original derived ELF. `source-check.json` records its hash and bounds; existing full assembly is docs/reverse/gs-ai/phase2/payload/evidence/5b5670.asm. No GS execution.

The focused test builds all20 actual source records, writes each held+44, checks every unrelated byte, rejects each of nine nonzero coefficient positions without mutation, and checks signed-int32 edge Z values. Original120s/1024MiB total/768MiB process guard is retained. No Host or Client build, modifier, damage, or production receiver execution.
