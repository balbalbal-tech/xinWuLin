# NEW portal destination filter retention

## Change
The portal destination filter previously became blank whenever its LineEdit was rebuilt, even during an explicit same-map zoom/fit/sort/Refresh. The existing explicit-local-draft owner/control gate now captures a single synchronous rebuild value. It carries catalog reference, current and selected map, owner epoch and exact expected view generation. The value is not stored as a persistent query or action permission.

The text is restored before TextChanged is attached. The existing final filter refresh applies it once. The current control text is read when the action executes, so a new equal-valued write and an explicit empty string are respected. Ordinary lifecycle rebuilds carry no draft. No movement, travel, request queue, permission, matching predicate or timer changes.

## Recorded verification
[Recorded sources, logs and prepare-only recipe](../../tests/WorldMapPortalFilterDraft.Checks/README.md).

Controlled baseline and candidate each produced 30 exact oracle rows. The expected changes were confined to query, visible rows, match count and clear-button enabled state in eight rows. Empty text, stale actions/signals, Close/reopen, map/catalog/epoch replacement and control/owner retirement remained bounded. The host and Godot-shaped controls are explicit managed spies; this does not demonstrate the complete View or native UI.

All four controlled stages exited 0. Each compiler emitted one CS9258 informational diagnostic from the spy ScrollContainer field. Therefore the original strict empty-compiler-log acceptance gate failed and remains failed. The independently compared 30+30 outputs still matched. No test rerun or gate relaxation was used.

A separate known-Client API compile passed on published e61a8e3458979a2d922eaf6ff65ab0e0230b163c plus only these four UI files: 1,534 Client sources plus one compiler wrapper; 2,480 generated files; 12 existing infos, zero warnings/errors; 37.344 seconds compiler / 37.633 seconds total recorded runner time. Actual generated zero-argument BuildWindow/BuildDetail and existing RefreshPortalIntentNotice bridges were checked. Client DLL/Main/native execution, loaded-MVID observation, raw PDB/source binding, exhaustive assets and visual/input acceptance are not claimed.

## Integration scope
The narrow View changes were applied to the already-published portal-intent display. Removing only the filter hunks recovers that complete View; removing only the three intent additions recovers the separately controlled filter version. This source relationship is not combined application runtime evidence. The published NPC notice, MapLoader, Font, Stop and Combat sources are retained. No other feature candidate is part of this package.
