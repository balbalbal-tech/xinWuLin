# Explicit GS legacy clock reference

This component closes the original CPU-clock fallback and conditional baseline-reset arithmetic as a separate, opt-in **reference library**. It does not replace or call the existing monotonic Lifecycle adapter. It reads no clock, executes no original GS/native code, logs nothing and calls no world/entity callbacks. Every source field and required clock observation is supplied explicitly.

Namespace: `Jianxia2.Server.GS.ClockReference`. The original diagnostic identifies the gate as `_IsFrameNew`; the managed method names and state records are new analytical APIs. No timer class name is inferred from objdump's nearest exported symbol.

## Fixed source and unchanged default

- ELF: `SO2GameSvrD.decoder-verified.elf`, 26,589,960 bytes
- SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`
- Source evidence: eight instruction ranges totaling 1,086 bytes, plus three small diagnostic strings
- `clock@plt` at `0x44add8` resolves through JUMP_SLOT `0x1e8e590` to imported `clock`
- `gettimeofday@plt` at `0x44b548` resolves through JUMP_SLOT `0x1e8e948` to imported `gettimeofday`

`evidence/normal-default-baseline.json` records exact SHA256 values for all four existing Lifecycle source/project files at assignment HEAD `310efd6e7f63bdd302b6f1a37bd5ddc18001a576`. Verification checks that they remain byte-identical. An architectural test checks that the reference assembly has only System assembly dependencies and no P/Invoke methods. The existing default remains the NEW monotonic, checked-range 18-frame adapter, including its existing fidelity flags. Parent independently reran that default's 12 scenarios /87 assertions and 37 source checks before this slice.

This library does not report a completed game tick. Its gate/history/statistics/reset objects are pure projections with explicit program points and pending observations. Callers cannot infer that any external source call ran from a projection result.

## Exact clocks and widths

`0xf6295a` writes a `gettimeofday` observation to timer +0; `0xf6297a` writes another to timer +0x10. Each observed timeval is two 64-bit fields. `0xf6299e` samples a new timeval and returns:

```text
secondsDifference64 = wrap64(now.seconds - start.seconds)
secondsProduct32    = wrap32(low32(secondsDifference64) * 1000)
microQuotient64     = signed_truncate_toward_zero(now.microseconds / 1000)
elapsed32           = wrap32(secondsProduct32 + low32(microQuotient64))
```

It never subtracts `start.microseconds`, and never reads the timer's +0x10 stop observation. The division is implemented with signed high multiplication by `0x20c49ba5e353f7cf`, arithmetic shift 7 and sign correction. Tests independently reproduce that sequence with `BigInteger` and compare it with signed division for random 64-bit inputs and extreme values.

`ReadElapsedReference(start, now)` preserves these exact integer operations, including negative values and overflow. This is a reference to observed field bits; it does not validate a timeval as an actual successful operating-system result. The original helpers ignore `gettimeofday` failure. Unknown/uninitialized memory after a failed call cannot be synthesized by this API: the caller must have actual observed values to supply them.

The `clock()` return is a separate CPU-clock observation. The source truncates it to low 32 bits. No conversion to milliseconds, seconds, wall time, `Stopwatch` ticks or host `Process.TotalProcessorTime` is implemented. The source diagnostic prints `c_diff=%ums`, but the actual branch subtracts raw `clock()` values with no unit conversion. That label does not establish wall-time equivalence.

## Gate and CPU fallback

The normal branch at `0x67b2f8..0x67b338` computes the **entire wrapped 32-bit subtraction**, then tests it as signed:

```text
r = wrap32(wrap32(frame - baseline) * 1000 - fps * elapsed32)
if signed(r) <= 0: return 1
```

The source default FPS write is 18 at `0x4b000c`, but the reference requires the raw FPS field as an input. In the nonoverflowing default adapter domain this matches the existing `(frame-baseline)*1000 <= 18*elapsed` path: equality accepts, the next ordinary frame is rejected at 55ms and accepted at 56ms. The reference additionally preserves wrap behavior outside that default's deliberately checked domain.

Normal acceptance bypasses `clock()` entirely and leaves both fallback history words unchanged. Even if a caller supplied an optional CPU observation, the result marks it unused on this path.

Only when `r > 0` does `0x67b33d` call `clock()`:

1. Truncate the supplied CPU result to uint32 `currentCpu`
2. Calculate `cpuDelta = wrap32(currentCpu - previousCpu)` from global `0x26aaaf0`
3. Calculate elapsed delta from global `0x26aaaf4`; this delta is used for diagnostics, **not** for deciding forced advancement
4. Require **unsigned** `cpuDelta > 999999` and `previousCpu != 0`
5. If both hold, call the original diagnostic at `0x67b419 → 0xf6029c`, then set return value 1
6. On either fallback branch, store current CPU and elapsed observations at `0x67b428/0x67b431`, then return

Thus exactly 999,999 does not force; 1,000,000 does when the previous clock is nonzero. A zero previous value seeds history without forcing. Every rejected ordinary poll refreshes the comparison interval; it is not an accumulated timeout from the first rejection. A decreasing CPU observation produces a large unsigned delta; the source has no special check for a `clock()` error return of −1. Those bit behaviors are preserved without treating them as desirable host-clock policies.

`EvaluateGate` returns these explicit stages:

| Disposition | Required observation / boundary | Projected history and return |
|---|---|---|
| `NormalReturn1` | No CPU observation consumed | Previous history retained, known source return 1 |
| `CpuObservationRequired` | Missing call result at `0x67b33d` | Previous history retained; no return invented |
| `FallbackReturn0` | CPU supplied, force condition false | History writes projected; known source return 0 |
| `DiagnosticReturnRequiredBeforeForce` | Original log call has not executed | History at log-call point remains old; separate proposed history/return 1 applies only after that call returns |

The forced result includes `PendingDiagnosticTarget`, old state, and separate `HistoryAfterDiagnosticReturns` / `ProjectedReturnAfterDiagnostic`. It never substitutes an empty successful log callback. The module executes neither the clock call nor the diagnostic.

## Accepted-frame statistics and the reset condition

This is a distinct source interval. The source has already accepted and incremented its frame (32-bit `LEA` at `0x67b4c9`, store `0x67b4d3`). Earlier profiling/debug code, including a separate CPU sample and optional frame-debug diagnostic, lies before the represented entry. `EvaluateAcceptedStatistics` therefore requires an **already-incremented** frame as an explicit input and does not increment or schedule one itself.

At `0x67b529..0x67b62d` the order is:

1. Use elapsed32 from the initial timer read at `0x67b469`
2. Obtain a distinct CPU observation from `clock()` at `0x67b52f`
3. Compute elapsed/CPU deltas against accepted-frame observation words `0x26aaae0/+4`
4. Store both new accepted-frame observations at `0x67b55e/0x67b567`
5. Compute signed wrapped `statisticsFrameDelta = wrap32(currentFrame - field+0x18)`
6. If that delta is **<=179**, skip the entire statistics/reset block
7. Otherwise compute numerator `wrap32(statisticsFrameDelta*1000)` and denominator `wrap32(elapsed32 - field+0x14)`, then perform signed 32-bit `IDIV` at `0x67b5cd`
8. Only after division succeeds, write measured FPS at `+0x12ef04`, statistics frame at `+0x18`, and statistics elapsed at `+0x14`
9. Only then test signed `wrap32(currentFrame - baseline+0x20) >64799`; if true call reset `0x67df64`, else continue at `0x67b62d`

The accepted CPU sample is independent of the fallback gate sample. A missing sample yields `AcceptedCpuObservationRequired` at `0x67b52f`, with state unchanged. No CPU value is synthesized from elapsed time or an earlier sample.

Two important consequences are explicit in the implementation:

- A baseline frame delta of 64,800 does **not** cause a reset when statistics delta is 179 or less
- A zero divisor or `INT_MIN / -1` causes an explicit division-fault result at `0x67b5cd` before the measured FPS/statistics/reset writes. Its state retains the accepted CPU/elapsed history writes already performed at steps 3–4, and the frame input is still the already-incremented frame. It does not fabricate a reset, rollback, successful tick or completed world callback

The original signed division truncates toward zero, including negative denominators. Both operands are derived after 32-bit wrapping. This is not a floating-point FPS calculation. The code returns `DivideByZeroAt67B5CD` and `DivideOverflowAt67B5CD` instead of provoking a host process fault; those explicit fault results are a NEW safe reporting policy for the source program point.

## Reset write and observation order

`ProjectRequiredReset` accepts only a statistics decision that reached the original reset branch. At `0x67df64`:

1. Write baseline `+0x20 = currentFrame`
2. Write statistics elapsed `+0x14 = 0`
3. Call `0xf6297a`: first distinct `gettimeofday` observation goes to timer `+0x10`
4. Call `0xf6295a`: second distinct observation goes to timer `+0`

Missing the first observation reports `StopObservationRequired` at outer call `0x67dfa0`, with the baseline/elapsed writes already projected and timer state retained. Supplying only the first reports `StartObservationRequired` at `0x67dfb3`, with only the timer stop field replaced. Supplying both produces `ProjectionComplete` at `0x67dfb8`. Supplying the second without the first is rejected as an invalid observation order.

The two values may differ, cross a second boundary or go backward. No monotonicity is invented. They are caller-supplied **observed post-call field values**, not proof that a syscall succeeded. The module never samples them itself.

Reset does not clear fallback CPU history, accepted-frame CPU history, the statistics-frame field, measured FPS or the already-incremented frame. The timer's next elapsed calculation still omits starting microseconds: resetting at `(seconds=100,usec=950000)` and observing the same instant yields reference elapsed 950ms. The component exposes this historical behavior while the default monotonic adapter remains unchanged.

## APIs, boundaries and budgets

- `ReadElapsedReference`: pure original timer read arithmetic
- `EvaluateGate`: ordinary/CPU fallback branch and history projections
- `EvaluateAcceptedStatistics`: accepted-frame sample/statistics/fault/reset decision with explicit entry preconditions
- `ProjectRequiredReset`: staged reset projections consuming zero, one or two explicitly ordered observed values

All functions are constant-work, bounded integer/state operations with no background work, callbacks, dynamic input arrays, host filesystem, packages, network, scripts or clock providers. All field bit patterns are accepted by the arithmetic; unsupported native division states are reported explicitly. Argument validation rejects a reset on the wrong prior decision or an impossible supplied observation order. Records are immutable value/scalar state; input histories are mandatory and no process-start sentinel state is assumed.

The reference does not recreate original concurrent global-memory races. Its input record represents a caller-supplied coherent observation of those fields. Profiling clocks and service/world calls after the returned next-instruction boundary remain outside this component. It is not a second world scheduler or a binding from CPU ticks to the current server's monotonic clock.

## Verification and reproduction

Final Release verification: **27 scenarios /100,501 C# assertions**, with 0 warnings/errors. Coverage includes:

- Default 18-frame equality and 55/56ms compatibility
- Full-width gate wrapping, unsigned CPU wrap/decrease, zero-history guard, 999999/1000000 boundary and unused samples
- Missing required CPU/timeval observations and exact reset ordering
- Signed 179/180 statistics sampling, nested 64799/64800 reset and both division fault states
- Reset sample ordering, backward values and retained starting-microsecond omission
- Independent `BigInteger` arithmetic oracles with 10,000 cases each for timer, gate and statistics
- No scheduler-assembly dependency or P/Invoke/native clock call

The independent Python verifier passes **73 checks**: 45 exact original-byte/relative-call/import-relocation checks, four unchanged-default source/project hashes and 24 cross-language reference vectors. Original GS, native clocks, Lua and world callbacks are not executed. No `worlddb.bin` or its derivatives are read.

`evidence/elf-witness.json` and `selected-instructions.asm` contain only compact necessary original ranges. Misleading nearest-symbol labels and temporary workspace paths have been removed; headings use `<input>`. Test outputs and the cross-language vectors are regenerated only under `runtime/gs-foundation/clock-reference/acceptance`.

With the existing .NET 8 environment and `GS_ELF` set to the fixed original ELF:

```sh
bash tests/GsFoundation.ClockReference/run-tests.sh
```

In isolated staging, additionally set `GS_FOUNDATION_REPO` to the published repository for the read-only default-source hash checks. The component and tests are BCL-only, with no project reference to Lifecycle. All SDK output paths are set before SDK imports and remain under this module's root runtime directory. The runner sanitizes readable build output to `<repo>` and never rewrites committed evidence or checksum files.
