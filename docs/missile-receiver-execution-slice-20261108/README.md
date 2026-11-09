# Finite sequential receiver execution bridge

This adds an actual callback invocation path over the held missile instance: prepare E8/EC and local step, call an explicitly supplied receiver adapter once, advance the current E8, reread candidate identity, and write the five-slot ring. Receiver return 0, negative values and other integers all continue identically. The result exposes the return only as diagnostic data, not a success flag.

Entry is after original eligibility, history filtering, AI notification and NPC+95 mutation. Those operations are NOT silently skipped and claimed implemented: the caller must already have reached that boundary. This bridge supports raw +6C nonzero only, not the spatial branch. Its delegate must supply all native skill virtual calls, receiver arguments and external owner dependencies not represented by ReachedReceiverParameters. No production adapter exists yet; tests use visibly synthetic callbacks. Therefore no native damage or Host integration is claimed.

## Original ordering versus NEW safety

Full original e25d96 and identity getter pins are reused from [the prior source](../missile-receiver-history-slice-20261108/source/SOURCE_PINS.json); 3897 bytes and FDEs freshly rechecked. Relevant entries: e26669 clamps state, e267d4/e26882 call receiver, e26887 rereads and increments E8, e26a5e reads history cursor and rereads candidate identity, then stores the ring entry. Source was never executed.

The same owner is mutation-blocked during either adapter. Exceptions leave it fail-stopped: receiver failure retains preparation; identity failure retains the post-receiver increment, without a ring write. There is no rollback, callback replay or assertion that external side effects did not happen. This is NEW managed safety behavior, not reconstructed native exception handling. External callbacks must be synchronous and cannot replace the held object. Thread safety, asynchronous callbacks and live Host generations are unsupported.

Canonical cursor and nonzero branch preflight occur BEFORE any external callback, another explicit NEW safety difference. The interface is not an eligibility or lifetime capability. A supplied arbitrary delegate is not proof of the original receiver implementation.

## Verification

Tests execute adapters returning int.MinValue, -1, 0, 1, int.MaxValue across modes 1/2/255. They assert callback counts, supplied parameters, receiver-before-identity order, final E8 and ring changes, and next-candidate clamping. A faulted owner also rejects ordinary reads, so partial-state details on exceptions are specified from the implementation order, not exposed through a bypass diagnostic. They also verify receiver/identity exception boundaries, no replay, blocked retirement reentry and invalid preflight with no side effects. Original 120s/1024MiB total/768MiB process guard retained; no Host/Client build.
