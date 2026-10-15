# Login / map-ready send ownership audit

Read-only audit, 2026-10-15. No new packet, production edit, or SDK run.

## Fixed jian2Code source

Sources: `mobile82-flags-full-search/cache/{GameSession.cs,GameSessionHandler.cs,LoadComplete.cs}`.

* GameSession 315–410: hello1, login22, character-list31, character-select33, empty map-ready45. OnConnected 1960–2000 enables MoveProver and starts connection probing/hello/login coroutine. WaitMmorpgLogin 2010 waits for actual DB completion before22.
* GameSessionHandler447–479: successful23 either selects remembered character or requests list. 526–540: successful34 initializes GameState; errors display without constructing successful state.
* Handler563–610:42 establishes Hero identity/in-world;43 clears in-world and Hero motion/buffs;44 invokes scene load or same-instance scene completion. LoadComplete36 sends45 after scene completion. These functions establish consumer dependencies, not a complete native server emission trace.
* Handler350–372:4/5/6 mutate connection time services, not map objects. No new evidence closes GS startup semantics for5; see `server-system-time-source-study/NOTE.md`.

## Current implemented hybrid protocol

Audited frozen equipment-crossmap paired compile tree (production crossmap12, core equipment21), `mobile-equipment-crossmap-next/compile-tree/server-business/Online`:

* BusinessServer.cs Authenticate/Resume sends correlated JSON AuthResult. Select binds account-owned character, exact selection/ticket authority, then BeginMobileSelection; successful JSON Result precedes44. Failed preparation retires selection before a negative result. Original22/23/33/34 and DB bootstrap are not silently mixed into this explicit hybrid control protocol.
* MobileBootstrap.cs301–380: native3 can receive connection-only4 before authentication or map. Empty45 requires current identity/selection; duplicate45 on already Ready scope returns without republishing. First45 couples subject, receiver and Player-list admission before42, own82,56, then remote discovery. NPC discovery uses its existing qualified source sample.
* MobileTwoPlayers.cs25–65: observer creation requires current Ready exact recipient lease and same instance. A waiting target cannot receive remote creation through this path. Own42/82 are enqueued before its remote82.
* MobilePortalTravel.cs79–100: snapshot old43 payload, persist target, revoke old selection publication, retire old scope, bind new scope, finish durable publication, authorize new selection, then enqueue43 followed by44. Both transition packets deliberately use new publication authority while43 identifies the old instance.
* BusinessServer.cs Peer.Enqueue/WriteLoop:42/43/44/82/83 and movement/equipment are actor-bound to captured selection stamp and exact ticket. Revocation and write-start share `_sendGate`; obsolete queued frames are discarded, already-started bytes precede new writes on the single FIFO writer. Native4 and explicit JSON control replies are connection-only.
* SendMobile does not enter JSON replay capture. Cached selection Result cannot replay an old44. Client correlates Result to pending request and Selecting phase; normal stale control replies do not rebuild a map scope.
* Same-character takeover retires old scope, issues session_replaced, and permits the new selection under existing ownership rules. Remote83 uses recipient authority rather than retired sender authority.

## Result / remaining boundary

No concrete new missing required initialization/confirmation packet or wrong connection/map ownership was found in these paths. Adding original hello/login/DB packets to the hybrid protocol is not justified by their existence in the original client.

Empty45 carries no identity or epoch. Serialized loading and duplicate-ready suppression cannot prove whether an old in-flight45 belongs to a newer transition. This remains an explicit pre-existing wire ambiguity, not a newly solved replay guarantee. No private epoch or speculative acknowledgement was added.
