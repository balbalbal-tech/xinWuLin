# Mobile iron-spear presentation, stage 1

Base: `balbalbal-tech/xinWuLin@62b6945a5f542aaab771a1f736eeed5d6dbaf324`.

## Current coverage and this batch

The older combat-test NPC's `grant-equipment` action already issues all 15 GS
weapon detail classes 0–14. That is separate from mobile equipment-crossmap:
its inventory contains exactly five blade/sword/staff witnesses plus one armor.
The two-item `grant-appearance-weapons` catalog does not contain the iron spear.

This batch adds only source-closed presentation support for iron spear item1006.
It does not make that item claimable, admit it to the existing mobile inventory,
change either NPC grant, or imply all weapon categories are now visible.
Current inventory sources remain unchanged; their hashes are recorded in
`SOURCE_PINS.json`. A subsequent explicit capability and separately owned
inventory namespace must supply a legal consumer. The existing six-item GUID
stride and medicine bag cells6/7 must not be reused or silently migrated.

## Exact item, model and icon chain

Original GS `weapon.txt` line154 identifies 铁枪 as `(genre0, detail6,
particular97)`, level1, external damage10–30. The complete original mobile
`item_prototype` table joins that exact tuple to item1006 and alternate1088.
This finite presentation contract admits only the chosen item1006 witness;
it does not infer aliases from similar names or resource filenames.

Item1006 has thirdClass7 and itemIconId10006. Its exact equipment row selects
model3008, handType2, attach11. Model3008 is `wea_spear_4`. The existing glTF,
binary and source texture are already in the private project. The existing
Actor right-hand socket and mesh retirement path can therefore be reused.
This changes neither the authoritative item identity nor damage attributes.

Icon10006 resolves to `wea_qan_001a0` in original `UI_Item_1`. Existing texture
`UI_Item_1_48766e6738.png` is reused with rectangle766,1182,112,108 and original
padding left8/top12/right0/bottom0. No image is redrawn or matched by weapon name.
The pure item-icon lookup is shared by the mobile presentation entry point and
the production-linked focused checks.

## Original male actions

Original selection is bodyType×10000 + itemThirdClass×100 + state.
For Male1011 / class7, decoded source rows are:

- 10700 NormalStand0 → `q_stand2_m1`, authored extent1.2666668s.
- 10702 Walk2 → `q_move_m1`, authored extent0.9333334s.
- 10703 Run3 → `q_walk_m1`, authored extent0.6333334s.

All three original Unity files are included at fixed source git OIDs. Each has
123 literal transform tracks, sample rate30, legacy1 and loop2. Their complete
path/kind sets equal the current male equipped skeleton track set. The existing
bounded curve loader gains one separately cached three-clip gzip bundle; it
uses the same handedness conversion and 30Hz Hermite sampling as existing clips.
This JSON curve adapter is a NEW reconstruction detail, not a newly authored
animation. No new target node, bone retarget, motion owner or substitute clip
is introduced. Existing accepted blade/sword/staff and unarmed choices remain.
Female and unknown spear classes are not guessed or silently aliased.

## Source and validation boundary

`SOURCE_PINS.json` records the complete selected GS row, exact worlddb item,
equipment, model, icon/atlas rows, original action rows, decode counts and EOF
checks. `spear-manifest.json` pins the original curves and deterministic bundle.
Original source code and GS binaries were not executed.

Completed here: read-only full-table decode, exact identity joins, fixed source
git-blob verification, 369-track curve export, and deterministic `--check`.
On the integrated tree, production-linked MobileSpearAppearance compiled with
0 warnings/0 errors and completed all39 checks naturally. The shared item-icon
lookup compiled with0 warnings/0 errors and completed205 assertions naturally.
The production Godot C# build completed naturally with0 warnings/0 errors
(1m34.63s). No production or test fix was needed after the initial candidate.
No current-batch TCP, inventory issuance or rendered visual test is claimed.
Visual appearance remains for local user acceptance after the real consumer.

After the coordinated SDK slot is granted:

```text
python3 tools/spear-appearance/export_clips.py --check
dotnet build tests/MobileSpearAppearance/MobileSpearAppearance.csproj --nologo -m:1 /p:UseSharedCompilation=false
dotnet tests/MobileSpearAppearance/bin/Debug/net8.0/MobileSpearAppearance.dll <absolute-project-root>
dotnet build tests/EquipmentItemIconLookup/EquipmentItemIconLookup.csproj --nologo -m:1 /p:UseSharedCompilation=false
dotnet tests/EquipmentItemIconLookup/bin/Debug/net8.0/EquipmentItemIconLookup.dll
dotnet build client/Jianxia2.Client.csproj --nologo -m:1 /p:UseSharedCompilation=false
```
