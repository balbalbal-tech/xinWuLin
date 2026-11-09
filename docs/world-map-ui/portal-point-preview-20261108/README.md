# NEW: preview a portal entrance on its source map

Independent branch `cloud/map-portal-point-preview-20261108`, based on main
`b40e2c87871573553ad2340f415fc12a3b67d7a2`. No dependency on the exact-ID search,
coordinate-draft, route-itinerary, portal-status or minimap candidates. No merge.

Each entrance row now has **定位入口**, separate from **前往传送NPC**. It scrolls
and highlights the source map's static entrance coordinate on the original local
image, preserving current zoom. This helps inspect an entrance before deciding
whether to walk there. It also works for a selected remote map, where walking is
still disallowed. Known-blocked and not-yet-verified entrances may be previewed:
a highlight is not availability, live NPC position, arrival, or travel permission.
This is explicitly a NEW convenience, not recovered original UI behavior.

The View uses the same static point outline as entity previews. Selecting another
point replaces it; rebuild/close follows existing lifetime behavior. The callback
checks current view generation, detail mode and row visibility. The pure helper
requires the exact row object from the current catalog, matching selected/source
map, allowed source map, valid original calibration, finite in-bound coordinates
and valid scroll geometry. Destination permission is irrelevant to this read-only
source preview; existing travel button and server checks remain untouched.
No image/calibration means disabled preview. Layout failures show a no-action
notice rather than implying success. No request events are called by this control.

## Validation

- 10,915 pure C# assertions across all 173 original calibrations passed. Coverage:
  corners/centers, available/blocked/unverified, source restrictions, target outside
  preview scope, copied-row rejection, wrong map, invalid layout/calibration,
  unchanged portal availability and old action retirement after close/owner change.
- Ten static binding assertions passed, including generation/scope checks and no
  gameplay dispatch. These do not simulate Godot events or prove rendered layout.
- Actual complete map View partials and real source UI dependency closure compiled
  against Godot 4.6.3 with zero warnings/errors, no stubs or removed analyzers.
- `git diff --check` passed; disk has >2GiB headroom.
- No full client/server build or Godot engine/interactive/pixel QA was run. Those
  remain unverified; the previously resource-failed full build was not retried.
  Engine tests still require the verified shared runtime lock. Not full-game QA.

Existing guard `tests/qa/active-click-current/run_bounded.py` stayed unchanged:
120s timeout, 2048MiB group, 1536MiB process. Tests took 3.51s/339968KiB peak group;
component build took 4.26s/406564KiB peak group. Logs and guard results are adjacent.
Commands after toolchain env.sh and its XDG_DATA_HOME, wrapped by that guard:

```
dotnet run --project tests/WorldMapPortalPreview/WorldMapPortalPreview.csproj -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet build tests/WorldMapPortalPreview/ViewCompile/ViewCompile.csproj -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
python3 tests/WorldMapPortalPreview/check_binding.py
```

Integration: three additive lines in `ConfiguredWorldMapView.cs` plus new partial,
helper and isolated tests/docs. The portal-status candidate changes nearby label
and action-tooltip statements; this branch intentionally does not edit those
statements. Combined integration review/testing is still required, not implied.
