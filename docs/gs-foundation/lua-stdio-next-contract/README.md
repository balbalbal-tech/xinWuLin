# Next stdio initialization contract

The smallest useful contiguous slice is `_OUTPUT`, `_STDIN`, and `_STDOUT`: enter at f992f0 and stop at f9935c before stderr is loaded. These three calls reuse the proved wrapper and setter, add the real 2→4 userdata bucket case, and exercise positive lookup of the already owned input/output userdata. None needs a global node rehash. `_STDERR` is the next separate boundary: its key placement exhausts the64-node table before the pending userdata value is copied.

This deliverable is static analysis only. It contains no runtime implementation, .NET run, resource creation, or native execution. The accepted first-input revision2 and its predecessor remain frozen. The reviewed byte-level source dependency is identified by revision2 manifest SHA-256 `9f4d2c6f8046a732ece861add022384a75c68a5cb66d4a9c3f0f87ca43fc93f7`; the corresponding first-input publication is4ce319cfc936204cfdec90251dd59cd5fa742566.

## Actual caller, parameters, and alias conditions

Each call passes `(L, original control payload view, FILE* value, name)` to f97815. L is reloaded from `[rbp-0x28]`; the same original payload view comes from `[rbp-0x20]`. The wrapper reads payload+8 at f97831 and passes the resulting tag6 to f85b60 at f97842. It then calls the existing global setter f86223 at f97855. It does not read, write, or close a stream.

| Binding | Name source | FILE load | Wrapper call | Return boundary |
|---|---|---|---|---|
| `_OUTPUT` | `*[1c1e068] =1580787`, bytes `5f4f555450555400` | f992f7 GOT1e8b408, f992fe dereference | f9930f | f99314 |
| `_STDIN` | direct1580b78, bytes `5f535444494e00` | f99314 GOT1e8e008, f9931b dereference | f99333 | f99338 |
| `_STDOUT` | direct1580b7f, bytes `5f5354444f555400` | f99338 GOT1e8b408, f9933f dereference | f99357 | f9935c |
| `_STDERR` | direct1580b87, bytes `5f53544445525200` | f9935c GOT1e8b7c8, f99363 dereference | f9937b | f99380 |

The imported stdin/stdout/stderr symbols are addresses of FILE* variables. The second load obtains each variable's current FILE* value. Those runtime values have not been observed. The original source reloads them for every call; stable identity and distinct stdin/stdout values are conditions of the proposed finite NEW fixture, not inferred original-process facts. If stdout actually equals stdin with tag6, `_OUTPUT` would take the hit branch and would not trigger growth. If a variable changes before its alias call, a hit is not guaranteed.

The proposed normal fixture explicitly supplies a distinct, real owned temporary output resource and stable input/output mappings for the three calls. `_STDIN` then reuses exactly the input header already assigned to `_INPUT`; `_STDOUT` reuses exactly the output header assigned to `_OUTPUT`. A matching hash alone is insufficient. f8f003/f8f007 compares the complete payload identity before f8f011/f8f013 reads and compares the tag. Requested−1 is checked only afterward at f8f018. A tag6 hit returns the existing header at f8f01e and skips allocation, insertion, count/charge updates, resize, and the miss-only tag store f8f05d.

The caller still writes the returned header to its previously captured stack destination at f85bcd, writes type0 at the independently reloaded current top at f85bd8, checks the actual limit, and increments top at f85c12. Global assignment copies the true userdata TValue and performs the captured pop at f8626f. No payload view or new stand-in object may be returned for an alias.

## The actual2→4 bucket operation

The accepted first-input state holds control+input: count2, size2. A distinct stdout miss allocates another40-byte external header with length0, mark0, nextNULL, and initial tag0. It borrows the output identity and adds37 to source b0. Insertion at f8ecb9 computes `uint32(pointer >>3) & uint32(size−1)`, stores the old head into output.next at f8ecec, publishes output as the head at f8ed0a, and increments count to3 at f8ed1d. The unsigned count/size comparison f8ed34 now takes the growth path. Size2 is within the cap; f8ed49 supplies4 to f8eb3a.

The resize allocates32 raw bucket bytes at f8eb67, then writes each of four NULL slots individually at f8eb86. It visits old bucket0 and then old bucket1, following each actual chain. Before any link rewrite, f8ebc7 saves the current object's original next. Since the receiver is the userdata bucket, the hash input is its actual payload identity at+8 (f8ebea), followed by SHR3 and the DWORD mask with3. f8ec19 writes node.next from the selected new head; f8ec2e publishes the node as that head. f8ec35 follows the saved old next. The old bucket array is released only after both old buckets are exhausted at f8ec6a. Source b0 then gains16 at f8ec96, size becomes4 at f8eca4, and the new bucket pointer is published at f8ecae. The new external header stays tag0 until the miss returns to f8f05d, which writes tag6.

Neither a fixed three-node order nor a string hash is valid. When all three identities share both low hash bits, the pre-growth chain is output→control→input, and the new chain becomes input→control→output. Other residues split across four slots. The static model enumerates all64 combinations of the three low-two-bit residues and verifies traversal order, saved-next behavior, unique identity retention, and subsequent positive alias lookups. These are symbolic residues, not fabricated resource addresses.

Old bucket views become invalid at f8ec6a, before the source charge/size/pointer stores. The partially filled new array and all three bodies must remain independently owned even if a link or owner becomes unavailable. Logical resource revocation must stop any later use of that identity, preserve the actually reached prefix, and leave final physical cleanup to the actual owners. No original GC/EH or source accounting rollback is supplied.

## Global insertion and next real barrier

Starting with the accepted full64-slot graph and firstfree12, independent key placement gives:

| Key | Main / resident | Actual destination | firstfree afterward | Value effect |
|---|---|---|---|---|
| `_OUTPUT` |17 / rawset |12 |8 | output header |
| `_STDIN` |41 / usepack |8 |7 | same input header |
| `_STDOUT` |6 / _ERRORMESSAGE |7 |2 | same output header |
| `_STDERR` |58 / rawgetglobal |2 |0 | remains nil at the rehash call |

All four insertions take the already proved chain insertion branch. None relocates a userdata node. For the proposed first three calls, `_OUTPUT` is already interned by reference ID2; only `_STDIN` and `_STDOUT` add strings, charging43 and44. No string bucket growth occurs (count80→82 inside size128). The global table's existing userdata reference backing is reused.

For raw10000 with distinct stable input/output identities, the three-call endpoint has source b0=171335 (171195+37+16+43+44), userdata count3/size4, top1, strings82, closures60, global non-nil values63, and firstfree2. `_INPUT`/`_STDIN` share one object; `_OUTPUT`/`_STDOUT` share a second; the control object remains separate.

`_STDERR` would write its key into node2, then the firstfree scan reaches occupied node0 and calls rehash at f8fb7a. Node2's value remains nil and the stack still holds the pending stderr header at top2. f8f819 counts63 non-nil values, not64 keys. Since63≥64−64/4=48, f8f8c9 selects128 and f8f8e2 calls f8f587. To close this later path, the current fixed32→64/closure-only rehash must be extended to64→128 while preserving58 closure values, one string value, and four userdata-valued globals with their shared object identities and knownness. That is a separate dependency, even if stderr aliases an existing resource and creates no new userdata body. A distinct stderr would make count4/size4, so it would not itself resize the userdata bucket.

After `_STDERR` completes, f99393 builds a separate nup1 closure for f979e5 and f993af registers it through f9020f using tag6 and `gc`. Neither the callback closure/registration nor its body belongs to the proposed three-call slice.

## Smallest implementation proposal

Three existing files from the accepted revision2 are the proposed minimum shared scope; exact before sizes/hashes are in `contract.json` and `reviewed-dependencies.json`:

1. `New_TemporaryInputOwner.cs`: preserve the current public input contract and its allocation-failure fixes; add the minimal common resource-group/lease facility required by a distinct typed temporary output owner. A new output provider must create and own its own real temporary FileStream and pin, not reinterpret an input resource or supply a numerical FILE pointer. Existing input construction must retain its behavior.
2. `Recovered_StdioUserdata.cs`: retain the old first-input entry and stop; represent and release both actual external objects independently of bucket links; add the finite2→4 operation and positive-return branch, exact lookup/tag order, multi-object ownership and budgets. Keep pending operation admission and the repaired preparation ownership transfer.
3. `Recovered_StdioInputInitialization.cs`: add only the internal same-startup successful-f992f0 continuation proof/borrow. The old public prefix still stops there. The continuation must derive the input resource from its real owned userdata lease, so an already released original caller lease is not mistaken for the surviving object lease.

A new finite compositor can handle the three actual names/calls and reuse the existing global lookup, chain placement, userdata TValue copy, string intern, captured-pop and storage cleanup. `Recovered_UserdataValue`, `ColdStorage`, common fresh-table/relocation/rehash, string/reference storage, and old closure/Capture paths need no change for this slice. New provider/compositor files can carry the new typed output wrapper without widening old public entry domains.

Two owners introduce a real synchronization dependency. Holding only the output gate while reading an input address is insufficient: input revocation could occur between that read and hashing. The minimal proposed solution is one verified resource-group gate shared by the actual input/output owners. Each retains its own resource, pin, revoke state, and borrow count; host Dispose takes only that group gate and never a receiver lock. All mapped identities used in a source step or lookup belong to that same verified group, so liveness/read/hash/writes serialize with either revocation without an opposite lock order. A mismatched receiver or resource group must fail before source effects. This is a NEW coordination rule, not a recovered native address or ownership fact.

If exact two-element external ownership storage is used, its actual growth is8→16 tracked bytes with both arrays held at the allocation/copy boundary. Each new external body still needs40 raw +40 knownness +8 lease-slot bytes. A four-slot bucket costs32 raw +32 typed heads +4 knownness=68 bytes, with the old34-byte bucket simultaneously held:102-byte bucket peak. Under this finite storage plan, the receiver's normal additional tracked backing would be96 for the output body/owner slot +34 net bucket growth +86/88 for the two interned aliases =304 bytes. Actual implementation must charge all reached arrays and any different storage choice; these are tracked backing counts, not total CLR memory or source b0. The output provider's real pin backing is separate. Controlled low-two-bit tests may need a larger identity backing than the input provider's24 bytes; this must be real allocated storage with bounded offsets.

Implementation and creation of the new output resource are pending the receiving task's next scope decision. This contract does not open stdout, create a temporary output, or expand the accepted input resource execution scope.

## Required finite acceptance

- Actual distinct temporary input/output resources, same verified receiver/group, independent borrow/revoke/physical-close lifetimes, wrong-group rejection, and zero content I/O during initialization
- Both revocation orders with no deadlock, including revoking the old input while output is being inserted or rehashed; no cached address used after revocation
- Actual2→4 old/new arrays, all four NULL writes, old buckets0→1, saved next before each rewrite, both same/split bucket shapes, and the exact old-release/charge/size/pointer/tag order
- Allocation failures for lease, result/operation, owner-reference growth, external body, and dual buckets; preserve real prefixes and the previous revision's repaired cleanup behavior
- Positive `_STDIN`/`_STDOUT` hits return the original headers and skip body allocation, mark/tag rewrite, count and source body charges; exact stack/global/pop effects still execute
- Complete64-node model, key hashes/destinations/free scans, shared header identities, source b0171335 and unpromoted padding knownness
- No silent userdata relocation or64→128 continuation; stop before stderr setup at f9935c
- Existing first-input62/1594 path and the actually affected lifecycle/storage suites retain their contracts; no unrelated historical recursive matrix

## Portable static verification

Run `python3 -B tests/GsFoundation.LuaStdioNextContract/verify-static.py --elf /path/to/SO2GameSvrD.unpacked.elf --foundation /path/to/4ce319c-source --output /separate/scratch/verification.json`. The foundation supplies the11 explicitly hashed published source/evidence dependencies. The verifier contains its own ELF64 reader using only the Python standard library; it has no external reader, recovery-index, session-variable, SDK, or resource dependency. It verifies2080 exact bytes,13 calls, four imported-variable load pairs and C strings, all64 symbolic bucket cases, and256 projected global-node rows.

This revision preserves the original10-file contract at its previous frozen hashes and adds the reproducible verifier and its real result. The new verifier passed630 checks with the restored published foundation and the pinned ELF.
