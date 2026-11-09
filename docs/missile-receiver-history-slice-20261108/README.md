# Actual held five-slot candidate history slice

This implements two reached portions of original e25d96 on the existing private
missile body, rather than adding another terrain/snapshot wrapper.

At e265c6, only C8==-1 enables the five-slot D0..E0 comparison. The compared value is
candidate NPC+8 via4b9eca, not candidate pool index. Every slot participates, including
initial zeros. A match skips this candidate before AI notification/receiver. Other
C8 values disable only this filter, not later history writes.

At e26a5e, AFTER the selected5b4484 invocation returns normally, the source rereads
candidate+8, writes D0+4*E4 and advances E4=(E4+1)%5. It does not examine the receiver
return to decide this write. The recorded identity may therefore differ from the
pre-callback read; this API demands a separate explicit reread observation. There is
no success/damage bool, permanent set or per-pool-index deduplication. After five
later writes an old identity can be evicted and eligible at this filter again.

InspectReachedReceiverHistory is read-only. RecordReachedReceiverTail actually writes
the same held body used by creation/release. They are intentionally SEPARATE reached
entrypoints: the caller must already have passed earlier gates and actually reached
the indicated receiver-return boundary. Calling the filter does NOT authorize a
receiver call or tail write. No receiver/AI callback is faked by this component.
The candidate producer, eligibility gates, application budget and full dispatcher
are not wired. Invalid E4 outside0..4 is rejected before writes, a NEW finite safety
restriction rather than source out-of-bounds behavior. As with other reached-slice
APIs, the index is not a generation capability or protection against stale callers.

Validation checks1000 writes and eviction cycles, every body byte outside D0..E7,
initial zero matching, all non--1 C8 branches, post-callback identity difference,
invalid cursor no-write, unchanged active/member ownership, and original body reset
clearing history across release/recreation. No runtime hit or damage was executed.
The two complete source FDEs,3897 bytes, were freshly hash-checked against original
static derived ELF. The original program was not executed.

Protected small build/run used unchanged120s/1024MiB group/768MiB process guard,
passed in5.02 seconds with peak group321020KiB and no guard trigger/retry. Exact check
count is in result.json. No Host/Client build or frozen registration modification.
This is actual held-state behavior with explicit call boundaries, NOT Host integration.
