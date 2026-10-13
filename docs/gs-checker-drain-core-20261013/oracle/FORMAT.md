# Independent checker scheduling oracle format v1

This fixture is derived from the static ELF/asm, before reading production C#.
It does not execute/emulate GS and does not implement any real slot getter/caller.
All slot state changes and direct-send events in scenarios are explicitly injected test boundaries.

Files:
- scenarios.json: source-derived normal-return control-flow expectations
- new_exception_boundary_cases.json: separate NEW managed-exception policy tests; no GS exception equivalence claim
- SOURCE_ANCHORS.json: exact source bytes and addresses anchoring the oracle rules
- verify_oracle.py: read-only source-byte, fixture, coverage and deterministic-regeneration check

scenarios.json fields:
- schema_version: 1
- source_elf_sha256
- event_vocabulary
- scenarios: array of named tests
  - id, category, equivalence_scope
  - state_before: slot integer; count_raw integer0..255; pairs_hex exact20 B little-endian physical storage; cache_marker exact8 B hex test sentinel at+0xa8
  - boundary_input: owner_link signed32; npc_resolves boolean; injected_slot_effects; dispatch_raw_return_code
  - expected: ordered events; state_after; completion

Injected slot effects are test harness behavior, never a recovered GS slot implementation:
- slot_after_return: optional override, used only to prove tick re-reads slot after its call
- count_raw_after_return: optional injected raw count byte
- pairs_hex_after_return / cache_marker_after_return: optional test sentinel writes
- direct_send88: optional event injected inside ExecuteSlot, before SlotReturned
- raw_slot_return_code: an ignored native-result witness; a void managed boundary can record it only in its test trace

State at Dispatch34 contains the advanced slot and uncleared count. Its active_pairs_hex is exactly the first 4*count bytes. ClearPending changes only count_raw. No event in this fixture performs network I/O, emits a real packet or requires a caller-specific getter.

Event vocabulary:
ReadOwnerLink, ResolveNpc, ExecuteSlot, InjectedDirectSend88, SlotReturned,
AdvanceSlot, Dispatch34, DispatchReturned, ReportExcessPending, ReportReturned, ClearPending, ReturnSkipped, ReturnCompleted.

Signed-byte branch tests include raw6/127 (positive overflow: log then clear) and raw128/255 (negative: no dispatch/log, then clear). They inject no append-helper execution and make no claim that corrupt counts are safe helper inputs.

The top-level storage_template_hex is a448 B deterministic test buffer. Overlay slot_i32le at+0xa0, cache_marker8 bytes at+0xa8, pairs20 bytes at+0x1a8, count_raw1 byte at+0x1bc. Expected snapshots include SHA256 of the entire final/observed buffer, so untouched gaps and physical inactive pair slots are checkable. Every byte outside those explicit injected/state mutations must retain the template value.

Event names are fixture names, not production API requirements. A test bridge can translate them into callbacks and state observations; never alter production semantics merely to match spelling. Numeric return codes on injected boundaries are ignored by the recovered scheduler. They are not receipt, ACK, filtering or transmission-success claims.

The bridge must compare actual observations, not reconstruct a passing actual trace by copying expected events. ReadOwnerLink, ResolveNpc, ExecuteSlot, Dispatch34 and ReportExcessPending are directly observable boundary entries. SlotReturned, AdvanceSlot and ClearPending are source-stage assertions: validate their state through the next observed boundary and final buffer. The fixture does not require production event hooks. A raw return code on a void delegate is test metadata for an ignored-result scenario, not a reason to change that production delegate into a success-returning API.

Source-control-flow mutation cases intentionally alter slot inside the injected executor. They prove the source reload instruction and route selection order, but do not assert that any of the ten original slot implementations actually changes slot.
