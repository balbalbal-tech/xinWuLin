# Mobile K skill panel: measured text layout

## Confirmed defect and minimal repair

The actual retained Godot nodes reproduced two overlaps at 1440×900: the description extended 16.5 px into the level label, and the long status text extended 38.83437 px into the skill-list region. The existing six skill bindings, original icon regions, six destination cells, close controls, slot swap, role replacement and stale-callback guards already worked.

The repair keeps the original text widths and font sizes. The five bound detail labels are laid out in source order using their current measured text heights and authored minimum heights/padding. The long status receives a clipped scroll region ending at the existing list's top. This is local to the mobile panel; the general source-table layout code is unchanged. Status and list retain independent scroll offsets. No protocol, skill grant or casting admission changed.

## Original evidence

`balbalbal-tech/jian2Code`, commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`, `JiBenPage.cs`, blob `9a64de6f2c0fa3455d0cb25cecb00c9d43c23fa8`, SHA256 `43fb71c272468fc6f034e6fec27977022ceeada585631b2cea92f5850417d61a`: `ShowWuGongInfo` binds the detail texts and calls `m_infoTable.Reposition()` through `WaitOneFrame`. The retained source table has one column, vertical sorting, inactive-child exclusion and vertical padding 1.

The original retained JSONs were recovered from fixed xinWuLin commit `c373619c8ec4c3d7a9e2dc6a7f815a698495452f`: LegacyMainWindow blob `8cc2d99dd50e79697ba3edfe5b61e04d352442ce` (1,085 nodes), LegacySkillForm blob `6f9efec34f4e9a14c369bb561ca370e4aaa02934` (3,903 nodes). Exact source, OID/SHA proofs and resource manifest are retained with the local audit. The isolated probe uses 24 exact existing original resource paths, including 16 fully decoded PNGs and the original fonts; no replacement atlas or system font is used.

## Actual finite validation

- Original baseline client build: natural exit 0, 0 warnings/errors. Actual-node baseline: 50 checks, natural exit 0, reproducing both overlaps. This baseline success means reproduction, not repaired layout.
- Final client build: natural exit 0, 0 warnings/errors (1:27.71).
- Final actual-node probe at 1440×900: 58 checks, natural exit 0.
- Same compiled probe at 960×600: 58 checks, natural exit 0.
- Both final sizes check all five detail blocks for ordering/overlap and viewport containment; status/list clips and all six destination colliders fit the viewport. The full status remains available by scrolling. Original icon textures/rectangles, six rows/names/current slots, both close controls, real slot swapping, role replacement and stale callbacks are exercised.

The two intermediate failed runs remain recorded. The first exposed use of an ancestor-only coordinate helper on sibling controls; the second showed the generic owner bounds were much larger than the actual text blocks. Status coordinates were changed to a common-parent transform and detail layout now measures only the five bound texts. No earlier log or failure was overwritten.

The final lock contains 1,037 actual source/project/scene/resource inputs. The probe builds real production GameUi/SourcePrefabView nodes and calls real panel callbacks, with a synthetic confirmed learned book and a minimal modal host. It does not connect to a game server or load a map. These are node/binding/layout checks, not GUI visual acceptance.

## Reproduce in the restored test tree

Build `client/Jianxia2.Client.csproj` with the provided environment, single process and shared compilation disabled. Run `res://QA/MobileCombatSkillPanelProbe.tscn` with Godot 4.6.3 mono headless. `MOBILE_SKILL_PANEL_EXPECT_BASELINE=0` enables fixed assertions; `MOBILE_SKILL_PANEL_SMALL=0` selects 1440×900 and `1` selects 960×600. Original-resource inputs must be restored and verified first.

The opened-detail MP/resource refresh issue is a separately queued change; it is not included here. Session arrangement persistence behavior is likewise unchanged by this batch.
