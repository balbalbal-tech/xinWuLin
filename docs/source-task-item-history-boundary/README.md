# Item opt-in stopped at historical authority boundary

The requested READ-ONLY Item opt-in is **not enabled**: no binding flag, compiler case, capability expansion, enum kind, live caller, receipt schema or replay branch has been added. Shipping bindings and legacy identities remain untouched. Both accept and finish Item rows remain rejected, including when existing Boolean expressions are enabled. This is a deliberate stop rather than partially enabling a condition with inconsistent historical evidence.

## Concrete blocker found

Current `GsTaskItemRoomAdapter` validates the present StoredAdventure inventory. Cold replay in BusinessStore.MobileTaskFlow evaluates prerequisites using verifiedGrants and equipment prefixes BEFORE applying each receipt's new grants. Current bag state can include future items or later equip/unequip moves; using it for historical prerequisites would accept invalid past tasks. Calling the complete task validator from its own prerequisite evaluation would recurse. Existing receipts contain EquipmentProofs, not a source-bound availability count proof. These are integration requirements, not grounds to assume unknown=zero.

## Bounded improvement delivered

Disabled `GsTaskItemHistoryAvailability.CountVerifiedPrefix` takes ONLY source-action-validated grant/location prefixes and owner/generation/revision/query. It has no current player/inventory argument and no state mutation. It checks grant definition identity and receipt shape, then calls existing SourceItemLocationContract.TryReplay. A grant or location event after the requested revision is rejected, not silently filtered away. Every item projects through exact native widths and the SAME GsTaskItemAvailability default-filter helper as the current adapter. Equipped instances map to1, bag to2. Unknown/invalid history stays unknown, not empty.

**Completeness/authority is still a caller precondition.** A syntactically valid partial subset cannot prove it is the complete task prefix. Caller must establish task/action membership, catalog identity, revisions/time, and no omitted grants/events. Existing incremental task replay can supply that only after explicit guarded integration; this helper does not mint that authority from untrusted receipts or a saved boolean. Neither new helper is wired into production.

The historical view does not invent a StoredAdventurePlayer with guessed capacity/allocator state. It uses location replay directly; full actual inventory closure still belongs to the final existing task-only validation. This is a read projection, not a replay engine for task execution or a deletion planner.

## Verification

Actual Host Release compilation passed0 warnings/errors.36 pure checks across2 shipping grant definitions passed: current bag/equipment closure; empty earlier prefix0; future grant rejected; valid historical grant1; current equipped state does not erase the earlier bag count; future move rejected; valid later equipped prefix0; wrong owner/definition/missing grant unknown. Four compiler checks assert Item remains rejected on both phases with expression flagfalse/true. No gameplay/original binary/full regression or live task replay executed; fixtures are pure synthetic contract checks.

## Exact remaining contract

See integration-gates.json. Implement all together before true opt-in: trusted defaultfalse source-binding and true-only identity; accept-only compiler capability and unconditional finish-Item rejection; authoritative live and historical prefixes; pre-mutation source-bound availability proofs with backward-compatible disabled serialization; same AST visitation/live/replay counting; explicit ordinary/legacy/mixed-inventory denial. Revalidate proof equality against revision-1 prefixes before applying each receipt's grants and retain final actual-inventory checks. Do not use availability visitation for del_item_confirm, whose non-Item leaves return1 and whose OR branches can differ.

Destructive finish, cancellation and forced deletion remain wholly out of scope. No task admission/save initialization expansion is claimed.

Run focused checks: `dotnet run --project tools/source-task-configuration/item-history-check -c Release`.
