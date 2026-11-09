# Original effect view notification

Restores 70f7a0 row selection and 64c4f2's actual seven-byte message calculation, composed with the previous post-loop runner. Both complete FDEs (380 bytes total) and the actual g_ViewStateSkillId relocation are pinned. Original GS is not executed.

70f7a0 reads a 164 by 6 WORD table live, compares its unsigned entry to the signed skill argument, queries 5d7250 separately per matching row, and stops only that row's inner search. Multiple rows may notify. Family 15/16 or signed remaining greater than 46656000 forces remaining=-1; equality does not. No seconds conversion is invented.

64c4f2 forms [4D, low16((mode<<15)+row), remainingDWORD] in little endian, then reads recipient+2FC and calls global130B20 with length7. The original does not reject a negative recipient here. Our callback receives these actual bytes. This is packet construction and callback invocation, NOT transport delivery or client acceptance.

The table symbol is BSS, not a verified static table of zeros. Constructor therefore requires an explicit complete observed owner. Runtime table loading, real NPC identity, 5d7250 and transport remain dependencies. Subsequent rows are read after callbacks, so a callback mutation to the owned table is visible; constructor clones external input. NEW bounds/null guards are preconditions, not original behavior. Callback exceptions retain earlier emissions; caller must not automatically replay.

Tests use synthetic table/family/NPC observations, and compose the actual notification code into EffectPostLoop. No frozen runtime files changed; no real Host integration or full build claimed.

Validation: unchanged 120s/1024MiB aggregate/768MiB process guard passed in 3.52 seconds; peak aggregate RSS 304320KiB, no trigger. See build.txt for checks.
