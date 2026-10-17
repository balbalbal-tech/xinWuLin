# GS root1: finite unarmed source arithmetic

This independent batch defines the original GS root1 L1 data, Type0 arithmetic and missile74 clock decisions. It does not enable mobile input, create an innate skill ledger, persist damage, send187/176 or change a client. No original GS executable is loaded or run.

## Exact source and selected scope

`gs@5988037fa7f800370581c30c23d3b12a37655a9c/settings/skill/skills.txt` binds root1 `空手普通攻击` to `script/skill/普通攻击/普通攻击.lua`. The original script has only damage_life X100; omitted factor coefficients are zero, except probability D/X100. It also sets missile_damage_interval=-1. Root1 is DamageType0, UseAR1, UseRange96, weapon mask32768, one missile74, raw wait6, raw burst17/speed100, no child. Root2 is the separate glove attack. The actor's original acquisition/skill-list writer is not recovered here.

The selected mobile representation is11001, whose own `KongShouPuGong1.lua` L1 is X40. The future GS1→mobile11001 mapping is explicitly NEW and selects the GS X100 rule. The two scripts are not numerically equivalent. Mobile stages0/667/400 are presentation milliseconds; source missile visits are not converted to these times. Original burst17 is not called17ms or used as an inferred frame rate.

The original script is embedded as text in SOURCE_PINS and round-trips to its exact GBK hash. The existing original skills table remains the data dependency. Selected native byte slices are data-only evidence. Allocator/clock provenance reuses the already-recovered38 source evidence for6a7766,6a4a92,e236ae; the source clock module changes no scheduling here.

## Sampling and Type0 arithmetic

`BasicAttackKnownInputs` requires an explicit Known=true and a named finite no-special-state contract. Physical actor min/max, Hit/Dodge, external fixed/percentage defense, penetration and both series indices are supplied independently. They are not guessed from a mobile level, model or weapon icon. The independent Weapon factor input is retained but must be known0 for this unarmed-only module. No equipment-instance/live attribute dependency is added.

The existing `EquipmentAttackSource.SampleAttackAndWeapon` owns the actual5c372a pair logic. Equal actor endpoints skip the libc-rand-shaped input at5c383a; raw weapon equal endpoints similarly skip at5c3a03. In mode3 the actor directly uses midpoint, while an unequal raw weapon pair still draws before its result is overwritten; this batch admits mode0 only. The old training caller's eager random argument is not original evidence and is not reused.

With explicit b6/db/d8 all zero, mode0 still consumes two independent P0 probability LCG draws after the actor sample. Empty weapon means no subsequent raw weapon draw. Nonpositive actor min+max returns before both override draws. The source function accepts an external nonnegative rand-shaped supplier; it does not reproduce libc state, seed initialization or cross-system ordering.

The finite ordinary path is hit gate, actor sample/override probabilities, damage_life P100, then existing recovered `TrainingArithmetic.ResolveSettlement` Type0/X100. It keeps the external fixed-defense and external percentage-defense operations, series, critical P0, destiny and actual HP clipping. It never substitutes the Type1 Luohan defense helper. The selected hit/settlement branch excludes forced hits, special states, actor modifiers, callbacks and proxy ownership. Original miss feedback can have additional callbacks/probability consumption; those are outside this finite arithmetic result, so its returned seed is not advertised as full-GS global RNG parity. There is no HP/death mutation in this module.

NEW admission bounds require nonnegative actor endpoints≤1,000,000, known Weapon0, nonnegative Hit/Dodge/fixed defense≤1,000,000, percentages0..100, series0..6 and positive current HP. Existing checked arithmetic rejects narrower overflowing intermediate combinations. No unknown attribute is silently made zero.

## Missile clock decision only

At explicit NEW caster missile speed100 and life modifier0, source order2 with one missile and GenerateData0 allocates74 with delay5 and life11: wait6/factor1 then subtract1, original base life2+delay5+4. Width/height1 and stationary source74 are retained. One accepted managed Core visit advances one decision. Activation at relative frame5 cannot also collide; relative frame6 is the earliest possible collision probe. Life11 or the visit after a collision retires the missile.

A probe is not hit authority. The later Host must prove fresh source origin/rectangle, target identity/creation, current world position, legal target and single impact ownership. Original range96 may be projected through the existing NEW32 source-units/metre adapter, but no admission radius or collision placement is implemented here. Neither source-loop selection nor native missile visitation/network flush parity is claimed.

## Validation

On 2026-10-17 the exact integrated tree passed its first real Host-dependency build with **0 warnings / 0 errors** (1:50.30), then the focused executable naturally exited0 with **40 checks**. No production or fixture correction was needed. Checks cover exact original skill/script bytes, source factor vector, static native-byte hashes, separate mobileX40, unknown-input rejection, equal/unequal/zero actor sampling, both P0 draws, five-draw successful arithmetic, external Type0 defense/HP clipping, miss, and missile activation/collision/retirement boundaries.

Commands: `dotnet build tests/MobileBasicAttackSource/MobileBasicAttackSource.csproj --nologo -m:1 /p:UseSharedCompilation=false`, then its actual executable with the complete integrated root argument. Logs are `mobile-basic-attack-source-build-first.log` and `mobile-basic-attack-source-first.log` in the validation bundle. The actual 46-project dependency/source/resource input closure was locked before execution; all six candidate leaves were byte-identical to the integrated input.

This was a pure source/arithmetic fixture and real compilation, not a live world collision, TCP, Godot or visual test. The input native byte slices remained data; no original GS execution occurred.
