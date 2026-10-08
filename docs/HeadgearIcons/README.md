# Exact headgear icon presentation, 2026-10-08

This is a client-only presentation delta over the published headgear-use baseline `5f4c6bc`. It adds the recovered original item atlas images to the existing bag and item tooltip. It does not change item ownership, inventory transactions, equipment, stats, source Body admission, or character-preview appearance.

## Closed icon chain

The complete original `item_prototype` table has **14,802 rows**. It was decoded again from the retained original worlddb with the exact pinned `jian2Code` C# schema. Every table boundary is consumed, all keys are unique, and the full table exactly equals the independently audited ordinary-item cache. Selection compares all three `itemCatalog` fields, never an item name or a first match.

- GS `(0,103,2)` 风雨巾: both client prototypes **14026 and 15619** match. Their complete rows differ only in `itemTypeID`. Both independently use icon **30517**, whose resource is `man1_cap_002a0`. A singleton icon set across every exact-tuple candidate establishes the image; it does **not** resolve the prototype identity. Neither ID is selected or inserted into gameplay or runtime `items`.
- GS `(0,103,38)` 彩木发簪: the sole matching client prototype is **14038**, icon **30436**, resource `fm1_cap_002a0`. The adapter likewise uses the GS tuple and source-table SHA256, without importing the prototype ID into gameplay.

The exact GS cap source independently names these two `a0` sprites in its large-image column, at physical lines 3 and 39. Its `a1` small native SPR references are retained in the contract; this delta follows the recovered original Unity client's `a0` mapping and does not claim those SPR files were recovered.

Both sprites are explicit entries in the already materialized original `UI_Item` atlas:

| Sprite | Original top-left rectangle | Padding left/top/right/bottom | Logical size |
|---|---|---|---|
| `man1_cap_002a0` | 1882,1553,68,48 | 27,33,25,39 | 120×120 |
| `fm1_cap_002a0` | 1496,444,104,104 | 8,11,8,5 | 120×120 |

The PNG remains byte-identical: `d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3`. Its prefab, material, texture metadata and GUID links were checked. No crop, recoloring, generated art, replacement atlas or enlargement-to-fill is used in production. The pre-existing Godot import repairs RGB at near-transparent alpha edges; its settings and imported resource remain unchanged. QA saves raw source trims separately from imported trims and rendered 120×120 images. The existing `SourceIcons` resolver retains exact atlas region and padding through `AtlasTexture.Margin`. The two differently trimmed images must not be stretched independently to identical occupied bounds.

## Pinned provenance

- Client source: `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`.
- Client art: `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`.
- GS cap table: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, Git blob `1921fb4c1e72ff2c5547baa30a69057840f4518c`, SHA256 `d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439`.
- Original worlddb SHA256: `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`.

`source-contract.json` contains the complete selected source records, all male candidates, atlas geometry and boundaries. `verification.json` records exact Git blobs and full-table counts/hashes. `selected-display-rows.json` preserves the original item prototype rows, including non-display fields as evidence only. No such fields become server authority.

The source-only `analysis-inputs/headgear-visual-bindings-20261008/verify_bindings.py --check` revalidates original bytes, all four table decodes, complete-cache equality, exact GS rows, every prototype candidate and atlas resources. Its six negative/order checks reject missing tuple matches, a later conflicting icon, a later missing icon, an unresolved icon resource, an empty resource name and table-order dependence. That analysis tool requires the retained source workspace and is not a game runtime dependency.

## Change scope and acceptance

Production files changed:

1. `client/UI/GameUi.StarterStory.cs`: two exact tuple plus cap-source-hash cases in the existing icon selector.
2. `client/assets/ui/source/runtime-item-icons.json`: the two atlas entries and separate presentation provenance. Existing native-item IDs and existing icon records remain unchanged.

All other files are evidence, tests and a test launcher. `SourceIcons`, `SourcePrefabImage`, the original bag/tooltip prefab data, character preview and all server/shared source remain unchanged.

Run the self-contained bounded checks with `python tests/HeadgearIcons/check_static.py`. In the source workspace, supplying the baseline directory as an argument also verifies byte-identical server/shared source and the exact three-line icon-only UI delta. The complete-table verifier is a separate source audit, not replaced by the selected-row checks.

The render fixture is explicitly synthetic presentation-only. It creates no account, network connection, save, earned-item receipt or gameplay state. It renders both images through the unchanged production atlas resolver and original bag/tooltip controls. It verifies original PNG identity and compares every imported icon pixel against the existing lossless atlas pipeline (including its pre-existing `fix_alpha_border=true` edge-RGB repair), logical size, native-size rendering, wrong-hash/tuple rejection, name-independent binding, right-click suppression, no cap Use/Equip action, unchanged preview, repeated close/reopen and zero gameplay intents. A synthetic screenshot is not evidence of item acquisition or transaction conservation; the existing headgear-use acceptance remains separate and unchanged.

Use `scripts/check-headgear-icons-rendered.sh <fresh-output> --lease-granted` only from an existing native cloud display and while holding the exclusive build/display lease. It builds the client and produces an explicit fixture report and screenshots. See `ACCEPTANCE.json` for the final tested result.

## Original schema byte preservation

The four original schema copies under `source/` retain their pinned CRLF bytes. A nested `source/.gitattributes` protects exactly those four filenames with `-text`; the root/global attribute file is unchanged. `python tests/HeadgearIcons/check_git_bytes.py` creates disposable local Git fixtures, performs real add/commit/checkout under `core.autocrlf=true`, `input` and `false`, and verifies the pinned source SHA256 and Git blob at every stage. A forced text-normalization control converts CRLF to LF in every mode, and an unprotected control demonstrates each mode’s automatic behavior. All 12 protected source round-trips passed; no project or remote Git repository was written. Evidence is in `evidence/git-byte-preservation.json`.

## Deferred equipped appearance

The source-only model tail is preserved for later work: `Item.GetItemModelID` takes equipment subclass 4 through `auto_item_armor_prototype`. Both male candidates name model 1151 (`mod_m1_1019_0`, combination `[1,1152]`); the female candidate names model 1287 (`mod_w1_1054_0`, combination `[1,1288]`). These are client display rows, not proof of GS Body conversion, compatible final attachments, an equipment transaction, or completed model-asset closure. No model is enabled by this icon patch. Do not replace the retained inert character preview based on this evidence alone.
