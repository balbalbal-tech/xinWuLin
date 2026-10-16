# Borrowed original task-manager historical-login reads

This prerequisite runs the existing four loaded module VMs from the actual same-center NPC-talk/new-day dispatch. It does not create another Lua VM or independently activate a positive Player.

## Source and finite adaptation

Fixed GS source: `5988037fa7f800370581c30c23d3b12a37655a9c`.

- GetLastLoginTime registration `1E99BA0` → `E5E4CA`, current-player lookup `E3526A`: global PlayerIndex, actual Player, signed field +310, one Lua-number result. No player argument or default index1.
- Existing `isolate_task_mgr.lua` SHA256 `40f52377f506a642730bdc8ca74f7263274872c60559c8fbc3574f1191aa604e` already supplies `__event_on_player_new_day_check_tsk_mgr__` → `__check_and_clear__(0)` in lines108–134.
- The added pinned reader supplies original method definitions at lines135–147,254–259,267–279, plus `isolate_base.lua` lines71–73 (SHA256 `a2c273f336c2fc04ce6641aa91ff3473bfc8df4624cf3ab0feb6806f88478cb2`). No syntax rewrites or table reinitialization are performed.

The native module entry validates the actual registered watch and seven function identities. Temporary historical-login/open-time closures require the exact live token, module VM, phase3 and PlayerIndex. History reads the Host's genuine loaded Player+310 through its sender lease on every call. Unknown history is explicitly unsupported, rather than manufactured zero or current time. This rejection is a finite reconstruction safety boundary.

The outer same-center remaining-instruction pointer is shared, never reset per module. Protected return restores stack, prior hook/budget pointer and temporary getter globals. Original destination PlayerIndex/SubWorld copying is retained; PlayerId and Player script-menu storage are not written by this leaf. Managed exceptions return as status before native raises a Lua error; managed frames are never crossed by Lua longjmp.

## Actual branch boundary

Each callback first reads history H, current-module open time M, and baseHandler open time B. Open times are actual stored unsigned Unix seconds. Clear is considered only if M>B+43200 and H>0 and H<M, then, for this new-day callback, original task3123 bit2 is zero.

The fixed original online-time resource has all four active modules at1472381896; normal beginDate0 initialization preserves those values. Consequently the real current table takes the ordinary no-clear branch. The getter is still executed first: first-login Unknown fails even though the later time condition would be false. Values are queried from the actual owners, never hardcoded to select this branch.

If actual state reaches clear, the complete original body remains. oldSys clears tasks3465 then771 with access0; armory has no task container but its nonempty `纹饰` view name can require Msg2Player. GetName/logging and any other reached unsupported provider must fail explicitly. This batch does not claim those alternative clear branches are implemented.

## Verification

Aggregate driver2117 completed naturally with exit0: Debug0 warnings/errors and52 actual positive-NPC-prefix checks. These include the four real module history/open-time callbacks, first-login Unknown rejection, subsequent real persisted history, and continuation through the center task3123/KMis/real target-main prefix. Target main then stops at its explicit missing GetWorldPos provider; no complete dialogue success is claimed.

All four production leaf files were checked byte-for-byte against that aggregate's actual build-input manifest and source. The aggregate owns their real scope/Host/center consumers and combined fixture. Publish together with those dependencies, not as a standalone feature.
