# Independent actual Host-loop movement review

Status: 5/5 actual `NewConfiguredWorldHost.Serve(Stream,...)` checks PASS on Host `8a31a1986f2370909e7366e2c680f9659ff1f476bf7c49411c5bdf1853925c0f`, plus unchanged independent Host/security regression 17/17 PASS. Both builds have zero warnings/errors.

The review invokes the production private Serve method by reflection and exchanges actual framed messages through an asynchronous in-memory duplex Stream. It uses native navigation, genuine source roster and real disk aggregate. No listener, TCP socket, engine or Windows run is performed by this review.

## Discovered defects and preserved evidence

1. Original Host `ee4532d9...` unconditionally cleared path for Guide Read/Cancel. The final unchanged executable against original Host and authority `ff6587e6...` produces the expected two failures; Open/Confirm stop and genuine-prerequisite contact case pass. See `tests-baseline-original-authority.json`.
2. Intermediate Host `a2133bf1...` retained path but persisted the interpolated pose at Read/Cancel. Continuing the same movement command then attempted another pose with the same world revision, throwing `quest_store_world_revision`. `tests-final.json` records this second product defect. Earlier diagnostic assertions demanded a 3cm endpoint and observed a roughly 13cm remaining distance before that exception; this was NOT evidence of a navigation precision defect. The final scope checks continued motion plus successful loop exit and exact final persisted pose; final fixed run reaches the requested endpoint exactly.
3. Final implementation separates readonly committed quest state from live movement pose: Read/Cancel validate authenticated live request scope and persisted owner/map/epoch with no future revision, but do not flush pose or invalidate unrelated foreground capabilities. Open/Confirm still stop, persist live pose, and require strict snapshot/range/capability fences. No aggregate same-revision rule was relaxed.

## Actual loop cases

- Read and Cancel during native movement preserve path and revision, continue >0.5m after reply, terminate normally, and persist the exact final pose.
- Shape-valid Open/Confirm aimed at the distant actual publisher stop movement and reject out-of-range; no prompt/reward.
- A fifth fixture obtains real 1201 Host nonce completion, three Core-issued monster deaths and real 1202 200XP receipt (total270), never seeds Completed. Near actual publisher13420, moving Open stops; live pose/persisted pose/prompt revision agree. Same-scope Confirm commits Accept with delta0 and Active1203. Final persisted pose remains exact.
- The existing 17 independent Host checks are copied unchanged into `host-regression/` and rerun against the new assemblies, including codec cross-check, source change/fault-closed, unknown publication/reopen, unique reward and old-profile isolation.

This loop review does not claim raw TCP, mouse input, foreground1201/1202 capability retention, or original story restoration; separate QA probes cover the foreground operations and root owns actual engine verification.

## Re-run

From the workspace root:

```sh
source cumulative-compile-20261025/env.sh
dotnet build new-world-quest1203-movement-independent-review-20261026/Review.csproj -c Release
dotnet new-world-quest1203-movement-independent-review-20261026/bin/Release/net8.0/Review.dll "$PWD" /tmp/guide-movement-independent-FRESH
```

Use a new output directory for each invocation. Project references and native source artifacts intentionally require this pinned workspace; this is not a standalone deployment bundle. The root owns Git/publication. Frozen prior 1202/1203 independent packages were not edited. Only this review's superseded generated fixture directories were deleted; failure reports and final positive/baseline fixtures remain.
