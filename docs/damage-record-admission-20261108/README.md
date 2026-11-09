# Actual695 probability scratch consumed by receiver admission

This slice follows the prior5b5670 scratch writes into5c5d52. It creates the original index order and stable signed-effect-ID bubble sort, leaving the records themselves untouched. It reads the current record+40 only when the native gate reads it and calls an explicit Rand(100) dependency, even for probability0,100 or larger. There is no inferred RNG seed or System.Random replacement.

An effectID0 record is a shared gate: failure zeros remaining count and exits the whole loop; success sets the shared gate, decrements remaining and skips that record. Nonzero records sample their own probability only until the shared gate succeeds. Individual failure decrements remaining and skips only that record. Acceptance stops at5c6311 before the effect body. A subsequent continuation requires an explicit reached5cc925 call and the caller's observed remaining count, because the unimplemented effect body must not be assumed side-effect-free.

Tests build the original695 Lua-derived20 levels with the existing producer, factor scratch, explicit synthetic empty modifier observation and non-kind13 probability writer. Each resulting+40=100 still consumes one Rand100 sample and accepts for all100 possible valid results. No accepted test enters HP damage. Additional synthetic records exercise stable equal-ID order, shared-gate suppression, fail-all vs skip-one, extreme probabilities and dependency failure.

The records are the same mutable table, not copied factor/probability snapshots. Constructor count0..20 validation, one-active-record continuation, and exception poison are NEW managed safety limits. The input generator retains the earlier Lua5.4 compatibility distinction. The upstream source actor binding, native RNG state, full5b5670 entry,5c6311 body and Host remain unimplemented, and no frozen entry is changed.

Source is the statically verified full5c5d52 FDE; this batch pins its5c60cb..5c6311 sort/admission slice.4d4a00 behavior is separately proven by the existing terminal-probability evidence: always callf628c6(100), then signed compare. Original GS is never executed.

Validation:7,409 checks passed in3.27 seconds under unchanged120s/1024MiB/768MiB guard; no protection fired.20 original-source levels ×100 explicit valid RNG results all consumed exactly one sample before acceptance.582 original slice bytes matched the source pin. No completed damage body or Host build claimed.
