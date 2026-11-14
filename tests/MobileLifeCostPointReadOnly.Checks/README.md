# Capability protection correction (2026-11-14)

The resource query is **disabled by default** in both the network request method and UI. Current opcode 603 routing uses a SkillInfo4-only decoder and rejects CostPoint mask 2 with ProtocolInvalid. This is a source-derived incompatibility, not a live-network reproduction. No production caller enables the new connection-scoped capability. Opening the page, a completed send, a response, or reconnecting does not confirm support. Revocation retires pending state and cancels queued sends but keeps issued sequence tombstones; replacing the connection clears those tombstones and requires new confirmation.

The UI says 服务端能力未确认，查询未启用. This prevents the default client from sending this unsupported request; it does not add server resource data, a balance, or a persistence writer.

## Rebuilt verification

A workspace rollback removed the previous unpublished test/build artifacts. The two production partials were reconstructed and their SHA256 values match the prior candidate exactly. Tests were rebuilt from the published four-group checks, adding explicit test-only capability confirmation and a fifth group covering default zero sends, no blocked sequence consumption, revocation, late replies, tombstones and replacement connections. This new run passes **5 groups / 201 assertions**, not the earlier 202-assertion candidate. `CAPABILITY-20261114.json` and `capability-run.stdout.log` identify this new run. The four historical groups remain 17/14/13/137; the newly rebuilt group has 20 assertions.

The current managed checks compile the whole production network partial, all 32 protocol C# sources restored at the fixed main commit, the published outer-lifecycle/transport facade and updated Checks.cs. There are no sockets or real server calls. A separate narrow compilation validates the whole UI partial against a freshly downloaded official GodotSharp 4.6.3 API with explicit outer UI seams. It is not a full Client/Main compile, Godot native execution or layout/input acceptance. Both final compilations emitted no diagnostics. A normal `dotnet run` first-use attempt failed at the environment's NuGet migration mutex; the successful checks used direct csc. No full MSBuild result is claimed.

The historical ACTUAL.json and run.stdout.log below remain the original four-group evidence and do not identify the updated Checks.cs. Their earlier joint API compilation is historical, not rerun here. No capability confirmation is enabled in production. Real server counters and NextRecoverTime remain unavailable.

## Historical initial release

# Explicit life-resource record query

The life-skills journal adds **查询资源增加记录**. Opening the page does not send this request. The button uses the published CostPoint2 codec and shows four added counters, not current JingLi/QiLi balances. `NextRecoverTime` is displayed as an opaque raw value, without a countdown or inferred unit. Server support remains unverified; unavailable responses and timeouts are not rendered as zero balances.

The query has its own pending state and issued-sequence tombstones while using the existing shared RPC sequence allocator. Responses require the matching sequence and current character/connection/authentication/scope owner. Unknown sequences continue through the existing route. Completed, duplicate and retired responses cannot replace a later record. NEW client safeguards are a 5-second timeout and at most 64 explicit requests per connection; completed/failed request tombstones remain until connection replacement. Manual retry is available below that limit. These are not claims about original server rules.

No claim, crafting, gathering, equipment or account permission is added. The query does not use resource-write opcode 607 or Hero balance attributes 41/42. The existing RPC response packet opcode 41 is a separate concept.

## Recorded checks

`Checks.cs` and `Facade.cs` are the exact small sources used by the recorded direct-csc run with .NET SDK 8.0.428. They compile the whole production `MobileBootstrapClient.LifeCostPoints.cs` and use the real published protocol library. Only transport, time and outer lifecycle state are doubles. The four groups passed 181 assertions (17, 14, 13, 137); the last group includes the 64-request loop:

- sequence ownership, owner changes and duplicates;
- 5-second timeout, close and manual retry;
- synchronous/Task send failures and RPC errors;
- bounded tombstones and connection replacement.

The exact PASS log is `run.stdout.log`. `ACTUAL.json` identifies source bytes and summarizes original receipts and artifacts. It is a selected-field summary, not the original receipts and not a new run. The joint official Godot API compile included all five feature sources, produced 12 informational diagnostics and no warning/error, and did not execute the Client DLL. It omitted ten project embedded resources and is not a full project/deployment or native UI acceptance.

## Reusing the small check

The supplied csproj is a portable recipe, **not an additional executed test result**. In a repository checkout with the exact source bindings listed in `ACTUAL.json`, review the three compile inputs and the existing `shared/MobileWorldProtocol` project. The project has no new package dependency. Preparing or reading these files does not execute any program.

When intentionally running the check with an installed .NET 8 SDK, from the repository root:

```sh
dotnet run --project tests/MobileLifeCostPointReadOnly.Checks/MobileLifeCostPointReadOnly.Checks.csproj
```

This builds and runs only the controlled managed check; it does not connect to a server or create the real Main/UI. The original run used direct-csc rather than this MSBuild recipe. Matching output alone is not proof of native UI layout, server compatibility, authentication, live resource balances or resource recovery timing. Native layout/focus and live server responses remain untested.
