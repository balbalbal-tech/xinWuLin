# Exact equipment source-sprite bindings — isolated overlay

## Proven issue and change

`CombatTestItemPolicy.Plan` admits the current 28-row configured grant plan. Its item snapshots preserve exact GS tuples; `GameUi.CombatTestItems` sends bag, equipped slot and item-detail icons through `CombatTestItemIcons.Get` → `CombatTestItemIconCatalog.Find`. The catalog previously omitted three source tuples even though their canonical large-icon sprite is identical to an already registered resource. Two atlas byte streams are locally verified; the third is verified only through current published repository/descriptor metadata:

| Added tuple/name | Canonical weapon.txt line | Existing icon witness | Sprite |
|---|---:|---|---|
| 0/5/10003 水火棍 | 976 | 0/5/29 水火棍, line 68 | `wea_sta_003a0.spr` |
| 0/14/10002 匕首02 | 1070 | 0/14/10016 新手匕首, line 1120 | `wea_dagger_01aa0.spr` |
| 0/5/40 烈焰 | 79 | 0/5/2219 伏魔金刚之战意棍, line 363 | `wea_sta_014a0.spr` |

Only `overlay/client/Business/CombatTestItemIconCatalog.cs` is a production change. It adds three immutable, exact tuple/name/source-hash/slot/quantity/weapon-type icon aliases, reusing the existing resource rectangle and padding. No name-based matching, model association, new Unity item ID, source admission, grant plan, gameplay, source defaults, asset, layout, or network change.

Canonical source full-table bytes were assembled in memory from current authenticated item chunks; no source asset/tree was copied. `evidence/source-sprite-audit.json` records the exact rows/raw hashes, resource keys, PNG SHA256/size/dimensions and descriptor evidence. It checks all 49 equipment tuples from the three current grant groups, not merely the three additions.

## Verification

- Baseline actual-source managed helper: PASS, 142 assertions; configured icon lookups 2/28; all equipment grants 19/49.
- Patched helper: PASS, 148 assertions; configured icon lookups 5/28; all equipment grants 22/49.
- Covers exact aliases in bag/equipped snapshots; ten identity/quantity/source mismatches each; 29 original icon rows; 18 original mobile types; configured `900005 → 1001` alias; unknown IDs; all current grant equipment.
- All three new tuples retain **no claimed original model mapping** and keep the existing explicitly NEW type-scoped model fallback. Tests call the real pure appearance lookup, not a fabricated model implementation.
- Helper links current actual client sources, embeds current appearance/locomotion resources, and loads the already built Shared DLL read-only (`Private=false`). No Shared DLL copy, Godot stub, full-client build, engine run, gameplay network, Lua/GS run, save mutation, deployment or user-PC access.
- PNG checks are signature/header/dimensions/crop-bounds plus SHA256 only; **not engine/render acceptance**. Root owns combined client compilation.

## Explicit remaining limits

The third alias `0/5/10003 水火棍` matches existing `UI_Item_1:wea_sta_003a0` exactly, but this executor has no bytes for `UI_Item_1_48766e6738.png`. Current published commit `1f4baef58a2667223cb5ad471fe42f804093b292` **does contain** the file: 5,747,703 bytes, Git blob `827db3e893cc4a6b2df9e5ea69e7b5b98d20dc18`. The current runtime-item-icons descriptor **declares** SHA256 `48766e6738720d16a9a9df6dfba6e1b9cad3e146a9dbcb5f921bbb61060571c0` and dimensions 2048×2048. These are not locally remeasured PNG values. Read-only directory metadata is recorded in `remote-missing-texture-metadata.json`. No PNG was downloaded. It retains existing runtime resource validation. This is **local materialization missing**, not a claimed repository asset loss or completed render verification.

The remaining 23 configured rows and four pre-existing base-grant equipment tuples have no same-sprite registration in this bounded catalog. They remain explicit missing icons. Unknown model mappings, the intentionally no-handheld-model equipment classes, and clothing/ornament model gaps are unchanged. No speculative model patch was justified by this bounded trace.

Run `bash repair-equipment-presentation-revised-20261026/reproduce.sh` from this workspace. The audit consumes the sibling skill lane's exact current `remote-item-icons.json` evidence without modifying it.

The historical two-alias production overlay is preserved in `repair-equipment-presentation-20261026`, SHA256 `3f45f4efff8c224b68c9ccb421fd5575e7b17e16839fa3c59fceaf406d7877f3`. Integrate only this revised three-alias file, not both overlays.
