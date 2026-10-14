# Actual GS timing chain and minimum gate boundary

Static-only bounded follow-on, 2026-10-14. Original ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Four full FDEs independently disassembled and byte-matched: gate67b2e5 348B, core67b442 1009B, elapsedf6299e106B, reset67df6486B; total1549B. Original ELF never executed, loaded or emulated.

## Finding

There is evidence for authoritative accepted server-frame advancement and a native notification of that counter. There is no established client-lockstep/input-barrier contract in this bounded chain. No client ACK/frame input is an argument to gate67b2e5; it consumes captured elapsed32 and freshly read server state. Native60 informs a recipient of a fresh server frame, but no client receive/ack/input-wait behavior follows from that sender. Mobile6/7 remain separate movement-time contracts with incompatible direction/layout/units. This is a limited evidence statement, not proof that no other protocol exists anywhere.

The smallest newly implementable boundary is the complete348B gate, plus a clearly named split core prefix67b456..67b476 calling the mandatory elapsed provider with freshly captured global+12a9b8 and passing its raw32 result to the gate. The split ends before caller tests return/accepts/increments. It is not a full Core, Host scheduler or lockstep implementation.

## Reused actual chain, not new discovery

Prior fixed evidence in gs-checker-cadence-20261013 already establishes:
45318a Breathe→4536e0 MsgLoop→453868 MainLoop→67b442 Core→6e8744 all-world message pass→6e7f4e WorldSet update→6d9762 world→6ce6a4 active Region→4dc0c2 player→52f74e checker. Exactly one frame increment occurs per accepted core call; no inner catch-up while loop. Repeated outer calls may accept consecutively. Idle Breathe requests usleep(1000), not a100ms or55ms gameplay timer. Core returns a fresh raw global frame at67b826 on both branches; its output DWORD is0 accepted,1 rejected. MainLoop4538d4 stores frame separately, branches on output flag, and returns0 on rejected path. These are distinct meanings.

WorldSet pre-sample and world cleanup details are the independently reviewed worldset-sampler-placement-study. Its pre-player native60 notifications are separate from Region Player update eligibility. Player is not proven globally once/frame: dynamic region migration can revisit it, and original Player/checker has no NPC-style global-frame dedup. Existing Lifecycle uses explicitly NEW monotonic/range/snapshot policies. Those remain unchanged.

## Complete gate semantics

1. Capture EDI elapsed raw32. Three separate global GOT reads: frame+1c, baseline+20, rate+12ef08, in that order. Compute signed32(wrap32((frame-baseline)*1000-rate*elapsed)). <=0 returns1 immediately, with no clock, static-history reads/writes or diagnostic. Dynamic rate is not replaced by constant18.
2. Positive expression calls clock@44add8; capture low32 C. Read DWORD26aaaf0 to compute unsigned wrapping C-oldCpu. Read DWORD26aaaf4 to compute raw32 elapsed-oldElapsed. If cpuDelta<=999999 skip forced branch. If >999999, freshly reread26aaaf0 and require nonzero. This second read is not the captured oldCpu used in delta.
3. Forced branch recomputes expression from three fresh globals (frame,baseline,rate) without repeating its acceptance decision. Then freshly read rate, baseline, frame, each through its own GOT read, to capture log arguments in that order. Therefore diagnostic numbers can differ from the fields used by either expression.
4. Call f6029c(level4,format13ada08,label13af5e0,elapsed,loggedFrame,loggedBaseline,loggedRate,recomputedExpression,C,cpuDelta,elapsedDelta). LITERALS retains exact bytes; label is `_IsFrameNew`. `%u` fields preserve raw32. The string's `c_diff...ms` label does not convert imported clock() CPU ticks to wall milliseconds. Only diagnostic normal return sets local return1.
5. Both fallback branches then Write32(26aaaf0,C), followed by Write32(26aaaf4,elapsed), and return0 or1. Failed clock/read/log/write stops at that prefix; no catch, rollback, retry, or default fabricated values. Logger failure performs no history writes; second-write failure leaves first committed. Logging may modify memory but captured C/elapsed are still stored.

Normal image static addresses are explicit storage requirements, not a constructor-created private history or assumed live zero initialization. NEW opaque address-overflow checks/nonnull provider checks must be documented separately.

## Elapsed provider and Core's mandatory remainder

Completef6299e calls gettimeofday(&stackTimeval,NULL), ignores its return, and reads now.sec/now.usec. Arithmetic low32((now.sec-start.sec)*1000+trunc(now.usec/1000)) does not subtract start.usec. It is not a monotonic clock. If syscall did not initialize locals, this study cannot invent valid values or return0. A required external provider preserves this boundary without pretending to recover arbitrary failed syscall/uninitialized storage behavior.

On gate acceptance Core first zeroes six diagnostic slots, calls clock, writes caller outDWORD0, fresh-reads frame then fresh-writes increment. Before WorldSet it also performs the accepted statistics branch, separate CPU/time samples and state writes; conditional signed division may fault; >64799 baseline reset is conditional on reaching that statistics branch. Reset67df64 writes fresh frame to baseline+20 and stats elapsed+14=0, then mandatory stop/start timer calls. After statistics,8d5ce0 is mandatory; another elapsed read; all-world message pass; timing/elapsed read; then WorldSet update. Post-world includes debug selector683df4/log, getterce0a56 and vtable+10 call, b70360,cf7d2a→cf96fe,c8d948→c8d8ee and diagnostic timing/logs. CALLS.json and complete core.asm preserve every call. Missing services/real storage prevent whole-Core/Host admission; none is replaced by a successful no-op.

## Implementation/test boundary

Use existing callback memory for fresh Read32/Read64/Write32. Required clock provider returns full clock_t bits; required logger takes exact captured fields; required elapsed provider takes the captured timer address. Reuse the fixed official callback+intrusive project closure, not mutable Host state. Gate method returns native0/1; prefix adapter returns captured elapsed and gate return only. It does not increment frame, set caller Core outflag, sleep, call WorldSet, send packets or decide client eligibility.

Tests must include equality/overflow signed boundary, dynamic rate, normal branch no history/clock, exact threshold999999/1000000, oldCpu0, second history read changed independently, fresh diagnostic reads, log argument ordering, unsigned wraps/clock-1, write prefix on exceptions, and actual prefix timer/global order. Compiled negative controls and restored dual builds establish isolated behavior; no execution of old binary or live scheduling claim.
