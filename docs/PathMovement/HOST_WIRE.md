# Negotiated path Host integration candidate

Base: xinWuLin 843de3480d680d6bb43dc695ebf826ef19538777 (5579 plus east-storage21; no overlapping path changes). The north-storage BusinessServer.Adventure.cs preimage is 6200ee6e2ff889a8cc07ec8093e5d3aaf59bada4a3aaefb2c04050463bfac450; the movement service preimage is 885a85be03938cb962be0d4c5ebe3c3fabf0011ada0cd0167bd48910fdec3747. Changes preserve north-storage additions. No client code is owned by this patch.

Status: isolated candidate. Default `BusinessServerOptions.AdventurePathEnabled=false`. Explicit local QA launcher option `--enable-path-movement-qa` enables capability negotiation only when adventure navigation is configured. Existing startup profiles are unchanged. End-to-end Godot acceptance remains separate.

## Reused Host entry

Both legacy 2011/2012 and negotiated 2602/2605 call ExecuteAdventureMovement and PublishAdventureMovementEffects. The shared entry preserves, in original order:

- PrepareMoveCode with owned whole-skill hold preflight;
- StageHostWholeLifecycle(Movement) before authoritative Move;
- original canonical AdventureMovementService.Move/Stop;
- accepted movement InterruptWhole and InvalidateStarterSessions;
- reply before story/training/hunting, ordinary growth and world publications.

The same existing top-level crafting/growth/checkpoint/recovery gates continue to protect movement. Whole-proposal movement has the same early entry for both families. Heartbeat/negotiation are control messages: they cannot advance coordinates, and still validate authenticated selected ownership and canonical session state. Every handler/registry/snapshot operation is under the existing gameplay gate.

## Message interface (all NEW)

2600–2607 retain the R2 contract and two-plane fence. These messages map original client semantics; they are not recovered original 47/48/49/56 wire packets. The additional integers 2608–2610 were checked across the complete baseline C# tree with no matches before allocation.

- 2608 PathReset: common version/requestId/binding; ServerSequence (positive), CancelThroughInputSequence (nonnegative), Code, required nullable PathAuthorityCursor Cursor. It retires the matching capability and requires a fresh authority/negotiation boundary. Null or Saved=false cursor does not permit movement.
- 2609 PathHeartbeat: common envelope; LastAcknowledgedServerSequence and LastInputSequence. It is client-to-server only; it supplies neither position nor elapsed movement credit.
- 2610 PathHeartbeatAck: common envelope; ServerSequence, LastInputSequence and LeaseMilliseconds (5000). Server-to-client only. It confirms connection/lease state, never authorizes extending predictive movement without authority cursors.

Every successful negotiation mints a fresh Binding.WorldEpoch (logical negotiated world/capability epoch). Reset from an earlier negotiation therefore cannot retire a newer session even while canonical movement Session remains unchanged. New negotiation deliberately stops and retires an existing path capability before rekeying; it cannot inherit its route.

## NEW lease policy

Heartbeat target interval is 1000ms, server hard expiry is 5000ms since the last valid command/heartbeat. These are explicit temporary reconstruction policies, not original GS timing. Deadline is checked at command Context as well as the real LifecycleLoop sweep, so a late heartbeat cannot revive an already expired capability before the scheduler obtains the gate. Replaying an identical request ID uses the existing Host cached reply and does not refresh the lease.

On timeout/authority invalidation the shared Host Stop cancels the canonical route. Dirty persistence remains dirty and Reset.Cursor.Saved remains false. No new capability is granted while AllBusinessSaved is false. Failed checkpoint recovery still uses the existing service exact-prefix persistence policy. If a legacy sequence exhausts the ordinary Stop sequence space, a trusted RevokeOwnedRoute lifecycle operation only halts the existing service queue; it does not modify position or claim a successful save.

The client separately bounds prediction when no fresh authority cursor arrives. A heartbeat ack must not extend that movement-prediction window. Client implementation and final timing are reviewed in the client candidate.

## Legacy handoff and stale traffic

An authenticated legacy Move/Stop processed while path capability exists is an explicit handoff. After the shared command completes, ReleaseToLegacy publishes old-epoch Reset with code path_legacy_handoff and retires only protocol metadata. It does not call Stop again and cannot cancel the newly accepted legacy route. Such a Reset cursor may correctly say Moving=true: the capability retired, not the canonical route. Later sweeps cannot resurrect the removed lease.

Old binding heartbeat/intent and request-ID conflicts are rejected as existing ActionResult responses without resetting a newer capability. Ordinary same-capability command denial sends a reset barrier rather than silently leaving prediction active. Disabled negotiation is a codec-valid PathNegotiated with Enabled=false, SelectedMode=legacy, Code=path_unavailable. An older Host's unknown-opcode response is operation_unavailable_in_business_profile for the correlated 2600 request.

## Authority and persistence

Only StoredAdventurePlayer.Position in the existing movement service is authoritative. Intent contains destination only. Approved geometry comes from that service's independently planned queue; snapshots are immutable copies. Registry holds route metadata, sequence, owner and epoch, not another player position. Alive/AuthorityMatches expose existing canonical session guards even while idle. Death, generation/session changes, teleport/revision divergence and disconnect invalidate. No original GS binary is run.

## Validation / explicit boundaries

PathLease tests strict codec/fence, hard deadline, old-epoch replay, active re-negotiation, dead/idle invalidation, malformed reset request ID and sequence exhaustion. AdventurePathHost uses actual authenticated registration/creation, real loopback framing, actual Host background timer, actual BusinessStore replacement failures, and legacy compatibility. Existing AdventureHost and movement suites are regression targets.

Normal earned whole-skill/story side effects require their existing earned fixtures for direct new-protocol proof. Isolated whole-QA fixtures do not execute the ordinary owner's ObserveStoppedRevision branch and must not be silently treated as ordinary-player evidence. Shared-entry extraction preserves those branches; a legacy whole-skill regression alone is not a claim of new-protocol earned-flow coverage.

No claim is made here that original turn-time/offmesh/keepDist/MoveProver/animation playback is complete. Those remain client migration work. No default capability is enabled by these tests alone.


## Fatal unpublished-state gate

PathAuthorityFaulted explicitly covers WholeTransitionUnpublished, SecondLessonUnpublished, the Store unpublished-state callback, and known skill/growth/crafting/story/storage/combat fault flags. Path dispatch checks this before replaying cached responses. All path publications also check it. A fatal barrier clears only transient route/capability data and carries Cursor=null; it never publishes a stale movement/world snapshot. New negotiation and cached heartbeat/accepted replies remain denied until real recovery.

This is a path-specific safety gate. It does not claim to repair the baseline's incomplete global legacy read/write gate. A separate Host-wide recovery barrier must preserve safe disconnect/Ping/recovery-required responses while blocking actor snapshots, mutation, cached replay and scheduler publications. Ordinary retryable IsSaved=false is distinct from fatal durable-but-unpublished state; only the latter needs cold-reload recovery.


## Final validation on 843 base

- PathLease: 28 assertions PASS, including route-array ownership, hard expiry before sweep, epoch replay, sequence exhaustion and codec direction.
- AdventurePathHost: 40 assertions PASS over real authenticated Host TCP/background scheduler and actual store replacement. Includes default-off legacy movement, explicit legacy handoff, idle lease, heartbeat cache replay, dirty-save exact-prefix recovery, a real durable-but-unpublished replacement before cached heartbeat replay, and a second real replacement fault injected after command execution but before reply/publication. Both fatal cases emit no authority cursor and no post-fault path authority; the within-command case emits no old World.
- Existing AdventureHost suite, unchanged source from the pinned repository: 10 scenarios / 725 assertions PASS on the final post-gate DLL. Includes real TCP and fresh OS process reopen.
- Final build: zero warnings/errors with default analyzers. BuildInParallel=false was needed to avoid the environment's parallel restore/MSBuild silent failure; no analyzers or source checks were disabled.

AfterPathCommandForTest is an internal, default-null fault injection seam. It tests a real store failure at the command-to-publication boundary, not a synthetic packet. It does not replace the outstanding ordinary-earned whole-skill/story end-to-end acceptance. The latter remains a production-enablement blocker, along with final client/Godot integration. The global legacy unpublished-state gate is a separately owned repair.

The old AdventureHost dependency tests/WantedCombatHost/FixtureData.cs was absent from the reconstructed scratch tree and was restored unchanged from pinned 5579 git blob 03048a603ae19959addadc14581b4c096dd493d4. It is baseline test input, not part of this patch. Existing tests explicitly isolate their imported compatibility fixture from normally registered/created players.
