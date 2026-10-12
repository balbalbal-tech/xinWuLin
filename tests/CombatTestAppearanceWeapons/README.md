# Additive appearance-test weapon grant

## Interface and scope

The existing isolated `CombatTestActionRequest` now accepts `Action = "grant-appearance-weapons"`. It requires the same NPC contact, current menu lease, authenticated owner, movement authorization, revision compare-and-swap, living player and atomic full-save fence as the existing grants. No new wire fields/opcodes are introduced.

NPC town menu order:

1. `level-60`
2. `learn-all-skills`
3. `grant-equipment`
4. `grant-potions`
5. `grant-appearance-weapons` — 领取外观测试武器
6. `travel-out`

The new option is disabled after its successful durable receipt. A new operation ID after receipt is rejected with `combat_test_appearance_weapons_already_owned`; the original operation ID is observational replay through the existing command journal. An already recorded operation with changed intent is a conflict. The new grant rejects unrelated combat/travel fields and client-selected item targets.

## Exact provenance

`server-business/Online/CombatTestItems/Resources/appearance-weapons.catalog.json` is a separate, hash-pinned catalog. It reuses the already included original GBK `weapon.txt` bytes, verifies source SHA-256, original Git blob identity, complete source cells, line and GS triple, and parses gameplay scalar values from those cells. It requires neither worlddb nor a new resource download.

- GS `(0,3,53)`, 戒刀, original line 98: level 1, weight 30, physical 20–40, magic 0–0.
- GS `(0,8,86)`, 锡杖, original line 140: level 1, weight 30, physical 13–27, magic 22–44.
- Original GS source commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.
- Original weapon file SHA-256: `6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e`.
- Legacy 22-item catalog SHA-256 remains `206486df4b0c80d19e5304e88b106dfe1c23fb1684fed915233e90f5c38a7649`.
- New independent catalog SHA-256: `ba2a1b598b4fd183f1a9d3d4fb88b0588b1026d2b40284bbac4278d15a07e678`.

The original `CombatTestItemPins.cs`, `Resources/catalog.json`, original source bytes and default high-level loadout are unchanged. Source item names remain exact; appearance labels belong to the client presentation layer.

## Persistence and gameplay differences

The once-per-character grant adds one instance of each weapon to two free bag cells. It does not equip, replace, rename or downgrade existing gear. It shares existing isolated maximum-weight, issuance-capacity and history-capacity checks. The item ledger's legacy catalog hash remains unchanged. A nullable, omitted-for-legacy `StoredCombatTestItemGrant.CatalogSha256` field is required to equal the new catalog hash for this action only. The cold validator restricts each grant's deltas to that action's exact catalog; new weapons cannot be injected into historical `grant-equipment` receipts.

This is a NEW optional testing convenience. Existing isolated-test equipment rules retain original sex/body/faction/route cells as source evidence without enforcing them; the original required level remains enforced. It does not claim native gameplay parity. Once selected, these weapons are preserved when a later level-60/default-loadout action fills the other empty slots.

The combat history replay must recognize the new grant when recording `issuedBefore`, and historical equipment must resolve `CombatTestItemPolicy.Definition(issue.ItemKey)`. These two changes are supplied in the combined `CombatTestCombatService.Ledger.cs` owned by the monster deployment worker, not duplicated in this overlay.

## Checks

Handoff status: all 6 Python source checks passed on 2026-10-12. The C# suite has NOT been compiled or executed; SDK execution is reserved for the coordinator-authorized combined-tree run. The two baseline combat-ledger changes described above are a mandatory prerequisite.

Source/provenance and wiring checks (Python standard library only):

```
python3 tests/CombatTestAppearanceWeapons/verify_source.py
```

For a separate overlay, provide `--base-root <read-only-baseline> --overlay-root <overlay>`.

The 6 Python checks verify unchanged legacy bytes/hash, new manifest/source Git identities, exact original triples/rows/stats, compiled pins, separate grant/capacity wiring, and NPC/replay/save fences. They are source checks, not runtime execution.

C# production service/store suite, only after the coordinator permits SDK use and composes the combined tree including the combat ledger changes:

```
dotnet run --project tests/CombatTestAppearanceWeapons/CombatTestAppearanceWeapons.csproj -- /tmp/appearance-weapons-report.json /path/to/composed/tree
```

Use the existing repository-approved package configuration/runtime setup. The suite links `tests/CombatTestNpc/QaEnvironment.cs` and uses the actual production server/store project. It checks:

- Legacy 49-item snapshots without any new grant field load unchanged, then save exactly two incremental weapons.
- All preexisting item objects, equipped slots and old grant receipt replays are preserved.
- Same-operation replay, conflicting intents, fresh-operation repeat, NPC/CAS/item-target/extraneous-field and final-owner fences.
- Wrong/missing new catalog hash, wrong source name and cross-catalog injection fail cold-read validation without rewriting bytes.
- 51-item + 48-skill pages remain within the actual wire frame budget.
- Pre-replace failure is retryable; durable-but-unpublished failure requires recovery; cold replay yields exactly two items.
- Both weapons equip at source level 1, survive later default-loadout selection, cast through production combat code and cold-load the complete combat ledger.
- Explicitly synthetic lower-level 0/1/2 free-cell and exact/+1 weight boundaries. These synthetic inventories are never saved or claimed to be reachable under the normal closed stock.

No TCP session, Godot rendering or full original-native combat parity is claimed by this suite.
