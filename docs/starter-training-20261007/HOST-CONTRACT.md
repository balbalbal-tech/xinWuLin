# Ordinary starter273 host adapter

This slice preserves the ordinary male261,262,263,264,266,268–272 and female261,262,263,265,267,268–272 paths. It adds273 only through explicit `--starter-training-data` (`BusinessServerOptions.StarterTrainingRoot`) alongside enabled starter and city sources. Existing saves gain no training state until the real owner accepts273 at the actual reachable martial-teacher contact. Old disabled wire omits the nullable extension summary, and old inventory/source/creation hashes remain unchanged.

## Source and new policy

The source catalog pins commit5988037fa7f800370581c30c23d3b12a37655a9c, eight full original files by SHA256 and Git blob, and the exact273 rows/dialogue. Source contract SHA256 is0df625e0d71249c1a7b31e66f4022482151bebd3e1dcb01cfbe42e200d4006f7. No original GS/Lua is executed, and no NPC-template parser is involved.

Source acceptance requires completed272, actual武师 contact, and source3free-cell/50weight reserve. It sets the active task before action241 increments3359 to11, action966 recordsMainTask_New11B, and action706 registers type0/template1806/custom6731. The source target name is exactly新手练功木桩 and source count is3. The source map field is blank.

`starter-training-targets-v1` is explicitly NEW: three stationary owned targets at the reviewed Unity coordinates(64,78),(65,76),(68,76), bridged solely through the existing finite GS100↔Unity10025 policy. Startup verifies their actual navigation containment, direct segment from the martial teacher and reachable path from ordinary spawn. There is no invented global coordinate mapping or source spawn/template claim.

Targets have HP30; each server attack removes10HP, with700ms cooldown and1.5Unity-unit range plus actual nav segment/contact checks. The action allows empty-handed or actual owned equipment; existing canonical inventory validation applies. Damage does not claim to implement an original weapon or skill. No incoming damage, killEXP or drops exist. No second playerHP or EXP balance is introduced. The existing canonical AdventurePlayer and LearningActor object identities are retained.

## Durable progress

Optional player.StarterTraining stores three exact target identities/anchors, all nine bounded hit receipts, unique fatal transitions, source trigger state, last cooldown deadline and the completion reward receipt. Every attack and source task effect uses the existing full OnlineState clone/preflight/write/publish transaction. A failed write publishes no HP, death credit, counter, cooldown or reward effects.

A death credit can arise only from a10→0HP transition of the selected authenticated owner's valid-generation, matching-name target. At three persisted deaths the finite source-trigger representation sets active-slot+20 bit1. Source byte ordinal2 trigger-count1 is explicitly represented as256 at active-slot+10, consistent with this adapter's finite low-bit representation, without claiming general native GetByte/SetByte parity. Turn-in requires the real武师 contact again, then clears active-slot/offsets, sets3016 bit25, grants80EXP then500铜, and stores their receipt in one transaction. No successor task is auto-accepted.

Cold validation derives HP and deaths from hit receipts; verifies exact owner, generation, source name, fixed anchor, monotonically ordered player revisions, cooldown timestamps, source slots, count and trigger agreement; and requires a reward receipt exactly when the completion bit is set. Old profiles containing273 state without explicit adoption are rejected. Loading an adopted save without training resources is rejected.

## Clock and movement

The NEW persistent clock is trusted TimeProvider UTC Unix milliseconds. `NextAttackUnixMs` equals the last committed hit time plus700. Within a host lifetime an additional monotonic timestamp gate prevents a forward wall-clock change from speeding attacks; it survives reconnect/reselect because it is held by the story service. Monotonic timestamps are never persisted. On restart UTC enforces the saved deadline. Small backward clock corrections can delay availability; deadlines more than5minutes ahead of current trusted UTC reject startup, and similarly invalid live clock values reject attack. This is a declared replacement timing policy, not native GS timing equivalence.

Before attacks, movement must be saved and its route queue genuinely empty, not merely a stale-revision snapshot sayingMoving=false. Attack tokens bind connection owner, character/generation, canonical revision, position and movement session. Successful attack updates the stopped movement session's observed revision. Move, identity leave and other story changes invalidate attack tokens. Client stop/revision synchronization remains required; attack intent never performs teleport or accepts client position.

## Wire

NEW2120StateRequest,2121Attack,2122Reply,2123Changed. Attack intent carries only Session,ExpectedRevision,TargetId,TargetGeneration plus version/requestId. UnknownHP,damage,count,actor/map fields are rejected by strict host decoding. Request-ID payload conflicts remain rejected. Replays execute no service operation and reconstruct current state; if the current owner/movement context is invalid, they return a rejected current-state response rather than stale targetHP. A successful reply is queued before changed/world publications.

StarterStoryState has a nullable StarterTraining summary only when the option is enabled. Existing catalog/policy fields retain their city/female identity; SwitchPolicy becomesnew-explicit-starter261-273-enable-v1. Detailed training state includes canonical Revision/PositionRevision and MovementSession. An own successful pending attack reply may advance the captured stopped revision by exactly1 before the subsequent world publication, which the client must coordinate before another action.

## Validation status

The final production host build and real TCP runr4 passed after the FIFO repair: 2,115 assertions, 43 walks, 1,501 movement ticks, 18 committed hits and six committed deaths across ordinary male and female261–272→273 paths. Runr4 exited0 in153.311seconds and verified all289tracked source files unchanged; private temporary accounts/saves were removed. Evidence is `validation/starter-training-host-run-r4/result.json` and `suite/report.json`. Final replay evidence shows exact same request bytes, Accepted=true/WasReplay=true, unchanged20HP, one hit and no deaths.

Five focused existing business TCP scenarios also passed, totaling58assertions: real-session ownership/hostile wire fields(14), source learning and reload(9), mastery/forgetting idempotency(11), replacement/logout/disconnect revocation(16), and ticket expiry before replay/shared revocation(8). Reports are `validation/starter-training-cache-{ownership,learning,idempotency,revocation,expiry}-r1/legacy-report.json`. These use the documented isolated compatibility entry at `tests/StarterTrainingHost/LegacyCacheCompatibility/LegacyCacheCompatibility.csproj`, preserving the original five scenario sources. Independent static review found no new FIFO defect in replacement, eviction, clearing,128-entry/2MiB bounds, or identity/expiry paths.

The original complete legacy project did not pass compilation: existing `server/Jianxia2.Server.csproj` recursive GS/obj compile globs include generated files and produce duplicate attributes, and Recovered_Catalog types are missing. The isolated five-scenario result is not a full old-suite pass. See `validation/starter-training-legacy-build-r1/run.log`, the successful isolated-build reportr2, and `validation/starter-training-host-acceptance-summary.json`.

The final verified host binary is `server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll`, SHA256 `c9a7f39f81426bd085eb92d2b4304365c5ecd622a4dd11c3fb9abb06a9283fdf`. Its final build exited0 and preserved292tracked source files; evidence is `validation/starter-training-host-build-final/result.json`. The earlier Release build passed with0warnings/0errors in22.46seconds before the FIFO correction, so that older Release DLL must not be mistaken for the final verified binary. The first plain dotnet invocation did not execute because SDK was absent from PATH; the installed absolute SDK path was used for subsequent builds.

Host/shared source is frozen after these checks. No publication, original-client-byte mutation, original GS execution, original Lua execution, or original skill completion is claimed by this host slice. No274+ extension was made.

## Bounded replay-cache correction

The real ordinary journey exposed an existing shared-host cache-order defect after the128-entry limit. Diagnostic runr3 proved byte-identical first-hit retries (same SHA256) changed from Accepted=true to Accepted=false/WasReplay=false/session_stale while the canonical revision792, targetHP20 and one-hit/no-death ledger stayed unchanged. The attack was not repeated; its very recent reply had been evicted. Evidence:validation/starter-training-host-run-r3/suite/male-attack-replay.json.

The former `Dictionary.First()` eviction did not preserve FIFO after a removed storage slot was reused by a newly cached reply. Peer now owns a bounded LinkedList insertion order alongside the existing dictionary. Count128 and2MiB limits are unchanged; replacements debit/remove the old entry and order node, and identity/logout clearing clears both structures and the byte total. Replay responses do not refresh insertion order. This fix needs the new overflow replay/conflict checks plus existing authentication/business replay regression, whose final results are maintained by the host test report.
