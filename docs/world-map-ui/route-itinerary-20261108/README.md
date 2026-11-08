# NEW bounded follow-on portal itinerary

The existing map-directory tooltip showed the chosen route's map sequence and its first portal NPC. It did not identify which portal to seek on subsequent maps. The existing read-only route description now also includes the **second, third and fourth** chosen portal entries with:

- Source map name/ID and exact configured portal name/spawn ID.
- Source coordinates and destination map name/ID.
- An explicit unverified warning, or “catalog available, still recheck after arrival”.

Routes longer than four hops state the exact number of additional entries not expanded. The pre-existing eight-hop map-sequence limit and total unverified-link warning remain independent and unchanged. This bounds the additional tooltip content to three entry rows plus one truncation line.

This is NEW planning assistance, not a recovered original itinerary UI. Coordinates are directory locations, not promises about live NPCs, accessibility, fees or prerequisites. The existing first-portal provenance and minimum-hops/fewer-unknown-ties explanation remain. No control, navigation action, automatic route-following, travel permission or source data changed. A future portal appearing in text cannot become a current-map portal request.

## Verification

Actual production `WorldMapCatalog.cs` compiled and executed through the small `WorldMapRouteItinerary` console project. **28 checks passed**, including:

- Exact source/NPC/coordinate/destination text, and current-culture independence.
- One/four/ten-hop routes, independent truncation counts and hidden unverified links.
- Disabled portal scope, excluded intermediate map, unknown destination, blocked future link and unknown first link.
- Unchanged fewest-hops/fewer-unknown tie policy and exact row references.
- Description-only calls preserve selection/generation; future entries cannot acquire portal authority; original current-portal and closed-window gates still apply.

Run from the repository root:

    dotnet run --project tests/WorldMapRouteItinerary/WorldMapRouteItinerary.csproj --disable-build-servers -v:minimal

The recorded run used the **unchanged** existing `tests/qa/active-click-current/run_bounded.py` guard with 120 seconds, 2048 MiB group RSS and 1536 MiB process RSS. Exit 0, 3.51 seconds, peak group 318,864 KiB, peak process 169,080 KiB; no limit termination. The guard's GC heap limit remained unchanged. See `resource-result.json` and `test-results.txt`.

No full Client build, native Godot tooltip/pixel acceptance, Host, movement, transfer or save mutation was run or claimed. This small independent model/text subfeature does not validate or retry the separate exact-ID-search candidate whose full build failed.

## Integration

Based directly on b40e2c87871573553ad2340f415fc12a3b67d7a2. The production change is confined to the `DescribePortalRoute` body in `WorldMapCatalog.cs`. It does not include the zoom candidate, source-audit/images branches or exact-ID-search candidate. Its edit is separate from the latter's search-helper region, which still requires its own validation before integration.
