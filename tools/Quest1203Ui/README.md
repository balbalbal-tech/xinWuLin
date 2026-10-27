# Independent NEW quest1203 original TaskForm UI

Four production classes under `overlay/client/UI`; no frozen1201/1202 source or runtime changes. This is an original-artwork frontend adapter, not a recovered original quest executor, cutscene or server protocol.

## Reverified source

Pinned WorldDB `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`, schemas `28a9d045635b830e32b03ef55364de13c1c4f6d8` were independently decoded again. See `evidence/check_source.py`, `source-verification.json`, and `quest1203-source-texts.json`.

- Original name: 大破辽援.
- Original trace: 陪同门派首座上山，观看门派首座击败前来阻拦的[00fc00]辽国援手[-]。
- QUEST_DESC/stringCN missing: explicitly shown, no invented replacement.
- Publisher: original NPC spawn13420/prototype1002, 少林俗家首座玄悲.
- Verifier: original NPC spawn13548/prototype1067, 武林盟精英护卫.
- Original condition PlayExplorer, Guide2 landmark 耶律飞鸿, map1/type1, one condition; prerequisite1202, reward650Exp, no item reward. `chance=0` fixed650 handling remains documented NEW rule.
- Guide2 canonical row hash `8f7197ba348f5c177b03ab9de23fe63352c2b8759747f6368c93d24462313682` is **not** a binary NPC row hash. Guide target has entity/spawn/prototype/generation zero, GuideId2. Never substitute a NEW travel guide/portal NPC.

## Explicit NEW exploration

PolicyId `NEW-quest1203-guide2-explicit-confirm-v1`. A fixed first-screen banner displays `NEW测试替代：暂不执行原陪同/战斗剧情，仅确认Guide2地点`, and the exploration button repeats that no original accompaniment/combat occurs. View also displays `NEW地点探索确认，未恢复原剧情` and exact policy notice:

> 临时NEW规则：确认探索此地点即可完成本任务条件；尚未恢复原版剧情或战斗。到达、打开窗口不算完成。

Original TaskForm frame/artwork remains pinned. For Guide2 only, the original accept button's authored child label is replaced with a three-line explicit NEW test-replacement exploration caption; no overlapping `Button.Text`, fabricated frame or original-scenario claim. Authority validates original Guide2 map/type/3D radius1.5. The UI does **not** calculate eligibility or distance. Every Accept/Explore/Submit requires a server-provided, one-use, at-most10-second capability and a separate explicit click.

## Coordinator contract

- Configure `NewQuest1203ViewSnapshot` only from authenticated current-session server inputs. A boolean `ServerStateConfirmed` is a presentation contract, not cryptographic authentication.
- Scope carries connection generation, map/type/epoch/world/store revisions and aggregateSHA, plus exact target kind and source identity. `PublisherNpc` maps to Accept; `GuideLandmark` to Explore; `VerifierNpc` to Submit. Phase only gates contradictions; it never grants an action.
- Map authority `GuidePrompt.Token.ToString("N")`, Action, source target/hash/domain and TTLms to UI capability after validating the prompt against the actual selected source target/current session. NPC generations come from the validated current roster. Guide2 does not get a fake NPC generation.
- Intent maps only to `GuideOperation.Confirm`, appropriate `GuideAction`, target entity(0 forExplore), and parsed opaque Guid token. No client condition/XP/completion fields.
- `GuideView.ExplorationEvent` is server data; do not synthesize condition progress from arrival, phase, animation, dialog or button press. If the server supplies no authoritative progress, pass null.
- UI receipt is `Guid EventId` plus action/storeRev/aggregateSHA/delta/current total. Authority confirmed EventId comes from actual stored QuestInstance/ExplorationEvent/RewardReceipt.EventId, never a display-generated ID. Only a **current precisely correlated successful commit response** may carry UI Receipt; historical Read/State must pass null. Submit650 and total920 are shown only from server values, not client arithmetic.
- `NewQuest1203ViewAdmission.Expect`/`TryAdmit` supplies a pure single-pending request fence. Close/Back/focus/session/map/world changes must call `Cancel` and view.Close; coordinator maps Close to server `GuideOperation.Cancel` when connected. No close/dismiss callback may Confirm. Unknown commit outcome clears UI and does not retry automatically.
- `view.ResetSession` is only for a new authenticated session. `view.RequireCurrentScope` closes stale panels. Monotonic first-seen capability deadlines cannot be extended by replay; close spends unused capability, action spends it before callback, stale callbacks fail generation checks.

## Resources and acceptance

`evidence/asset-dependencies.json` lists the same six actual original TaskForm resources (layout, three atlases, two fonts), byte lengths/hashes verified again. No new bitmap or invented original asset.

Evidence includes pure tests, relocated pure tests, source re-decode and GodotSharp4.6.3 compile logs. Root-only engine/pointer acceptance and Host integration remain pending; this package does not claim live playability, Windows verification or recovered original剧情.

QA names: `NewQuest1203SourcePanel`, `NewQuest1203Accept`, `NewQuest1203Explore`, `NewQuest1203Submit`, `NewQuest1203Close`, `NewQuest1203Back`; text `NewQuest1203Target/Description/Reward`, exploration label `NewQuest1203ExploreCaption`. Panel metadata includes policy_id, target_kind, map_epoch, quest_revision, source_trace, explicit_explore_notice.

`patches/quest1201-historical-receipt-wording.patch` is historical supporting evidence only; its authorized application belongs to the separate combat client package, not this UI package.

## Actual gameplay entry, separate from confirmation

Source review in `evidence/entry-source-review.json`: original QuestLog's condition tooltip dispatches PlayExplorer when Guide-area conditions are met; original QuestListForm does not itself supply that HUD execute button. We do not claim to have recovered that original HUD control.

Mount `NewQuest1203ExploreEntry` as an explicitly NEW gameplay HUD entry, away from NPC-dependent menus. Bind only authenticated server Active1203 + serverAlive + **explicit independent1203 test profile**. It is hidden for ordinary31-map or frozen1202 profiles. The click callback produces only `NewQuest1203ExploreOpenIntent`; map this to GuideOperation.Open, GuideAction.Explore, entity0 and emptyToken. It does not complete or confirm anything and performs no local range calculation.

On authoritative out-of-range rejection, show `ServerFeedback` (server wording), allowing another manual check. On a valid prompt, open TaskForm with the scoped10s capability; only the separate `NewQuest1203Explore` confirmation button emits Confirm. Coordinate Cancelled/Closed, map/world/focus/disconnect events with admission.Cancel, view.Close and entry.Cancel/Invalidate plus serverCancel. Unknown commit outcomes invalidate and require a fresh authoritative Read, never auto-retry. UI refresh must not treat arriving atGuide2 or showing the view as completion. SourceNPC13420 is not needed to open this entry once1203 is truly Active.
