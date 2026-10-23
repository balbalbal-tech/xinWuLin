# NEW independent display fallback for unknown weapon mappings

Base: 0a078c221de032ae8fbe600d7e5f70e1a5c3fb33. This change is presentation only. It does not add original GS-to-Unity mappings, per-tuple aliases, item capabilities, server damage, skill eligibility, protocol fields or store fields.

The original source lookup remains null for source-only water/fire stick 0/5/10003 and dagger 0/14/10002. The existing frame Weapon stays null. A separate FallbackDisplay descriptor may now render an explicitly NEW temporary model, selected by actual source WeaponType 5 or 14 rather than item name or tuple. The generic fallback covers those two configured types, not arbitrary classes. Mapped original and existing explicit alias identities always win; even an invalid name for a known tuple cannot turn that tuple into a fallback.

## Independent model and animation policies

`config/combat-test/equipment-display-fallbacks.v1.json` has an explicit null sourceVisualMapping and NEW authority. Its display profiles reference existing registered model resources as evidence only:

- Source type 5: existing resource evidence 1009, model 4226, wea_stick_4, right-hand socket, body 1.
- Source type 14: evidence 1015, model 4542, wea_sword_23, two independent hand attachments, body 1.

These are not Unity IDs assigned to the unknown source items. No fake CombatTestWeaponAppearance is made and no alias registry entry is added. The shared loader rejects duplicate/unknown/missing fields, non-null original mapping, wrong source hash, invalid resources, duplicate types, incomplete motion/body bindings and excess input. It uses one immutable assembly resource, with a digest of the consumed bytes, not a disk hot-reload or fallback defaults.

A separate NEW motion-policy list selects presentation third-class 6/15 by actual source weapon type and supported body. It checks a separately specified known action-evidence registration and existing idle/run/walk source clips. It never calculates class from detail+1, model, hand type, or the model evidence ID. This is temporary type-based presentation policy, not a claim that unknown tuples' original actions have been recovered. Server equipment Detail, GS-derived stats, weapon requirements and historical cast validation do not read these descriptors.

## Failure and lifecycle behavior

Known-to-fallback, stick-to-dagger and fallback-to-none retire old attachments. Each dagger hand gets a distinct model instance. Duplicate valid snapshots retain only live correctly parented attachments. Wrong source type, unregistered/forged descriptor, bad source socket, resource load failure and partial second-hand failure clear the temporary models and explicitly diagnose/reject; no alternative model is tried. Explicit mapped load failures never enter this fallback path.

Body 2 is not supported for these temporary profiles. Switching to it clears prior male attachments, reports fallback_body_unsupported, and uses existing unarmed presentation rather than placing male equipment/actions on the female avatar. This does not unequip the server item or affect its numerical/skill rules. Other unsupported weapon types remain unmapped with no substitute. The UI explicitly labels unknown original appearance and NEW temporary display.

## Validation boundary

Executed on an isolated cloud copy of exact fixed-base client/shared/config C# and project inputs, plus this candidate:

- Actual Godot.NET.Sdk 4.6.3 client Release compilation: zero warnings and errors.
- Production pure equipment projection/configuration: 92 checks.
- Production Actor attachment consumer with fake engine primitives: 33 checks. This verifies control flow, clearing, two-hand ownership, errors and body changes, not rendered pixels.
- Production shared loader with its resource deliberately absent: fails closed as expected.
- Full fixed tests tree scan: 1204 project/props/targets files, all matched to Git blobs. Exactly three current root shared/*.cs consumers need the new resource: CombatTestAreaClient, CombatTestAreaSingleRegression and Task273Navigation. Their paths preserve SourceRoot/BaselineRoot overrides; all compile, initialize the actual resource from their built assemblies, and pass their existing 43/119/173 checks.
- Existing actual Service/BusinessStore regression, retaining the previously built Host and replacing only its Shared assembly with this batch's real build: 288 checks in a new GUID-isolated store. This is a server behavioral regression, not a fresh full Host source build.

The complete original model glTF/bin/texture files were read from the fixed repository commit and their Git blobs verified as evidence. No assets are added/changed in this batch. No Godot engine/game, GUI, original GS executable, listener, deployment or old user save was used. Real-device visual acceptance remains unperformed.

## R2 rejected mapped transitions

The new display wrapper clears both temporary hands, temporary identity and presentation action when a transition from NEW fallback to mapped equipment fails registration, body, socket or resource validation. It reports fallback_to_mapped_rejected and rethrows the original error. Existing exact-to-exact rejection behavior remains unchanged. Five additional actual-method harness checks cover body rejection, unregistered identity, second-hand load failure, second socket rejection, and preservation of legacy exact-to-exact semantics.
