# Frozen independent oracle interface

This is a source-contract reference model and self-check corpus. It is not original GS execution/emulation, a production implementation, or proof of Host integration. It was frozen before the reviewer read any slot5 candidate/production code.

## Base fixtures.jsonl

Each row is {case,expected}.

case has id, optional count (default0), optional sentinel (default165), optional state_hex for explicit448B initial image, optional cache_values [{offset:"0x106",bits:16,value:123}], inputs.

Default state is448 bytes initialized to sentinel; all18 slot5 caches then zeroed at their exact widths; count+1bc set to count. Existing physical pending slots retain sentinel. Inputs omitted default to zero, except resolver inputs default valid: npc_flag=[512,512], npc_owner_index=0, global_object=4096, global_pool=8192, pool_count=1, pool_array=12288, owner_entry=16384.

Each input can be a scalar (same value on each read), or a list consumed once per actual read. POISON / INVALID / missing list element makes a source-precondition failure. Attribute keys are attribute_ plus lowercase hex index without0x; owner_92a90 supplies the owner direct-read values. Values are raw bits except signed index/count interpretation at original resolver comparisons.

Source hooks are controlled test-only writes after source-read boundary observation and before returning its value: inputs.source_hooks [{source,ordinal:1,offset:"0x106",bits:16,value:11}]. They test read ordering; do not establish runtime concurrency support.

expected contains final_checker_hex (exact448B), state_sha256, count, all5 physical pending_pairs, sources, attempts, stop, stop_stage, invalid_source.

Real port event schema is {source,ordinal,bits,value,arguments,state_before_sha256}. Hash is taken immediately before returning/performing hook, from the complete448B checker representation. No internal stage field is required as dynamic evidence. arguments are [] for npc_flag/npc_owner_index/global_object; [index] for attributes; [globalAddress] for global_pool; [poolAddress] for pool_count/pool_array; [arrayAddress,index] for owner_entry; [ownerAddress] for owner_92a90. Values are width-masked raw integers, so negative signed index is recorded as its unsigned DWORD bit pattern. Ordinals restart at each caller invocation.

attempts and stop_stage are reference diagnostics only. Do not fabricate matching internal events or original bool returns in candidate traces. True ports/state plus static source review establish those portions that are not directly observed.

## linked_fixtures.jsonl

Each row is {id,initial_checker_hex,calls}. Initialize actual state once at scenario start. Every call contains before:{operation,owner}, expected_boundary_checker_hex, case:{inputs}, expected (same schema as above).

before operation is none, count_only_drain, original_full_reset_boundary, or original_partial_reset_boundary. Drain writes only count to0; it is an external test operation, not implicit slot5 behavior. full-reset owner is an explicit raw64 argument. Apply the operation to current actual state, compare entire boundary bytes, invoke caller, compare expected final bytes and real source events. Do not rebuild actual state from intermediate expectations.

## Reproduction

PYTHONDONTWRITEBYTECODE=1 python3 gs-slot5-readiness-20261013/oracle/build_fixtures.py
PYTHONDONTWRITEBYTECODE=1 python3 gs-slot5-readiness-20261013/oracle/build_linked_fixtures.py

Default commands only compare frozen fixture bytes. --write is an explicit oracle regeneration operation and must not be used to make candidate failures disappear. FROZEN_ORACLE_MANIFEST.json pins source/model/fixture identities; FROZEN_BASE_MANIFEST.json additionally records the earlier309-case freeze.

Canonical corpus has309 base cases and9 linked/reset scenarios with24 calls. No production imports; full state reference comparisons are in memory. There is only one copy of each JSONL corpus in this readiness directory.
