# Held modifier maps, accumulating producer and factor rewrite

Implements cc2040/cc214e lookup/arithmetic over complete explicitly observed isolated maps, plus the no-notification branch of cc21ce. Types0/1/2 remain separate; invalid type or absent key returns the input unchanged. A match adds flat+4 to truncTowardZero(int32(value*int32(100+percent+8))/100), retaining int32 wrapping before division and on final addition. No wide multiplication substitute, floor division or nonnegative clamp.

The producer accepts the three original skill IDs, stops at first nonpositive ID, and accumulates each occurrence independently. Existing item0 becomes effect key, item4/item8 accumulate flat/percent, and itemC increments with int32 wrap. Null input returns false; invalid type with nonnull input returns true but changes no entries. Notification byte!=0 is rejected in NEW preflight rather than faking6527e6. Missing entries are initialized to four zero words, as proven by cc8900→cc9650→cc8e20 insertion→ccbaf6 copy. Existing entries retain their prior values. NEW managed dictionaries replace native map allocation; allocation exceptions and native tree-node ownership are not claimed equivalent. Deletion and count-driven removal remain outside this component.

`ApplyReachedDamageFactorModifier` connects this owned modifier data to the actual owned skill record+44, using type2 as proven for the first damage channel. Tests feed20 real695 Lua-generated records, perform the previous raw-factor write, then apply nonzero explicitly synthetic modifier observations and verify the in-place rewrite. Thus it is no longer merely an empty-map identity wrapper. This operation stops after5b5aca; M cap, probability and downstream damage remain unexecuted.

The complete observed-map constructor does not establish a live NPC+1928 binding or assert that an unknown map is empty. Tests deliberately label modifiers synthetic. Upstream skill/equipment/buff producers that populate real actor inputs remain unconnected. Existing frozen NpcFreshConstruction and701 maps are read-only and not reused as type2 emptiness evidence.

## Evidence and tests

Source checks verify complete FDEs and byte hashes for cc2040,cc214e,cc21ce,cc2b2e in the original derived ELF. New producer asm copies accompany this slice; lookup asm remains in docs/reverse/gs-ai/phase2/payload/evidence. Original GS never runs.

Arithmetic is checked against a separate BigInteger low32/sign/division oracle across729 edge combinations. Other tests cover type separation, duplicate IDs, first-nonpositive termination, invalid type, fresh-key zero initialization and real source records through nonzero modifier rewriting. Original120s/1024MiB total/768MiB process guard retained. Lua5.4 source-generation compatibility remains as documented in the earlier695 source batch. No Host, HP changes or complete receiver claim.
