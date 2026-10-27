# NEW explicit Guide2 quest1203 Host integration

This is a fresh schema2 opt-in test profile, not recovered original escort/combat/cutscene logic. The client must prominently show: **NEW测试替代：不执行原陪同/战斗剧情，仅显式确认Guide2地点**. Arrival, reading state, opening or closing the UI never completes the condition. No original GS363 handler is reused.

## Modes and compatibility

Existing readonly31, standalone1201 and Combat1202 modes remain selectable. The new Host references both the original `CombatQuestAggregate` and uniquely named `CombatQuestAggregate1203`; their namespaces, typed save/journal/session adapters and fresh save markers are separate. A new Guide store cannot import/open an old1202 save. The old profile remains its original schema and token/marker. Both modes were exercised on this same Host artifact via actual bounded loopback TCP fresh/restart.

New option: `--configured-world-guide NEW-worlddb-quest1203-explicit-guide2-test-v1`, alongside explicit existing quest1201 and combat options. Startmap1 only. New save directory, token `guide1203.access-token`, marker `guide1203-world.profile.json`; no migration, reset or seed prerequisite. Default options do not enable this test substitute.

## Actual authority

Guide Read/Cancel requests do not clear a walking path, advance world command revision, or retire unrelated source-NPC/1201/1202 capabilities. They read persistent quest state under the authenticated current map/epoch and nonfuture stored command revision; they do not persist an intermediate interpolated pose. Only explicit Open/Confirm stop walking, synchronize the live pose and require the full store/world contact fence. This boundary is covered by actual Host-loop and TCP regressions, not only session tests.

The new aggregate must genuinely complete1201 and1202 before1203 activation. Source NPC13420/prototype1002 publishes; Guide2 is a landmark, not an NPC; source NPC13548/prototype1067 verifies submission. All1203 actions require actual authenticated character/current world/native movement and three-dimensional1.5 contact, server-only10s opaque capability, explicit one-use Confirm and same aggregate CAS. Accept/Explore award0; Submit awards650 once, derived total70+200+650=920. Chance0 is an explicitly NEW fixed-reward interpretation, not original probability recovery.

Guide2 coordinates(-34.79999923706055,0,-10.699999809265137) are pinned to canonical decoded landmark row SHA8f7197ba…, distinct from NPC binary spawn row hashes. Source quest1203 rowSHAeccd5989… is independently pinned. The UI must validate actual SourceNpc fields against current admitted roster, not fabricate verification from constants.

`NewConfiguredWorldHost` shares one monitor for movement, roster, quest and combat mutations with the Guide authority. Wrapper mapping captures the NPC before the authority call and compares complete identity/generation/alive afterwards, also comparing current world position. Any post-commit mapping uncertainty emits no success receipt, retires capabilities and remains fault-closed on reentry; reopen resolves durable truth. Only a current successful Confirm returns a receipt. Read/Open/Cancel and historical Completed views never replay650 as a new award.

The combat producer remains core-only and unchanged:210 pinned map1 source1087 monsters, HP100/damage25/range1.5/cooldown750ms/respawn30s. Respawn checks occur when walking is stationary; restart grants no offline timer credit. Population lifecycle hooks are not combat authority. No retaliation/player damage/original balance claim.

## Wire and UI

-63022: exact46-byte request (three int64LE fences, operation byte, action byte, uint32 entity, .NET Guid16 token); no client position/XP/kill/progress fields.
-63023: Shared-only JSON response with exact mode/policy/sourcequest/connection/map scope, readonlyView, optional serverPrompt, and current-only persistedReceipt.
-63024: reserved, not used.

Join separately binds GuideMode/GuidePolicyId/serverConnectionGeneration; fields are omitted for old modes. Authenticated full roster acknowledgement precedes explicit Read. Read updates the Active Explore entry only; it never auto-opens a task or confirms. Movement, another NPC, Close/Back, world map, focus loss and disconnect retire the pending capability. Full current native source geometry, not a synthetic route command, is used in runtime acceptance.

## Evidence boundary

`results/pure-tests.json`: actual Host/store component tests using trusted test poses, real disk and native navigation; not engine evidence. `results/latest-tcp-run.json`: actual Guide fresh/restart (47 genuine prerequisite,29 Guide,7 reopen checks); `results/latest-compat1202-tcp-run.json`: old mode47+10 checks on the same artifact. Independent review additionally injects actual AfterCommitPublish failure and confirms reopen920 without a false650 reply.

Root alone runs Godot/9007. This package does not claim engine or Windows acceptance until the separately pinned runtime QA result exists. Old accepted1201/1202 packages remain unchanged.

## Actual walking/read-only regression correction
The failed Godot run `194621` is retained as evidence: a background Guide Read formerly cleared the movement path. An intermediate repair that persisted an interpolated pose also failed the store's same-command world-revision fence. Neither failure is an accepted build.

The corrected Host only stops and synchronizes persistent live pose for explicit Open/Confirm. Read/Cancel neither write the world nor clear the path, increment command revision, or retire source-NPC/1201/1202 capabilities. The separate readonly authority revision checks authenticated live request scope, exact persisted owner/map/epoch and a nonfuture positive persisted revision; Open/Confirm retain strict full persistent/live pose equality. No aggregate revision rule was loosened.

`latest-raw_movement_read_cancel_probe.json` pins real TCP movement, exact arrival without a second Move, Open/Confirm stop behavior, ordinary reconnect and actual Host restart preserving the final pose (both exit 0). `latest-raw_foreground_capability_probe.json` pins real source-menu token and all1201 accept/talk/nonce/submit plus1202 accept capabilities surviving background Read/Cancel. These are protocol/real Host tests, not engine acceptance. All source rules remain explicitly NEW testing behavior.
