# Bounded ordinary Creature84 movement speed receiver

Original fixed jian2Code Unit.cs880–883 reads move speed as F32 slot9. GameSessionHandler978–990 receives84; ObjectProperty168–177 loads the fixed mask then ascending signed32 raw words. Creature has25 such slots, hence4 mask bytes. SmoothMove56–100 captures speed at217 start and applies its distance/.3 minimum. This receiver reuses the existing codec and stores raw bits without numeric integer conversion.

Only ordinary static/repeated profiles admit84, and only mask bit9 (or empty mask). Other slots and padding bits are rejected, not silently dropped. Finite nonnegative speed is a NEW controlled admission rule. Entire payload decode and validation precede a single cache update; unknown GUID is a complete-decode no-op (stricter parsing than original lookup skip). Entry/creation identity stays unchanged;82 refresh clears the overlay,83 removes it,43 preserves the old scope,44/EOF retire it. Existing217 keeps its captured speed; subsequent217 reads the new snapshot. Negative zero preserves its exact bits. There is no HP/death inference.

Original attribute notifications, ResetIcon and REFRESH_PK_MODE are outside this bounded receiver. No new server producer, GS integer-step to mobile F32 conversion, Hero movement change, or end-to-end engine behavior is claimed. Same-GUID stale wire updates remain indistinguishable.

Validation: single Debug networking console build, zero warnings/errors;23 synthetic TCP checks passed (both ordinary profiles, identity/rawbits, active and next217,82/83/unknown, invalid values/masks/trailing/truncated atomic rejection). Session2295 exited0 at2026-10-15T08:02:26Z, per-stage markers0. No Godot rebuild was needed because renderer files did not change. Test project SourceRoot is normalized to repository root for publication.

Depends on the preceding map8 facade d7a608ec2c0e9a053cf8a3659027e88323423d77e3abffda010f63e0b491feaa. Other two source preimages are the previously published217 registry/projection. Publish after the paired map8 feature.
