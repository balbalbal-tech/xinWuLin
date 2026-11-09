# Static entity-distance preview integration

Public3571752441cf3fb58aad119791d522ef66a68684 merged onto55665ab7b6b87666f80275ba8c0a4bf4a4bcce1f. Only two successful entity-locate descriptions call the new distance helper. Locate/owner/generation/filter/travel permissions are unchanged. Distance is a local-position to static configured point reference, not path length, live NPC location or arrival proof.

Original pure helper tests pass (exact count in pure-output.txt). Current28-source View compiles with all8 current partials, Draft/Filter/RouteButton and Distance. All input pins unchanged, zero compile warnings/errors. This is not native UI interaction or fullClient/scene acceptance.

Pure3.77s/group343512/process192808KiB,446464B<8MiB. View3.76s/405904/249296KiB,876544B<12MiB. Original120s/1024/768, shared runtime.lock and2.25 startup/2.125 early-stop/2GiB reserve unchanged; no v2/Shared/Host compilation.
