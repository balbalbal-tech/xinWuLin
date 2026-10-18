# Mobile task journal layout

NEW read-only mobile261 display retains the original quest form and list. The previous adapter hid reward content but left the original “任务奖励：” heading visible. This batch hides the complete original `questReward` group. No reward, navigation or abandon action is installed.

The existing `JournalTextLayoutProbe` gains an opt-in `MOBILE_JOURNAL_LAYOUT=1` branch. It supplies an isolated QA page/modal shell, then calls the production mobile panel and formatter with a synthetic confirmed261 receipt and a map8 unknown projection. The default ordinary probe remains unchanged; it was not rerun in this batch.

## Actual local validation, 2026-10-17 UTC

- First Godot production build: natural exit 0, 0 warnings / 0 errors, 1:34.72.
- First existing-scene mobile headless run: natural exit 0, 40 checks. Actual original nodes, exact atlas/font bytes, real production formatter/panel APIs; no Host/TCP, rendered visual or physical-pointer claim.
- At the actual 1440×900 viewport, known detail height is 202.5 px; map8 unknown detail is 85.5 px. Both fit the original 537 px detail clip, with no scroll required. The status bottom is y=348.0014 and description starts y=398.6264. Name/refresh and status/description do not overlap; actual allocated text heights cover font-measured heights. Returning from unknown to known remains valid.
- Reward heading and content remain hidden; map8 clears the old revision; opening/updating does not call refresh. The explicit refresh invokes one read-only callback. Unknown disables it, and the original close releases the modal. No additional layout fix was needed.
- All 1,193 broad Shared/Client source-resource inputs and 12 external inputs were captured before the first build and rechecked unchanged after natural termination. This is a broad source/resource inventory, not a compiler-minimal trace. The 3 candidate leaves and 8 read-only pins were exact. No runtime source or fixture corrections.

## Exact resources

Reused the 9-path original journal cache plus the actual `Ui.MakeTheme` theme-font alias, 10 paths in total. All SHA-256 and Git blob OIDs were checked before materialization and execution. No resources were downloaded for this batch. The theme alias is byte-identical to the pinned original SimHei.

- Original resource commit: `c373619c8ec4c3d7a9e2dc6a7f815a698495452f`.
- Original quest JSON blob: `2efe28038269138e70cf7eba4ab41a6f8acc5244`; SHA-256 `d6e8a67fceec878767239e52c746f8f6aee26057e87be00f14d2fc5db5242fa0`.
- Resource proof SHA-256: `83396b7e187a3ac79f4b78c06c91944d42ffa29330b1de825323518bdb86dee6`.
- Pre-build input lock SHA-256: `c5729798058cd535618d83c692c9c07dca63632823229ecf8a43a8f7d56f3145`.

## Saved evidence

- `mobile-task-journal-layout-godot-first.log`: SHA-256 `67528f1eb60d765534459e87573aaf9ea04a186ec210ccf463be154fc4a08eec`, natural exit 0.
- `mobile-task-journal-layout-probe-first.log`: SHA-256 `3b921a9584c227d91a2a68bfcbf77ebd76f693b5a4c6ef805c6be57028fe30c6`, natural exit 0.
- `mobile-journal-layout.json`: SHA-256 `127d9dd27a3a5bb8f1ce332057c09c8fdf32a3aff885b92e89448fa0a795eb6a`; actual node measurements and all 40 check names.

Git and Library publication remain paused; locally validated and sealed only. No task service, task ledger or ordinary gameplay behavior changes.
