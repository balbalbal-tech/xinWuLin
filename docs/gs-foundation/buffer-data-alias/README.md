# Real KG_Buffer payload identity and synchronous borrowing

The new internal identity names the same actual managed KG_Buffer body already owned by `Recovered_KgBufferAllocator`. Its borrow exposes a Span over that body's actual byte array at payload offset 8 with its reported length. This is an alias, not a payload copy. `NewRead`/`NewCopyPayload` remain copy observations and never substitute for this identity.

`KG_Buffer.DataIdentity` caches one identity per real body. GetData identity and borrow acquisition do not increment the source reference count, allocate another payload array, change size fields, or transfer the buffer owner. An explicitly retained source reference keeps the original identity usable after another reference is released. The final source Release nulls that same body's backing through the existing actual cleanup. The identity keeps the body object, not a separate array; it then cannot borrow again. Allocating another buffer cannot revive it. Forced allocator disposal also invalidates identities.

A successful borrow holds the allocator's monitor and one NEW active-data-borrow registration. At most one mutable data borrow may be active per allocator. Mode0 and mutable-data borrows exclude each other. Existing limits still apply: at most 32 live bodies, 64 source references, payload at most 65,536 bytes, and total managed backing at most 2 MiB, with caller-configured tighter budgets. Borrow/identity objects are metadata, not native layout or source reference ownership. Live bodies each cache at most one published identity. CLR metadata and caller-retained retired identities are outside byte-array budget accounting.

Monitor is reentrant, so a lock alone is insufficient. The explicit active-borrow check refuses same-thread Release, forced Dispose, ordinary writes and setup-header writes before they alter any state. This NEW policy applies to the same allocator even when another buffer is named. Other threads wait for the synchronous borrow to finish; independent allocators remain independent. Read/copy observations can execute synchronously under the same lock. Explicit NewRetain remains a separate source-reference operation and is never called implicitly by borrowing.

The sealed borrow shares disposal state among aliases and belongs to its creating thread. Wrong-thread Bytes or Dispose calls reject before touching lifetime state or attempting to acquire the monitor. The creator clears its held array reference and registration once, then releases the monitor. Failed publication also undoes only actual acquired state. Fixed test observations contain no external callback or growable log; counter wrap cannot prevent cleanup.

## Exact invalidation guarantee

A retired borrow rejects subsequent `Bytes` property access. A released/disposed body's identity rejects new borrows. **CLR cannot remotely revoke a Span value already extracted by a trusted internal caller.** Such callers must use that Span only inside the synchronous borrow, never retain it beyond Dispose or across asynchronous work. Future Async fields may retain the identity, not a Span or array. This internal API does not claim enforcement over arbitrary already-copied Span values, native pointers or untrusted assembly code.

## Source evidence and NEW behavior

The pinned ELF is read only as data. `KG_Buffer`'s actual vtable address point is 0x1c20550: GetData slot+0x18 targets 0x4a39fe, GetSize slot+0x20 targets 0x4a3a10, and Release slot+0x10 targets 0x4a2dc2. Complete GetData bytes load stored +0x20 and return; complete GetSize bytes load DWORD +0x1c and return. Neither getter performs AddRef. The factory's allocation offset+0x30 and object extent0x28 yield the existing eight-byte headroom. Construction independently stores requested/reported sizes and the real data address.

Async Init calls the real factory at 0x4aa3b7, writes buffer +0x58 at 0x4aa3c0, calls GetSize/GetData at 0x4aa3f2/0x4aa418, and writes +0x60/+0x68. Its internal failure prefix conditionally Releases +0x58, conditionally clears +0x58, then clears +0x60/+0x68. This slice supplies only the actual managed data-identity prerequisite; it does not execute or claim completion of that Init path.

The cache, synchronous borrow, budgets, thread checks, conflict refusals, managed zeroing and exception/fault prefixes are explicitly NEW. A managed allocation or admission exception is not reported as a historical factory null or Init return0. A failed identity/borrow operation retains the real caller-owned buffer and leaves its source reference/storage accounting unchanged. It is the future Init transaction's responsibility to release buffers it actually acquired when that transaction fails.

## Validation entry points

With the approved SDK environment and `DOTNET_GCHeapHardLimit=0x20000000`, `DOTNET_PROCESSOR_COUNT=2`:

```
bash tests/GsFoundation.BufferDataAlias/run-tests.sh --managed-only
```

Omit `--managed-only` after setting `GS_ELF` and `GS_NETWORK_VERIFIER` to run the additional pinned original-byte proofs. `run_regressions.py` builds and runs unchanged Buffer, SetupPayload and Linux SetupSend suites against before/current sources, including the sender's isolated resolver-conflict and binding-failure modes. All compilation is serial with shared compilation disabled. The bounded mutation runner counts only compiled test failures as kills.

Validation passed in Debug and Release: the new suite has 11 scenarios and 1,506 assertions each. Unchanged Buffer (11/200,380), SetupPayload (11/79,851) and SetupSend (8/147) pass both configurations against before/current source; both isolated sender binding modes also pass 8 assertions per run. The resulting 14 builds have zero warnings/errors. All 19 mutants compile and are rejected by behavioral tests; compilation errors and timeouts are not counted as kills. Four new static tests and seven prior Buffer static tests pass. Latest-main clean integration is parent-owned and is not claimed by this worker.

The new suite checks actual Span.Overlaps at payload+8, mutation visibility, no implicit source AddRef, cached identity, retained references, final/forced cleanup, no resurrection, same-thread refusal without state changes, thread affinity, monitor release after every injected prefix, mutual exclusion with real mode0 borrowing, and actual repeated/concurrent lease counts. Tests that deliberately wrap observation counters are metadata models, not source/native counter behavior.

Original GS/vendor/Lua code is not executed. Only existing unchanged sender regressions use the project's own loopback sockets and verified system libc. No world/config-derived input is used.

## Remaining Init boundaries

The candidate still needs to retain the actual 16-byte accept peer result; reconstructing it from IPEndPoint would lose original bytes. Source nonblocking remains the actual F_GETFL→OR0x800→F_SETFL sequence, including the absence of a first-call failure short circuit. Callback selection only stores verified symbol identities; missing transformation bodies must never become success delegates. Single Async assembly identity requires later explicit project-reference/Compile exclusion changes. None of those integrations is claimed here.
