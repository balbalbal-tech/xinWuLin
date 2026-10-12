# Original Unity skill window restoration (source candidate)

## Scope and actual verification

This candidate restores the original SkillForm presentation. No SDK build, Godot run,
network acceptance, or pixel result is claimed by this source document. The following
checks are prepared, not completed: 68 pure projection checks and 102 Godot widget
checks. A later exact-build result must accompany release.

The previous test UI renamed the original five tabs to filters/pagination, hid four
pages, and changed the basic page to a six-visible-row catalogue. This candidate
returns the five original roles and their original authored artwork, transforms,
fonts, tab selection graphics, and tree slot positions.

## Source identity

Original code repository: `balbalbal-tech/jian2Code`, commit
`28a9d045635b830e32b03ef55364de13c1c4f6d8`.
Relevant files: `SkillForm.cs`, `JiBenPage.cs`, `JinJiePage.cs`, `MijiPage.cs`,
`SubMiJiPage.cs`, `ShengHuoPage.cs`, `SpellChoseForm.cs`, `SkillGroupSlot.cs`,
`PlayerCareer.cs`, `SpellStudy.cs`, `PalyGenreinfo.cs`, `SpellInfo.cs`,
`ResourceTexture.cs`, `TextMgr.cs`, `DBMgr.cs`, and `STRING_TEXT_TYPE.cs`.

Original resource repository: `balbalbal-tech/jianxia2`, commit
`10997606fbcb870f23762487239e6a5fa9f7db72`.
`Assets/Resources/SkillForm.prefab`: 9,603,040 bytes,
Git blob `a21a7e4d64ca2ff21b97961d5b09fadf4d584fa1`, SHA-256
`bd2a8736e548cb42a11b5f6ecba3b73b9ce41900b2208605030190e08ee76ace`.
Original exported `client/assets/ui/source/LegacySkillForm.json`: 8,994,121 bytes,
Git blob `6f9efec34f4e9a14c369bb561ca370e4aaa02934`, SHA-256
`2c76c79703cc8ada3c1c0b1c378180627c06e691c3a30692b9cc674c83a3a43f`.
Both actual byte streams were recovered and verified. Their size-related connector
read failure was a transfer limitation, not missing original content.

Original `UI_Skill.prefab` blob `de5ac5ab01f60d4b5c8e521b763f8d825f13cf84`
contains 412 sprites. All 374 distinct sprites referenced by the 395 study rows are
present. Its material GUID `f0fa5212b17de0e4e8572f9518635b5b` resolves to
`Assets/Material/UI_Skill.mat`, whose texture GUID
`43fab840a0c7ff346b03208f24e59599` resolves to `Assets/Texture2D/UI_Skill.png`.
All 22 career icons are present in the original `UI_Icon.prefab`. A small
`runtime-career-icons.json` adds their exact original rectangles/padding; 681
existing UI_Icon sprite occurrences in the retained export match this atlas.
The existing skill index has all study sprites but does not include career sprites.

## Exact display data, no runtime database dependency

Existing original worlddb SHA-256:
`53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`.
The original declarative readers decoded 395 `auto_spell_study` rows,
23 `auto_paly_genreinfo` rows and 1851 `spell_info` rows. Every selected table
was checked for declared count, complete row boundaries, duplicate keys and zero
unread bytes. Names/descriptions use the original `(textType << 32) + id` key.
These results are compiled as static display rows. The running client neither
loads nor decodes worlddb.

Original basic rows use career × 100 + 97..99, skipping absent rows exactly as
JiBenPage does. Emei Buddhist career 10 has two entries, not an invented third.
The original 22 advanced grids retain 290 authored child positions. They use
career × 100 + original child index + 1. Wudang Taoist's separate three slots use
original starts 5/8/11/14/17/20 for water/timber/gold/wind/soil/fire.

## Cross-version and temporary-test differences

- The existing, explicit GS-to-client root-skill display mapping joins to original
  SpellStudy. All 22 careers have one unique GS sect/route pair. This is a NEW
  bounded display bridge, not a claim that the original network protocol used it.
- Original names, icons and descriptions do not grant learning, levels, casting,
  or shortcut authority. Only saved server skills can bind. Wrong source IDs,
  names, ambiguous identities and derived-family aliases do not bind a root slot.
- A saved matching actor supplies actual sect/route. A missing actor identity is
  displayed as waiting, not inferred as a test character.
- The all-faction test character has sect 0 and no original single career. Only
  this character gets a separate, explicitly test-only career browser. It does
  not rename or replace any original tab. Ordinary characters select their exact
  original tree automatically.
- Original learned-level selection then original shortcut selection is retained.
  Current server shortcut persistence remains session-only, and the existing nine
  available shortcut slots remain unchanged. Reserved first-slot lightness skill
  is not invented.
- Original manual/submanual/life pages retain their layout, with honest unavailable
  service status. Learning/upgrading, manuals and skill stones are not fabricated.
  Existing independent life-skill/crafting entry remains available elsewhere.
- Static descriptions describe the original skill. Execution status is separately
  marked as the current test proxy or unavailable. Original NGUI colour tags in
  bound text use the existing rich-text adapter through a page-scoped lookup;
  artwork, original text, source widths and type size remain.

## Prepared regression scope

Pure checks cover all 22 pair mappings, original basic row counts, exact learned
identity, unsaved/unknown/forged/ambiguous inputs, original Wudang switches, and
server-book level/slot bounds.

Godot checks load the real retained form, exercise original tabs and skill/level/
shortcut controls through viewport mouse input, and inspect each original tree's
unchanged local slot coordinates. The test-only career picker is exercised by
its actual selection signal. Saved input is synthetic and explicitly labelled;
this is not TCP/authentication/GS execution coverage. It also checks page-retired
callbacks, suspension, normal-character auto-selection, reset and a new owner.
A separate real GS24 Host/UI regression must run after composition with its
published production version.

The original `WugongSlot.ShowLevel` runtime styling overrides the prefab default:
learned-level labels use font size 30 and `ColorTools.Text_Yellow` (`FFFF00`).
This is applied to both ordinary advanced slots and Wudang alternate slots;
the prepared native checks assert the exact level, font size and color.
