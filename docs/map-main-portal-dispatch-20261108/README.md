# Actual Main portal intent and automatic dispatch slice

Depends linearly on `8597ede266db8ee49dd753d93d42ce5137213f51`.

Production change: move the existing final portal block of `_Process` into private `TickPortalTravel`, called at exactly the same point after existing ready/hero/camera/map gates. An explicit null-position return preserves the caller's existing invariant. Admission, contact radius, original geometry check, health lifecycle, warning cancellation fence, and no-resend behavior are unchanged.

The headless Godot probe compiles current Main, map View, transport, MapLoader and required source dependencies. It binds native pointer intents to **actual Main.SelectPortal**, not a test Move sender. Real Host State frames are admitted through **actual Main.AcceptPosition**. The original Main Move/FlushMove and TickPortalTravel/SendWarningFencedTravel paths own both outgoing commands on the same GameConnection.

## Fixture boundary

Main's launch callbacks and `_Process` are deliberately disabled by a test subclass. The fixture supplies authenticated/roster-complete ownership only after actual Host messages complete, invokes the extracted post-frame tick explicitly, and supplies the original map 8/25 NavigationMesh in a real MapLoader. Original native-navigation file hashes are checked in QA; no geometry is fabricated. Rendered map scenes and hero/camera are not mounted. This does not prove full production Ready/Receive/Mount behavior, visual acceptance, combat profiles, or TLS. Map 518 remains disabled.

The runtime checks must prove the native button closes the map and establishes the exact pending portal; production FlushMove owns the outstanding revision; Main waits for real movement before automatically sending travel; the actual map transition retires ready/pending/travel state; and the Host's final cold save retains the exact original arrival. No probe-written Move or Travel requests are used.

## Run

Under the existing shared lock and unchanged map guard:

`bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json>`

Keep the endpoint credential and synthetic save private. The client report is `<fresh-ui-stage>/PASS.json`.

## Validation

Passed: current 272-file client source closure and 116-file Host closure, both builds zero warnings/errors. Native Godot pointer events called the actual Main SelectPortal; actual Main Move/FlushMove and automatic warning-fenced Travel dispatched both legs. Actual Main AcceptPosition cleared the old mount/travel owner at each server-confirmed transition. Retired-epoch and wrong-spawn selections were rejected before any command.

Client: 759 checks (includes frame-dependent receive polling), 59 authoritative State frames and 25 roster pages. Host: 122 checks; final cold-save map 8, epoch 4, revision 6 at original X=67.41000366210938, Z=7.599999904632568. No probe Move/Travel writer was involved. This validates the extracted production dispatch slice, not the suppressed Ready/Mount/full rendering lifecycle.

Unchanged guard: exit 0 in 20.84 seconds, no trigger, group RSS 786236 KiB, process RSS 624288 KiB. Disk reserve remained over 25 GiB.

Two earlier ordinary compilation failures are retained: the closure collector first treated comment-only names as dependencies (104 errors), then missed the current `NewWorldMapNpcAdmission` type boundary (one error). Neither started Host/Godot or triggered the guard. The corrected collector ignores whole-line comments and includes the actual admission source; no compiler/guard assertion was weakened. See the failure logs and successful source receipts.

Integration conflict scope: only `client/Business/New_ConfiguredWorldMain.cs` changes in production, adding the private extraction/call/null guard. Preserve unrelated changes to this busy shared Main file when integrating. Availability and source admission are unchanged; 518 remains disabled.
