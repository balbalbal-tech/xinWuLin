# NEW explicit collection of currently negotiated test supplies

## Status

Locally validated only: first Host/production Networking build and first fresh finite TCP49 both exited naturally0, followed by production Godot C# build0/0. No rendered UI acceptance is claimed. Git and Library publication remain paused.

The existing 野叟 menu gains a separate `领取当前测试补给（NEW）` option. It is not part of the person-preparation button and never silently levels, learns, equips, uses medicine, moves or teleports a character. The existing explicit transport UI remains unchanged. This is not all weapon types or infinite medicine.

## Existing authoritative scope

With EquipmentPreview enabled, `BusinessStore.Adventure` already calls `MobileEquipmentPreviewPolicy.Create` inside fresh-character creation. It creates six original preview instances: types1001/1010/2249/2171/2177/7595, the old five weapons and one armor. This coordinator never regrants or replaces them.

Current medicine services are NEW bounded practice mappings over the restored original medicine source: each kind has one saved grant of99 units. MP is34511, bag6; HP is34501, bag7. `MobileMedicineState.Claimed/HpClaimed` refer to the saved grant, not remaining quantity. A fully consumed grant is still claimed and is skipped, never replenished.

Iron spear1006 is the established one-time independent grant. Bamboo bow1008 is published catalog ordinal1 under negotiated catalog version1. They remain in their original GUID/Serial domains and preserve the existing authoritative seed/time generation and whole-state instance transaction where WeaponInstance is negotiated. The coordinator does not generate a random value, invent an item, or write a new ledger.

The original existing gates differ: medicine requires actual level2, finished growth admission and learned35; weapons permit actual level1 and use their existing lifetime/ownership/contact/inventory gates. A weapon-only negotiated plan does not inherit a fictitious level2 requirement.

## Minimal API and sequence

The public client-only API is `TryBeginTestSupply`, `AdvanceTestSupply`, `CancelTestSupply` and the immutable `TestSupply` snapshot. The pure `TestSupplyPlan` selects only currently accepted capabilities, in HP→MP→iron spear→bamboo bow order. No new capability, protocol opcode, server mutation, persistence schema or universal equipment abstraction is added.

If medicine is in the plan, a known real level2 is required before any collection, then a real `OrdinaryCombatOp.StateRequest` must confirm learned35 at1/1. Missing prerequisites produce an explicit stopped result directing the user to the separate person-preparation option. A current task menu, if present, is closed through its existing correlated operation before other services start.

Each selected kind uses its existing State→Open→Claim sequence. A current saved Claimed flag skips Open/Claim. Otherwise Open must return current `CanClaim`; false stops without circumventing inventory or permission gates. The Claim continuation requires the existing validated accepted/saved response and authoritative matching inventory, including original99 medicine count on a new grant. Each next request is issued only on an explicit visible-panel Advance, never from a snapshot getter or delayed response callback.

Medicine and weapon receiver additions observe only after their existing correlation, owner, monotonic revision and inventory checks. Practice observation uses the actual outer request ID/opcode/code after existing correlation and validation; nested state RequestId can be empty. Unknown/refused/unmatched replies cannot advance the flow. Each request has a20-second client bound and no background write retry.

Same connection generation, role/Hero, scope/map, actual NPC object/death identity, living/idle movement,2m distance and non-busy equipment are required before continuation. Cancel/panel closure/disconnect/leave/movement/identity retirement stops future work and preserves last confirmed progress. An already sent grant may still be adjudicated and saved by the existing server; the UI never promises rollback. An explicit later restart reads authoritative grant records before deciding to skip. Person preparation and supply preparation mutually exclude one another.

## Completed bounded validation (2026-10-17 UTC)

One finite real Host/production Networking consumer passed49 checks, including four pure plan cases, followed by production Godot C# build. Both builds had zero warnings/errors.

- Four pure plan cases: off; exact four kinds/order; invalid dependency-only inputs; weapon-only plan.
- Fresh82 has the original six already present.
- Actual L1 medicine prerequisite stops without leveling or granting; explicit normal261/622 produces L2; actual unlearned35 query also stops.
- Separate existing person preparation learns35; cancellation of an actual in-flight read cannot later grant.
- Actual current NPC menu close, four saved grants and inventory packets; seed/time reconstruction validation; old six unchanged; no casts.
- Explicit rerun skips all four without new102 or ledger/seed/time changes; CharacterLeave stops subsequent work.

No full-inventory synthetic bypass, repeated exhaustion of99 medicines, weapon-only L1 second TCP profile, cold reconnect, rendered UI or broad combat matrix is claimed by this fixture. Original full-inventory/identity/transaction code is reused without modification. The first compiled/run revision passed without a production or fixture fix. Before compilation, source-only revision2 replaced an arbitrary fixture time jump with waiting on the actual existing growth receipt Timer.Completed; revision1 is retained as history.


### Evidence and boundaries

The first Host/Networking build took1:57.39; first Godot C# build took1:29.02. The real consumer used the recorded six absolute inputs and one fresh output/save directory. The original six preview item identities remained byte-equivalent; both medicines were99 on their new grant; two server-generated weapon instances validated through the existing reconstruction policy. An explicit rerun preserved serialized medicine/spear/bow/instance ledgers and emitted no additional102 item creation. The source-only weapon-only L1 plan branch was not a second TCP profile. Exhausted medicine skip follows the preserved server Claimed field, not a new99-use run.

Before compilation,2701 conservative source/resource leaves including runtime plus5 external inputs were captured. The final reconciliation found no source/input drift. This is not represented as the compiler's minimal dependency closure. There is no visual acceptance, and no all-weapon/infinite-medicine claim.

Preserved logs:
- `integration/validation/mobile-test-supply-build-first.log`: natural exit0, SHA256 `c4911f60c75826cbd40c62f4057c55efda35c7d7f20ea72a6594e5325131615b`.
- `integration/validation/mobile-test-supply-tcp-first.log`: natural exit0, SHA256 `6f3cbb6b13f6bcb490a83944a7785d0a5db43eef26dcfe963ee6359c0a788c65`.
- `integration/validation/mobile-test-supply-godot-first.log`: natural exit0, SHA256 `9d32885e8ad4a6d50d77a6f772db1383594e17550ba606ee3087dad256976bd0`.

Source/API audit pins (local accepted snapshot, not a new official commit):
- `server-business/Online/BusinessStore.Adventure.cs`: SHA256 `3e130f95c0722e7be28ccfd274605c5f9b06d839ef97db31fb0c7f9e20a6f766`.
- `server-business/Online/BusinessStore.MobileEquipmentPreview.cs`: SHA256 `2e96f0ac4185099d7cebae48421cb052773f9d500f925c999c153c747be9cff4`.
- `server-business/Online/BusinessServer.MobileMedicine.cs`: SHA256 `a32d12041f6bbb5c46ebbbd1a57e3ecc426e7f66a0709f2a937c4e45347de462`.
- `server-business/Online/BusinessStore.MobileMedicinePolicy.cs`: SHA256 `82eb56a72a46fbc3094d653b259c1a56052171aa7968baa90e86da95cf8da117`.
- `server-business/Online/BusinessStore.MobileHpMedicinePolicy.cs`: SHA256 `a9e400ff469241bacfceb7e4939b6ebf5e8104e2591ec9638dcdfe153439c356`.
- `server-business/Online/BusinessServer.MobileIronSpear.cs`: SHA256 `3b4653546fb0e861ebb58294f98805c70526d651448ae2a0a29689262e0b691e`.
- `server-business/Online/BusinessStore.MobileIronSpear.cs`: SHA256 `7919e598efa98fcfe12325218f2c38f2631937dc154eed72a4504fa6aa43eaa6`.
- `server-business/Online/BusinessStore.MobileWeaponSupplies.cs`: SHA256 `719129ee57ed3cadb8a9200a41362af7f13bc6595146dcce5f54b5ca8ddd890f`.
- `server-business/Online/BusinessStore.MobileWeaponInstance.cs`: SHA256 `eed51738d2bed9aaa52e8dd7e6feb3eda4605742cbf7010223aa864593ae4bdc`.
- `server-business/Online/BusinessServer.MobileCombatPractice.cs`: SHA256 `7e1e220dfc2812f7aae1d990dc289f3326179657ccb2cfa6711966b2733d84a3`.
- `server-business/Online/BusinessServer.MobileManualGrowth.cs`: SHA256 `291173dc6fb25d4f49c1198b2757cb907572daae9ca8c1656043b962b6bb789c`.
- `shared/MobileWeaponSupplyCatalog.cs`: SHA256 `9cb6d1167d2df3f14c4288bb20d9bd1cce4858dea21ba356c70db1b00293292f`.
