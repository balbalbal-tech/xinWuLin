# Slot2 independent source fixture format v1

`source_inputs.json` contains only synthetic inputs. `source_scenarios.json` adds expected observations produced by the separately authored raw-memory specification. `SAMPLE.json` contains two full examples: a valid owner-pool path and a cache-read-before-getter injection probe. Inputs and expectations were prepared without reading slot2 production.

Top level: schema_version=1, source_elf_sha256, storage_template_hex (448 bytes), provenance, scenarios.

Each scenario: id, category, source_equivalence_scope, input, expected.

Input:
- initial_checker_hex: 448 exact bytes, little endian
- npc_present: boolean; false means no source port calls
- streams.flags: read-object queue with raw32_hex
- streams.owner_index: raw32_hex interpreted as signed32 by the lookup
- streams.global, pool_pointer, pool_array, pool_entry: raw64_hex queues
- streams.pool_count: raw32_hex interpreted as signed32
- streams.attrs: decimal index string to raw32_hex read-object queues
- read object may carry mutations=[{checker_offset_hex, bytes_hex}]. Apply them AFTER taking the callback's state_before snapshot and BEFORE returning the specified raw value. Only the candidate cache window+a8..14c is mutated.

Expected:
- observable_reads: actual test-port calls, in precise order
- event.port: flag, owner_index, global, pool_pointer, pool_count, pool_array, pool_entry or attr
- event.ordinal: zero-based per-port count; attr counters are separate for each index
- event.index: only attr and pool_entry
- event.argument_raw64_hex: pool_pointer receives global address; pool_count/pool_array receive pool pointer; pool_entry receives array pointer
- event.raw32_hex/raw64_hex: actual injected callback result
- event.state_before: snapshot immediately before the callback's test mutation
- event.state_after_injected_mutation: present only for a mutation probe
- final_state: snapshot after actual void caller returns
- consumed: counts by port key, or `attr:<decimal index>` for attribute reads
- stop_reason and return_contract: explanatory fixture diagnostics; NEVER record these as an actual production internal trace or native return code

A snapshot contains checker_hex, checker_sha256, count, cache_a8_14c_hex (164 bytes), pending_pairs_hex (20 bytes).

For a split-state candidate, reconstruct snapshots from the initial448-byte template plus the CURRENT ACTUAL cacheSpan, all5 ACTUAL type16/value16 pairs and ACTUAL count. CacheSpan[0] corresponds to originalchecker+0xa8. Do not fill any mutable region from expected fixture state. Use real callbacks and final state only; no added production observer is required. Exact instructions inside helpers can be source-reviewed, but fixture callback equality alone is not evidence of every intermediate machine store's ordering.

## Port abstraction boundary

These port names are NEW's selected raw-read test abstraction. The original GS performs memory loads and does not call these named callbacks. GlobalAddress and PoolPointer expose the two address-loading steps for this candidate; prior slot1's prebound stable pool and slot9's external complete resolver use different valid abstraction levels under their documented normal serialized, no-alias, stable-identity domains. This fixture does not establish an omission or defect in those prior callers.

The original ordering does load the global address/pool pointer before the lookup rejects a negative index. A raw-read adapter exposes those steps; a prebound stable-pool abstraction may legitimately account for them at its boundary. Do not turn an abstraction choice into a new business callback or claim that the source has extra externally visible API calls.

Scripted first/second values and flags are synthetic sequencing probes. They establish load/reload behavior, not real concurrent mutation support. Explicit checker mutations are separately tagged outside the normal no-alias domain. Invalid/corrupt count, inaccessible memory, real lifecycle hazards and exception equivalence are excluded.

## Continuous two-call sequences

`linked_scenarios.json` has16 entries in top-levelscenarios: 8 scalar-widecache recurrences and8 capacity-failure retries. Each entry hasid, first (complete case withinput/expected), between_calls, andsecond (complete case withinput/expected). between_calls changescount only to0; it explicitly preserves all other448-byte state. Runsecond fromfirst's ACTUAL output state after this count-only external drain. Never loadsecond's expected initialcache/pairs into the candidate. Its initial_checker_hex is provided solely as an independent boundary assertion. Observe both calls' actual port traces and final states.
