# Wuying 42: temporary confirmed-impact cue

This change adds a small, optional client cue to the existing NEW three-impact Wuying adapter. It does not restore the original Go particles.

## Source boundary

The client profile `client/SkillVisual/Wuying/Source/wuying-three-m1.json` retains the original 11076 action and records three Unity damage-effect IDs with their 0/300/600 ms source delays. The separate original Go resources are `sfx_sl_skr3013_2sf` and `sfx_sl_skr3013_1sf`. The profile records their unresolved Shape19/null-sprite and missing-mesh state. There is no independent usable original impact particle in this checkout, so this implementation does not bind or imitate either resource.

## NEW cue behavior

`WuyingThreeImpactCue` is created only from `TumoDemoReceiptPresentation.ObserveConfirmedDamage`, after that adapter has accepted the matching current cast/target identity, the next impact ordinal, attack result 2, and positive damage. Animation time, 193/194/195, misses, zero damage, duplicates, stale scope or a fourth ordinal do not create a cue. It adds a short emissive torus pulse to the current target; each of the three accepted ordinals has a separate tint. The effect does not change server settlement, target health, or skill timing.

The setting `jianxia/presentation/wuying_three_temporary_hit_cue` defaults to `true` in `client/project.godot`; setting it to `false` disables only this temporary ring. The original action, server-confirmed damage number, target hurt action, and `wyjB` sound remain on their existing paths. Cast retirement, target replacement, or presentation cleanup retires active rings.

## Verification boundary

The headless .NET client build validates compilation. `WuyingThreePresentationProbe` adds cases for one ring per positive confirmed ordinal, duplicate suppression, miss/zero suppression, the disable setting, and cancellation cleanup. Runtime execution of this Godot probe requires Godot 4.6.3 Mono; the available cloud executable is the non-Mono build, so this run is still pending. This cue is explicitly NEW client feedback, not an original-GS or in-game visual acceptance claim.
