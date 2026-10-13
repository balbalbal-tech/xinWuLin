# Frozen source-first ten-slot checker composition contract

Status: independent oracle and API contract only. No composition production has been inspected, implemented, compiled or executed. Existing, already reviewed component sources were read solely to establish compatible API and assembly ownership. Expected bytes come only from pinned source-derived models and raw fixture inputs. Original GS/ELF is neither executed nor CPU-emulated.

## Scope and state ownership

One composition instance borrows the exact 448-byte storage already held by its persistent New_CheckerRelationBinding. It does not allocate a second checker, count, pair list, cache dictionary or reconstructed relation list. A canonical arena may explicitly be shared between checker bindings. Recovered_RecordStore and Recovered_RelationState are object identities which may also be shared; expiry erase must immediately affect another entry/checker.

The 448 bytes are a managed projection, not a native executable C++ object. Bytes 000..09f remain opaque method-table reservations; the constructor's ten default methods are represented by a fixed managed switch. Arbitrary member-pointer tables/virtual adjustments, original pointer dereferences and dynamic table/global rebindings are outside this scope.

- +a0 signed32 slot; +a4..a7 padding
- +a8..14b shared scalar cache; +14c..14f padding
- +150/+158/+160 opaque begin/finish/capacity tokens, 132-byte canonical entry stride
- +168..17b ten slot9 WORD caches
- +17c..19f eighteen broadcast WORD caches
- +1a0 bound owner token, distinct from the NPC's independently resolved player owner
- +1a8..1bb five physical type16/value16 pairs; +1bc native BYTE count; +1bd..1bf padding

All source reads are on demand, same-width reads from a shared IRecovered_CheckerRawMemory, owned only by GsFoundation.InplaceAttributeCallers. No pre-resolved NPC/owner, difference value, relation value or ready-made packet is an input to the composition API.

## Exact tick sequence

1. Existing CheckerDrain borrows the same 448 bytes, validates shape, and calls routing.Recovered_ReadCheckerOwnerLink. It reads bound owner and signed owner+2fc. Negative link returns all bytes unchanged, including pending.
2. routing.Recovered_ResolveCheckerNpc independently rereads bound owner, reads owner+178, GOT[1e8e4c8], global+12a9e8, then the signed NPC-pool leaf. Negative index precedes pool count/table reads, but follows GOT/pool-pointer loads. Missing NPC returns all bytes unchanged before slot/count checks.
3. Dispatch exactly one true caller for old slot. Default source mapping is 0=5318ce, 1=52fc68, 2=52ff94, 3=5302f8, 4=5305e0, 5=530a04, 6=530fb6, 7=53159a, 8=5317c6, 9=5317d4. Only slot8 is an empty body.
4. A helper capacity refusal ends its caller normally; already committed prefix survives. No fairness cursor or continuation index is invented. Slot7 emits each real 13-byte 88 synchronously before returning, while checker slot is still 7 and original pending is intact.
5. The unchanged drain rereads slot after caller return, writes increment, wraps 10 to 0. It reads signed BYTE count. Count1..5 calls routing.Recovered_Dispatch34FromChecker with the borrowed active pairs and the SAME resolved NPC.
6. Route uses NEW slot==1, hence old0 -> 1 uses whole AOI; old9 -> 0 and old7 -> 8 use self. Fresh GOT[1e8c9e8]+2950 supplies command identity even on self/filtered paths.
7. True 34 builder reads raw DWORD NPC+8 before copying active pairs, calls the real S2C34Encoder, then routes. AOI is the explicit whole64844a(command, sameNPC, mutable packet, length,100) boundary. Self does flag; whole-owner (own flag); first owner+178 exactly-zero gate; fresh global/sender capture; second whole-owner; second owner+2fc with no new null/negative gate; captured sender.
8. Normal builder/boundary return is not delivery success. Drain rereads signed count, reports >5 at the existing diagnostic boundary, then writes only +1bc=0. Stale 20-byte pairs and all cache/padding remain. No catch/finally clear, rollback, retry, ACK or flush.

## Real callers and shared helper semantics

Slot0 uses the existing real caller through Recovered_Slot0RawMemoryAdapter. Its order is 0,1,3,2,4,5,6,8,7,9..17; packed/flag/VIP values are calculated from raw source fields. Only indices8/9/10/13 dirty-reread; 0/16/17 compare low16, other stages compare signextended WORD to full32. It uses the already-frozen default 18-entry helper table. Native table-pointer/table reads remain a static default-table boundary, not invented raw callbacks.

Slots1..6 call Recovered_InplaceAttributeCallers.Recovered_RunSlotN with checker.Span, npc.Address and shared raw memory. Original old int-count APIs remain independently covered, but are not used to copy count into/out of composition. Each helper commits BYTE count at its real source write point. Scalar dual-pair requires strictly more than 2 free positions; three-pair strictly more than 3. Cache and count never wait for the end of a slot.

Slot9 calls routing.Recovered_RunSlot9, which invokes the real slot9 caller and real default indexed helper. It enumerates only0..9. The independently callable helper's inclusive index10 writes +17c, aliasing broadcast index0; this does not authorize an eleventh slot9 attribute read.

The scalar 531ff6/selector0f signextended32 QWORD and true slot1 53326c full64 QWORD share +a8. Full64 high bits change the cache even when no corresponding bits appear in the low48 wire fields.

## Slot7 source route and logical relation boundary

Use the existing BoundSlot7RelationCaller with the same binding/record store/relation state. Its name lookup, signed-index pool, identity equality, signed32 pair key without low-word masks, unsigned override lookup, signed64 expiry/read-clock/erase, directional fallback, zero-to-one normalization, signed-negative cache skip, signed-byte name hash, immediate cache commit and actual 13-byte encoding all run unchanged.

The new narrow IExternal_BoundSlot7Route adapter must read signed owner+2fc via shared memory, and each ReadSender130b20 must read GOT[1e8e4c8] then global+130b20. Return null for zero only at this existing sender-gate abstraction; for nonzero return a synchronous delegate capturing exactly that sender identity. Delegate invokes the same IExternal_CheckerRoutingBoundaries.DirectSender130b20(sender,link,packet,13). Do not capture sender at construction, reread inside the already-captured delegate, substitute singleton identity or queue packets.

RecordStore/RelationState are the already-proven stable logical representation, not reconstruction of every native std::map/tree node or corresponding GOT load. That boundary is explicit: no claim of machine-load trace equivalence for logical relation operations. INew_Slot7Observer exposes actual operation/state snapshots and never supplies results. It is diagnostics only and must not affect normal control flow.

## Reset and lifetime

FullReset(owner) calls the existing Recovered_ResetDataState on the binding's same Memory.Span. It preserves method reservation, holes/padding/stale pairs/canonical arena and capacity; writes owner, slot/count0, exact scalar reset set with +146 WORD=2, all indexed/broadcast caches0, and finish=begin. A subsequent real slot7 therefore sees no active entries without clearing/rebuilding the arena.

Notify0eCache calls existing Recovered_ResetNotify0eCache. Exactly31 distinct offsets/32 stores, including repeated+d4 and broadcast+17e/+180/+18c; preserves slot/count/pending/+a8/header/owner/arena and other caches. It does not force a zero-valued source to become dirty.

No InitializeDataState on a live allocated binding. Constructor/binding validation is a NEW representation guard, not a recovered tick write. All operations serialized/synchronous; no retained spans, reentry, concurrent access or alias mutation in normal domain.

## Evidence and observation domains

Normal stable fixtures supply raw sparse byte memory, canonical initial checker/arena bytes and logical record/override state. Explicit between-tick input changes are upstream fixture edits, not invented GS actions. Every raw read and every send/AOI callback carries complete snapshots of ALL checker448 buffers, ALL canonical arenas, and record/override/clock state; each send includes full bytes, length and route identities. Step results compare complete final state. Private encoder stack stores are not observable.

Instrumentation is in separate gzip files. Read tapes change only selected raw read answers, exercise required rereads/captured identities and inject managed read faults. Faults retain their actual prefix and are not original C++ exception/UB equivalence. Signed malformed counts use the genuinely empty slot8 path only; no helper corruption-safety claim. Null owner cases for0/5 retain source prefix before NEW dereference failure, while6 retains its original whole-slot null-owner return.

Source internal helper stores are independently proved by existing byte-helper/IL suites. The composition fixture observes real boundary prefixes, not artificially appended helper-write events. It cannot claim each machine-store was independently observed without extra real instrumentation.

## Validation requirements for subsequent implementation

- Freeze is immutable before composition source review. Do not change expected output to accommodate an implementation/API.
- Harness loads inputs only to create raw storage/records. It must not apply oracle event snapshots or precomputed packets to production state.
- Compare every full state/read identity/value/send packet, not just hashes/PASS strings or pair counts. Relation observer may normalize opaque record handles to the input string tokens, but must not reconstruct expected values.
- Run all102 composition cases plus existing affected component suites in one serialized offline SDK window; this directory has used no SDK.
- Compile semantic mutants for fake/incorrect slot dispatch, copyback/shadow count, deferred88, wrong route, cached sender/owner, missing flag reread, slot9 eleventh item, broken reset binding and per-checker override clones. Demonstrate fail-closed missing/empty/truncated/changed fixture and altered actual controls, then final restored PASS.
- Validate source and assembly type owners and compile references, including byte-helper overlay precedence. Existing component PASS does not constitute composition PASS.

Not included: AOI internals/modifier table/fanout, installed sender/socket/client, Host/NEW32/36, GS-to-jian2Code translation, mutable default globals/table, arbitrary ABI method tables or native runtime behavior. No Git/Library publication is made by this work.
