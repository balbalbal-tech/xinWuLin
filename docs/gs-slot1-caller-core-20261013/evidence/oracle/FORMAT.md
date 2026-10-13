# Slot1 independent caller fixture schema v1

Fixtures will be in source_scenarios.json. This file is written before production code is read.

Top level:
- schema_version: 1
- source_elf_sha256
- storage_template_hex: 448 raw test bytes
- scenarios: list

Scenario:
- id, category, source_equivalence_scope
- input.initial_checker_hex: exact448 B, including cache, physical pairs and count
- input.npc_present, input.pool_available
- input.streams:
  - flags: array of read objects {raw32_hex, mutations?}
  - owner_index: array of signed int32 read objects {value, mutations?}
  - pool_count: array {value, mutations?}
  - pool_entry: array {present, mutations?}; nonnull entries return the same test-owner-A identity
  - qword: array {raw64_hex, mutations?}
  - attrs: mapping decimal index strings to arrays {raw32_hex, mutations?}
  - owner_value: array {raw32_hex, mutations?}
- expected.observable_reads: exact ordered actual port calls
  - port: flag / owner_index / pool_count / pool_entry / qword / attr / owner_value
  - index: only attr and pool_entry
  - ordinal: per-port (per-index for attr) zero-based call count
  - raw32_hex / raw64_hex / value / present: actual injected response
  - state_before: checker_hex + checker_sha256 + count + cache_a8_14c_hex + pending_pairs_hex
  - state_after_injected_mutation: present only for explicit test mutation probes
- expected.source_internal_trace: cache comparisons/helper steps with VA provenance; NOT actual observable callbacks
- expected.final_state: same state snapshot shape as above
- expected.stop_reason: diagnostic fixture label only, never a required original function return value
- expected.consumed: exact per-port read counts

Actual interface compatibility:
flag -> IRecovered_Slot1Npc.ReadRawFlags138
owner_index -> ReadOwnerIndex13c
pool_count -> IRecovered_Slot1PlayerPool.ReadSignedCount
pool_entry(index) -> ReadEntry(index)
qword -> ReadRawQword1800
attr(index) -> ReadAttribute32(index)
owner_value -> retained IRecovered_Slot1Owner.ReadRawDword87180

To observe a split-state candidate, reconstruct the checker snapshot from the initial template plus the ACTUAL current cache window+a8..14c, all5 ACTUAL pair structs and ACTUAL ref count at each real source callback and final return. Do not reconstruct any mutable region from expected fixture state. The slot1 caller does not own slot/other memory; those untouched template bytes remain fixed. All pair words are little endian.

No diagnostic observer is required or recommended in production. Compare only actual source/pool/owner callback entries with observable_reads. Internal cache/helper labels are source analysis, not an actual trace. Their externally visible effects are checked at subsequent real reads/final state; exact internal implementation ordering can be reviewed statically.

Optional mutations are explicit test-only callback actions against cache bytes. They establish before/after source-read sampling order; they are not normal concurrent-GS behavior. Apply them AFTER observing state_before and BEFORE returning the injected raw source value. Cases carrying mutations are separately marked source_order_probe_outside_normal_alias_domain. Native exception behavior and arbitrary corrupt-count inputs are excluded from source fixtures.
