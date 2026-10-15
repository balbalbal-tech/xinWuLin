# Accepted-frame statistics and baseline reset

Original ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf was read/disassembled only. The full core, reset, timer-start and timer-stop FDE ranges were independently matched byte-for-byte; evidence/PINS.json records identities.

## Actual call gate and order

After successful core gate and global Frame+1,67b56d reads global+1C minus statistics frame+18. Signed difference must be strictly>179. At67b592..67b5cd it divides `(frame-statisticsFrame)*1000` by `(capturedElapsed-statisticsElapsed)`. Division must complete before any statistics stores; failure must not quietly skip or force a reset. It writes measured FPS to+12EF04, statistics frame to+18, captured elapsed to+14. Only then does67b600 test signed `(frame-baseline+20)>64799` and call67df64. This is not an arbitrary one-hour reset timer, and baseline threshold alone does not bypass the outer statistics gate.

Measured FPS+12EF04 is separate from configured frame rate+12EF08 read by the gate. The latter stays18 in the current bounded Host; the former is real diagnostic state, never substituted for configured rate.

67df64 writes current global frame into baseline+20, zeroes statistics elapsed+14, invokes timer-stop f6297a, then timer-start f6295a. Stop is a mandatory gettimeofday sample into timer+10; start is a fresh mandatory gettimeofday sample into timer+0. Stop's storage is not read by elapsed f6299e, but the call/store still cannot be omitted or cached. Neither reset nor either timer helper clears global+1C.

## Bounded Host integration and retained differences

KCoreServerShell gains opt-in enableSourceBaselineReset. Only the actual mobile Host construction enables it. Existing default consumers retain their prior policy. The accepted statistics/reset sequence occurs before world services, preserves Frame and metric replay sequence, and uses the original179/64799 tests, quotient-before-write ordering and reset write/call order. No client, identity pool or admission rule changes.

The timer implementation remains the already-declared NEW monotonic clock adapter, not original gettimeofday/timeval storage or its microsecond-baseline defect. Stop and start each freshly read that provider; the stop sample is retained as diagnostics and the fresh start becomes gate origin. The existing checked range remains, with no invented raw32 wrap behavior, CPU-clock forced advance, dynamic config parser or full source Core-service claim. CPU/log-only source diagnostics are not newly implemented. NEW zero-initialized statistics belong to the existing explicitly initialized Host Frame0 domain.

This fixes normal continuous operation crossing the old approximately33h08m bound by applying the recovered baseline conditions during actual accepted advancement. It does NOT bypass a single unsupported clock jump longer than MaximumElapsedMilliseconds before any accepted branch, nor remove the eventual checked global Frame Int32 limit. It does not reset Frame to0 or introduce cyclic source-frame identity.

Any required division or timer provider exception propagates; completed Frame/statistics/baseline/timer writes remain. World stage is not entered after a failed prefix. The Host's existing fatal-recovery handling owns subsequent availability; this module does not swallow failure or automatically retry it.

## Consumers preserved

Queued suffix still reads the same actual core.Frame twice for18D8 then18E4. Ordinary region samples still advance cursor on accepted visits and sample before NPC update. Metric still uses NEW4/18 per accepted callback. Chat configuration remains original58*18=1044, with no claim that the complete Player pre-checker runner has become bound. Mobile Unix-ms presentation/RTT and NEW control deadlines remain separate; no wall/render clock is used as a GS frame.

## Bounded validation

CoreSourceBaselineReset invokes actual production Breathe with a controlled TimeProvider through36 simulated hours, without sleeping, beyond the old elapsed and frame-delta limits. It checks strict179 and64799 boundaries, the enclosing statistics gate, statistics order, two fresh distinct timer samples, division failure, each timer-read failure prefix, world-stage ordering, monotonic Frame, actual region sampler cadence and production suffix reads across reset. Its native2160 strict-timeout difference assertion is an arithmetic oracle only, not a claim of a live PC timeout handler in this mobile Host. Test-only reflection prepares focused prefix states; production has no test state setter.

Final validation: core driver8601 natural exit0, Debug0 warnings/0 errors,22 checks; actual36h simulation frame2314286,35 completed resets. Host compile-only driver67963 natural exit0, Debug0 warnings/0 errors. No additional TCP or original ELF runtime was executed. Earlier driver51209 ended134 due to a test-only unset World.Core reference in new boundary cases; corrected test and preserved failure logs, never counted as passing.
