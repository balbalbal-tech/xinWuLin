# Warrant client acceptance

The business screen and officer lifecycle page now open an authoritative held-item view. Selecting an actual canonical GDP(2,0,338) inventory object sends its server-issued ItemIndex with profile, lifecycle, actor and warrant revisions. The source dialogue renderer displays only the server's text and opaque choices. Choosing travel never sends map, coordinates, VIP facts, task writes or an arrival signal.

The page displays actual actor map/raw coordinates, fight flag, source outcome, NewWorld/Fight prefixes, save status and pending arrival separately. A separate production combat-state query supplies any actual encounter. Source menu, close, refresh, return, logout, disconnect, character replacement and same-revision ephemeral expiry share the existing ownership fences. Newer actor snapshots cannot be overwritten by an older travel response; the owned response is consumed, its stale menu discarded and current item state re-read.

Warrant event sequences are scoped to each operation receipt. The UI uses warrant revision plus event sequence, preserving a later NewWorld #1 after an earlier Say #1 and deduplicating same-receipt refreshes. The business event label distinguishes peace0 from fight1.

## Checked

Final client rebuild: zero warnings and zero errors. Headless Godot 4.6.3 runs passed 901 assertions:

- Warrant envelope/controller boundaries: 263
- Existing experience boundaries: 64
- Existing combat envelope, view and replay: 186, 9 and 11
- Existing wanted, turn-in and lifecycle boundaries: 54, 102 and 212

Evidence and exact source hashes are in `warrant-results-20261006/WantedWarrantClientVerification.json`. Per-scene reports and logs, the final build log and aggregate regression summary are in the same directory. An initial engine launch failed before the scene because writable XDG directories were not configured; the final runs use candidate-local runtime directories.

These are explicitly synthetic controller/transport fixtures and retained model checks. Real-host source travel, combat, persistence and relogin are verified separately by `WantedWarrantControllerLiveAcceptance` and the real host fixture. This document does not claim those results.

## Remaining presentation boundary

The known original UI closure still lacks ten required resources, including the original UI atlases and both simhei font paths. Original menu/manual mouse acceptance is unavailable in this checkout. The production path reuses the existing source menu renderer; no replacement original bag, icon, font or NPC asset was fabricated. No original GS execution, free movement, terrain projection or publication is claimed.

Run `run_wanted_warrant_regression.sh` only under the shared serial build/engine lease, using the already approved SDK, Godot and package cache.
