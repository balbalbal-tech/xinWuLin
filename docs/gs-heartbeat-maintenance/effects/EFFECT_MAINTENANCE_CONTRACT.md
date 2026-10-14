# GS effect-maintenance: initialized-empty finite closure

Static-only analysis of `60cfde..60d975`, called by `5afb1a` when source frame&7==0. No original ELF execution, loading into a process, or emulation; no SDK or gameplay code changes. Fixed ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

## Result

This call is fully closed for **three currently established initialized-empty collections**, not merely an empty first effect list. On that exact path, **there are no persistent scalar writes, attribute writes, frame reads, owner lookups, allocations, frees, or callbacks**. Local helper construction/destruction and collection reads still occur. This conclusion is instruction-backed, not an assumption that unknown effects are absent. It does not close the remainder of `5afb1a`.

A is root+1c0. Collections in source order:
1. Intrusive list L1=A+a98=root+c58.
2. Intrusive list L2=A+ac8=root+c88.
3. Ordered tree/map M=A+900=root+ac0.

The local deferred-callback vector is not a fourth persistent collection: it is freshly constructed by this invocation and remains empty when L1 is empty. The first local helper is a single zeroed pointer.

## Actual source producers and empty representation

Root constructor at5a8fc9..5a8fd6 passes root+1c0 to60633c. Attribute constructor60633c calls:
-6063fa:6169fe(A+900), then61795a→619428→61b6e2 for tree initialization.
-60648a:4b9cfa(A+a98).
-60649c:4b9cfa(A+ac8).

List constructor4b9cfa first calls4b9cc6 on head L and tail L+18. That leaf installs each node's vptr and zeroes node+8 and node+10. Then4b9d2e writes L+8=L+18, and4b9d3a writes L+28=L. Thus empty lists are **two linked sentinels**, not an all-zero object. Current initialized empty invariant: head.next=tail, tail.next=null, head.prev=null, tail.prev=head; both sentinels exist and have valid lifetime. Emptiness is not an integer counter.

Getter4f23a8 calls4f230c. The latter reads receiver+8; null returns null. For nonnull next, it reads next+8; null also returns null. Otherwise returns next. For constructed-empty L this reads tail and tail.next then returns null. A corrupt or fabricated all-zero list can happen to return null but is not proven initialized state and must not serve as lifecycle evidence.

Tree constructor chain:6169fe→61795a→619428. Its allocator base61b6c8→61cc50 is an empty leaf.619428 initially zeros M+8 (32 bits), M+10,+18,+20,+28 (64 bits), then61b6e2 establishes M+8=0, M+10=null, M+18=M+8, M+20=M+8. M+28 remains zero. Here offsets are hexadecimal; M+8 is an embedded header node. The current empty tree invariant is root pointer null, leftmost/rightmost header-self, count0. Source begin/end use only M+18 versus address M+8, but valid ownership must establish the actual tree, not fake equality.

The subsequent attribute-constructor memset606530 clears only A[0..7cb], not these collections. This establishes actual construction emptiness. It does **not** establish perpetual emptiness after gameplay initialization, item/skill/effect installation or deserialization. The owner must retain constructor provenance and current mutation tracking, or supply current authoritative collection observations.

Known later list mutation entry points invalidate any cached assumption: the A+a98 path passes that list to60b7d0 at60b5bc, and60b6e8 passes A+ac8 to60b7d0 at60b721. Full effect admission is outside this finite closure; these are not claimed to be exhaustive producers. Never call them and retain an unconditional empty certificate. Never reset a populated list simply to enter this profile.

## Exact all-empty normal path

1.60cfff calls616f54 with stack helper rbp-b0.616f60 writes its sole pointer=0. No further use requiring cleanup occurs on the normal path.
2.60d00e calls616f6a with local vector V=rbp-d0. Chain616f6a→61821e→61a1b8→61c0c6→61cfb2. Final allocator leaf has no body effects.61a1b8 writes V+0=0,V+8=0,V+10=0. No allocation.
3.60d023 calls4f23a8(L1), yielding null by actual sentinel invariant.60d598..60d5a2 skips entire60d031..60d597 loop.
4.60d5b8 calls4f23a8(L2), also yielding null.60d7a4..60d7ae skips entire60d5c6..60d7a3 loop.
5.60d7b4 sets local index0.60d852 calls61706c(V), returning (end-begin)/24=0. Unsigned index<size fails, so no6170a6 element accesses and no4e03b2 deferred callbacks.
6.60d875 calls6170d0(M)→6186a8→61a4ce, returning M+18, which is address M+8.60d891 calls6170ea(M)→6186d4→61a4ce, returning address M+8. The61a4ce calls only copy a pointer into temporary iterator storage.
7.60d928 calls617104 comparing the two iterator pointers. Equality returnsfalse, skipping60d89f..60d913. In particular, no global-frame read and no61662e scalar reset occurs.
8.60d963 calls616f84(V), described below, then returns60d975. The native incidental return register is not a documented success boolean; caller ignores the value.

Persistent read footprint under constructor-empty state: L1+8 then (L1+18)+8; L2+8 then (L2+18)+8; M+18. M+8 is used as an address, not loaded for end(). No attributes, A+a90 owner pointer, global game-frame singleton, player, skill, or region need to be read by this exact empty path. Do not add unnecessary known-zero requirements for them solely for60cfde.

## Cleanup closure, including exceptional blocks

616f84(V):
-6182c6 returns receiver itself, used as allocator argument.
-Reads V.begin and V.end;6182d4→61a244→61c10c is an empty destroy-range leaf (no iteration and no stores).
-Normal616fe4 calls618238. That computes (V.capacity−V.begin)/24 and calls61a210. Because V.begin=null,61a210 skips61c0ea, so operator delete13543c0 is not called.
-6182b8 calls618204→61a1f6→61c0e0, an empty allocator destructor.

60d937..60d954 and616fbe..616fd8/618292..6182ac are exception-unwind landing pads, including44b828. They are not normal cleanup branches. The finite empty helper leaves above have no throw-producing allocator/external calls, so normal static closure does not require executing these landing pads. No claim is made that arbitrary memory corruption or hardware faults are safely caught.

## What must not be erased when a collection is nonempty

L1 body60d031..60d597 includes unsigned strict expiry node+2c<frame, source-root identity resolution, deferred-callback creation, removals, value resets, map erasure, skill/virtual checks, and notifications. First nonempty L1 is outside this finite profile; do not pretend it is a no-op merely because expiry is expected in the future.

L2 body60d5c6..60d7a3 independently does strict unsigned expiry, owner/player resolution, ten slot comparisons, possible scalar zero stores60d69a, map erase616f2e, effect notification710bfe, unlink4f2344 and virtual deletion. First nonempty L2 is likewise outside the profile.

The map tail is particularly important even if **both lists are empty**.61715c maps iterator node N to payload P=N+20.60d8ae reads signed DWORD P+8. If P+8>0, source reads DWORD[global1e8e4c8+1c] and tests P+8<=frame signed. Due entries call61662e(P+4), which unconditionally writes DWORD P+4=0 and P+8=0 in that order. No tree erase occurs. Thus two scalar writes are mandatory for every due map entry, even with no list effects. Unknown map state cannot be replaced with empty. Iteration increments via617126→44be98, an external tree-iterator leaf not needed by the empty closure and not claimed closed here.

Distinguish exact question answers:
-Only L1 empty: no whole-call closure.
-Both intrusive lists empty, map unknown/nonempty: no whole-call empty closure; map may have mandatory scalar writes.
-All three valid and actually empty: zero persistent scalar writes, proven by the complete normal path above.

## Implementation admission and regression requirements

Use one owner-backed current collection state tied to the same A/root lifetime as heartbeat. A public Boolean “no effects” or a default zero count is not evidence. Maintain three separate known/unknown and mutation states; unknown is unsupported. Source construction provenance is usable only while no intervening mutation invalidates it. Preserve source-ordered partial boundaries if execution already committed earlier heartbeat work; alternatively an upfront preflight is a declared NEW host policy, not a native rollback.

Suggested tests for a future implementation (not executed here): constructor sentinels produce null through two-level getter; first list empty/second populated fails finite admission; both lists empty/map nonempty fails finite admission; empty map begin=end uses self-header notnull; populated due map yields two writes rather than no-op if that profile is later implemented; positive future expiry does not clear; expiry0 and negative do not clear; equality expiry==frame does clear; true all-empty frames8,16 and uint32 wrap do not add scalar stamps; unknown collections never default empty; effect insertion invalidates empty evidence; changing A/root lifetime invalidates certificate. This call's empty result alone must not mark whole maintenance or heartbeat complete.

## Evidence and validation

EVIDENCE.json pins20 ranges with PT_LOAD file offsets, full raw hex, hashes, and disassemblies. extract_static.py re-reads original bytes as data, verifies pinned SHA256, disassembles using objdump, verifies every disassembled byte against raw mapped bytes, and checks4 instruction anchors. VALIDATION.json records static-only boundaries and explicitly says no behavioral implementation tests were run. Search disassemblies are supplemental and may start/end mid-function; all asserted finite helper ranges in EVIDENCE use proper boundaries.
