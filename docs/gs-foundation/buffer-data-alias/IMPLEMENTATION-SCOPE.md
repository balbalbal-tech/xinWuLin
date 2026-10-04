# Fixed shared scope

Baseline: `2794b8168e9a4e65c44872780571b61035724949`.
The only permitted existing production edit is:

`server/GS/TransportBuffer/Recovered_KgBufferAllocator.cs`

Before SHA-256: `de1ca4d1cb3e7b73e2f975b55980e188456443f865eb85fd64c8b54f4b6d71fa`.

No project reference, native binding or other production source is changed. Unchanged sources and prior tests are copied for before/current verification; `baseline.json` pins all 26 inputs and `before/` preserves their exact bytes. No original binary, package or build cache is part of the frozen payload.

The intended new friend-only API is:

- `NewBufferDataIdentity NewGetDataIdentity(Recovered_KgBufferReference reference)`
- `NewBufferDataIdentity.NewBufferDataBorrow NewBufferDataIdentity.NewBorrow()`
- `Span<byte> NewBufferDataBorrow.Bytes { get; }`
- `void NewBufferDataBorrow.Dispose()`

Both types are sealed, nested and internal; their constructors are private. Internal factories `FromReference` and `Acquire` perform the same live-reference/lifetime checks, including when called by a friend. There is no factory accepting caller storage, callback or pointer. New friends are `GsFoundation.AsyncStream` and `GsFoundation.BufferDataAlias.Tests`. A fixed sealed observation/fault probe is test support, not a production callback interface.

Existing allocator public methods and signatures stay unchanged. Release, forced Dispose, payload/header writes and mode0 borrowing additionally refuse during an active data borrow. The guard runs before removal, reference decrement, clearing or header mutation. The existing mode0 guard remains active too. No source AddRef/Release is performed by identity acquisition or borrowing.

The separate unpublished Async owner and its frozen payload are not modified. This slice does not wire Async Init, accepted sockets, epoll or receive dispatch.
