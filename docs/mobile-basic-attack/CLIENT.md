# Innate unarmed BasicAttack client

## Contract

Default-off `CombatBasicAttack` / `CombatBasicAttackAccepted`, exact `--mobile-combat-basic-attack true|false`, constructor tail `enableCombatBasicAttack`. It depends on existing Practice/EquipmentCrossMap transport capabilities, not completion of a quest, level-up, teacher contact or learned35. Original six learned skills stay separate. An accepted BasicAttack state may coexist with `Learned=[]` and `Combat=null`.

The NEW finite mapping is original GS root1/X100 to original mobile display11001. Mobile Lua L1 X40 is documented in the source foundation and is not the selected server arithmetic. Only current male1011 and the validated `MobileEquipmentState.HasEquippedWeapon=false` inventory view are admitted. This view classifies all five old weapon types plus negotiated iron spear1006/bamboo bow1008; the sole admitted armor7595 does not count. Mobile storage0 maps weapons to slot10 and armor to slot2; those numbers must not be confused with GS internal equipment indices. Unknown/busy equipment fails closed; appearance models cannot establish an empty weapon slot.

First pointer click selects the live creature. A second click on exactly the same current owner, scope, entry, creation and death identity attempts one original187. This is a NEW single-request adaptation informed by the original `m_bAttack2Die` selection intent. The complete original automatic loop is not restored, no approach or automatic retry is queued, and no slot0 shortcut is written. Actual pending and server state fence all further requests.

## Server receipts and occupancy

Only matching successful188 with nonzero serial/instance authorizes this root. The actual193(0),194(667),195(400) have exact13-field validation and strict individual stage order.193 starts original123-track `act_k1_m1`, keeping the1.0666667-second source tail;194 plays original `quan`;195 has empty Go animation and never replays the action. Zero-duration193 creates no castbar.

GS root1 damage and mobile display timing are separate. After188 and193, one current Changed.MissileImpacts item for display11001 authorizes exactly one matching actual176, including zero damage.176 may precede195. Only a positive actual176 plays original `yjpfqB`; no local elapsed clock emits a stage, damage or audio. Target death keeps already accepted same-creation events; a new creation, scope or dead caster cannot inherit them.

`BasicAttack.CooldownUntilMs=0` preserves the original no-cooldown fact. `OccupiedUntilMs` is an explicitly NEW server1067ms minimum one-action occupancy; source terminal must also complete. A client countdown is display-only. Only a fresh authoritative Available=true/Status=ready and no shared pending permits another request. Ordinary six skills and Basic are mutually exclusive. A pre188 old empty snapshot cannot release the request; accepted terminal requires NextCastSequence to advance. Matching Basic-only188(Error1,Instance0) consumes a rejection and waits for fresh state; the server system notice gives the detailed reason.

An accepted empty-pending terminal before any176 emits the existing NEW ChantCancelled adapter. Zero-damage176 counts as received and normal terminal does not become cancellation. No original197 scheduler is claimed.

## Evidence boundary

Candidate prepared from the exact `integration/mobile-unarmed-presentation` afterimage. Original input pins accompany this document, and animation/audio proof remains in `docs/mobile-unarmed-presentation/SOURCE_PINS.json`.

The combined production Networking facade passed53 focused checks. Outgoing187 uses real loopback framing; incoming protocol samples and the admitted-owner setup are synthetic. The exact production click commit method is extracted without edits and tested with renderer/picker/transport doubles. Coverage includes first-click selection, one second-click request, stale creation/scope/death, single pending, L1 with no learned35, unknown equipment, all five old weapons, spear1006/bow1008, armor7595, exact188/193/194/195, server-authorized early zero176, rejection, terminal cancellation and retirement. This is not a rendered Godot input test.

The incrementally updated source/presentation fixture passed39 checks, including all123 animation tracks, the original1.0666667-second tail, original audio byte hashes and early176 ordering. These are parser/receipt-sequence checks, not visual or audible acceptance. The standalone real Host TCP test separately passed65 checks; see `docs/mobile-basic-attack-live/HOST.md` for the actual source frame, cancellation, equipment, cold-session and legacy-peer results.

The actual merged production PowerShell functions passed25 checks: default false, Practice dependency, strict JSON booleans, exact paired client/server flags, saved/explicit precedence and distinct old Wenshu flags. The previously released SourceLoop branch and all existing fixed presets/saves remain intact; this live batch adds no default-on profile.

Consumer and presentation projects compiled with0 warnings and0 errors. The first consumer compilation failed with CS0136 in the test fixture because a foreach variable shadowed a later impact variable. Only that test variable was renamed; the failed log is retained, and the second build and run passed. Production client inputs were unchanged during verification.

The combined Godot C# production project compiled successfully with0 warnings and0 errors (natural exit0,1:33.09). No original model rendering, clickable-scene video or audible playback acceptance is claimed.
