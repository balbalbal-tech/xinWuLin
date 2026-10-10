# Saved test-combat results: GS35/36 original presentation

This batch connects the published pure visual-receipt consumer to the existing
original-animation/effect modules. Behavior authority is
`balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`.
The tested repository base is `xinWuLin@36afc86aabf24d750adaaa84e98f37a585cd7362`.

## Supported scope

- Exact male1011 caster: GS35 uses `skill_sl_3011_m1`; GS36 uses
  `skill_sl_3010_m1`, both through the existing 123-track source samplers.
- White rabbit10025: original mesh impact and source sound are bound and tested.
  GS35 uses `sfx_sl_skr3003_hit`, `$hit/0`, `lhq`; GS36 uses
  `sfx_sl_skr3010_hit`, `$hit/1`, `jyt`.
- The other four current test-map monsters were tested with GS35 and receive
  caster action only. No substitute target impact is fabricated. GS36 on the
  other four targets was not exercised by this fixture; no additional
  original-impact coverage is claimed. The GS35 impact whitelist is a NEW
  conservative client boundary, not a restriction inferred from the original
  GS35 implementation.
- Target10001 remains an existing code whitelist member but was not loaded or
  accepted in this fixture. Other player appearances and target profiles remain
  unbound.

The male1011/white-rabbit coverage above was verified headless using real native
models, source animation tracks, source mesh particles, sockets and audio calls.
It does not establish rendered-pixel parity, audible sound, original-map geometry,
real-Host visual acceptance or complete original gameplay. No graphics were
created as replacements. The finite 32-resource dependency closure is in
[the asset manifest](combat-test-visual-assets-20261010.json); this batch adds no
binary assets.

## Authority, timing and lifecycle

The controller calls `ObserveCombatTestVisualReply` only after its exact current
RPC/owner/map/revision/Saved gates, with the immutable captured action and
movement/authentication/map/view context. It calls canonical `ApplyCombatTest`
immediately afterward. Visual failures are caught at the view boundary and
cannot suppress the saved HP/snapshot application.

Only a complete fresh current-command event group can play. Initial reads,
polls, pagination/recovery, replayed results, late old views, target-generation
mismatches and unavailable displayed actors never queue historical effects for
later. The published pure receipt policy remains unchanged.

NEW instantaneous test results are not an original combat timeline. Source
animation/effect duration affects presentation only. No hit roll, damage, HP,
cooldown or retaliation action is calculated in the adapter. Existing sampler
endpoints of 0.4666667/0.6 seconds remain NEW bounded presentation behavior; their
values are not claimed to be original native animation duration. Original mesh
GoLifeTime of 1.5 seconds is retained.

A same-batch Hurt then Death plays before snapshot reconciliation so the new
original death transition is not overwritten by a terminal-pose seek. PlayerDeath
retires only the exact current caster sampler, retaining the confirmed target
impact. The subsequent canonical World observation owns player life. Exact-owner
checks prevent an old sampler from cancelling a newer cast or restoring idle
across an authoritative death. Full controller/view retirement cancels all
presentation; native target-root retirement also owns effect cleanup.

## Actual verification and preserved failures

A new clean Client/Shared producer compiled with zero warnings and errors.
`res://QA/CombatTestVisualProbe.tscn` then passed 59 newly executed checks. Both
Client/Shared PE/PDB embedded-source checks were repeated before and after
runtime; the loaded Client MVID matched the exact disk producer. The runner
rejected native/script/fixture errors, checked input identity, and closed with
kernel ECHILD and no live owned descendants.

The fixture uses complete synthetic Saved receipts, real1011 and all five actual
monster models, and production View/receipt/adapter methods on an empty coordinate
stage. It does not load or claim the original map. Assertions cover original
tracks and changed poses, both hit sockets/mesh effects, one sound per impact,
immediate HP, no historical/replay/stale-generation playback, cast-only unbound
targets, target death ordering, caster death, natural audio Finished and native
scene retirement.

Earlier failures are preserved. The first producer compiled, but its old
inter-stage wait failed before Godot launch. The first actual Godot run passed
28 checks then failed an aggregate lifetime assertion. In the successful
QA-only correction, the original GS35 audio wait budget remained 0.410727 seconds.
The scene timer returned at wall time 0.281430 seconds while the sole residual
node was still-playing audio. At the same wall-budget check, sampled at 0.419609
seconds, natural Finished had fired and the residual count was zero. GS36 also
finished naturally. These are actual frame-sampled observations, not hard
real-time bounds. No production duration was changed or sound forcibly stopped
to pass the natural-lifetime assertion.

Exact assertions, producer identities, scope flags and clock observations are in
[the sanitized validation record](combat-test-visual-validation-20261010.json).
Reproduction requires the existing Godot .NET 4.6.3/net8.0 project and its ordinary
build configuration, original asset closure, and a fresh explicit
`COMBAT_TEST_VISUAL_OUTPUT` directory. Rebuild the Client project, then run:

```sh
COMBAT_TEST_VISUAL_OUTPUT=/absolute/fresh/output \
  "$GODOT" --headless --audio-driver Dummy --path client \
  res://QA/CombatTestVisualProbe.tscn
```

The success marker is `COMBAT_TEST_VISUAL_PROBE_PASS 59`; a nonzero exit, fixture
failure, engine/script error or leaked native object is a failure regardless of
other markers. Any code change requires a new producer and fresh verification.

## Remaining UI wording work

This batch does not change `GameUi.CombatTestSkills.cs`. Its prior generic
“客户端攻击/特效尚未绑定” wording needs a separately composed and tested UI change.
Do not silently alter these accepted bytes or treat server metadata as proof of
client coverage. Suggested scope wording for that later change is:

> 35/36仅1011男角色适配原动作；白兔已实测原受击特效；其余四怪本批仅实测35动作，36未验。

That wording does not expand the headless verification boundary above.
