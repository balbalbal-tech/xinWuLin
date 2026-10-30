# Normal-profile composite Talk/Kill client

## Scope and integration prerequisites

11 client production files, based on normal31 + explicit reinspection3 (main `0e497fb`). No Shared, Store, server, native monster AI, motion helper, skill, original asset, BAT or default career change. Requires the separate frozen `server/normal-kill-integration` foundation and its three exact canonical config files. The old Talk-only client is deliberately not accepted against the new full-composite normal handshake.

Default source loading uses `talk-kill-source-deployment.v1.json`, `npc-readonly-source.v1.json.gz`, `talk-family-source-dialogue.v1.json`, `talk-kill-source-dialogue.v1.json`. Join uses the full `NewKillTaskBindingInput.Identity`; Talk requests use its child `TalkInput.Identity`; Kill requests use the full identity. Old `GenericTalkMode`/standalone Kill flags remain off. Existing typed 1201/1202/1203 authorities remain unique. Source chains are 1204→1205 and 1207→1208, not every NPC task. Default Career1 is unchanged and still subject to source eligibility; the live test must create a lawful separate fresh Career2 root.

## Product behavior

The normal NPC menu selects a source-bound typed route. Both Talk and Kill use retained original TaskForm. Talk retains original explicit dialogue nonce ACK. Kill has only Inspect/Accept/Submit; there is no client death credit, kill increment, or page-ACK command. It shows the admitted server `CreditedCount`, target prototype and required count, known source reward, and explicit missing QUEST_DESC notice. Kill source before-dialogue pages are not misrepresented as executable kill conditions or quest description.

Kill progress is refreshed only by explicit inspection. The renderer never increments progress after a local hit/death. An open valid Kill snapshot uses the existing reducer's **Refresh** method, preserving monotonic root/progress validation; a failed/retired readonly attempt may start a new authoritative Inspect. The initial draft used Inspect indiscriminately; a real negative control demonstrates this loses the reducer's progress-regression check. The correction is limited to preserving the already-existing validator.

A shared normal-owner gate prevents switching Talk/Kill windows from bypassing either reducer's uncertain execution. Exact durable matching replies settle issued mutations. Socket uncertainty, Execute timeout, pending Close, invalid commit, or server unknown/locked rejection do not unlock through another task type. A failed readonly request settles only that read. Current real connection/character, map/epoch/revision, complete roster ACK, player life and NPC generation remain required. Stale Kill inbound owners are dropped before decoding using the existing admission seam.

Normal source Talk/Kill NPCs now use the existing 1.5 task contact boundary in NPC auto-approach. Unrelated ordinary NPCs retain 1.8. This fixes the 1.5–1.8 interval where a normal menu could open but a subsequent task inspection would be too far away. No server distance is enlarged, no NPC is moved, and no map whitelist is introduced.

Manual ledger remains normal schema12/profile/normal UI contract. `GenericExperience` is cumulative generic earned; `RootExperience` is root available balance. Example: prior Talk70, spent10, Kill Submit200 => generic270, available260, not270 available.

## Evidence boundaries

- Full client build3: 102.67 seconds, 0 warnings/errors. Final Client DLL `d6459d616fd159d706a99650d18ff35d2c1f3e9774dfad6cf85192b8462d88e1`.
- Exact-source Kill coordinator suite: 22 checks, canonical full binding, synthetic admitted server replies. Includes cross-typed unknown gates, progress monotonicity, receipt/delta and malformed source/owner boundaries.
- Actual full-DLL original Kill TaskForm: 22 checks, pointer clicks, actual Main binding-admission and contact-selection hooks (not a running network Main). Includes resource/protocol dual fault and unknown Close/reopen.
- Full-composite child Talk regressions: 32 pure +22 original-control checks; neutral TaskForm owner/lifecycle regression: 38. All final native logs are clean of ERROR/WARNING/leaked markers.
- The bad progress-reset coordinator is kept as a test-only negative fixture. Same final pure harness fails at the required progress regression assertion; the final coordinator passes. This is not a full old-product binary replay.
- Host dependency SHA: `746115c28c48f6a12053fe86a33b42984924a84b34adf0b18a880b186193de59`. Its separate real TCP45/source1204→1205 evidence does not prove this new client's live Main UI. Prior BBC1 Main298 and ACA480 Main295 are Talk-only versions and are not relabelled as Kill Main evidence.

## Live Main handoff

Use the full matching Client closure with the frozen Host746115 normal composite deployment, never the old ACA480/BBC1 binaries or old single-map mode. The legal Career2 QA host uses the public normal fresh-creation factory; standard server.bat still creates its default Career1. Never modify a marker, career field, XP, kill count or receipt to force eligibility.

Fresh real UI: 1204 source NPC Accept → original dialogue page ACK(s) → Ready → original reinspection → separately Submit70. Then source1205 NPC Accept, close the panel, kill three admitted 1087 targets using real combat; if naturally dead, use the existing revive UI. Reopen source NPC and inspect the actual stored count; only Ready3 server capability enables Submit200. Expected generic270, root available minus any genuine spend. Long runs may be split into same-version, same-deployment original-save resumes without rewriting the root.

Observed fields for QA: `Main.defaultComposite`, `defaultGenericNegotiated`, `defaultKillView.coordinator.state.Snapshot` (`CreditedCount`, `GenericExperience`, `RootExperience`, `RewardReceiptId`). Original action stays `NewSourceTaskAction`; the controller chooses `Inspect`/`Accept`/`Submit`. These are observation seams, not permission to invoke gameplay methods in Main tests.

## Reproduction

Build the full client first (.NET8/Godot4.6.3 Mono). Portable suites are `tests/NormalCompositeKillReview`, `tests/NormalCompositeKillNative`, `tests/NormalCompositeTalkReview`, `tests/NormalCompositeTalkNative`; csproj filenames retained in the manifest. Console suites take canonical config directory as their sole argument. Native suites use `JX2_NORMAL_QA_CONFIG`, private copied original `assets/ui/source`, and run from their harness directory with Godot `--headless --path .`. Existing `tests/NormalSourceTaskRegression` supplies the unchanged neutral38 harness. Default project references resolve repository client; explicit `ProductionClientDirectory` / `ClientAssemblyDirectory` can select a full-built private stage.

For the pure negative control only, override `CoordinatorSourceFile` with its `fixtures/ResettingKillCoordinator.cs`, using a separate output/intermediate directory; expect failure at the monotonic progress assertion. Never copy that fixture into client production. All normal builds use the actual production coordinator by default.
