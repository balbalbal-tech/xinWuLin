# Mobile 韦陀拳 client: explicit38 →11072

## Bounded capability and UI

`--mobile-combat-weituo true|false` / `MobileCombatWeituo` defaults off and depends
on the existing combat-practice profile, not Wenshu. Auth and resume request the
separate `CombatWeituo` capability; `CombatWeituoAccepted` must match. Shared DTOs
and Host admission belong to the matching server batch. False fields remain
omitted. The ordinary launcher only preserves strict JSON booleans; it does not
enable mobile behavior. The existing FieldCombat preset is unchanged.

The actual 野叟 lesson and confirmation use `LessonSkillId=38`; only a current,
saved, accepted learned `(38,1,1)` enables the fifth mobile skill. Real level2 and
learned35 prerequisites are enforced by the Host. The original MainWindow
`BaseSkill5` control is retained, with the existing original `UI_Skill:wei_tuo_quan`
icon. This fifth mobile placement is NEW and does not alter the four existing
slots or any saved medicine shortcut. The original prefab at pinned assets
commit `10997606fbcb870f23762487239e6a5fa9f7db72` contains `BaseSkill5`
(GameObject fileID1312836910133749; source line84059). Its recovered full prefab
SHA256 is `4041f656a7e2ddebf4ce15f2860f949f1eb9db0ee0fcc1650c998d12707709a4`.

The HUD and cast button use the existing received-server cooldown estimator.
Gas2 and learned ownership are read from confirmed state; no UI request grants
resources, learning, damage or a local fixed cooldown. Changing/deleting a target,
closing the lesson, leaving a scope and changing hero continue to invalidate the
existing owner/token/controller fences.

## Original wire and receipt-only presentation

- One original187 requests **11072**, not GS38.
- Original188 must establish the matching nonzero serial/instance. One matching
  root195/L1 authorizes the chant. Duplicate roots and zero-instance195 fail closed.
  This explicit confirmation gate also covers the existing39 projectile family.
- A NEW transient Changed2435 `MissileImpacts` batch authorizes each following
  original176 by display11072, serial/instance, ordinal, result/damage/HP, and exact
  current target creation. It is consumed and removed from retained lesson state.
  Weituo accepts at most9 entries per missile batch, while the old39 limit stays29.
  The Host sends each missile separately; channel64 and1MiB limits are unchanged.
- The region may hit a current non-selected defender. Its own controller/creation
  is required. A same-creation target already projected dead in the same network
  pump may still receive its actual195/positive176 visuals. A dead caster,
  replaced target, retired scope or unconfirmed hit cannot start them.

`MobileWeituoVisuals` reuses the existing SHA-checked original11072 source:
`skill_sl_3008_m1` (123 tracks), `sfx_sl_skr3008_sf` Ready,
`sfx_sl_skr3008_hit` seven layers on original `$hit/0`, and `assets/audio/wtq.ogg`
(SHA256 `86d1c6e3f2330c602945e1a6d5775051b7638f6668fb70e4b89d571568417a18`).
Each actual positive176 owns an independent hit and sound node. Source animation
plays at the existing NEW1x serialized-stop policy; hash-based particle sampling,
single original sound selection and Master mixing remain presentation policies.
The unresolved Go alias is not replaced. No CombatTest166ms proxy, animation time,
Ready timeline or hit timeline can create a mobile impact.

Original GS38→182 formulas, script bindings and source pins are in
[the source record](mobile-weituo-source.md) and
[the ledger record](mobile-weituo-ledger.md). The live Host record describes the
finite NEW practice resources/cooldown, original three missile allocations,
collision-time authorization and persistence; this client does not run GS combat.

## Focused checks and limits

Candidate-stage PowerShell checks on2026-10-17 executed the exact production
functions and strict config-reader AST: **25 checks, natural exit0**, no game/SDK.
They cover defaultoff, dependency, distinct Wenshu/Weituo flags, both argument
consumers, strict JSON boolean rejection/preservation and explicit override.

`tests/MobileCombatWeituoClient` links the actual production networking consumer,
uses real loopback framing for outgoing187, and extracts the exact Business UI
learned predicate without rewriting it. Incoming protocol samples and admitted
owner/scope are a controlled fixture. It covers negotiation, learned/Gas gates,
188/195 confirmation, dead-target same-pump receipt, region target/ordinal fences,
9-entry cap, terminal queue, replay and target replacement. This fixture is not
an actual Host battle, all99 medicine use, resource rendering or visual acceptance.

On2026-10-17 the combined live integration was compiled and run serially:

- Production networking + extracted actual UI ownership predicate: build
  **0 warnings /0 errors**; **40 checks, natural exit0**. This checks receiver
  outputs and the learned predicate, not actual button clicks or scene rendering.
- The same production launcher function/AST checks in the combined tree:
  **25 checks, natural exit0**.
- Full Godot C# project: **0 warnings /0 errors, natural exit0**,1m34.01s.
- The matching Host author's real TCP run passed **118 checks**, including
  actual187/188, one195/11072, actual176 and cold saved learning. See the live
  Host record for its bounded world test; do not conflate it with this fixture.

The first client fixture compiled cleanly, then exited134 because its second
NPC82 incorrectly reused the primary NPC heading. Existing canonical-direction
admission rejected it. Only the test was corrected to read each real definition's
exact cardinal heading; the second build/run passed. The first failure log is
retained. All16 client/launcher production leaves stayed byte-identical throughout
these tests. No original asset playback, screenshot or visual acceptance is claimed.
