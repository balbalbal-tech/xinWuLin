# Ordinary training HUD entry spacing

Only four Y coordinates change: the retaliation entry and quick-pause button move from 470 to 542, and the lethal-training entry and quick-pause button from 506 to 578. X coordinates, sizes, callbacks and permissions are unchanged. Source inspection identified overlapping same-parent gas-recovery and early-gas entry rectangles; the new positions leave a four-pixel gap to these known fixed rectangles. Independent source review passed.

Frozen source SHA256 values: retaliation `e4a90636a0938ee35883e0bd4f9f4a572260101a26aadcb6b573225e99da5eab`; lethal `bdb90a2544714fdee49a9002997bd09ec46631d60903526daa08e98f2f8da217`.

This fixes only the identified entry-row coordinates. Detail-panel overlap remains unresolved by this batch. Rectangle arithmetic is not native/theme/scaling validation, nor proof that every screen-space overlap is absent.

## Verification and limits

On 2026-11-16 at 05:44:07.523651 UTC, the enumerated real Client C# source graph with 10 frozen overlays compiled against the official Godot API in 69.868 seconds: exit 0, zero errors, one existing CS0169 unused-field warning and 12 informational CS9258 messages. All 1,920 pinned inputs were unchanged and independently rehashed. The output SHA256 is `b65047d54af0ff34aae53bf5d68af9b1e4526182c71ba253e3e7d3374889164f`.

This is C#/official API type compilation without a source generator or a facade. It does not validate generated glue, formal MSBuild, exhaustive C# coverage inside assets, native layout, application execution, or real server behavior. The output was not executed. The previous enumerated Client source graphs started at 05:02:43 and 05:07:50 UTC each timed out at their 90-second budget and produced no output; this successful no-generator graph does not erase those outcomes. The later detail-panel exclusivity and task-journal focus candidates were not in this graph.
