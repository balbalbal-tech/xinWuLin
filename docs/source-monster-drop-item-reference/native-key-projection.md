# Separate native lookup-key evidence projection

`SourceDropItemTuple.ProjectNativeLookupKey()` exposes original, truncated, and lookup tuples separately. It does not run a lookup, alter exact reference query results, choose a canonical row, admit an item or enable drops.

Authority is the byte-hashed `native-lookup.asm` / `evidence.json` in this directory (fixed GS commit 5988037fa7f800370581c30c23d3b12a37655a9c). At 0x78c5e3–0x78c5ec, Genre and Detail are stored as bytes. At 0x78c5ef–0x78c60d those bytes are tested: (2,14) or (1,6) reaches 0x78c60f, storing WORD 1. Otherwise 0x78c617–0x78c61a stores the low WORD of Particular. At 0x78c62c this key is sent to the native map lookup. Thus branch conditions use the already narrowed fields, not the original signed values. This arithmetic is defined for all int32 inputs; unchecked byte/ushort casts reproduce the stored bits.

Examples: 258/1/11 projects to 2/1/11 without a forced Particular. 258/270/-1 truncates to 2/14/65535 and projects to 2/14/1 with explicit `ForcedOneForTruncatedGenre2Detail14`. Negative values and int32 extremes retain their original signed tuple alongside the evidence view.

This is specifically the key-construction contract of function 0x78c5c2 in the traced selected-row item call chain, not a claim that all GS lookups or category-specific item paths use identical rules. Map population and duplicate precedence, category dispatch, ownership and item transactions remain unproven. No automatic normalized canonical join or first-match policy is added. Exact-source unmatched is not native-lookup failure.

Validation: actual Host bounded compilation with existing dependencies; configuration-independent pure projection checker covers the Cartesian product of 25 int32 edge values for each component (15,625 tuples), independently using masks and explicit expected reasons. No native executable or gameplay execution.
