# Legacy CombatTest HUD: existing read-only range state

The current bound skill/level tooltip now reads the existing `CombatTestSkillRangeView`. It never requests a query, changes gates, retries, enables either endpoint flag, or drives movement/casting. No target-distance comparison or in-range/may-hit claim. Unavailable skill synchronization displays unconfirmed instead of reading the delegate. Unbound slots remain unchanged.

`ProcessCombatTestSkillUi` calls `ProcessCombatTestSkillRange` to synchronize owner/stream/rules scope and timeouts, then refreshes the HUD each active frame. Existing suspend refresh invalidates tooltip text; every read uses the current slot skill+level, so rebinding does not reuse previous results. Existing cache clears on scope changes. Query result display therefore is not limited to the set-slot event. These are static integration observations, not native input acceptance.

Range text explicitly labels NEW same-skill rule upper bound in map projection units, not original per-level distances. This is legacy BusinessMain CombatTest, not ConfiguredWorld PreparedStrike. Server remains default off; CostPoint untouched.

Verification: both official Godot 4.6.3 API narrow compilations succeeded: complete HUD + real range UI partial; and real range business adapter + cache. Outer GameUi/source prefab/connection facades are compile-only. One unused-field CS0414 is confined to the HUD facade. Diff invariants confirmed all Gate/TryCast/event/request/reply/owner logic unchanged; only HUD display insertion and server-range description changed. No new test-count claim, full-client/native/live validation not run.

Reproduce HUD compile only: `python qa/combat-range-hud-v1/run.py SDK_ROOT GODOTSHARP_DLL`. Uses already published combat-skill-record-v1 Global/SharedDtos fixtures and actual current book/HUD/range UI. New portable runner is syntax-checked, not executed as a portable repository run. For adapter compile see the existing combat-skill-range-v1 runner. Original local frozen-input runs, times and hashes are summarized in VERIFICATION.json.

## Approved refresh on later main

The two production changes retain their original read-only scope. The later HUD already contained keyboard dispatch, slot manager and learned-directory refresh. They are preserved byte-for-byte: the rebase adds only the original six tooltip lines to that current HUD, and leaves all Gate/TryCast/event/request/default switches untouched. The range adapter remains byte-identical to the originally reviewed candidate.

A new bounded compile on 2026-11-14T09:34:42Z covered the merged complete HUD plus current SkillBook/range UI with official Godot 4.6.3 and the published Shared API, and repeated the unchanged range adapter compile. Both exit 0, inputs unchanged, process groups empty; the HUD outer facade has one unused-field warning. Two no-op manager refresh declarations were added only to the compile facade for existing later code. This is not a complete Client, native UI, or live server run. Original verification is retained below the new result metadata.
