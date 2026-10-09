# Default-disabled original-path client seam

Candidate integration targets main `7aded5c9493961b1cc912b6a679a4cbb02c1d46d`, including the verified audio slice. Its modified existing client files have exact unchanged preimages from `5579c35de3214b486d7ad7f64faa73b82f6991e5`, retaining the accepted `701b7f9f0847e859480b3f9d7034c1c442682c5a` movement/idle/run assets and the subsequent north-storage identity correction. The client and client tests are owned by this candidate. Shared protocol/Host files were published default-disabled at `0e62010d11656cf404a8ea524b7ae2064bb1cec3`; nothing here independently activates them. The already-published 90ac algorithm and oracle files remain byte-identical and are not part of this integration change list.

## Exact source and port boundary

Canonical client source: [jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8](https://github.com/balbalbal-tech/jian2Code/tree/28a9d045635b830e32b03ef55364de13c1c4f6d8).

- [AutoWay.cs 40–47](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/AutoWay.cs#L40-L47): find path, start local movement, then send. `PredictedPathAdapter.Click` keeps that order. It does not await acceptance.
- [PathMoveComponent.cs 413–418](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/PathMoveComponent.cs#L413-L418): overwrite the local path index with the incoming index before applying vector correction.
- [SmoothMoveComponent.cs](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SmoothMoveComponent.cs): the actual vector overload is ported in `SourcePathCorrection`. It distinguishes final segment, same side of the current corner (`dot > .9`), ahead of the next segment (`dot > -.1`), and retaining the corner. The ahead case increments the incoming index once. Thresholds and scalar computations use source float arithmetic. This replaces the earlier adapter's NEW total-polyline remaining-distance approximation.
- Source `.3–1s` / `.5–1.5` time-scale correction and stop convergence remain; the engine-independent stepper retains the Hero `.125s` moving-frame cap and frame ownership across route replacement. Rendering heading uses the last traversed segment, rather than the chord between frame endpoints.
- The source test oracle retains the pinned original method body and branches. Nine invalid decompiler `((Vector3)(ref x))` casts are mechanically normalized to `x` so it compiles. A test-only primitive/Unit shim supplies vector operations, owner position and speed. This is an algorithmic oracle, not a Unity runtime equivalence test.

## NEW reconstruction boundaries

The shared mesh planner, Q16 projection, 2600–2610 protocol, epochs, bounded pending queue, server authority model, and recovery policies are reconstruction. They are not original 47/48/49 wire packets or recovered GS code.

- Before using the source vector-selected corner, verify the segment is walkable. A corridor disagreement resets to the validated authoritative cursor; it never interpolates an unverified chord through a wall.
- Accepted route arrays are copied on entry to the adapter, preventing later mutation of the caller's array from changing its route.
- `PathMovementClientSession` has explicit Disabled/Negotiating/Active/NeedsAuthority phase and None/Legacy/FreshAuthority/ConnectionRequired recovery disposition. Neither a missing binding nor server sequence zero is used to guess a server decline.
- A real cursor refresh grants at most 500ms of continued prediction. Heartbeat acknowledgements keep a five-second connection lease alive and cannot extend predicted travel. Retargeting during an authority gap cannot renew this allowance. Confirmed idle may start a new bounded intent under the existing session lease.
- A heartbeat is sent every second, correlated by request ID, bounded to eight retained IDs. Duplicate/foreign/old-epoch messages do not refresh the lease.
- All timeouts require fresh authoritative World/State and renegotiation, including an initially lost negotiation reply. Only an explicit initial decline/unsupported response, or the Host's saved `path_legacy_handoff` barrier, selects legacy directly.
- The explicit `path_authority_unpublished` persistence barrier freezes the current pose, clears known authority and requires a new connection/Host recovery boundary. Neither a subsequent legacy World read nor a view invalidation can unlock it. BusinessMain also latches the failure against the actual GameConnection object, surviving character retirement and authentication/UI counter changes. Only a replacement physical connection can release that connection fence; normal authentication still requires new saved authority before predicting.
- Disconnect, character/session lifecycle retirement, death, unsaved authority and reset retire prediction. Generic action failures are matched to the current request and cannot invent a position or resurrect an older route.
- Source turn-time consumption, keepDistance, off-mesh/attachment/ride/special motion, original MoveProver segment reporting and dynamic speed/opcode56 production mapping remain outside this seam. The server's reconstructed speed is used; no original prototype or Run playback multiplier is guessed.

## Godot ownership and default-off gate

`BusinessMain.PathMovementEnabledForQa` is an internal property with the normal false default. No shipped scene, environment variable, command-line option or startup profile sets it. The optional probe explicitly constructs its own enabled session. End-to-end feature activation is a separate acceptance gate.

When explicitly opted in, input routes through the adapter, strict encoded packets use the production `GameConnection` send lock, and exactly one motion owner drives `ActorView`. Legacy authority snapshots continue updating gameplay/UI state but cannot simultaneously move a predicted actor. `AdventureView` maps source positions through its existing ground sampler; its existing priority-100 camera follows the current actor transform. Detaching restores the already accepted snapshot controller. A newer reset cursor is held across delayed/stale legacy snapshots; a fatal publication barrier freezes the current pose until a new connection. Existing locomotion assets, loop data and playback rates are unchanged.

NPC auto-approach completion still keys legacy movement sequence ownership. It has not been ported to the new path input/service-sequence split; therefore the QA mode must not be advertised as complete ordinary gameplay or enabled by default. Ordinary direct ground path input, pose ownership and lifecycle handling are the intended current seam.

## Validation

The portable suite source-links the actual client implementation:

    dotnet run --project tests/PathMovementClient/PathMovementClient.Tests.csproj

It compares all four vector branches and thousands of seeded geometries with the normalized pinned-source oracle, then covers local-before-send, per-frame ownership, original cap/stop formulas, route-array copying, default-off behavior, explicit negotiation, withheld/repeated updates, heartbeat-only gaps, lease expiry, reset/reconnect, first-intent reply loss, and explicit old-server fallback.

`client/QA/PathMovementTcpProbe.tscn` is an explicit headless engine/TCP probe, with `PATH_TCP_PORT` and `PATH_TCP_OUTPUT`. It requires the separate Host QA opt-in. Its executed coverage includes loss of the first Negotiated reply followed by fresh authority and a new epoch, delayed acceptance, no authority writes from local prediction, heartbeat-only freezes, cursor recovery, Stop/late Accepted, source locomotion continuity, same-frame camera transform, and explicitly labeled client-only lifecycle/reset/fatal injection. The fatal test uses actual connection objects while injecting controller state; it does not claim a full production UI logout/relogin interaction. A headless engine run does not establish rendered visual acceptance, every gameplay action, or full original-client parity.

See [VALIDATION.md](VALIDATION.md) and the byte-for-byte raw evidence in `evidence/`. The default-off gate remains closed despite this bounded acceptance.
