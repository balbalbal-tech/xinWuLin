# Independent skill-sync: generic ActionResult and retirement contract

## Result

3 groups / 15 assertions passed in a controlled managed fixture, two stages exit 0, total 1.977 seconds. One CS0649 warning for _skillSyncNonzeroPages being unassigned is preserved; zero errors. No production change and no new complete-Client build.

## Behavior protected

- Current Query generic save_pending is handled through full real HandleAction -> Match -> pending removal -> IndependentSkillFailure -> RejectIndependentSkills.
- The one-second retry remains scheduled at capacity 32. Another matching generic action releases its own slot, then exactly one full query is registered before send.
- Old/duplicate generic receipts and wrong-opcode nonce matches do not consume a newer query. Direct sync reset plus a facade identity change fences both old Reply and generic error; the current valid reply still applies.

The reset test is not an actual reconnect, logout, authentication or server session test. External UI/transport/clock/business routes are explicit doubles. Snapshot omits a separate serialization of SkillSyncPending.Owner; key stale cases additionally preserve the pending record by reference. Do not describe this as arbitrary private-state completeness.

## Reproduction and provenance

See tests/IndependentSkillSyncAction.Checks/README.md. Complete exact extracted Main methods and fixture code are present; four complete production sources are referenced by published path/blob/hash, not duplicated. Recorded validation is read-only. The separate portable recipe only prepares a fresh 368-input window; it does not rerun the original 383-input execution.

Fixed 11a methods plus the exact SkillSync source published at 27fce remain applicable to 3690137f through the recorded publication relation, which changes no other source in this closure. This is not a fresh full-current-main build. The older dependency build's Client OOM remains a failure, despite its reusable successful Shared stage.

No original-11046 equivalence, 39/42 permission change, native/Host/network/Auth/Store validation, or unrestricted resource completeness is claimed.
