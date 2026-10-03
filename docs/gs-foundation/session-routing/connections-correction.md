# Proposed minimal clock-unit correction to prior connection notes

Status: **new evidence upgrade, proposed edits only**. The prior files and managed API were not changed by this staging slice. The original “unknown” wording reflected the scope of that earlier audit. Its historical validation logs should remain historical.

## Evidence upgrade index

| Earlier statement / field | Upgraded meaning | New proof chain |
|---|---|---|
| `0x4772f6` raw clock units unknown | Reads cached logical frame DWORD at outer `+0x10` | Main passes `0x1f5b900` → Breathe forwards same receiver → MainLoop stores core return → core returns `g_GlobalVariable+0x1c` |
| OnConnected record `+0x48 = helper + 0x5a` | Deadline is cached logical frame plus **90 frames**, modulo32 at the store | `0x49c3eb..0x49c3f8` |
| Deadline-like record field | Consumer requires signed deadline>0, then signed deadline<currentFrame | `0x49bae4` reads `+0x48`; `0x453ae1..0x453b09` consumes it |
| Raw record `+0x38` | Last activity observation in cached logical-frame units | `0x49bdd4..0x49bdde` |
| Raw record `+0x40` | Separate `time(NULL)` wall-clock `time_t`, not frame count | `0x49bda8..0x49bdb2`, verified `time` PLT import |

Default target FPS=18 does not turn this into a guaranteed five-second wall-clock timer. Do not replace the arithmetic with milliseconds, or introduce a wrap-safe deadline algorithm and call it original. No timeout behavior is added to the local pool in this slice.

## Suggested README changes

File: `docs/gs-foundation/connections/README.md`

1. In the “OnConnected field writes” row, replace “Clock units are **not established**” with:

   “Subsequent [session-routing evidence](../session-routing/README.md#6-time-units-evidence-upgrade) proves this helper returns the cached **logical frame count**. The `+0x5a` addition is 90 logical frames, with the original32-bit arithmetic; it is not a wall-clock duration.”

2. In the reproduction paragraph, where tests currently say “raw fields/clock overflow”, optional wording:

   “raw fields/logical-frame-addition overflow (the original test supplied a raw counter; later static evidence establishes its frame unit)”

3. Keep the NEW policy “No automatic deadlines, timeout conversion…” unchanged. Discovering the unit does not make the local pool a timeout service.

File: `docs/gs-static-recovery/reports/network.md`

In the record-layout table's `+0x48` row, replace “units not established here” with:

“subsequently proven to be cached logical frames, not milliseconds/seconds; see the linked producer/consumer proof below”

For clean Markdown, the full replacement cell can be:

`Deadline in cached logical-frame units, set to currentFrame + 0x5a; [later byte-verified producer/consumer proof](../../gs-foundation/session-routing/README.md#6-time-units-evidence-upgrade)`

## Optional comment-only source update

File: `server/GS/Connections/Recovered_LinkPool.cs`, XML comment above `Recovered_OnConnected`.

Replace:

`+0x4c=5. Clock units and original transport interface names are unresolved.`

with:

`+0x4c=5. Later session-routing evidence identifies the raw clock as cached logical frames. Original transport method names remain unrecovered.`

Keep `observedRawTime`, `RawValueAt0x48`, method signatures, wrap arithmetic and existing assertions unchanged for API/backward-test compatibility. The parameter is caller-injected data, not permission to read a real session. No claim of automatic native timeout/disconnect is added.

## Evidence artifacts

Do not silently rewrite the original frozen `connection-evidence.json` or historical test output. Its offset metadata (`rawClockPlus90Offset`) remains correct. Link the new `timeEvidenceUpgrade` in `session-routing/evidence/session-routing.json` as the precise supplementary finding. If a later regenerated schema gains a unit field, its generator and independent tests should change together in a separate coordinated slice.
