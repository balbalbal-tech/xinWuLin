# Lesson snapshot identity consistency

This is a controlled client protocol regression, not a demonstrated live-game map25 trigger. The real server does publish equal-revision state on Daxumi expiry, but its casting/window scope is map8 while teacher24849 is map25. Those facts do not prove that expiry can occur concurrently with this teacher page. Do not describe the controlled packet below as a reproduced cross-map gameplay bug.

The established client inconsistency is narrower: `ReceiveCombatPracticeControl(Changed)` installs a new `Lesson` object, even if the visible signature remains equal; the UI callback requires reference equality with its captured lesson. A text-only render cache can leave a visible enabled action bound to an obsolete object. The fix retains that safety check and refreshes the view when the actual lesson reference changes. Identical references still deduplicate normal ticks.

The whole current lesson controller/helper and the published exact Submit/Receive/view excerpts are compiled. Published 19/20/24 fixture files remain unchanged. `check_sources.py` binds the two selected compilations and regenerates the published excerpts in memory; its new identity document records the current whole controller rather than modifying the historical fixture manifest.

Ten intended checks exercise a real supply offer, stable unchanged ticks, real Receive replacing a lesson at equal actor/player revisions, stale callback rejection before redraw, unchanged text/signature but new action after redraw, stale callback rejection afterward, stable new-reference ticks, one explicit real Supply, repeated-click/pending/no-optimistic-Gas, and Close plus late reply without restoring old view/callbacks. The existing 24 pending-reopen assertions are an additional required regression run against this new whole controller.

Connection, transport send, NPC/scope facts, UI/Godot objects and sibling combat observers remain explicit doubles. No real Daxumi clock, map25 sender, full Main/Host/Store/TCP/Godot or game acceptance is covered. Preparation and static binding are not compilation or test-pass evidence.
