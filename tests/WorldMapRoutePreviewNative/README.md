# NEW explicit read-only route reference

Remote-map detail now offers an explicit button to view the existing route
reference, rather than requiring directory hover. It shows a labelled snapshot
computed on that click; clicking again refreshes from current coordinates. It
never starts movement/travel, and preserves existing scope and route algorithms.
Current-map detail has no cross-map preview button. Disconnected destinations
state that no known available-first-leg route exists. Unknown later links and
server checks remain explicit. Scope/catalog rebuilds retire displayed snapshots;
window/owner generations retire old callbacks.

r2 passed 54 actual View checks including native pointer clicks, current-map
absence, disconnected destination, first-entry choice, unknown future link,
position refresh, blocked/restored scope, empty replacement snapshot and owner
retirement. Navigation events remained zero. See PASS.json for exact count.
This is component input evidence, not full Main, authoritative travel or pixels.

The first run compiled and passed normal preview/refresh checks but failed its
blocked-scope assertion: the fixture used null scope with false, while the real
API defines null as unrestricted (portal-walk enabled). r2 uses an explicit map
set and false. Production admission was not changed to satisfy the test. The
first stage, Probe, receipt and failure log are preserved.

Preparation lesson: inspect actual API semantics before designing cases. Null
scope is unrestricted; LineEdit focus is distinct from edit mode (recorded in the
preceding search regression). Neither should be assumed from parameter names.

21 source files, original csproj and generated deps are retained; runtime checks
PE/PDB pairing and all source hashes. Official CopyLocal symbolic links for the
four unchanged dependencies are verified before Godot starts. Prepared/built/ran
receipts verify original-base hashes. Links do not enforce read-only isolation.
Copy fallback fails; no target permissions or old stages were changed.

Original guard: 60 seconds / 2048 MiB group / 1024 MiB process, shared runtime.lock.
r2 exit 0 in 7.54 seconds; peak sampled group 450132 KiB / process 285956 KiB;
no guard trigger. Original 150 MiB preparation and 2.25 GiB startup checks and
2 GiB retained reserve remain. New stage actual budget 3 MiB / logical 26 MiB;
authorized two-attempt aggregate 6 MiB. final-budget.json includes directory
allocation and archived evidence. No files were deleted to meet the budget.
