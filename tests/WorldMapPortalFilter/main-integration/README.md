# Portal destination filter and focus integration

Merged publicb863620bcba2131dfdd6a2a001179c6d99da530c, including ancestorbdc1db63b, onto58d7d538af072734fc6134b2eeee7bc64d59b3db. Preserve existing locate buttons, current-position coordinate draft and route button. Filter only changes visible rows; hidden/stale rows cannot dispatch portal movement. Search, NPC, portal destination and coordinate input focus all retain deferred-resize protection.

Actual current-source1710 pure assertions over189 configured map destinations,9 static wiring and9 static resize/focus checks passed. Complete26-source current View compilation includes all7 current partials and Draft/Filter/RouteButton. Zero compile warnings/errors; pins unchanged after execution. These are pure/static/compilation checks, not native focus events, fullClient, protected scene or restored travel eligibility.

Original guards and runtime.lock unchanged:120s/1024MiB group/768MiB process,2.25GiB startup/2.125GiB early-stop/2GiB reserve. Pure3.76s/321688/170496KiB,405504B<8MiB; View4.52s/399660/243420KiB,876544B<12MiB. No Shared/Host/v2 source compiled; independently paused v2 remains untouched.
