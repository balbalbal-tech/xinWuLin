# Quest 283: paired client + Host04 validation (2026-10-09)

## Scope and enablement

This client is paired with the Host04 registration/recovery implementation and its exact four shared protocol files. The tested composition preserves main `530203b3d1cf3aba55698f774cf1209f38036aa4`, including previously published NPC audio and ordinary-skill feedback. Quest 283 remains disabled by default. No 293 registration or three-NPC expansion is included.

On Windows, use the existing `scripts/Run-BusinessServer.ps1` entry with your existing required `-Maps`, `-NativeLibrary`, and separate absolute `-SaveDirectory` arguments. To opt in, add both `-EnableShaolinTravel -EnableQuest283`. Add `-Resume` only for a save folder previously created by that launcher. Quest-only enablement is rejected before native probing/building. Host's direct CLI equivalent is `--enable-shaolin-travel --enable-quest283`. Back up your own save before testing; do not use another player's account or fixtures.

The launcher change is a separate supplement to the already executed 789-source runtime composition. Its exact wiring and all four switch combinations passed a portable structural/model check. PowerShell and Windows execution were unavailable here and are **not claimed**. Run `pwsh -File tests/Quest283Launcher/Test-Quest283Launcher.ps1` from your checkout to execute the actual three extracted PowerShell statements without starting Host or touching saves. `python tests/Quest283Launcher/test_launcher.py` performs the clearly labeled portable check.

## Client changes

- A separately scoped task-283 state/menu/commit flow and journal bridge keep the original 20-task catalog/17 receipts intact; accepted/completed task 283 is represented by raw task value 21 and its own receipt.
- A successful saved Commit reply can arrive before Business and World authority. Only the currently sent request/operation, same owner/map/epoch/coordinates/sequence, and exact single-step expected revisions may wait for matching authority. The original deadline remains bounded; no `>=` relaxation, fabricated authority, repeat Commit or later State-read substitute.
- Business/World order permutations are supported. Close, death, connection/selection change, unrelated movement or revisions, new intent and expiry retire the wait. Ordinary conflicting Reply/Result frames cannot replace the first held success; fatal/owner-lost termination still takes priority.
- Learned 35/36 Changed projections wait for their matching authority rather than consuming an earlier revision. Owner-lost replies matching a bounded actually-sent ledger lead to ordinary cold login, acknowledging that a saved transaction may already have committed; no new operation is submitted automatically.

## Executed evidence

`quest283-client-validation-20261009/evidence.json` contains bounded receipts, exact request/operation IDs, revision/timing events, input-save hashes, raw-evidence hashes and final facts. No credentials, save bodies or private storage paths are published. `source-binding.json` records all 789 source inputs. `pdb-binding.json` binds 17 DLL/PDB pairs and 646 source documents, including portable PDB CodeView identity. These are fresh final-composition builds, not reused earlier DLLs.

Final composition: builds completed with zero warnings/errors; portable 239, quest gates 565, quest UI 20, travel 67, journal 52, life 41 and skill feedback 141 passed. The first aggregate harness then exited 1 because `NpcFacing` lacked its required `NPC_FACING_OUTPUT` before assertions. A same-source/same-binary retry completed facing 142, approach 57, deadline 32, path ownership 159, avatar 115, journal text 61, audio component 40, native audio 84 (including its lifetime-ingress checks). The aggregate's original failure is retained; it is not relabeled exit 0.

The original true GUI red received Saved/Accepted success for revisions 2758 while local authority was 2757 and wrongly retired the ACK. Same-QA old-controller controls reproduced that rejection. Later, two same-QA old-production controls failed exactly when an ordinary negative Reply or Result overwrote an already held success; new gates passed both plus fatal/owner-lost, duplicate, arrival-order and interruption cases. The original full production GUI red remains separate from the old-controller path comparison.

### Real GUI chain, explicitly segmented

1. Earlier `live03` runtime: actual accept operation `457ea46c6e7740b9a455f780ab7c5986`, reply at tick 8735, held 8736, exact dual-authority consume 8742, success 8743. Real 35 and 36 learning each refreshed through 2454 without an extra 2450 workaround. This was before final audio/feedback composition and before the later ordinary-conflict guard. Its whole run **failed** at the unchanged 3 GiB RSS guard during departure (3,336,318,976 bytes, about 105 MiB over; exit -15), after real departure persisted. It did not prove continuous Shaolin readiness or return. The old accepted journal screenshot selected another row, so it is not task-283-detail pixel proof.
2. Final composition, fresh process over that unchanged real accepted save: normal Shaolin cold login, actual selected 283 details, actual XuanCi button and one finish operation `4cc27e66983f4257b013cc32c25a4f5f`. Saved reply 2978/local 2977 at tick 18045, held 18046, consumed with exact dual 2978 at 18047, UI success 18057. EXP 2930 → 3430 (+500), Sect 1, 35/36 retained. Exit 0; peak RSS 2,223,824,896 bytes.
3. Another fresh process over the completed save: real legal return interaction and fresh Quanzhou transport, zero further quest Commit. EXP/Sect/skills and completion receipt retained. Exit 0; peak RSS 2,620,215,296 bytes.
4. Another fresh process/Host over the returned save: ordinary cold login and selected completed-283 journal; zero Commit, same durable hash, revisions 3068, EXP 3430/Sect 1 and 35/36. Exit 0; peak RSS 2,394,243,072 bytes.

All runtime processes were observed terminated after final cold login. Segment success does not erase the continuous cross-map memory limitation, and no production memory fix or raised budget is claimed. View-lifetime QA telemetry observed old-scene release; this alone neither proves nor disproves a resource leak.

## Reproduction

Use the repository's existing .NET 8, Godot .NET, native Lua and original map/resource setup. Build `tests/Quest283Client/Quest283Client.Tests.csproj`, `tests/Quest283GuiHost/Quest283GuiHost.csproj`, and `client/Jianxia2.Client.csproj`. Run the portable test DLL and Godot QA scenes `Quest283GateProbe`, `Quest283UiProbe`, `FactionTravelGateProbe`, `TaskJournalAcceptance`, `OrdinaryCombatLifeProbe`, `OrdinaryCombatFeedbackProbe`. Use `--headless --audio-driver Dummy --max-fps 60 --path client res://QA/<probe>.tscn`. Journal text needs `JOURNAL_TEXT_OUTPUT`; facing needs `NPC_FACING_OUTPUT`; audio probes need `NPC_AUDIO_OUTPUT`, each a separate writable output directory. Existing approach/deadline/path/avatar scenes remain available for affected regression.

For real GUI, obtain your own genuinely earned 282 checkpoint, never a rewritten store. The optional Unix-only `Quest283GuiHost` receives `ROOT MAPS PRIVATE_INPUT_SAVE PRIVATE_FRESH_SAVE OUTPUT PORT`; it privately byte-copies the checkpoint into a new nonexistent `/tmp` directory, registers the actual production Host and writes only bounded observations. Stop it via `OUTPUT/stop.request`. It cannot serve as a Windows launcher. Its positive modes use an unmodified real clock; the named expiry/held-frame negative controls are opt-in test mechanisms, not production behavior.

`Quest283LiveProbe.tscn` requires a real rendered desktop and local-only `QUEST283_LIVE_PROFILE` JSON with your own `username`, `password`, `characterId`; never commit/share that file. Set `QUEST283_LIVE_OUTPUT`, `QUEST283_LIVE_MODE`, and pass `-- --business-port PORT`. Modes are `learn-after-accept`, `resume-shaolin-finish`, `resume-shaolin-return`, and `resume-return-observe`. Resume modes require the exact real durable predecessor, not a manually altered state. Snapshot/check input SHA-256 before/after; keep saves private. A fresh process is intentionally used for each documented segment.

## Boundaries and remaining limits

- Real GUI owner-lost/expiry mode was prepared but not executed in the final composition. Host TCP and client controlled tests are separate evidence, not a GUI claim.
- The prior real-packet deadline probe used a controlled intent deadline; a literal five-second wall-clock GUI wait was not executed. Do not conflate it with elapsed-time proof.
- Earlier first red failed the resource loader's symlink safety check before the intended assertion; the retry used regular verified byte copies. A later old green fixture restored the controller without the matching view revision, and a Shaolin cold fixture wrongly waited for a Quanzhou-only combat snapshot. Those fixture failures are retained and corrected only in subsequent QA inputs.
- Original map 77 texture bytes were not replaced in production. A user test PNG was isolated to GUI runtime only, excluded from release, and no original pixel equivalence is claimed. Screenshots are verification artifacts, not replacement source assets.
- The existing eight-second notice may temporarily overlay journal content. Journal text 61 passed; no unrelated production layout redesign is included.
- Real 281/282 provenance and accept/learning were established in earlier runs, not rerun as a continuous final-composition playthrough. Final composition is directly proven for finish, return and cold recovery plus the listed regression suites.
