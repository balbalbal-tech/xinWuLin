# Basic actual176 feedback routing

## Bounded fix

`AdventureView.MobileBladeRootCombat.cs` previously omitted display11001 and11277 from the outer allowlist leading to `TumoDemoReceiptPresentation.ObserveConfirmedDamage`. The existing inner handler already supports both. Add only those two IDs; retain11017 and every existing route. Numbers, living hurt, networking, server damage, timing, all contracts and all assets stay unchanged.

Reachable definitions are exact GS1 empty-slot11001, GS2 real1005/11001 and GS6 real1010/11277. `BasicAttackPreflight` selects the confirmed equipment-backed definition; `MobileBladeRootCombatContract` accepts its exact shape. The networking witness plus actual176 still owns damage admission. Ordinary176 may arrive after193 and before195; the existing sequence/consumer already handles this boundary.

## Source and limits

`Unarmed/Source/unarmed-m1.json` records11001 and `PositiveHurtSound=yjpfqB`. `UnarmedSourceData.HurtSoundPath` and `StaffBasicPresentationProfile.DamageSoundPath` both name the existing `SkillVisual/SourceSingle/Source/yjpfqB.ogg`. The staff recovered source boundary records positive176 soundyjpfqB and silent194. OGG SHA256: `5c470ae5e2ee0d6e8d942ad6c1490c879c2eb7182c0961622c4155e7503b1985` (10453 bytes).

This is sound routing only, not restored unarmed/staff hit particles. The recovered `assets/source-spell-effects/manifest.json` records three null-Sprite shape layers in `sfx_ks_hit`; its geometry remains unresolved. No11017 effect is borrowed and no replacement visual is fabricated.11017's existing five-layer original hit remains independently gated.

The consumer still requires positive successful actual176, exact current root/owner/creation/ordinal and a current target. Zero and miss consume their ordinal without sound; duplicate/stale receipts cannot replay it. Matching cancellation and target retirement retain existing sound cleanup. A current lethal corpse may finish its confirmed sound without replaying living hurt or changing death.

## Reproducible focused regression

From checkout root:

    DOTNET_CLI_HOME=/tmp/jianxia-basic-hit-dotnet DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 python tests/MobileRootBasicHitFeedback/run.py --dotnet /path/to/dotnet

The test compiles the actual outer partial, verbatim production confirmed-damage and clear methods, real receipt sequence and real Shared definitions. Godot nodes/audio and the already-admitted network context are explicit doubles; the audio double reads the existing OGG header. It does not create a server event, run a Host, render native particles or establish audible playback.

Observed result:220 checks pass, including112 repeated sequence setup checks. Coverage includes GS1/2/3/6 routing, early176 after193,11017 impact retention, zero/miss, duplicates, lethal corpse handling and stale identity/scope/target guards. Baseline behavior separately passed211 gap-expectation checks, and the fixed expectation failed before the patch at `GS1_fixed_outer_to_existing_sound_route`.

To reproduce against a saved pre-fix view file without modifying it, add `--view-source /path/to/old/AdventureView.MobileBladeRootCombat.cs --expect-gap`. Dependencies are always built in the current checkout. Full client/native/live integration remains a separate acceptance step.
