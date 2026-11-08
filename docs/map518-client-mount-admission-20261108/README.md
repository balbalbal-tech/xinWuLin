# Actual Main mount admission in isolated headless Godot

Based on `29dbd5041bdc007ae51d6c6349bbb3ba447c0805`. Map518 remains disabled and no normal launcher is changed.

The probe compiles all 47 current Main partial files, actual launch/input and shared contract code, plus the real source dependencies needed for their internal APIs. It deliberately does not make internal members public, remove Main branches, use reflection to change the old DLL's identity, or rerun the failed full Client build. The selected dependency subset is copied byte-for-byte into a fresh owned project and recorded by source hashes. Existing pinned Client/Shared binaries provide only remaining unchanged dependencies; the probe checks Main and Options are from the new probe assembly.

The actual Main object is never added to the scene tree, so its `_Ready`, UI construction, Connect and full world scene do not run. In headless Godot, the fixture supplies source configuration, explicit source-contract options and test state to the real private `Mount` method. It checks:

- a server list not admitting518 rejects before creating any scene candidate;
- even a falsely advertised518 cannot bypass the actual availability policy;
- a ready map1 with the explicit contract but missing captured navigation identity fails before loading assets, cleans its candidate, and never installs a world or sets ready.

Calling a real private method here tests its production checks; it is not a simulated successful login or mount. No positive map mount, real Main handshake, player movement or visual acceptance is claimed. The preceding actual Host authentication test remains separate. No display server or new listening protocol is used for graphics.

## Dependency preparation evidence

First focused compilation (88 files) found 10 inaccessible-type errors across 7 UI/World internal types, before engine startup. Expanding actual internal source selection to 98 files revealed 145 ordinary compile errors, concentrated in ActorView, GameConnection, MapLoader, Presentation and related internal APIs. Neither attempt hit the guard. Their full real partial implementations and their internal dependencies were added rather than changing visibility. The resulting subset is 255 source files, about 1.52 MB; the original guard is unchanged and any resource stop must end this attempt.

Tests and diagnostics are kept in the owned cloud stages. Source selection pins its count so a later integration change requires review. This is a focused client-source component, not complete Client project packaging. Shared Main/startup changes must still be reconciled with other unmerged routes.

A third ordinary compilation exposed a selector false positive: comment-only mentions of AdventureView in ActorOverheadHealthBar and AdventureMapProfiles had pulled in unrelated Adventure partials. The selector now ignores comment-only lines for dependency tokens, while retaining every Main partial and every real referenced implementation. The actual PresentationPolicy source is also included for its internal constants. This is source-selection correction, not removal of live code branches. The refined candidate is 193 files / 1,203,928 bytes; compilation remains the final check of completeness.

The 193-file build exposed missing ActorView partial implementations in the sparse SkillVisual directory. Materializing that directory and adding the complete six animation/data classes produced 231 files, but ordinary compilation still rejected 54 uses of internal presentation-profile APIs from the older dependency DLL. This attempt ended in 12.8 seconds, peak group RSS 749364 KiB / single 566488 KiB, no guard trigger and no engine startup. The next prepared subset contains the actual profile/curve/death-interaction types too: 253 files / 1,537,086 bytes. It is still an unverified candidate until the scoped build and engine probe pass.

## Final verified result

The 253-file intermediate compilation ended normally with two old/new curve/profile type mismatches (7.3 seconds, no guard). Adding actual UnarmedSourceData and YangyanPresentationProfile closed those references. Final selection is 255 source files / 1,544,132 bytes, including all 47 Main partials; every copied source hash was checked.

The final component built with zero warnings/errors and executed in real headless Godot 4.6.3 Mono. All 10 checks passed. The unchanged 60-second / 2048 MiB aggregate / 1024 MiB process guard and original exclusive runtime.lock were used. Total elapsed 10.29 seconds; peak aggregate RSS 789852 KiB, single process 625860 KiB. No guard trigger. No display access, complete Client build, full scene startup, positive mount, authentication, movement or screenshot was attempted by this probe.

Source pins and the exact result/guard metadata are adjacent. Failed intermediate builds remain diagnosed evidence, not successful tests. This commit changes only this isolated test and documentation; production availability and startup defaults are unchanged.

To reproduce, materialize client Business/UI/World/Networking/SkillVisual and shared source directories, then run prepare.py with a fresh stage. After coordinating the exclusive test window, run run.sh with that stage inside the existing guard and runtime.lock. Workspace XDG paths are process-local; no home permissions are changed.
