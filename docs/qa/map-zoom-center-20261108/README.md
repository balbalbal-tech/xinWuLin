# NEW map zoom viewport-center preservation

The current local-map + / − buttons previously rebuilt the map at scroll (0,0), even after the user panned or explicitly located a configuration point. This change captures the visible image center before the rebuild and restores that normalized center after Godot container layout. An axis smaller than its page uses the image center rather than the center of empty page space. The restored offsets are clamped to the new scrollable image bounds. Fit therefore still has zero scroll when the image fits.

This is a NEW display adaptation, not a claim about original NGUI zoom semantics. Zoom steps, source image bytes, calibration, point-location outline, entity filtering, movement, server admission and travel rules are unchanged. No location/navigation request is generated. Opening or selecting a map still starts with fit zoom. Deferred restoration is fenced by the exact view generation and scroll control, so a closed/replaced map cannot receive a stale callback.

## Verification

- Actual pure C# compilation with official .NET SDK 8.0.427 Roslyn and .NET 8 reference assemblies: zero compiler warnings/errors. Actual execution: **46 checks passed**, including capture/restore, round trip, fitted-image blank space, edge clamp, changed pages, NaN/infinity/negative/oversized rejection, and all 11 zoom steps on source-calibrated Quanzhou.
- `tests/WorldMapZoomCenter/WorldMapZoomCenter.csproj` is the reproducible console test project. The initial SDK/NuGet mutex issue required a direct Roslyn invocation for this first execution; no application or mocked substitute was used.
- `tests/WorldMapInputReview/WorldMapHarness.cs` adds actual UI checks for panned zoom restoration, fit, no portal requests and close/reopen before deferred restoration. This fixture compiled against the final Client assembly in 3.59s with zero warnings and errors. Runtime results are separate; compilation does not imply the window checks ran.
- Full Client build: succeeded in 3m25.64s, zero errors, two NU1900 warnings because the NuGet vulnerability cache path was read-only. All production Client sources and shared project references were built, not an API stub. See `client-build.txt`.
- Native Godot execution: **not run**. The existing test README requires the shared QA runtime lock and bounded guard. The guard was found at `tests/qa/active-click-current/run_bounded.py`, but the historical shared lock absolute path was not verified. No replacement lock or relaxed runtime limits were used.
- No Windows GPU, actual Main, Host/TCP, live character or complete-map acceptance is claimed.
