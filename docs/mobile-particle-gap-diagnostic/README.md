# Bounded original-particle gap diagnostics

## Actual gap

The existing46 `HitDiagnostic` and41 `go_shape19_unbound` values were only volatile visual properties. They did not include the exact resource name, did not match the prefixes displayed by `BusinessMain.MobileCombatRetaliation`, and could be overwritten by a later stage/197. They therefore did not provide a clear diagnostic in the client log for a player reporting missing effects.

This adds a log warning only when the actual renderer reaches an already-admitted41/11075 cast or46/11046 positive-damage impact. The exact missing particles are:

-41, actual195 Go: `sfx_sl_skr3014`.
-46, actual positive176 Hit: `sfx_sl_skr2001_hit`.

The warning includes root/display skill IDs, phase, resource and the reason: “Shape19 Sprite未绑定，原null发射语义未恢复”. This does not claim that an original file is corrupt or that its native result would be empty emission. It makes the known reconstruction gap visible; it does not restore these particle effects.

## Bounds and independence

One process-shared two-bit reporter permits at most one warning for each exact resource. There is no per-frame call, dynamic-key cache or reset on character/map changes. Replays still fail the existing renderer event gates before reporting. The46 call follows its exact humanoid-target check; owner and remote AdventureView callers already require positive176. The41 call follows its current actual195/caster gate. The diagnostic sink is contained and cannot prevent the subsequent animation/audio path. Server damage, actor/receipt identity, action and sound behavior are unchanged. All other FX produce no new warning.

## Finite validation

The focused executable links the production reporter and checks exact content, independent keys, repeat/concurrent suppression, unsupported IDs and a throwing log sink. Three additional checks inspect the actual source hook positions/count; those are static wiring checks, not renderer or server tests. Compile the production Godot client once. No resources, GUI, six-skill matrix or server battle are needed for this diagnostic-only patch.

Actual first-pass results: focused build and production Godot C# build both completed with 0 warnings and 0 errors. The focused executable completed 16 checks with natural exit 0: 13 execute the production reporter and 3 explicitly inspect source wiring. All 3 processes exited naturally with 0; no source or fixture revision was needed. The 6 payload leaves and recorded 5-project/946-input closure matched before and after.

This validates bounded diagnostic behavior and production compilation. It is not a GUI/audio test, a new server battle, or evidence that the missing particles have been restored.
