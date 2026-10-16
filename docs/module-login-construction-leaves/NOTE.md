# Construction-only login prerequisites

Fixed reconstruction preimages rechecked at 37d0545ce7541b2af105b86b93c2e1417895b399; the three modified production files are unchanged from 5e6d35e0d0f0e311f9ebc4323356073be71d3d35. Original GS commit and raw resource identities are in PINS.json. All original ELF work was static.

## Actual consumers

- `settings/static_script/vip_feedback_system/vfs_main.lua` includes `script/misc/huoyuedu/huoyuedu_npc.lua`; its line 11 constructs HYD_TITLE through `gf_GetPlayerSexName()`. The latter calls GetSex at globalfunctions.lua 549. E5876C resolves optional argument 1, or E3526A's actual active PlayerIndex. A nonpositive result pushes exactly one nil. The new closure borrows the existing explicitly owned initialization-without-Player context and preserves this branch. Positive Player access remains unsupported and fails; no sex is fabricated. Disposal invalidates the callback. This is not live Player GetSex support.
- `script/function/vip_card/config.lua` top-level needs `%m` and `%Y%m`. Both use the existing real local date callback snapshot; no callback ABI change. Existing supported formats remain unchanged.
- The exact verified combat_power_list.lua is 467133 bytes. The source buffer ceiling rises from 262144 to 524288, without truncation. This is NEW bounded capacity, not a recovered GS constant. VM memory and instruction budgets are unchanged.
- `script/online_activites/head/activity_normal_head.lua` lines 19–22 actually opens VnOnlineMain.ini. Previously the finite cache accepted only VnChangeMain.ini, causing the original error log branch. The same real KIniFile parser and shared reference counts now accept the second exact original resource. Unknown files remain rejected. No replacement parser or fabricated table is used.

## Validation status

Aggregate 1861: native/managed compile succeeded, all 308 actual composed reader requests succeeded; construction stopped at missing GetSex.
Aggregate 57605: GetSex focused checks passed and construction advanced to the original INI error branch.
Aggregate 61388: strict native compile and managed Debug 0 warnings/errors; GetSex and two original INI load/unload reference checks passed. The INI error branch disappeared. Actual login construction then stopped at GetEventCount in activity_normal_head.lua 921. No completed login target or handler execution is claimed.

Independent focused run 41823 completed naturally with exit 0 on 2026-10-16 UTC. GCC `-Wall -Wextra -Werror` emitted no diagnostics; managed Debug build had 0 warnings and 0 errors. All 15 checks passed, including actual Lua-to-KIniFile reads from the exact original table. The independent source closure uses the previously verified official realm baseline plus the published Include fix and only this batch's four production changes; no unpublished login catalog or its hundreds of resources is compiled.

Earlier 7689 was interrupted during approval review with no terminal result and is not counted as passing. Its original logs remain local. No production source changed between that attempt and passing 41823.

The focused fixture covers exact nil arity, positive-owner refusal, disposed-owner refusal, real clock/timezone month formats, original INI section values through the real Lua bridge, shared references, and finite source capacity. Windows runtime has not been executed; rebuild native components using the existing `--with-module-loader` workflow.
