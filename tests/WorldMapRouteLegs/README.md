# NEW read-only route-leg browser

The explicit route-leg button recomputes the existing catalog path and expands at most 16 legs. Every row identifies source/destination map, portal name/spawn and observed versus unverified metadata. Longer routes state the full count and that only the first 16 are displayed; this is never an executable itinerary.

Selecting a leg only opens that leg's source map and reuses WorldMapPortalPreview.TryLocate to inspect its static entrance. Missing image/calibration/layout leaves the source-map directory usable. No route return snapshot is retained. Future entries remain unverified; neither browsing nor positioning changes permission or proves arrival.

Old rows are retired by a local list revision before re-expansion; selection/close/catalog replacement/owner/map changes invalidate the view generation. All row callbacks additionally bind exact catalog/current-map/owner and scope. Deferred image location binds the new view and controls and shares the existing read-only location token, so later explicit entity/coordinate selection retires it. No focus helper or movement/travel request is invoked. Existing approved portal-browse focus remains unchanged.

## Verification

Source baseline 3247a61c; View baseline Git blob850289edf489f59585c29cf8f69f5ad18349ef1e. Removing the one AddRouteLegBrowser call recovers that View exactly. check_source.py passed. Fresh official GodotSharp4.6.3 narrow API compile of actual RouteLegs partial and existing catalog/portal projection helpers with explicit owner facade passed in1.078s, exit0, no timeout, leader reaped and group empty. Six CS0649 warnings are unassigned facade fields. API artifact was not executed.

This is not a full View/client build, controlled GUI execution, native focus/layout validation, calibrated original-image acceptance or networking. No new fake model was used to claim runtime coverage. Real repeated clicks, deferred layout, keyboard/touch interaction and long localized labels still need native acceptance.
