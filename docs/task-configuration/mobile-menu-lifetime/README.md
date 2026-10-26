# Mobile task menu lifetime consistency

## Concrete current consumer defect

The real non-SourceWorld MobileV2 (negotiated TaskFlowVersion4) path uses finite server menus. `BusinessServer.MobileStarter261.cs` creates them with a 60-second expiry and validates their monotonic age; `BusinessServer.MobileTaskFlowV2.cs` uses that validation for Accept/Finish. The client `MobileBootstrapClient.Starter261.cs` previously applied its menu expiry test only when `EnableSourceWorld` was true. A stationary standard mobile player could retain a Ready reply with enabled task buttons after its lease expired, then submit a token the server would reject. This is a stale capability/UI issue, not missing error translation or a grant bypass.

There is also a boundary between the first Tick in TryChooseTaskFlow/SubmitStarter261Task and the second Tick inside SubmitStarter261. If the second Tick retires the snapshot, an already constructed task request must not be sent just because the selected NPC remains usable. The new post-Tick snapshot guard blocks this case. An explicit StateRequest remains allowed to recover state.

## Exact bounded change

Two production files: two narrow call-site edits in `client/Networking/MobileBootstrap/MobileBootstrapClient.Starter261.cs`, plus the small pure `MobileStarter261SessionLifetime.cs` policy.

* Every finite menu expires at `ExpiresUnixMs <= _unixMilliseconds()` while no request is pending, including standard MobileV2 and legacy261.
* Inventory-only expiry deliberately remains SourceWorld-only, matching its previous scope. A missing inventory context never implies expiry for ordinary v4.
* A pending request is not retired merely because its **old** menu/inventory expires. This is an intentional fix to the previous SourceWorld pending behavior too, not just a profile expansion. A valid correlated reply can replace the old lease. Owner/NPC identity failure still retires immediately through the unchanged earlier conditions.
* The existing control request deadline remains 120,000ms using `_milliseconds()`. No timeout, clock implementation, target/owner validation, incoming SourceWorld expiry validation, cancellation, request-ID correlation or save/grant code is changed.
* A second submit-time Tick that clears the snapshot prevents Open/Accept/Finish/Equip/Unequip/Close from proceeding with the just-retired intent. Only StateRequest needs no snapshot. The remaining existing operation validators are unchanged. TryOpenStarter261 already requires `Reply.State` before creating Open, so the guard does not block the first legitimate StateRequest → Open flow. RetireFixedTaskSelection clears `_taskFlowSelection`/`_taskFlowNpcKey` only for SourceWorld; this explains why standard-v4 CanUseStarter261 alone could not stop the second-Tick stale request.
* If a newly received menu is itself expired, the existing SourceWorld incoming validation or subsequent Tick still handles that new lease independently. This patch only prevents the old lease from prematurely discarding a pending correlated reply; it does not extend a new menu or claim new network receive acceptance.
* No automatic retry, reopen, grant, or inferred operation failure/success is added. Close remains a local UI dismissal with its existing best-effort server close; a late reply cannot reopen the dismissed panel. Reopen remains an explicit state-query/Open flow.

This is a NEW client presentation/lease boundary, not reconstructed original GS gameplay. Source task conditions, actions, current state, original configuration, fresh-state defaults, old-save migration and server authority are untouched.

## Ordinary and mobile paths inspected separately

Ordinary menus call `StarterStoryService.View(caller, npc)` and `Project` derives CanAccept/CanFinish from the same AcceptCode/FinishCode used by actual commands. Therefore the recent Item/predecessor/cash/3359/3378 prechecks also gate ordinary menu actions. The ordinary client checks session/revision/owner/offered eligibility and expiry again before dispatch, clears busy only for matching pending replies, requires revision advancement for acknowledged non-replayed mutations, and closes on reject/unsaved results. ProcessStarterStory separately expires idle menus. No additional defect was established on that bounded ordinary path, so it is unchanged.

MobileV2 uses the same service precheck projection through MobileV2Code, but its independent facade owns pending ID, NPC identity, receipt validation and UI state. `Starter261` getter and Pump tick the lease; task/equipment methods tick before constructing a request and Submit ticks again. The UI enables actions only for Ready + Accepted + a current menu. Removing that menu through the existing retirement path prevents stale actions. Existing business view tokens and selected-owner checks govern close/reopen; the pure expiry policy does not create presentation ownership.

## Evidence and limits

The 50 passing checks link the **actual new production pure helper** and the actual current Shared assembly. They cover no-menu/no-inventory, standard/source/legacy profiles, immediately before/at/after expiry, old pending leases, replacement-menu inputs, close/reopen inputs, inventory scope, submit-time snapshot requirements, large timestamps and no input mutation. These are pure DTO/predicate checks, **not a simulated network flow passing as runtime evidence**. The call-site audit additionally establishes exactly two edits and unchanged ReceiveStarter261/RetireStarter261 methods.

Build: 0 warnings, 0 errors. Actual facade execution, full client compile, Godot/UI execution, server startup, network/listener, grant, save and deployment were not performed here. Root owns the full client integrated build. Server rejection remains authoritative, including clock skew and expired submissions.

## Reproduce pure checks

```sh
dotnet build tools/mobile-task-menu-lifetime/MobileTaskMenuLifetime.csproj -c Release \
  -p:SharedAssemblyPath=/absolute/current/Jianxia2.Shared.dll
# Optional -p:ClientSourceDirectory=/absolute/candidate/client
# Run the resulting MobileTaskMenuLifetime.dll; it prints JSON evidence.
```

The component manifest pins the current client-source inventory preimage and excludes build products. `component-result.json` and `scope-proof.json` distinguish pure runtime checks from static path evidence.
