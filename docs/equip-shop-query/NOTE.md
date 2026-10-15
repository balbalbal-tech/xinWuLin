# Original equip-shop read-only configuration query

The fixed original equip_shop.lua SHA25622bdd3cccf442975c54b964f19de52d6c42774f1ed6007342c076fbd814bb195 defines on_weekly_clear at905: ten Player SetTask writes to3356..3363,3383,3384. It is not shared global-state cleanup. Live task/mission/event dependencies are incomplete; this patch does not execute that function or treat no-Player SetTask returning normally as a successful weekly reset.

Instead, the existing fully constructed equip_shop root's actual get_equip_pos function201..205 is invoked through its retained function reference. Correct current/fallback dynamic module context and exact owner/path/name/reference identity are required. The native call restores stack, context, hook and remaining budget on normal/error return. No arbitrary function-execution API is exposed.

The source returns2 for numeric detail0..15, otherwise looks up the actual g_tItemDetail2EquipPos table40..65. Missing/nil stays nullable; a real returned0 (detail103) is preserved distinctly. The typed adapter admits signed32 integers or absent argument; it does not broaden to arbitrary Lua values. These GS detail IDs and original equipment positions are not Unity item classes or mobile preview-slot IDs. Current preview mapping is untouched.

Tests construct a fresh isolated owner from the complete verified original module graph and actual configuration caches. No running Host, existing account, save file or scheduler is used. Real table reads, missing keys, foreign-owner/wrong-function and retirement rejection are checked. Original resources remain referenced in their published paths without copying a second data catalog.

Validation: driver53999 completed naturally with exit0. Native build and Debug build succeeded with zero warnings/errors;20 actual checks passed with the complete root1/modules24 construction. Windows execution was not performed.
