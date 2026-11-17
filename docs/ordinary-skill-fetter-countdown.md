# Confirmed fetter countdown

The ordinary-skill target line now shows a countdown while the selected, living target has a confirmed server `state_fetter` deadline. It is a read-only projection: the client cannot apply, extend, or clear the status, and an expired local estimate waits for a newer server snapshot.

## Source and current rule

The pinned GS source at commit `5988037fa7f800370581c30c23d3b12a37655a9c` describes GS35 as a 25% chance to immobilize an enemy for 2 seconds (`docs/active-skill/gs35-source/skill35-contract.json`, `EffectDesc`, and the pinned source Lua manifest). The current NEW Host records `FetterCount`, `StateFlags`, and an absolute `FetterDeadlineMs`; its isolated whole-cast policy uses a 2000 ms deadline after a confirmed impact. The display uses only that Host deadline and `ServerTimeMs`, so it does not infer a proc or countdown from local effects.

The source description supports showing the meaning and nominal duration. The reconstructed Host's start point, persistence, overlap and expiry scheduler remain NEW policy; this UI does not claim original timing or movement behavior. No combat rule or default feature gate changes.

## Verification

`tests/ActiveSkillTargetStatusClock` checks snapshot refresh, replay stability, clock regression, owner/target identity changes, status removal and local display expiry. The client project builds with the display integrated; `client/QA/OrdinaryCombatUiChecks.cs` includes a selected-target label assertion, but this cloud has only the standard Godot 4.6.3 binary, which cannot load that C# QA scene. Godot UI runtime and in-game acceptance remain unverified.
