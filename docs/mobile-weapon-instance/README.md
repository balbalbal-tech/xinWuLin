# NEW persisted weapon instances

This optional profile gives newly claimed iron spear1006 and bamboo bow1008 explicit, stable instance seed/time, source-derived attack pairs and initial durability. It does not change the current combat damage profile.

## Launch

Open the existing `Start-MobileTest-Server.bat` and `Start-MobileTest-Client.bat` menus. Explicitly choose **9. WeaponInstance** on both. The preceding eight choices, including JiayeTiming at8 and its first-run recommendation, are retained. It uses the exact LuohanTiming21 capabilities plus `--mobile-weapon-instance true`, with an independent `runtime/saves-mobile-weapon-instance-combat-20261017-v1` save. The previous default/menu choices, existing JSON files and old save paths remain unchanged. Resources use the existing configured Maps/NativeLibrary/Godot paths; no private paths are committed.

Talk to the wild elder on map25 and explicitly claim the iron spear or bamboo bow, one per live contact, then equip through the existing bag. Grant, real102, real98/100 and106/99/101/417 remain the existing supply/exchange route. Instance values are inspectable in the authoritative save, not advertised as an implemented tooltip/stat UI. Only these two source-proven identities are admitted. No automatic skill learning, item grant, refill, migration or damage bonus occurs.

## Capability and save admission

`WeaponInstance` is an additive default-false authentication capability, dependent on the existing explicitly negotiated WeaponSupply version1 and its IronSpear/Practice parents. Absent/false fields are omitted for old peers. An instance-enabled host refuses character selection from a peer that did not accept it, before82; claim/equip/publication owners repeat that gate. A requesting client refuses a host that did not accept the capability.

The capability can be set by the exact CLI/client switch or the new fixed preset. It is not silently imported from old shared JSON. Existing supply/item GUID arithmetic, catalog ordinal1, serials, six old items and reserved medicine cells6/7 stay unchanged.

The state ledger is absent until a successful real grant. Enabling the capability against existing spear/bow items without corresponding source-instance entries is rejected before any save write, with `mobile_weapon_instance_fresh_supply_save_required`. Use the independent new save. No old appearance-only item receives a fabricated original seed/time. Disabling the capability on a ledger-bearing save is likewise rejected. An ordinary old save with no eligible supply items remains valid; unrelated six-item appearance previews are not converted.

## NEW producer; original derivation

The server chooses one uint32 seed using its existing cryptographic random provider and one range-checked uint32 UTC Unix-second value from the actual claim receipt's server clock. These are explicit **NEW host producers**, not the original GS global RNG schedule or recovered historical values. Zero is a valid explicit input; missing JSON fields are rejected. Negative/unrepresentable times are rejected instead of wrapping. A failed uncommitted attempt can choose new inputs on retry; committed items never reroll.

The exact native identities are iron0/6/97, ordinal0, durability70, physical10;30; bow0/4/108, published ordinal1, durability50, physical10;24. Both have template series0 and magic0. The pinned original table and validated EquipmentAttackSource operator determine the generated pairs, preserving discarded durability draw, maximum-before-minimum, saved-time branch and local LCG arithmetic. Initial max/current durability is the template maximum under this NEW supply policy; wear/repair and active-requirement production are not implemented.

## Single whole-state ownership

The versioned `MobileWeaponInstances` ledger is keyed by the actual item Guid and cross-checks Serial, character/generation, exact tuple/type/ordinal, table hash, rebuild-source hash and the identical grant receipt. The original item record and its instance ledger entry are staged in the same existing `CommitMobileEquipmentExchange` proposal. One durable replacement precedes publication of all affected inventory/ledger sections and success packets. No second file or per-weapon transaction exists.

Before write and on cold load, the ledger must exactly cover eligible inventory items. Existing global Guid/Serial collision validation still covers old items, spear/bow and both medicines. The server reconstructs physical/magic pair and series from saved seed/time and the pinned template and rejects an inconsistent cache. Equip, unequip, replay rejection and cold reload keep the same entries. This is consistency validation, not a claim of cryptographically authenticated save files.

The original63-byte format is not inserted into JSON with invented opaque fields. Its pure codec established the selected native field/load order; this current-host schema is explicitly new. Original DB transport, commit/ack, whole-actor Attack recomputation and raw-weapon/actor damage integration remain outside this batch. In particular, the fixed Attack100 profile is not used as a base to add equipment values.

## Validation results, 2026-10-17 UTC

The serialized integrated verification completed:

- Host plus the actual client Networking consumer: build0 warnings/0 errors.
- One successful fresh real TCP suite:68 checks, natural exit0. A preceding
  unsuccessful fresh run and its separate save were retained.
- Production Godot C#: build0 warnings/0 errors, natural exit0 (1:32.36).
- Exact final menu/launcher afterimages: actual PowerShell menu65 and instance
  parameter/config/argument38 checks, natural exit0. These evaluate production
  functions without launching a game, native binary or SDK or creating a game save.

The TCP run exercised actual map25 NPC contact and102 grants; seed/time bound
to the same actual item identity/receipt; source arithmetic reconstruction;
committed-claim policy replay rejection without reroll; actual98 exchange and
106/99/417 packet order; unchanged six legacy items and the six HP/MP/Third
current/max values; and real cold TCP82 with both items and the held spear.
It did not re-run the preceding full supply or combat regression matrices.

A controlled before-replacement fault reached the actual prepared whole grant
transaction (the consumer stack was checked), committed neither bow nor instance
and emitted no102. A separate after-replacement fault published neither section
or success102 in memory; the durable replacement held both sections and cold
recovered identical seed/time/pairs. Five controlled save copies were rejected
without changing their bytes: old appearance item without a ledger, missing
instance row, wrong derived pair, wrong Serial, and unknown policy version.
Explicit seed0 is accepted; a missing required seed is rejected. An off host
rejects a ledger-bearing save and an old supply peer is rejected before82.

Failures and exact fixes remain in the validation receipt and original logs:

1. The first Host build found CS1501 because an automated new-flag insertion
   also inserted the flag into an existing two-argument TryGetValue call. Only
   that call was corrected; independent instance-flag parsing stayed intact.
   A contemporaneous test-only audit narrowed resource comparison to the six
   real resource values, excluding unrelated heartbeat counters.
2. The first TCP fault fixture armed a generic BeforeReplace hook too broadly,
   so an ordinary checkpoint hit it and closed the peer before the intended
   grant transaction. The test now fires only during HasPreparedWholeHold and
   verifies the real exchange commit stack. Production behavior, timeout and
   retry budget did not change. The second run used a different fresh save.
3. The earlier isolated PowerShell negative fixture left Godot=false before a
   later parent-preset assertion. Restoring the valid fixture fixed the test;
   no production source changed. Both isolated logs remain.

Source inputs and log SHA256 values are in the delivery validation receipts.
No original GS executable was run. No original DB commit/ack, equipment damage
integration, visual rendering or Windows double-click acceptance is claimed.
The current fixed combat damage profile is unchanged.
