# Composition fixture and actual protocol v1

Two disjoint groups:
- source.inputs.jsonl.gz and source.expected.jsonl.gz: normal-stable only
- instrumentation.inputs.jsonl.gz and instrumentation.expected.jsonl.gz: read-tape-probe, new-boundary-probe, scheduler-only-extension

Each file is deterministic gzip (empty filename, mtime0); each decompressed line is one JSON object followed by LF. Gzip and decompressed hashes are both pinned. Never persist large decompressed expected files. Input files do not contain expected outputs; production harness must only consume input rows and independently emit actual rows.

## Input row

- id: unique string. class: normal-stable / read-tape-probe / new-boundary-probe / scheduler-only-extension
- observe_relation: true. Enable the existing INew_Slot7Observer and record its real callbacks; do not drive behavior from observer output.
- checkers: ordered records {id, arena, generation, hex}. hex is exactly448 bytes. generation is hex unsigned64. Own one byte[] per checker and bind it once. Multiple checkers may name the same arena.
- arenas: ordered records {id, begin, generation, hex}. begin is 0x-prefixed opaque hex unsigned64; generation is hex unsigned64. hex contains capacity entries, each132 bytes: left64/right64/cache raw32LE. Constructor initial canonical copy is allowed once. Both active prefix and allocated capacity are in checker header; inactive bytes remain observable.
- relation_state: {name_index:[{name,index}], pool_limit, pool, records, overrides, clock}. name is raw NUL-prefix hex (may include explicit NUL and suffix); index and pool_limit carry raw/signed32 semantics. pool is ordered opaque record string handles or null; records maps exactly those handles to {key_field,default_relation} raw32 values. These fixtures use decimal opaque handles101,102,103; using the corresponding ulong internally is allowed, but output observer record identity must normalize to the original string handle. overrides:[{key,value,expiry}] uses unsigned32 key/value and signed64 expiry, clock is signed64. Supply one shared actual RecordStore/RelationState to every checker. Never precompute lookup/relation/hash results.
- memory: nonoverlapping sparse segments {address,hex}; address is 0x-prefixed raw64, hex is bytes in increasing address order. Reads must check all requested bytes exist, preserve exact width and calculate raw unsigned value little-endian. Source addresses are opaque identities; no original process memory dereference.
- boundaries optional: direct_return default0; direct_throw/aoi_throw/diagnostic_throw bool; optional aoi_packet_patches is inherited source-boundary format, not currently required by this corpus.
- read_tape optional: ordered entries {read_index,address,width,value_hex? or fault?}. read_index is global1-based raw-read index across all operations/checkers in this case. width is BYTES (1,2,4,8); address exact; value_hex is numeric unsigned hex, not little-endian byte text. A matching read MUST verify address/width, consume exactly once, return override or raise the specified managed fault. Other reads use sparse memory. Exhausted/unmatched/unused tape is an error. These cases are expressly instrumentation, not stable source-equivalence.

## Input operations

Only kind=tick invokes the production composition RunOnce. Every operation selects checker by checker property, otherwise retains prior selection (initial first checker). State is NEVER recreated between operations.

- tick: one real RunOnce, not all10 slots. Result is NegativeLink/MissingNpc/Completed or a mapped NEW fault.
- full_reset: production FullReset with owner (0x hex64)
- partial_reset: production Notify0e
- indexed_helper: separately call real Recovered_Append5330c8DefaultGlobals(0x72 + index,raw32 value,checker.Span). Includes index10 alias test. Its return is int0/1.
- scalar_helper: separately call named real helper (this corpus531ff6/selector15) with selector and numeric raw32 hex value; return int0/1.
- set_active: BETWEEN CALLS fixture edit finish=begin+132*count, through persistent shared bytes. Does not replace arena or reset caches.
- checker_patch: BETWEEN CALLS fixture bytes patches [{offset,hex}]
- memory_patch: BETWEEN CALLS raw memory bytes patches [{address,hex}]
- set_clock / set_default: BETWEEN CALLS upstream logical fixture edits using value and optional record string token

Fixture setup/edits are not source tick actions. For these edit operations return=null and events=[], but after snapshot is always present. FullReset/partial_reset also return=null/events=[] because internal stores are not fabricated observable callbacks.

## Actual output row

Exactly {id, steps:[...], after:State}.

Step {index,kind,checker,return,error,events:[...],after:State}. index is0-based. error null on normal return. return as above or null. No expected path/row is needed to emit this data.

State = {checkers:{id:448-byte-lowercase-hex,...}, arenas:{id:all-capacity-lowercase-hex,...}, relation_state:{...}}. Always all checker buffers, all arenas, and full logical records/name-index/pool/overrides/clock. Array order is input order except remaining overrides naturally preserve the given unsigned-key order. JSON object key order is irrelevant. Canonical arena bytes come from actual Arena.Bytes, not initial input caches.

Read event = {event:"read",read_index,address,width,value_hex,state} or fault instead of value_hex. Snapshot is captured BEFORE the raw read returns/throws. address is 0x +16 lowercase digits; value_hex exactly2*width lowercase numeric digits. Width bytes, not bits. Do not snapshot at end of slot; it must show the live prefix already committed by earlier helpers. Every raw callback increments read_index, including routing/sender/flag reads.

Direct event = {event:"direct130b20",sender,link,packet_hex,length,state,return_int} on normal return. sender is0x +16 lowercase digits; link signed32. When throwing, fault:"NEW_BOUNDARY_THROW" is present and return_int absent. The snapshot/packet are captured inside the actual synchronous boundary before return/throw. Both88 and34 use this SAME event kind and captured sender identity; opcode distinguishes them. Do not synthesize a direct event from a slot7 observer send13 callback.

AOI event = {event:"aoi64844a",command,npc,budget,packet_hex,length,state}; command/npc raw64hex, budget100. Throw adds fault:"NEW_BOUNDARY_THROW". This callback is a whole64844a boundary only and is not AOI fanout success.

Diagnostic event = {event:"excess_pending",signed_count,state}; throw adds fault:"NEW_BOUNDARY_THROW".

Relation observer = {event:"relation_observe",values:[operation,...actual callback arguments],state}. Captured at each actual existing observer callback, including cache commits/expiry erase. Normalize record handles only to fixture opaque string tokens, names to lowercase raw hex, nullable values to null; booleans remain boolean; raw keys/cache/hash remain unsigned32 numeric; links/clock/expiry signed where defined. This is separately labeled instrumentation accompanying normal actual logic, not native-machine read trace. Expected source-trace values have been independently reconciled with all234 old binding cases.

## NEW faults and domain handling

Raw reader throws a distinct harness exception with fault marker from read_tape or NEW_UNMAPPED_READ for absent sparse bytes; source_model expects the read event first. Direct/AOI/diagnostic throw a distinct harness boundary exception after recording the callback. Harness maps these exact exception identities, not an arbitrary exception to a expected row value.

The source-derived null-owner stage probes expect NEW_NULL_OWNER_DEREFERENCE. Implementations may trap null-base via existing caller guard before a raw callback; map the verified existing null-base exception type/site to this diagnostic only. Unexpected exceptions must fail visibly, never be blanket-converted to the desired expected marker. Slot6 unresolved owner is a normal return, so error remains null.

Slot8 abnormal count values are a scheduler-only extension and must never be passed through append-helper safety claims. Outer negative-link probes may retain invalid slot/count because the source gates precede those checks.

## Offline comparison

verify_oracle.py authenticates freeze/dependencies, independently regenerates expected by source-only model, checks full semantic JSON rows, and optionally compares actual files via --actual-source and --actual-instrumentation. An actual file may be plain JSONL or gzip by .gz suffix. Missing/empty/extra/duplicate/reordered rows and mismatched state/events fail closed. It never treats a program's PASS text as actual evidence. Source fixture integrity must also be verified before the production test process runs; then keep actual separate from fixtures.
