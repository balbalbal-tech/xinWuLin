# Versioned combined-task reconnection design

Status: explicit schema18 minimum implementation validated at Store/Core level, based on the agreed integration0b89a272ab23b0a215cc7b11b43c0f528a933fa3. It does not enable Host/UI routing. Profile NEW-all31-multipart-reviewed-guides-rebind-fresh-v2 is independent of the disabled GS17 profile. The first slice keeps equipment strictly empty and disables equipment actions.

## Current failure and compatibility boundary

Schema16 can cold-open and verify its full history but cannot attach an existing reviewed partition: AttachReviewedGuide1267 requires Revision0. Its session has no restoration entry. A new MapJournal requires a strictly greater connection generation, epoch and pose revision. The Core and transaction validators correctly refuse to silently adopt a new connection.

The existing immutable manifest explicitly binds QuestVersion1. CombinedPartitionShape limits business transactions to10 and equates partition revision with their count. ValidateCombinedTransaction selects phases from the business revision. Submit outcome accessors read transaction indexes3,6,9. Inserting the old independent RootResume record would shift all those meanings. Replacing old transaction worlds would invalidate hashes, visits and reward receipts.

Therefore do not modify existing schema16 roots, auto-upgrade their manifest, loosen its shape validator, or treat successful cold reading as runtime authority. No recovery should import old pending capabilities or replay an uncertain task command.

## Proposed explicit fresh-only version boundary

The equipment lane agreed on schema18, whose immutable manifest pins a version2 reviewed namespace and a separate owner-binding policy. Keep all old14/15/16/17 entry points, manifests and rejection boundaries unchanged. New roots start in the new format; any future migration is a separate project, not implicit Open behavior.

Version2 separates:

- BusinessTransactions: the original10 ordered Genesis/Accept/Visit/Submit records. Business revision remains0–9. Reward indexes3/6/9 and receipt identity algorithms remain unchanged.
- OwnerBindings: a bounded append-only list of versioned zero-reward rebind records. Each record binds the exact previous root hash/revision, exact recovered business tip hash, deployment/policy identity, previous acknowledged owner world, new authenticated MapJournal world and a binding receipt hash.
- PartitionRevision remains the original business transaction count. StoreRevision counts every root publication, including bindings. Binding count is independent; neither can masquerade as a business transaction.

Bounds must be explicit in the manifest and tested before registration. No recycled binding indexes or deletion of historical receipts. A completed chain may be read after rebind but cannot earn again.

## Authority and atomicity

1. Open validates the complete immutable root history, not a caller-provided recovered aggregate.
2. Bind a new authenticated lease and enter the real MapJournal. Require exact current root, character, connection generation, epoch, pose, life, source deployment and immutable role identity. Require monotonic actual ledger level, never caller-supplied eligibility.
3. Prepare a versioned rebind capability bound to that root and actual recovered business tip. Give it a short monotonic deadline and single-use identity. A task/equipment/map/root change invalidates it.
4. Confirm rechecks current authority and all pins; append exactly one OwnerBinding in the same root CAS. Preserve BusinessTransactions, equipment ownership/receipts, ordinary quest state, XP/spend, level receipts and position. No task action or reward occurs in this commit.
5. Only after durable acknowledgement create the resumed Core with the verified business state and the acknowledged binding. Its current-owner comparison uses the new binding; original business before-hash remains unchanged. The adapter must not fabricate a projected business transaction or substitute acknowledgement hashes.
6. Every subsequent business transaction links to the latest applicable binding and the exact previous shared root. History replay validates both ordered streams against real root history. No synthetic prior completion or position is accepted.

The Core needs a separate, explicitly versioned root-bound resume constructor/interface; the old RestoreGuide1267 and mixed-deployment recovery policies remain untouched. Returning a runtime Core before the binding commit is acknowledged is forbidden.

## Failure/replay behavior

Before publication failure: leave the exact root unchanged, retire the capability, permit fresh preparation. Unknown publication: fault the old owner, cold-open and find the exact binding receipt before any new attempt; never guess success or reuse the old capability. A repeated binding operation ID returns a source-matched durable outcome or conflicts; it cannot append another receipt. Equipment and task actions retain the same shared root CAS.

## Minimum executable validation before release

Use a newly created profile, actual1207 XP/manual upgrades and real native movement; do not edit fixture state into eligibility.

- Cold-open Active1267, real new map owner, bind, original landmark visit, original NPC submit650, cold-open exact receipt.
- Cold-open Ready1267, bind, submit once; after another reconnect the same instance cannot pay again.
- Rebind between1267/1268 and1268/1269 preserves all completed prerequisite and equipment receipts.
- Equipment claim/move between rebind Prepare/Confirm rejects the stale capability; fresh preparation works.
- Wrong character/owner/deployment, old generation, false pose, stale root, foreign capability, expiry and changed business tip reject without a write.
- Inject before/after durable publication faults, resolve by cold history, reject rehashed binding/receipt and historical-root substitutions.
- Old profile suites remain byte-compatible. Verify that old16 Open still rejects the new format and no default Host/UI route has widened.

This slice is a Store/Core recovery path, not a player-facing reconnection route. Executable validation and remaining fault/Active-chain tests are tracked separately; Host/transport wiring is still required.
