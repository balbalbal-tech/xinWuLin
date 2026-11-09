# Explicit queued owner Restore

## Scope and authority

Adds `RestoreBoundAsync(expected, stop)` to the existing single queued receiver. It requires the exact current ReadySnapshot and consumes any local page/ACK capability before sending. It accepts Restored only at root revision +1 with a changed hash, rejects wrong action/identity, and retires on OutcomeUnknown without retry. No exchange adapter, automatic UI, default Main integration, or second reader is added. This is not automatic recovery of unknown Accept.

Production server code is unchanged. `NewRebindGuideContactService.Restore` requires its current map authority, exact root CAS and not-yet-attached service. `CombinedGuideOwnerRebind.Prepare/ConfirmReviewedGuideRebind` requires existing business Genesis, a live current map owner and matching world, a single-use ticket and ten-second expiry; it appends one persistent OwnerBinding with a maximum of 64. Root changes, while reviewed business transactions and rewards are preserved. Restore is a durable write, not a readonly operation.

## Actual test boundary

The fixture creates only isolated synthetic credentials, certificate and stores. Existing real task1207/level3/NPC movement/Begin/ACK/Accept code establishes Active1267. It then explicitly disposes old service, map session, gameplay and directory, calls production Directory.Open on the same persisted directory, authenticates over real TLS, selects the real listing row, and joins through the sole queued receiver. No fabricated exchange substitutes for server Restore.

Normal asserts renewed map epoch/connection and rejection of the retired map authority; copied/old snapshots and concurrent Restore fail; actual Restore appends exactly one binding/root commit; position/life/business transactions/experience/equipment remain unchanged; Inspect reports Active; a second explicit Restore reaches the server and is rejected without another commit.

Unknown performs the same real durable Restore, then a negative-only TLS wrapper substitutes OutcomeUnknown for its actual Restored reply. The client retires and refuses retry, while the committed binding remains. This does not test general idempotent recovery or 64-binding exhaustion. Test-only certificate pinning is confined to this isolated protocol fixture and does not change production trust. The resource-stopped native scene is neither compiled nor rerun.

## Preserved iterations

The initial normal35 and normal-r2 38 results cover re-selection with the same directory instance, not Directory.Open. The first real cold-normal iteration completed39 checks but exited134 during fixture teardown: the old scoped gameplay was disposed again after its directory had closed. The corrected fixture makes that old gameplay explicit-lifetime and disposes it once; production directory behavior was not changed. All earlier logs, manifests and stage source snapshots remain.

Final genuine Directory.Open normal-r2: **39 checks**, exit0,36.91s, group771872KiB/process583440KiB. Final cold-unknown: **37 checks**, exit0,31.60s, group742332KiB/process574688KiB. Counts include repeated real setup, not76 distinct features. All66 actual Compile input hashes match before/after, and final fixture inputs are pinned in manifest.json. Five retained fresh roots total about2.57MB; retained logs/snapshots and fixture remain within the4MiB incremental allocation. Original 120s/1024MiB group/768MiB process guard and shared runtime.lock remain unchanged; startup threshold stays2.25GiB. No runtime certificate, credential file, store or binary is published.
