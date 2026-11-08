# Reset journal detail position when switching tasks

The journal previously changed and reflowed detail text without resetting or
refreshing its retained scroll bounds. After reading a long task near the bottom,
selecting another task could begin in the middle of its text or leave a stale
out-of-range offset.

The client now returns the existing detail clipping region to the top only when
the displayed quest identity changes. Reselecting the same task and ordinary
same-task renders preserve reading position. Reflow also refreshes the original
bounds so a shorter confirmed description clamps the existing offset. Retirement
clears the detail identity and scroll reference. No task rule, action, reward,
credential, NPC catalog, source art or server behavior changes.

## Evidence (2026-11-08, cloud Linux)

- A pre-fix native regression failed at “switching task opens new detail at the
  top”. A 500-character reason, within the production 512-character limit,
  produced real overflow: original viewport height 716, maximum offset 348.5.
  `before.log` contains the expected failure.
- The final harness additionally validates all long-detail fixture rows using
  production `RowShape`. All 28 native component checks pass; see `after.log`.
  They include changed/same task selection, repeated rendering, shortened
  refreshed content and the earlier keyboard/navigation/retirement regressions.
- The changed production journal view and its selection class compile in the
  component source-overlay build with zero warnings and zero errors. Other
  dependencies use the previously built Release Client assembly. Only the
  intentional duplicate-type warning CS0436 is suppressed in overlay mode.
- `git diff --check` passed. No full Client/Host, Main-to-Host, Windows or GPU/pixel
  acceptance is claimed. Snapshots are synthetic; no server task executes.

Use the reproduction commands in
`docs/qa/recorded-quest-journal-keyboard/README.md`; the harness now runs 28 checks.
This is a NEW reading-position correction, not claimed original-game behavior.
