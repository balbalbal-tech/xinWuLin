# NEW initial NPC-menu waiting clarity

An initial Open now displays `NEW NPC：正在等待服务端确认菜单；尚未取得本次菜单` only for its current pending request and live scope. Paging/back keeps the published read banner. The prior permissions line remains the same-scope fallback. An immediately faulted/cancelled send Task cannot create this notice; direct Open/Send throws do not reach it. Later asynchronous failures still use existing disconnect/retirement behavior. This is a local waiting indicator, not proof of a write, delivery, eligibility or server permission. No auto-retry or action changes.

The published owned-header token protects newer writes, even identical text; both provisional banners are excluded from restoration. Manual Close cleanup retains its existing next-frame boundary. No change to Model, protocol, request count, Accept/Reject/Close or task permissions.

## Recorded and repeatable checks

Three groups ran successfully in one bounded direct-csc window: wording/request identity, immediate failure/replacement, and asynchronous retirement/newer ownership/reentry. The six compiled sources are listed in RECORDED.json. OpenMethod.cs is the exact candidate OpenNpc method, wrapped in a managed partial; Notice and HeaderStatusOwnership are complete production partials. Facade.cs expressly replaces UI/transport/NPC-state/Close and peripheral admission inputs. The checks are not full Main, real State/catalog, network or native input tests. The second joint known-Client API compile also passed with these exact two production inputs: exit 0, 35.008679s terminal elapsed (35.007301s in the receipt), 12 informational CS9258 diagnostics and no warnings/errors. The graph is fixed26014 plus explicitly combined candidates, not a claim that all candidates are published. It is compile-only, not full MSBuild, ten embedded-resource completeness, native/runtime execution or script-registration completeness. Receipt SHA-256: `89dfc431bebd39742c603da093c6487c264befc930f05b6a64dfd683aeb6279a`.

From the matching repository root:

```sh
python3 -B tests/NpcOpenPendingNotice/verify.py
dotnet run --project tests/NpcOpenPendingNotice/OpenPendingChecks.csproj
```

The first command only verifies the saved evidence and current method/partial binding. The portable csproj command is provided for reproduction, not the command used for the recorded bounded run; it does not inherit that runner's time, memory or cleanup limits. The original run used SDK 8.0.428, net8.0 references 8.0.34, compile 30s/run 15s/whole 90s, GC 256 MiB, output 16 MiB and logs 8 MiB. Compiler stdout is a 129-byte banner, both stderr streams are empty. DLL/PDB identities are recorded but binaries/SDK/full graph are intentionally not included.

This is independent of journal retry/F5 and the stopped Back/Adjacent/SmallUI publication batches. Historical exact-full-Main evidence stays tied to its original source; this reader binds only the exercised Open method plus the six compile inputs. No old runtime/fixture/log is rewritten or represented as a fresh run.
