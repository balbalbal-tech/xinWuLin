# Source-only configured equipment batch

Base: 1ba866a6ba51dea43643485c78fa6fb3b33c2c0c. This batch admits two real GS weapon rows through one reusable `static-base-weapon-unmapped-v1` profile. It does not establish their Unity mappings, add a cosmetic alias, or implement a replacement model descriptor.

- `0/5/10003`, 水火棍, weapon.txt physical line 976: weight 50, required level 1, physical damage 18..36.
- `0/14/10002`, 匕首02, weapon.txt physical line 1070: weight 35, required level 1, physical damage 60..120.

The original file SHA256 is `6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e`. All thirty source cells, physical row locations, row hashes, complete file identity and source manifest identity are checked by the existing source verifier. Source damage fields are columns 9 and 10 (zero-based), weight 4, required level 14, genre/detail/particular 1/2/3. The same restrictions on unsupported series, set, sex/body/faction/route and script fields remain. The maximum 32 selected-entry budget remains; deployed configured equipment increases from three to five, not 15,710 usable items.

The general grant, ownership, bag/equipment movement, source-derived stats and durable receipt consumers are unchanged. There is no per-item C# branch. `ConfiguredItemRegistry.Appearance(key)` now returns null for a known admitted source-only item, but unknown item keys still throw. A known historical binding or existing explicit cosmetic alias cannot be hidden behind the unmapped profile. Existing three items and the explicitly NEW 侠少棍 cosmetic alias remain unchanged.

## Visual and gameplay boundary

Both new items deliberately have unknown historical visual mappings. A matching name or GS image/display string is not treated as proof of Unity identity. Existing client projection accepts their saved equipment snapshots with `Weapon=null`, records `unmapped_weapon`, preserves the actual equipped source type (5 or 14), and clears the previous handheld model. Existing actor code clears both attachments and selects unarmed presentation locomotion. This is a NEW temporary visual degradation, not a completed generic replacement-model feature or proof of original weapon actions.

Server `CombatTestItemPolicy.EquippedStats` derives weapon type from the actual equipped definition's Detail and damage from that definition's GS-derived fields. `CombatTestCombatService.Apply` checks `WeaponAllowed(skill.WeaponRequirement,equipped.WeaponType)` and uses the equipped physical interval in its existing NEW combat proxy. The historical ledger validates the same source weapon requirement. No client visual mapping, alias donor or null frame participates in these rules. The normal reconstruction's combat formula remains a NEW proxy, not full GS combat.

## Scope

No client production code, wire format, shared alias configuration, default loadout, old store migration, original executable, server listener, game process or deployment changes. Tests create fresh GUID-isolated stores. A separate future change is still needed for uniform explicit replacement display descriptors.

## Executed validation

On an isolated copied Host dependency closure plus the fixed-base changed leaves, .NET 8 Host build completed with zero warnings/errors. The C# source catalog suite passed 46 checks, production Policy suite 201, and real Service/BusinessStore suite 288. The latter verifies both new entries through durable grant/equip, cold open with exact source stats, durable unequip, second cold open; the source-only stick also passes actual skill 116 cast/replay and historical ledger validation, while the same instance unequipped is rejected by the weapon gate.

The actual client pure projection passed 64 checks. Its new tests verify both source tuples remain unmapped, a previously known model is replaced with null, equipped source type remains 5/14, and visual locomotion degrades to unarmed. The production Actor attachment method passed its existing 15-check harness, including clearing/reset, with fake Godot primitives: not a running engine or GUI acceptance. The pure projection project's pre-existing missing `ConfiguredWeaponAppearance.cs` compile dependency is repaired in this batch.

Default parallel MSBuild failed without diagnostics; serial build succeeded. An initial test edit targeted the wrong fixture's item selector and failed; it was corrected and the complete suite was rerun using a new GUID store. These are retained as test history, not hidden successes. No old store compatibility is claimed.

The existing explicit visual-alias suite also passed 32 checks after its direct `Appearance(...).UnityItem` test dereference was made nullable-safe. This is test-only compatibility with the intentional nullable registry API; the legacy alias policy and registry were not changed.
