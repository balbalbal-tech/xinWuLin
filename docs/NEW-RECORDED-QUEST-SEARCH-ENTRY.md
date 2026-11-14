# Task journal search-to-result keyboard handoff (NEW)

The existing search field updates displayed rows but had no TextSubmitted handler. Its next Tab target is the filter control, not a result. Enter now moves focus from the current search field to the first valid, enabled, visible result button. It does not invoke the row's Pressed handler, select a quest, navigate, or send a request. No-result search leaves focus unchanged. Existing focus-reveal behavior exposes the row.

The callback checks the current generation, owner, active field identity and focus owner. Removed, disabled, hidden or foreign row buttons are skipped. Search clear still uses existing TextChanged behavior and retains the search field's focus; list rebuild's existing safe close-button fallback remains unchanged. No new Escape, arrow, Back or F5 behavior was added.

## Validation (2026-11-14)

The exact new TextSubmitted callback and FocusFirstSearchResult method compiled with direct Roslyn /noconfig, .NET 8.0.34 references and official GodotSharp 4.6.3. Compilation returned 0; one CS0649 warning belongs to the explicit outer-state facade's generation field (assigned in the real View lifecycle). No Godot objects, engine or runtime were executed. This is not a complete View/client build or native acceptance test.

Native follow-up: Enter with results/no results, clearing search, rebuilding results while focused, close/reopen and stale field callbacks. Verify the Enter handoff only focuses and does not activate a result; subsequent explicit activation selects details and still does not automatically navigate.

Production base blob: 6e8d29087ec834227fb8d6fbb46c078d08e63d1c. The independent target-kind description batch is not included or required.
