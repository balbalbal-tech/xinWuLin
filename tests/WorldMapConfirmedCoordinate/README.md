# NEW last-confirmed position to read-only coordinate draft

The independent read-only coordinate editor now has an explicit last-confirmed-position fill action. It is enabled only for the player's current map; its click rechecks CurrentInputs, exact current draft/control ownership and selected projection/current-map identity. WorldMapCoordinateDraft.TryCurrent enforces finite values and calibrated bounds. Failure leaves text and marker unchanged. Success fills only X/Z text, clearly labels the most recent server-confirmed snapshot and warns that it is not a prediction or a guarantee of present location.

No automatic location, scroll, marker, focus, clipboard, walk/travel or actual movement-coordinate-editor changes. Existing readonly draft lifecycle and generation invalidation apply.

## Source evidence and lifecycle boundary

Baseline553fc4659b1bd0578334a89d759735de1d62b96d. Main.SetPosition checks map epoch/revision before worldMap.SetLocation(next.X,next.Z); ordinary-motion/road animation updates the hero presentation, not this map snapshot. Map mounting also passes the accepted Position. The reviewed DeathRetirement helper calls worldMap.Close(), which retires controls/drafts. This feature does not introduce its own life-sequence protocol; it relies on existing close/map-owner/generation boundaries and must not be described as a separate life acknowledgement. No Main or death flow was executed.

## Fresh verification

A new compile-only run passed against the previously pinned complete map-class source set:1 candidate CoordinateInspect file+50 published real sources+1 explicit external SourcePrefabView.Descendants boundary,52 total. All26 real View files compile together; no View private members or map helpers are replaced by a facade. csc exit0 in1.427s, no diagnostics, no timeout, leader reaped and process group empty. All52 frozen input SHA256 values rechecked. Source assertions pass. This is a new run, not relabeled prior integration evidence.

No compiled library/native UI/resource load/networking/Main/Auth/Store execution occurred. Full-client build, Godot generated bindings, actual focus/layout and native interaction remain outside this check. The previous class baseline and sole external facade are documented in docs/qa/world-map-class-20261114; this run overlays only the candidate named above.
