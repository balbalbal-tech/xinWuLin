# Prefer a nearer first entry among otherwise equal map routes

World-map tooltip route selection now receives the current map position. It still prioritizes the fewest portal transitions, then the fewest unverified future links. Only remaining ties prefer the first portal with the smaller straight-line distance from the current position. Final ties retain deterministic spawn/key ordering. The distance stays attached to the first leg through the whole path, including merging branches.

This is a NEW presentation rule, not original route restoration. Straight-line proximity is not a navigable walk length, actual travel time, cost, eligibility or guarantee. The tooltip explicitly says so. There is no automatic movement or transfer. Current-map first-leg availability, allowed maps, directed edges and existing admission checks are unchanged. Map 518 remains disabled.

Existing three-argument PreviewPortalRoute and four-argument DescribePortalRoute overloads remain with their old signatures and behavior. New overloads accept optional-position values explicitly; missing/nonfinite coordinates use the original stable tie rule. Overflowing distance calculations also fall back to a stable maximal cost. The view supplies its own current state coordinates, not selected-map coordinates.

## Validation

The independent component compiles actual WorldMapCatalog.cs and tests near/far/equal positions, missing/nonfinite inputs, fewer-hop precedence, unknown-link precedence, blocked first legs, map allowlists, directionality, record identity, merging graph updates and exact tooltip wording. It also reruns the prior 1–4095-hop summary regression. The one view call now supplies its existing current X/Z to the tested overload. This is not a full client rebuild or Godot visual acceptance.

Production changes are limited to the Catalog overloads/priority and the existing ConfiguredWorldMapView tooltip call. The branch continues a04be2734 and does not touch shared startup files, Host, original resources, or availability configuration. Mobile 241/240 prison authority remains unresolved; this feature does not infer it from GS or FakeServer.

Result: 27 new and 82 regression checks passed; both source builds reported zero warnings/errors. Unchanged guard completed in 5.77 seconds without a protection trigger.
