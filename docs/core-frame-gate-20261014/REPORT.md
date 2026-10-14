# Complete native accepted-frame gate, isolated candidate

Implementation scope is full348B67b2e5 and a NEW explicit split continuation for core prefix67b456..67b476. The prefix preserves fresh GOT→timer address→mandatory elapsed call→gate input order. It does not continue into frame acceptance/increment, caller outflag, WorldSet, network, Host, sleep or any client lockstep policy.

The new study core-frame-gate-study retains four complete FDEs1549B, full instruction bytes, literal/import identities and prior chain references. The original GS ELF has only been read as bytes, never executed, loaded or emulated. Existing ClockReference remains arithmetic-only and unchanged; this candidate adds actual injected fresh-read/callback/write ordering rather than redefining a clock.

## Exact semantics

- Signed32 comparison is on the complete wrapping expression `(frame-baseline)*1000-rate*elapsed`, with distinct fresh global reads. Rate is read, not fixed18. Normal<=0 returns1 without clock/history/log access.
- Rejected ordinary gate takes low32 of mandatory clock(), computes wrapping unsigned CPU delta and elapsed delta from absolute history addresses26aaaf0/26aaaf4. Strict cpuDelta>999999 then freshly rereads oldCpu for nonzero; no cached guard.
- Force branch recomputes expression from fresh frame/baseline/rate, then freshly reads diagnostic rate/baseline/frame. Logger receives exact captured eight raw32 values, level4, format13ada08 and label13af5e0. Recomputed expression does not rerun the accept decision.
- Only normal logger return sets force result1. Both fallback paths write captured CPU first and captured elapsed second. Exceptions propagate and preserve completed prefixes; no retry/no-op/rollback. History is required storage, not assumed initialized to zero.
- NEW managed boundaries: explicit provider nonnull checks, checked opaque address formation, typed diagnostic arguments, and split-prefix result record. Mandatory ElapsedF6299e provider owns source elapsed behavior; no wall/monotonic substitution or gettimeofday-failure value is fabricated.

## Inputs and validation scope

Four existing official dependency files at fixed main6878b0d09b2ee02ed761c7eb71114d15914faf07 provide callback-memory and intrusive-list projects; DEPENDENCIES plus remote receipts verify blob/SHA identities. No mutable HP/runtime candidate sources or DLLs are referenced. New tests use scripted required read/write/call events, distinct global bases, exact log values, signed/raw32 boundary and threshold cases, and exception injection at every forced-path event. Production remains isolated and single-caller serialized; no live provider is claimed.

Final restored Debug and Release each pass51/51, with zero warnings/errors. Ten compiled negative controls all fail their targeted assertions: equality rejection, fixed rate, checked raw arithmetic, inclusive CPU threshold, omitted fresh history guard, reordered diagnostic reads, skipped logger, reversed history writes, checked clock narrowing and skipped timer provider. Original source bytes are restored in finally and both configurations are rebuilt/rerun afterward. PDB_CLOSURE verifies8 final DLL/PDB bindings and28 unique actual source documents, including generated inputs, against retained bytes.

Initial Debug test compilation found nullable CS8629; it was corrected in the test log assertion. First negative-control pass correctly rejected checked arithmetic but its harness expected the wrong failing case name; the expected name was corrected to the actual unsigned-underflow case, and all ten mutations were rerun successfully. The initial failure logs are retained and are not passing test evidence. No production source change was needed for either issue.

The initial exclusive build was shut down before yielding to higher-priority runtime validation. Later root authorized two isolated SDK slots; this candidate used its own workspace CLI home/temp/packages and m1/no shared compilation/no node reuse. Under that policy no global shutdown or process kill was issued. The final command ended normally, no candidate-path child remained, and its slot was released. Final build/run/DLL hash logs and verifier scripts retain these distinctions.

## What this does not prove

The server accepted counter is transmitted by the separately recovered native60 helper. That does not establish client deterministic lockstep or input ACK/barriers. Full Core requires the accepted statistics/reset paths, mandatory services and actual state; WorldSet and Player require their original dynamic pool/eligibility/traversal state. This candidate neither guesses those values nor attaches to Host.
