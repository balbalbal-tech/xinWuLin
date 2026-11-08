# NEW: incoming portal references for the selected map

Independent branch `cloud/map-incoming-portal-reference-20261108`, base
`b40e2c87871573553ad2340f415fc12a3b67d7a2`. No other candidate dependency or merge.

The selected map's detail now lists up to four catalog entrances leading into it:
source map/name/ID, NPC entrance name/spawn ID, source X/Z, provenance and current
catalog availability evidence. This helps the player discover which other map
contains an entrance, without implying a route from the player's current position.

The original retained-link provenance is distinguished from the NEW guide network.
Unknown future entrances say they need verification in their source map; known
blocked entries retain diagnostics. A catalog-available entry is still labeled
as needing recheck. No availability or action permissions change. This is NEW
read-only presentation, not recovered original UI or a full original network.

Only cross-map incoming links in the permitted source/target map scope are shown.
The entire reference is suppressed if portal walking is disabled for the active
scope. No entries says the current scoped catalog has none, not that the original
game had none. Sorting is deterministic source map, spawn ID, exact portal key;
truncation discloses remaining count and explicitly is not a recommendation.
No clickable controls or request dispatch are added. Existing route algorithm,
travel button, source/owner/generation gates and server admission are untouched.

## Verification and limits

- 29 pure C# assertions passed: incoming vs outgoing/self, stable order, same-NPC
  keys, bounded output, provenance, unknown vs blocked status, absent source,
  active scope, invariant coordinates and unchanged route/request admission.
- Four static UI binding assertions passed; no engine input simulation claimed.
- Actual map View partials plus real source UI dependency closure compiled against
  Godot 4.6.3 with zero warnings/errors. No stubs or disabled analyzers.
- `git diff --check` passed. Existing guard unchanged, 120s/2048MiB total/1536MiB
  process. Test: 3.26s, 312044KiB group peak. Compile: 3.77s, 410376KiB group peak.
- No full client/server build, engine run or rendered/pixel acceptance performed.
  The previous blocked large build was not retried; existing runtime lock remains
  a prerequisite for engine QA. This is not whole-game acceptance.

Commands (cloud toolchain sourced, XDG_DATA_HOME set; C# commands wrapped in
existing `tests/qa/active-click-current/run_bounded.py`):

```
dotnet run --project tests/WorldMapIncomingPortals/WorldMapIncomingPortals.csproj -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet build tests/WorldMapIncomingPortals/ViewCompile/ViewCompile.csproj -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
python3 tests/WorldMapIncomingPortals/check_binding.py
```

Integration: two additive lines before BuildDetailImage in ConfiguredWorldMapView,
plus one new pure helper and isolated tests/docs. No direct edits to route-itinerary,
portal-status, preview-button or destination-filter statements. They are nearby in
the detail method, so preserve them when resolving any contextual patch conflict.
No combined branch build or integration is claimed.
