# NEW: filter portal entrance rows by destination

Independent branch `cloud/map-portal-destination-filter-20261108`, based on
`b40e2c87871573553ad2340f415fc12a3b67d7a2`. No other map candidate required.

Map details now provide a destination-name/number filter above the portal list.
This is useful when one guide NPC exposes many destinations. It performs trimmed,
case-insensitive destination-name containment or ASCII map-ID substring matching.
It does not search the source NPC name or implement the unpublished #ID syntax.
Clear restores all rows; the label gives shown/total counts or a no-match message.
All separate portal keys remain separate, including options on the same NPC.

NEW presentation adaptation, not recovered original UI. It only hides rows and
resets this list's scroll position. No routes, source data, permissions, movement
or travel requests change. Map-image markers remain unchanged. A filtered-out
row cannot issue a queued travel button callback: the callback now also checks
current generation and visible row before existing scope/request guards.
Filtering does not cancel already accepted requests. The query is local to this
rendered detail view and resets on rebuild/reopen/selection; it is not persisted.

## Verification

- 1,710 pure C# assertions passed using names/IDs from all 189 configured maps,
  synthetic portal fixtures in available/blocked/unverified states, culture,
  case, substring, no-match, clear, multiple destinations and unchanged admission.
  These synthetic links are tests only: not claims that all 189 maps are playable.
- Nine static binding checks passed: placement/counts/reset, generation/visibility
  gates, preserved exact portal request and no request dispatch from filtering.
- Actual full map View partial set and real UI dependency closure compiled against
  Godot 4.6.3 with zero warnings/errors. No source stubs or analyzer removal.
- `git diff --check` passed. No full client/server build, Godot engine/input/pixel
  QA performed. Static checks do not simulate events or prove visual layout.
- Existing guard unchanged: 120s, 2048MiB total, 1536MiB process. Sequential test
  run: 3.26s, 315604KiB peak group RSS. Component build: 4.27s, 411408KiB.
  The previously failed large build was not retried; engine run still requires
  verified shared runtime lock. Disk >2GiB free.

Commands, wrapped by existing `tests/qa/active-click-current/run_bounded.py`,
after cloud toolchain env.sh and XDG_DATA_HOME setup:

```
dotnet run --project tests/WorldMapPortalFilter/WorldMapPortalFilter.csproj -p:BuildInParallel=false -p:UseSharedCompilation=false -- config/configured-world/maps.v1.json
dotnet build tests/WorldMapPortalFilter/ViewCompile/ViewCompile.csproj -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
python3 tests/WorldMapPortalFilter/check_binding.py
```

## Integration

No merge performed. Only the portal row loop in `ConfiguredWorldMapView.cs` plus
new helper/partial/tests/docs are changed. The independently published portal
preview and availability-status branches edit nearby rows. Preserve all changes
when integrating: row collection and visibility guard here, preview button/notice
there, and status-aware text from that branch. Exact portal keys, generation and
scope gates must remain. Combined build/input QA remains required.
