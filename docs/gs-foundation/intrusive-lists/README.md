# Original intrusive-node and dual-sentinel list operations

This module implements eleven finite, source-backed function entries as actual managed nodes and links. Fresh construction, traversal, insertion and unlinking are executable. Native allocation, virtual destruction, gameplay effects and region bookkeeping are outside this module.

Original input: the statically decoded `SO2GameSvrD.decoder-verified.elf`, 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No original executable, library or script was run. [Exact bytes](evidence/elf-witness.json) and [selected instructions](evidence/selected-instructions.asm) cover all implemented bodies and the cited callers. The latter omits misleading nearest-symbol-plus-offset annotations.

## Names and source layout

The dynamic symbol `_ZTV5KNode` identifies a 32-byte vtable at `0x1c20bc0`. The constructor loads its address via the `R_X86_64_GLOB_DAT` relocation at `0x1e8a8e8` and adds 16. This proves the `KNode` virtual type. None of the eleven implemented entries has an exact exported method name. The container's original class name is unproved; it is called `Recovered_DualSentinelList`, not attributed to a guessed C++ class.

For a node, offset `+0` contains the source vtable address point, `+8` the forward link and `+0x10` the backward link. The list contains two 24-byte nodes: head at `+0`, tail at `+0x18`. Its normal construction calls KNode construction twice, then assigns `head.next = tail` and `tail.previous = head`. The two outer links remain null. This is not a circular sentinel list.

Managed references preserve object identity without fabricating original pointers or ABI-sized storage. `SourceVirtualType` is metadata only; there is no callable vtable. `HeadAt00`, `TailAt18`, `LinkAt08` and `LinkAt10` expose the proved relationships with no public link setter.

| Entry | Executable behavior | Calls in this body |
| --- | --- | --- |
| `0x4b9cc6` | Fresh KNode: virtual identity and both links null | None |
| `0x4b9cfa` | Fresh head then tail, then connect inner links | `4b9cc6` twice |
| `0x4f230c` | Return forward neighbor only if both forward link and neighbor's forward link are non-null | None |
| `0x4f23a8` | First member query via head | `4f230c` |
| `0xf5e1b6` | Return backward neighbor only if both backward link and neighbor's backward link are non-null | None |
| `0xf5e24e` | Last member query via tail | `f5e1b6` |
| `0x4d47dc` | Return integer 1 iff both links are non-null; otherwise 0 | None |
| `0x4d4770` | Insert candidate immediately before receiver | None |
| `0x4d4810` | Append through insert-before on tail | `4d4770` |
| `0xf5e1ee` | Insert candidate immediately after receiver | None |
| `0x4f2344` | Repair neighbor links then null both receiver links | None |

Both-link truth is a predicate on two pointers, not proof of native ownership or a complete validity check. `ManagedIsEmpty` is a convenience based on the proved first-member query; no independently named native `IsEmpty` method is claimed.

## Exact null, sentinel and mutation behavior

Next/previous suppress sentinels by inspecting the neighbor's outward link. They do not compare against a stored sentinel address. The first/last query therefore returns null for an empty list, and traversing past the last/first real member returns null. Detached nodes also return null in both directions.

Insert-before returns without writes if its candidate is null or the receiver's previous link is null. Insert-after returns without writes if its candidate is null or the receiver's next link is null. Thus inserting before the head, after the tail, or relative to a fresh detached node has no effect. These source no-op conditions run before managed candidate checks, even for an already-linked candidate or a zero-capacity list.

`0x4d4790..0x4d479b` loads and tests the candidate's forward link but has no conditional branch. That discarded TEST is **not** a native repeated-insertion guard. Neither insertion automatically unlinks a candidate.

On the supported mutation domain, exact pointer-write order is:

1. Before: candidate.previous = receiver.previous; candidate.next = receiver; receiver.previous.next = candidate; receiver.previous = candidate
2. After: candidate.previous = receiver; candidate.next = receiver.next; receiver.next.previous = candidate; receiver.next = candidate
3. Unlink: if previous exists, previous.next = next; if next exists, next.previous = previous; receiver.previous = null; receiver.next = null

Unlinking a detached node is idempotent. Unlink retains the managed node object, which can then be explicitly inserted into another list. No implicit destructor, callback, allocator release or game-state operation occurs.

## NEW managed safety and supported domain

Nodes are sealed, created through factories and keep their links private. A list owns its two sentinels permanently and owns each member only while linked. Detached nodes are held by their caller. Fresh nodes and valid list histories constructed through these APIs form the supported domain; arbitrary native memory graphs, one-sided corrupt nodes and native invalid-pointer faults cannot be imported.

Before a source mutation would write, the adapter rejects a sentinel candidate, self/repeated insertion, a candidate linked to another list, invalid reciprocal neighbors and budget exhaustion. It rejects sentinel unlinking. These are explicitly NEW safety rules: the original functions can corrupt such inputs and do not implement these ownership checks. Rejections preserve every existing link and membership count. The adapter never silently detaches or migrates a linked node.

`ManagedCount`, `ManagedOwner`, `ManagedIsSentinel` and the capacity are new bookkeeping, not reconstructed native fields. Default capacity is 65,536 member nodes; an explicit capacity in 0..1,048,576 is accepted. Two sentinel objects are additional. This is a logical node budget, not a byte-accurate CLR heap estimate. The module allocates no node for insertion. Snapshot allocation is bounded by current member count and returns fresh array storage; the elements remain live object identities. Snapshot traversal also rejects a count mismatch/cycle instead of hanging. Private links plus detached-candidate admission prevent cycles in supported histories.

The module is single-threaded or externally synchronized. It does not reproduce C++ allocation failures or exception cleanup. No thread-safety, concurrent iterator, native pointer serialization, payload fields, KIndexNode derived fields, removal-all, disposal or destructor behavior is implied. The earlier CharacterConstruction fresh-index snapshot remains a separate, unchanged constructor report; its type is not silently substituted into these links.

## Concrete caller evidence and integration boundary

Attribute constructor `0x60633c` calls the dual-sentinel constructor at `0x60648a`, `0x60649c`, `0x6064c0`, for child offsets `+0xa98`, `+0xac8`, `+0xb58`. These can reuse the fresh factory directly. The intervening child at `+0xaf8` has a different entry and is not inferred to be this list.

The region-construction entry `0x6cdbfc` calls the same list constructor for children `+8`, `+0x38`, `+0x68`, `+0x98`, `+0xc8`, `+0xf8`. Region code at `0x6cf064..0x6cf0a2` passes a character's `+0xf0` child into append at `0x4d4810`. At `0x6cf130` it calls unlink, then separately calls `0x6d85ac` at `0x6cf142`. That subsequent membership operation is not included; this module does not complete region entry/exit.

Likewise attribute removal at `0x606f8c` calls unlink and subsequently dispatches a virtual destructor at `0x606fad`. That destructor/effect path is expressly excluded, not replaced by an empty implementation. Fresh-list emptiness alone is not evidence that a containing attribute reset or destructor can be skipped.

## API and independent validation

Project: `server/GS/IntrusiveLists/GsFoundation.IntrusiveLists.csproj`  
Namespace: `Jianxia2.Server.GS.IntrusiveLists`

- `Recovered_KNode.Recovered_ConstructAt4b9cc6()` returns a fresh detached node
- `Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(...)` returns a fresh independent list
- Address-suffixed instance methods in the table implement the corresponding operations
- `ManagedCopyMembers()` returns a bounded membership snapshot

The project has only BCL references, no dependency on Lifecycle or the world scheduler, and no native imports. SDK output paths are set before SDK props, under repository-root `runtime/gs-foundation/intrusive-lists/{obj,bin}`. No generated C# is placed below `server` or `tests`.

With .NET 8 and Python 3 available, set `GS_ELF` to the fixed read-only ELF and run `bash tests/GsFoundation.IntrusiveLists/run-tests.sh`. All generated output goes to `runtime/gs-foundation/intrusive-lists/acceptance`; frozen evidence is not overwritten. No package inputs, credentials, worlddb data or native libraries are read.

Final acceptance: Release build with zero warnings/errors; **25 scenarios / 1,492,014 assertions**. Coverage includes 8,000 deterministic insert/unlink steps across three lists against a separate sequence model; forward/backward/sentinel queries after every step; atomic rejection cases; explicit detach/reuse; 8,192-node traversal and reverse unlink; snapshot ownership; API mutability and no-native/scheduler architecture checks. A separate Python sequence model checks 200 exported synthetic steps and their query results. The verifier performs **61 original-byte/symbol/call checks plus 600 independent model checks**, **661 total**. The original ELF was never executed. The compact [acceptance summary](evidence/acceptance-summary.json) records exactly these results. Attribute composition and a running region/world were not tested by this slice.
