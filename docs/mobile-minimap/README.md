# Mobile25/8 read-only minimap

NEW mobile HUD adapter of the existing original map images and MiniMapForm transform. Ordinary HUD already has its own25-only minimap; this batch does not change that path.

## Display and source boundary

- Current map25 shows original泉州25.png; current map8 shows original泉州府西8.png. Original MapInfo/SceneInfo/MapSetting rows and source code are pinned in SOURCE_PINS.json. The 246×206 crop follows MiniMapForm.WorldPos2LocPos and RefreshHeroPos, using doubled MapSetting extents and original edge clamps. PNG pixel dimensions are scaled separately, including25's1024×512 pixels.
- The position is **the same existing local movement-prediction presentation used by the visible Hero**, passed once to both AdventureView and the minimap. Caption explicitly says“本机呈现”; the tooltip states this is not an additional server-position acknowledgment. It never substitutes the initial82 position for live motion.
- Only the current connected InMap owner, current map and Hero creation, and ready geometry/Hero can show it. Missing motion, transition43, foreign/unknown map, missing image, nonfinite or out-of-map coordinates hide it. Reset removes the old map/marker. No old image is used as fallback.
- NEW visual choice: reuse the existing original `icon_zishen` self-position dot; do not pretend to recover the source rotating `icon_0040` heading arrow. No direction is implied. Top-right placement follows the existing bounded ordinary HUD arrangement, not an exact Unity screenshot claim.
- The crop consumes GUI clicks. There are no minimap click handlers, requests, pathfinding, portals, NPC/team/enemy markers or ledger writes.

## Assets

Only8.png is a new reconstructed-project asset.25.png already exists in the official fixed project tree and was recovered byte-for-byte from the retained archive. The existing source-icons atlas is reused. All three resources have fixed SHA-256 and original Git OIDs in SOURCE_PINS.json. No generated map artwork.

## Actual local validation, 2026-10-17 UTC

- First focused build: natural exit 0, 0 warnings / 0 errors. First production pure projection/resource/binding run: 36 assertions, natural exit 0. It compares source centered-val2 branches at bounded representative points for both maps, then source boundary/unknown/current gates, exact PNG bytes and the actual shared motion input.
- First Godot production C# build: natural exit 0, 0 warnings / 0 errors. No source or fixture correction was needed during validation.
- All 1,191 broad Shared/Client source-resource inputs and 13 external evidence inputs were captured before the first compile and rechecked unchanged after natural termination. This is a broad inventory, not a compiler-minimal trace. All 9 candidate leaves, 11 read-only source pins and 3 exact PNG resources matched.
- No Host, TCP, rendered HUD, headless scene or physical-pointer acceptance is claimed. Actual in-game layout/motion/click acceptance remains a local visual check.

## Saved evidence

- Pre-build input lock SHA-256: `75b74f6471ada908c3c1193db31c631785505aca2c28e3108c8af4abece9b8ba`.
- Original resource proof SHA-256: `f289aa09726d183cd30ee21d70e8f059e26300cb837f38a7355561a726e28c34`.
- `mobile-minimap-build-first.log`: SHA-256 `09d0af593db554f4cfc83285e82973f093fff299fd160430410a7d4f82ef5172`, natural exit 0.
- `mobile-minimap-run-first.log`: SHA-256 `023e5ec835ac78103c913dcc32995a15420570b143c8b3739d011d33f20efaa6`, natural exit 0.
- `mobile-minimap-godot-first.log`: SHA-256 `3855bbe6042fb160557df082ef5a4c3e8938666a4090da2513be028ca6e43a58`, natural exit 0.

Git and Library publication remain paused. Locally validated candidate, awaiting local integrator sealing.
