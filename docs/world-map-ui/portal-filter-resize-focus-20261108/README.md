# Defer passive resize while editing the portal destination filter

The published destination-filter partial adds a LineEdit but did not register it with the map View's existing SearchHasFocus/FocusExited resize lifecycle. The map/NPC/coordinate inputs defer passive resize rebuilding while focused; the destination input did not. Its view-local text would consequently be cleared by that rebuild while editing. This defect was identified from the actual callback path, not a claimed native event reproduction.

The minimal patch retains the active filter input in the View, includes its focus in SearchHasFocus, queues the existing generation-fenced pending resize on FocusExited, and clears the reference before old window cleanup. It introduces no new timer or resize algorithm. The existing pending-resize pointer/key release gates remain unchanged.

The query is still local to the rendered detail view and resets on actual rebuild, reopen or selection as before. This does not persist text across views, change destination matching, reveal hidden controls, cancel accepted movement or enable a portal. Catalog, navigation, server admission and callbacks remain unchanged. This is NEW UI lifecycle behavior, not original-client reconstruction.

## Verification actually performed

- Existing 1,710 production predicate assertions across all 189 configured map destinations passed. These are synthetic links, not 189 playable maps.
- Existing nine static binding checks plus nine new focus/resize/cleanup contract checks passed. Static assertions do not simulate native focus or resize events.
- The same established WorldMapPortalFilter/ViewCompile project compiled the complete actual map View partials and real UI dependency closure against Godot 4.6.3 with zero warnings and zero errors. No stubs, analyzer disabling or changed source membership.
- The unchanged shared runtime lock and original guard for this fixture used 120 seconds, 2048 MiB group and 1536 MiB process RSS. The combined sequential checks exited 0 in 6.77 seconds, no limit trigger; peak group RSS 405,836 KiB, process RSS 247,652 KiB. Guard GC limit was unchanged. Raw output and result are retained.
- git diff --check passed. No full Client build, Godot engine/input/pixel test, Host, movement or transfer was run. Therefore real typing, window resize and focus combinations are not claimed empirically accepted.

## Baseline and integration

Based on the already-published independent portal-destination-filter commit bdc1db63b, itself based on main b40e2c878. No cumulative map518 chain, blocked exact-ID candidate or other UI branch is imported. Denied b704b6387 is not an ancestor. Duplicate checking found one unique destination-filter partial across the map-related branches, without this focus hook.

Production changes are limited to the filter partial and existing View cleanup/focus predicate. Later integrations must preserve these three lifecycle connections along with the base branch's visibility/generation callback gates. No merge or deployment is performed.
