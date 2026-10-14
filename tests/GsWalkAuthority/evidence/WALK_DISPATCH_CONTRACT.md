# Finite command1/command2 dispatch contract

2026-10-14. Static evidence only; no original GS execution, loading, emulation, SDK, engine, repository edits or publication. This is an implementation contract, not a claim that walking is implemented or the positive-index heartbeat is recovered.

## Result

A small source-backed dispatcher is feasible for known ordinary player roots already at the NPC command boundary, current action0/1, and command1/2. It must share the existing raw FIFO and current command/action/coordinate state with the same-frame action callback. It cannot be a separate movement ticker. Direction establishment and actual action stepping remain explicit typed dependencies, with unsupported results until their finite branches are implemented.

Three details materially affect implementation:

1. A command2 discarded by the remaining-count filter **has already replaced the current command and been popped**. The old callback can run against the new target in that same frame. Discard does not mean state unchanged or old target retained.
2. 5b63e0 ignores the numerical return of 5e9ea4. Within a supported resolver branch, even return0 (already near) still installs/refreshes action1 and returns success. The successful command event precedes that frame's callback, which can then stop without moving.
3. Action0 is the real callback 5bc85e, not null/no-op. Command1 resets the idle counter to0, and the same-frame action0 callback increments it to1. Its >180 branch involves regeneration; skipping it indefinitely is a NEW behavioral omission, not a recovered source implementation.

## Evidence and provenance

Fixed ELF: `/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf`, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

`EVIDENCE.json` contains complete hex, start/end-exclusive, ELF file offset and SHA256 for each selected range; every byte of 23 prior ASM ranges was compared against matching ELF PT_LOAD bytes. Ten small fresh static ranges and three data tables were extracted. ASM copies in `asm/` retain address/bytes, not misleading nearest-export symbol names for fresh ranges. `verify_static.py` reproduces only static reads/disassembly/assertions. `VALIDATION.json` records the checks that actually ran. No behavioral test of an implementation ran.

Read source root: `/tmp/jianxia-godot-mobile-integration-20261014`. Its manifest is honestly pinned to `27cd15ba1adeef5496294d77d6510d0cea66aae7`; six relevant C# files match that manifest's Git blob hashes, recorded in EVIDENCE. Parent reports current published main f50466ae differs only by the known 50-file Godot delta, not these GS files. This report did not independently query Git or relabel the older manifest.

## 1. State ownership and exact helper meanings

Use descriptive offset names until semantic identities are independently established. All scalar root values below are supplied known values, never implicit zero. Unknown fields return `Unsupported(PC, field)`.

- +0x08: source object ID, returned by 4b9eca. Distinct from positive root index at +0x0c and owner/player index at +0x13c.
- +0x138: flags. 4b9eee returns flags &0x200 (player-root test). 5d6ebe(mask) returns flags &mask. These are not +0x1448 flags.
- +0x140: action ID. **4d4906(root, n) is equality action==n**, not a general status-bit checker. 4d48e2(root, mask) instead tests +0x1448 &mask.
- +0x148/+0x150: 16-byte C++ member-function pair. For finite action0/1 the second word is0; the first words are 0x5bc85e and0x5bcb1e. Preserve the semantic callback selection in managed code; never invoke copied native pointers. Other pairs/virtual variants unsupported.
- +0x158: byte written0 on dispatcher entry and1 when action was explicitly installed or refreshed. Not the dispatcher success result.
- +0x15c: kind, separate from player flags and action ID. Do not guess Hero's numeric kind from display identity.
- +0x1c0+4*i: attribute i, direct signed int32 load at 4d483a. The finite contract needs A[2], A[0x99], A[0xa8], A[0xc1], A[0xc2], A[0x177], A[0x182]. More attributes become necessary only when additional branches are enabled.
- +0x12f0..+0x1307: six-word CurrentCommand C. Kind, target native X, target native Y, operand3, operand4, operand5. These are command state, not coordinates.
- +0x1308..+0x131f: six-word LastDequeued D; copied after pop before dispatch, including failed establishment.
- +0x1320..+0x1337: six-word LastSuccessful S; copied only when dispatch returned nonzero. Do not use S as the moving action's target.
- +0x144c: existing five-slot raw FIFO. +0x14c4 is its signed-byte count (object+0x78), accessor5d6eda; use the existing managed queue Count rather than duplicate counters.
- +0x1448: independent status/mode flags. In on-foot finite path mask0x100 is0 and bit0x2000000 is cleared by source helper5a9398. Note player-flag0x200 at +0x138 is unrelated to heartbeat exit-flag0x200 at +0x1448.
- +0x14cc: signed int16 read against100 by establishment/action. Even if its two on-foot branches produce the same bit result, it is a source read, not proof it is zero.
- +0x18b0: increments in pre-command heartbeat; command1 resets it0.
- +0x18c4: idle counter; command1 resets0, action0 increments when <=180.
- +0x18cc: movement-related counter; command2 resets0 in finite A[0x177]<=0 branch.
- +0x18e8: per-NPC last global-frame stamp, already owned by the held-root heartbeat entry. Do not invent an independent parallel stamp for the same root.
- +0x70..+0x94: source location fields: map +0x74, region+0x7c, cell X/Y+0x80/+0x84, fractional offsets+0x8c/+0x90, direction signed byte+0x94. The direction setter6005ae stores its low byte only.
- Embedded movement context root+0x118: owner pointer at+0; words +0x10/+0x14/+0x18/+0x1c = root+0x128/+0x12c/+0x130/+0x134. This is not the unrelated repository filesystem PathContext type.
- Player companion/control tuple at player+0x5b20/+0x5b24/+0x5b2c is read by stop, walk establishment and notification. Require a real matching player relation via root+0x13c and source lookup5ffb94, never a fabricated non-null player. The finite no-companion setting is an explicitly supplied byte0xff at+0x5b2c.

One authority object must expose all these views. Raw FIFO, dispatch C/D/S, direction resolver, action step, region sampler and persistence must not each own divergent copies of position, action or target.

## 2. Entry, source frame and unsupported domains

Use the existing KCoreServerShell.Breathe gate: exactly one logical frame per accepted call. Rejected result has no dispatcher or action visit. Do not multiply movement by poll elapsed time, 5ms, 100ms, delta-time credit, or run a catch-up while-loop.

`AcceptedCoreFrame.From` is a NEW existing accepted-result handoff, not a native data structure and not itself per-NPC deduplication. `StableCurrentRegionSampler.Visit` intentionally allows repeated semantic visits and samples before `onNpcUpdate`. Do not alter that shared cursor or add a broad frame dedup there. Keep NPC stamp semantics at the NPC boundary. Choose exactly one Hero update path: the matching subject's onNpcUpdate callback, or a separately named bounded Hero visit after accepted core return if Hero is not in that list. The latter is NEW host scheduling and must not also register a KNpc callback in worlds.

Existing Recovered_EnterHeartbeatAt5aa094 writes +0x18e8 then stops at UnsupportedPositiveIndexBody/0x5aa8be. It cannot be treated as permission to jump over all positive-index work. A future continuation must share its root/stamp, not call entry a second time and get SameFrameReturned. The narrowly provable preceding segment is:

- +0x1448 &0x200 => source early return, no dispatch/action.
- +0x1448 &0x10000000 => special action5 branch, outside this alive slice.
- Increment +0x18b0 at5aa95b..5aa968.
- Read A[2] at5aa980; require >0 for ordinary alive branch. <=0 queues command8 through another path; unsupported here, not silently treated alive.
- Read +0x138 &2 at5aaa43 via5d6ebe. Nonzero skips AI callback58b392. Zero requires a separately recovered AI boundary; do not silently skip it just because there is only one Hero.
- At5aaa6a call dispatcher5af3cc; then load the **post-dispatch** pair+0x148/+0x150 and call it at5aaad8.
- There is substantial heartbeat work after5aaada. This document does not claim that tail or complete heartbeat. A bounded managed command/action slice must say so explicitly, or wire the continuation into a separately recovered full body.

Finite dispatch profile: actual known player-root flag0x200, current action0/1, kind!=7 (special readiness owner relation), valid owner/player mapping, companion byte0xff, known C/D/S/FIFO and movement state. Other current actions/kinds are explicit unsupported rather than blanket-ready. For a full alive-entry/admission adapter also exclude unsupported kind4/11/14 heartbeat branches and command2 kind3/5 branches as detailed below.

## 3. Admission is separate from readiness

A raw queue record is unauthoritative. Before making mobile input create a source-semantic command, implement the relevant finite admission prefix or explicitly label its replacement NEW. No C2S reported P/D/I changes source position/action.

0x5aca52 ordinary1/2 sequence:

1. Block source entry when root flags1448 &0x100000.
2. Call5acce2 for admission. On supported ordinary action0/1: reject player+0x8720c flag0x1000; reject arithmetic signed A[0xa8]>>6 in {1,2,3}; reject A[0xc1]&8. Missing owner lookup must be explicit unsupported in the managed profile even though some native branches can skip a null player. Action5/6/20/23 have distinct source branches and are outside profile.
3. For command2 additionally reject kind15c==3, reject A[0xa8]&2 or flags1448&0x400000. Skill-type lookup5d7250 at5ad2fc still occurs even though its action14/15/16 conjunction cannot reject action0/1; a source-fidelity trace must supply that read or explicitly document pruning of side-effect-free irrelevant reads. Kind5 requires map-ID/operand low16 matching; do not assume this absent from unknown kind.
4. Earlier5d0566 reads byte root+0x1360; for command1/2 its bitmask gate0x1402c000 is false regardless of that read. It is not permission to ignore other admission gates.
5. After5acce2, 5aca52 looks up player via4b9f08→4d4f3c and rejects player flag0x40000. This is a second gate, distinct from0x1000. Under finite action0/1 skip special action7 argument rewrite and action23 handler. No FIFO clear for1/2.
6. Reserve/store one six-word record, capacity5. Only if reservation succeeds: for player clear flags1448 bit0x80000; helper5cdf62 writes observed global frame to+0x18d8; helper4d4a8a's value is stored+0x18e4. Do not claim queue-only StoreRaw reproduces these side effects.

Ordinary command1's operand fields are still copied as given; it ignores them for stopping. Mobile wrapper should deliberately create canonical zero operands as a NEW mapping. Ordinary command2 target uses operands+4/+8 in **native integer world units**, not fixed1024 and not mobile floats. The active action later assembles its current position in fixed1024. Mobile adapter's epoch/ownership/path-policy checks precede admission but are not originalGS fields.

This report pins admission body and its direct field helpers; actor/player set lookups, current skill lookup, and4d4a8a are interfaces still needing existing verified adapters. Do not replace all with true/zero. First dispatcher-only implementation may accept already-admitted internal records, but must not expose raw StoreRaw as mobile gameplay acceptance.

## 4. Readiness and dispatcher algorithm

Use a typed result, not bool: `NoHead`, `UnsupportedBeforePop`, `ConsumedWithoutEstablish`, `EstablishedWithNotificationDisposition`, plus state/trace deltas. If following partial source execution, also expose boundary and committed prefix rather than pretend unsupported rolled back.

Readiness5ae9ee for chosen kind!=7, action0/1, head.kind1/2:

- Early command8/9/18/24/25/3 branches do not apply.
- kind7 owned-control branch5aeba2 does not apply; this is why kind is required.
- rel32 table0x1387790 entries0/1 both resolve to5af2e1.
- head.kind!=3 takes5af3c0 and returns1; no queue mutation in this finite readiness branch.
- Other action branches are not generally equivalent. Some readiness branches pop the FIFO themselves and returnfalse. Do not generalize a pure predicate to them.

Exact finite sequence, once per NPC visit:

1. Peek FIFO+144c (5af3e6); empty returns without changing C/D/S or dispatch flag158. Existing callback is still eligible afterward.
2. Evaluate finite readiness5af404. Unsupported means a NEW fail-closed boundary, not source-not-ready. Do not coerce it to false then silently continue moving in an unknown domain.
3. Copy all24 bytes head into C at5af421..5af442.
4. Pop at5af456, exactly once. No draining loop.
5. Copy C into D at5af45b..5af486.
6. Enter5ae43e: set flag158=0; save the **new** C locally, dispatch using table0x1387714: command1→5ae4b8→5b6276; command2→5ae4cc→5b63e0.
7. On return, if flag158==0, restore that locally saved C (5ae845..5ae875). This is not the pre-pop C. Do not restore the old path target.
8. If dispatch return0, stop command processing at5afb0b: no S update, no command notification. This does **not** skip current action callback.
9. If nonzero, copy final C to S at5af4a6..5af4d1, then evaluate notification branch; return to heartbeat and run post-dispatch callback once.

Backlog filter command2: after pop, if Count>1 return0 at5b6435; commands18/24 bypass but are unsupported here. For ordinary head2 initial counts1/2 pass, initial counts3/4/5 consume one without establishing. No coalescing loop, no choosing last target. Already-walking action may now see the newly copied C target, even when S stays old and no command event is sent. Preserve this test before introducing any NEW mobile transaction policy that normally prevents backlog.

## 5. Establish command2 in the finite on-foot domain

5b643f action==27 gate is false for action0/1. Action7 special direction-only branch is also false.

- Read A[0x177]. Recommended first finite domain A[0x177]==0; source goes5b6644 and writes counter18cc=0. Positive values lead to speed-accumulation branches (also A[0x17a]/prior S/mode conditions); reject as unsupported until recovered.
- Read signed16 field14cc. If >100 call5a9398(mask0x2000000,0); else call it with value from flag0x100. For on-foot flag100=0, both clear bit2000000.
- 5a9398 is not just a bit setter: it reads A[0x182] and may call609580 on a transition. First finite domain explicitly requires A[0x182]==0, so clearing the bit needs no hidden recalculation. Do not assign that attribute a guessed semantic name.
- Require on-foot bit100==0 and read A[0x99]. If <=0, source returns0 at5b671f after the above writes. This supported failure consumes the command; existing action remains selected. Positive is needed for ordinary successful walk. Mounted bit100!=0 reads A[0x9a] instead and is unsupported.
- Player with A[0xc1]&8==0 writes root+0xefc=0, looks up player, and checks the companion tuple. With supplied byte0xff, skip companion command propagation. Do not invent no-companion for a missing tuple.
- At5b68fc call5ffd12(root,0,0,out baseX,out baseY), which goes6d99d0 on the actual current map/region/cell. Assemble fixedX=(baseX<<10)+offX and fixedY=(baseY<<10)+offY with native int32 arithmetic in a declared overflow-safe domain.
- Initialize local outDirection from signed byte94. Call5e9ea4(context root+118, fixedX,fixedY,oldDirection,C.x,C.y,**10**,ref outDirection) at5b698e. Ten is the native establishment probe step, not an action speed, frame period or tolerance.
- Ignore the numerical return for establishment control flow. Write returned/preserved direction through6005ae at5b699f.
- If action is already1: set flag158=1 without reinstalling callback. Else call5aaec6(root,1), then return1.

Finite5aaec6 for old/new actions0/1 with A[0xc2]&1==0: skip action27/7/21 branches; write action140, load table pair1 (5bcb1e,0) or pair0(5bc85e,0) into148/150, read A[c2], set158=1. Nonzero bit0 needs an attribute setter60abe0 and is unsupported first. Setting action1 does not reset18b0,18c4 or all path-context words by itself.

### Minimal resolver dependency, without fake terrain approval

5e9ea4 near branch: with representable signed-int32 squared distance, use current fixed coordinate arithmetic-shift-right10; if squared integer distance<256, zero context words+10,+14,+1c and return0, leaving outDirection unchanged. Equality256 is not near. This tiny branch has no terrain call and can be implemented immediately.

Straight-clear branch: 516d81 computes native direction using506118 and the pinned direction tables, then5d787e/5d7854 give fixed1024 components. Multiply by establishment probe10; query5ea652→6da1f2 using **the same current root/map/region/cell/offset snapshot and authoritative dynamic overlay**. Query0 resets context+14=0, writes computed outDirection, returns1. Query255 returns-1; other nonzero results enter search and stateful obstacle branches. Do not map nonzero to an invented nearest direction. Parent's pure querykernel does not by itself recover direction516d81, its506118 dependency, movement context or overlay producers.

A bounded first resolver may support only near/direct-clear and reject all other branches with `UnsupportedDirectionBranch(PC, code)`. That rejection is a NEW finite-domain refusal, not the source return0/-1. If preflighted before dequeue to keep unsupported requests inert, label this NEW preflight; do not claim native side-effect ordering for that refused request. Alternatively preserve source prefix then stop with a typed partial result, but never replay the popped command on another tick.

## 6. Command1 and notification boundary

Command1→5b6276:

- For player-root, look up actual player and check companion tuple. Explicit byte0xff skips companion propagation; other tuples require unresolved related-NPC lookup and queue mutation, unsupported first.
- Write18b0=0 and18c4=0; call5aaec6(root,0); return1.
- It does not clear raw FIFO, rewrite target/position, snap to target, or suppress the action callback. It does not inherently send a mobile49.

After either successful command, S has been copied before notification:

- For player-root skip the nonplayer command2 rewrite C.operand3=A[99]<<16 at5af9b9.
- Look up player5af9ff. Native null returns without notification; managed finite profile treats unknown lookup as unsupported, not a fabricated success packet.
- Compare player DWORD+0x5b20 to root sourceID(+8). If equal, suppress notification at5afb11. If not equal, call64935a at5afa98 with root, low8 C.kind and five operands. Do not confuse this comparison with the companion-owner comparison+0x5b24 used earlier.
- 64935a is a source command-notification request boundary, not guaranteed delivery or mobile packet47. It resolves object/vtable qualification then calls64844a and receiver sampling/filtering. SingleHero may have no recipients. Preserve an immutable trace event `CommandNotificationRequested` or `SuppressedByPlayerControl` **before action invocation**, rather than claiming an owner ACK.
- Event payload must copy C, current direction/action and pre-action authoritative position when emitted. A delayed serializer must not capture the mutable root and accidentally report post-step position as the pre-step event.
- Socket failure or empty recipient set does not authorize executing the action a second time. Use existing serialized writer; NEW outbox/error policy separate from source semantics.

## 7. Same-frame callback and action-step dependency

At5aaa6f load callback after command processing, even on empty FIFO or establishment failure. Finite callbacks:

- action0→5bc85e: if18c4<=180, increment exactly once; >180 enters regeneration. First implementation must either recover that branch or return explicit UnsupportedIdleRegen, not silently cap/reset the counter. Command1 same frame is safe because it sets counter0 first, then callback makes1. There is no physical movement for the small idle branch.
- action1→5bcb1e: re-read A[a8]&2; nonzero calls stop5b6276 and returns. This is a source runtime stop, separate from admission. Update mode2000000 by signed16 field14cc/onfoot bit100 using5a9398. A177==0 skips accumulation; A177>0 is unsupported first. Read unsigned high16 of C.operand3; when nonzero that is step speed, otherwise read A99 (onfoot) orA9a. Mobile-created commands should use operand3=0 unless a separately authorized versioned override is intended.
- Call5bbd96 once with that selected speed, not once per elapsed interval. With A177==0, input speed>32 is clamped to31; speed32 remains32 and is split31+1, speed31 one31. General split uses quotient/remainder31. Each5ffd94 call uses current C.x/C.y. Failure for action0/1 calls stop and returns immediately; already completed substeps remain.
- Success also reads A[b9]; positive calls60e794. It then calls5f08da after **each successful substep**. That helper reads region trigger via6cf6ca, compares cached root+0x110c, may update it, and nonzero changed trigger invokes script4b223a. Finite no-trigger maps require a verified query0 and preserved cache behavior; neither unknown map nor absence of observers proves no trigger.
- After successful substeps5bbd96 sets flag1448 bit0x1000000 and clears0x400 via5a9398. These also require the A182 guard or the real recalculation dependency.

This report does not claim action1 step closure: 5ffd94 coordinate/direction/occupancy/region-transition logic, 5f08da trigger query, A[b9] effects and idle regeneration remain dependencies. Parent's independent occupancy contract covers producer ordering, not these effects. Establishment can finish before any physical displacement is supported; report exactly that stage.

## 8. Suggested managed API and implementation order

These names are proposed NEW adapters, not recovered symbols.

1. `KnownHeroMovementState`: shared C/D/S/FIFO, action pair tag, flags and known attributes, location/context, owner relationship, counters and held-root stamp. Use `Known<T>` or required explicit values; omitted data cannot be defaulted into supported profile.
2. `ContinueAtNpcCommandBoundary(AcceptedCoreFrame event, HeroState state, BoundaryEvidence evidence)`: evidence says same held-root entry and pre-command segment reached5aaa63. It does not merely say `frame.Advanced=true`. Enforce scope/version and single owner. Do not manufacture a complete heartbeat result.
3. `DispatchOne(state, supportedResolver, sink)`: returns consumption count, dispatch result, notification disposition, boundaryPC and trace. Reuse Recovered_RawNpcCommandQueue, six-word value type and existing frame. A `SupportedResolverReturn(0/1/-1, direction, contextDelta, evidence)` differs from `Unsupported`; no callback may return true without doing its known branch work.
4. `InvokeSelectedActionOnce(state, stepBoundary, sink)`: load current action selection after dispatch. Same accepted event and state; callback may stop within the frame. A source stop need not invoke action0 again that frame: the heartbeat already selected/invoked action1; do not recurse/loop through newly selected callbacks.
5. Store ordered immutable trace/events through both calls: Readiness→CurrentCopy→Pop→DequeuedCopy→DispatchWrites→SuccessfulCopy(if any)→NotificationDisposition(if any)→ActionInvocation→Substep/Stop. No external consumer may reenter queue/state while this transaction is in progress; serialization/exceptions are declared NEW safety boundaries.
6. Add mobile glue only after pure source-semantic tests pass. Mapping47→admitted command2 and49(false)→admitted command1 is versioned NEW wiring. 48/54 remain reports. An owner terminal49 is a separate NEW business policy after actual moving→idle, not native command notification proof.

The smallest useful first candidate can implement readiness+copy/pop+filter+stop+near-target establishment+action0 counter and typed step/resolver boundaries, with no Godot input opened. A real moving candidate additionally needs the supported direct resolver,5ffd94 substeps, occupancy, trigger-free domain and all known-state adapters. Do not publish a stubbed step as a playable closure.

## 9. Planned tests and release gate

These are tests to implement, not tests run in this research.

- Existing FIFO capacity/wrap/stale-word tests preserved; dispatcher never adds a second FIFO or rewrites raw queue semantics.
- Empty FIFO leaves C/D/S/158 alone but selected action is still invoked once.
- Action0 and1 readiness for command1/2 gives true with zero readiness-pop; unknown kind/action returns unsupported, never blanket true. Special readiness self-pop branches remain inaccessible.
- Counts1/2 for head2 establish; counts3/4/5 pop one, C=D=head, S unchanged,158=0, old action selected, no notification. With old action1 verify step reads **new** target; with old action0 idle increments. Verify next frame handles only one remaining entry.
- Speed A99<=0 yields source dispatch failure after18cc/mode writes; C/D changed and FIFO consumed, S unchanged. Do not rewrite this as atomic request rejection.
- Stop from action1 sets action0/pair0, clears18b0/18c4, copies S, emits/suppresses source notification per player5b20, then idle counter1, coordinates unchanged, later queue entries retained.
- Near target (<256) command2 establishes action1 and notification first, then same-frame step can stop. Near resolver outDirection unchanged and context+10/+14/+1c zero. Boundary256 does not use near branch.
- Existing action1 command2 refresh sets158 without reinstalling pair; preserves unrelated context/counters except exact writes.
- Missing known attributes/map/player/companion/frame evidence gives explicit unsupported with documented committed prefix; no phantom success, displacement or owner packet. Mounted, positiveA177, activeC2 bit, A182-recalc domains remain rejected until implemented.
- Native speed selection high16 override versus A99;32 produces31+1,33 underA177==0 produces31. Stop after failing substep does not roll back earlier successful substeps. All callbacks/events share one accepted frame.
- Source notification player5b20==root+8 suppression versus mismatch request; no invented receiver delivery. Immutable pre-action snapshot survives later position changes.
- Core rejected frame has no updates; duplicate NPC visit gets source-stamp handling, without modifying the sampler's allowed repeated visits. Hero exists in exactly one update registration.
- Action1 stop during callback does not cause a second idle callback. Explicit command1 installs idle before callback, so it does.
- Idle180→181 supported; idle181 enters explicit unsupported regen unless its implementation is supplied. No invented100ms timer or181-frame reset policy.
- Verify main candidate still builds/tests independently before any host/Godot change; this report ran only byte/provenance checks.
