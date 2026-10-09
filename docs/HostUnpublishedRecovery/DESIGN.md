# Host unpublished-state recovery barrier

## Scope and inputs

This isolated patch is based on the published quest283 read-only prerequisite slice (`a8e0219bede2909f7e9365c470094c3b29299c32`) plus the exact 23-file, default-off PathMovement payload now published as `0e62010d11656cf404a8ea524b7ae2064bb1cec3`. The later audio commit `7aded5c9493961b1cc912b6a679a4cbb02c1d46d` changes client-only inputs. No quest283 acceptance, completion, save schema, opcode, or NPC/contact is enabled here.

## Contract

A failed durable replacement/publication boundary can leave a newer valid snapshot on disk while the host retains older live objects. Recovery is a fresh BusinessStore/host cold load. The existing ordinary dirty state (including a definite pre-replace failure) is not fatal and keeps its original retry behavior.

Fatal signals are WholeTransitionUnpublished, SecondLessonUnpublished, the store aggregate unpublished callback, and the existing ordinary combat/whole active proposal/growth/crafting/story/storage publication-contract fault flags. They latch for this host lifetime at host boundaries, under the host gate. They are deliberately not observed from a transaction's own inline prepublication source validator: a successful inline transaction may temporarily set the store marker and then clear it before returning.

After latching:
- dispatch stops before expired-session gameplay cleanup, opcode handlers, and reply-cache lookup;
- only minimal actor-free Ping and connection-only Logout/CharacterLeave are allowed;
- connection cleanup removes selected ownership and the current ticket but calls no source detach, stage, save, cancellation, movement callback, or world publication;
- the scheduler skips every subsequent source retry/timer pass, continuing only as a paused loop;
- unsafe outbound frames are denied at enqueue; already queued unsafe frames are discarded when the writer reaches them;
- the writer reads only a peer recovery latch, never gameplay state;
- shutdown joins sockets and tasks, disposes resources, and reports cold reload required without checkpointing old memory;
- trusted SetPositionFromServer also refuses before actor lookup.

Bytes already written to, or in flight on, the network cannot be recalled. The deterministic queue test pauses a frame before its write/filter and proves only that still-unwritten queue entry is dropped. Recovery responses themselves contain only request identity, result flag, and `business_cold_reload_required`, with no actor state or account list. Client-specific recovery UI is outside this patch; existing Result handling receives the new error.

The fatal global result takes precedence over PathMovement's narrower path-only reset. Normal healthy path behavior and all path hooks remain intact; PathMovement stays disabled by default. Enabled-path plus this barrier requires its own combined check before claiming that combination tested.

## Planned verification

Use the exact digest-verified private real TCP earned282 L1 checkpoint from the completed first-slice journey. Credentials and snapshots never enter public evidence. Positive growth and lessons use real TCP handlers, actual authoritative movement/contact, and the real scheduler. Generic whole/second boundary faults use explicitly marked test-only prospective EXP/revision snapshots solely to create a distinguishable newer disk image; these are not claims of earned rewards.

Coverage: real replace fault and cold recovery, cached-read suppression, mutating/read-only/new-auth requests, actor-free exit, paused timers, queued stale frame filtering, normal dirty growth retry, actual GS35 then GS36 successful inline publication, GS36 definite pre-replace retry and after-replace cold recovery, and a real GS36 whole-cast scheduler publication. Original GS/Lua4 is not executed.

## Files

Production: BusinessServer.cs, BusinessServer.Lifecycle.cs, and new BusinessServer.UnpublishedRecovery.cs. No path-owned file outside those shared entry points is modified. Tests: isolated HostUnpublishedRecovery executable.

Status: final fresh Host build succeeded with zero warnings/errors; the original v1 TCP suite passed 172 checks, then independent review correctly rejected three missing boundaries; the final v2 combined tree passes 188 complete Host checks and 564 atomic283 checks. `verification/` retains the final raw result and the initial test-expectation failure. The initial test expected a previously denied growth request ID to become accepted after the I/O fault cleared. The existing protocol intentionally replays a cached denial. No production behavior was loosened: the corrected test proves that denial remains cached, a fresh request purchases once, a real later timer can fail definitely before replacement, and the actual scheduler retries its retained timer after recovery. All cases reran together to final PASS.

An initial default-parallel build returned failure with no diagnostic errors; the explicit single-worker/no-shared-compiler build succeeded, followed by the final clean 0/0 build. The local verbose successful build is retained in the candidate logs, while the final raw build result is included here. Tests run only rebuilt .NET and official modern Lua 5.5.1.

## Reviewed v2 corrections

The former 172/131 counts were insufficient. The old frozen payloads remain unchanged and were never published. Three new negative controls fail against the old implementation at their intended assertions. The final v2 complete suites are separate fresh passes, not a sum of partial runs.

1. Each peer now has a small send-authorization mutex. EnterRecoveryMode takes it while setting the latch. The writer takes the same mutex around its final recovery check and the synchronous start of NetworkStream.WriteAsync, and awaits the returned operation outside the mutex. It never awaits network I/O while holding this mutex or the global host mutex. The pause hook is after the old optimistic check but before final authorization, proving that this exact former TOCTOU window cannot start a stale write after latching. A write already started before the latch is in flight and cannot be recalled.
2. The scheduler observes recovery in a finally block while still under the host mutex, covering early continue and source exceptions. The new test creates a real retained whole proposal via a definite pre-replace impact failure, then faults that exact proposal's retry after replacement. It records the latch at the end of that SAME tick, before another request or tick can mask a missing observation. The old code fails this assertion; v2 passes.
3. The separate atomic283 patch adds reference-identity fences. Both patches were built and tested in the same combined server tree. These release manifests remain separate minimal file sets. The standalone v2 source trees were not separately executed in this group.

The original completed282 fixture has ten dead rabbits. The first test arrangement incorrectly looked for a living one; that failure is retained and is not counted as a vulnerability counterexample. The corrected branch uses actual TCP and the same unchanged fixture: learn35/36, move to a real dead rabbit, receive the existing active_target_dead denial (which already selects the host whole-session mode), then move and cast at the still-live practice target. No rabbit, learned skill, health, EXP or save state is injected for this route. The existing real ordinary/practice policy is used, not a new QA profile.

The exact-v1 identity counterexample and diagnostic-instrumented v1 host counterexamples have exit134 due to their expected unhandled assertion. Public evidence contains no fixture bytes or login data. HOST_REJECTED_SEMANTICS_FROM_V2.patch reconstructs only the rejected host guards for an isolated test copy; never apply it to a serving host. Run the full current Host suite with HOST_RECOVERY_FOCUSED_CASE unset. For the rejected host guard checks, use after-check and retained-retry respectively and require the stated assertion failure.
