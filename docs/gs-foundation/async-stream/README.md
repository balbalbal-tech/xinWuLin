# KG_AsyncSocketStream construction and fresh reference lifetime

This standalone module constructs actual managed `IUnknown`, `IKG_SocketStream` and `KG_AsyncSocketStream` instances in the recovered constructor order. A bounded NEW arena owns real references to each fresh object. The last reference executes the supported fresh cleanup writes and destructor identity restoration before NEW managed ownership is removed.

Only actual fresh objects constructed here are accepted. No socket, receive buffer, callback or setup result can be installed. There is no Init, Recv, socket-adoption or early buffer-allocation API. This closes the construction/lifetime prerequisite; it does not complete native accepted-stream setup.

## Exact original chain and allocation boundary

Pinned ELF SHA-256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Target dependency baseline: `dd6b024c4276991cf169750bd9903b7b6ad855d4`. The three class names are supported by their original vtable symbols. Unrecovered method/field names retain `Recovered_` qualifications and offsets. `m_uRecvBufferSize` is supported by the original receive assertion.

The native accept path requests **0xa0 bytes** through `_Znam` at `0x4ab62c`, then calls constructor `0x4aa182` at `0x4ab63a`. Constructor calls `0x4abc34`, which calls `0x4a3a56`. These respectively establish IKG_SocketStream and IUnknown before the derived Async fields. The complete IUnknown constructor only writes its vtable identity. IKG_SocketStream writes its identity and four callback/state fields. No unknown mandatory base hook remains in these bounded bodies.

The source vtable identities are `0x1c20670` (IUnknown), `0x1c20990` (IKG_SocketStream), and `0x1c20790` (KG_AsyncSocketStream), each the proven symbol address +16. They are retained as ordered **inert source-identity witnesses** on the actual managed constructor chain. They are not CLR vptrs, executable pointers or an emulation of native virtual dispatch. CLR type construction supplies managed class identity. The module never loads or invokes those source addresses.

Virtual AddRef `+0x08→0x4abff8` applies `0x4a39b6` to object `+0x20`. Virtual Release `+0x10→0x4aa144` applies `0x4a39da` to the same count. The source DWORD atomic decrement occurs first; **only post-decrement count == 0** calls `0x4aa62c`. Negative counts return without destruction, unlike KG_Buffer's nonpositive branch. The managed API's positive live-reference domain is enforced by opaque tokens and small budgets; an independently tested pure source decision covers zero/negative boundaries without corrupting live objects.

Final native order is `0x4aa62c→0x4aa50e` cleanup, then `0x4aa2ae` destructor, then `_ZdaPv` at `0x4aa66a`. Destructor only restores the Async vtable identity. Native new[]/delete[] are explicit allocator boundaries. This implementation uses actual **NEW CLR allocation and ownership removal**, and does not claim native allocator equivalence, a 160-byte CLR layout, immediate garbage collection or return of pages to the OS.

## Actual constructor fields and source knownness

The constructor initializes reference count 1, descriptor -1, QWORD fields `+0x30/+0x38` to -1, 16 peer bytes to zero, user tag zero, buffer owner/data null, reported buffer size zero, both receive cursors zero, all four callback slots null, all four state words zero, and QWORD length width 4. The managed peer storage is two owned scalar words; no fake network buffer is created. Source callbacks are actual null fresh-field values, not successful empty delegates, and there is no invocation API.

The constructor never writes DWORD `+0x98`. Its CLR default is represented as **source unknown**, not as native zero. Padding `+0x2c..+0x2f`, `+0x64..+0x67` and tail `+0x9c..+0x9f` also remain unknown. A NEW mask records only bytes established by actual constructor/cleanup field operations. There are 144 known source-layout bytes after construction and 148 after cleanup assigns DWORD zero at `+0x98`. No native object is fabricated as a raw memory image.

The independent ELF fixture records **27 constructor writes**, **13 writes on the fresh cleanup branch**, and the destructor identity write. Source verification decodes each immediate store's offset, width and value, checks the memset arguments, and verifies all three vtable bindings. C# tests compare actual field values and ordered write witnesses against that fixture. Witnesses observe managed logical operations; they do not claim a physical native store instruction or CLR ABI equivalence.

## Fresh cleanup, including the conditional skips

`0x4aa50e` clears transform states, transform callbacks, identify callbacks and identify states in that order. On a fresh object, buffer `+0x58` is null. The branch therefore skips both virtual buffer Release **and the conditional +0x58 null store**. Cleanup still writes reported size zero, cached data null and both cursors zero. Descriptor -1 similarly skips both close helper `0x4a7086` **and its conditional descriptor-reset store**. Finally it assigns DWORD `+0x98=0`.

Peer storage, `+0x30/+0x38`, user tag and width are not reset. The implementation performs these actual field operations, captures their resulting state in a friend-only observation, restores destructor identity, and then drops arena ownership. It never substitutes a blanket clear or marks unknown padding as zero. The nonnull-buffer and owned-descriptor cleanup branches remain unimplemented; only their source conditions are documented.

## NEW bounded ownership API

`Recovered_AsyncStreamArena` allows at most **32 objects and 64 total references across the arena**. Smaller limits are configurable within those caps. These bound actual instances/tokens, not a claimed CLR heap byte count. CLR headers, bookkeeping and caller-owned observation copies are outside any native-size arithmetic.

- `NewConstruct()` checks both budgets before constructing and publishing an actual source-role object with one reference
- `NewRetain(reference, out count)` creates a separate token sharing that object; all fallible token publication work precedes count commit
- `NewRelease(reference)` consumes a token once, returns its post-decrement count, and runs fresh cleanup only at zero. Duplicate or disposed-arena releases have explicit NEW statuses and no fabricated count
- `NewInspect(reference)` copies actual field state; `NewCopySourceKnownness(reference)` returns an independent mask copy. Neither can modify the object
- Token `Dispose()` is idempotent. Arena `Dispose()` is NEW shutdown: it consumes every tracked reference through the same decrement/zero-finalization path

Wrong-owner and stale tokens are rejected before observation or mutation. Each operation is serialized by one NEW arena lock; sequences of separate calls are not transactions. Managed allocation/publication failures unwind the initial reference of every completed constructor, execute its actual fresh cleanup and remove unpublished ownership. Clearly labelled NEW injected exceptions are test cases, not actual CLR OOM claims.

The friend-only observer uses a fixed array and no callbacks. A full observer sets an overflow marker and cannot interrupt cleanup. Tests capture the actual object and a value snapshot taken after fresh cleanup but before ownership removal. A test capture intentionally keeps its own CLR reference alive; dropping arena ownership is proved, rather than falsely reporting immediate physical deallocation.

## What still prevents original accepted-stream initialization

The native path is accept → setup `0x4a77fe` → allocate/construct Async → `epoll_ctl` at `0x4ab68f` → initializer `0x4aa2ca`. Setup must return exactly 1 before construction. Its opaque producer `0x4a75cb` must actually succeed and supply the required state outputs. If it returns a buffer, setup uses two bytes of headroom for low16(size+2), requires send helper `0x4a7244` to return 1, and releases the temporary buffer on the common exit. Its conditional null-buffer success branch cannot be chosen by a stub. The producer body was not inspected in this slice.

Initializer success subsequently requires its real inputs, nonblocking effect, KG_Buffer allocation, callback selections and SO_SNDBUF call before descriptor publication. These remain outside this module. Existing raw loopback connectivity is not setup evidence, and the preserved NOP decode wrapper is not treated as successful plaintext decoding. No authentication, packet dispatch, native role/exchange cleanup or ServerReady is claimed.

## Reproduction and integration

Use the approved .NET 8 environment and Python 3. Set `GS_ELF` to the pinned original file, opened as data only. In isolated staging, `GS_NETWORK_VERIFIER` may point to the exact existing shared reader.

```sh
bash tests/GsFoundation.AsyncStream/run-tests.sh
python3 -B tests/GsFoundation.AsyncStream/run_mutations.py
```

Debug and Release each pass 8 scenarios / 9,124 assertions, including actual 32-object/64-reference limits, two-reference survival, all field knownness, first/last object cleanup, 72 injected failures, 1,600 concurrent iterations, stale/cross-owner refusal and a full observer. Seven static tests cover 108 byte-negative and 123 decoded-field-metadata-negative cases. All 16 compiled mutants are killed. A fresh source-only snapshot is recorded separately with the final validation results.

All delivery files are new. Shared/source edits are zero; runtime project dependencies are zero, including no TransportBuffer reference. The only existing read dependency is the pinned ELF reader. Existing raw ingress, parser, listener, probe and server entrypoints are untouched. No original GS/native/Lua code or library was executed, no socket opened, no ptrace retried, and no credential or paused column16 branch inspected. Parent integration owns clean full-server acceptance and publication.
