# NEW isolated combat test profile

Policy: `NEW-isolated-unarmed-test-profile-v1`. Namespace identifier: `new-combat-test-v1`.

This independent module creates **fresh, synthetic test-character snapshots** and produces all 27 inputs for the separately published source-aligned calculator. It does not activate gameplay, open a storage directory, create a real account/character, load an old save, mutate HP/RNG, or attach to Host. These are intentionally NEW rules, not recovered original character stats.

## Why this small profile exists

The legacy All31 profile's fixed 25/27 rule lacks an authoritative source-derived attribute producer. Unknown original values must not become zero. This test profile instead owns a complete, explicit NEW value set and never imports an incomplete legacy record. It enables reproducible integration tests without mislabeling fixtures as the user's actual character.

The initial attack baseline of 25 keeps comparison with the current NEW rule understandable. Both attack endpoints remain equal. Damage is not randomly spread around 25. Level growth, target defense, hit/miss and an explicitly configured critical chance explain different outcomes.

## Explicit NEW rules

For test level L in 1..20:

- Physical minimum = maximum = 25 + 3 × (L - 1).
- Hit = 90 + 2 × (L - 1); dodge = 100 + (L - 1).
- Fixed defense = 5 + (L - 1); maximum/current initial HP = 100 + 10 × (L - 1).
- Hit bonus/reduction = 0. Coefficients A/B = 10/10; clamps = 5/95. These select the already-tested finite arithmetic but are an explicit selection of this NEW profile, not every original skill's configuration.
- Percentage defense and penetration = 0; both series indices = 0, selecting the tested neutral 100% cell.
- Critical chance contribution A = 5, other chance modifiers = 0. Critical damage contribution A = 40, others = 0; the recovered base bonus 10 makes a successful critical a 50% bonus, with integer truncation.
- Destiny bonus/reduction and all three caller corrections = 0.

These small monotonic integer rules keep level/defense effects inspectable. They are evaluation defaults, not a complete game-balance claim. Every value, including intentional zeros and selected coefficients, carries `NewTemporary` provenance and the versioned profile ID. Actor-derived evidence also identifies scenario, character and revision. The module never claims those values came from original tables, a live service, or the player's old inventory.

## Construction and proposal boundary

Only the factory creates `FreshTestCharacter`; there is no public arbitrary-attribute constructor, importer, JSON restore path, mutation/level-up API or old-save fallback. Factory inputs require nonempty scenario/character GUIDs and an admitted test level. This prevents accidental data-domain mixing. It is not authentication or protection against a caller capable of invoking the factory itself.

Attack proposals require two factory-created snapshots in the same scenario, distinct character IDs, and matching expected revisions. This version supports only fresh immutable revision-zero snapshots with full initial HP and a known empty weapon slot. There is no equipment, skill, effect or temporary-state input to silently ignore.

The proposal binds both IDs/revisions, full calculated input provenance and the arithmetic result. Rejected scope/revision requests expose no proposal. It is deterministic for a given seed, uses no external entropy and changes neither character nor RNG. Equal attack endpoints need no external attack draw. Miss still consumes the calculator's one proposed LCG draw; a hit consumes five. No owner commits those proposed draws here.

At level 1 against level 1, the normal hit is 25 - 5 = 20. An explicitly successful critical becomes 30. A level-2 attacker against the same target normally deals 28 - 5 = 23; level-1 against a level-2 defender normally deals 25 - 6 = 19. Miss deals zero. These are synthetic test examples, not observations from the user's running game.

## Safe integration gates and risks

- A future authenticated server owner must create/store snapshots under this profile and namespace, enforce identity/ownership and read them from its own registry. Public factory access and GUID equality are not server authority. Do not accept caller-supplied NEW labels as authorization.
- Persist into a separately selected new profile namespace with a distinct schema. There is currently no path resolver or file writer here. Never point a new namespace at an old directory, silently migrate/reset an old character, rewrite schema-14 hashes/folds, or reinterpret old 25/27 receipts and equipment.
- This version cannot handle previously damaged, leveled-up, equipped or saved characters. Do not use `CreateFreshTestCharacter` to refresh a real combatant or recover from a conflict; doing so would reset HP/revision. A durable lifecycle is a separate, unimplemented feature.
- A real attack must atomically bind both current snapshots, scene/target eligibility, cooldown/cost gates, command idempotency, policy version, probability state, HP/death state and rewards in one owner transaction. A proposal or revision-zero match alone does not do this. There is intentionally no partial `Apply` API.
- Protocols need explicit hit/miss outcomes. Do not relabel a zero-damage miss as damage or silently relax the old damage-only contract.
- Existing All31 rules, old characters/saves, equipment, receipts and RNG remain untouched and selectable. No runtime flag, launcher or Host reference is added by this module.

## Focused tests

From repository root with .NET 8:

```
dotnet build server-business/NewCombatProfile/tests/Tests.csproj
dotnet server-business/NewCombatProfile/tests/bin/Debug/net8.0/Tests.dll "$PWD" /tmp/new-combat-profile-result.json
```

The test executable pins the published calculator sources, checks factory/provenance/scope boundaries and explicit examples, then compares all 400 attacker/target level pairs across 16 deterministic seeds to independently expressed NEW rules. It records loaded test/profile/calculator DLL hashes and MVIDs. This is a finite synthetic suite, not original GS, full Host/Client, persistence, authenticated gameplay or device validation.
