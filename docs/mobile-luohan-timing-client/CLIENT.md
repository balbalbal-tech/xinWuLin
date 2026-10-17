# Luohan35 receipt-only original mobile stages

## Source and negotiated contract

Original mobile11069 is `spellStageTime=[0,166,300,0]`, Chant action `skill_sl_3011`, empty soundGo and animIdGo. Exact fixed original table/code pins are in `docs/mobile-fuhu-timing/SOURCE_PINS.json` and `docs/mobile-luohan-timing/SOURCE_PINS.json`; the checked shared module is `MobileLuohanTiming`.

NEW default-false `CombatLuohanTiming` / `CombatLuohanTimingAccepted` requires Practice only. It is independent of Fuhu and FuhuTiming. Constructor, Auth/Resume acceptance, exact `--mobile-combat-luohan-timing true|false`, both launcher argument consumers and strict JSON booleans are connected. Existing fixed menu presets do not automatically enable it.

193/194 ingress selects capability by the active pending root:35 uses LuohanTiming,46 uses FuhuTiming. Nonzero actual188 serial/instance, original13 stage fields, caster/current target creation/scope, skill11069/L1, Sub0/Flags0/Speed1, exact durations and order are required. Duplicates and wrong stages are rejected before emitting events. Old35 without the capability keeps its original published195-only adapter.

## Actual presentation events

-193/AnimationTime0 starts the existing original Luohan action. It has no castbar. The client never guesses an extra castbar from Channel166.
-194/166 is a real server receipt and plays no audio because original soundGo is empty.
-195/300 is another real server receipt and does not restart the action because original animIdGo is empty. No local166ms timer produces195.
- Actual176 continues to own damage and the existing positive-damage `lhq` impact/audio. The current NEW400/900ms damage adapter is unchanged;166ms grants no damage.

The NEW cancellation adapter observes a Saved authoritative empty PendingCastId while this root has received no176, including after195 but before the first impact. It emits one ChantCancelled and stops that action. A zero-damage176 still counts as a received impact, so normal completion cannot be mistaken for cancellation. Scope/caster-death retirement clears held state; another creation cannot inherit an old stage. Original197 interruption scheduling is not implemented.

The existing Luohan source animation and impact renderer are reused without new graphics or altered source timing. This does not restore the complete GS native scheduler or convert BurstTime27/BurstSpeed150 into the mobile clock.36/38/39/41 flows and the already-published46 timing behavior remain unchanged.

## Validation scope

Prepared focused executable compiles actual production Networking receivers and source modules. Incoming packets and admitted-world state are synthetic fixture inputs; outgoing187 uses real loopback framing. Coverage includes independent capability without Fuhu, exact stage order/identity, duplicate188,0ms no bar,166ms local elapsed not advancing authority, actual zero-damage176 terminal,195-before-first176 cancellation, old195 behavior and replacement retirement. It is distinct from the Host author's real TCP battle fixture and from rendering.

Integrated validation on2026-10-17:
- Actual production Networking consumer: first build0 warnings/0 errors, natural exit0 (4.55s);36 receiver/identity checks natural exit0. Incoming protocol samples remain synthetic; outgoing187 uses actual loopback framing.
- Actual merged production PowerShell functions:25 checks natural exit0. Independent Practice-only flag, strict booleans, both process argument arrays and legacy defaults were exercised.
- Godot C# production build: first0 warnings/0 errors, natural exit0 (1:32.72). Actual AdventureView action/cancellation routing compiles; no rendered screenshot or audio playback is claimed.
- Separate Host author's real TCP: first71 checks natural exit0. Actual193/194 immediately,166ms195 without damage,400ms90 damage then900ms54 damage/natural death, actual47 cancellation after195 but before400ms, and cold legacy195-only were verified. These live battle results are separate from the synthetic client36 fixture.

All13 client candidate inputs remained byte-identical during validation. No production or fixture repair was needed. Final delivery receipt records each inputSHA and all four client logSHAs/natural exit codes. The full integrated tree also contains the preceding independent EquipmentAttackSource8 leaves; those are not referenced by this client layer.
