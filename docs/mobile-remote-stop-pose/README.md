# Remote35 original197 terminal presentation

## Confirmed gap and bounded repair

The admitted remote197 already ended its exact cast root, but its Position/Direction were discarded in favour of the193 start receipt. The renderer then fell back to old82 heading and an older smooth correction could continue moving it. The original `SpellExhibitionMgr.SpellStop` writes the remote controller's PositionReal/DirectionReal and calls `SmoothMoveComponent.Abort()`.

This patch changes only that admitted197 path. It retains the raw packet vectors in the read-only receipt. A current-entry/creation-bound registry seam stores a **presentation-only** position, applies the existing exact direction setter and aborts both represented Smooth modes (stop correction and path sync multiplier). Original real setters flatten Y. It does not write netPosition/netDirection, clear PathMove points/cursor/turn target, or change health/equipment. The next real path/correction frame,64 relocation or full82 takes over the presentation position normally. Old197, old creation, full82 reset, caster death/revive and scope retirement keep the existing strict admission gates.

The fixed-ref source differentiates `SmoothMove.Abort` from `PathMove.ClearStatus`; the former only selects Mode.None. This patch intentionally does not turn197 into49 or an invented full movement reset. Original remote35 audience/terminal scheduling remain the previously documented NEW finite adapter. Capacity remains two players / one known remote.

## Checked correct, left unchanged

- Player35 Chant uses `skill_sl_3011_m1` even while equipped; original `PlaySpellAnim` does not substitute a weapon attack and uses `hideWeapon:false`.
- The existing `EndLuohanAnimation` returns through the actual equipped locomotion selector: spear1006→q_stand2_m1, bow1008→g_stand2_m1, blade1001→d_stand2_m1, unarmed→k_stand2_m1. No weapon model or animation resource changed.
- Remote positive176 already invokes original impact/lhq sound; same-creation target death allows its confirmed effect tail. Source `HealthComponent.OnNetDamage` contains no universal hurt animation, so no unsupported flinch is added. Target171/83/82 lifetime is owned by the separate lifecycle work.

## Validation scope

The actual small baseline/fixed production-consumer fixture links the actual network facade, codecs, registry and render projection. It uses synthetic receipts and reflection to install admitted scopes; its loopback connection is not an actual Host battle. Cases cover discarded197 pose, old stop interpolation, preserved net transform and PathMove/turn, removed Sync multiplier, old root/creation/death/reset rejection, equipped view preservation, and subsequent movement ownership. Existing idle mapping is checked directly without a renderer.

Actual local results on the integrated tree:

- Baseline override build:0 warnings/0 errors. The production consumer reproduced the omission on its first run (4 checks including setup, natural exit0): matching197 closed the root but discarded the final pose and left the old49 Smooth correction active.
- Fixed production consumer build:0 warnings/0 errors. First run29 checks, natural exit0. This includes raw terminal vectors, Y flattening, unchanged network position/direction, stopped old Smooth, retained PathMove/turn/cursor, the next path frame at speed2 without the old1.5 Sync multiplier, current equipped spear, stale-root/creation/death/reset rejection and later64/49 takeover. Four direct existing idle-selector cases cover spear, bow, blade and unarmed; these are mapping checks, not rendered animation acceptance.
- Godot C# build:0 warnings/0 errors, natural exit0 (1:27.24). The first command used the nonexistent `client/Jianxia2.Godot.csproj` and exited1 with MSB1009; the retained second log uses the actual `client/Jianxia2.Client.csproj`. This was a command-path correction; production and fixture bytes were unchanged.
- All7 candidate leaves and1,058 locked source/dependency inputs retained exact SHA256 throughout this validation.

The earlier Remote29 actual two-client73 and consumer44 are separate prior evidence, not this patch's result. This batch did not rerun Host/TCP or claim GUI/animation/audio playback acceptance. No private owner combat or health state was changed. Publication remains paused; this is a locally validated candidate.
