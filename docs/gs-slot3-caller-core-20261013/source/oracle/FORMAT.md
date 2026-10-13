# Slot3 independent source fixture format v1

Frozen source-only inputs and specification expectations. No slot3 production source was read while these files were authored. Original GS was not run or instruction-emulated. File sizes are intentionally larger because every real read boundary carries the full byte state, including inactive pending tail and unrelated sentinels.

## Single calls

source_inputs.json has 1713 input cases. source_scenarios.json has the same1713 cases with expected observations. Top-level schema_version=1, source_elf_sha256, storage_template_hex (448 bytes), provenance and scenarios. Each case hasid/category/source_equivalence_scope/input/expected (expected omitted ininput file).

Input fields:

- initial_checker_hex: exact448-byte original-offset image, little endian.
- npc_present: boolean parameter. False entails no source callback; this is not a nullable-NPC-load callback.
- streams.flags: objects withraw32_hex. Each flag read remains separate.
- streams.owner_index andpool_count: raw32_hex; interpreted signed32 for index validity.
- streams.global, pool_pointer, pool_array, pool_entry: raw64_hex.
- streams.direct16: decimal NPC-offset string→queue ofobjects withraw16_hex (4digits).
- streams.direct32: decimal NPC-offset string→queue ofobjects withraw32_hex (8digits).
- streams.attrs: decimal attribute-index string→queue ofobjects withraw32_hex.
- Optional read-response mutations=[{checker_offset_hex,bytes_hex}]. Apply after takingstate_before and before returning the scripted raw value. These injections touch only the actual candidate cache window+a8..14c. They are synthetic ordering probes, explicitly outside the normal no-alias domain.

Expected fields:

- observable_reads: ACTUAL NEW raw-read port invocations only, precisely ordered.
- Eventport is flag/owner_index/global/pool_pointer/pool_count/pool_array/pool_entry/direct16/direct32/attr.
- Eventordinal is zero-based PER SOURCE KEY, not globally per interface method.
- Eventoffset is a decimal integer only fordirect16/direct32; port name implies width, so no additionalwidth field.
- Eventindex is a decimal integer only forattr/pool_entry.
- Eventargument_raw64_hex: pool_pointer receivesglobal address; pool_count/pool_array receivepool pointer; pool_entry receivesarray pointer.
- Eventraw16_hex/raw32_hex/raw64_hex: actual scripted response returned by callback; fixed4/8/16digits, lowercase.
- Eventstate_before: actual checker snapshot immediately before optional mutation.
- Eventstate_after_injected_mutation: only when callback actually appliedmutation.
- final_state: actual reconstructed checker snapshot after caller returnsvoid.
- consumed: dictionary of number of calls per key, matching eventordinal counters. Scalar key names equalport; indexed keys areattr:<decimal index>,direct16:<decimal offset>,direct32:<decimal offset>. No unused key is emitted.
- stop_reason andreturn_contract: oracle diagnostics ONLY. Do not compare them as actual native/internal events or a recovered bool return.

Snapshot fields: checker_hex, checker_sha256, count, cache_a8_14c_hex (164bytes), pending_pairs_hex (20bytes).

For a split-state implementation, construct snapshots from the initial448-byte template plus CURRENT ACTUAL cacheSpan, every ACTUAL physical pending pair and ACTUAL count. cacheSpan[0] corresponds to original+a8. Do not use expected fixtures to reconstruct mutable regions. Keep unused/untouched bytes from the initial template only.

## Continuous calls

linked_scenarios.json contains74 linked pairs:

- 65 per-stage width/persistence vectors
- 8 count5-failure then retry vectors
- 1 all-dirty progress across an external drain

Each hasid/first/between_calls/second. First andsecond each haveinput/expected. Width cases also includewidth_golden. Execute first against actual candidate state, externally set onlyactual count byte to0, then executesecond on that SAME actual state. second.input.initial_checker_hex is an independently derived boundary ASSERTION, not permission to reseed actual caches/pending. Earlier pending bytes are retained until overwritten by new appends.

## What these events do and do not prove

These port names are selected NEW test abstractions for original memory loads; the originalGS does not natively call methods namedflag/direct16/etc. DistinctGlobalAddress andPoolPointer boundaries expose relocation-address and field loads for this candidate. They are not extra original business callbacks. Earlier callers may choose a coarser prebound-pool abstraction under their documented stable-identity assumptions; this format does not retroactively establish a defect in them.

Cache reads and helper calls/internal stores are NOT observable_reads. The first/second source callbacks and before-state, plus intentional cache mutation probes, establish many caller sequencing constraints without fake events. Final bytes alone cannot establish every intermediate helper store or helper raw32 argument. In particular, signextending the secondWORD and zeroextending it yield the same low16 writes. The correct signextension must be checked by independent source/IL review and a static negative mutation test, never claimed as fixture callback evidence when the reused helper exposes no observer.

Each script queue may intentionally include unused values. No read may consume them merely to clear a queue. Original pointer faults, corruptnegative count, exceptions and concurrency semantics remain excluded. Host/NEW32/36 stay disconnected.

## Coverage

1713 cases:12 null/equal,48 single-dirty×capacity,1536 dirty-subset×capacity,12 owner chains,40 second-read/cache-order probes,65 width values.74 linked cases add148 actual calls. The planned full65536-word domain is an oracle algebra self-check, not196608 expanded production fixtures; production fixture coverage is stated by these counts. Exact native load widths and helperargument sx16 still need static review.
