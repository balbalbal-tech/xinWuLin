# Ordinary growth authority review

Targeted source review completed for the R3 offline-retry correction. This is a read-only code review, separate from runtime evidence in VALIDATION.json.

No remaining blocker was found in the reviewed changes:

- Owner retirement uses the current selected-peer set under the server gate, including ticket validity and stopped connections. A delayed cleanup from an older peer cannot clear a live replacement peer's barrier.
- Releasing an offline retry removes only volatile retry/error metadata for a discarded pre-replacement proposal. It leaves the already durable pending receipt, snapshot/actor capacity reservations, and terminal revision reservation intact. It never dispatches an offline Lua callback.
- The ambiguous durable-publication fault remains fail-closed. Owner retirement cannot clear it; the shared store guard, early scheduler check and shutdown checkpoint guard preserve the durable proposal for cold recovery.
- Save-recovery notification remains queued while another producer is unsaved. Once all producers are saved, it sends current read-only snapshots. The ordinary, active and combat client revision gates permit an equal-revision Saved=false→true transition without replaying historical effects.
- Source tests cover five ownership-loss paths, replacement-owner protection, unchanged pending bytes, another player's actual quest mutation, and one committed timer completion after return. Domain tests also retain the capacity and final-revision boundary checks.

The cumulative merge was checked against R3. OrdinaryGrowthService and BusinessServer.OrdinaryGrowth are byte-identical to R3. The only additional changes in the reviewed shared files are the whole-cast logout interruption and read-only whole-cast mutation publication, retained in this order:

1. Check ordinary durable-publication fault
2. Prune unowned volatile retry barriers
3. Publish whole-cast mutation notices
4. Run shared checkpoints

Unselect keeps whole-cast interruption inside the current-owner branch, removes the selected owner, then prunes ordinary retries against the remaining actual owners.

This review does not claim original-GS timer/native rollback parity or rendered-client acceptance. The timer and atomic publication contracts remain explicitly NEW. Final rendered evidence is recorded separately.
