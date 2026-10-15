# Ready to first movement: source and enabled Host timing

Read-only audit, 2026-10-15. No production changes, no SDK run. Local implementation snapshot is mobile-worldset-time24-next/source; this is not an assertion that a fresh complete main checkout was obtained. Relevant previous evidence is mobile-ready-subject-admission-candidate/FINAL_REPORT.md and mobile-input-lifecycle-study/REPORT.md. Those historical tests were read, not rerun.

## Original mobile source

jian2Code 28a9d045635b830e32b03ef55364de13c1c4f6d8:
- GameSessionHandler.HandlePlayerLoadMap (595): read hero/instance/Vec4; different instance requests scene load; same instance invokes BeforeLoadScene and LoadComplete callbacks; finally OnLoadMap stores hero, instance and load position.
- LoadComplete.SceneLoadFinished: clear Hero.IsLoading, then, if a scene model exists, finish setup and call GameSession.SendLoadMapFinish. The latter sends opcode45 with empty payload. Original45 has no map epoch or speed instance.
- HandlePlayerEnterMap (563): create MapState, set IsInWorld, assign Hero.Guid, call Hero.OnNewInstance, position camera and run map entry services. HandleCreateObject (964) reads GUID and invokes SpawnGameObject. Thus42 establishes entered identity and82 creates the object. The source consumers do not establish every original server producer prerequisite.
- Speed56 refreshes the installed speed before57; first47 uses the installed instance. Details remain in mobile-speed-instance-lifecycle-study and are not reimplemented here.

## Current enabled timing

Selection prepares canonical Player/runtime, connection lease and a subject without adding the subject to the sampler. This preserves the already-fixed unready-player heartbeat issue: old region activation can continue, but a newly selected/reconnected/loading Player is not visited before45.

45 enters the outer receive phase, under Host gate. It decodes empty payload, validates authority and selection, and returns on duplicate Ready. It validates the exact registered lease before subject admission, adds the subject, revalidates lease after the potential closing boundary, attaches receiver and region members, and commits Ready. Only then are42,82,56 queued. The precommit finally removes only additions owned by this invocation when Ready remains false. A valid closing peer at the revalidation boundary causes normal compensation rather than an invariant exception. See the historical admission suite's exact-current cancellation tests.

The client sends45 only from Loading with matching local ScopeEpoch, transitions to AwaitingEnter, and binds the send to its movement-scope cancellation token.42 requires the expected hero/instance;82 requires InMap and constructs the movement owner. First47 cannot be generated until speed installation and local57 enqueue. Host accepts movement only after its57 check. The client local epoch protects asynchronous load completion, not the empty wire45; no extra wire field is claimed.

A player CAN receive an idle heartbeat after45 and before57. This is intended: SpeedReady controls input admission, while ContinueMetric has no handshake-readiness prerequisite. No queued movement is admitted before57. Portal detection additionally requires Ready and SpeedReady and a changed canonical position. Thus this interval does not by itself produce a portal, enqueue a move or fail a source heartbeat.

## Failure domains

MobileReceivePhase awaits one packet per peer, snapshots selection identity, and refuses retired scopes before dispatch. Handler exceptions are stored in that peer's completion task and handled by the reader Run; they do not escape DrainMobileReceivePhase into Breathe. Protocol45 failure closes the peer. Pre-ready47/57 is a peer-local refusal/retirement; it does not set the global unpublished recovery latch.

ContinueMobileMetric does set global recovery when actual source heartbeat/storage fails. The reviewed45 and first-move ordering supplies its required canonical state and does not establish a normal new connection, reconnect, or map-loading path into that failure. No relaxation of malformed/stale input or global failure policy is justified.

Result: no new actionable enabled-path defect found. Keep the current admission/compensation/serialization boundaries. No UI change and no guessed native Ready implementation.
