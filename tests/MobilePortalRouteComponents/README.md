# Map 25 ↔ Map 8 route component regression

Run from the repository root with the installed .NET 8 SDK:

```sh
dotnet run --project tests/MobilePortalRouteComponents/MobilePortalRouteComponents.csproj -- .
```

The test loads the current pinned 25↔8 portal policy through `MobileWalkPortal`, resolves each opt-in mobile map bundle, and loads both checked-in navigation payloads with the production `MetricNavigation` component. It checks the exact source and target identities/coordinates in both directions, scene/resource identity, exit-to-portal path reachability from each bundle spawn, walkability of both arrival points, and rejection of wrong-map or malformed navigation data without mutating the already loaded map components.

This is a CPU component regression for portal policy and navigation loading/path planning. It does not run the TCP Host travel protocol or prove persistence across a real server restart. The broader existing `tests/MobilePortalTravel` TCP test also covers both directions, exact destination map/arrival, cold reopen, and injected target publication failure, but its run currently stops at Host initialization because this checkout lacks the required native `business_lua` library. No library was fabricated or substituted. In-game acceptance remains for the user.
