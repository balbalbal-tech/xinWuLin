# Real Main world-map interaction — PASS 42

2026-10-30, independent fresh local QA stage. Actual Business scene, reconstructed production Main/Client and actual route Host, real Godot GUI mouse/key input. No private Open/Select call, injected network message, teleport, or authority mutation.

## Observed
- Original HUD `SourceHudWorldMap` opens the actual Main world-map window; original world PNG is present; authoritative current map 1 is marked with ●.
- Actual pointer focuses `WorldMapSearch`, actual keyboard types 25. Product substring semantics correctly return 25 **and 125**; exact rendered row set equals the actual catalog query.
- Real click on fresh `WorldMapSelect_25` opens map25 detail. Remote portal buttons remain disabled; authoritative map1, epoch2, instance unchanged. Searching 1 and clicking its newly generated row selects current-map detail.
- Actual Close removes the full-screen blocker without removing the visible 275-entity world. Real ground movement succeeds. A second real HUD opening and Escape closure again restores ground movement.
- No attacks; player/target HP100; no cross-map operation. This proves list-generation fencing does not break normal search-and-click, not reproduction of the queued stale callback race (covered by the separate component test).

## Exact baseline / bounds
- Client SHA256 `6463d57c0d5c40e2408227edbacbad53764fe22fca1a1ef18af350eafa43b27d`, full world-map UI build, production main da636c0.
- Host SHA256 `a1b390f9b4e516fbe0bdc96e50ab453975a94004221941cc069065cc3494e848`, route build, production main4e1dbc3.
- 757 exact QA inputs: frozen run8 closure plus **only four original art files** in resource-additions.json. Original resources were independently copied and checked against UI owner's verified manifest. QA hash checks are not product restrictions.
- Runtime lock; total300s, engine90s, group6144MiB/process4096MiB caps. PASS42, observer14.208s, total24.58s; peak group1,820,488KiB/process1,391,044KiB. Host/probe builds zero warnings/errors; engine zero ERROR/WARNING; engine and Host exit0; explicit HOST_STOPPED.

## Preserved negative and reproducibility
- `main-world-map-run1` is a retained FAIL: QA erroneously expected query25 to return only25. Real HUD/texture/current-map marker/keyboard search had succeeded. Existing substring search correctly also matched125. Run2 fixes only the observer expectation using the actual catalog's Search contract, retains strict real click/membership/movement assertions, same production binaries and budgets. No product change made.
- Probe/support under `recovery-2350/client/main-world-map-probe`, resources under `main-world-map-resources`; full run2 including fresh save under `main-world-map-run2`.
- Based on portable Main support, with only independent observer/resources extensions. Production Client/Host are referenced DLLs; resources copied, no original binary execution. Reflection is read-only; no protocol mutation. No private token/READY data published.

Scope: Linux headless actual Main GUI with original art and fresh map1 server. **Not Windows/BAT validation, not all-map visual coverage, not actual cross-map travel, and not old screenshot root cause.**
