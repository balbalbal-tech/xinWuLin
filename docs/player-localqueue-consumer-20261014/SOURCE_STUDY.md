# Local Player data-event queue consumer 4e72c0

Bounded static source study; no GS execution, SDK, host changes or database-consumer recovery. Entry FDE4e72c0..4e765b. Source/PINS reference the original ELF. This is a distinct operation from previously recovered4cd16a save enqueue and4e7024 local migration.

## Result and implementation boundary

Top-level control flow and all four tags can be recovered with synchronous mandatory external providers. Existing IntrusiveLists supplies list operations. Empty-list return is legitimate only when the real persistent list is empty. Unknown stable tag loops forever in the source; a managed implementation should explicitly reject it as NEW unsupported input, never describe dropping/skipping it as original behavior. No timer/threshold policy should be invented.

## Entry and exact early-return rules

1.At4e72dc FirstAt4f23a8(P+5f70) captures current node N. This occurs BEFORE flags reads, including when list is empty.
2.At4e72f1 test P flags10. Only if absent,4e7306 tests40. If neither is set, skip directly to the N!=null loop test.
3.If either flag was set, read global DWORD+24 then P+5fc8. Compute low32 difference and compare signed<=29 at4e7340; this exits the entire function, even if N is null. This guard runs only once per function, not per node.
4.When signed difference>29 and captured N!=null: capture N+24 as diagnostic tag, freshly test40 then10, and log level4 at4e73bd using source string `[Data Event Timeout] Exchanging? %s, Quiting? %s, Next Event: %d`. Then continue processing the captured node. The timeout diagnostic is not a return or a drop. When N is null, no diagnostic.

Global+24 is deliberately called a raw counter here. Existing cadence/phase2 evidence establishes accepted-frame at+1c, not +24's source/unit. This bounded study did not close +24's writer/unit. Do not label29 as frames, seconds, a socket timeout or a new queue delay. Preserve signed32 wrapping subtraction literally.

## Per-tag source order

Dispatch reloads signed DWORD[N+24] at4e73cb. Common completion for every known tag: fresh First(localP+5f70), save new N, THEN freshly read global+24 and write P+5fc8, THEN test saved N and continue. The source does not save next before callbacks, snapshot all nodes, or re-check entry flags/time each iteration. Callback mutations are visible at the new First query. Outer Player later rechecks flag10 at4dc362; this consumer may set it while still processing further nodes.

### Tag2, save enqueue

4e73ff Unlink(N). Fresh P+0c index read4e7408.4e7418 calls4cd16a(global+28,index); ignore return.4e742a fresh First;4e743a reads global+24;4e7441 writes last counter. Source4cd16a re-resolves Player, uses that Player+5fa0 node, and appends global+130a38 only when not linked. **Dequeued N and resolved Player+5fa0 must not be assumed identical.** Success is queue insertion, not persistence completion.

### Tag0, removal preparation

4e7525 Unlink(N), fresh P+0c,4e753e calls4cbb50(global+28,index), then4e7550 fresh First and4e7567 last-counter write. Return value is ignored.

One-level4cbb50 inspection establishes PrepareRemovePlayer semantics by source diagnostics: `PrepareRemovePlayer PushToQuitQueue is error`, `... player Status is in QUITING`, `... player is not exist`. It resolves Player and requires flag40 absent. Successful4ccfcc queue operation is followed by4e3538(resolvedPlayer,0), then4dcea8(resolvedPlayer,0x40,1). Otherwise diagnostics. Keep4cbb50 or its unresolved4ccfcc/4e3538 calls mandatory; do not emulate a complete disconnect/DB flush. Its initial signed range branch is unusual: positive index jumps to lookup, nonpositive then compares>0x707 (impossible normally). Do not silently replace this with a claimed native1..1799 guard.

### Tags1 and3, distinct queue routing

Both first Unlink(N): sites4e7453/4e7579. Read fresh P+178 and resolve NPC via global+12a9e8/4bb42e; save the returned NPC identity. If null, skip queue operation and effects, but still do common First/timestamp completion.

For non-null NPC, read fresh P+0c then call:
- tag1 at4e7499:4cd056(global+28,index)
- tag3 at4e75bf:4cd0e0(global+28,index)

These small helpers independently resolve Player through4d4f3c, require non-null and !BothLinks(Player+5fa0), then append that resolved node to global+130ac0(tag1) or global+130af0(tag3); return1. Otherwise return0. They do not themselves perform a database operation. Preserve these global queue identities separately from save130a38 and localP+5f70.

Only if NPC was non-null AND helper returned nonzero:
1.5a9398(savedNPC,0x200,1), at4e74c3/4e75e9;
2.4dcea8(P,0x10,1), at4e74d9/4e75ff;
3.4e3538(P,1), at4e74ea/4e7610.
Then common First/timestamp step, even when queue helper returned0. Keep the saved NPC across helper callbacks; do not replace it with another lookup.4e3538 is1273bytes and5a9398 is298bytes; their wider behavior remains an explicit mandatory boundary in this one-level study.

### Other tags

Negative or>3 values branch to4e763f without changing N, unlinking, writing timestamp or refreshing First. Non-null stable N therefore returns to4e73c7 forever. The source has no break/default-error handler. A finite managed safety rejection must be named NEW and occur without pretending that node was consumed. Similarly repeated callback reinsertion may prevent termination; a managed budget is NEW, not a source cadence limit.

## Source lifecycle and reusable interfaces

Local listP+5f70 is constructed4d91a6->4b9cfa; independent nodeP+5fa0 follows4d91b8->4f3598. Previously studied4e7024 can move this node into local list. This consumer unlinks before handoff to global queues and never frees N in its own body. No universal node allocation/retirement or database-completion claim follows.

Fixed-main6f61c43b1740207e63e00a19f938916abeff7d65:
server/GS/IntrusiveLists/Recovered_IntrusiveLists.cs blob39e9caf6cb4a5c3cc66b251406b782ff3183e332 supplies:
- Recovered_KNode? Recovered_DualSentinelList.Recovered_FirstAt4f23a8()
- Recovered_KNode? Recovered_KNode.Recovered_NextAt4f230c()
- void Recovered_KNode.Recovered_UnlinkAt4f2344()
- int Recovered_KNode.Recovered_BothLinksAt4d47dc()
- void Recovered_DualSentinelList.Recovered_AppendAt4d4810(Recovered_KNode? candidate)

First delegates to head.Next; source Next returns next only when next and next.next are non-null, hiding the tail sentinel. Reuse its documented NEW reciprocal-ownership, sentinel and node-budget domain; do not invent raw malformed-topology equivalence. Generic nodes lack native+24 payload, so provider must attach exact stable node-to-event metadata. Fresh-only PlayerCohort5f00/5fa0 are construction evidence, not active queue consumers. Reuse prior4cd16a wrapper/binding for save insertion; do not duplicate it or confuse insertion with this loop.

## Mandatory providers and regression plan

Top-level requires stable P and local queue, node tag access, flags reads/setter, raw global24 sample and P5fc8 storage, Player/NPC pool resolution, three distinct global queues, diagnostic,4cbb50,5a9398 and4e3538. Missing reached providers must fail/stop with committed prefix. After unlink, an exception does not restore the node; timestamp is only reached after First. Keep source read/call order rather than prevalidating all optional providers as invented source reads.

Tests: empty list still reads entry flags; short-circuit flag10 skips40; signed wrap and29/30 guard; flagged overdue diagnostic then consumption; every tag exact sequence; null NPC skips helper/effects but updates timestamp; helper failure skips effects; callback mutates list before fresh First; callback sets flags but next node still processes; First failure leaves prior prefix and timestamp unchanged; enqueue failure does not mean rollback; unknown stable tag gets explicitly NEW unsupported rejection. Do not run source's infinite case in tests. These can validate a recovered isolated loop, not a complete Player/DB lifecycle or host-ready checker producer.
