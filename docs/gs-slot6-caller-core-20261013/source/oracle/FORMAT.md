# Slot6 independent source fixture format v1

This oracle was completed before reading slot6 candidate production. It derives from the frozen original GS source, using a hand-authored raw-memory contract and a second event replay implementation. It never executes/emulates the original ELF, imports candidate production or uses an SDK.

## Files and counts

- source_inputs.json.gz: 260 synthetic standalone inputs, no expectations
- source_scenarios.json.gz: the same 260 cases plus source-derived expectations
- linked_scenarios.json.gz:67 two-call sequences, separated by external count-only drain
- chained_scenarios.json.gz:one four-call canonical progression, counts5,5,1,0
- reset_scenarios.json.gz:eight two-call sequences around actual original full/partial reset boundaries
- SAMPLE.json:three expanded standalone examples
- ORACLE_MANIFEST.json:both gzip compressed-byte and decompressed exact-JSON SHA256/size

Total 414 caller invocations. Gzip has deterministic mtime 0. Load directly using a streaming GZipStream/JSON parser. Missing, truncated, malformed, empty gzip or empty scenarios must fail closed; never fall back to empty fixtures. Avoid retaining a second expanded bulk copy.

## Standalone schema

Top level schema_version=1, source_elf_sha256, storage_template_hex, provenance, scenarios.

Each scenario has id, category, source_equivalence_scope, input, expected.

Input:
- initial_checker_hex:exact 448-byte original checker view, little endian
- npc_present:true in normal-domain fixtures; null NPC is not a safe-source-return test
- npc_handle_raw64_hex:fixture identity of the NPC instance
- streams.flags, owner_index, global, pool_pointer, pool_count, pool_array, pool_entry:queues of raw32_hex or raw64_hex responses
- streams.owner_fields:decimal offset keys 26656(6820),553356(8718c),26664(6828),26668(682c),553368(87198),936(3a8); each queue contains raw32_hex responses
- streams.attrs:decimal index key394(18a), raw32_hex queue
- read responses may have mutations:[{checker_offset_hex,bytes_hex}], applying only within checker+a8..14b after taking state_before and before returning the source value

The original executable performs memory loads. These named ports are a NEW testing/adapter boundary, not native original callbacks. Required production-friendly interface: NPC flags/index/attribute reads; global/pool resolution reads; owner DWORD reads with the actual resolved owner handle and offset. owner+682c uses a 20-byte original getter, which is exactly one DWORD load for each caller invocation; do not cache its result across stages or rereads.

Expected:
- observable_reads:exact actual read-port order, arguments, values, and observable checker snapshots
- event.port:flag, owner_index, global, pool_pointer, pool_count, pool_array, pool_entry, owner_field, attr
- event.ordinal:zero-based counter per key; key owner_field:<decimal offset> and attr:<decimal index> have separate counters
- event.index:owner_field offset, attr index, or pool_entry index
- event.argument_raw64_hex:global for pool_pointer; pool for pool_count/pool_array; array for pool_entry; actual resolved owner for owner_field; bound NPC fixture handle for attr
- event.state_before:448-byte exact snapshot immediately before port mutation
- event.state_after_injected_mutation:present only on mutation probes
- final_state:snapshot after caller returns
- consumed:read counts by key
- helper_attempts/helper_writes:source-model diagnostics and separately checkable helper contract expectations; do not manufacture actual production observations from these values
- stop_reason:return-path diagnostic, not the original caller return ABI

A snapshot contains checker_hex, checker_sha256, count, cache_a8_14c_hex (164bytes), pending_pairs_hex (20bytes). For a split-state implementation reconstruct snapshots from the INITIAL immutable448-byte template plus CURRENT ACTUAL cacheSpan, ACTUAL all five pairs and ACTUAL count. Never insert expected mutable bytes. The caller changes no slot/owner/reset state.

The candidate need not expose helper observers or return stop_reason. Required actual checks are the full ordered observable_reads and full final_state. Candidate compact actual evidence can retain per-case hashes only after full in-memory structural comparison. For canonical read-event digest use UTF8 JSON sorted by object key ordinal, arrays unchanged, compact separators; equivalent to Python json.dumps(events,sort_keys=True,separators=(',',':'),ensure_ascii=False).

## Continuous state

linked_scenarios:first/between_calls/second. Run first from its input; then set ACTUAL count to0 only; run second with ACTUAL first output carried forward. Second.initial_checker_hex is an assertion, not a state injection.

chained_scenarios:calls array with common between_calls external_count_only_drain. The canonical four visits finish with counts5,5,1,0: first succeeds stages 1–3, second stages 4–8, third stage 9, fourth no change. A fresh buffer or cursor resume would be incorrect.

reset_scenarios:first/between_calls/second. between_calls.operation is original_full_reset_boundary or original_partial_reset_boundary. Invoke the actual already-closed reset on the actual first output, compare full boundary expected_state, then run second from that actual result. opaque_owner_raw64_hex is the NEW opaque owner token passed to full reset. The test input owner resolution remains an independent source chain; checker+1a0 is not read by slot6.

Full reset sets+146 WORD to2, eight other slot6 cache fields to0, slot/count to0, changes owner and relation finish as documented in RESET_SPEC; pending bytes are preserved. Partial reset preserves every slot6 cache, slot/count/pending. Reset modeling imports a copied frozen source write-set previously verified against original init closure, not production; verify_oracle rechecks all literal reset stores against current captured ASM.

## Tricky required behavior

1. No NPC null guard; owner resolution may return null and skip all 9 stages including NPC18a.
2. Two outer/inner flag reads, signed index/count bounds, index0 valid, global/pool loads precede negative-index rejection.
3. Stages 1/2 read cache before source;3–9 read source before cache. Injected cache mutation cases specifically detect inversion.
4. Stages 7/9 read once. Other 7 stages reread only on mismatch, then use the second value without comparison.
5. 6828 and682c low/high halves are independently sampled, including four moving raw values. Unsigned WORD comparisons for59–5c; signed WORD only61/69.
6. 61 signed raw32 /60 towardzero, then upper cap32000 only. No negative clamp.
7. Both double-pair selectors require count <= 2 although two physical slots remain at count 3. Order1d,1c and5f,60. Single-pair selectors allow0..4.
8. 70 caches all 32 bits while sending only low16; stable highword-different updates converge after one write.
9. Normal byte count 0..5 only. Invalid signed-negative counts and unreadable original pointers are excluded, never recast as safe native rejection. Any NEW guards must be labeled engineering differences.

## Verify

python3 -B oracle/verify_oracle.py

This checks all 414 calls with the independent replay and model regeneration, chained actual-state requirements at the fixture level, frozen reset literal stores, and dual artifact integrity when the manifest is present. PASS is a source-oracle result, not production or Host runtime verification.
