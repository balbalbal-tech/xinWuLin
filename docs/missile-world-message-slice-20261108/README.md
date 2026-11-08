# One held world-message pop and missile dispatch

This NEW finite managed message owner connects an actual recovered intrusive list
with the existing finite missile creation/release owner. It is not a Host queue.
`TryPop` copies command and all three int32 arguments, unlinks the actual node and
removes managed ownership before returning. `DispatchOne` then recognizes0xFA1 and
passes arg1 to the held release path. Arg2/arg3 are preserved in the result but do
not become an invented identity/generation check.

Original6ef994 copies fields+18..+24, unlinks and calls the node's virtual destructor
before returning1. Our managed node has no native payload/vtable: removal from owned
storage and a retirement counter replace managed lifetime tracking, not execution
of the unknown native destructor. The copied value survives independently.
The append method uses actual recovered list append with a NEW finite capacity;
capacity refusal is not proof of native6d85f4 allocation failure behavior.

Unknown commands stop after consumption. Missing template observation or unsupported
release associations likewise leave the message consumed and report the release
boundary. A throwing observer leaves the message consumed and propagates the error.
There is no automatic retry, requeue, rollback or queue-head preflight. The explicit
observation callback is NEW integration glue, not a recovered template registry.
It runs after pop, including for invalid IDs; callers must supply a safe read-only
observation provider. Original695770's identity check remains inside ReleaseOwned.

The source6dced2 drains until empty, not an initial-length snapshot. This API exposes
only one iteration, so a caller may observe messages appended during dispatch on its
next call. It does not impose a batch snapshot or claim to implement unbounded drain.
No全world scheduling, phase3 producer, dynamic region cleanup, native allocation,
association callbacks or gameplay entry is connected. Raw IDs do not provide stale
message protection. Frozen runtime files are unchanged.

Evidence: copied queue-order pins from researchb7cf78278 (4 functions1377 bytes), plus
fresh existing release/dispatcher pins (6 functions1816 bytes). Whole derived SHA and
FDE/function ranges were verified without executing original code. The remaining
queue-order .asm files referenced by pins are existing repository evidence; the new
6ef994 and6dced2 excerpts are stored here.

6376 checks passed: bounded FIFO/copy isolation by value, four signed fields, removal
before callback and release, callback appending a later message, unsupported command,
missing observation, thrown observer and empty queue. Actual two-message dispatch
released two held objects and left the third active on unsupported observation.
The standalone Release build passed with zero warnings/errors. No full Client build.
