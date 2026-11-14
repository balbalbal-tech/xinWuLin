# NEW read-only coordinate inspection

A separately labeled X/Z input row and explicit `仅定位底图` action inspect an arbitrary coordinate on the selected map. Both current and foreign maps are read-only here. The row exists only after the existing original-map calibration and texture load have produced the actual image viewport and marker. It neither shares the movement input draft nor emits PointWalk, PortalWalk, NPC requests or entity bindings. Enter has no action handler.

Finite invariant-culture decimal/exponent input is checked against the selected map's exact calibration bounds. Empty, comma-decimal, nonfinite and out-of-bounds values are rejected, not clamped. Existing TryCenter performs display scrolling and a Z-inverted marker projection. Edge scroll offsets may be constrained to the viewport as usual; the input world coordinate is never moved to an edge. The result text explicitly states that the point is not a live entity position or movement.

The callback requires the original generation, catalog, current-map/owner epoch, selected map, projection/scroll/marker identity and live visible controls. A retired view cannot act. A successful inspection retires a pending route-entry marker and clears only the existing runtime-monster selection presentation, then displays the coordinate outline. It does not bind an entity. The existing zoom flow may preserve the display outline; input text is not a persistent saved destination.

Only these inputs participate in the existing focus-aware resize delay, and their focus delegate is cleared when the window is cleared. No focus transfer or GrabFocus is added. The historical MapPan/SourcePoint and denied portal-focus helper are untouched.

## Evidence scope

View preimage at ef127bbf: `0954764e1fbd914fcfcca77f0473dff223a22de2`.

Fresh 2026-11-14 bounded checks: 9 passed against the actual new pure helper and existing WorldMapLocalZoom/WorldMapCatalog, with an explicit calibration fixture. They cover center/Z inversion, both boundary corners, no-clamp rejection, nonfinite/empty/comma input, exponent input, unlaid-out viewport and invalid calibration. The new UI helper compiled against official Godot 4.6.3 with an explicit owner facade and calibration fixture. Four CS0649 warnings are the intentionally unassigned facade fields; no errors. Compile/run/API compile exit 0, no timeout, all leaders reaped and groups empty in 1.662 seconds. The API output was not executed.

Source checks cover the actual View hook after image/marker creation, owner/control gates, no request or Enter dispatch, and local resize-focus cleanup. This is not a complete View/Client compilation, original-map pixel/coordinate validation, native pointer/keyboard/layout test or online acceptance. No map resources were downloaded or decoded and no Main/Auth/Store chain ran.
