# Explorer Stop acknowledgement wording, 2026-11-13

## Change

Only the successful Stop acknowledgement text changes to “服务器已确认本次停止步行请求”. This is a past confirmation of that request. It makes no claim that the character is still stopped or that later movement/portal intentions were cancelled.

Source-supported ordering: a Stop request is pending, a newer ground destination or distant portal B (possibly replaced by C) enters the existing one-slot move queue, and the matching successful Stop result invokes AcceptPosition. That closure clears the old command and flushes the newer queued move **before** writing the Stop status. The previous unconditional message said later intentions were cancelled even though the queue and portal selection survived. The Host's existing StopResult-before-State ordering is bound to official source, not inferred from missing runtime evidence.

## Actual bounded result

- Original run: 2026-11-13 07:09:59Z to 07:10:02Z.
- Baseline compile/run and candidate compile/run: four actual exit codes 0.
- Six groups, nineteen complete snapshots per run. Exactly ten success Status values differ; all other snapshot values match.
- Baseline/candidate stdout: 10,945 / 10,486 bytes. Both compiler stdout logs and all four stderr logs are empty.
- Original runner receipt elapsed: 2.396 seconds, with four reported process groups closed. This is not an independently measured whole-system process scan or OS resource quota.
- Original receipt SHA256: e652e2df2ac73d1e981e424e59926cf3e803d5badf691144b840fdcf79e30cdc.
- Original comparator result SHA256: 5234b3df7184990ed7be71a43dd2b65619f59f5ef9192c266e509644b67d01c8.

See [tests and exact preserved logs](../../tests/ExplorerStopReceiptChecks/README.md). The matrix covers no new intent, ground, B, B→C, rejection followed by State, and stale request ID followed by the matching receipt. It records controlled Move/Stop calls and preserved queued/portal state, not real server actions.

## Limits and source relation

Five complete real methods are retained: RequestExplorerStop, AcceptExplorerStop, SelectPortal, Move and FlushMove. The complete real position-validation class and DTOs are included in the controlled assembly. AcceptPosition itself is only a bound command-clear/position/FlushMove slice. Contact, ready/map/hero conditions, UI, tuple retirement and transport are controlled. No TickPortalTravel, actual Main, Host/network, Godot, Button/layout/glyph, complete map entry, indirect health/gameplay integration or loaded MVID was executed.

The original fixture binds fixed 65ea64fa Main a96f9adb and Host blob466cfb86. The later local Map/NPC/Combat combined Main b3c8c8b1 differs in its separately known SelectPortal guard and unrelated work; its Move/FlushMove/command-clear and unchanged Stop source were checked read-only. The new Stop literal was not compiled or run as part of that combined Main. The preserved fixture must not be called combined application validation.

Historical ExplorerStopPendingChecks cover RefreshExplorerStop/RetireExplorerStop and bounded Button checks, not this acknowledgement/newer-intent ordering. They are not counted again.

The portable recipe is prepare-only and was not run. This independent Stop-only package does not modify the separately reviewed SelectPortal queue predicate; its controlled evidence does not validate that predicate or the combined application. Repository publication and CI are separate from these local controlled results.
