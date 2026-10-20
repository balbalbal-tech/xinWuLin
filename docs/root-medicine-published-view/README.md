# Root medicine issued-view stability (on published248)

This local incremental repair is not a skill/catalog expansion. Original NEW request2967, state2968, reply2969, four original inventory102 publications and authorized original item-use88 remain unchanged. No durable schema, policy digest, RequestHash, OperationId, item supply quantity, resource cost or original recovery formula changed. Update the client and Host together for the revised request producer. Existing saves are not reset or migrated.

## Reproduced problem and bounded repair

Ordinary source idle maintenance saves the current player and metric and advances bookkeeping revisions. It also advances four internal resource counters. A client could receive an eligible supply view, stand still, then immediately receive `root_medicine_stale`: the old producer mixed the maximum revision from unrelated medicine and root-state publications and the server required equality with the current save revision.

The revised supply producer sends the exact medicine view's PlayerRevision. The server retains at most16 eligible medicine publications, for the original60s deadline, bound to the same peer, selected scope, runtime and player-connection lease. The request must match a genuinely issued view. An unissued revision, expired view or business change is separately rejected. The Store still checks the exact current PlayerRevision when staging the transaction; the original request bytes/hash are not rewritten.

Medicine and the existing NPC stick/spear supply now share one complete semantic fingerprint implementation. Exactly the player/metric top-level bookkeeping revisions are normalized. Full player, metric, actor, weapon, cast and combat state remains covered. HP/MP/third-resource changes, regeneration, equipment, inventory, facing, movement, actor revision, buffs, ledger and RNG changes invalidate the view.

The four internal resource counters are not ignored. Only a real `ContinueMetric` SourceReturned/0x5aaec4 save may advance a matching issued view's fingerprint. Before and after must have identical pose, facing, HP/MP/third/max/status word and an empty movement queue with no pending action. Restoring the exact before-resources in the full after-state must reproduce the full before fingerprint. This proof does not extend the view's original deadline. Unknown serialized changes do not disappear from the comparison.

A new real-TCP eviction test exposed `Dictionary.Keys.First()` slot reuse: it could discard a newer item instead of the oldest sequence. Both medicine and weapon windows now remove the minimum StateSequence, keeping exactly the newest bounded16 issued views. The previous code still required the full fingerprint and60s lifetime, so this was not an observed unauthorized grant.

## Client behavior

Opening the existing K form explicitly reads both the skill and medicine state. This never claims, uses or retries an item. A pending medicine read disables the claim control. Opening the existing bag remains another explicit refresh. Named `root_medicine_view_required` and `root_medicine_view_expired` errors explain how to refresh; unknown internal errors are sanitized.

A successful grant or original88 use is never automatically resubmitted. Existing operation/hash replay runs before fresh-view/busy checks and returns the original receipt without inventory102 or another write. Conflicting reuse of a request ID is rejected. Save replacement uncertainty continues to fail closed with no false publication; cold loading retains the committed inventory and cannot be overwritten by the old live snapshot.

## Scope and evidence boundary

The test runner uses the actual modern source-built Host, production client Networking, real TCP framing, original maps data and source-built Lua bridge. Actual movement, NPC contact, four medicine stacks, original88 use, subsequent stick/spear supply and equipment are exercised. Adversarial publication values are changed only in the test client's projection. Save-fault hooks are the existing test-only boundaries, not alternate transaction implementations. No original GS executable is run.

The UI probe exercises real retained K controls with synthetic eligible views. It is not a network/GUI end-to-end claim. Separate actual TCP evidence establishes the authority and persistence behavior. The prior completed skill tests are not counted as new tests for this stability increment.

See VALIDATION.json in the final review bundle for exact built binaries, final test counts, retained failed test attempts and remaining warnings. No raw account records, authentication frames, saved worlds, DLL/native binaries or maps package belong in that review bundle.
