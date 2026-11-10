# Historical fixture receipt label correction

Two later fixtures inherited a descriptive sourceBasis string from the resize/focus fixture: “pinned current production closure; synthetic focus notification, no OS focus delivery”. The synthetic-focus wording is stale for WorldMapZoomQueryNative (baseline and candidate) and WorldMapCuratedNpcNative. Their actual Probe sources and reported assertions do not use that focus-notification scenario.

The actual scopes remain the exact ones documented by their RESULTS/README and Probe: ZoomQuery tests real keyboard input followed by visible zoom clicks; CuratedNpcNative tests injected mode/query control signals plus physical NPC row clicks, source order and owner retirement. This correction does not claim popup-keyboard validation for the204 run. Actual currentSources hashes, source pin files, PDB/PE identities, raw outputs and compiled artifacts were not changed. No test was rerun to correct prose, and the historical receipts remain byte-for-byte intact.

The later WorldMapCuratedNpcKeyboardNative preparation now uses its own accurate descriptive sourceBasis. The prior stale description is not evidence that either old fixture ran the resize/focus scenario or used a different source closure; inspect each recorded source map and Probe for the actual compiled/runtime scope.
