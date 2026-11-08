# Original multi-part equipment configuration: phase 1

This independently compiled source-reading component is not wired into gameplay.
It does not mutate any Store, grant an item, identify an owned instance, authorize
an operation, or extend the existing one-training-weapon save schema.

Source: balbalbal-tech/gs commit 5988037fa7f800370581c30c23d3b12a37655a9c.
The five equipment tables already tracked under CombatTestItems/Resources/original
are read as exact pinned bytes, decoded using strict GB18030, and addressed by
one-based physical line plus exact detail/particular tuple. Every record retains
all 30 cells and source hash. The initial five real rows cover weapon 379, cloth
14, shoe 196, cap 196 and ring 11. This is not a claim that all rows are admissible.
Unsupported numeric/stat syntax fails closed, and blank attack/defense stays null.
Requirements, trade/discard/repair fields remain original strings, not permissions.

## Slot and persistence boundary

The original table families and subtype values (cloth100, shoe101, ring102, cap103;
weapon detail varies) are distinct from native equipment slot numbers. The existing
CombatTest adapter uses temporary saved slots cloth1/weapon2/shoe3/cap4/ring5.
Those values must NOT be promoted into a proven original slot mapping. The existing
SourceEquipmentCatalog only admits an explicitly qualified native weapon slot2.
Ordinary configured-world inventory is an opaque key/quantity aggregate; its
TrainingEquipment Store currently gives one claimed weapon a dedicated owned
instance and Claim/Equip/Unequip receipts. This component does not alter either.

Next phases: prove original slot mapping and per-row qualification; design a
versioned multi-instance/multi-slot aggregate with conservation and migration
boundaries; add transactional operations and authenticated protocol; then bind
UI actions and perform durable/reconnect acceptance. No compatibility or damage
formula is inferred from the configuration reader alone.

## Verification

`dotnet run --project tests/OriginalEquipmentReader/Test.csproj -- <original-item-directory>`
compiles the entire new production source without host stubs, Godot or Host launch.
64 checks pass against the actual five tables: identities, provenance, exact base
stats, missing-vs-zero, raw restrictions, wrong tuples, header/out-of-range lines,
corruption/truncation and detached immutable records. Unchanged bounded guard:
180 seconds, group2048/process1536 MiB; exit0, bounded_failure=null, 3.26 seconds,
peak group299736/process160948 KiB. Full Host/Client build and end-to-end gameplay
were not run. Parent branch is a95aaa35093a9331a4fdb1249fac2edb830039e9; no frozen
candidate was changed.

## Phase 2: original position query

`OriginalEquipmentPositions` reads the already-pinned original equip_shop.lua
(30936 bytes, SHA256 22bdd3cccf442975c54b964f19de52d6c42774f1ed6007342c076fbd814bb195).
It parses only active entries of g_tItemDetail2EquipPos (lines40–65), not commented
entries; the numeric/absent get_equip_pos branch (lines201–205) maps 0..15 to2.
This matches the source query; it is not a universal native engine admission rule.
The existing recovered Lua query and its provenance are documented in
`docs/equip-shop-query/NOTE.md`; this test does not rerun its native VM graph.

Actual original positions: cloth100→1, weapon0..15→2, shoe101→3, ring102→4,
cap103→0. **Zero is a valid hat position. Null means absent/unsupported.**
The previous phase's warning against copying CombatTest's cap4/ring5 remains
important: those temporary inventory IDs do not match this original query.
No old schema, protocol, source Lua file or existing query adapter was modified.

The test command now requires two arguments: original-item directory and exact
original equip_shop.lua path. 122 checks pass, including all16 weapon subtypes,
all14 active mapping entries, commented/missing keys, null/zero distinction,
real-five-table row joins and corrupt/truncated module rejection. Original guard
180s/group2048/process1536 MiB: exit0, bounded_failure=null, 3.26s,
peak group300984/process156264 KiB. No Host, Godot or native VM execution.
Parent commit: cfe55b5e7a2839884f6bfe95e8a86d80c79a904e.

### Next storage/transaction component contract (design only)

Use a versioned, separate candidate aggregate, never rewrite current training
saves. Ownership must bind an instance ID/generation to pinned source definition;
location must be a discriminated Bag(cell) or Equipped(nativePosition), not slot0
as a sentinel. Reject duplicate instance locations and duplicate occupied native
positions. Source-query membership alone is not equip eligibility: qualification,
requirements and supported behavior need explicit admission.

A future proposal takes exact expected owner/revision and source/target instance
identities, returns an immutable before/after plan, and preserves the owned set,
quantities and issuance ledger. Equipping into an occupied position exchanges the
old item into the source bag cell, including full bags; unequip requires a free
cell. Persist location plus receipt atomically only after complete validation.
Schema migration, durability faults, authenticated protocol, replay/unknown-result
handling and UI integration are later acceptance gates, not implemented here.
