# Distinguish unverified source portals from verified rejection

The runtime retains source portal links for future maps with `AvailabilityKnown=false` when those maps are in the active scope but the portal has not been observed in its source-map roster. The map's route preview correctly treated these as unverified planning evidence. The detail row and disabled-button tooltip instead called `Blocked(...)`, labeling the same evidence “currently unavailable” and presenting the retained source note as a diagnostic code.

This NEW presentation fix carries the existing evidence flag into both displays:

- **Unverified:** “待核验：来源连接尚未在其所在地图核验；是否可通行仍未知。” Remote rows say to reach the source map first; a current-map unverified row still cannot initiate travel. Scope restrictions remain visible.
- **Known unavailable:** all existing reason wording and diagnostic codes are preserved.
- **Known available:** existing local-walk/remote/scope instructions are preserved.

No availability flag, route algorithm, UI disabled condition, request gate, server code, navigation or save rule changes. Merely visiting a map does not convert an unknown catalog row into an admitted portal. Only the existing source of current roster evidence can replace it. Existing five-argument feedback callers retain their previous known-status behavior via the default argument.

## Actual checks

- **40 C# assertions passed** against the real `NewConfiguredPortalFeedback.cs` and `WorldMapCatalog.cs`: unknown/known state wording, all existing failure codes, old call compatibility, current/remote/scope variants, inconsistent unknown+available presentation, route-planning-only use and current-map/stale admission boundaries.
- **4 static view-binding checks passed**: the existing label and tooltip pass the evidence bit; button disabling and portal callback admission remain unchanged. These are explicitly static checks, not a compiled or rendered UI test.
- The unchanged existing process-group guard ran the small console project with 120 seconds, 2048 MiB group/1536 MiB process RSS and its original GC heap limit. Exit0 in3.01 seconds; group peak303,112KiB, process peak155,660KiB; no resource-limit termination.
- No full Client build, Godot, Host, movement/transfer, Windows pixel or live-save test was run or claimed. This independent text/model change does not retry or validate the blocked exact-ID-search full build.

Reproduce:

    dotnet run --project tests/WorldMapPortalStatus/WorldMapPortalStatus.csproj --disable-build-servers -v:minimal
    python3 tests/WorldMapPortalStatus/check_view_binding.py

## Integration

Based directly on b40e2c87871573553ad2340f415fc12a3b67d7a2; no other map candidate is included. Production edits are the pure feedback class and the existing portal row/tooltip binding in `ConfiguredWorldMapView.cs`. This does not modify the route-itinerary, search, zoom or resource regions. Reconcile adjacent context if integrating the separate search-tooltip candidate, and retain both evidence-bit arguments and original disabled/request gates.
