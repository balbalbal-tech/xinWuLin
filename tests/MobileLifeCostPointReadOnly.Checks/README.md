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
