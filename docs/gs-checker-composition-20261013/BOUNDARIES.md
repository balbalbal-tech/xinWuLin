# Checker composition scope and ownership

This is an isolated source-derived checker composition candidate. It does not claim that all prerequisites have been published on a main branch.

## Production

Recovered_CheckerComposition borrows one stable Memory<byte> of exactly 448 bytes and constructs one persistent New_CheckerRelationBinding. Construction validates shape/header but writes no checker bytes. The creator owns the allocation and lifetime. The same raw-memory provider is passed to routing, slot0 and the original in-place slot1..6 callers. Slot9 is the original ten-item caller through the real whole-owner adapter. Slot7 operates the canonical arena and actual shared record/override state. Slot8 is the source-proven empty body.

One RunOnce calls the existing real drain and runs one fixed constructor slot. The method bytes in +0..0x9f are preserved as bytes; the fixed switch is not an implementation of arbitrary C++ member-pointer or vtable ABI. Both original owner/NPC early gates occur before the drain's slot guard. No global count/slot validation is inserted ahead of them.

The original drain performs post-caller slot reread, advance/wrap, signed count filtering, real 0x34 dispatch, post-builder count reread, diagnostic and count-only clear. No retry, rollback, finally cleanup, extra success boolean, packet queue, ACK or flush was added. Every normal slot7 0x88 is sent synchronously before slot7 returns and before the drain advances and constructs any 0x34.

Slot7's adapter performs each owner+0x2fc DWORD read and each GOT/global+0x130b20 QWORD pair on demand. Each returned delegate captures that read's sender identity; no singleton or NPC owner substitution is used. The unified DirectSender130b20 callback receives both 0x88 and self 0x34. Whole Aoi64844a remains an explicit external boundary in this first composition phase. The separately recovered AOI implementation is deliberately not connected here.

FullReset and Notify0e call the existing reset type owned by the Binding assembly. Full reset changes the same +0x158 finish to begin and leaves allocated arena bytes/cache/capacity intact. Partial reset leaves extent/pending/relation state intact. Multiple checker instances can share the same arena and/or RecordStore and RelationState intentionally; expiry erase is visible to the next entry and checker.

## Unique assembly owners

- AttributePackets: original raw pair, real S2C34 encoder, additive BYTE-count three-pair helper
- ScalarPairAttributeHelpers: additive BYTE-count scalar helper and old APIs
- IndexedAttributeHelpers: existing two real indexed helpers
- InplaceAttributeCallers: raw-memory interface and six actual original-source caller paths
- CheckerDrain, Slot0AttributeCaller, Slot9AttributeCaller, CheckerRouting: their existing types
- RelationVectorBinding: the binding/arena plus source-linked original Slot7RelationCaller and CacheReset types, exactly once
- CheckerComposition: only the new production composition type

Old slot1..6 caller assemblies are compiled separately only for regression coverage. No separately compiled Slot7 or CacheReset assembly is referenced. Reflection identities, actual PE metadata and source/response-file receipts are retained by verification.

## Evidence boundaries

Opaque addresses/tokens are never dereferenced as host/native pointers. The arena's 132-byte representation, identity generation, shape guards, managed read faults, no-reentry contract, and observer callbacks are NEW instrumentation or representation. Relation observer events describe actual managed callbacks, not every native map-node load or machine store. The private 0x34 stack-buffer store timing is not claimed; its complete final bytes and reached source-read/route order are checked.

Normal equivalence is serialized, stable readable source objects, count0..5 for appending callers, slots0..9, stable default indexed globals, default constructor table, and synchronous normally returning external boundaries. Fault tapes, raw-read substitutions, abnormal slot8 count and exception-prefix probes are separately classified instrumentation. No original GS process, emulation, Host, NEW32/36, Git/Library publishing, sockets, client consumption or original-GS-to-jian2Code translation was performed.
