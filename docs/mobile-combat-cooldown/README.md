# Mobile practice confirmed cooldown

Base: `697cc168eebf0afb4b7370e830b850e8260ee589`.

## Actual gap and bounded repair

The current Host already sends `Combat.ServerTimeMs` and `CooldownUntilMs` in
the NEW practice state. Previously, `CanCastCombatPractice` ignored both. After
a cast finished but before its server cooldown expired, the original four HUD
buttons could be enabled and send another original187 request. The Host retained
its own cooldown check and rejected the premature request. The HUD also always
hid its original `$SpellCD` and cleared `$CDTime`.

The client now observes accepted, enabled, Saved state and anchors the received
`max(0, deadline - serverTime)` interval to its injected monotonic clock. Both
CanCast and the HUD use that one remaining-time projection. No fixed skill
duration is introduced and no server deadline is edited. Repeated identical
timing samples do not restart the clock; older samples cannot shorten the newer
deadline. A new deadline rebases the estimate. Same-deadline samples preserve
the observed maximum radial span, which is a NEW display estimate rather than
an assertion of the original full cooldown duration.

Unknown, unavailable or unsaved timing does not admit casting. The existing
pending-intent, skill capability, movement, current-scope, target creation and
target-death checks remain in force when the countdown reaches zero. The
server still makes the final cast decision. Scope retirement clears the timing
sample with the existing practice state.

This is the shared cooldown of the finite NEW mobile practice contract. Original
code evidence is in `SOURCE_PINS.json`: source198/199 updates the Hero's cooldown
manager and `SkillBigItemSlot` displays that state. This patch does not restore
original198/199, haste, charge storage or arbitrary per-skill cooldown behavior.
The separate nine-slot combat-test HUD was already deadline-gated and is unchanged.

## Focused consumer test

`tests/MobileCombatCooldownClient` compiles all production networking sources.
It uses a real loopback connection and original packet framing, a deliberately
admitted owner/scope fixture, original82/83 creature receivers and the actual
NEW Changed receiver. Its server timing samples are synthetic. It is not a
natural Host battle, Godot pointer test or visual acceptance.

For a baseline build, set `CombatPracticeSource` to the pinned unmodified
`MobileBootstrapClient.CombatPractice.cs`, then run with
`--expect-cooldown-baseline`. That fixture must actually emit187 while the
received server deadline is still in the future. Build normally and run without
arguments for the fixed checks: no premature/repeated187, deadline resampling,
duplicate/stale samples, valid post-deadline187, unchanged server deadline,
pending, death, same-GUID replacement, foreign/retired scope, unsaved samples,
reset and backward local clock. No HP, RNG or damage result is fabricated.

## Executed validation (2026-10-17 UTC)

The serial integration input included the released skill-choice base plus the
independently validated AI/walk layers. All eight cooldown candidate leaves were
SHA-256 checked against that input before the following first-attempt runs:

- Baseline consumer build with the unmodified practice source override: exit 0,
  0 warnings, 0 errors. The actual loopback run passed 3 reproduction checks,
  including receipt of original187 while the confirmed server deadline was future.
- Fixed production consumer build: exit 0, 0 warnings, 0 errors. The actual
  loopback run passed all 27 checks with natural exit 0.
- Full `client/Jianxia2.Client.csproj` Godot C# build: exit 0, 0 warnings,
  0 errors (1 minute 30.11 seconds).

The fixed checks cover the current shared practice cooldown through the real
receiver and request writer. The fixture exercises skills35/36; the unchanged
capability/MP/Gas checks for skills39/46 remain in the same production gate.
There was no natural Host battle, complete skill matrix, GUI pointer session
or pixel review in this focused validation.

The five retained logs are `skill-cooldown-baseline-build-first.log`,
`skill-cooldown-baseline-repro-first.log`, `skill-cooldown-fixed-build-first.log`,
`skill-cooldown-fixed-run-first.log` and `skill-cooldown-godot-build-first.log`
in the serial integration validation bundle. The original candidate stays
byte-frozen; this result section is the only post-validation documentation change.
