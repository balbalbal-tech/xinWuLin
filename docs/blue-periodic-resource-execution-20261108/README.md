# Reached periodic resource mutation

Implements original69ea1c from69f1db to69f338 with fourth argument0 (mutation). The supplied HP/mana costs are explicitly the already-processed stack locals, not raw Lua Z, a skill selector result or an invented default. The associated-object presence is the earlier captured lookup result. Prior result is carried through, never reset to success.

Positive HP cost reads signed currentHP. Insufficiency writesHP=1/mode0 and marks the local result0; sufficient HP writes negative cost/mode1. Then positive mana cost with a captured associated object reads current mana after the HP writer. Insufficiency writes0/mode0, otherwise subtracts in mode1. Failure does not skip the later write and does not roll back. Zero/negative costs do not read the corresponding resource. The required60abe0 writer retains responsibility for actual attribute semantics and side effects.

The return is ONLY the updated local status at69f338. Other scalar cost branches remain after this point, so it is not the final69ea1c return and must not directly drive action8. The every18tick caller, alternate skill lookup, cost calculation/B3/B4 conversion and later69c818 effect execution remain separate dependencies. Tests use explicit mutable attribute fixtures and prove order/partial mutation, not live NPC costs or Host integration. No frozen entry was modified.

Validation:11 checks,3.26seconds,exit0; unchanged120-second/1024MiB/768MiB guard did not trigger.
