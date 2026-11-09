# Real effect dispatch entry writes on the held attribute owner

70f8ae performs five attribute writes before iterating any effect items, including an empty item list. For a non-null target it assigns127=argumentR8,128=stack10,129=argumentR9, then reads optional sourceNPC+0C through4d48bc (absent source produces0), assigns12A to that index, and finally12B=stack20. These are assignments through60abe0 mode0, not additive deltas. These attribute IDs skip all special60abe0 callback branches. The source index is not NPC UID+08 or template key+1380.

The new method writes the same held array as defense/reserve components and stops at70f9c1 before the item loop. It deliberately reads the source index after the first three writes; a callback failure leaves those writes in place and does not overwrite12A/12B. The existing held-record wrapper marks such a failed activation as faulted, preserving append andactive36 rather than retrying silently. Null-target early return belongs outside this non-null-owner method. Complete-array validation is explicit NEW safety.

Tests verify callback-visible write order, absent source, signed extremes, unaffected reserve values and partial failure. The held record test composes the real entry writes with a separately labelled reached-handler harness. The intervening item loop, per-effect special branches, attenuation-count updates, final refresh/notifications and Host registration remain unresolved; it is not full70f8ae execution or realNPC activation. No frozen runtime files are changed.

Validation:103 checks passed in3.01 seconds under unchanged120s/1024MiB/768MiB guard. No trigger.
