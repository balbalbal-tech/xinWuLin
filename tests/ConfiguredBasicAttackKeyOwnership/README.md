# NEW ordinary attack keyboard ownership

Candidate for the actual configured-world default Main's ordinary attack entry. Existing code only excludes LineEdit/TextEdit before consuming 1/keypad 1. This candidate gives any GUI focus and foreground modal/navigation menus ownership of those keys, like the existing T selection shortcut. Rejected keyboard events are not consumed and never invoke the attack collaborator. Fresh explicit presses after focus/menu dismissal remain available. There is no buffering or retry.

The button Pressed callback and final current-world/target/pose/health gate are unchanged. No change to attack packets, damage formulas, pending accounting, cooldowns, or character saves. Empty-selection guidance now describes the already-published T selection and 1 attack route.

Native test compiles the exact candidate HandleBasicAttackShortcut method extracted into ActualHandler.cs plus the actual proposed helper. Godot PushInput routes events through real GUI and _UnhandledInput. Button, ItemList and LineEdit are real nodes. Outer Main flags and AttackSelectedBasicTarget are explicit fixture spies. This is not full Main, operating-system keyboard, authenticated server or original-skill acceptance. T and Q are checked only for non-consumption by this attack handler.

Candidate.BasicAttack.cs.txt and basic-attack-key.patch are isolated; production has not been modified. New_ConfiguredBasicAttackShortcut.cs is intended for client/Business after review. Existing default BasicAttack baseline is pinned. Static review checks exact handler extraction and preservation of the final attack gate and button path.

Preparation allocation: 65,536 bytes before this README, under declared 256 KiB budget. Runtime uses the existing shared runtime.lock and run_bounded.py: 120 seconds; group/process RSS 1024/768 MiB; total target allocation 16 MiB; disk preflight 2,415,919,104 bytes, stop 2,281,701,376 bytes, retaining >2 GiB. First failure or limit is retained and reported, not retried as another target.
