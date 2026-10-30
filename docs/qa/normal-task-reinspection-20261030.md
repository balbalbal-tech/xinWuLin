# Explicit original TaskForm reinspection

Three client source changes on top of the separately reviewed normal31 client adapter. This is not a new server protocol, mode, BAT, save migration, career change or task capability. It is independent of the later proposed normal Talk+Kill full-binding contract.

## Interaction

After a validated snapshot with no pending request, no dialogue page and no granted mutation capability, the controller may offer **重新核验** in the original TaskForm finish-button slot. The short caption fits the authored 120px label; its full tooltip says **重新核验当前NPC** and explicitly describes a read, not accept/ACK/submit/reward. No render, receipt, timeout or focus event automatically sends a new Inspect.

The exact current user click sends a new Inspect through the existing state validator. Only the server's next admitted reply may provide Accept/Talk/Submit. Final dialogue ACK still means Ready with no award. Submitting remains a distinct user click after server inspection. Source data, NPC contact, character, transport generation, map/epoch/revision and real entity generation remain required.

## Read versus mutation outcomes

An exact readonly Inspect may be settled when its read finishes, fails, times out, or closes. This proves only that that display no longer has an unresolved mutating operation: it cannot settle any Execute or ACK request. Request IDs are not reset on connection binding. A late read failure or reply cannot match and clear a newer mutation. A server `unknown`/`locked` rejection locks even when it answers Inspect.

A failed/expired read can retain a clearly labelled retry presentation only while the same real contact remains valid. It does not show its previous eligibility/progress as fresh truth. Changed map/epoch, transport, character, world revision or NPC generation retires it. A user may retry explicitly, but no old capability is reused. Close/reconnect/new display is never evidence of a completed uncertain mutation.

All previous typed local-resource handling and model/protocol validation ordering remain unchanged. The local adapter's outcome-proof comment explicitly distinguishes readonly retirement from mutating uncertainty.

## Validation scope

The pure suite links exact production coordinator/state and canonical source inputs, with synthetic admitted replies. The native suite drives actual retained TaskForm/DialogueForm controls from the full compiled DLL with pointer events; it is not a real TCP/Main claim. It covers Ready reinspection, failed read and a second explicit retry, newly admitted Submit, exact receipt, unknown Close/reopen, source resources and protocol/resource dual faults. The prior 38-assertion neutral TaskForm owner/lifecycle suite is also rerun unchanged.

The prior **normal31** real Main298 / Store73-root result belongs to the old BBC1/B948 combination and requires closing/reopening the NPC for a fresh inspection. Do not relabel that evidence as this new one-click reinspection feature's Main result.

## Portable tests

Build the full client first with Godot 4.6.3 Mono and .NET8. The two new harness directories are `tests/NormalTaskReinspectionReview` (console) and `tests/NormalTaskReinspectionNative` (Godot). Their existing csproj names remain NormalGenericCoordinatorReview / NormalGenericHarness. Optional `ProductionClientDirectory` or `ClientAssemblyDirectory` select the already-built full client closure; defaults point at repository `client`.

Pass canonical `config/new-configured-world` as the console DLL's sole argument. For the native harness, copy the already-published original source UI closure to its private `assets/ui/source`, change working directory into the harness, then run Godot `--headless --path .`. Set `JX2_NORMAL_QA_CONFIG` if the canonical config is elsewhere. Never symlink files fault-injected by the tests into the production resource tree. All local fault files are restored in finally. No new art is published.
