# Qualified Creature health sample

Base main644584746cfbdb1c3129b54304d97f29cf3f294d; paired server/client upgrade of the two existing explicit ordinary profiles. Other profiles retain their previous85 gates.

Source event: Region6ce986 calls64a1ae before6ce992 NPC update, only on the existing shared odd cursor/ordinal and subject-eligibility gates. Broadcast suppresses133c==10; type6 budget1024 otherwise100;64844a→6d1478 checks each recipient and consumes the existing budget. No HP-changed predicate exists. Modifier64a6a0 alters relation bits atpacket+0d, not HP at+0b. Existing bounded current-region sampler is reused unchanged.

NEW cross-version payload adaptation: on that actual event, a current Ready/lease/known Creature receiver gets mobile85 I64 slots3+4 from one canonical snapshot under the Host gate. Absolute values are never inferred from the lossy PC ratio. The known filter is current Host safety, not a recovered original known set. This is periodic sample delivery, not Player-checker or dirty-cache recovery. Unknown gets82 as before; health mutation/revision does not send or advance a timer.85 does not infer IsDead; explicit creation field remains authoritative for that presentation. No84/UI/combat added.

The prior typed sample used*255 although original64a2f2..64a3d9 uses percent: max>10000 usesHP/(max/100), otherwiseHP*100/max, low8bits. Existing bounded health0<=HP<=max<=1e6 makes the low8bit truncation immaterial. Corrected locally with six boundary checks.

Changed production: BusinessServer.MobileBootstrap.cs, BusinessServer.cs, New_CanonicalCreatureState.cs. One focused console Debug compile/run covers both ordinary profiles and real TCP, qualified vs nonqualified cursors, no immediate mutation send, unchanged-value next sample, entry identity, leave/unready/reselect/83; no comprehensive regression or PDB campaign. The two old tests that expected no known-object85 have their single affected assertion updated to this explicit behavior; their full suites were not rerun in this lightweight pass.

## Check result

Debug build:0 warnings/errors. Focused real-TCP run:48 checks PASS across both ordinary profiles, process5267 exit0. Initial run stopped before feature execution because the sparse baseline omitted test resources;9 fixed projection/navigation/Lua fixture files were reused from the prior successful canonical-repeated validation tree, and the same compiled DLL passed without a source change. Current-main resource readback is separate from this functional check. No Godot rendering, full regression, mutation, or PDB campaign was run for this increment.
