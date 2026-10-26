# CombatTest reply route and independent default-click skill selection

## Findings

1. **No extra V1-only gate found for CombatTestReply V2** in the exact final client inputs. This is source tracing, not UI/network acceptance.
2. **One concrete unrelated-to-version integration bug reproduced and narrowly corrected:** the configured second-click controller always read the legacy skill-page `Complete` collection. Default independent skill sync never fills that collection. A valid, saved/current independent skill book therefore still produced “等待服务器完整已学技能同步”.
3. The isolated change selects the already admitted `_combatTestLearnedById` collection only when `IndependentSkillSyncReady` and the existing Saved/current movement-session gates hold; explicit legacy mode still uses its complete page collection. It adds no state and changes no skill, range, cast, save, request, opcode, envelope, or wire rule.

## Evidence identity and scope

Source catalogue: `npc-configured-click-reach-20261026/final-combination/client-source-inputs.json` (1112 entries). Every relevant inspected source was checked against its recorded SHA256; `trace-inputs.json` records the subset. One production preimage: `BusinessMain.CombatTestClickAttack.cs`, SHA256 `21a23a7d9b57260175b41de6825c1332fcbf94ae7130e04917e602e5b602243d`.

The CombatTest route belongs to the **Legacy business world profile**, not `MobileDecompressedBootstrapV1`. `BusinessMain.MobileBootstrap.cs:79–80` defines the separate profiles, `ParseWorldProfile:95–112` returns Legacy when no profile was specified, `_Process:211` delegates mobile to a different facade, and `Handle:225` requires `LegacyGameplayEnabled`. This does not establish actual running launch arguments, mobile/bootstrap gameplay acceptance, or any user-PC state.

## Actual source receive/dispatch chain

Paths below are client-relative, resolved by the source catalogue.

- `shared/FrameCodec.cs:16–23`: read bounded frame length/opcode/payload only; no JSON-version check.
- `Networking/GameConnection.cs:124–141`: `ReadLoopAsync` calls FrameCodec, checks transport generation/queue bounds, timestamps and queues the packet; no payload-version filter.
- `Networking/ConnectionReceiveDispatcher.cs:12–45`: captured transport lease/current-owner gates precede dequeue/dispatch; no JSON decoding or version equality.
- `Business/BusinessMain.cs:208–215`: `_Process` drains to `Handle`; `Handle:223–239` uses profile/connection/recovery/travel/path guards, then `case CombatTestOp.Reply:291` calls `HandleCombatTestPacket`.
- Prior keepalive handling is restricted to Pong/Result (`ConnectionKeepalive.cs:63`); quest failure/quest handling is opcode-scoped; faction travel handling is opcode-scoped; path handling is path-opcode-scoped. Ordinary recovery/travel suppression may legitimately retire/suppress gameplay when the owner is no longer current, but not because CombatTestReply is V2.
- `BusinessMain.CombatTest.cs:148–157`: updated `TryTransportReply` then exact pending request ID/opcode and owner correlation. `CombatTestPendingCurrent:28–29` binds connection/authentication, character/generation, movement session, map, map epoch, and view epoch. `BusinessMain.Match:154–158` compares pending identity/opcode/epochs; it never compares request Version to reply Version.
- `CombatTestEnvelope.cs:77–80`: `CombatTestApproachReachContract.ValidReply` enforces the intentional contract: null/no-hint V1; valid narrow hint V2. Unknown/mismatched versions remain fail-closed.
- Remaining controller gates (`BusinessMain.CombatTest.cs:163–195`) enforce skill-stream mode, character/generation, page, accepted/saved rules, travel destination, CAS monotonicity, world-sync assembly/inventory and directory admission. `CombatTestWorldSyncBuffer.TryPrepare` uses the same V1/V2 contract, not a generic V1 check.
- Only after those checks (`:196–228`) are the pending owner retired, state committed, saved visuals/monster projection/equipment applied and UI/skill state observed.
- `BusinessMain.HandleAction:374`'s `result.Version != 1` is for **Op.Result / ActionResult**, not CombatTestOp.Reply. Widening it would be unnecessary and unsafe scope expansion.

## Why the independent book is the right existing collection

- `BusinessMain.CombatTestSkillSync.cs:7`: bool defaults false. Full input search finds the only explicit `true` assignment in `QA/BusinessMain.CombatTestNpcProbe.cs:22`, an intentionally legacy synthetic paging fixture.
- `BusinessMain.CombatTestSkills.cs:41–47`: independent observation returns before legacy page construction/Observe at `:49–51`.
- `CombatTestSkillSyncBuffer.cs:16–48`: independent snapshots/deltas are bounded, owner/session/hash/catalog/revision-checked before publishing a complete immutable `Skills` collection and Ready.
- `IndependentSkillSyncReady:19` additionally requires negotiated, nonfailed and matching current owner. The owner contains connection, authentication, selected character and generation (`:17–18`).
- `ApplyCombatTestSkillBook:82–100` converts that complete buffer, calls `_ui.ObserveCombatTestSkills`, then clears/refills `_combatTestLearnedById` only on success. Failure makes `_combatTestSkillSaved=false` (`:102`).
- `UI/GameUi.CombatTestSkills.cs:23–31`: book admission occurs even when the skill panel has never been opened or is closed. Only the optional row rendering at `:30` depends on an open panel. No panel-open requirement is introduced by this fix.
- `ResetIndependentSkillSync:20–25` calls `ResetCombatTestSkillUi:26–30`, which clears both page/dictionary data and Saved/accepted movement session. A preserved same-owner map transition clears the accepted movement session (`RetireCombatTestSkillSync:29–35`) until current state is observed again. Owner changes make IndependentSkillSyncReady false before reuse.
- Existing `CaptureCombatTestVisualExecution:32` already selects the independent dictionary under the same readiness check; this fix follows that existing source-selection contract without sharing mutable state or adding a cache.

## Target, reach, map/epoch and HP ownership

- `BusinessMain.CombatTestCast.cs:100–108` requires current map scope, selected owner/generation, movement/map/combat epochs, view/auth epoch and exact target life/revision. A range hint never enters cast authorization; `CanCastCombatTestSkill` and `SendCombatTestAction` keep canonical skill/weapon/resources/pending/CAS checks and Host final authority.
- `CombatTestClickAttackIntent.Poll:53–58` retires a changed target, target position, reach or movement owner. Reach-only changes need not discard a valid authoritative health/selection presentation, but cannot keep an old pending approach.
- `CombatTestWorldSyncBuffer.SameScope` includes reach; cached unchanged rows cannot cross a changed reach. Full snapshots may establish the new hint, without granting a cast.
- `AdventureView.ApplyCombatTest:39–55` rechecks captured local view/movement binding before applying; the reply cannot supply today's local binding. `_combatOverheadSelf` is stamped with that binding and canonical PlayerRevision.
- `CombatTestMonsterProjection:99–143` rejects same-binding combat epoch/source changes, regressed state/actor/player/event/target revisions and equal-revision conflicts. Selection refreshes only a still-alive same-generation entity. A new view binding retires the prior frame/selection.
- `AdventureView.Clear:218–231` increments view epoch and clears bindings, visuals and actors. `ClearCombatTestActors:64–67` also clears self HP ownership. Generation replacement retires exact old target visual feedback before replacing its actor (`AdventureView.CombatTest:185–200`).
- `OverheadHealthState.TryApply:19–24` rejects wrong entity/life, revision regression and same-revision HP conflict. `SyncOverheadSelfHealth:12–15` prevents an older movement/world poll from overwriting a newer saved same-binding combat receipt. The original health rendering/UI behavior was not executed here.

## Verification

`checks/extract_selector.py` extracts the actual before/after production selection expressions and existing IndependentSkillSyncReady expression into a generated pure source slice. It does **not** compile or simulate BusinessMain, Godot, UI, transport, or controller state.

The executable links real `CombatTestSkillSyncBuffer`, `CombatTestSkillPageBuffer`, `CombatTestSkillBook`, `CombatTestDefaultAttack`, generated static skill definitions, and current Shared assembly. The input uses a real codec/hash/catalog-validated independent snapshot and a real legacy page assembly, not a fabricated Ready flag.

**26 checks passed; build 0 warnings / 0 errors.** Included: baseline independent/legacy-null refusal reproduced; fixed independent selection; no legacy fallback; unchanged complete legacy selection; saved/session/negotiated/failed/suspended gates; connection/authentication/character/generation owner changes; reset; weapon/passive/unsupported/unknown-execution rejection; existing explicit binding preference.

Root must perform final whole-client compilation after integration. No engine, listener, UI run, socket test, gameplay/Lua/GS execution, user save, user computer, deploy, Git, or shared mirror change was performed. V1/null wire was untouched by this one-client-expression change; existing wire/whole-feature suites remain separate evidence.
