# GS foundation lifecycle implementation review

Review timestamp: 2026-10-03 09:04 UTC. Scope: read-only review of `server/GS/Lifecycle/Lifecycle.cs`, `server/GS/Lifecycle/WorldLoop.cs`, `server/GS/Lifecycle/Entities.cs`, and `tests/GsFoundation.Lifecycle/Program.cs` against independently checked ELF evidence in `evidence-review.md`.

No source edits or builds were performed by this review. No original GS execution or `worlddb.bin`/derivative reads. Existing logs report 9 scenarios / 73 assertions passing and build 0 warnings / 0 errors; those are producer-run results, not an independently rerun test result.

The producer is making concurrent changes. Findings and line numbers below refer to this reviewed snapshot, identified by SHA-256:

| File | SHA-256 |
|---|---|
| `server/GS/Lifecycle/Lifecycle.cs` | `f4111f2c5ab74bc68f36b68c07f0c85fc2eca49072a872524d95184da65fd38e` |
| `server/GS/Lifecycle/WorldLoop.cs` | `0fa0610c8248daa4b4ee91bd0e5959876d6ddb6cf1088329817359c52e756aa6` |
| `server/GS/Lifecycle/Entities.cs` | `04c7367330ba23690e07881e50dea035acb54466127736c19f030aacc1cd570e` |
| `tests/GsFoundation.Lifecycle/Program.cs` | `b7cb48a9f24e8784119c43fc9d0afed793fb0baecb384ddfbfe12b908f2ba451` |

## Findings requiring correction

### P1: Primary NPC expiry omits a proven guard and can remove an NPC the source updates

Locations: `server/GS/Lifecycle/WorldLoop.cs:53,61,82–87`, `server/GS/Lifecycle/Entities.cs:KNpc.IsExpired`.

Both primary and secondary NPC stages call the same unconditional expiry predicate. The original stages differ:

- Primary calls `0x4b9eee` at `0x6ce72c`. A nonzero result branches at `0x6ce733` to the non-expired/update path, bypassing the expiry-frame test
- Direct reinspection of ELF `0x4b9eee–0x4b9f06` proves this helper returns `npc[+0x138] & 0x200`
- Only primary NPCs with this bit clear can enter the expiry deletion branch; the subsequent conditions are expiry != -1 and expiry < current frame
- Secondary NPC expiry starts at `0x6cea5d` and has no corresponding bit guard

Concrete discrepancy: a primary NPC with expiry frame 1, current frame 2, and bit `0x200` set in field `+0x138` survives and receives the regular update in the original. The current managed model cannot represent that bit and deletes the NPC instead.

Narrow correction: expose the observed field/mask or a clearly named unknown predicate without inventing its business meaning, then apply the mask guard only to primary expiry. Alternatively leave primary expiry as an explicitly unimplemented injected boundary. Do not name the bit as a known character category without separate evidence.

Required regression cases: otherwise identical primary NPCs with mask clear/set; an expired secondary NPC with the same bit set must still follow secondary expiry; expiry exactly equal to current frame must not expire in either stage.

### P2: Cleanup can reenter a directly called public loop and partially destroy lifecycle state

Locations: `server/GS/Lifecycle/Lifecycle.cs:148–168,172–184`.

`Cleanup` rejects `_breathing`, but public `MsgLoop()` and `MainLoop()` can run independently without setting that flag. Their active `_phase` is not checked by `Cleanup`. C# monitor locks permit same-thread reentry.

Two concrete call sequences:

1. Call public `server.MsgLoop()` directly. A poll callback calls `server.Cleanup()`. It passes the `_breathing` guard, marks the server cleaned, runs teardown under the reentrant lock, returns to the poll loop, and the remaining poll callbacks still execute against a cleaned server
2. Call public `server.MainLoop()` directly. A core/world callback calls `server.Cleanup()`. It marks `_cleaned=true`, clears readiness/running state, invokes cleanup callbacks and releases the shell. Only then does `core.Cleanup()` reject the active core tick. Future `server.Cleanup()` calls return immediately because `_cleaned` is already true, leaving the partial cleanup unrecoverable through that API

The ordinary outer `server.Breathe()` path is protected; the current reentrancy test covers only that path and MainLoop reentry, not these public-loop cleanup cases.

Narrow correction: reject nonzero `_phase` before any cleanup state mutation or callback. Add direct MsgLoop and MainLoop callback tests proving rejection leaves cleanup callbacks uncalled and preserves the ability to run a later ordinary cleanup. This is a correctness fix for the declared NEW managed safety policy, not an original-GS behavior claim.

## Material test gaps, separate from existing implementation errors

1. **Negative activation must execute work.** The loop over `{-1,18,19}` at test line 73 checks only the final activation value. An incorrect implementation that skips negative Regions entirely would leave -1 unchanged and pass. Assert all six stage visits, an entity callback, and ActiveRegionCount for a negative value. Current implementation is correct by inspection
2. **NPC2 eligibility boundary and expiry equality.** Add countdown 1 -> 0 without update, then next Region visit updates and ends at 17. Add expiry == frame as a non-expired case. Current signed conditions are correct, except the missing primary bit guard above. A mixed list with dormant entries before 100 due entries would further prove the cap counts actual updates rather than visits
3. **Independent normal-range oracle.** The current overflow test chooses input as `KCoreServerShell.MaximumElapsedMilliseconds + 1`; it cannot detect an incorrectly changed maximum. Independently assert elapsed `119304647` is within range and `119304648` is rejected at 18 FPS, with no frame increment or world callback on rejection. The constants and checked calculations are currently correct by inspection

The producer already identified and is fixing Enum.GetValues/PollOrder-derived expected values; that duplicate issue is intentionally not counted here.

## Reviewed contracts that are sound in this snapshot

- **Normal timing domain:** elapsed origin is nonnegative, backward clock is rejected, elapsed and frame delta are constrained so both products are nonnegative signed-32-bit values. Their difference therefore also remains within signed-32-bit range. The Int64 comparison matches the normal nonwrapping source gate for these inputs
- **Equality and step count:** zero/equality is accepted; every accepted core call increments once. Idle returns the current frame with Advanced=false. Large jumps require multiple separate calls. Tests independently cover 0, 55/56, 111/112, and 1000 ms behavior
- **Timing omissions disclosed:** original microsecond-baseline bug, CPU-clock fallback, overflow behavior, and automatic frame-baseline reset are explicitly reported as unimplemented. The manual baseline-reset adapter is separately labelled
- **Startup scope:** callbacks are required, startup coverage says injected ordering boundaries only, and early/late callback failure prevents world entry. No parsers, network protocols, or complete original Init implementation are claimed
- **Outer phases:** ordinary Breathe polls the six services before core MainLoop and returns the distinction between continue-running and frame-advanced; idle hint is 1000 microseconds
- **World queues:** one fixed registration-order pass drains each queue including messages added to that same queue; later-world to earlier-world messages wait for the next frame. All queues are visited before world updates. The existing cross-world test exercises this distinction
- **World gates:** either gate field -1 skips world updates while the earlier queue pass still runs; Regions are processed before supplemental NPCs
- **Region order/activation:** the six stages follow NPC1, NPC2, object, Missle, player, unknown. Zero skips, negative enters, and only 1..18 decrements at the tail. ActiveRegionCount includes a Region whose activation becomes zero during that visit
- **NPC2 budget/countdown:** local count increments only for performed updates, max 100 per Region call; reset18 immediately decrements17; positive and over-budget countdowns decrement. Expired entries bypass both update and decrement
- **KPlayer composition:** KPlayer directly derives KCoreObject, KNpc derives KCharacter, and the player resolves an associated NPC rather than inheriting it
- **Identity policy:** per-slot generation and stale player-association protection are explicitly NEW. Command1001 rejects stale/missing handles without claiming the original identity generator was recovered. Generation increment is checked and cannot wrap silently
- **Mutation policy:** snapshots plus membership/generation rechecks are clearly declared NEW; the module does not claim intrusive-list ABI equivalence or complete original deletion teardown
- **Unknown behavior:** command2002, activation-expiry missile filters, rotating synchronization, world retirement, and external/post-world services remain explicit boundaries rather than guessed business implementations

## Review conclusion

The foundation stays within a narrow and appropriately labelled reconstruction scope overall. Correct the primary expiry guard and public-loop Cleanup reentry before treating this snapshot as ready. Add the focused regression cases above; then refresh build/test evidence for the changed files. This review provides no claim about original-runtime execution, business completeness, arbitrary multithreaded access, or current-client protocol compatibility.

## Resolution in final staged implementation

Both findings are corrected: primary expiration now checks neutral `UnknownFlagWordAt138 & 0x200`, while secondary expiration remains independent; Cleanup rejects any active `_phase` before mutating lifecycle state. Added tests cover both public-phase reentries, negative activation actual execution, countdown1 and expiry equality, and independent ordinary gate boundary literals119304647/119304648. Final evidence/test-results.json records the rerun, not the original reviewed revision. Entity callbacks were also renamed Recovered_Update and tagged NEW; no-op4862f2 was corrected separately.
