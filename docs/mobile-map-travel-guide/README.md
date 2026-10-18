# NEW read-only map and return guide

## Actual gap

The old CombatTest NPC has its own explicit travel-out / return-to-town service. It is preserved. The current mobile Starter261 menu has no teleport command: the admitted 25/8 profile walks with actual 47/49 into an original portal's 2-unit activation area. Before this patch its menu did not explain that route; the mobile HUD described map 8 generically. Existing server Chase/DensityChase/Wander capability refusal notices and real character-leave error handling are preserved.

This patch adds a read-only explanation to the existing wild-elder menu and to the mobile system menu. The system entry reuses the original `$WorldMapBtn` source widget and its art; the two original return/logout entries keep their actions. The explanation uses the original NPC panel as a text/close surface and adds no teleport button. It remains available for looking up the reverse portal while in map 8.

## Authority and source data

- Current map identity comes from the current production facade's admitted 44/42/82 owner. Loading, disconnected, retired or mismatched owners return no guide. The UI reads that owner again at click time and checks its complete map identity against the currently displayed HUD map.
- The existing successful AuthResult must exactly match the selected RuntimeMode before the facade can establish this owner. Only behind that current InMap chain can `EnableCrossMap && map.PortalTravel` be described as the current session supporting cross-map travel. A flag alone, a failed/mismatched authentication, or a loaded-but-unentered map cannot claim support. No new capability or authentication field is introduced.
- Portal objects, full names, source/target IDs and coordinates come directly from the existing shared `MobileWalkPortal.ForMap` values used by the actual Host. Current/target Chinese map names come from those source portal names; an unknown or changed source shape has no fabricated fallback name/endpoint. Coordinates remain exact doubles and are rounded to three decimal places only for display. This is a current-map explanation, not an authoritative live hero-coordinate display.
- The text explicitly reserves final transfer validation to the server. It cannot infer all server capability requirements from client flags. Unsupported/disabled scope is stated without enabling it. Returning to the character list is explained separately and never described as returning to town.

Opening/closing this guide sends no business, movement, task-close, character-leave or teleport request. The Starter261 local panel is dismissed without issuing its normal server Close; reopening uses its existing service flow. Existing server task/session and travel gates are unchanged. The new provider is a read-only method group added after the existing optional clock presentation parameter, so there is no cached stale role/map result or constructor/auth edit.

## Validation boundary

Base is the locally tested `integration/mobile-combat-shortcuts` snapshot. Publication is paused. The first focused build and first Godot C# build completed with zero warnings/errors; the first finite receiver consumer passed 39 checks and exited naturally 0. No production/fixture correction was needed after the source lock.

Completed narrow checks: source-backed pure formatting plus synthetic-loopback production client auth/loading/42/82/43, disabled/cross-map profiles, rejected RuntimeMode mismatch and FIFO proof that reading the guide emits no request; followed by Godot C# production build. This is not a new Host transfer test or rendered UI acceptance.


### Actual local result (2026-10-17 UTC)

The focused build completed in 9.70 seconds, with no Host project reference. The 39 checks comprise 8 pure/unconnected projection checks and 31 production receiver checks over four synthetic loopback connections. Three connections cover map25 with cross-map disabled, map25 with cross-map enabled, and map8 with cross-map enabled. Each uses correlated successful AuthResult, actual framed 44/45/42/82 inputs, verifies that unentered/auth-only state exposes no guide, reads the guide repeatedly, proves no extra output before its FIFO marker, and delivers 43 to retire the guide. The fourth uses a mismatched RuntimeMode and confirms that the production client fails rather than claiming cross-map support.

The endpoints retain the existing source double values. Formatting is independently checked under French culture so display rounding cannot change the coordinate delimiter. Unknown maps have neither an invented name nor an invented portal. These are controlled synthetic peers, not a production Host travel admission or real gameplay transfer. The new UI entry/binding is production-compiled and source-reviewed, but no rendered panel/pointer acceptance is claimed.

The prebuild inventory contains 1159 broad Shared/Client/source-resource and explicit fixture leaves, plus the environment input. All were reconciled byte-for-byte after both builds and the receiver run. This is a conservative inventory, not the compiler's minimal dependency trace. The candidate's eight non-document leaves remain exactly the compiled/tested bytes. There were no failed builds or runs to discard. No old travel command, world store, launcher capability, RNG or resource quantity was modified.

Preserved logs:
- `integration/validation/mobile-map-travel-guide-build-first.log`: natural exit 0, SHA256 `1536b0703b5c624cc4e4896bd43c019dcc6b3e78a17bedd7b5ec59a31c36f20e`.
- `integration/validation/mobile-map-travel-guide-receiver-first.log`: natural exit 0, SHA256 `d781be4b996df12aac2b96bbfb1811498794372ad3e8797cb0b8780ee900e816`.
- `integration/validation/mobile-map-travel-guide-godot-first.log`: natural exit 0, SHA256 `3717e9b260cd7bbad2c99c86b6412986df76c95424b49eab2803931c16311364`.
