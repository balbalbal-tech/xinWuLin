# Held-root command-prefix independent static review

Date: 2026-10-14. Result: PASS for the bounded finite prefix and ownership design at the exact pins in REVIEWED_PINS.json. This is not a build/test result, native behavioral execution result, full-heartbeat acceptance, or gameplay admission approval.

## Reviewed artifact

Candidate source manifest SHA256: 0e2f2b7e38be6181d72b89985a212a91c4627dab67a2ead4439643d026edfc47. Fourteen candidate files, each independently hash-checked against its manifest. Base commit declared by the candidate: 2834a4b63e4d06fcdb5088a9f494caf4b9b98552. Authority45 overlay and neutral validation dependency source were read where relevant. Original fresh-construction baseline was compared from the integration source tree. Exact inspected dependency/evidence pins accompany this review.

No SDK, build, test, Git, Library, original GS execution, original GS loading, or emulation was performed. Writes were confined to this review directory. The SDK test worker owns behavioral validation separately.

## Finding resolved during review

Initial factory allocated HeldCurrentBridge and its captured trigger delegate after FiniteWalkAuthority had claimed state/world. An allocation failure there could consume the world seed while leaving the held root unbound. This was reported immediately to parent and author. The frozen revision prepares the bridge before exclusive claims and uses a private held-aware constructor. Under the shared queue gate and world claim gate, it validates held unclaimed state and exact FIFO before state/world ownership assignment. The final attachment repeats already-proved checks without allocations or external callbacks. The identified allocation window is closed.

A tentative repeated-Dispose concern was withdrawn after checking the correct baseline: baseline unbound Dispose already called RequireLive and threw after disposal. That behavior is preserved; the new owner DisposeHeldRoot is intentionally idempotent.

## Ownership and canonical current state

- BindHeldRoot uses the held root's actual existing FIFO. WalkState owns a defensive dictionary copy and one Data record; the bridge projects current root fields directly from that Data.
- Identity is compared to the actual held +08 value; index is compared to actual +0c; typed owner+118 must reference the held root. The supplied pool/membership evidence remains an explicit host observation, not a reconstructed registry or admission producer.
- Default binding compares all projected scalar bytes including knownness/reference tags against held current facts before claims. Explicit nonblank HeldCurrentObservationImport is visibly NEW replacement of scalar observations. Neither path replaces actual index, source identity, actual FIFO, source frame stamp, or EF8 timer stamp/period/pointers.
- Attribute projection and admission now stop at the evidenced 0x7cc-byte scalar reset span. The four-byte gap before tree+7d0 is left to existing held storage and is not inferred as an attribute.
- Queue source-knownness metadata starts unknown, becomes known on complete six-word store, and survives pop/clear. The bridge reads physical retained words with that metadata. Pop's kind-zero mutation and retained operands are therefore current, while untouched CLR zero slots remain source-unknown. Count/head come from actual current cursors.
- Scalar/range reads and authority operations serialize using the exact same queue gate. Unprojected timer/stamp/reference state remains in original held storage. Historical constructor snapshots remain historical.
- Public held identity/index/heartbeat/dispose mutation aliases reject once claimed. Bound public PrepareAtCommandBoundary, Apply, and ContinueAndApplyAtCommandBoundary reject rather than accept caller-manufactured boundary evidence.
- Terminal invalidation clears pending work and prevents subsequent prefix/enqueue mutation. Owned disposal serializes and invalidates the registration. Snapshots are diagnostic managed observations, not authority to resume disposed gameplay.

## Reached-boundary capability

ReachedCommandBoundary is internal to trusted owner assemblies and never returned through public API. It carries owner, exact held object, invocation object, exact WalkState, exact AcceptedCoreFrame object, and source32 frame. The emitter checks the full identity tuple immediately; dispatch consumes once under the state gate and checks owner/state/frame identity. Only the consumed reached route may enter ContinueCore without ordinary boundary evidence. No synthetic CommandBoundaryEvidence is produced.

## Exact source order verified

Compared heartbeat.asm, ai-timer.asm, attributes.asm, flags138.asm, and global-frame.asm to the candidate. The evidence JSON raw bytes match each selected binary slice and its declared SHA256.

- Entry +18e8 equality return precedes kind/index. Changed frame writes stamp at5aa0ce before kind/index/unknown outcomes. Same-frame calls after a partial unsupported visit cannot replay the prefix.
- Positive-index continuation remains in the same invocation. flags1448&200 returns; flags10000000/action5 returns; the other special branch stops at unresolved installer5aa907.
- Counter18b0 is read5aa95b and written low32 wrapping5aa968 before signed HP A2 read5aa980. Dead path stops at5aa992 with justified prior mutations retained.
- flags138 bit2 genuinely skips timer. Otherwise unsigned wrapped sourceFrame-ef8 is compared strictly greater than f14, matching seta at58b3c0.
- Not-due timer does not read pointers or stamp. Due fa0 null short-circuits fb0, then writes real ef8 at58b432. Both nonnull stop before unresolved virtual call58b41b without timer-store success.
- Accepted long frame is checked in1..uint.MaxValue before source mutation. There is no silent truncation, independent dedup stamp, monotonic-frame substitute, catch-up loop, or blanket modulo-frame filter.

## Dispatch, callback and scope

Reached route does not check the old callback pair before dispatch. Existing finite readiness restrictions still apply when a queue head is present. This permits a supported stop command to replace an unsupported old pair before callback selection. Empty FIFO still proceeds to callback selection. Null first callback word requires neither adjustment nor action reads. Nonnull unsupported/virtual/adjusted pairs remain explicitly unsupported.

The dispatcher is entered once and consumes at most one head. The selected post-dispatch action executes once; stop during walk does not recursively invoke newly installed idle. Successful finite movement application closes the selected action, then returns TailPending5aaada, with FullHeartbeatCompleted always false. Unsupported callback/step/dispatch results do not become tail success. Idle counter>180 remains an explicit separate unsupported boundary.

Full heartbeat maintenance, player admission, source producer recovery, live pool/region registration monitoring, upstream sampling, expiry/removal, idle-regeneration integration, and mobile/elapsed-time scheduling are outside this artifact. The host must invalidate before real registration removal. The candidate does not claim these dependencies are implemented.

## Remaining validation required elsewhere

Independent SDK/build/regression tests must establish compilation and executable outcomes, including corrected source-known inactive queue retention, all public bound bypass rejections, claim failure/retry cases, frame-limit checks, source return/partial-prefix stamps, timer read sets, post-dispatch callback replacement, and TailPending labeling. This static PASS is tied only to the frozen hashes; subsequent source changes require re-review.
