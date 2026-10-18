# Current mobile hero portrait

## Scope

This is a NEW display-only connection of the existing original portrait to the mobile HUD. Only the currently admitted male1011 renderer profile is supported. `MobileBootstrapPresentation.ProjectHero` already rejects CreateConfigId other than1011; `MobileHeroPresentation.AppearanceId`, `Gender` and `ModelPath` are finite display policy, not newly recovered wire appearance fields. No avatar-selection or gameplay permission is added.

The original `$ptotoBtn` image uses the existing `SourceIcons` row `icon_0014`. This follows the already implemented `MainWindow.GetPlayerHead` mapping1011 -> row1. The new projection checks the exact supported profile; unknown/other appearance IDs, gender, current owner or source texture remain hidden. It does not infer an image from a suffix.

## Current identity and name

Each HUD update rechecks entered state, exact current map object, current HUD instance, Hero GUID/instance and current creation. The tooltip reads `snapshot.CurrentName` (including the existing actual-creation name overlay); unknown/empty names produce an empty tooltip. Map/character/connection retirement clears the visual before dropping references. Known same-character death does not invent another portrait. No learned, resource or combat state is cached.

The source button is hidden, disabled, non-focusable and ignores mouse input. No click callback is added. The owner control only exposes a plain name tooltip. The former “角色头像尚未开放” tooltip is cleared on mobile binding; other profiles are untouched.

## Layout and resources

The84px source portrait is placed at(8,76); the existing level badge/label move down to(24,168)/(28,181). Resource bars stay at their existing positions. This is explicitly NEW mobile layout, not a claim of original default coordinates.

The original atlas must exist before loading. `SourceIcons` supplies the original mapping; the loaded atlas must cover its region. A failed load leaves the portrait hidden without a replacement drawing or placeholder. No new art or asset is generated or copied into this candidate. See SOURCE_PINS.json for original-byte verification.

## Validation

Actual local validation on2026-10-17:

- First pure model build:0 warnings/0 errors,2.31s; all8 finite projection checks passed, natural exit0.
- First complete Godot C# build:0 warnings/0 errors,1:31.50, natural exit0.
- All922 actual source/project inputs plus7 candidate paths matched their pre-build SHA after execution; zero production/fixture repairs.
- The actual tested Bootstrap includes the preceding task journal entry; both the journal and portrait incremental changes are preserved. Original candidate files remain untouched for traceability.
- Original PNG reused from the already verified skill-panel cache:2308429 bytes, Git blob f54bd6888bccea7d97e6c0ad06a0d4adf03b897e, SHA2560329f7e3ca3e45a7586e6105ede2308e1d1627cad6df9e97ae6bad7db72c26aa. PNG signature/chunks/CRCs and complete decode were checked; the84×84 target rectangle contains7056 opaque pixels. The atlas was visually inspected. The old source_icons.png path and cached UI_Icon alias are the same Git blob; this candidate does not duplicate the image.

These checks do not claim rendered live HUD, hover, server-transition or click-through validation. No network admission, battle/skill/health rules, protocol or original resource bytes changed. Git and Library external publication remain paused.
