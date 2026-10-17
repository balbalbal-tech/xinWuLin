# HP medicine reconstruction candidate, 2026-10-17

This is a new reconstruction from pinned published beea1d03d133817cea4fdc9a1e4ab2e14a9a1511. The previous unpublished HP50 frozen files were not found. No previous Host11295/85 or Godot31658 result certifies these new bytes. The new integrated candidate built successfully with zero warnings/errors and completed the focused real-TCP validation described below on 2026-10-17. These results apply only to the newly integrated bytes. The original GS ELF is read statically and never executed.

## Exact source

Original usable.txt Git blob55597aab9f4d748a925bdc056cccb6c22c6d3dcb / SHA2563e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7. Zero-based row119 (line120) is 续命丹, tuple(1,0,42), weight0, price1, stack99, immediate life percent60 in both mutually exclusive normal/PK groups, blank duration/script, source grade7, cooldown3240, effect199. The old MP row remains 无常散(1,0,45), cooldown1080/effect198. 1080 and3240 are cooldown fields, not prices. This grant has no charge or sale.

Recovered original ELF is exactly26,589,960 bytes, SHA256ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. AddLifePercent at713F58..71401E reads MaxHP attr1. At713F86 it branches on MaxHP>10000: above that it divides signed MaxHP by100 before multiplying; at or below10000 it multiplies signed32 by percent and truncates signed division by100 (713FE0..713FFD). This candidate admits actual MaxHP100 only, so there is no generalized large-HP arithmetic claim.

The function calls AddLifePoint713D2C at714013. AddLifePoint reads actual attr9B at713D55 and tests6 at713D5A. Ordinary branch clamps delta to MaxHP-currentHP then adds to attr2. The6 branch starts713DD2, records damage, negates the delta and invokes additional damage business. It is not an ordinary heal. The live health capability requires attr9B to be present and exactly0 in the actual root attribute dictionary on both preparation and final validation. Unknown/missing and all nonzero statuses, especially6, are explicitly unsupported and rejected.

Original item genre1 branch7651F1 selects the normal/PK group using the predicate computed7651A4..7651EE: Player+5FD8>0 OR Player+5FF0==2. Getter5175E6 reads+8 from Player+5FD0; getter518476 reads+20. Cooldown selection765586..7655F6 starts0, uses positive Player+68F4 override, otherwise uses abs(item short+9C) only if nonzero and either negative or the PK predicate is true. It writes a cooldown only when selected>0. Thus this explicitly finite normal/non-PK/override0 profile skips positive3240, independently established for the HP row. No180-second timer is invented. Dynamic prohibition, PK state, cooldown counters and special-state owners have not been universally reconstructed.

## New bounded gameplay

Explicit default-off CombatHpMedicine negotiation depends on CombatMedicine. A role with any HP medicine ledger, including exhausted stock, is refused selection by a peer that did not negotiate HP; its item is never silently hidden. Default/absent HP auth and state fields are omitted so the existing MP-only wire remains stable.

The actual teacher contact grants99 once per medicine. HP and MP own distinct receipts and success sequences. Both use real StoredAdventureInventory. Instance IDs are allocated monotonically in actual grant order (HP-first and MP-first can each allocate1 then2); source cells are permanently0 for MP and1 for HP. Quantity0 removes only that item/cell, preserving its ledger. No restock, fabricated inventory version or demo state.

MP GUID remains0x80000000|characterId for the old below2^31 domain. HP uses0xC0000000|characterId only below2^30. Claimed identities are checked globally in both directions, including exhausted ledgers. A lower-ID HP claim can conflict with a higher-ID MP claim and is rejected, and the reverse order is rejected too. Old MP-only IDs are not globally narrowed to2^30. Receipt chronology, source identity, exact remaining quantities and sequential allocation are cold-validated together.

Original88 storage1/slot7/count1 consumes only HP; slot6 remains MP. HP prepares the current live root increase, stages one inventory decrement plus the actual player/metric HP and revisions in the same private whole proposal, verifies the exact result, then saves and publishes through the existing whole-commit path. Only after commit does it apply the one-use live root capability and send count/delete, actual owner85,89 and the correlated NEW completion state. Save or post-commit publication failures preserve the existing global-recovery behavior; no compensation/refill or uncommitted success is sent.

The live capability preserves MP/AP, position, facing, route/FIFO and source regeneration counters. Dead/zeroHP/fullHP/pending-cast states cannot consume HP medicine. It does not revive. Actual health changes continue through the existing owner85 consumer. The existing33-slot item shortcut30 remains MP display34511; this candidate introduces no HP shortcut.

The independently decoded original mobile worlddb (3,607,550 bytes; SHA25653a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7) establishes display34501 → icon30001 → heal_002a0. Exact prefab/atlas bytes, region and margin are pinned in docs/mobile-hp-medicine-client/SOURCE_PINS.json. This is an appearance mapping, not an execution of a mobile item effect. Windows visual acceptance is not claimed.

## Focused validation scope

MobileHpMedicine is a real TCP consumer that earns261/level2/35/46 through existing flows, grants HP first then MP, casts actual46 for MP expenditure, obtains missing HP only from the real701 retaliation producer (or actual35 casts within existing earned Gas), uses both original88 slots, checks full-resource rejection and cold reload of both ledgers and stocks. It never injects HP, target position, RNG or grant data. A natural miss can fail the finite earned-budget condition rather than being converted into damage. The fixture is not an all-orders, multi-role, exhaustion or failure-injection matrix.

## Newly observed results, 2026-10-17

The coordinator three-way merged this HP candidate and the HP client candidate onto the separately frozen Density-Wander post-image. The three shared server conflict files retain both capability groups; all option construction uses named arguments. No production-source correction was needed after the first integrated build.

- Host plus MobileHpMedicine build: natural exit0, zero warnings and zero errors. Log hp-server-build-first.log SHA256651388d05a1ce8562fe088a4915a39667bea60d666c1f1d5520ae16fc2f12c5e.
- Real TCP MobileHpMedicine: natural exit0, FINALPASS117. Log hp-tcp-first.log SHA256f763786334801040d02d1d6871168500d4d59deca969d55ee4a2f232bdc2327b. HP was granted first as source instance1; MP followed as source instance2. Both original88 paths consumed exactly one dose, leaving independent stocks98/98 and durable success sequences1/1. Full-resource raw88 and facade attempts were rejected without dose or ledger changes.
- The actual persisted retaliation receipt is GS701 level2, applied damage8, HP100→92. The HP use receipt is HP92/MaxHP100→100, quantity99→98, applied cooldown0. Actual owner85 and both durable health mirrors agreed. The complete MP ledger was unchanged by HP use, and a fresh host plus real TCP cold authentication/selection restored both ledgers and actual98/98 inventories.
- Focused production-client contract consumer: natural exit0, FINALPASS33, with a zero-warning/error build. It covers omitted default HP JSON, auth/resume dependency and negotiation, both grant declaration orders, GUID/source identity checks including old high-ID MP, real88 slot7 shape, reserved slots6/7, and the existing85 consumer. These contract checks are distinct from the real-TCP117.

This focused execution does not certify general PK or special-state behavior, large MaxHP, exhaustion, all multi-role collision orders, save-failure injection, or Windows/Godot visual acceptance. Their source/code boundaries remain as stated above. No original GS binary was executed.

- Full production Godot 4.6.3 .NET C# project build: natural exit0, zero warnings and errors; hp-godot-build-first.log SHA256463fce835e2ba8de3a3853284f3398aa3687c378a7ccf601c55e06778815a77e. This is compilation, not graphical acceptance.
- The unchanged Density-Wander production PowerShell configuration consumer was rerun against the combined scripts: FINALPASS321, natural exit0. No SDK, native library, or game was launched by that checker.
