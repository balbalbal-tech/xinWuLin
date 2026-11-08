# NEW keyboard reading of long recorded-task details

The source journal detail region supports mouse scrolling, but did not respond
to keyboard scrolling. The preceding detail-position regression already proved
that a protocol-valid reason can overflow this original viewport.

When the open journal holds keyboard focus and its owner remains current,
PageUp/PageDown now scroll its detail region by 80% of the viewport height;
Home/End move to its bounds. These keys do not select a task, refresh records,
navigate, or execute any task. Modified keys and keys aimed at another panel
are not intercepted. Retirement during bounds refresh safely ends the local
operation. The existing refresh tooltip includes the keyboard-reading hint.

Source layout/art, task/NPC data, credentials, rules and server behavior are
unchanged. This is NEW keyboard access, not a claim of original-game recovery.

## Validation (2026-11-08, cloud Linux)

- All 37 Godot 4.6.3 headless original-widget checks passed. The long fixture
  satisfies production row shape, with viewport height 716 and real overflow
  348.5. Coverage includes actual PageUp/PageDown/Home/End events, bounds,
  modified keys, another panel's focus, invalid owner, closure during refresh,
  and existing selection, reading-position and keyboard-action regressions.
- The changed production journal view and selection class compile in the
  component source-overlay build with zero warnings/errors. Other dependencies
  use the earlier successful Release Client assembly; only intentional CS0436
  duplicate-type warnings are suppressed in overlay mode.
- `git diff --check` passed. No full Client/Host, Main-to-Host, Windows, GPU/pixel
  or screen-reader acceptance is claimed. Snapshots are synthetic and no server
  task runs. No large build was started or retried.

Use the reproduction commands in
`docs/qa/recorded-quest-journal-keyboard/README.md`; the harness now runs 37 checks.
`native.log` records the final run.
