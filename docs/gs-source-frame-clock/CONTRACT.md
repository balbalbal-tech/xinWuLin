# Original GS frame gate and elapsed helper

This independent arithmetic module closes `_IsFrameNew` at67B2E5 and the timer
helper atF6299E against exact ELF bytes. It does not replace the current Host
clock, execute the original GS, or alter a skill damage/missile deadline.

The original rate is directly initialized to18 at4B000C. The gate consumes the
current global+12EF08, rather than assuming that value can never change. Its
32-bit wrapped expression `(frame1C-baseline20)*1000-rate*elapsed` is tested as
signed: a value<=0 accepts immediately, without reading CPU time or changing
the two static history fields. Otherwise it reads low32 clock(), subtracts the
previous gated-call CPU value modulo2^32 and forces a frame at unsigned delta
>=1,000,000 if the previous value is nonzero. This is a raw source tick threshold,
not a newly inferred native-to-mobile duration. Both rejected and forced paths
update CPU and elapsed history. The elapsed delta is diagnostic only.

The original F6299E helper subtracts start.seconds but omits start.microseconds;
its result is `(now.seconds-start.seconds)*1000+now.microseconds/1000` with the
observed truncation/wrapping widths. For example, a start and current timeval
both ending in900000 microseconds returns900, not0. This defect is intentionally
exposed in this pure source module; the production monotonic adapter still
avoids it. Accepted core caller67B4D3 increments the global frame exactly once.

Original outer process44C451..44C467 repeats Breathe while it returns nonzero.
Breathe45318A polls MessageLoop4536E0 before MainLoop453868. The latter invokes
core67B442 once; rejected core calls return before post-world maintenance.
Accepted Breathe calls usleep(0) at453338; rejected calls usleep(1000) at45366E.
Therefore catch-up is repeated outer calls, not a multi-frame core accumulator.
These are source call-order facts, not a claim that OS scheduling guarantees a
particular rate or that all network send/flush internals are recovered.

Current Host has PeriodicTimer default5ms, one PollMobileBootstrapCore per tick,
a NEW monotonic IFrameClock and the existing checked Lifecycle gate. A delayed
poll advances only one source frame, then waits for another timer tick. Its
receive/control/practice consumers run before Breathe; missile/region consumers
use accepted frames. The current transport writer is asynchronous and does not
reproduce original outer-loop flush boundaries. A future opt-in source-clock
profile needs separately closed clock acquisition/outer scheduling/transport
policy; this batch changes none of those consumers.

The module accepts immutable observed input/history and an injected low32 CPU
read, then returns the next history. That ownership boundary is NEW. Original
diagnostic logging and concurrent global mutations are not emulated. Tests
reuse the existing Lifecycle IFrameClock/ICoreWorldSet observations for ordinary
gate agreement and delayed-poll single-frame behavior.

Validation on 2026-10-17: first focused build succeeded with zero warnings and
zero errors (5.75s); all26 source/Lifecycle checks completed with exit0. No
production or fixture bytes changed after that run. No Host integration, original
native execution, or visual test was performed.
