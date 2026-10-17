# Mobile bamboo-bow presentation, stage 1

Base: `balbalbal-tech/xinWuLin@5703134485dda563ac8407790022ccac2a9157d0`.

This finite presentation batch adds original 竹木弓 item1008. The separately
published iron-spear supply still admits only item1006. This batch does not
issue/admit the bow, alter the old six-item inventory or medicine cells6/7,
change GUIDs or capabilities, or add bow combat/range/arrow mechanics.

## Exact source chain

GS `weapon.txt` line168 identifies `(genre0, detail4, particular108)`, named
竹木弓. The original worlddb item1008 has that exact catalog tuple, thirdClass5,
icon30619 and attach11. Its equipment row selects model4237 and handType1;
resource4237 is `wea_bow_3`. Alternate1090 and similarly named bows are not
inferred. SOURCE_PINS records the complete source rows and decode checks.

Original PlayerController assigns handType1 to Lweapon. Original
FashionComponet attaches Lweapon to `$zuoshou` and NeedMerge to `$youshou`.
The registered appearance record now supplies that exact socket to ActorView.
Only this closed bow uses the left hand. All six published weapon witnesses
retain their right-hand socket. Unknown and dual-hand rules fail closed; this
is not general support for dual blades. The existing removal-first mesh swap,
identity guard, original root reset and loader remain unchanged. A failed
new load cannot leave the old authoritative weapon mesh behind.

The model glTF, binary and texture are already in the official project, and
are not duplicated as new assets. Their three OIDs are source-pinned, but the
current cloud checkout has restored and SHA-verified the glTF only. The two
binary/texture files remain unrestored locally. The optional local byte checks
explicitly SKIP those two missing files; they are not passing model or rendered
verification. No placeholder files are supplied.

Icon30619 uses original UI_Item sprite
wea_gon_001a0, rectangle1494,980,88,94 and padding14/14/18/12 (left/top/right/bottom).
The existing UI_Item_d6c2b728b1.png atlas is reused.

## Three original male actions

Source selection is bodyType×10000 + itemThirdClass×100 + state:

- 10500 NormalStand0 → g_stand2_m1, authored extent1.6666667s.
- 10502 Walk2 → g_move_m1, authored extent0.9333334s.
- 10503 Run3 → g_walk_m1, authored extent0.6333334s.

The fixed original Unity files contain 123 tracks each, sampleRate30,
legacy1 and loop2. Their complete path/kind sets equal the supported male rig
track set. The deterministic bounded bundle uses the existing handedness
conversion and 30Hz Hermite sampling. This JSON curve adapter is a NEW
reconstruction implementation; the animations themselves are original.
Walk2 and Run3 remain distinct. Current unarmed/sword/blade/staff/spear clips
are unchanged. No female bow animation or unknown category is substituted.

## Verification boundary

Completed in the exact integrated tree:

- Original source joins and all three curve git-blob/SHA256 pins verified;
  deterministic exporter --check passed for 369 literal tracks.
- MobileBowAppearance compiled with 0 warnings / 0 errors and naturally exited0:
  52 actual assertions, including one verified existing glTF OID. Two model
  assets were explicitly SKIP (unrestored bin/texture), not counted as passing.
- EquipmentItemIconLookup compiled with 0 warnings / 0 errors and naturally
  exited0 with 216 actual assertions across the19 source-closed icon identities.
- Production Godot C# compiled with 0 warnings / 0 errors, natural exit0,
  elapsed1:38.42. No production source repair was required.

These results cover source selectors, literal curve data, icon identity and
production compilation. No TCP, issuance, arrow combat, rendered visual or
Windows launch result is claimed. Pose and attachment remain for local visual
acceptance after a separately admitted real consumer and complete local assets.
The original GS binary and original Unity scripts were not executed.
