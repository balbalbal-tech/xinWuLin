# NEW recorded task status list

Previously the server projection returned quests by ID and the journal displayed
only their titles. A completed early quest could be selected first while a later
active quest remained indistinguishable until clicked.

The local journal now shows `[待提交]`, `[已接取]`, `[状态未知]` or `[已完成]` before
its source title. It orders recorded awaiting-submit tasks first, accepted tasks
second, unknown records third, and completed history last; IDs break ties.
A fresh view selects the first displayed record. An explicit user selection is
still retained across refreshes, even when it is completed history.

These are labels for previously confirmed recorded categories, **not current
eligibility or execution permission**. The tooltip states that limit. Ordering
uses a new local array and does not modify the confirmed server reply or change
navigation admission. Unknown/unrecognized categories never become completed.

The existing source row, font, height, art, hit target and selection marker are
retained. NEW status/title text is left-aligned inside that row with a small
inset and ellipsis; the full source title remains in its tooltip. This prevents
long titles from overrunning the row. No server/NPC data, frozen candidate,
credential, task rule, reward or execution behavior changes.

## Validation (2026-11-08, cloud Linux)

- 20 production selection/presentation logic checks passed in Release.
- 47 Godot 4.6.3 headless original-widget checks passed. New coverage uses
  protocol-valid mixed-state rows: priority order, first selection, distinct
  labels, a 200-character source title, complete visible state prefix, clipped
  row geometry, full tooltip title, retained explicit history selection, no
  server-array mutation, and no added read/navigation callbacks.
- Component build compiled the modified production view, new presentation class
  and existing selection class with zero warnings/errors. Other dependencies
  use the earlier successful Release Client assembly. Only intentional CS0436
  duplicate-type warnings are suppressed in explicit source-overlay mode.
- `git diff --check` passed. Full Client/Host, Main-to-Host, Windows and GPU/pixel
  acceptance are not claimed. Fixtures are synthetic; no server task runs and
  no large build was started.

Use the reproduction commands in
`docs/qa/recorded-quest-journal-keyboard/README.md`; the native harness now runs
47 checks. `native.log` records the final run. The pure test project remains
`tests/RecordedQuestJournalSelection/RecordedQuestJournalSelection.csproj`.
