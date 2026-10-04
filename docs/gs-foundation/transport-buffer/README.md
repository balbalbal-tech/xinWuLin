# KG_Buffer owned lifetime prerequisite

This slice implements an actual, bounded managed byte owner with shared reference lifetimes. Its initial sizes, eight-byte headroom and normal reference-count transitions come from the pinned KG_Buffer path. It closes one prerequisite of accepted-stream initialization. It does not construct KG_AsyncSocketStream, complete setup `0x4a77fe`, install callbacks or publish a descriptor.

The independent project is `server/GS/TransportBuffer/GsFoundation.TransportBuffer.csproj`. It has no runtime project dependency. All files in this payload are new. The existing raw owner, parser, listener and probe remain unchanged.

## Exact source boundary

Input SHA-256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`; GS source pin: `5988037fa7f800370581c30c23d3b12a37655a9c`. Addresses are exact witnesses in this image, not invented original function names. The original `_ZTV9KG_Buffer` symbol binds the virtual slots below.

| Operation | Primary source witness | Observed effect |
|---|---|---|
| Factory | `0x4a2e48`, addition `0x4a2e7d`, call `0x4a2e8f→0x4a3c62` | Add `0x30` to requested DWORD size, then request a KG_Memory allocation. Native arithmetic can wrap; the managed domain rejects large/negative input first |
| Construction | `0x4a2eb7→0x45d136`, `0x4a2ed6→0x4a3aca` | Placement helper returns the supplied allocation address. Object extent is `0x28`, data begins at allocation `+0x30`, leaving eight bytes headroom |
| Initial fields | `0x4a3b22`, `0x4a3b31`, `0x4a3b3b`, `0x4a3b46` | Refcount starts at 1; requested and reported DWORD sizes are separately stored at `+0x18/+0x1c`; data pointer is stored at `+0x20` |
| Data/size/headroom | vslots `+0x18/+0x20/+0x28→0x4a39fe/0x4a3a10/0x4a3a22` | Return stored pointer, reported DWORD size, and constant 8 |
| AddRef | vslot `+0x08→0x4a2d9e→0x4a39b6` | DWORD `lock xadd +1`, then increment returned old EAX; returns post-increment count zero-extended from 32 bits |
| Release | vslot `+0x10→0x4a2dc2→0x4a39da` | DWORD `lock xadd -1`, then decrement old EAX. Positive signed count returns without destruction |
| Last reference | `0x4a2e26→0x4a3b4c`, then `0x4a2e39→0x4a3bdc` | At zero, reset object vtables through the destructor, then call KG_Memory release. Final return is the sign-extended count. The allocator release result is stored and ignored |

Zero requested payload is structurally supported: factory input 0 becomes total request 48, which passes the downstream nonzero-total guard. Successful construction reports size 0. This is separate from Async initializer `0x4aa2ca`, which rejects zero receive size. No native allocation was executed to assert historical availability or contents.

The source constructor does not initialize payload or headroom. The destructor changes vtables and does not scrub payload. A negative release count logs and proceeds to destruction; that invalid native lifetime path is outside the managed support domain. AddRef overflow and access through freed pointers are also outside it.

## Allocator and failure contract

`0x4a3c62` passes its total request into `0x4a31f2`. The latter selects a size bucket through `0x4a2f47`; a reusable block may come from `0x4a3856`, otherwise a nothrow-tagged array allocation is called at `0x4a32b7` or `0x4a3314`. A null result propagates to factory null return without constructing a KG_Buffer. The selected bucket's physical capacity is not the reported payload size: construction explicitly keeps the original request in both size fields. The pool's 23-size-class configuration and allocation/caching policy are not reproduced.

KG_Memory adds a 12-byte internal prefix before the returned object area. Its release helper `0x4a3bdc` subtracts that prefix, then calls `0x4a3341`. Release uses the stored total request to select a bucket; a non-bucket allocation calls array delete at `0x4a3402`, while a bucket allocation resets its stored size and calls the real free-list push `0x4a38d9`. Invalid input/size or failed selection can report failure. KG_Buffer Release ignores that result, so native count 0 alone does not prove successful physical release. This report does not infer allocator success from a no-op callback.

The NEW allocator really owns CLR arrays. Its native `0x28` object is represented by managed fields, not a fake native header. Owned backing consists of `requestedSize + 8` bytes. CLR object/array headers, collection capacity, reference-token overhead, temporary allocations and caller-owned output copies are outside that byte budget. Native allocator prefixes, bucket padding and native object bytes are not charged as if they existed in managed memory.

## Supported managed API

`Recovered_KgBufferAllocator` owns bodies. Each `Recovered_KgBufferReference` is an opaque, separate reference token. `NewAllocate(int)` accepts 0 through a configured payload limit, up to 65,536. Default maximums are 32 bodies, 64 **total live references across all bodies**, and 2 MiB backing including headroom. Configured limits cannot exceed those caps. With maximum payloads, 31 bodies fit; the 32nd is refused before allocation. Zero-size payloads still consume eight bytes, a body and a reference.

- `NewRetain(reference, out resultingCount)` creates a second token sharing the same actual backing. All fallible token allocation/insertion and NEW injected fault boundaries complete before the post-increment count commits
- `NewRelease(reference)` performs at most one decrement for that token. It returns a count only when an actual release occurred. Duplicate release and forced allocator disposal have separate NEW statuses with no fabricated native count. Token `Dispose()` is idempotent
- `Recovered_GetSize` returns the initial reported size. `NewGetRequestedSize` observes the separate initial requested-size field. Resize and restore interfaces are outside this slice; there is no pretend resize operation
- `NewWrite` and `NewRead` copy within payload bounds. `NewCopyPayload` and `NewCopyHeadroom` return independent copies. No public backing array, native pointer, borrowable Memory or Span escapes
- `NewUsage` reports live bodies, total references and owned backing bytes. `NewReferenceCount` observes the count of one live body
- Allocator `Dispose()` is explicitly NEW forced shutdown: it clears all backing and invalidates all outstanding tokens, regardless of reference count

Every backing byte starts at a **NEW zero initialization**, including headroom. Public output therefore consists of actual written bytes or those explicitly initialized zeros. This says nothing about original malloc/pool contents. No handshake is generated. At the last reference, actual backing bytes are cleared and all allocator references to that array are removed. Clearing and dropping ownership are verified; CLR garbage-collection timing or immediate return of pages to the OS is not claimed.

All operations use a NEW single allocator lock. Individual operations are serialized; a sequence of operations is not an atomic transaction. Wrong-owner tokens, stale access and stale retain are rejected before data is consumed or modified. Negative/overflow/over-budget requests are refused before backing allocation. Exceptions during unpublished allocation clear the actual array and roll back body/reference insertion. Retain failures leave the original reference count and bytes intact. Friend-only injected faults are explicitly NEW test exceptions, not claims about actual OS or CLR OOM errors. Tests can capture a private array solely to observe its clearing; production callers cannot obtain it.

## Connection-startup gap remains explicit

The actual fresh Async constructor `0x4aa182` writes descriptor `-1` and null/zero buffer fields. Initializer `0x4aa2ca` then requires a descriptor, peer-address pointer, nonzero receive size and nonzero send-buffer argument. It copies peer/state inputs, makes the descriptor nonblocking, allocates KG_Buffer, owns it at `+0x58`, caches reported size/data at `+0x60/+0x68`, selects transform and identify callbacks, and calls `setsockopt(level=1, option=7, length=4)` with the supplied send-buffer value. Only after that call avoids `-1` does it publish the descriptor at `0x4aa49c`. Its failure path releases and clears the owned buffer fields. On this fresh-constructor path the accept caller still owns and closes the descriptor, clearing its local only after initializer success at `0x4ab6e6`.

This module does not call that initializer or manufacture its input states. Opaque setup/producer state, full Async construction, callback compatibility and real SO_SNDBUF/descriptor ownership integration remain subsequent dependencies. Setup `0x4a77fe` is not bypassed, and the NOP decode wrapper is not treated as successful plaintext decoding. No accepted-peer setup, native role/exchange release, authenticated session, dispatch or ServerReady is claimed.

## Verification

Use the approved .NET 8 environment and Python 3, with `GS_ELF` pointing to the pinned ELF as read-only data:

```sh
bash tests/GsFoundation.TransportBuffer/run-tests.sh
python3 -B tests/GsFoundation.TransportBuffer/run_mutations.py
```

In independent staging, `GS_NETWORK_VERIFIER` can identify the already-pinned shared ELF reader. It is the only existing source dependency. Tests use only our managed code and synthetic in-memory bytes. No socket is opened, original GS/native/Lua code executed, original library loaded, ptrace retried, credential inspected or column16 branch examined.

The finite suite checks actual two-reference storage survival; final scrubbing; zero/boundary sizes; headroom; independent copied outputs; cross-owner/stale refusals; exact aggregate limits; failure rollback; randomized alias identities; concurrent individual operations; and forced disposal. Static verification checks 50 instruction spans, 28 direct calls, 20 function hashes and five virtual slots, including fresh-constructor fields and descriptor publication order. Source and executable mutation results and a fresh-snapshot run are recorded in the accompanying evidence and validation JSON. Parent integration still owns full-server acceptance and publication.
