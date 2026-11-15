# Add a saved note to local waypoints (NEW)

Saved-note rows offer an explicit “加入本图路点” button only when that note belongs to the current character map and currently viewed detail map. It adds that note’s coordinates to the existing bounded local reference list, using its existing edit snapshot and refresh behavior. It does not switch maps, fill coordinate inputs, change armed walking, locate automatically, or send movement/teleport requests. The separate cross-map viewing action is unchanged.

The dedicated callback checks current render, owner/catalog/current and selected map, note-reference membership, finite coordinates, current map bounds and the eight-point limit. Entry and publication guards prevent a retired build from clearing or publishing the new callback. Closing clears this callback. The button checks current scope before and after the call before writing feedback. Independent narrow source review passed; this is not proof of general native reentrancy safety.

## Verification

The five-source joint Client graph compiled on 2026-11-15 at 09:42:44.114375 UTC in 61.502 seconds: 1,684 C# sources and 1,857 pinned inputs, compiler and wrapper exit 0, zero warnings/errors, 12 existing CS9258 informational messages, empty stderr, unchanged inputs and no remaining compiler process-group members. Besides these two map sources, the graph includes separately packaged skill-detail focus, equipment empty-state and journal-filter focus changes. They are not included in this package.

Input manifest SHA-256: 5489b43750bb0742e3f8a9a85cb33cdbfbc00c0d2f16b66fdd4359dd4fe32f3d.
Client DLL SHA-256: afebe5e92607f6a44f11978eadf4314a023cde83cb930fffcd55d4aa6315feab.

The output was not executed. Native layout, button input, actual list/marker redraw and undo interaction remain untested. Bounds checks do not prove navigability. No application, engine or resource-loading test ran.
