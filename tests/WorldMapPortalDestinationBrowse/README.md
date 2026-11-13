# NEW: browse a portal destination and return

“查看目的图” opens a connection's destination in the local map-detail view. A missing, display-restricted or already-selected destination cannot be opened by this button. Unknown or unavailable connections may still be inspected; viewing does not imply permission or a usable route.

The destination then offers “返回入口图”, whose tooltip names the source map. It remembers only one step: B → C offers B, then C → D offers C. Return uses ordinary selection and clears that step. This differs from the existing “返回本图视图”, which restores the character's current-map bookmark. That existing button and the directory/world-map return labels are unchanged.

## State and action boundaries

These are not state-free previews. Selection uses the existing detail rebuild: zoom, entity query/kind/page and portal filtering reset, and the old view's controls, highlights and pending placement callbacks retire. The new return link survives same-context rebuilds such as zoom or sorting, but clears on ordinary selection, Close/reopen, catalog/scope or location-owner changes. Stale, hidden, removed, queued-for-deletion or no-longer-owned controls cannot use the added callbacks.

Neither new button sends movement, NPC-approach or travel requests, changes availability, or cancels earlier accepted actions. A previously accepted walk or portal intent may continue under Main's existing rules while the user browses. “查看” is not a travel acknowledgement or pause command. Returning resets detail options rather than restoring the old source viewport.

## Small source check

From the repository root:

```sh
python3 -B tests/WorldMapPortalDestinationBrowse/check.py
```

The default read-only check validates these feature snippets, existing return labels and four rejected source mutations. It is a source contract, not a C# or UI test. It does not claim that unrelated source changes, all gameplay, or all historical tests have passed.

`--strict-source` additionally checks this historical complete View and reverses only the feature edits in memory to the published `26014e45bbe856b76bd253d3913765fdb12c9cea` baseline. That optional identity mode is expected to reject a later modified whole file; such rejection is not itself a gameplay failure.

Shared API compilation evidence is supplied separately. Native layout, button input/late-signal behavior, full View/Main execution and end-to-end travel have not been accepted by this package. It includes no SDK, binary, resource download or runtime reproduction runner.
