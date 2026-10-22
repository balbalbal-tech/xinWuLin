# NEW bounded initial ordinary-NPC snapshot foundation

Status: dormant helper plus an unconnected Peer transport adapter. No source world, Ready entrypoint, accepted-frame callback, default live sampler, client capability, pool or gameplay profile is changed. This is not an original GS AOI implementation.

## Evidence and boundary

Baseline: commit `e8d341ad425a21e97d8ab11cf9e36d708cb5a01f`. The original implementation was inspected before designing this change:

- `BusinessServer.MobileBootstrap.cs`: ordinary 82 obtains its current body through `New_CanonicalCreatureState.TryBuildCreate`; the scope's known set is UID to exact creation reference. The existing `SendMobile` ignores `Enqueue`'s bool. This slice does not alter that existing path.
- `MobileOrdinaryMapEntry.cs`: entry/region/creation/root owner and instance are distinct from configuration descriptors. Replacement is exact-reference based.
- `MobilePracticeCreationRegistry.cs`: generation belongs to an exact creation identity; the separate world epoch prevents cross-session reuse.
- `BusinessServer.cs` and `BusinessServer.MobileSourceMovementBuffer.cs`: the real producer mutex is `_sendGate`; ordinary channel capacity is 64 queued frames and 1 MiB of retained bytes; the ordered lane accounts for held and in-flight frames too. 64 is a queue limit, not 64 world ticks.
- `Recovered_StableRegionSampling.cs`: one selected subject on odd cursor opportunities, with separate receiver membership and subject eligibility. Its cursor, source gates and receiver budget remain unchanged.

## Implemented contract

`MobileInitialNpcSnapshotQueue.cs` contains the production queue, identity checks, credit transaction and codec helper. `BusinessServer.MobileInitialSnapshot.cs` supplies only the dormant Peer transport method.

1. The input is a finite indexed list of already-established object references, not source spawn descriptors or a creation-attempt ledger. Failed source attempts are never topped up. A count is captured once, copied by bounded indexed reads, and capped by both the caller's population limit and a NEW 1800-reference safety ceiling. The latter is not a recovered native population limit.
2. Each reference carries the actual entry, root lifetime, creation reference, positive generation, region owner, complete object GUID and world instance. The queue scope carries the selection reference, selection epoch, world epoch and instance. Current reads compare every one of these and must report actual existence, live/dead state, visibility and known state.
3. At most 16 candidate examinations and at most 16 successful 82 admissions per peer per accepted-frame ID. Repeated frame IDs do no work; backwards IDs are refused. Invalid candidates also consume the bounded examination budget.
4. No body or packet bytes are retained in pending entries. A fresh body is built only after obtaining conservative credit for one maximum-size ordinary wire frame (65,535 bytes), while holding the same producer gate through revalidation, build, another revalidation, enqueue and known marking. All successful admissions are one opcode-82 frame. Per-drain wire bound is 1,048,560 bytes; the actual shared 64-frame/1-MiB queue can stop a batch sooner.
5. No credit leaves the reference pending without constructing bytes, marking known or closing the connection. Existing header/control/live/source-ordered traffic consumes the same credit. `Enqueue`'s actual bool is propagated; failure retires pending work. Known registration happens only after an accepted enqueue. The result describes queue admission, not a successful socket write or client display.
6. A known object discovered first by the live sampler is discarded from pending. A changed identity, vanished/dead/hidden object or changed scope cannot emit the old 82. `Forget(creation)` removes pending work before 83/Forget even if the old root still says Live; `Retire()` immediately clears pending on disconnect/selection teardown. A current-scope check also clears work at the next drain.
7. A post-admission callback exception retires the queue instead of replaying a possibly accepted prefix. Unexpected builder/codec exceptions fail closed and release the send-gate lock.
8. No per-object practice, registered roster, root skill, source script or gameplay capability is enabled. There is no second outbound payload queue.

## Deliberately not wired in this slice

There is no options flag, constructor call, Ready/frame hook or global queue registry. Therefore existing no-source and live-sampler behavior is unchanged. Future activation must be a separately reviewed change that:

- Captures only actual legal visible entries after the map/receiver scope is admitted, and obtains root/generation facts from the actual owners rather than synthesizing them from UID/template values.
- Supplies a fresh authoritative current-state read under the existing Host gate, including the actual receiver/source visibility contract. Map membership alone is not a visibility proof. The queue's exact identity validator cannot manufacture that missing authority.
- Passes the queue-provided revalidation callback to `Peer.TryAdmitInitialNpcSnapshot`; obtains the current body with `New_CanonicalCreatureState.TryBuildCreate`, calls `MobileInitialNpcSnapshotPayload.Encode`, and marks the actual existing scope known only in the success callback.
- Calls `Forget` before 83/Forget/removal, and `Retire` on every disconnect, replacement scope, map switch and recovery path. A current-scope check at a future drain is a publication guard, not a substitute for eager cleanup.
- Schedules the bounded drain once per real accepted frame without resetting or replacing the existing sampler cursor or inventing source receiver membership.
- Defines any separately required roster publication and accounts for all its extra frames/bytes; no sidecars are silently included in the 16-object budget here.
- Verifies real Host/socket ordering, disconnect/revoke behavior, two real clients, source-world admission and end-to-end visible latency before making performance claims.

Already-admitted bytes remain subject to the existing writer's exact ticket/selection/session gates and FIFO ordering. This helper does not add a per-NPC writer gate or claim it can recall bytes after write start. Later live updates/removal must remain after the admitted 82, never be reordered behind a freshly built stale initial packet.

## Focused acceptance

Run `dotnet run --project tests/MobileInitialNpcSnapshots/MobileInitialNpcSnapshots.csproj` in a normal repository toolchain. The supplied evidence runner uses a serial build and then executes the DLL because the first `dotnet run` attempt returned only a generic build failure.

The focused project compiles the actual production queue/admission/identity/payload file and uses actual `MobileWorldCodec`, `FrameCodec`, and `New_MovementSendOrder`. Only transport, current-state observations and body source facts are test fixtures. It does not compile `BusinessServer.MobileInitialSnapshot.cs`, construct real canonical NPC roots, execute original GS, run a socket or client, or validate terrain/source creation semantics. Full Host/Client compilation is verified separately from this focused project.

22 tests pass with zero build warnings/errors. Coverage includes 361 candidate attempts with 52 artificial failures producing 309 references, no backfill; 351 successes in 22 uncongested model opportunities; bounded examinations; same-frame deduplication; 64/65 frames; 1-MiB conservative credit boundary; source-ordered retained/in-flight credit; retry without close; failed enqueue; live-known precedence; every exact identity field; dead/replaced/reused UID; hidden/absent entries; 83/Forget; disconnect/map switch; stale generation/epoch after build; two independent peers; input copy/bounds; empty populations; invalid opcode/builder/post-admission exceptions; and a competing producer blocked between credit check and enqueue.

The ordinary body fixture encoded to 392 bytes. This measures that fixture's real codec output, not a canonical-root total with bootstrap or gameplay sidecars. 351/16 gives 22 successful opportunities in the uncongested model, not a measured client-loading time or a guarantee that 351 source attempts create 351 live NPCs.

## Preserved failures

- Attempt 01: `dotnet run` exited 1 and printed only "The build failed. Fix the build errors and run again." No underlying cause is inferred.
- Attempt 02: explicit serial build exited 1 with test-only CS0649 for `FakeWire.Closed`, enforced by warnings-as-errors. A real closed-transport test assigned and exercised the field; no warning suppression was added.
- Attempt 03: focused build and all 22 tests passed.
- Attempt 04: after making bounded indexed capture and queue-owned identity revalidation explicit, focused build and all 22 tests passed again.

This focused acceptance does not certify full integration, original GS execution or source-world activation.
