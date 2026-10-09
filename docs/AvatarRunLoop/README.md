# Correct the synthetic Run hold tail

## Confirmed cause

The current `locomotion_run` was already configured Linear loop. A 12-second real Godot run confirmed its playback clock wrapped normally, while the skeleton held the same pose for ~0.35 seconds every cycle. Both source `k_walk_m1.anim` and `k_walk_w1.anim` are Legacy=1, WrapMode=2 and all authored transform curves end at 0.6333334s (frame19/30). Their generic AnimationClipSettings StopTime is 1s. The converter used that setting as a lower bound for every sampled curve and clamped the missing tail to the last value, creating a hold from approximately .633 to 1s that is not present in the authored curves.

The original jian2Code AnimationComponent EnterState uses looping playback for Run; PlayAnim sets wrapMode and uses clip.length. The source table mapping remains Run→k_walk. No different clip is substituted.

## Minimal correction

A converter optional duration override is used only for these exact, hash-verified Legacy Run clips. Export samples the full authored curve interval, without inventing an extended tail and without retiming the existing curve timestamps. A small floating-point frame-count tolerance avoids mistaking 19.000002 source frames for 20. The `--run-only` export leaves every other animation object, including the now-correct idle, unchanged. Original binary prefixes remain byte-identical; new Run samplers are appended. There is no gameplay/server/runtime ActorView change and no SpeedScale adjustment.

Reproduce from an fd2 baseline checkout:
1. Keep a copy of its client/assets/characters as the base assets.
2. Apply this overlay.
3. Run `python3 tools/avatar-locomotion/export_verified_states.py --run-only --base-assets BASE_ASSETS --output OUTPUT`.

## Actual multi-cycle verification

The QA scene uses actual ActorView, SourceModelLoader, AnimationPlayer and Skeleton3D, feeds received points at 100ms, and runs normally for 12 seconds at 60fps. It never manually seeks or advances AnimationPlayer. The analysis window is 1–11.8 seconds (648 frames per body).

- Before: both bodies had 219 frozen-foot transitions, maximum consecutive hold .35s. LoopMode was Linear and phase wrapped 11 times, so checking loop flags or phase alone would have missed the defect.
- After: both bodies had zero frozen-foot transitions, 17 phase wraps, positive foot travel in every second, and continuous AnimationPlayer playback.
- Real production TCP + rebuilt client/actual ActorView: 432 moving frames, zero stopped-position frames, zero idle frames, Stop settled at the authoritative endpoint.
- Assets: 123 bound channels, 20 samples per track, max input time .6333334; no unmatched tracks; all other animation objects and original binary prefixes unchanged.
- The headless client probe build had zero errors and one inherited NU1900 warning from the read-only NuGet vulnerability cache. No analyzer or audit was disabled.

Run `python3 analyze_loop.py before after` in this evidence directory to regenerate the multi-cycle metrics. This verifies real skeletal state, not rendered full-map pixels or WAN behavior. The user's 3.58s video was inspected internally as still frames; no new video was generated.

## Speed scope

The earlier server cadence correction restored the existing 4-unit/s policy from an observed ~3.165-unit/s dropped-tick result, about 26% faster than that defective baseline. This patch does not change it. Removing the synthetic hold restores a .6333334s cycle instead of a padded 1s cycle, so distance per cycle at speed4 becomes ~2.533 rather than4. This should be reviewed visually but is not proof of original foot-locking fidelity. Original animation rate `1 + field9 - prototype.speedWalk` still cannot be restored without the actual player prototype ID and field9 value; appearance1011/10212 does not identify those. No guessed multiplier is applied.
