# Experimental same-lifetime network portal wiring

## Default and explicit enablement

Default is OFF. New MobileBootstrapOptions.EnableBoundedPortalLifetimeTransfer defaults false. Only GodotTwoPlayerCrossMapAdmission and GodotEquipmentCrossMapAdmission can enable it; the existing network-only validation still excludes gameplay modules and owner-HP fixtures. The original Host batch supplied code-level enablement only. The subsequent host-bounded-portal-cli note documents the explicit equipment-crossmap-only CLI/script switch; existing launchers still default to disabled.

For a local code-level test/Host construction, use the existing equipment-crossmap options and set:

new MobileBootstrapOptions(projection, Audience: MobileBootstrapAudience.GodotEquipmentCrossMapAdmission, MobileNavigationPath: westNavigation, EnableBoundedPortalLifetimeTransfer: true)

Supply the normal source projection, map25 navigation, map8 navigation and maps package required by that profile. Tests/MobileBoundedPortal is the executable example. This is not a claim that setting the option enables original gameplay transfer. The Host emits an EXPERIMENTAL log naming native immediate13/map events as deferred.

## Actual Host wiring

When enabled, Host owns one bounded shared Player/avatar-NPC pool. Capacity follows the existing mode's player limit (two in these admitted profiles), and both map registries come from that owner with the same root capacity. Registries and then the shared pool are disposed at shutdown and task-configuration constructor cleanup. Default-off registry construction is unchanged.

The existing movement publication order is retained: actual motion save/publication completes before ObserveMobilePortalArrival and the pending portal tail runs only after sampler Visit returns. No events/outbox were moved into the transfer adapter.

Portal preparation reserves the target and validates same-character/current-state transfer without creating another P/NPC or revoking source authority. The durable Fence checks both existing Host identity/connection/membership and the exact bounded transfer plan. After durable replacement succeeds, Host revokes old publication, removes old Player membership/sampler subject/receiver and retires the exact connection, but does NOT call Registry.Retire on the preserved source. Registry Commit swaps ownership under its gates and returns the unpublished target handle. Existing BeginMobileSelection installs a new connection/task-read capability and publishes; Ready later adds the target subject/actual receiver membership. Old client inventory/presentation scopes retire normally while stored item identities remain.

This preserves actual P data/byte allocation/children, opaque Player address/global slot, NPC/root/FIFO identity and avatar pool slot. The small scope-specific Player wrapper changes intentionally, revoking old task/connection access. This is not copying selected fields into a new P.

## Supported domain and deferred original business

Registry/authority currently require an actual known idle action, empty FIFO/ledger, no active NEW route, and no unresolved current command. A completed current metadata record is accepted only through the real typed completion marker. The Host does not set action0 or clear a route/FIFO to make a transfer pass.

ObserveMobilePortalArrival still triggers whenever movement enters the portal radius. If the actor is still moving, bounded preparation rejects before durable replacement and leaves the source scope/commands usable. A route ending at the portal can retry on its naturally completed final frame. A route merely crossing the radius and ending elsewhere may leave without transferring; arbitrary moving/action transfer is NOT supported. Tests use actual network walk requests and natural completion, never direct state edits.

Native4E1E32, immediate13 companion/action business, PC29's unresolved tail, native region lists and leave/enter-map gameplay events remain deferred. This bounded network-only relocation does not invoke successful empty callbacks or claim those original effects ran. It does not enable the full Player checker.

## Failure ownership

Definite pre-replace refusal aborts the reservation and keeps the old published scope/connection/FIFO live. After durable replacement, failure is not rolled back: Host latches cold-reload recovery and closes all peers. If old scope was detached but Commit did not transfer ownership, its still-live source handle is terminally retired. If Commit returned an unpublished target and Begin fails, the caller owns its cleanup: Begin only unbinds its attempted connection, and caller retires the target once. If a partial new scope was assigned, cleanup uses normal scope retirement instead of independently retiring its handle twice. Reservation disposal is idempotent and cleanup errors are recorded without masking the mandatory recovery latch.

A default-null, internal-only BeforeBoundedPortalCommitForTest seam injects failure after durable save and old-scope revocation. Existing BeforeMobilePlayerPublishForTest injects failure after Commit during target Begin. Neither is a gameplay callback or a production authorization surface. The Registry must preallocate and prevalidate before ownership mutation; final dependency hashes accompany this batch so an older successful build cannot attest later Registry edits.

## Validation

Final combined build and fault-run results are recorded alongside this candidate. The actual TCP test uses two clients, real equipment operations, natural portal movement and both players'25→8→25 roundtrips. It inspects real identities (test-only reflection reads private data/child references, never mutates them), old-handle rejection, saved item identities, two distinct global slots, and two current connection leases. The failure modes verify an already-durable target, cold-reload latch, terminal source/target handle cleanup and disposal of the affected actual NPC.

Final verification after rebasing onto published close diagnostics: driver93027 naturally exited0. Debug build0 warnings/0 errors. Actual roundtrip341 checks, before-commit fault30 checks and before-publish fault38 checks all exited0. The repeated moving-source checks are per observed source frame, so their count is run-dependent. Final core production bytes matched every one of the13 production entries in player-bounded-transfer manifest SHA256 a750d4a04602bce60a532376176f694eadcf079eaddf6f629b1c91415a495a48. FINAL_BUILD_INPUTS.json was verified unchanged after all three runs. The earlier71-check run used a prior dependency snapshot and is not used to attest this final batch.

Published diagnostics are preserved by a conflict-free three-way merge of BusinessServer.cs and BusinessServer.MobileBootstrap.cs onto the writer-provided official preimages. The existing published MobileMetric.cs, MobileReceivePhase.cs and MobilePeerDiagnostics.cs are included as build dependencies only. Rebased roundtrip and both durable-fault runs passed with actual peer-close diagnostic output. The prior driver37945 evidence belongs to the superseded pre-diagnostics snapshot.
