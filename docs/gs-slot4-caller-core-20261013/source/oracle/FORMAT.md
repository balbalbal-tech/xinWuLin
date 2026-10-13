# Slot4 independent source fixture format v1

This directory is self-contained. Fixtures were frozen before reading any slot4 production source. They are derived from original GS bytes by a hand-authored raw-memory specification, not original GS execution or instruction emulation. No SDK or production helper implementation is imported. A second independently structured event-replay checker validates every invocation against source order and byte writes.

- source_inputs.json: synthetic standalone inputs only
- source_scenarios.json: 355 inputs plus expected observations
- SAMPLE.json: 3 complete examples
- linked_scenarios.json: 84 two-call sequences with an external count-only drain
- chained_scenarios.json: 2 three-call sequences, each separated by count-only drain
- reset_scenarios.json: 8 caller→original reset boundary→caller sequences
- DESIGN_INPUT_PLAN.json: earlier 215-item research plan; not itself an executable fixture

There are 545 caller invocations across standalone/linked/chained/reset fixtures. No null NPC is admitted as a normal case. Invalid byte counts and inaccessible object memory are excluded, rather than falsely modeled as safe original-source returns.

## Standalone schema

Top-level: schema_version=1, source_elf_sha256, storage_template_hex (448 bytes), provenance, scenarios.

Each scenario: id, category, source_equivalence_scope, input, expected.

Input:
- initial_checker_hex: exact 448 B original checker view, little endian
- npc_present: always true for original normal-domain fixtures
- streams.flags: read-object queue with raw32_hex
- streams.owner_index: raw32_hex, signed32 for pool bounds
- streams.global, pool_pointer, pool_array, pool_entry: raw64_hex queues
- streams.pool_count: raw32_hex, signed32
- streams.attrs: decimal index string to raw32_hex read-object queues
- optional read-object mutations: [{checker_offset_hex, bytes_hex}], applied after taking state_before and before returning the specified raw value. Only the cache view +a8..14c can be mutated.

Expected:
- observable_reads: actual raw test-port calls in exact order
- event.port: flag, owner_index, global, pool_pointer, pool_count, pool_array, pool_entry or attr
- event.ordinal: zero-based per-port counter; attr counters separate for each index
- event.index: attr or pool_entry only
- event.argument_raw64_hex: global object for pool_pointer; pool pointer for pool_count/pool_array; array pointer for pool_entry
- event.raw32_hex/raw64_hex: injected callback result
- event.state_before: exact snapshot immediately before callback mutation
- event.state_after_injected_mutation: present only for injection probes
- final_state: snapshot after actual void caller returns
- consumed: counts by port key, or attr:<decimal index>
- stop_reason and return_contract: fixture diagnostics, not expected native return codes or production internal events

A snapshot contains checker_hex, checker_sha256, count, cache_a8_14c_hex (164 B), pending_pairs_hex (20 B).

For split-state candidates reconstruct every observed snapshot from the initial448-byte template plus CURRENT ACTUAL cacheSpan, all5 ACTUAL type/value pairs, and ACTUAL count. CacheSpan[0] corresponds to originalchecker+a8. Never populate any mutable state from expected fixture bytes. The caller does not mutate slot/owner/reset state.

## Continuous sequences

linked_scenarios entries contain first, between_calls, second. first/second each have id,input,expected. between_calls.operation is external_count_only_drain, offset +1bc, byte0, preserve_all_other_bytes=true. Execute second from first's ACTUAL output after actual count-only drain. Second.initial_checker_hex is a boundary assertion only, never candidate state to load.

chained_scenarios entries contain calls (three complete cases) and the same between_calls transition. Carry actual state across both drains. canonical_progression has counts5,4,0; noncanonical_prefix_starvation has5,5,5. This is source behavior, not scheduler fairness policy.

reset_scenarios entries use first/between_calls/second. between_calls.operation is original_partial_reset_boundary or original_full_reset_boundary, expected_state is the full source boundary snapshot, and full reset includes opaque_owner_raw64_hex. Invoke the actual existing reset boundary on first's ACTUAL checker view; assert expected_state; execute second from that actual result. Do not reconstruct state from reset expectations. Pending pairs retain their bytes; partial preserves slot/count/+104; full clears slot/count/+104, sets owner, and relation.finish=relation.begin.

These reset combinations test caller/reset storage boundaries only. They do not establish actual Host lifecycle, real NPC producer binding, scheduler or network wiring. Reset functions are not called by slot4.

## Source port abstraction and assumptions

The original binary performs memory loads, not callbacks with these names. The raw ports are a selected test/adapter boundary that exposes each source load. Flags may return different values on repeated reads; original owner parsing reads index→global address→pool pointer even for a negative index, then avoids pool count/array. Owner lookup result is unused.

Stage6 reads decimal158 then157 for each group, computes wrap32(high*256+low) without masking either input or using OR, and repeats both reads only on mismatch. Every stage's signed16 cache is read before its compare source group. Stable noncanonical raw32 repeatedly appends when capacity is available.

Normal-domain tests assume serialized helper operations, no aliases, valid readable NPC and actually reached global/pool/array storage, and writable checker state. Scripted changing getter values are synthetic sequencing probes, not claims of concurrent mutation support. Explicit cache mutation cases are separately tagged outside the normal no-alias domain. NEW null/invalid-count/alias guards must be separately labeled engineering protections.

## Verify

python3 -B oracle/verify_oracle.py

Run from the containing source directory, or use an absolute script path. Verification operates on frozen source fixtures and reset ASM only. Optional future original-ELF byte verification may read the binary as data but must never execute or emulate it.
