# Combat lesson pending-reopen feedback checks

New candidate checks, not reconstructed evidence from the lost cloud workspace.

The production change is presentation-only: reopening while a real combat control request is still pending shows a waiting message. When a correlated reply ends pending, the reopened view asks for an explicit close/reopen to refresh. Neither message claims acceptance, cancels a request, sends another query, learns a skill or changes ownership. Equipment-inspection mode is excluded from this notice. Existing callback identity, NPC creation/death/entry, scope and token checks remain unchanged.

## Binding and execution

`python3 tests/MobileCombatLessonReopenFeedback.Checks/check_excerpts.py` regenerates in memory and compares exact source excerpts and their source identities. The new whole lesson controller and pure message helper are compiled directly, not duplicated in old controller excerpts or fixture fields. The getter, Submit/Receive, validation, ReadControl/Correlate, lesson view and supporting methods are exact production excerpts. There are 23 spans and 4 whole-file bindings. Static binding is not a compile or runtime pass.

In a complete matching checkout, run the new project with .NET 8. For a sparse cloud closure, `prepare_portable.py --sdk SDK_ROOT --shared VERIFIED_SHARED_DLL --protocol VERIFIED_PROTOCOL_DLL --output NEW_DIRECTORY` prepares six explicit direct compiler/test commands for the unchanged historical 19-assertion lifecycle and 20-assertion NPC identity suites plus this new 24-assertion suite. It does not execute any command. Use the coordinator's singleton runtime allocation and bounded guard. All six fresh exits and their actual logs are required before reporting fresh passes; historical test counts are not fresh results.

## Intended 24 assertions

Accepted and rejected late replies each have ten checks: real Learn remains pending without optimistic ownership; three early close/reopen cycles retain the same request/id; each shows waiting; stale/current callbacks send nothing; warning retains pending and waiting; unrelated replies cannot settle it; correlated replies complete registry/deadline and preserve actual outcome; the notice becomes neutral refresh guidance with no automatic query/Learn; terminal blocked views cannot submit; explicit later reopen sends only State and clears notice.

The rejection case intentionally leaves all former render-signature fields equal to the warning view. Only the added notice changes, so its participation in the render signature is exercised. Four further checks replace creation identity under the same GUID, reject stale callbacks before the tick, close the old view, require a new server offer and one explicit Learn.

## Scope limits

Warning/clock state, NPC objects and identity mutation, transport SendControl, scope, connection, deadline bookkeeping and UI/Godot objects are explicit doubles. Packet framing/JSON and the selected production methods are real. The warning injection is not a real timer or timeout cancellation test. NPC identity checks are not a source-object dispatcher test. No full Main build, Host, Store, TCP, native Godot, layout/pixel or real-game acceptance is claimed. Existing historical suites remain byte-for-byte unchanged and still use their historical controller excerpts; they are regression baselines, not coverage of this changed whole controller. Actual in-game acceptance belongs to the user.
